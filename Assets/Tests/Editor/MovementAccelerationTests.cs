using System;
using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class MovementAccelerationTests
{
    // The simulation lives in Assembly-CSharp, outside the editor test assembly.
    private readonly Type model = Type.GetType("Bacterium, Assembly-CSharp", true);
    private object cell;
    private object movement;
    private object[] args;

    [SetUp]
    public void SetUp()
    {
        cell = Activator.CreateInstance(model);
        movement = Activator.CreateInstance(Type.GetType("BacteriaMovement, Assembly-CSharp", true));
        var cells = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(model));
        cells.Add(cell);
        var bacteriaByTeam = (System.Collections.IDictionary)Activator.CreateInstance(typeof(Dictionary<,>).MakeGenericType(typeof(int), typeof(List<>).MakeGenericType(model)));
        bacteriaByTeam[0] = cells;
        var food = Type.GetType("Food, Assembly-CSharp", true);
        var foods = Activator.CreateInstance(typeof(List<>).MakeGenericType(food));
        var callback = typeof(Func<,>).MakeGenericType(model, typeof(int));
        var noFood = Delegate.CreateDelegate(callback, GetType().GetMethod(nameof(NoFood)));
        args = new object[] { cell, 0.02f, bacteriaByTeam, foods, noFood, new Rect(-25, -25, 50, 50), null };
        Set("speed", 2f);
        Set("wanderTimer", 20f);
        Set("vel", Vector2.right * 2f);
    }

    public static int NoFood(object cell) => -1;
    private void Set(string field, object value) => model.GetField(field).SetValue(cell, value);

    private Vector2 Step(float degrees, int ticks = 1)
    {
        Set("wanderAngle", degrees * Mathf.Deg2Rad);
        for (int i = 0; i < ticks; i++)
            movement.GetType().GetMethod("UpdateMovement").Invoke(movement, args);
        return (Vector2)model.GetField("vel").GetValue(cell);
    }

    [TestCase(0.5f)]
    [TestCase(2f)]
    [TestCase(10f)]
    public void StartsGraduallyAndStopsAtConfiguredSpeed(float speed)
    {
        Set("speed", speed);
        Set("vel", Vector2.zero);
        Assert.AreEqual(speed * 0.04f, Step(0).x, 0.001f);
        Assert.AreEqual(speed * 0.4f, Step(0, 9).x, 0.001f);
        Assert.AreEqual(speed, Step(0, 20).x, 0.001f);
    }

    [Test]
    public void ReversalBrakesBeforeAcceleratingInOppositeDirection()
    {
        Step(0);
        Assert.AreEqual(1.92f, Step(180).x, 0.001f);
        Assert.AreEqual(0f, Step(180, 24).magnitude, 0.001f);
        Assert.AreEqual(-2f, Step(180, 30).x, 0.001f);
    }

    [Test]
    public void DivisionImpulseIsPreservedDuringSeparation()
    {
        Set("divisionSeparationTimer", 0.2f);
        Assert.AreEqual(Vector2.right * 2f, Step(180));
    }
    [Test]
    public void DirectionChangeBuildsNewVelocityWhileOldComponentDecays()
    {
        Step(0);
        var first = Step(90);
        Assert.That(first.x, Is.InRange(1.9f, 1.999f));
        Assert.That(first.y, Is.InRange(0.001f, 0.08f));
        var next = Step(90);
        Assert.Less(next.x, first.x);
        Assert.Greater(next.y, first.y);
        Assert.Less(Vector2.Distance(Step(90, 40), Vector2.up * 2f), 0.001f);
    }
}
