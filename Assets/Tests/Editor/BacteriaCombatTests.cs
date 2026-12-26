using System;
using System.Reflection;
using NUnit.Framework;

public sealed class BacteriaCombatTests
{
    [Test]
    public void TakeDamage_records_hit_and_subtracts_energy()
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
    public void Second_hit_restarts_bar_from_energy_after_first_hit()
    {
        Type type = FindType("Bacterium");
        object cell = Activator.CreateInstance(type);
        SetField(type, cell, "energy", 100f);
        MethodInfo hit = type.GetMethod("TakeDamage");

        hit.Invoke(cell, new object[] { 20f });
        type.GetMethod("TickVisualTimers").Invoke(cell, new object[] { 0.3f });
        hit.Invoke(cell, new object[] { 5f });

        Assert.AreEqual(80f, GetField(type, cell, "energyBeforeHit"));
        Assert.AreEqual(75f, GetField(type, cell, "energy"));
        Assert.AreEqual(5f, GetField(type, cell, "lastDamageTaken"));
        Assert.AreEqual(0.7f, GetField(type, cell, "visualDamagePopupTimer"));
    }

    [Test]
    public void Collision_impulse_has_magnitude_2_5()
    {
        Assert.AreEqual(2.5f, Const("BacteriaCombat", "ImpulseMagnitude"));
    }

    [Test]
    public void Hit_bar_preserves_dimensions_and_padding()
    {
        Assert.AreEqual(1.428f * 0.8f * 0.85f, (float)Const("BacteriaRenderSystem", "DamageBarWidth"), 1e-5f);
        Assert.AreEqual(0.17f * 0.85f, (float)Const("BacteriaRenderSystem", "DamageBarHeight"), 1e-5f);
        Assert.AreEqual(0.03f * 0.85f, (float)Const("BacteriaRenderSystem", "DamageBarPadding"), 1e-5f);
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

    static object Const(string typeName, string fieldName)
    {
        Type type = FindType(typeName);
        FieldInfo field = type.GetField(fieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
        Assert.IsNotNull(field, "Constant not found: " + typeName + "." + fieldName);
        return field.GetValue(null);
    }
}
