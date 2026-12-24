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
    public void Wall_contact_mirrors_wander_angle_permanently()
    {
        Type bacteriumType = FindType("Bacterium");
        Type movementType = FindType("BacteriaMovement");

        object cell = Activator.CreateInstance(bacteriumType);
        // Right-bottom corner contact: playable inset is 1.5 from the world bounds.
        SetField(bacteriumType, cell, "pos", new Vector2(4.75f, -4.75f));
        SetField(bacteriumType, cell, "vel", Vector2.zero);
        SetField(bacteriumType, cell, "speed", 10f);
        SetField(bacteriumType, cell, "detectionRadius", 0f);
        SetField(bacteriumType, cell, "teamId", 0);
        SetField(bacteriumType, cell, "wanderAngle", -Mathf.PI / 4f); // right-down, into the corner
        SetField(bacteriumType, cell, "wanderTimer", 20f);

        IList allies = (IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(bacteriumType));
        allies.Add(cell);
        IDictionary bacteriaByTeam = (IDictionary)Activator.CreateInstance(typeof(System.Collections.Generic.Dictionary<,>).MakeGenericType(typeof(int), typeof(System.Collections.Generic.List<>).MakeGenericType(bacteriumType)));
        bacteriaByTeam[0] = allies;
        IList foods = (IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(FindType("Food")));

        ParameterExpression parameter = Expression.Parameter(bacteriumType, "cell");
        Delegate findFood = Expression.Lambda(typeof(Func<,>).MakeGenericType(bacteriumType, typeof(int)), Expression.Constant(-1), parameter).Compile();

        object movement = Activator.CreateInstance(movementType);
        object random = Activator.CreateInstance(FindType("SimulationRandom"), new object[] { 1 });
        void Step() => movementType.GetMethod("UpdateMovement").Invoke(movement, new object[]
        {
            cell, 0.02f, bacteriaByTeam, foods, findFood, new Rect(-6.25f, -6.25f, 12.5f, 12.5f), random
        });
        float WanderAngle() => (float)bacteriumType.GetField("wanderAngle").GetValue(cell);

        Step();
        Assert.AreEqual(3f * Mathf.PI / 4f, WanderAngle(), 0.001f, "Right-down must mirror to left-up at the corner.");

        // Away from the wall the mirrored angle persists instead of reverting to right-down.
        SetField(bacteriumType, cell, "pos", Vector2.zero);
        Step();
        Assert.AreEqual(3f * Mathf.PI / 4f, WanderAngle(), 0.001f);
        Vector2 velocity = (Vector2)bacteriumType.GetField("vel").GetValue(cell);
        Assert.Less(velocity.x, 0f);
        Assert.Greater(velocity.y, 0f);
    }

    [Test]
    public void Fleeting_cell_at_wall_picks_direction_away_from_wall()
    {
        Type bacteriumType = FindType("Bacterium");
        Type movementType = FindType("BacteriaMovement");

        object cell = Activator.CreateInstance(bacteriumType);
        SetField(bacteriumType, cell, "pos", new Vector2(-4.75f, 0f)); // exactly on the wall-contact line
        SetField(bacteriumType, cell, "speed", 10f);
        SetField(bacteriumType, cell, "detectionRadius", 5f); // enemy 4.75 away stays visible; far wall out of sight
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

        Assert.IsTrue((bool)bacteriumType.GetField("wantsToFlee").GetValue(cell),
            "Wall-aware flee choice should keep fleeing instead of running into the wall.");
        Vector2 velocity = (Vector2)bacteriumType.GetField("vel").GetValue(cell);
        Assert.Greater(velocity.x, 0f, "Fleeting cell at the wall should head away from it, not into it.");
    }

    [Test]
    public void Fleeting_cell_rethinks_direction_toward_food()
    {
        Type bacteriumType = FindType("Bacterium");
        Type foodType = FindType("Food");
        Type movementType = FindType("BacteriaMovement");

        object cell = Activator.CreateInstance(bacteriumType);
        SetField(bacteriumType, cell, "pos", Vector2.zero);
        SetField(bacteriumType, cell, "speed", 10f);
        SetField(bacteriumType, cell, "detectionRadius", 10f);
        SetField(bacteriumType, cell, "teamId", 0);
        SetField(bacteriumType, cell, "wantsToFlee", true);
        SetField(bacteriumType, cell, "wantToAttack", false);

        object enemy = Activator.CreateInstance(bacteriumType);
        SetField(bacteriumType, enemy, "pos", new Vector2(-5f, 0f));
        SetField(bacteriumType, enemy, "teamId", 1);

        IList allies = (IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(bacteriumType));
        allies.Add(cell);
        IList enemies = (IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(bacteriumType));
        enemies.Add(enemy);
        IDictionary bacteriaByTeam = (IDictionary)Activator.CreateInstance(typeof(System.Collections.Generic.Dictionary<,>).MakeGenericType(typeof(int), typeof(System.Collections.Generic.List<>).MakeGenericType(bacteriumType)));
        bacteriaByTeam[0] = allies;
        bacteriaByTeam[1] = enemies;
        IList foods = (IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(foodType));
        object food = Activator.CreateInstance(foodType);
        SetField(foodType, food, "pos", new Vector2(5f, 8.66f));
        foods.Add(food);

        ParameterExpression parameter = Expression.Parameter(bacteriumType, "cell");
        Delegate findFood = Expression.Lambda(typeof(Func<,>).MakeGenericType(bacteriumType, typeof(int)), Expression.Constant(-1), parameter).Compile();

        object movement = Activator.CreateInstance(movementType);
        object random = Activator.CreateInstance(FindType("SimulationRandom"), new object[] { 1 });
        movementType.GetMethod("UpdateMovement").Invoke(movement, new object[]
        {
            cell, 0.02f, bacteriaByTeam, foods, findFood, new Rect(-100f, -100f, 200f, 200f), random
        });

        Vector2 fleeDirection = (Vector2)bacteriumType.GetField("fleeDirection").GetValue(cell);
        Assert.Greater(fleeDirection.y, 0.8f, "Flee rethink should pick the side where food waits, not straight away.");

        // Heading is held between rethinks: a second short step must not change it.
        Vector2 held = fleeDirection;
        movementType.GetMethod("UpdateMovement").Invoke(movement, new object[]
        {
            cell, 0.02f, bacteriaByTeam, foods, findFood, new Rect(-100f, -100f, 200f, 200f), random
        });
        Assert.AreEqual(held, (Vector2)bacteriumType.GetField("fleeDirection").GetValue(cell));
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
