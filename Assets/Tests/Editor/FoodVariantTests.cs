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
            var panel = (GameObject)Field("inspectPanelGo");
            var inspection = New("BacteriaInspectionSystem", panel, Field("inspectTitleText"), Field("inspectBodyText"),
                Field("inspectActionsRow"), Field("inspectDivideButton"), Field("inspectKillButton"), null, cells, foods, config, null, null);
            string Text(string name) => (string)Field(name).GetType().GetProperty("text").GetValue(Field(name));
            string Body()
            {
                Call(inspection, "Refresh");
                return Text("inspectBodyText");
            }
            Call(inspection, "SelectFood", food);
            Body();
            Assert.AreEqual("Еда", Text("inspectTitleText"));
            Set(food, "isMutagen", true);
            Assert.That(Body(), Does.Contain("+5%").And.Contain("10 с"));
            Assert.AreEqual("Мутаген", Text("inspectTitleText"));
            Call(inspection, "SelectBacterium", cell);
            Assert.That(Body(), Does.Not.Contain("Мутаген"));
            Consume(cell, true);
            Call(cell, "TickMutagen", 3f);
            Assert.That(Body(), Does.Contain("Мутаген").And.Contain($"{7f:F1} с").And.Contain($"{5.25f:F2}"));
            Call(cell, "TickMutagen", 7f);
            Assert.That(Body(), Does.Not.Contain("Мутаген"));
        }
        finally
        {
            Object.DestroyImmediate((GameObject)Field("hudCanvasGo"));
            Object.DestroyImmediate(config);
            Object.DestroyImmediate(host);
        }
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
        foreach (var name in new[] { "speed", "attack", "defense", "detectionRadius" }) Set(cell, name, 5f);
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
        foreach (var name in new[] { "speed", "attack", "defense", "detectionRadius" })
            Assert.AreEqual(5.25f, (float)Get(cell, name), 0.0001f);
        Assert.AreEqual(105f, (float)Get(cell, "energyCapacity"), 0.0001f);
        Consume(cell, false);
        Consume(cell, false);
        Assert.AreEqual(0.042f, (float)Call(cell, "DivisionChance"), 0.00001f);
        Call(cell, "TickMutagen", 1f);
        Assert.AreEqual(100f, Get(cell, "energy"));
        Assert.AreEqual(100f, Get(cell, "energyCapacity"));
        Assert.AreEqual(0.04f, (float)Call(cell, "DivisionChance"), 0.00001f);
        foreach (var name in new[] { "speed", "attack", "defense", "detectionRadius" })
            Assert.AreEqual(5f, Get(cell, name));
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
            Assert.AreEqual(3.2f, (float)Call(division, "GetDivisionCost", parent), 0.001f);
            Set(parent, "energy", 1f);
            Call(division, "StartDivisionAnimation", parent, cells, root.transform);
            Assert.AreEqual(10f, Get(parent, "mutagenRemaining"));
            Set(parent, "energy", 80f);
            Call(division, "StartDivisionAnimation", parent, cells, root.transform);
            Assert.AreEqual(2, cells.Count);
            foreach (var cell in cells)
            {
                Assert.AreEqual(0f, Get(cell, "mutagenRemaining"));
                Assert.AreEqual(5f, Get(cell, "speed"));
                Assert.AreEqual(100f, Get(cell, "energyCapacity"));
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
