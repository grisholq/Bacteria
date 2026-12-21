using System;
using System.Collections;
using System.Linq.Expressions;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public sealed class BacteriaMovementTests
{
    [Test]
    public void Velocity_changes_direction_toward_food_without_turn_limit()
    {
        Type bacteriumType = FindType("Bacterium");
        Type foodType = FindType("Food");
        Type randomType = FindType("SimulationRandom");
        Type movementType = FindType("BacteriaMovement");

        object cell = Activator.CreateInstance(bacteriumType);
        SetField(bacteriumType, cell, "pos", Vector2.zero);
        SetField(bacteriumType, cell, "vel", Vector2.left);
        SetField(bacteriumType, cell, "speed", 10f);
        SetField(bacteriumType, cell, "acceleration", 1000f);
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
        movementType.GetMethod("UpdateMovement").Invoke(movement, new object[]
        {
            cell, 0.02f, bacteriaByTeam, foods, findFood, new Rect(-100f, -100f, 200f, 200f), random
        });

        Vector2 velocity = (Vector2)bacteriumType.GetField("vel").GetValue(cell);
        Assert.Greater(velocity.x, 0f, "Cell should turn toward food in one tick.");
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
