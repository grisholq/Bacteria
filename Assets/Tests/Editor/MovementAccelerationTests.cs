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
        Assert.AreEqual(speed / 25f, Step(90).y, 0.001f);
        Assert.AreEqual(speed * 0.96f, Step(90, 23).y, 0.001f);
        Assert.AreEqual(speed, Step(90).y, 0.001f);
        Assert.AreEqual(speed, Step(90).y, 0.001f);
    }

    [TestCase(0.5f)]
    [TestCase(2f)]
    [TestCase(10f)]
    public void ReversalTakesThreeTenthsWithoutSlowing(float speed)
    {
        Set("speed", speed);
        Set("vel", Vector2.right * speed);
        for (int tick = 1; tick <= 15; tick++)
        {
            Vector2 velocity = Step(180);
            Assert.AreEqual(speed, velocity.magnitude, 0.001f);
            Assert.AreEqual(180f - tick * 12f, Vector2.Angle(velocity, Vector2.left), 0.05f);
        }
    }

    [Test]
    public void DivisionImpulseIsPreservedDuringSeparation()
    {
        Set("divisionSeparationTimer", 0.2f);
        Assert.AreEqual(Vector2.right * 2f, Step(180));
    }

    [TestCase(1f, 0f)]
    [TestCase(-1f, 180f)]
    public void GrowthDoesNotLimitAccelerationAfterSeparation(float sign, float direction)
    {
        Set("speed", 5f);
        Set("vel", Vector2.right * (sign * 2.5f));
        Set("divisionSpeedRampTimer", 1.75f);
        args[1] = 0.01f;
        Assert.AreEqual(sign * 4.9f, Step(direction, 24).x, 0.001f);
        Assert.AreEqual(sign * 5f, Step(direction).x, 0.001f);
    }

    [TestCase(1f)]
    [TestCase(-1f)]
    public void QuarterTurnTakesPointFifteenSecondsWhileAccelerating(float sign)
    {
        Set("vel", Vector2.right);
        args[1] = 0.01f;
        var before = Step(sign * 90f, 14);
        Assert.AreEqual(sign * 84f, Vector2.SignedAngle(Vector2.right, before), 0.01f);
        Assert.Less(Vector2.Distance(Step(sign * 90f), Vector2.up * (sign * 1.6f)), 0.001f);
    }
}
