using System;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public sealed class BacteriaDamagePopupStateTests
{
    [Test]
    public void Damage_format_uses_one_decimal_and_hides_zero()
    {
        MethodInfo format = FindType("BacteriaRenderSystem")
            .GetMethod("FormatDamage", BindingFlags.NonPublic | BindingFlags.Static);
        Assert.IsNotNull(format);
        Assert.AreEqual("-3", format.Invoke(null, new object[] { 3f }));
        Assert.AreEqual("-3.5", format.Invoke(null, new object[] { 3.5f }));
        Assert.AreEqual("-3.5", format.Invoke(null, new object[] { 3.54f }));
        Assert.AreEqual("-3.6", format.Invoke(null, new object[] { 3.56f }));
        Assert.AreEqual("-0.1", format.Invoke(null, new object[] { 0.06f }));
        Assert.IsNull(format.Invoke(null, new object[] { 0f }));
        Assert.IsNull(format.Invoke(null, new object[] { 0.04f }));
    }

    [Test]
    public void Two_hits_on_same_bacterium_both_stay_active_until_their_own_expiry()
    {
        Type stateType = FindType("DamagePopupState");
        object state = Activator.CreateInstance(stateType);
        MethodInfo spawn = stateType.GetMethod("Spawn");
        object first = spawn.Invoke(state, new object[] { new Vector2(1f, 2f), 12f, new Color() });
        object second = spawn.Invoke(state, new object[] { new Vector2(1f, 2f), 7f, new Color() });

        stateType.GetMethod("Tick").Invoke(state, new object[] { 0.35f });

        Assert.IsTrue((bool)GetField(first, "active"));
        Assert.IsTrue((bool)GetField(second, "active"));
        Assert.AreEqual(12f, GetField(first, "damage"));
        Assert.AreEqual(7f, GetField(second, "damage"));
        Assert.AreNotEqual(GetField(first, "spawnId"), GetField(second, "spawnId"));
    }

    [Test]
    public void Popups_expire_independently_by_spawn_time()
    {
        Type stateType = FindType("DamagePopupState");
        object state = Activator.CreateInstance(stateType);
        MethodInfo spawn = stateType.GetMethod("Spawn");
        MethodInfo tick = stateType.GetMethod("Tick");
        object early = spawn.Invoke(state, new object[] { new Vector2(1f, 2f), 5f, new Color() });
        tick.Invoke(state, new object[] { 0.3f });
        object late = spawn.Invoke(state, new object[] { new Vector2(3f, 4f), 9f, new Color() });

        tick.Invoke(state, new object[] { 0.2f });

        Assert.IsFalse((bool)GetField(early, "active"));
        Assert.IsTrue((bool)GetField(late, "active"));
        Assert.AreEqual(9f, GetField(late, "damage"));
    }

    [Test]
    public void Reused_entry_receives_fresh_damage_and_spawn_id()
    {
        Type stateType = FindType("DamagePopupState");
        object state = Activator.CreateInstance(stateType);
        MethodInfo spawn = stateType.GetMethod("Spawn");
        MethodInfo tick = stateType.GetMethod("Tick");
        object first = spawn.Invoke(state, new object[] { new Vector2(1f, 2f), 5f, new Color() });
        object firstId = GetField(first, "spawnId");
        tick.Invoke(state, new object[] { 0.7f });

        object second = spawn.Invoke(state, new object[] { new Vector2(8f, 9f), 17f, new Color() });

        Assert.AreSame(first, second);
        Assert.IsTrue((bool)GetField(second, "active"));
        Assert.AreEqual(17f, GetField(second, "damage"));
        Assert.AreEqual(new Vector2(8f, 9f), GetField(second, "spawnPos"));
        Assert.AreNotEqual(firstId, GetField(second, "spawnId"));
    }

    [Test]
    public void Clear_deactivates_all_popups()
    {
        Type stateType = FindType("DamagePopupState");
        object state = Activator.CreateInstance(stateType);
        MethodInfo spawn = stateType.GetMethod("Spawn");
        object first = spawn.Invoke(state, new object[] { new Vector2(1f, 2f), 5f, new Color() });
        object second = spawn.Invoke(state, new object[] { new Vector2(3f, 4f), 9f, new Color() });

        stateType.GetMethod("Clear").Invoke(state, null);

        Assert.IsFalse((bool)GetField(first, "active"));
        Assert.IsFalse((bool)GetField(second, "active"));
    }

    [Test]
    public void Popup_and_combat_parameters_match_v2_values()
    {
        Assert.AreEqual(0.7f / 1.5f, Const("DamagePopupState", "Duration"));
        Assert.AreEqual(1.428f * 0.8f * 0.85f, (float)Const("BacteriaRenderSystem", "DamageBarWidth"), 1e-5f);
        Assert.AreEqual(0.17f * 0.85f, (float)Const("BacteriaRenderSystem", "DamageBarHeight"), 1e-5f);
        Assert.AreEqual(0.03f * 0.85f, (float)Const("BacteriaRenderSystem", "DamageBarPadding"), 1e-5f);
        Assert.AreEqual(0.85f, (float)Const("BacteriaRenderSystem", "DamageNumberMaxScale"), 1e-5f);
        Assert.AreEqual(0f, (float)Const("BacteriaRenderSystem", "DamageNumberStartScale"), 1e-5f);
        Assert.AreEqual(0.7f, (float)Const("BacteriaRenderSystem", "DamageNumberFadeOutStartProgress"), 1e-5f);
        Assert.AreEqual(2.5f, Const("BacteriaCombat", "ImpulseMagnitude"));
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

    static object GetField(object target, string name) =>
        target.GetType().GetField(name, BindingFlags.Public | BindingFlags.Instance).GetValue(target);

    static object Const(string typeName, string fieldName)
    {
        Type type = FindType(typeName);
        FieldInfo field = type.GetField(fieldName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static);
        Assert.IsNotNull(field, "Constant not found: " + typeName + "." + fieldName);
        return field.GetValue(null);
    }
}
