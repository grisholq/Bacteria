using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public sealed class BacteriaFeedingSystemTests
{
    [Test]
    public void Food_claim_is_stored_and_blocks_allies_until_released()
    {
        Type bacteriumType = FindType("Bacterium");
        Type foodType = FindType("Food");
        Type feedingType = FindType("BacteriaFeedingSystem");
        Type balanceType = FindType("BalanceConfig");

        object far = NewCell(bacteriumType, new Vector2(0f, 0f));
        object near = NewCell(bacteriumType, new Vector2(1f, 0f));

        object food = Activator.CreateInstance(foodType);
        SetField(foodType, food, "pos", new Vector2(10f, 0f));

        IList bacteria = NewList(bacteriumType);
        IList foods = NewList(foodType);
        foods.Add(food);

        object balance = ScriptableObject.CreateInstance(balanceType);
        object feeding = Activator.CreateInstance(feedingType, new object[] { bacteria, foods, null, null, balance });
        MethodInfo find = feedingType.GetMethod("FindNearestFoodIndex");
        MethodInfo release = feedingType.GetMethod("ReleaseClaim");

        FieldInfo claims = foodType.GetField("claimants", BindingFlags.Public | BindingFlags.Instance);
        Assert.IsNotNull(claims, "Food should store cells heading toward it.");

        Assert.AreEqual(0, find.Invoke(feeding, new object[] { far }), "First ally should claim the food.");
        Assert.AreEqual(1, ((IList)claims.GetValue(food)).Count);
        Assert.AreSame(far, ((IList)claims.GetValue(food))[0]);

        Assert.AreEqual(-1, find.Invoke(feeding, new object[] { near }), "Ally should skip food already claimed by a teammate.");

        release.Invoke(feeding, new object[] { far });
        Assert.AreEqual(0, ((IList)claims.GetValue(food)).Count);
        Assert.AreEqual(0, find.Invoke(feeding, new object[] { near }), "Food becomes available after claim release.");
    }

    private static object NewCell(Type type, Vector2 pos)
    {
        object cell = Activator.CreateInstance(type);
        SetField(type, cell, "pos", pos);
        SetField(type, cell, "detectionRadius", 20f);
        SetField(type, cell, "teamId", 0);
        return cell;
    }

    private static IList NewList(Type elementType)
    {
        return (IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(elementType));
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
