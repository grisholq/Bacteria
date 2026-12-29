using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public sealed class BacteriumPoolTests
{
    private static Type Model(string name) => Type.GetType(name + ", Assembly-CSharp", true);
    private static object New(string name, params object[] args) => Activator.CreateInstance(Model(name), args);
    private static IList ListOf(string name) => (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(Model(name)));
    private static object Call(object obj, string name, params object[] args)
    {
        var method = obj.GetType().GetMethod(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        Assert.NotNull(method, name);
        return method.Invoke(obj, args);
    }
    private static object Get(object obj, string name) => obj.GetType().GetField(name).GetValue(obj);
    private static void Set(object obj, string name, object value) => obj.GetType().GetField(name).SetValue(obj, value);
    private static void Spawn(object cell, int team = 0) =>
        Call(cell, "Initialize", Vector2.one, team, team != 0, "test", Color.red, 2f, 100f, 4f, 0.08f, 1f, 5f);

    [Test]
    public void TraitCostTracksSpawnAndMutagen()
    {
        var cell = New("Bacterium");
        Spawn(cell);
        var cost = cell.GetType().GetProperty("TraitCostPerSecond");
        void CheckCost() => Assert.AreEqual(BacteriaEnergySystem.MaintenanceCost(
            (float)Get(cell, "speed"), (float)Get(cell, "detectionRadius"), (float)Get(cell, "energyCapacity"), 0f),
            (float)cost.GetValue(cell), 0.0001f);

        CheckCost();
        var food = New("Food");
        Set(food, "isMutagen", true);
        Call(cell, "Consume", food, 1f);
        CheckCost();
        Call(cell, "TickMutagen", 10f);
        CheckCost();
    }

    [Test]
    public void ReinitializedCellMatchesFreshCell()
    {
        var cell = New("Bacterium");
        Spawn(cell, 1);
        var oldId = Get(cell, "lifeId");
        foreach (var field in cell.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance))
        {
            if (field.FieldType == typeof(float)) field.SetValue(cell, 37f);
            if (field.FieldType == typeof(bool)) field.SetValue(cell, !(bool)field.GetValue(cell));
            if (field.FieldType == typeof(Vector2)) field.SetValue(cell, Vector2.left);
        }
        Set(cell, "mutagenRemaining", 0f);
        var food = New("Food");
        Set(food, "isMutagen", true);
        Call(cell, "Consume", food, 1f);
        Set(cell, "animState", Enum.Parse(Get(cell, "animState").GetType(), "Dying"));
        Set(cell, "targetFood", food);
        Set(cell, "visualGeneration", 9);
        var sight = cell.GetType().GetField("sight", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(cell);
        BacteriaVisionTests.RememberFood(cell, food);
        Set(sight, "remaining", 0.15f);
        Spawn(cell);
        var fresh = New("Bacterium");
        Spawn(fresh);
        Assert.AreNotEqual(oldId, Get(cell, "lifeId"));
        Assert.AreNotEqual(Get(fresh, "lifeId"), Get(cell, "lifeId"));
        foreach (var field in cell.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance))
        {
            if (field.Name == "lifeId") continue;
            if (field.Name == "sight")
            {
                Assert.AreSame(sight, field.GetValue(cell));
                foreach (var member in sight.GetType().GetFields())
                    Assert.AreEqual(member.GetValue(field.GetValue(fresh)), member.GetValue(sight), member.Name);
                continue;
            }
            Assert.AreEqual(field.GetValue(fresh), field.GetValue(cell), field.Name);
        }
        Assert.AreEqual(1f, Get(cell, "animScale"));
        Assert.IsTrue((bool)Get(cell, "wantToAttack"));
    }

    [Test]
    public void TargetCannotFollowNewLifeOfReusedEnemy()
    {
        var enemy = New("Bacterium");
        Spawn(enemy, 1);
        var observer = New("Bacterium");
        var target = observer.GetType().GetProperty("targetEnemy");
        Assert.NotNull(target);
        target.SetValue(observer, enemy);
        Assert.AreSame(enemy, target.GetValue(observer));
        Spawn(enemy, 1);
        Assert.IsNull(target.GetValue(observer));
    }

    [Test]
    public void CompleteBodiesChangeTeamsWithoutGrowingPastPeak()
    {
        var root = new GameObject("Pool");
        var random = New("SimulationRandom", 8);
        var physics = New("BacteriaPhysics", random);
        var cells = ListOf("Bacterium");
        var host = new GameObject("Inactive sim");
        host.SetActive(false);
        var sim = host.AddComponent(Model("BacteriaSim"));
        object Add(int team)
        {
            var cell = Call(physics, "RentBacterium");
            Spawn(cell, team);
            Call(physics, "AttachBacteriumBody", cell, Vector2.one, root.transform, cells, sim);
            cells.Add(cell);
            return cell;
        }
        try
        {
            var first = Add(0);
            var other = Add(1);
            var cell = Add(0);
            var body = (GameObject)Get(cell, "go");
            var rb = (Rigidbody2D)Get(cell, "rb");
            var col = (Collider2D)Get(cell, "col");
            var agent = body.GetComponent(Model("BacteriaPhysicsAgent"));
            for (int i = 0; i < 10; i++)
            {
                int team = i % 2;
                Assert.AreEqual(team == 0, Physics2D.GetIgnoreCollision(col, (Collider2D)Get(first, "col")));
                Assert.AreEqual(team == 1, Physics2D.GetIgnoreCollision(col, (Collider2D)Get(other, "col")));
                var id = Get(cell, "lifeId");
                rb.linearVelocity = Vector2.up;
                cells.Remove(cell);
                Call(physics, "ReleaseBacterium", cell);
                Call(physics, "ReleaseBacterium", cell);
                Assert.IsFalse(body.activeSelf);
                Assert.IsFalse(rb.simulated);
                Assert.IsNull(Get(agent, "sim"));
                Assert.IsNull(Get(agent, "cell"));
                Assert.AreSame(cell, Add(1 - team));
                Assert.AreNotEqual(id, Get(cell, "lifeId"));
                Assert.AreSame(body, Get(cell, "go"));
                Assert.AreSame(rb, Get(cell, "rb"));
                Assert.AreSame(col, Get(cell, "col"));
                Assert.AreSame(sim, Get(agent, "sim"));
                Assert.AreSame(cell, Get(agent, "cell"));
                Assert.IsTrue(rb.simulated && body.activeSelf);
                Assert.AreEqual(Vector2.zero, rb.linearVelocity);
                Assert.AreEqual(3, root.transform.childCount);
            }
            Assert.AreNotSame(cell, Call(physics, "RentBacterium"), "Duplicate return");
            cells.Remove(cell);
            Call(physics, "ReleaseBacterium", cell);
            Call(physics, "ClearBacteriumBodies", cells);
            Assert.AreEqual(0, root.transform.childCount);
            Assert.AreNotSame(cell, Call(physics, "RentBacterium"));
        }
        finally
        {
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(host);
        }
    }

    [Test]
    public void DivisionUsesRetiredCellWithoutChangingParentIdentity()
    {
        var root = new GameObject("Split");
        try
        {
            var random = New("SimulationRandom", 8);
            var physics = New("BacteriaPhysics", random);
            var cells = ListOf("Bacterium");
            var parent = New("Bacterium");
            Spawn(parent);
            cells.Add(parent);
            var id = Get(parent, "lifeId");
            var child = Call(physics, "RentBacterium");
            Spawn(child, 1);
            Call(physics, "AttachBacteriumBody", child, Vector2.zero, root.transform, cells, null);
            var rb = (Rigidbody2D)Get(child, "rb");
            Call(physics, "ReleaseBacterium", child);
            var division = New("BacteriaDivision", physics, null, random);
            Call(division, "StartDivisionAnimation", parent, cells, root.transform);
            Assert.AreSame(child, cells[1]);
            Assert.AreEqual(id, Get(parent, "lifeId"));
            Assert.AreNotEqual(id, Get(child, "lifeId"));
            Assert.AreEqual(Get(parent, "energy"), Get(child, "energy"));
            Assert.AreEqual(0, Get(child, "teamId"));
            Assert.AreEqual(2.5f, rb.linearVelocity.magnitude, 0.001f);
            Assert.AreEqual(1, root.transform.childCount);
        }
        finally { Object.DestroyImmediate(root); }
    }

    [Test]
    public void DeathReleasesClaimBeforeAnimationAndReturnsCellAfterDrop()
    {
        var host = new GameObject("Simulation");
        host.SetActive(false);
        var root = new GameObject("Bodies");
        var config = ScriptableObject.CreateInstance(Model("BalanceConfig"));
        try
        {
            var sim = host.AddComponent(Model("BacteriaSim"));
            FieldInfo Field(string name) => sim.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic);
            var cells = (IList)Field("bacteria").GetValue(sim);
            var foods = (IList)Field("foods").GetValue(sim);
            var random = New("SimulationRandom", 15);
            var physics = New("BacteriaPhysics", random);
            var foodSystem = New("BacteriaFoodSystem", foods, new Sprite[7], New("SimulationMap"), config, random);
            var feeding = New("BacteriaFeedingSystem", cells, foods, physics, foodSystem, config);
            var lifecycle = New("BacteriaLifecycleSystem", foodSystem, feeding);
            Field("physics").SetValue(sim, physics);
            Field("lifecycleSystem").SetValue(sim, lifecycle);
            var cell = Call(physics, "RentBacterium");
            Spawn(cell);
            Call(physics, "AttachBacteriumBody", cell, Vector2.one, root.transform, cells, sim);
            Call(sim, "AddBacterium", cell);
            Set(cell, "divisionMemoryEnergy", 12f);
            var target = New("Food");
            var claims = (IList)Get(target, "claimants");
            Set(cell, "targetFood", target);
            claims.Add(cell);
            Call(lifecycle, "StartDeath", cell);
            Assert.IsEmpty(claims);
            Call(sim, "UpdateBacteria", 0.25f);
            Assert.AreEqual(1, cells.Count);
            Assert.AreEqual(1, Call(sim, "TeamCount", 0));
            Assert.IsEmpty(foods);
            Assert.IsTrue(((Rigidbody2D)Get(cell, "rb")).simulated);
            Call(sim, "UpdateBacteria", 0.25f);
            Assert.IsEmpty(cells);
            Assert.AreEqual(0, Call(sim, "TeamCount", 0));
            float total = 0;
            foreach (var drop in foods) total += (float)Get(drop, "amount");
            Assert.AreEqual(12f, total, 0.001f);
            Assert.AreSame(cell, Call(physics, "RentBacterium"));
        }
        finally
        {
            Object.DestroyImmediate(config);
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(host);
        }
    }
}
