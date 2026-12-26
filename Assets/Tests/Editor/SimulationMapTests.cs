using System;
using NUnit.Framework;
using UnityEngine;

public sealed class SimulationMapTests
{
    private static object CreateMap(float size)
    {
        Type mapType = Type.GetType("SimulationMap, Assembly-CSharp", true);
        return Activator.CreateInstance(mapType, size);
    }

    private static Rect GetRect(object map, string property) =>
        (Rect)map.GetType().GetProperty(property).GetValue(map);

    private static void Apply(object map, float size) =>
        map.GetType().GetMethod("Apply").Invoke(map, new object[] { size });

    [Test]
    public void Apply_recomputes_bounds_and_spawn_area_centered()
    {
        object map = CreateMap(10f);
        Apply(map, 50f);

        Assert.AreEqual(new Rect(-25f, -25f, 50f, 50f), GetRect(map, "Bounds"));
        Assert.AreEqual(new Rect(-10f, -10f, 20f, 20f), GetRect(map, "SpawnArea"));
    }

    private static Rect InsetBounds(object map, float margin) =>
        (Rect)map.GetType().GetMethod("InsetBounds").Invoke(map, new object[] { margin });

    private static Vector2 ClampInsideBounds(object map, Vector2 pos, float margin) =>
        (Vector2)map.GetType().GetMethod("ClampInsideBounds").Invoke(map, new object[] { pos, margin });

    [Test]
    public void InsetBounds_tinyMap_margin_never_inverts_rect()
    {
        object map = CreateMap(1f);

        Assert.AreEqual(new Rect(-0.25f, -0.25f, 0.5f, 0.5f), InsetBounds(map, 1.5f));
    }

    [Test]
    public void InsetBounds_largeMap_uses_requested_margin()
    {
        object map = CreateMap(50f);

        Assert.AreEqual(new Rect(-23.5f, -23.5f, 47f, 47f), InsetBounds(map, 1.5f));
    }

    [Test]
    public void ClampInsideBounds_tinyMap_keeps_outside_spawn_inside()
    {
        object map = CreateMap(1f);

        Assert.AreEqual(new Vector2(0.25f, -0.25f), ClampInsideBounds(map, new Vector2(5f, -5f), 1.5f));
        Assert.AreEqual(new Vector2(0f, 0f), ClampInsideBounds(map, new Vector2(0f, 0f), 1.5f));
    }

    [Test]
    public void BordersOnlyShowDuringSimulationIncludingRestart()
    {
        var root = new GameObject("World");
        var host = new GameObject("Simulation");
        host.SetActive(false);
        try
        {
            var type = Type.GetType("BacteriaSim, Assembly-CSharp", true);
            var sim = host.AddComponent(type);
            const System.Reflection.BindingFlags flags = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
            var factory = type.GetField("worldFactory", flags);
            factory.SetValue(sim, Activator.CreateInstance(factory.FieldType, root.transform, new Rect(-10, -10, 20, 20)));
            foreach (bool started in new[] { false, true, false, true })
            {
                type.GetField("simulationStarted", flags).SetValue(sim, started);
                type.GetMethod("UpdateHUDVisibility", flags).Invoke(sim, null);
                var background = root.transform.Find("Background");
                Assert.IsTrue(background.gameObject.activeInHierarchy);
                Assert.AreEqual(started ? 8 : 0, Array.FindAll(background.GetComponentsInChildren<SpriteRenderer>(),
                    sprite => sprite.name == "Border" && sprite.enabled).Length);
            }
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(host);
            UnityEngine.Object.DestroyImmediate(root);
        }
    }

    [Test]
    public void BorderLines_follow_playable_rect_not_full_bounds()
    {
        var root = new GameObject("BorderTest");
        try
        {
            Type factoryType = Type.GetType("SimulationWorldFactory, Assembly-CSharp", true);
            object factory = Activator.CreateInstance(factoryType, root.transform, new Rect(-25f, -25f, 50f, 50f));
            factoryType.GetMethod("SetWorldRect", new[] { typeof(Rect), typeof(Rect) })
                .Invoke(factory, new object[] { new Rect(-25f, -25f, 50f, 50f), new Rect(-23.5f, -23.5f, 47f, 47f) });

            float maxAbs = 0f;
            foreach (Transform child in root.GetComponentsInChildren<Transform>())
                if (child.name == "Border")
                    maxAbs = Mathf.Max(maxAbs, Mathf.Abs(child.position.x), Mathf.Abs(child.position.y));
            Assert.AreEqual(23.5f, maxAbs, 0.001f);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(root);
        }
    }

    [Test]
    public void FoodSpawnMargin_keeps_food_inside_visual_border()
    {
        // Visual border sits at margin 1.5; food centers must stop short of it (food radius ~0.2 with pulse)
        Type foodType = Type.GetType("BacteriaFoodSystem, Assembly-CSharp", true);
        float margin = (float)foodType.GetField("FoodEdgeMargin",
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic |
            System.Reflection.BindingFlags.Static).GetValue(null);

        Assert.GreaterOrEqual(margin, 1.7f);
    }

    [Test]
    public void Apply_same_size_keeps_geometry()
    {
        object map = CreateMap(20f);
        Apply(map, 20f);

        Assert.AreEqual(new Rect(-10f, -10f, 20f, 20f), GetRect(map, "Bounds"));
        Assert.AreEqual(new Rect(-4f, -4f, 8f, 8f), GetRect(map, "SpawnArea"));
    }
}
