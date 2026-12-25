using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public sealed class BacteriaCombatDamagePopupTests
{
    [Test]
    public void TakeDamage_records_popup_data_and_subtracts_energy()
    {
        Type bacteriumType = FindType("Bacterium");
        object cell = Activator.CreateInstance(bacteriumType);
        SetField(bacteriumType, cell, "energy", 100f);
        SetField(bacteriumType, cell, "energyCapacity", 100f);

        bacteriumType.GetMethod("TakeDamage").Invoke(cell, new object[] { 20f });

        Assert.AreEqual(80f, GetField(bacteriumType, cell, "energy"));
        Assert.AreEqual(100f, GetField(bacteriumType, cell, "energyBeforeHit"));
        Assert.AreEqual(20f, GetField(bacteriumType, cell, "lastDamageTaken"));
        Assert.AreEqual(0.7f, GetField(bacteriumType, cell, "damagePopupTimer"));
    }

    [Test]
    public void TakeDamage_freezes_popup_position_at_hit_point()
    {
        Type bacteriumType = FindType("Bacterium");
        object cell = Activator.CreateInstance(bacteriumType);
        SetField(bacteriumType, cell, "pos", new Vector2(3.5f, -1.25f));

        bacteriumType.GetMethod("TakeDamage").Invoke(cell, new object[] { 20f });
        SetField(bacteriumType, cell, "pos", new Vector2(9f, 9f));

        Assert.AreEqual(new Vector2(3.5f, -1.25f), GetField(bacteriumType, cell, "damagePopupSpawnPos"));
    }

    [Test]
    public void TakeDamage_increments_popup_sequence_on_each_hit()
    {
        Type bacteriumType = FindType("Bacterium");
        object cell = Activator.CreateInstance(bacteriumType);
        MethodInfo takeDamage = bacteriumType.GetMethod("TakeDamage");

        takeDamage.Invoke(cell, new object[] { 10f });
        Assert.AreEqual(1, GetField(bacteriumType, cell, "damagePopupSeq"));
        takeDamage.Invoke(cell, new object[] { 10f });
        Assert.AreEqual(2, GetField(bacteriumType, cell, "damagePopupSeq"));
    }

    [Test]
    public void CalculateDamage_splits_by_relative_energy_difference()
    {
        MethodInfo calculate = FindType("BacteriaCombat").GetMethod("CalculateDamage");
        AssertDamage(calculate.Invoke(null, new object[] { 100f, 100f }), 7.5f, 7.5f);
        AssertDamage(calculate.Invoke(null, new object[] { 100f, 60f }), 6.42f, 14.98f);
        AssertDamage(calculate.Invoke(null, new object[] { 60f, 100f }), 14.98f, 6.42f);
        AssertDamage(calculate.Invoke(null, new object[] { 100f, 25f }), 3.125f, 21.875f);
        AssertDamage(calculate.Invoke(null, new object[] { 0f, 0f }), 7.5f, 7.5f);
    }

    static void AssertDamage(object result, float expectedCell, float expectedOther)
    {
        Type tupleType = result.GetType();
        Assert.AreEqual(expectedCell, (float)tupleType.GetField("Item1").GetValue(result), 1e-5f);
        Assert.AreEqual(expectedOther, (float)tupleType.GetField("Item2").GetValue(result), 1e-5f);
    }

    static Type FindType(string name)
    {
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            Type type = assembly.GetType(name, false);
            if (type != null) return type;
        }
        Assert.Fail("Type not found: " + name);
        return null;
    }

    static void SetField(Type type, object target, string name, object value) =>
        type.GetField(name, BindingFlags.Public | BindingFlags.Instance).SetValue(target, value);

    static object GetField(Type type, object target, string name) =>
        type.GetField(name, BindingFlags.Public | BindingFlags.Instance).GetValue(target);
}
