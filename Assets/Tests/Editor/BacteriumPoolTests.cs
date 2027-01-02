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

    [TestCase(0)]
    [TestCase(1)]
    public void AgeGrowthPreservesCostsAndBirthTraits(int team)
    {
        var cell = New("Bacterium");
        Spawn(cell, team);
        float Stat(string name) => (float)cell.GetType().GetProperty(name).GetValue(cell);
        float cost = Stat("TraitCostPerSecond");
        Call(cell, "SetLifeLimit", 300, 1f);
        Assert.AreEqual(1f, Stat("AgeFactor"));
        Call(cell, "AdvanceAge", 75f);
        Assert.AreEqual(1.15f, Stat("AgeFactor"), .0001f);
        Call(cell, "AdvanceAge", 75f);
        Assert.AreEqual(2.6f, Stat("EffectiveSpeed"), .0001f);
        Assert.AreEqual(5.2f, Stat("EffectiveRadius"), .0001f);
        Assert.AreEqual(130f, Stat("EffectiveCapacity"), .0001f);
        Assert.AreEqual(100f, Get(cell, "energy"));
        Assert.AreEqual(cost, Stat("TraitCostPerSecond"));
        var food = New("Food");
        Set(food, "amount", 30f);
        Call(cell, "Consume", food, 1f);
        Assert.AreEqual(130f, (float)Get(cell, "energy"), .001f);
        Assert.AreEqual(.104f, (float)Call(cell, "DivisionChance"), .0001f);
        Set(food, "isMutagen", true);
        Call(cell, "Consume", food, 1f);
        Call(cell, "AdvanceAge", 60f);
        Call(cell, "TickMutagen", 11f);
        Assert.AreEqual(130f, (float)Get(cell, "energy"), .001f);
        Assert.AreEqual(1.3f, Stat("AgeFactor"), .0001f);
        var root = new GameObject("Age test");
        try
        {
            var random = New("SimulationRandom", 7);
            var division = New("BacteriaDivision", New("BacteriaPhysics", random), null, random);
            Call(division, "SetMutationRanges", Vector2.zero, Vector2.zero);
            var cells = ListOf("Bacterium");
            cells.Add(cell);
            Call(division, "StartDivisionAnimation", cell, cells, root.transform);
            Assert.AreEqual(210f, Get(cell, "age"));
            Assert.AreEqual(0f, Get(cells[1], "age"));
            Assert.AreEqual(100f, Get(cells[1], "energyCapacity"));
            Assert.AreEqual(2f, Get(cells[1], "speed"));
            Assert.AreEqual(300, Get(cells[1], "lifeLimit"));
        }
        finally { Object.DestroyImmediate(root); }
    }

    [Test]
    public void OldAgeRespectsPauseRandomThresholdAndHardLimit()
    {
        var cell = New("Bacterium");
        foreach (float step in new[] { 1f, 10f, 60f })
        {
            Spawn(cell);
            Call(cell, "SetLifeLimit", 300, .125f);
            Assert.IsFalse((bool)Call(cell, "AdvanceAge", 0f));
            for (float time = step; time < 240; time += step)
                Assert.IsFalse((bool)Call(cell, "AdvanceAge", step));
            Assert.IsTrue((bool)Call(cell, "AdvanceAge", step));
        }
        Spawn(cell);
        Call(cell, "SetLifeLimit", 300, 1f);
        Assert.IsFalse((bool)Call(cell, "AdvanceAge", 299f));
        Assert.IsTrue((bool)Call(cell, "AdvanceAge", 5f));
        Assert.AreEqual(300f, Get(cell, "age"));
        Spawn(cell);
        Assert.AreEqual(0, Get(cell, "lifeLimit"));
        Assert.IsFalse((bool)Call(cell, "AdvanceAge", 4000f));
    }

    [Test]
    public void DominanceBarUsesLivingCountsAndHandlesExtinction()
    {
        var hud = new GameObject("HUD", typeof(RectTransform));
        try
        {
            var view = New("DominanceView", hud.transform, null);
            var panel = hud.transform.Find("Population");
            string Label(string name) => panel.Find(name).GetComponent<UnityEngine.UI.Text>().text;
            var left = (RectTransform)panel.Find("Track/Player");
            var right = (RectTransform)panel.Find("Track/Enemy");
            Assert.AreEqual(.9f, panel.localScale.x);
            Call(view, "Show", 10, 10);
            Call(view, "Tick", 30, 10, .1f);
            Assert.That(int.Parse(Label("PlayerCount")), Is.InRange(11, 29));
            Assert.AreEqual("10", Label("EnemyCount"));
            float split = left.anchorMax.x;
            Assert.That(split, Is.GreaterThan(.5f).And.LessThan(.75f));
            Call(view, "Tick", 0, 10, 0f);
            Assert.AreEqual(split, left.anchorMax.x);
            Call(view, "Tick", 0, 10, .31f);
            Assert.AreEqual("0", Label("PlayerCount"));
            Assert.AreEqual("100%", Label("EnemyShare"));
            Call(view, "Tick", 0, 0, .1f);
            Assert.That(right.anchorMin.x, Is.GreaterThan(0f).And.LessThan(1f));
            Call(view, "Tick", 0, 0, .31f);
            Assert.AreEqual("—", Label("EnemyShare"));
            Call(view, "Show", 1248, 864);
            Assert.AreEqual("1248", Label("PlayerCount"));
            Assert.AreEqual("864", Label("EnemyCount"));
            Assert.AreEqual("59%", Label("PlayerShare"));
            Assert.AreEqual("41%", Label("EnemyShare"));
            Assert.AreEqual(1248f / 2112, left.anchorMax.x, .0001f);
            Assert.AreEqual(left.anchorMax.x, right.anchorMin.x);
            Call(view, "Show", 1, 1);
            Assert.AreEqual(.5f, left.anchorMax.x);
            Call(view, "Show", 1, 999);
            Assert.AreEqual("<1%", Label("PlayerShare"));
            Assert.AreEqual(">99%", Label("EnemyShare"));
            Call(view, "Show", 0, 7);
            Assert.AreEqual("100%", Label("EnemyShare"));
            Assert.AreEqual(0, right.anchorMin.x);
            Call(view, "Show", 7, 0);
            Assert.AreEqual(1, left.anchorMax.x);
            Call(view, "Show", 0, 0);
            Assert.AreEqual("—", Label("PlayerShare"));
            Assert.AreEqual("—", Label("EnemyShare"));
            Assert.AreEqual(0, left.anchorMax.x);
            Assert.AreEqual(1, right.anchorMin.x);
            foreach (var graphic in panel.GetComponentsInChildren<UnityEngine.UI.Graphic>(true))
                Assert.IsFalse(graphic.raycastTarget);
        }
        finally { Object.DestroyImmediate(hud); }
    }

    [Test]
    public void ColonyScalesComparePermanentTraitsAndFollowSelection()
    {
        var hud = new GameObject("HUD", typeof(RectTransform));
        try
        {
            var canvas = (RectTransform)hud.transform;
            canvas.sizeDelta = new Vector2(1920, 1080);
            var view = New("ColonyTraitsView", canvas);
            var cells = ListOf("Bacterium");
            var a = New("Bacterium");
            var b = New("Bacterium");
            var rival = New("Bacterium");
            Spawn(a);
            Spawn(b);
            Spawn(rival, 1);
            cells.Add(a);
            cells.Add(b);
            cells.Add(rival);
            Set(b, "energy", 9f);
            Call(b, "UpdateEnergyMode", Resources.Load("Simulation/BalanceConfig"));
            Set(b, "speed", 2.4f);
            var bonus = New("Food");
            Set(bonus, "isMutagen", true);
            Call(a, "Consume", bonus, 1f);
            var start = new Vector4(2, 4, 100, 8);
            Call(view, "Reset", start, new Vector4(3, 4, 120, 6));
            Call(view, "Tick", 0f, cells, rival);
            var panel = (RectTransform)canvas.Find("ColonyTraits");
            var toggle = canvas.Find("ColonyTraitsButton");
            Assert.IsNotNull(toggle);
            var button = toggle.GetComponent<UnityEngine.UI.Button>();
            Assert.IsTrue(panel.gameObject.activeSelf);
            button.onClick.Invoke();
            Call(view, "Tick", 1f, cells, rival);
            Assert.IsFalse(panel.gameObject.activeSelf);
            Assert.IsTrue(toggle.gameObject.activeInHierarchy);
            Assert.AreEqual("Показать эволюцию", button.GetComponentInChildren<UnityEngine.UI.Text>().text);
            button.onClick.Invoke();
            Assert.IsTrue(panel.gameObject.activeSelf);
            Assert.AreEqual("Скрыть эволюцию", button.GetComponentInChildren<UnityEngine.UI.Text>().text);
            RectTransform Part(string path) => (RectTransform)panel.Find(path);
            string Label(string path) => Part(path).GetComponent<UnityEngine.UI.Text>().text;
            Assert.AreEqual(new Vector2(1, .5f), panel.anchorMax);
            Assert.Greater(540 - panel.rect.height / 2, 294);
            foreach (int height in new[] { 720, 1080, 1440 })
            {
                float scale = height / 1080f;
                Assert.Greater(height * .5f - panel.rect.height * scale / 2, 294 * scale);
                Assert.Less(height * .5f + panel.rect.height * scale / 2, height - 68 * scale);
            }
            canvas.sizeDelta = new Vector2(720, 1080);
            Call(view, "Tick", 0f, cells, rival);
            Assert.Greater(540 + panel.anchoredPosition.y - panel.rect.height * panel.localScale.y / 2, 712);
            var rect = (RectTransform)toggle;
            Assert.Greater(rect.anchoredPosition.y, panel.anchoredPosition.y + panel.rect.height * panel.localScale.y / 2);
            Assert.Less(rect.anchoredPosition.y + rect.rect.height * rect.localScale.y, 540 - 68);
            canvas.sizeDelta = new Vector2(1920, 1080);
            foreach (var graphic in panel.GetComponentsInChildren<UnityEngine.UI.Graphic>(true))
                Assert.IsFalse(graphic.raycastTarget);
            Assert.AreEqual(2.2f.ToString("F2"), Label("Player/Speed/Mean"));
            Assert.AreEqual(2f.ToString("F2"), Label("Enemy/Speed/Mean"));
            Assert.AreEqual($"старт {120f:F2}", Label("Enemy/Capacity/Start"));
            Assert.AreEqual(8f.ToString("F2") + "%", Label("Enemy/Chance/Selected"));
            Assert.IsFalse(Part("Player/Speed/Ring").gameObject.activeSelf);
            Assert.IsTrue(Part("Enemy/Speed/Ring").gameObject.activeSelf);
            Assert.AreEqual(Part("Enemy/Speed/Dot").anchoredPosition, Part("Enemy/Speed/Ring").anchoredPosition);
            Assert.Greater(Part("Enemy/Speed/Mean").anchoredPosition.y, Part("Enemy/Speed/Selected").anchoredPosition.y);
            Call(view, "Tick", 0f, cells, a);
            Assert.AreEqual(2f.ToString("F2"), Label("Player/Speed/Selected"));
            Assert.IsFalse(Part("Enemy/Speed/Ring").gameObject.activeSelf);
            Set(a, "energy", 0f);
            Set(rival, "energy", 0f);
            Call(view, "Tick", .5f, cells, null);
            Assert.AreEqual(2.4f.ToString("F2"), Label("Player/Speed/Mean"));
            Assert.AreEqual("—", Label("Enemy/Speed/Mean"));
            Assert.IsFalse(Part("Player/Speed/Ring").gameObject.activeSelf);
            Spawn(rival, 1);
            Call(view, "Reset", start, start);
            Call(view, "Tick", 0f, cells, null);
            Assert.AreEqual($"старт {100f:F2}", Label("Enemy/Capacity/Start"));
            Assert.AreEqual(2f.ToString("F2"), Label("Enemy/Speed/Mean"));
        }
        finally { Object.DestroyImmediate(hud); }
    }

    [Test]
    public void FoodMapShowsAvailableMealsAndClippedEdgesOnlyWhileOpen()
    {
        var config = ScriptableObject.CreateInstance(Model("BalanceConfig"));
        var world = new GameObject("World");
        var hud = new GameObject("HUD", typeof(RectTransform));
        IDisposable overlay = null;
        try
        {
            var foods = ListOf("Food");
            var map = New("SimulationMap", 12f);
            var system = New("BacteriaFoodSystem", foods, new Sprite[7], map, config, New("SimulationRandom", 1));
            overlay = (IDisposable)New("FoodMap", hud.transform, world.transform, map, system);
            var button = hud.transform.Find("FoodMapButton").GetComponent<UnityEngine.UI.Button>();
            var legend = button.transform.Find("Legend").gameObject;
            Assert.IsFalse(legend.activeInHierarchy);
            foreach (int width in new[] { 320, 768, 1024, 1440 })
            {
                ((RectTransform)hud.transform).sizeDelta = new Vector2(width, 1080);
                Call(overlay, "Tick", 0f);
                var rect = (RectTransform)button.transform;
                Assert.Greater(rect.anchoredPosition.y, (width < 836 ? 480 : 62) + 46 + 34);
                Assert.LessOrEqual(((RectTransform)legend.transform).rect.width - rect.anchoredPosition.x, width);
            }
            void Add(float x, bool mutagen = false, long eaten = 0)
            {
                var meal = New("Food");
                Set(meal, "pos", new Vector2(x, -4));
                Set(meal, "amount", 10f);
                Set(meal, "isMutagen", mutagen);
                Set(meal, "eaterId", eaten);
                foods.Add(meal);
            }
            Add(-4);
            Add(-4, true);
            Add(-4, false, 1);
            Add(5);
            Add(5);
            button.onClick.Invoke();
            Assert.IsTrue(legend.activeInHierarchy);
            var layer = world.GetComponentInChildren<SpriteRenderer>();
            Assert.AreEqual(12f, layer.bounds.size.x, 0.01f);
            var image = layer.sprite.texture;
            Color Sample(float x) => image.GetPixel((int)(image.width * x), image.height / 5);
            var low = Sample(0.15f);
            Assert.Greater(low.r, low.g);
            Assert.Greater(Sample(0.92f).g, Sample(0.92f).r);
            Assert.Less(Sample(0.55f).a, low.a);
            Add(-4);
            Add(-4);
            Call(overlay, "Tick", 0.25f);
            Assert.AreEqual(low, Sample(0.15f));
            Call(overlay, "Tick", 0.5f);
            Assert.Greater(Sample(0.15f).g, Sample(0.15f).r);
            int Stripes()
            {
                int dark = 0;
                for (int x = 30; x < 170; x++)
                    if (image.GetPixel(x, 50).r < 0.08f) dark++;
                return dark;
            }
            Assert.AreEqual(0, Stripes());
            for (int i = 1; i <= 20; i++)
            {
                Add(-4);
                Call(system, "ConsumeFood", foods[foods.Count - 1]);
                if (i != 12 && i != 20) continue;
                Call(overlay, "Tick", 0.5f);
                Assert.AreEqual(i == 12 ? 20 : 46, Stripes(), 2);
            }
            button.onClick.Invoke();
            Assert.IsFalse(layer.enabled);
            button.onClick.Invoke();
            Call(overlay, "Hide");
            Assert.IsFalse(layer.enabled);
            Assert.IsFalse(legend.activeInHierarchy);
        }
        finally
        {
            overlay?.Dispose();
            Object.DestroyImmediate(world);
            Object.DestroyImmediate(hud);
            Object.DestroyImmediate(config);
        }
    }

    [Test]
    public void GameBalanceDisablesBothSporeSources()
    {
        var config = Resources.Load("Simulation/BalanceConfig");
        Assert.AreEqual(0f, Get(config, "starvationSporeChance"));
        Assert.AreEqual(0f, Get(config, "combatSporeChance"));
    }

    [Test]
    public void OnlyOneSporeCanConsumeThreeMealsAndEnemiesBlockGrowth()
    {
        var config = ScriptableObject.CreateInstance(Model("BalanceConfig"));
        try
        {
            var cells = ListOf("Bacterium");
            var foods = ListOf("Food");
            var rng = New("SimulationRandom", 1);
            var food = New("BacteriaFoodSystem", foods, new Sprite[7], New("SimulationMap"), config, rng);
            var spores = New("SporeSystem", config, rng, food, cells);
            var host = new GameObject("Germination");
            host.SetActive(false);
            try
            {
                var sim = host.AddComponent(Model("BacteriaSim"));
                FieldInfo Field(string name) => sim.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance);
                Field("physics").SetValue(sim, New("BacteriaPhysics", rng));
                Field("worldFactory").SetValue(sim, New("SimulationWorldFactory", host.transform, new Rect(-10, -10, 20, 20)));
                Field("simulationRandom").SetValue(sim, rng);
                Field("movement").SetValue(sim, New("BacteriaMovement"));
                Field("spores").SetValue(sim, spores);
                var germinated = spores.GetType().GetEvent("Germinated");
                germinated.AddEventHandler(spores, Delegate.CreateDelegate(germinated.EventHandlerType, sim,
                    sim.GetType().GetMethod("Germinate", BindingFlags.Instance | BindingFlags.NonPublic)));
                var parent = New("Bacterium");
                Spawn(parent);
                Set(parent, "detectionRadius", 4.03f);
                Set(parent, "divisionChanceMax", 0.081f);
                var bonus = New("Food");
                Set(bonus, "isMutagen", true);
                Call(parent, "Consume", bonus, 1f);
                Set(config, "starvationSporeChance", 1f);
                Set(config, "combatSporeChance", 0f);
                Call(spores, "Drop", parent, true);
                Assert.AreEqual(0, Call(spores, "Count", 0));
                Call(spores, "Drop", parent, false);
                Call(spores, "Drop", parent, false);
                Spawn(parent, 1);
                for (int i = 0; i < 3; i++)
                {
                    Call(food, "AddFood", Vector2.one, 10f);
                    Set(foods[i], "isMutagen", false);
                    Set(foods[i], "amount", 10f);
                }
                Call(spores, "Tick", 14f);
                Assert.AreEqual(2, Call(spores, "Count", 0));
                cells.Add(parent);
                Call(spores, "Tick", 2f);
                Assert.AreEqual(3, foods.Count);
                cells.Clear();
                Call(spores, "Tick", 1f);
                Assert.AreEqual(0, foods.Count);
                Assert.AreEqual(1, Call(spores, "Count", 0));
                Assert.AreEqual(0.85f, (float)Call(food, "FertilityAt", Vector2.one), 0.001f);
                Call(spores, "Tick", 164f);
                Assert.AreEqual(0, Call(spores, "Count", 0));
                var newborn = ((IList)Field("bacteria").GetValue(sim))[0];
                Assert.AreEqual(30f, Get(newborn, "energy"));
                Assert.AreEqual(100f, Get(newborn, "energyCapacity"));
                Assert.AreEqual(2f, Get(newborn, "speed"));
                Assert.AreEqual(4.03f, Get(newborn, "detectionRadius"));
                Assert.AreEqual(0.081f, Get(newborn, "divisionChanceMax"));
                Assert.AreEqual((1, 0, 0), Call(sim, "Population", 0));
            }
            finally { Object.DestroyImmediate(host); }
        }
        finally { Object.DestroyImmediate(config); }
    }

    [Test]
    public void NormalAndEconomyDrainMatchPreview()
    {
        var config = ScriptableObject.CreateInstance(Model("BalanceConfig"));
        try
        {
            var cell = New("Bacterium");
            Call(cell, "Initialize", Vector2.zero, 0, false, "test", Color.red, 2f, 120f, 3f, 0.04f, 0f, 1f);
            float preview = BacteriaEnergySystem.MaintenanceCost(2f, 3f, 120f, 0.7f);
            Assert.AreEqual(preview, (float)Call(cell, "MaintenancePerSecond", config), 0.00001f);
            Set(cell, "energy", 9f);
            Call(cell, "UpdateEnergyMode", config);
            float saved = (0.64f * 0.7f + 0.315f * 0.5f) * BacteriaEnergySystem.CostMultiplier;
            Assert.AreEqual(preview - saved, (float)Call(cell, "MaintenancePerSecond", config), 0.00001f);
            Set(cell, "energy", 24f);
            Call(cell, "UpdateEnergyMode", config);
            Assert.AreEqual(preview, (float)Call(cell, "MaintenancePerSecond", config), 0.00001f);
        }
        finally { Object.DestroyImmediate(config); }
    }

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
        var pursuer = observer.GetType().GetProperty("Pursuer");
        pursuer.SetValue(observer, enemy);
        Assert.AreSame(enemy, target.GetValue(observer));
        Spawn(enemy, 1);
        Assert.IsNull(target.GetValue(observer));
        Assert.IsNull(pursuer.GetValue(observer));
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
            Set(child, "speed", 10f);
            Set(child, "fat", 80f);
            Call(physics, "AttachBacteriumBody", child, Vector2.zero, root.transform, cells, null);
            var rb = (Rigidbody2D)Get(child, "rb");
            Call(physics, "ReleaseBacterium", child);
            var division = New("BacteriaDivision", physics, null, random);
            Call(division, "StartDivisionAnimation", parent, cells, root.transform);
            Assert.AreSame(child, cells[1]);
            Assert.That((float)Get(child, "speed"), Is.InRange(1.8f, 2.2f));
            Assert.AreNotEqual(2f, Get(child, "speed"));
            Assert.AreEqual(id, Get(parent, "lifeId"));
            Assert.AreNotEqual(id, Get(child, "lifeId"));
            Assert.AreEqual(0f, Get(child, "fat"));
            Assert.AreEqual((float)Get(parent, "energy") * .7f, (float)Get(child, "energy"), .0001f);
            Assert.AreEqual(0, Get(child, "teamId"));
            Assert.AreEqual(2.5f, rb.linearVelocity.magnitude, 0.001f);
            Assert.AreEqual(1, root.transform.childCount);
        }
        finally { Object.DestroyImmediate(root); }
    }

    [TestCase(false)]
    [TestCase(true)]
    public void DeathReleasesClaimBeforeAnimationAndReturnsCellAfterDrop(bool oldAge)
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
            Field("spores").SetValue(sim, New("SporeSystem", config, random, foodSystem, cells));
            var cell = Call(physics, "RentBacterium");
            Spawn(cell);
            Call(physics, "AttachBacteriumBody", cell, Vector2.one, root.transform, cells, sim);
            Call(sim, "AddBacterium", cell);
            Assert.AreEqual((1, 0, 0), Call(sim, "Population", 0));
            Set(cell, "energy", 9f);
            Call(cell, "UpdateEnergyMode", config);
            Assert.AreEqual((1, 1, 0), Call(sim, "Population", 0));
            Set(cell, "divisionMemoryEnergy", 12f);
            var target = New("Food");
            var claims = (IList)Get(target, "claimants");
            Set(cell, "targetFood", target);
            claims.Add(cell);
            if (oldAge)
            {
                Call(cell, "SetLifeLimit", 10, 1f);
                Call(sim, "UpdateBacteria", 10f);
                Assert.AreEqual(10f, Get(cell, "age"));
            }
            else Call(lifecycle, "StartDeath", cell);
            Assert.IsEmpty(claims);
            Call(sim, "UpdateBacteria", 0.25f);
            Assert.AreEqual(1, cells.Count);
            Assert.AreEqual(1, Call(sim, "TeamCount", 0));
            Assert.AreEqual((0, 0, 0), Call(sim, "Population", 0));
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
