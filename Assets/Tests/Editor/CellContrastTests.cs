using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public class CellContrastTests
{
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
    public void LivingLayersDriftWithDepthAndGlowOnlyAroundGroups()
    {
        var type = Type.GetType("LivingBackground, Assembly-CSharp", true);
        var food = Type.GetType("Food, Assembly-CSharp", true);
        var foods = (System.Collections.IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(food));
        var root = new GameObject("Backdrop");
        var layer = Activator.CreateInstance(type, new object[] { root.transform });
        try
        {
            void Tick(float time, float x) => type.GetMethod("Tick").Invoke(layer,
                new object[] { time, new Vector2(x, 0), foods });
            foods.Add(Activator.CreateInstance(food));
            Tick(0, 0);
            var far = root.transform.Find("Distant");
            var near = root.transform.Find("Plankton");
            var mote = near.GetChild(0);
            Vector3 start = mote.localPosition;
            Tick(0, 5);
            Assert.Greater(far.position.x, near.position.x);
            Assert.AreEqual(start, mote.localPosition);
            var nutrients = root.transform.Find("Nutrients");
            Assert.IsFalse(Array.Exists(nutrients.GetComponentsInChildren<SpriteRenderer>(), r => r.enabled));
            for (int i = 0; i < 6; i++) foods.Add(Activator.CreateInstance(food));
            Tick(2, 5);
            Assert.AreNotEqual(start, mote.localPosition);
            var glow = Array.Find(nutrients.GetComponentsInChildren<SpriteRenderer>(), r => r.enabled);
            Assert.IsNotNull(glow);
            Assert.Less(glow.transform.localPosition.sqrMagnitude, 1f);
            foods.Clear();
            Tick(5, 5);
            Assert.IsFalse(glow.enabled);
            foreach (float x in new[] { 36f, 56f })
            {
                for (int i = 0; i < 4; i++)
                {
                    var piece = Activator.CreateInstance(food);
                    food.GetField("pos").SetValue(piece, new Vector2(x, 48f));
                    foods.Add(piece);
                }
            }
            Tick(7, 48);
            Assert.AreEqual(2, Array.FindAll(nutrients.GetComponentsInChildren<SpriteRenderer>(), r => r.enabled).Length);
            foods.Clear();
            foreach (float x in new[] { 1.8f, 1.95f, 2.1f })
            {
                var piece = Activator.CreateInstance(food);
                food.GetField("pos").SetValue(piece, new Vector2(x, 2));
                foods.Add(piece);
            }
            Tick(10, 0);
            Assert.IsTrue(Array.Exists(nutrients.GetComponentsInChildren<SpriteRenderer>(),
                r => r.enabled && Vector2.Distance(r.transform.position, new Vector2(2, 2)) < 0.3f));
        }
        finally
        {
            Object.DestroyImmediate(root);
            ((IDisposable)layer).Dispose();
        }
    }

    [Test]
    public void WaterRespondsToCellsAndRipplesFade()
    {
        var root = new GameObject("Water");
        var type = Type.GetType("LivingBackground, Assembly-CSharp", true);
        var layer = Activator.CreateInstance(type, root.transform);
        try
        {
            var foods = Activator.CreateInstance(typeof(List<>).MakeGenericType(Type.GetType("Food, Assembly-CSharp", true)));
            void Tick(float t) => type.GetMethod("Tick").Invoke(layer, new object[] { t, Vector2.zero, foods });
            Tick(0);
            Assert.IsNotNull(root.transform.Find("Distant/Colony"));
            Assert.IsNotNull(root.transform.Find("Plankton/Bubble"));
            var dust = root.transform.Find("Plankton/Dust");
            Vector2 start = dust.position;
            var cellType = Type.GetType("Bacterium, Assembly-CSharp", true);
            var cells = (System.Collections.IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(cellType));
            var cell = Activator.CreateInstance(cellType);
            cellType.GetField("pos").SetValue(cell, start - Vector2.up * 0.5f);
            cellType.GetField("vel").SetValue(cell, Vector2.right * 2);
            cells.Add(cell);
            type.GetMethod("Track").Invoke(layer, new object[] { cells });
            Tick(0.1f);
            Assert.Greater(dust.position.y - start.y, 0.04f);
            type.GetMethod("Hit").Invoke(layer, new object[] { start, Vector2.right });
            Tick(0.2f);
            var waves = root.transform.Find("Ripples").GetComponentsInChildren<SpriteRenderer>();
            Assert.IsTrue(Array.Exists(waves, r => r.enabled && r.color.a > 0));
            Tick(2);
            Assert.IsFalse(Array.Exists(waves, r => r.enabled));
        }
        finally
        {
            Object.DestroyImmediate(root);
            ((IDisposable)layer).Dispose();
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
    [Test]
    public void CellsAndFieldKeepContrastAtNativeResolution()
    {
        var root = new GameObject("Contrast");
        var sprites = new HashSet<Sprite>();
        try
        {
            // EditorTests cannot reference the predefined Assembly-CSharp assembly directly.
            var type = Type.GetType("SimulationWorldFactory, Assembly-CSharp", true);
            var factory = Activator.CreateInstance(type, root.transform, new Rect(-25, -25, 50, 50));
            var cells = (Dictionary<string, Sprite>)type.GetProperty("CellSprites").GetValue(factory);
            sprites.UnionWith(cells.Values);
            sprites.UnionWith((Sprite[])type.GetProperty("FoodSprites").GetValue(factory));
            sprites.Add((Sprite)type.GetProperty("DotSprite").GetValue(factory));
            sprites.Add((Sprite)type.GetProperty("CoreSprite").GetValue(factory));
            foreach (var renderer in root.GetComponentsInChildren<SpriteRenderer>())
                sprites.Add(renderer.sprite);

            var field = root.transform.Find("Background").GetComponent<SpriteRenderer>().sprite.texture;
            var background = root.transform.Find("Background").GetComponent<SpriteRenderer>();
            Assert.GreaterOrEqual(background.bounds.size.x, 70f - 0.001f);
            Assert.Less(field.GetPixel(256, 512).g, field.GetPixel(768, 512).g);
            var player = cells["player"].texture;
            var enemy = cells["enemy"].texture;
            foreach (var cell in new[] { player, enemy })
            {
                Assert.AreEqual(96, cell.width);
                Assert.AreEqual(96, cell.height);
                Assert.Greater(cell.GetPixel(84, 48).a, cell.GetPixel(90, 48).a);
                Assert.Greater(cell.GetPixel(90, 48).a, 0);
                Assert.AreEqual(0, cell.GetPixel(95, 48).a);
            }
            Assert.Greater(enemy.GetPixel(76, 48).g - enemy.GetPixel(74, 58).g, 0.2f);
            Assert.Less(Mathf.Abs(player.GetPixel(76, 48).g - player.GetPixel(74, 58).g), 0.15f);
            Assert.AreEqual(1024, field.width);
            Assert.AreEqual(1024, field.height);
            Assert.Greater(field.GetPixel(512, 512).grayscale, field.GetPixel(0, 0).grayscale + 0.04f);
            Assert.AreEqual("Bacteria/Microwater", background.sharedMaterial.shader.name);
            Assert.IsNotNull(background.transform.Find("Membrane"));
        }
        finally
        {
            Object.DestroyImmediate(root);
            foreach (var sprite in sprites)
            {
                Object.DestroyImmediate(sprite.texture);
                Object.DestroyImmediate(sprite);
            }
        }
    }
}
