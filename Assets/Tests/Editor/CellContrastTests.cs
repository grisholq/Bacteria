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
