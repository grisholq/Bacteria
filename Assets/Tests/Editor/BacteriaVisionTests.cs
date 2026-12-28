using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

public sealed class BacteriaVisionTests
{
    private static Type Model(string name) => Type.GetType(name + ", Assembly-CSharp", true);
    private static object New(string name, params object[] args) => Activator.CreateInstance(Model(name), args);
    private static object Get(object obj, string name) =>
        obj.GetType().GetField(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic).GetValue(obj);
    private static void Set(object obj, string name, object value) => obj.GetType().GetField(name).SetValue(obj, value);
    private static object Call(object obj, string name, params object[] args) => obj.GetType().GetMethod(name).Invoke(obj, args);
    private static IList Seen(object cell, string group) => (IList)Get(Get(cell, "sight"), group);
    private static object Target(object cell) => cell.GetType().GetProperty("targetEnemy").GetValue(cell);
    internal static object Feeding() => New("BacteriaFeedingSystem", null, null, null, null, null);
    internal static void RememberFood(object cell, object food) => Seen(cell, "foods").Add(New("FoodRef", food));

    private GameObject root;
    private object vision, physics, observer;
    private PhysicsScene2D scene;
    private Vector2 center = new Vector2(200, 200);

    [SetUp]
    public void SetUp()
    {
        root = new GameObject("Sight test");
        scene = Physics2D.defaultPhysicsScene;
        physics = New("BacteriaPhysics", New("SimulationRandom", 42));
        vision = New("BacteriaVision", physics);
        observer = Cell(0, Vector2.zero);
    }

    [TearDown]
    public void TearDown() => Object.DestroyImmediate(root);

    private object Cell(int team, Vector2 offset)
    {
        object cell = Call(physics, "RentBacterium");
        Call(cell, "Initialize", center + offset, team, team != 0, "test", Color.red, 2f, 100f, 3f, 0.1f, 0f, 1f);
        Call(physics, "AttachBacteriumBody", cell, center + offset, root.transform, null, null);
        return cell;
    }

    private object Food(Vector2 offset)
    {
        object food = New("Food");
        Set(food, "pos", center + offset);
        Set(food, "radius", 0.2f);
        Call(physics, "AttachFoodBody", food, root.transform);
        return food;
    }

    private void Tick(object cell, float dt = 0.02f)
    {
        Physics2D.SyncTransforms();
        Call(vision, "Tick", cell, scene, dt, 0.25f);
    }

    [Test]
    public void ScanFiltersSelfAndColliderEdgesAndRetargetsBetweenScans()
    {
        Cell(0, Vector2.left);
        object close = Cell(1, Vector2.right);
        object far = Cell(1, Vector2.up * 2);
        Cell(1, Vector2.left * 3.1f);
        Food(Vector2.up);
        Food(Vector2.right * 3.1f);
        Tick(observer);
        Assert.AreEqual(1, Seen(observer, "allies").Count);
        Assert.AreEqual(2, Seen(observer, "enemies").Count);
        Assert.AreEqual(1, Seen(observer, "foods").Count);
        Assert.AreSame(close, Target(observer));
        Set(close, "pos", center + Vector2.right * 4);
        Tick(observer);
        Assert.AreSame(far, Target(observer));
        Set(far, "animState", Enum.Parse(Get(far, "animState").GetType(), "Dying"));
        Tick(observer);
        Assert.IsNull(Target(observer));
    }

    [Test]
    public void EmptyScanIsCachedAndKeepsFractionalSteps()
    {
        Tick(observer);
        var enemy = Cell(1, Vector2.right);
        for (int i = 0; i < 12; i++) Tick(observer);
        Assert.IsNull(Target(observer));
        Tick(observer);
        Assert.AreSame(enemy, Target(observer));
        Food(Vector2.up);
        for (int i = 0; i < 11; i++) Tick(observer);
        Assert.IsEmpty(Seen(observer, "foods"));
        Tick(observer);
        Assert.AreEqual(1, Seen(observer, "foods").Count);
    }

    [Test]
    public void PooledObjectsCannotReappearBeforeNextScan()
    {
        object enemy = Cell(1, Vector2.right);
        var food = Food(Vector2.left);
        Tick(observer);
        Assert.AreSame(enemy, Target(observer));
        Assert.AreSame(food, Call(Feeding(), "FindNearestFood", observer));
        Call(physics, "ReleaseBacterium", enemy);
        Assert.AreSame(enemy, Cell(1, Vector2.right));
        var foods = (IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(Model("Food")));
        foods.Add(food);
        var config = ScriptableObject.CreateInstance(Model("BalanceConfig"));
        try
        {
            var system = New("BacteriaFoodSystem", foods, new Sprite[7], New("SimulationMap"), config, New("SimulationRandom", 42));
            Set(system, "OnFoodReleased", (Action<object>)(f => Call(physics, "ReleaseFoodBody", f)));
            Call(system, "RemoveFood", food);
            Call(system, "AddFood", Vector2.zero, 10f);
            Assert.AreSame(food, foods[0]);
            Set(food, "pos", center + Vector2.left);
            Call(physics, "AttachFoodBody", food, root.transform);
            Tick(observer);
            Assert.IsNull(Target(observer));
            Assert.IsEmpty(Seen(observer, "foods"));
            Assert.IsNull(Get(observer, "targetFood"));
            Tick(observer, 0.25f);
            Assert.AreSame(enemy, Target(observer));
            Assert.AreSame(food, Call(Feeding(), "FindNearestFood", observer));
        }
        finally { Object.DestroyImmediate(config); }
    }

    [Test]
    public void ContactEatingDoesNotWaitForNextScan()
    {
        Tick(observer);
        var food = Food(Vector2.zero);
        Set(food, "amount", 10f);
        Set(observer, "energy", 50f);
        var foods = (IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(Model("Food")));
        foods.Add(food);
        var config = ScriptableObject.CreateInstance(Model("BalanceConfig"));
        try
        {
            var system = New("BacteriaFoodSystem", foods, new Sprite[7], New("SimulationMap"), config, New("SimulationRandom", 42));
            Set(system, "OnFoodReleased", (Action<object>)(f => Call(physics, "ReleaseFoodBody", f)));
            var feeding = New("BacteriaFeedingSystem", null, foods, physics, system, config);
            Tick(observer);
            Assert.IsEmpty(Seen(observer, "foods"));
            Call(feeding, "EatOnContact", observer);
            Assert.AreEqual(60f, Get(observer, "energy"));
            Assert.IsEmpty(foods);
        }
        finally { Object.DestroyImmediate(config); }
    }

    internal void VerifyIsolatedScene()
    {
        Cell(1, Vector2.left);
        var isolated = SceneManager.CreateScene("Isolated sight", new CreateSceneParameters(LocalPhysicsMode.Physics2D));
        try
        {
            scene = isolated.GetPhysicsScene2D();
            Tick(observer);
            Assert.IsNull(Target(observer));
            var enemy = Cell(1, Vector2.right);
            var body = (GameObject)Get(enemy, "go");
            body.transform.SetParent(null, true);
            SceneManager.MoveGameObjectToScene(body, isolated);
            Tick(observer, 0.25f);
            Assert.AreSame(enemy, Target(observer));
        }
        finally { SceneManager.UnloadSceneAsync(isolated); }
    }

    [Test]
    public void FirstQueriesAreStaggeredAndReusedCellStartsEmpty()
    {
        var other = Cell(0, Vector2.right);
        Food(Vector2.up);
        Tick(observer);
        Tick(other);
        Assert.AreEqual(1, Seen(observer, "foods").Count);
        Assert.IsEmpty(Seen(other, "foods"));
        Call(physics, "ReleaseBacterium", observer);
        Assert.AreSame(observer, Cell(0, Vector2.zero));
        Assert.IsEmpty(Seen(observer, "foods"));
        Assert.IsEmpty(Seen(observer, "allies"));
    }
}

public sealed class IsolatedVisionTests
{
    [UnityEngine.TestTools.UnityTest]
    public IEnumerator ScanUsesTheSuppliedPhysicsScene()
    {
        yield return new UnityEngine.TestTools.EnterPlayMode();
        var test = new BacteriaVisionTests();
        test.SetUp();
        try { test.VerifyIsolatedScene(); }
        finally { test.TearDown(); }
        yield return new UnityEngine.TestTools.ExitPlayMode();
    }
}
