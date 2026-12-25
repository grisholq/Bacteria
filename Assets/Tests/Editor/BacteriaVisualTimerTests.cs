using System;
using System.Reflection;
using NUnit.Framework;

public sealed class BacteriaVisualTimerTests
{
    [Test]
    public void TickVisualTimers_decrements_only_visual_copies_and_clamps()
    {
        object cell = NewCell();
        Set(cell, "visualDamageFlashTimer", 0.18f);
        Set(cell, "visualDamagePopupTimer", 0.7f);
        Set(cell, "visualDivisionSeparationTimer", 0.5f);
        Set(cell, "visualDivisionSpeedRampTimer", 0.5f);
        Set(cell, "visualEatingPulse", 1f);
        Set(cell, "damageFlashTimer", 0.18f);
        Set(cell, "damagePopupTimer", 0.7f);
        Set(cell, "divisionSeparationTimer", 0.5f);

        Tick(cell, 0.1f);

        Assert.AreEqual(0.08f, (float)Get(cell, "visualDamageFlashTimer"), 1e-5f);
        Assert.AreEqual(0.6f, (float)Get(cell, "visualDamagePopupTimer"), 1e-5f);
        Assert.AreEqual(0.4f, (float)Get(cell, "visualDivisionSeparationTimer"), 1e-5f);
        Assert.AreEqual(1f - 0.1f / 0.28f, (float)Get(cell, "visualEatingPulse"), 1e-5f);
        // Gameplay timers untouched - they belong to FixedUpdate.
        Assert.AreEqual(0.18f, (float)Get(cell, "damageFlashTimer"));
        Assert.AreEqual(0.7f, (float)Get(cell, "damagePopupTimer"));
        Assert.AreEqual(0.5f, (float)Get(cell, "divisionSeparationTimer"));

        Tick(cell, 10f);
        Assert.AreEqual(0f, (float)Get(cell, "visualDamageFlashTimer"));
        Assert.AreEqual(0f, (float)Get(cell, "visualDamagePopupTimer"));
        Assert.AreEqual(0f, (float)Get(cell, "visualEatingPulse"));
    }

    [Test]
    public void TickVisualTimers_advances_death_timer_only_when_dying()
    {
        object cell = NewCell();
        Tick(cell, 0.1f);
        Assert.AreEqual(0f, (float)Get(cell, "visualAnimTimer"));

        Type type = cell.GetType();
        Type animStateType = type.GetNestedType("AnimState");
        type.GetField("animState").SetValue(cell, Enum.Parse(animStateType, "Dying"));
        Tick(cell, 0.1f);
        Assert.AreEqual(0.1f, (float)Get(cell, "visualAnimTimer"), 1e-5f);
    }

    [Test]
    public void TakeDamage_starts_visual_popup_timer()
    {
        object cell = NewCell();
        Set(cell, "energy", 50f);
        cell.GetType().GetMethod("TakeDamage").Invoke(cell, new object[] { 10f });
        Assert.AreEqual(0.7f, (float)Get(cell, "visualDamagePopupTimer"));
        Assert.AreEqual(40f, (float)Get(cell, "energy"));
    }

    static Type CellType => FindType("Bacterium");

    static object NewCell() => Activator.CreateInstance(CellType);

    static void Tick(object cell, float dt) =>
        CellType.GetMethod("TickVisualTimers").Invoke(cell, new object[] { dt });

    static object Get(object target, string name) =>
        target.GetType().GetField(name, BindingFlags.Public | BindingFlags.Instance).GetValue(target);

    static void Set(object target, string name, object value) =>
        target.GetType().GetField(name, BindingFlags.Public | BindingFlags.Instance).SetValue(target, value);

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
}
