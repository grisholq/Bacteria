using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class CellContrastTests
{
    [Test]
    public void FoodGrowsAndSpinsInGameTimeAndRestartsOnReuse()
    {
        var root = new GameObject("Foods");
        try
        {
            Type Model(string name) => Type.GetType(name + ", Assembly-CSharp", true);
            var type = Model("BacteriaRenderSystem");
            var renderer = Activator.CreateInstance(type, null, new Sprite[1], new[] { Color.white },
                null, null, null, root.transform, root.transform);
            System.Collections.IList ListOf(Type t) =>
                (System.Collections.IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(t));
            var foods = ListOf(Model("Food"));
            var cells = ListOf(Model("Bacterium"));
            void Spawn()
            {
                var food = Activator.CreateInstance(Model("Food"));
                food.GetType().GetField("radius").SetValue(food, 1f);
                foods.Add(food);
            }
            void Sync(float time) => type.GetMethod("Sync").Invoke(renderer, new object[] { cells, foods, time });
            Spawn();
            Sync(5f);
            var visual = root.transform.Find("Dot");
            Assert.That(visual.localScale.x, Is.InRange(0.34f, 0.38f));
            Sync(5.2f);
            Assert.That(visual.localScale.x, Is.InRange(1.3f, 1.5f));
            var scale = visual.localScale;
            var angle = visual.localEulerAngles.z;
            Sync(5.2f);
            Assert.AreEqual(scale, visual.localScale);
            Assert.AreEqual(angle, visual.localEulerAngles.z);
            Sync(5.4f);
            Assert.That(visual.localScale.x, Is.InRange(2.31f, 2.49f));
            float turn = Mathf.DeltaAngle(angle, visual.localEulerAngles.z);
            Assert.That(Mathf.Abs(turn), Is.InRange(1.319f, 3.961f));
            Sync(5.6f);
            Assert.AreEqual(2 * turn, Mathf.DeltaAngle(angle, visual.localEulerAngles.z), 0.001f);
            foods.Clear();
            Spawn();
            Sync(6f);
            Assert.That(visual.localScale.x, Is.InRange(0.34f, 0.38f));
            Assert.AreEqual(0f, visual.localEulerAngles.z, 0.001f);
        }
        finally { Object.DestroyImmediate(root); }
    }

    [Test]
    public void PartialEnergyAndDamageEndWithFlatEdges()
    {
        var root = new GameObject("Cells");
        var sprites = new HashSet<Sprite>();
        Texture2D texture = null;
        try
        {
            Type Model(string name) => Type.GetType(name + ", Assembly-CSharp", true);
            var type = Model("BacteriaRenderSystem");
            var renderer = Activator.CreateInstance(type, null, null, null, new Dictionary<string, Sprite>(),
                null, null, root.transform, root.transform);
            var cell = Activator.CreateInstance(Model("Bacterium"));
            void Set(string name, float value) => cell.GetType().GetField(name).SetValue(cell, value);
            System.Collections.IList ListOf(Type t) =>
                (System.Collections.IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(t));
            var cells = ListOf(cell.GetType());
            cells.Add(cell);
            var foods = ListOf(Model("Food"));
            void Sync() => type.GetMethod("Sync").Invoke(renderer, new object[] { cells, foods, 0f });
            Set("energyCapacity", 100f);
            Set("energyBeforeHit", 100f);
            Set("visualDamagePopupTimer", 0.35f);
            Sync();
            SpriteRenderer Bar(string part) => root.transform.Find("DamageBar" + part).GetComponent<SpriteRenderer>();
            var fill = Bar("Fill");
            var ghost = Bar("Ghost");
            var pill = Bar("Bg").sprite;
            sprites.Add(pill);
            texture = pill.texture;
            Assert.IsFalse(fill.enabled);
            var left = ghost.sprite;
            sprites.Add(left);
            float radius = pill.rect.height / 2f;
            Assert.AreEqual(0f, left.rect.xMin);
            Assert.LessOrEqual(left.rect.xMax, pill.rect.xMax - radius);
            foreach (float energy in new[] { 2f, 50f, 98f })
            {
                Set("energy", energy);
                Sync();
                sprites.Add(fill.sprite);
                sprites.Add(ghost.sprite);
                Assert.IsTrue(fill.enabled && ghost.enabled);
                Assert.AreEqual(fill.bounds.max.x, ghost.bounds.min.x, 0.00001f);
                Assert.AreSame(texture, fill.sprite.texture);
                Assert.AreSame(texture, ghost.sprite.texture);
                Assert.AreSame(left, fill.sprite);
                Assert.GreaterOrEqual(ghost.sprite.rect.xMin, radius);
                Assert.LessOrEqual(ghost.sprite.rect.xMax, pill.rect.xMax - radius);
            }
            Set("energy", 50f);
            Set("energyBeforeHit", 50f);
            Sync();
            Assert.IsFalse(ghost.enabled);
            Assert.AreSame(left, fill.sprite);
            Set("energy", 100f);
            Sync();
            Assert.IsFalse(ghost.enabled);
            Assert.AreSame(pill, fill.sprite);
        }
        finally
        {
            Object.DestroyImmediate(root);
            foreach (var sprite in sprites) Object.DestroyImmediate(sprite);
            Object.DestroyImmediate(texture);
        }
    }

    [TestCase("player")]
    [TestCase("enemy")]
    public void CoreShowsEnergyAndMovesInsideCell(string species)
    {
        var root = new GameObject("Cells");
        var sprites = new HashSet<Sprite>();
        try
        {
            var factoryType = Type.GetType("SimulationWorldFactory, Assembly-CSharp", true);
            var factory = Activator.CreateInstance(factoryType, root.transform, new Rect(-25, -25, 50, 50));
            object Get(string name) => factoryType.GetProperty(name).GetValue(factory);
            var cells = (Dictionary<string, Sprite>)Get("CellSprites");
            sprites.UnionWith(cells.Values);
            sprites.UnionWith((Sprite[])Get("FoodSprites"));
            sprites.Add((Sprite)Get("DotSprite"));
            sprites.Add((Sprite)Get("CoreSprite"));
            foreach (var r in root.GetComponentsInChildren<SpriteRenderer>()) sprites.Add(r.sprite);
            var renderType = Type.GetType("BacteriaRenderSystem, Assembly-CSharp", true);
            var renderer = Activator.CreateInstance(renderType, Get("DotSprite"), Get("FoodSprites"),
                Get("FoodColors"), cells, Get("CoreSprite"), null, Get("CellsRoot"), Get("FoodsRoot"));
            var bacteriumType = Type.GetType("Bacterium, Assembly-CSharp", true);
            var cell = Activator.CreateInstance(bacteriumType);
            void Set(string name, object value) => bacteriumType.GetField(name).SetValue(cell, value);
            var bacteria = (System.Collections.IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(bacteriumType));
            var foods = Activator.CreateInstance(typeof(List<>).MakeGenericType(Type.GetType("Food, Assembly-CSharp", true)));
            bacteria.Add(cell);
            Set("speciesId", species);
            Set("isEnemy", species == "enemy");
            Set("baseColor", Color.white);
            Set("energyCapacity", 100f);
            Set("energy", 10f);
            void Sync(float time) => renderType.GetMethod("Sync").Invoke(renderer, new object[] { bacteria, foods, time });
            Sync(0f);
            var body = root.transform.Find("CellsRoot").GetComponentInChildren<SpriteRenderer>();
            var core = root.transform.Find("CellsRoot/Core").GetComponent<SpriteRenderer>();
            sprites.Add(core.sprite);
            Assert.AreNotSame(body.sprite, core.sprite);
            Assert.AreEqual(0, core.sprite.texture.GetPixel(0, 0).a);
            float low = core.color.grayscale;
            Vector3 start = core.transform.position;
            Set("energy", 50f);
            Sync(1f);
            float medium = core.color.grayscale;
            Set("energy", 90f);
            Sync(2f);
            Assert.Greater(medium, low);
            Assert.Greater(core.color.grayscale, medium);
            Assert.AreNotEqual(start, core.transform.position);
            Assert.Less(core.transform.position.magnitude, 0.08f);
            float Length(Vector3 axis) => body.transform.TransformVector(axis).magnitude;
            float diameter = Length(Vector3.right);
            Assert.AreEqual(diameter, Length(Vector3.up), 0.0001f);
            Set("vel", Vector2.right);
            Sync(2f);
            Assert.AreEqual(diameter, Length(Vector3.right), 0.0001f);
            foreach (Vector2 direction in new[] { Vector2.up, Vector2.left, new Vector2(1, 1).normalized })
            {
                Set("vel", direction * 2f);
                Sync(2f);
                Assert.AreEqual(1.06f * diameter, Length(direction), 0.0001f);
                Assert.AreEqual(diameter, Length(Vector2.Perpendicular(direction)), 0.0001f);
                Assert.Greater(body.transform.right.x, 0.9999f);
                Assert.Greater(core.transform.right.x, 0.9999f);
                Assert.Greater(Vector3.Dot(body.transform.TransformVector(direction).normalized, direction), 0.9999f);
            }
            Set("vel", Vector2.right * 10f);
            Sync(2f);
            Assert.AreEqual(diameter * 1.06f, Length(Vector3.right), 0.0001f);
            Set("vel", Vector2.zero);
            Set("wanderAngle", 2f);
            Sync(2f);
            Assert.AreEqual(diameter, Length(Vector3.right), 0.0001f);
            Assert.Greater(body.transform.right.x, 0.9999f);
            Set("animState", Enum.Parse(bacteriumType.GetField("animState").FieldType, "Dying"));
            Set("animTimer", 0.25f);
            Set("visualAnimTimer", 0.25f);
            Set("animScale", 0.5f);
            Sync(2f);
            Assert.AreEqual(body.color.a, core.color.a, 0.001f);
            Assert.AreEqual(0.5f, body.color.a, 0.001f);
            Set("animState", Enum.Parse(bacteriumType.GetField("animState").FieldType, "None"));
            Set("mutagenRemaining", 10f);
            Sync(3f);
            var glow = root.transform.Find("CellsRoot/Shape/MutagenGlow");
            Assert.IsNotNull(glow);
            Assert.IsTrue(glow.GetComponent<SpriteRenderer>().enabled);
            Set("mutagenRemaining", 0f);
            Sync(4f);
            Assert.IsFalse(glow.GetComponent<SpriteRenderer>().enabled);
            Set("age", 5f);
            Set("fat", 100f);
            float Size(float energy, float capacity = 100f, float dt = 1f)
            {
                Set("energyCapacity", capacity);
                Set("energy", energy);
                bacteriumType.GetMethod("TickVisualTimers").Invoke(cell, new object[] { dt });
                Sync(4f);
                return Length(Vector3.right);
            }
            float baseline = Size(10);
            Assert.AreEqual(baseline, Size(25), .0001f);
            Assert.That(Size(100, dt: .1f), Is.GreaterThan(baseline).And.LessThan(1.3f * baseline));
            Assert.AreEqual(baseline * 1.3f, Size(100), .0001f);
            Assert.AreEqual(baseline * 1.3f, Size(110), .0001f);
            Assert.AreEqual(baseline * 1.2f, Size(75), .0001f);
            Assert.AreEqual(baseline * 1.1f, Size(50), .0001f);
            Assert.AreEqual(baseline * 1.1f, Size(100, 200), .0001f);
            Assert.AreEqual(baseline, Size(0, 0), .0001f);
            bacteriumType.GetMethod("SetLifeLimit").Invoke(cell, new object[] { 300, 1f });
            bacteriumType.GetMethod("AdvanceAge").Invoke(cell, new object[] { 150f });
            Set("age", 5f); // Keep the same pulse phase for the diameter comparison.
            Assert.AreEqual(baseline * 1.69f, Size(130), .0001f);
            Set("visualDamagePopupTimer", .35f);
            Set("visualEatingPulse", 1f);
            Set("visualDamageFlashTimer", .18f);
            Set("impactNormal", Vector2.right);
            Sync(4f);
            var bar = root.transform.Find("CellsRoot/DamageBarBg").GetComponent<SpriteRenderer>();
            Assert.Greater(bar.bounds.min.y, body.bounds.max.y);
            var foodSprites = (Sprite[])Get("FoodSprites");
            Assert.AreEqual(7, foodSprites.Length);
            var bonus = foodSprites[6].texture.GetPixels32();
            Assert.IsTrue(Array.Exists(bonus, c => c.a > 180 && c.b > c.g && c.r > c.g));
            Assert.IsTrue(Array.Exists(bonus, c => c.a > 180 && c.r > c.b && c.g > c.b));
        }
        finally
        {
            Object.DestroyImmediate(root);
            foreach (var sprite in sprites)
            {
                if (sprite == null) continue;
                Object.DestroyImmediate(sprite.texture);
                Object.DestroyImmediate(sprite);
            }
        }
    }

    [Test]
    public void ExpandedWorldKeepsOriginalSpawnArea()
    {
        var host = new GameObject("Map");
        host.SetActive(false);
        try
        {
            var sim = host.AddComponent(Type.GetType("BacteriaSim, Assembly-CSharp", true));
            object mapObj = sim.GetType().GetField("map",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(sim);
            Rect bounds = (Rect)mapObj.GetType().GetProperty("Bounds").GetValue(mapObj);
            Rect spawn = (Rect)mapObj.GetType().GetProperty("SpawnArea").GetValue(mapObj);
            Assert.AreEqual(new Rect(-6.25f, -6.25f, 12.5f, 12.5f), bounds);
            Assert.AreEqual(new Rect(-2.5f, -2.5f, 5f, 5f), spawn);
        }
        finally
        {
            Object.DestroyImmediate(host);
        }
    }
}
