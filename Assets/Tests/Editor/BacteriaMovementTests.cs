using System;
using System.Collections;
using System.Linq.Expressions;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public sealed class BacteriaMovementTests
{
    [Test]
    public void Cell_turns_toward_food_while_accelerating()
    {
        Type bacteriumType = FindType("Bacterium");
        Type foodType = FindType("Food");
        Type randomType = FindType("SimulationRandom");
        Type movementType = FindType("BacteriaMovement");

        object cell = Activator.CreateInstance(bacteriumType);
        SetField(bacteriumType, cell, "pos", Vector2.zero);
        SetField(bacteriumType, cell, "vel", Vector2.left);
        SetField(bacteriumType, cell, "speed", 10f);
        SetField(bacteriumType, cell, "detectionRadius", 0f);
        SetField(bacteriumType, cell, "teamId", 0);

        object food = Activator.CreateInstance(foodType);
        SetField(foodType, food, "pos", new Vector2(10f, 0f));

        IList bacteria = (IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(bacteriumType));
        IList foods = (IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(foodType));
        bacteria.Add(cell);
        foods.Add(food);
        IDictionary bacteriaByTeam = (IDictionary)Activator.CreateInstance(typeof(System.Collections.Generic.Dictionary<,>).MakeGenericType(typeof(int), typeof(System.Collections.Generic.List<>).MakeGenericType(bacteriumType)));
        bacteriaByTeam[0] = bacteria;

        ParameterExpression parameter = Expression.Parameter(bacteriumType, "cell");
        Delegate findFood = Expression.Lambda(
            typeof(Func<,>).MakeGenericType(bacteriumType, typeof(int)),
            Expression.Constant(0), parameter).Compile();

        object movement = Activator.CreateInstance(movementType);
        object random = Activator.CreateInstance(randomType, new object[] { 1 });
        void Step() => movementType.GetMethod("UpdateMovement").Invoke(movement, new object[]
        {
            cell, 0.02f, bacteriaByTeam, foods, findFood, new Rect(-100f, -100f, 200f, 200f), random
        });

        Vector2 Velocity() => (Vector2)bacteriumType.GetField("vel").GetValue(cell);
        Step();
        Assert.AreEqual(12f, Vector2.Angle(Vector2.left, Velocity()), 0.01f);
        for (int i = 1; i < 15; i++) Step();
        Assert.Less(Vector2.Distance(Vector2.right * 7f, Velocity()), 0.001f);
    }

    [Test]
    public void Boundary_reflects_outward_normal_and_keeps_tangential()
    {
        Type bacteriumType = FindType("Bacterium");
        Type movementType = FindType("BacteriaMovement");
        object movement = Activator.CreateInstance(movementType);
        MethodInfo apply = movementType.GetMethod("ApplyWorldBoundaryAvoidance");
        Rect bounds = new Rect(-6.25f, -6.25f, 12.5f, 12.5f);

        object atLeft = Activator.CreateInstance(bacteriumType);
        SetField(bacteriumType, atLeft, "pos", new Vector2(-6f, 0f));
        Vector2 reflected = (Vector2)apply.Invoke(movement, new object[] { atLeft, new Vector2(-0.7071f, 0.7071f), bounds });
        Assert.AreEqual(0.7071f, reflected.x, 0.001f);
        Assert.AreEqual(0.7071f, reflected.y, 0.001f);

        Vector2 inward = (Vector2)apply.Invoke(movement, new object[] { atLeft, Vector2.zero, bounds });
        Assert.AreEqual(Vector2.right, inward);

        // Center resting exactly on the margin line (wall contact) must still count as at the wall.
        object atContact = Activator.CreateInstance(bacteriumType);
        SetField(bacteriumType, atContact, "pos", new Vector2(bounds.xMin + 1.5f, 0f));
        Vector2 contactReflected = (Vector2)apply.Invoke(movement, new object[] { atContact, Vector2.left, bounds });
        Assert.AreEqual(Vector2.right, contactReflected);

        object atCenter = Activator.CreateInstance(bacteriumType);
        SetField(bacteriumType, atCenter, "pos", Vector2.zero);
        Vector2 unchanged = (Vector2)apply.Invoke(movement, new object[] { atCenter, Vector2.left, bounds });
        Assert.AreEqual(Vector2.left, unchanged);
    }

    [Test]
    public void Cornered_fleeting_cell_turns_to_attack()
    {
        Type bacteriumType = FindType("Bacterium");
        Type movementType = FindType("BacteriaMovement");

        object cell = Activator.CreateInstance(bacteriumType);
        SetField(bacteriumType, cell, "pos", new Vector2(-4.75f, 0f)); // exactly on the wall-contact line
        SetField(bacteriumType, cell, "speed", 10f);
        SetField(bacteriumType, cell, "detectionRadius", 10f);
        SetField(bacteriumType, cell, "teamId", 0);
        SetField(bacteriumType, cell, "wantsToFlee", true);
        SetField(bacteriumType, cell, "wantToAttack", false);

        object enemy = Activator.CreateInstance(bacteriumType);
        SetField(bacteriumType, enemy, "pos", Vector2.zero);
        SetField(bacteriumType, enemy, "teamId", 1);

        IList allies = (IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(bacteriumType));
        allies.Add(cell);
        IList enemies = (IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(bacteriumType));
        enemies.Add(enemy);
        IDictionary bacteriaByTeam = (IDictionary)Activator.CreateInstance(typeof(System.Collections.Generic.Dictionary<,>).MakeGenericType(typeof(int), typeof(System.Collections.Generic.List<>).MakeGenericType(bacteriumType)));
        bacteriaByTeam[0] = allies;
        bacteriaByTeam[1] = enemies;
        IList foods = (IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(FindType("Food")));

        ParameterExpression parameter = Expression.Parameter(bacteriumType, "cell");
        Delegate findFood = Expression.Lambda(typeof(Func<,>).MakeGenericType(bacteriumType, typeof(int)), Expression.Constant(-1), parameter).Compile();

        object movement = Activator.CreateInstance(movementType);
        object random = Activator.CreateInstance(FindType("SimulationRandom"), new object[] { 1 });
        movementType.GetMethod("UpdateMovement").Invoke(movement, new object[]
        {
            cell, 0.02f, bacteriaByTeam, foods, findFood, new Rect(-6.25f, -6.25f, 12.5f, 12.5f), random
        });

        Assert.IsFalse((bool)bacteriumType.GetField("wantsToFlee").GetValue(cell));
        Assert.IsTrue((bool)bacteriumType.GetField("wantToAttack").GetValue(cell));
        Vector2 velocity = (Vector2)bacteriumType.GetField("vel").GetValue(cell);
        Assert.Greater(velocity.x, 0f, "Cornered cell should head toward the enemy, not into the wall.");
    }

    private static Type FindType(string name)
    {
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type type = assembly.GetType(name, false);
            if (type != null) return type;
        }
        Assert.Fail("Type not found: " + name);
        return null;
    }

    private static void SetField(Type type, object target, string name, object value)
    {
        type.GetField(name, BindingFlags.Public | BindingFlags.Instance).SetValue(target, value);
    }
}
