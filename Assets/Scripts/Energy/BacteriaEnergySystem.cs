using UnityEngine;

/// <summary>Pure energy formulas shared by simulation and start-screen preview.</summary>
public static class BacteriaEnergySystem
{
    public const float MaintenanceSpeedFactor = 0.08f;
    public const float MaintenanceSearchFactor = 0.05f;
    public const float MaintenanceCapacityFactor = 0.15f;
    public const float DivisionCostPerPercent = 0.8f;
    public const float MinDivisionChance = 0.01f;
    public const float MaxDivisionChance = 0.07f;

    public static float PreviewMaintenanceCost(float speed, float searchRadius, float energyCapacity)
    {
        return MaintenanceSpeedFactor * speed * speed +
            MaintenanceSearchFactor * searchRadius +
            MaintenanceCapacityFactor * Mathf.Sqrt(Mathf.Max(0f, energyCapacity));
    }

    public static float MaintenanceCost(float speed, float searchRadius, float attack, float defense,
        float energyCapacity, float baseCost, float kAttack, float kDefense)
    {
        return baseCost + PreviewMaintenanceCost(speed, searchRadius, energyCapacity) +
            kAttack * attack + kDefense * defense;
    }

    public static float DivisionCost(float divisionChanceMax)
    {
        return divisionChanceMax * 100f * DivisionCostPerPercent;
    }

    public static float PreviewDivisionCost(float divisionChancePercent)
    {
        return Mathf.Max(0f, divisionChancePercent) * DivisionCostPerPercent;
    }

    public static float DivisionChance(float minChance, float maxChance, float energyFraction)
    {
        float max = Mathf.Max(0.0001f, maxChance);
        float min = Mathf.Min(minChance, max);
        return min * Mathf.Pow(max / min, energyFraction);
    }
}
