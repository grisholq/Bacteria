using UnityEngine;

[CreateAssetMenu(menuName = "Bacteria Simulation/Balance Config", fileName = "BalanceConfig")]
public sealed class BalanceConfig : ScriptableObject
{
    [Header("Reproducibility")]
    public int randomSeed = 67321;

    [Header("Energy costs (energy per simulation second)")]
    [Min(0f)] public float baseMaintenanceCost = 0.7f;
    [Min(0f)] public float kSpeed = 0.05f;
    [Min(0f)] public float kSearch = 0.02f;
    [Range(0f, 2f)] public float foodEnergyGainMultiplier = 1f;
    [Min(0.1f)] public float globalEnergyCapacityMultiplier = 1f;

    [Header("Fertility")]
    [Min(0.1f)] public float soilSize = 5f;
    [Range(0, 1)] public float soilCost = 0.05f;
    [Min(1)] public float soilRecovery = 60f;

    [Header("Dormancy")]
    [Range(0, 1)] public float sleepThreshold = 0.1f;
    [Min(0)] public float sleepDelay = 3f;
    [Min(0)] public float wakeCooldown = 5f;
    [Range(0, 1)] public float sleepCost = 0.02f;
    [Range(0, 1)] public float sleepSight = 0.5f;
    [Range(0, 1)] public float sleepVisibility = 0.2f;

    [Header("Spores")]
    [Range(0, 1)] public float starvationSporeChance = 0.04285714f;
    [Range(0, 1)] public float combatSporeChance = 0.01428571f;
    [Min(1)] public float sporeLifetime = 180f;
    [Min(0)] public float sporeMaturity = 15f;
    [Min(0.1f)] public float sporeRadius = 2f;
    [Min(1)] public int sporeMeals = 3;

    [Header("Perception")]
    [Min(0.02f)] public float visionInterval = 0.25f;

    public float EffectiveEnergyCapacity(float configuredCapacity) =>
        configuredCapacity * globalEnergyCapacityMultiplier;

    [Header("Food")]
    [Min(0f)] public float foodSpawnRate = 2f;
    [Min(1)] public int maxFood = 200;
    [Min(0.1f)] public float foodEnergy = 10f;
    [Min(0.05f)] public float foodRadius = 0.15f;

    [Header("Initial state")]
    [Range(0f, 1f)] public float initialPlayerEnergyFraction = 0.5f;
    [Range(0f, 1f)] public float initialEnemyEnergyFraction = 0.5f;

    [Header("Enemy ecology (simple)")]
    public bool enemyEvolution = false;
    [Min(0)] public int initialEnemyPopulation = 5;
    [Min(1)] public int enemyCarryingCapacity = 20;
    [Min(0f)] public float enemySpawnRate = 0.5f;

    [Header("World")]
    [Min(1f)] public float worldWidth = 50f;
    [Min(1f)] public float worldHeight = 50f;
}
