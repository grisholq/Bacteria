using System;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

public sealed class InteractionTests
{
    [Test]
    public void EffectsFollowCellsThenReleaseRenderers()
    {
        var type = Type.GetType("CellEffects, Assembly-CSharp", true);
        var cellType = Type.GetType("Bacterium, Assembly-CSharp", true);
        var foodType = Type.GetType("Food, Assembly-CSharp", true);
        var cell = Activator.CreateInstance(cellType);
        var child = Activator.CreateInstance(cellType);
        var food = Activator.CreateInstance(foodType);
        var root = new GameObject("Effects");
        var tex = new Texture2D(4, 4);
        var dot = Sprite.Create(tex, new Rect(0, 0, 4, 4), Vector2.one * 0.5f, 4);
        var fx = Activator.CreateInstance(type, root.transform, dot, new[] { dot });
        void Call(string method, params object[] args) => type.GetMethod(method).Invoke(fx, args);
        try
        {
            foodType.GetField("radius").SetValue(food, 0.1f);
            foodType.GetField("pos").SetValue(food, Vector2.right);
            Call("Eat", cell, food);
            var r = root.GetComponentInChildren<SpriteRenderer>();
            Call("Tick", 0.08f); // First render after the physics event starts at the food.
            Assert.AreEqual(1f, r.transform.position.x, 0.001f);
            cellType.GetField("pos").SetValue(cell, Vector2.up);
            Call("Tick", 0.08f);
            Assert.Greater(r.transform.position.y, 0f);
            Assert.Less(r.transform.position.x, 1f);
            var paused = r.transform.position;
            Call("Tick", 0f);
            Assert.AreEqual(paused, r.transform.position);
            Call("Tick", 1f);
            Assert.IsFalse(r.enabled);
            Call("Split", cell, child);
            Assert.IsTrue(r.enabled);
            Assert.AreEqual(0.5f, r.transform.position.y, 0.001f);
            cellType.GetField("lifeId").SetValue(child, 1L);
            Call("Tick", 0f);
            Assert.IsFalse(r.enabled, "A split must not follow a reused child.");
            Call("Split", cell, child);
            Call("Hit", Vector2.zero, Vector2.right);
            Call("Burst", cell);
            Call("Mature", cell);
            Assert.Greater(root.GetComponentsInChildren<SpriteRenderer>().Length, 8);
            Call("Clear");
            foreach (var sprite in root.GetComponentsInChildren<SpriteRenderer>())
                Assert.IsFalse(sprite.enabled);
            for (int i = 0; i < 300; i++) Call("Mature", cell);
            Assert.AreEqual(256, root.transform.childCount);
            Call("Tick", 1f);
            foreach (var sprite in root.GetComponentsInChildren<SpriteRenderer>())
                Assert.IsTrue(sprite.enabled, "Even a long frame should show newly spawned effects.");
            Call("Tick", 1f);
            foreach (var sprite in root.GetComponentsInChildren<SpriteRenderer>())
                Assert.IsFalse(sprite.enabled);
        }
        finally
        {
            ((IDisposable)fx).Dispose();
            Object.DestroyImmediate(root);
            Object.DestroyImmediate(dot);
            Object.DestroyImmediate(tex);
        }
    }
}
