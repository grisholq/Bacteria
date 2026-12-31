using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class FoodVariantTests
{

    [Test]
    public void FollowPreservesZoomAndClampsAtMapEdges()
    {
        var host = new GameObject("Camera test");
        try
        {
            var camera = host.AddComponent<Camera>();
            camera.orthographic = true;
            camera.aspect = 1;
            camera.orthographicSize = 5;
            camera.transform.position = new Vector3(0, 0, -10);
            var map = New("SimulationMap", 300f);
            var bounds = (Rect)map.GetType().GetProperty("Bounds").GetValue(map);
            var controller = New("BacteriaCameraController", camera, map, 1f);
            Call(controller, "Focus", bounds.center);
            Assert.AreEqual(bounds.center, (Vector2)camera.transform.position);
            Call(controller, "Focus", bounds.max);
            Assert.AreEqual(bounds.max - Vector2.one * 5, (Vector2)camera.transform.position);
            Assert.AreEqual(-10, camera.transform.position.z);
            Assert.AreEqual(5, camera.orthographicSize);
            Call(controller, "Zoom", -100f);
            Assert.AreEqual(45f, camera.orthographicSize);
            Assert.AreEqual(bounds.max - Vector2.one * 45, (Vector2)camera.transform.position);
            Call(controller, "Zoom", 100f);
            Assert.AreEqual(5f, camera.orthographicSize);
            Call(controller, "ResetToCenter");
            Assert.AreEqual(12f, camera.orthographicSize);
        }
        finally { Object.DestroyImmediate(host); }
    }
    [Test]
    public void PreviewMatchesBothDaughtersAfterPayingCost()
    {
        var preview = GameType("BacteriaDivision").GetMethod("DaughterEnergy");
        Assert.NotNull(preview);
        var expected = (float)preview.Invoke(null, new object[] { 74f, 8f });
        Assert.AreEqual(23.1f, expected, 0.001f);
        Assert.AreEqual(0f, preview.Invoke(null, new object[] { 7f, 8f }));
    }

    [Test]
    public void InspectionDistinguishesFoodAndShowsOnlyActiveBonus()
    {
        var host = new GameObject("Inspection test");
        host.SetActive(false);
        var sim = host.AddComponent(GameType("BacteriaSim"));
        var config = ScriptableObject.CreateInstance(GameType("BalanceConfig"));
        object Field(string name) => sim.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(sim);
        try
        {
            Call(sim, "CreateGameHUD");
            var foods = ListOf("Food");
            var cells = ListOf("Bacterium");
            var cell = TestCell();
            cells.Add(cell);
            var food = New("Food");
            foods.Add(food);
            var view = Field("inspectionView");
            var panel = (GameObject)Get(view, "Panel");
            var inspection = New("BacteriaInspectionSystem", view, null, cells, foods, config, null, null);
            string Label(string path)
            {
                var label = panel.transform.Find(path).GetComponent("Text");
                return (string)label.GetType().GetProperty("text").GetValue(label);
            }
            void Click(string name)
            {
                var button = Get(view, name);
                var click = button.GetType().GetProperty("onClick").GetValue(button);
                click.GetType().GetMethod("Invoke", Type.EmptyTypes).Invoke(click, null);
            }
            Call(inspection, "SelectFood", food);
            Call(inspection, "Refresh");
            Assert.AreEqual("Еда", Label("Food/Title"));
            Set(food, "isMutagen", true);
            Call(inspection, "Refresh");
            Assert.That(Label("Food/Body"), Does.Contain("+5%").And.Contain("10 с"));
            Assert.AreEqual("Мутаген", Label("Food/Title"));
            Set(cell, "energy", 74f);
            Set(cell, "divisionChanceMax", 0.1f);
            Call(inspection, "SelectBacterium", cell);
            Call(inspection, "Refresh");
            float full = ((RectTransform)panel.transform).sizeDelta.y;
            Assert.IsFalse(panel.transform.Find("Cell/Details/Bonus").gameObject.activeSelf);
            Assert.AreEqual($"{24.85f:F1}", Label("Cell/Details/Daughter"));
            Assert.AreEqual($"{3f:F1}", Label("Cell/Details/Price"));
            Assert.AreEqual($"{5f:F2}", Label("Cell/Details/Скорость"));
            Consume(cell, true);
            Call(cell, "TickMutagen", 3f);
            Call(inspection, "Refresh");
            Assert.That(Label("Cell/Details/Bonus"), Does.Contain("Мутаген").And.Contain($"{7f:F1} с"));
            Assert.AreEqual($"{5.25f:F2}", Label("Cell/Details/Скорость"));
            Assert.AreEqual(full, ((RectTransform)panel.transform).sizeDelta.y);
            Call(cell, "TickMutagen", 7f);
            Set(cell, "energy", 40f);
            Call(inspection, "Refresh");
            Assert.IsFalse(panel.transform.Find("Cell/Details/Bonus").gameObject.activeSelf);
            Assert.That(Label("Cell/Details/Divide/Label"), Does.Contain("энергии"));
            Assert.IsFalse((bool)Get(view, "Divide").GetType().GetProperty("interactable").GetValue(Get(view, "Divide")));
            Click("Follow");
            Click("Fold");
            Assert.Less(((RectTransform)panel.transform).sizeDelta.y, full);
            Assert.IsFalse(panel.transform.Find("Cell/Details").gameObject.activeSelf);
            Assert.IsTrue((bool)inspection.GetType().GetProperty("Following").GetValue(inspection));
            Click("Fold");
            Assert.AreEqual(full, ((RectTransform)panel.transform).sizeDelta.y);
            Set(cell, "wantsToFlee", true);
            Call(inspection, "Refresh");
            Assert.AreEqual("Убегает", Label("Cell/Status"));
            Set(cell, "wantsToFlee", false);
            var enemy = TestCell();
            Set(enemy, "teamId", 1);
            cell.GetType().GetProperty("targetEnemy").SetValue(cell, enemy);
            Set(cell, "wantToAttack", true);
            Set(cell, "detectionRadius", 3f);
            Call(inspection, "Refresh");
            Assert.AreEqual("Атакует", Label("Cell/Status"));
            Set(cell, "divisionSeparationTimer", .2f);
            Call(inspection, "Refresh");
            Assert.AreEqual("Делится", Label("Cell/Status"));
            Assert.IsTrue((bool)inspection.GetType().GetProperty("Following").GetValue(inspection));
            Call(inspection, "HandleInput", false, true);
            Assert.IsFalse((bool)inspection.GetType().GetProperty("Following").GetValue(inspection));
            Click("Follow");
            Call(inspection, "SelectFood", food);
            Assert.IsFalse((bool)inspection.GetType().GetProperty("Following").GetValue(inspection));
            var flags = BindingFlags.Instance | BindingFlags.NonPublic;
            inspection.GetType().GetField("pressedFood", flags).SetValue(inspection, food);
            Call(inspection, "ForgetFood", food);
            Assert.IsNull(inspection.GetType().GetField("inspectedFood", flags).GetValue(inspection));
            Call(inspection, "CompleteClick");
            Assert.IsNull(inspection.GetType().GetField("inspectedFood", flags).GetValue(inspection));
            Call(inspection, "SelectBacterium", cell);
            Click("Follow");
            var pressed = inspection.GetType().GetField("pressedCell", BindingFlags.NonPublic | BindingFlags.Instance);
            Set(cell, "lifeId", 1L);
            Call(inspection, "Refresh");
            var selected = inspection.GetType().GetProperty("InspectedBacterium");
            Assert.IsNull(selected.GetValue(inspection));
            pressed.SetValue(inspection, Activator.CreateInstance(pressed.FieldType, cell));
            Set(cell, "lifeId", 2L);
            Call(inspection, "CompleteClick");
            Assert.IsNull(selected.GetValue(inspection), "A click must not select a replacement cell.");
            Assert.IsFalse((bool)inspection.GetType().GetProperty("Following").GetValue(inspection));
            Call(inspection, "SelectBacterium", cell);
            Click("Follow");
            cells.Clear();
            Call(inspection, "Refresh");
            Assert.IsFalse((bool)inspection.GetType().GetProperty("Following").GetValue(inspection));
        }
        finally
        {
            Object.DestroyImmediate((GameObject)Field("hudCanvasGo"));
            Object.DestroyImmediate(config);
            Object.DestroyImmediate(host);
        }
    }

    [Test]
    public void FoodPoolReusesCompleteBodyAndClearsOldClaims()
    {
        var config = ScriptableObject.CreateInstance(GameType("BalanceConfig"));
        var root = new GameObject("Food pool test");
        try
        {
            var random = New("SimulationRandom", 41);
            var physics = New("BacteriaPhysics", random);
            var foods = ListOf("Food");
            var system = New("BacteriaFoodSystem", foods, new Sprite[7], New("SimulationMap"), config, random);
            Set(system, "OnFoodCreated", (Action<object>)(f => Call(physics, "AttachFoodBody", f, root.transform)));
            Set(system, "OnFoodReleased", (Action<object>)(f => Call(physics, "ReleaseFoodBody", f)));
            Call(system, "SpawnDeathFood", New("Bacterium"), 12f);
            var food = foods[0];
            var body = (GameObject)Get(food, "go");
            var rb = (Rigidbody2D)Get(food, "rb");
            var col = (CircleCollider2D)Get(food, "col");
            var agent = Get(food, "agent");
            int count = root.transform.childCount;
            Assert.Greater(rb.linearVelocity.magnitude, 0f);
            var cell = TestCell();
            var claims = (IList)Get(food, "claimants");
            claims.Add(cell);
            Set(cell, "targetFood", food);
            Set(food, "visualSpawnTime", 12f);
            Set(food, "visualSpin", 5f);
            Set(food, "eaterId", 1L);
            Set(food, "isMutagen", true);
            Call(system, "RemoveFood", food);
            Call(system, "RemoveFood", food);
            Assert.IsNull(Get(cell, "targetFood"));
            Assert.IsEmpty(claims);
            Assert.IsFalse(body.activeSelf);
            Assert.IsFalse(rb.simulated);
            Assert.IsNull(Get(agent, "food"));

            Call(random, "Reset", 41);
            Set(config, "foodRadius", 0.23f);
            Call(system, "AddFood", Vector2.one, 17f);
            var next = foods[foods.Count - 1];
            Assert.AreSame(food, next);
            Assert.AreSame(claims, Get(next, "claimants"));
            Assert.AreSame(body, Get(next, "go"));
            Assert.AreSame(rb, Get(next, "rb"));
            Assert.AreSame(col, Get(next, "col"));
            Assert.AreSame(agent, Get(next, "agent"));
            Assert.AreSame(next, Get(agent, "food"));
            Assert.AreEqual(count, root.transform.childCount);
            Assert.IsTrue(body.activeSelf && rb.simulated);
            Assert.AreEqual(Vector2.one, rb.position);
            Assert.AreEqual(Vector2.zero, rb.linearVelocity);
            Assert.AreEqual(0.23f, col.radius);
            Assert.AreEqual(17f, Get(next, "amount"));
            Assert.AreEqual(false, Get(next, "isMutagen"));
            Assert.AreEqual(0L, Get(next, "eaterId"));
            Assert.AreEqual(-1f, Get(next, "visualSpawnTime"));
            Assert.AreEqual(0f, Get(next, "visualSpin"));
            Call(system, "AddFood", Vector2.zero, 2f);
            Assert.AreNotSame(next, foods[foods.Count - 1], "Duplicate removal must not return a live item.");
            Call(system, "RemoveFood", next);
            Call(system, "Clear");
            Assert.IsEmpty(foods);
            Assert.AreEqual(0, root.transform.childCount);
        }
        finally
        {
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(config);
        }
    }

    [Test]
    public void DepletedFoodReturnsToPoolWithoutPhysics()
    {
        var config = ScriptableObject.CreateInstance(GameType("BalanceConfig"));
        try
        {
            var foods = ListOf("Food");
            var system = New("BacteriaFoodSystem", foods, new Sprite[7], New("SimulationMap"), config, New("SimulationRandom", 41));
            Set(system, "UsePhysicsBodies", false);
            Call(system, "AddFood", Vector2.zero, 0f);
            var food = foods[0];
            Set(food, "eaterId", 1L);
            Call(system, "Update", 0f);
            Assert.IsEmpty(foods);
            Call(system, "AddFood", Vector2.one, 13f);
            Assert.AreSame(food, foods[0]);
            Assert.AreEqual(0L, Get(food, "eaterId"));
            Assert.IsNull(Get(food, "go"));
        }
        finally { Object.DestroyImmediate(config); }
    }

    [Test]
    public void SeededFoodRollsGiveThreePercentMutagensAndOnlyNormalDeathDrops()
    {
        var config = ScriptableObject.CreateInstance(GameType("BalanceConfig"));
        try
        {
            var foods = ListOf("Food");
            var system = New("BacteriaFoodSystem", foods, new Sprite[7], New("SimulationMap"), config, New("SimulationRandom", 41));
            var random = new System.Random(41);
            for (int i = 0; i < 500; i++)
            {
                Call(system, "AddFood", Vector2.zero, 17f);
                int roll = random.Next(600);
                Assert.AreEqual(roll < 18, Get(foods[i], "isMutagen"));
                Assert.AreEqual(roll < 18 ? 0f : 17f, Get(foods[i], "amount"));
                Assert.AreEqual(roll % 6, Get(foods[i], "variant"));
            }
            foods.Clear();
            for (int i = 0; i < 100; i++) Call(system, "SpawnDeathFood", New("Bacterium"), 12f);
            Assert.IsTrue(foods.Cast<object>().All(f => !(bool)Get(f, "isMutagen")));
            Assert.AreEqual(1200f, foods.Cast<object>().Sum(f => (float)Get(f, "amount")), 0.01f);
        }
        finally { Object.DestroyImmediate(config); }
    }

    private static object TestCell()
    {
        var cell = New("Bacterium");
        foreach (var name in new[] { "speed", "detectionRadius" }) Set(cell, name, 5f);
        Set(cell, "energyCapacity", 100f);
        Set(cell, "energy", 80f);
        Set(cell, "divisionChanceMax", 0.04f);
        return cell;
    }

    private static void Consume(object cell, bool bonus)
    {
        var food = New("Food");
        Set(food, "isMutagen", bonus);
        Set(food, "amount", 10f);
        Call(cell, "Consume", food, 1f);
    }

    [Test]
    public void MutagenRefreshesWithoutStackingOrGivingEnergy()
    {
        var cell = TestCell();
        Consume(cell, false);
        Assert.AreEqual(90f, Get(cell, "energy"));
        Consume(cell, true);
        Call(cell, "TickMutagen", 8f);
        Consume(cell, true);
        Call(cell, "TickMutagen", 0f);
        Assert.AreEqual(10f, Get(cell, "mutagenRemaining"));
        Assert.AreEqual(90f, Get(cell, "energy"));
        Call(cell, "TickMutagen", 9f);
        foreach (var name in new[] { "speed", "detectionRadius" })
            Assert.AreEqual(5.25f, (float)Get(cell, name), 0.0001f);
        Assert.AreEqual(105f, (float)Get(cell, "energyCapacity"), 0.0001f);
        Consume(cell, false);
        Consume(cell, false);
        Assert.AreEqual(0.04f, (float)Call(cell, "DivisionChance"), 0.00001f);
        Call(cell, "TickMutagen", 1f);
        Assert.AreEqual(100f, Get(cell, "energy"));
        Assert.AreEqual(100f, Get(cell, "energyCapacity"));
        Assert.AreEqual(0.04f, (float)Call(cell, "DivisionChance"), 0.00001f);
        foreach (var name in new[] { "speed", "detectionRadius" })
            Assert.AreEqual(5f, Get(cell, name));
    }

    [TestCase(100f, 0f)]
    [TestCase(40f, 0.2f)]
    [TestCase(30f, 0.1f)]
    public void BlockedDivisionPreservesEnergy(float energy, float chance)
    {
        var random = New("SimulationRandom", 42);
        var division = New("BacteriaDivision", New("BacteriaPhysics", random), null, random);
        var cell = TestCell();
        Set(cell, "energy", energy);
        Set(cell, "divisionChanceMax", chance);
        var cells = ListOf("Bacterium");
        cells.Add(cell);
        Assert.AreEqual(0f, Call(cell, "DivisionChance"));
        Assert.AreEqual(false, Call(division, "CanAffordDivision", cell));
        Call(division, "StartDivisionAnimation", cell, cells, null);
        Assert.AreEqual(1, cells.Count);
        Assert.AreEqual(energy, Get(cell, "energy"));
        Assert.AreEqual(chance, Get(cell, "divisionChanceMax"));
        Assert.AreEqual(5f, Get(cell, "speed"));
        Assert.AreEqual(Call(New("SimulationRandom", 42), "Value"), Call(random, "Value"));
    }

    [Test]
    public void DivisionUsesEachTeamsOwnMutationLimits()
    {
        var root = new GameObject("Ranges");
        try
        {
            var random = New("SimulationRandom", 42);
            var division = New("BacteriaDivision", New("BacteriaPhysics", random), null, random);
            Call(division, "SetMutationRanges", Vector2.zero, new Vector2(5, 5));
            for (int team = 0; team < 2; team++)
            {
                var cells = ListOf("Bacterium");
                var parent = TestCell();
                Set(parent, "teamId", team);
                cells.Add(parent);
                Call(division, "StartDivisionAnimation", parent, cells, root.transform);
                Assert.AreEqual(2, cells.Count);
                foreach (var cell in cells)
                foreach (string trait in new[] { "speed", "energyCapacity", "detectionRadius", "divisionChanceMax" })
                {
                    float ratio = (float)Get(cell, trait) / (float)Get(TestCell(), trait);
                    Assert.AreEqual(team * .05f, Mathf.Abs(ratio - 1), .00001f, trait);
                }
            }
        }
        finally { Object.DestroyImmediate(root); }
    }

    [Test]
    public void BothDaughtersInheritIndependentSeededChangesAcrossGenerations()
    {
        var root = new GameObject("Inheritance");
        try
        {
            string[] names = { "speed", "detectionRadius", "energyCapacity", "divisionChanceMax" };
            float[] Traits(object cell) => names.Select(n => (float)Get(cell, n)).ToArray();
            var signs = new int[2, 4];
            List<float> Run()
            {
                var random = New("SimulationRandom", 83);
                var division = New("BacteriaDivision", New("BacteriaPhysics", random), null, random);
                var cells = ListOf("Bacterium");
                cells.Add(TestCell());
                var history = new List<float>();
                for (int generation = 0; generation < 24; generation++)
                {
                    var parent = cells[generation];
                    var before = Traits(parent);
                    Set(parent, "energy", before[2]);
                    Call(division, "StartDivisionAnimation", parent, cells, root.transform);
                    Assert.AreEqual(generation + 2, cells.Count);
                    for (int d = 0; d < 2; d++)
                    {
                        var cell = cells[generation + d];
                        var after = Traits(cell);
                        for (int i = 0; i < names.Length; i++)
                        {
                            float change = after[i] / before[i] - 1f;
                            Assert.That(Mathf.Abs(change), Is.InRange(0f, .100001f), names[i]);
                            signs[d, i] |= change > 0f ? 1 : 2;
                        }
                        history.AddRange(after);
                        Assert.AreEqual(BacteriaEnergySystem.MaintenanceCost(after[0], after[1], after[2], 0f),
                            (float)cell.GetType().GetProperty("TraitCostPerSecond").GetValue(cell), .000001f);
                    }
                    CollectionAssert.AreNotEqual(Traits(parent), Traits(cells[generation + 1]));
                }
                return history;
            }
            CollectionAssert.AreEqual(Run(), Run());
            foreach (int mask in signs) Assert.AreEqual(3, mask);
        }
        finally { Object.DestroyImmediate(root); }
    }

    [Test]
    public void DivisionKeepsZeroTraitsAndCapsProbability()
    {
        var root = new GameObject("Limits");
        try
        {
            var random = New("SimulationRandom", 10);
            var division = New("BacteriaDivision", New("BacteriaPhysics", random), null, random);
            var cells = ListOf("Bacterium");
            var parent = TestCell();
            cells.Add(parent);
            Set(parent, "speed", 0f);
            Set(parent, "divisionChanceMax", 1f);
            Call(division, "StartDivisionAnimation", parent, cells, root.transform);
            Assert.AreEqual(2, cells.Count);
            foreach (var cell in cells)
            {
                Assert.AreEqual(0f, Get(cell, "speed"));
                Assert.That((float)Get(cell, "divisionChanceMax"), Is.InRange(.9f, 1f));
            }
        }
        finally { Object.DestroyImmediate(root); }
    }

    [Test]
    public void OnlySuccessfulDivisionClearsMutagenForBothCells()
    {
        var root = new GameObject("Division test");
        try
        {
            var random = New("SimulationRandom", 42);
            var division = New("BacteriaDivision", New("BacteriaPhysics", random), null, random);
            var cells = ListOf("Bacterium");
            var parent = TestCell();
            cells.Add(parent);
            Consume(parent, true);
            Call(division, "SetMutationRanges", new Vector2(.5f, 2f), Vector2.zero);
            Assert.AreEqual(1.26f, (float)Call(division, "GetDivisionCost", parent), 0.001f);
            Set(parent, "energy", 1f);
            Call(division, "StartDivisionAnimation", parent, cells, root.transform);
            Assert.AreEqual(10f, Get(parent, "mutagenRemaining"));
            Assert.AreEqual(1f, Get(parent, "energy"));
            Assert.AreEqual(1, cells.Count);
            Set(parent, "energy", 74f);
            Set(parent, "divisionChanceMax", 0.1f);
            Call(division, "StartDivisionAnimation", parent, cells, root.transform);
            Assert.AreEqual(2, cells.Count);
            foreach (var cell in cells)
            {
                Assert.AreEqual(24.7975f, (float)Get(cell, "energy"), 0.001f);
                Assert.AreEqual(10.6275f, (float)Get(cell, "divisionMemoryEnergy"), 0.001f);
                Assert.AreEqual(0f, Get(cell, "mutagenRemaining"));
                Assert.That((float)Get(cell, "speed"), Is.InRange(4.9f, 5.1f));
                Assert.That((float)Get(cell, "detectionRadius"), Is.InRange(4.9f, 5.1f));
                Assert.That((float)Get(cell, "energyCapacity"), Is.InRange(98f, 102f));
            }
        }
        finally { Object.DestroyImmediate(root); }
    }

    private static Type GameType(string name) => Type.GetType(name + ", Assembly-CSharp", true);
    private static object New(string name, params object[] args) => Activator.CreateInstance(GameType(name), args);
    private static IList ListOf(string name) => (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(GameType(name)));
    private static object Get(object obj, string name) => obj.GetType().GetField(name).GetValue(obj);
    private static void Set(object obj, string name, object value) => obj.GetType().GetField(name).SetValue(obj, value);
    private static object Call(object obj, string name, params object[] args) =>
        obj.GetType().GetMethod(name, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance).Invoke(obj, args);

    [Test]
    public void SixGreenShapesHaveDifferentOutlinesAndSoftHalos()
    {
        var make = GameType("SimulationWorldFactory").GetMethod("CreateFoodCellSprite", BindingFlags.Static | BindingFlags.NonPublic);
        var outlines = new HashSet<string>();
        for (int i = 0; i < 6; i++)
        {
            var sprite = (Sprite)make.Invoke(null, new object[] { i });
            try
            {
                var pixels = sprite.texture.GetPixels32();
                Assert.IsTrue(pixels.Any(c => c.a > 5 && c.a < 100 && c.g > c.r && c.g > c.b));
                Assert.IsTrue(pixels.Any(c => c.a > 180 && c.g > c.r && c.g > c.b));
                outlines.Add(new string(pixels.Select(c => c.a > 128 ? '#' : '.').ToArray()));
            }
            finally
            {
                Object.DestroyImmediate(sprite.texture);
                Object.DestroyImmediate(sprite);
            }
        }
        Assert.AreEqual(6, outlines.Count);
    }
}
