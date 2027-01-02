using UnityEngine;

/// <summary>Pure energy formulas shared by simulation and start-screen preview.</summary>
public static class BacteriaEnergySystem
{
    // Each maximum is 5x the default stat. Fit the power curves through both costs.
    // Capacity here already includes the 1.2x multiplier (100 -> 120, 500 -> 600).
    private const float SpeedCost = 0.64f;
    private const float SearchCost = 0.315f;
    private const float CapacityCost = 1.3966925f;
    private static readonly float SpeedPower = Mathf.Log(7.16f / SpeedCost, 5f);
    private static readonly float SearchPower = Mathf.Log(4.86f / SearchCost, 5f);
    private static readonly float CapacityPower = Mathf.Log(8.90f / CapacityCost, 5f);

    public const float CostMultiplier = 0.3f;
    public const float DivisionThreshold = 0.4f;

    public static float MaintenanceCost(float speed, float searchRadius,
        float energyCapacity, float baseCost, float speedFactor = 1f, float sightFactor = 1f)
    {
        return CostMultiplier * (baseCost + speedFactor * SpeedCost * Mathf.Pow(Mathf.Max(0f, speed) / 2f, SpeedPower)
            + sightFactor * SearchCost * Mathf.Pow(Mathf.Max(0f, searchRadius) / 3f, SearchPower)
            + CapacityCost * Mathf.Pow(Mathf.Max(0f, energyCapacity) / 120f, CapacityPower));
    }

    public static float DivisionCost(float maxChance, float capacity) =>
        CostMultiplier * Mathf.Clamp01(maxChance) * Mathf.Max(0f, capacity);

    public static float DivisionChance(float maxChance, float energyFraction) =>
        Mathf.Clamp01(maxChance) * Mathf.InverseLerp(DivisionThreshold, 1f, energyFraction);
}
