using UnityEngine;

/// <summary>Persisted start-screen simulation settings.</summary>
public sealed class SimulationSettings
{
    public float FoodSpawnRate { get; set; }
    public float FoodEnergy { get; set; }
    public int InitialFoodCount { get; set; }
    public int PlayerStartCount { get; set; }
    public int EnemyStartCount { get; set; }
    public float PlayerSpeed { get; set; }
    public float PlayerEnergyCapacity { get; set; }
    public float PlayerSearchRadius { get; set; }
    public float PlayerDivisionChance { get; set; }
    public float EnemySpeed { get; set; }
    public float EnemyEnergyCapacity { get; set; }
    public float EnemySearchRadius { get; set; }
    public float EnemyDivisionChance { get; set; }
    public float MapSize { get; set; }
    public const int DefaultLifeLimit = 300;
    public int PlayerLifeLimit { get; set; } = DefaultLifeLimit;
    public int EnemyLifeLimit { get; set; } = DefaultLifeLimit;
    public static readonly Vector2 DefaultMutations = new Vector2(0, 10);
    public Vector2 PlayerMutations { get; set; } = DefaultMutations;
    public Vector2 EnemyMutations { get; set; } = DefaultMutations;

    public static SimulationSettings CreateDefaults(float foodSpawnRate, float foodEnergy,
        int initialFoodCount, int playerStartCount, int enemyStartCount, float playerSpeed, float playerEnergyCapacity,
        float playerSearchRadius, float playerDivisionChance, float enemySpeed,
        float enemyEnergyCapacity, float enemySearchRadius, float enemyDivisionChance,
        float mapSize)
    {
        return new SimulationSettings
        {
            FoodSpawnRate = foodSpawnRate,
            FoodEnergy = foodEnergy,
            InitialFoodCount = initialFoodCount,
            PlayerStartCount = playerStartCount,
            EnemyStartCount = enemyStartCount,
            PlayerSpeed = playerSpeed,
            PlayerEnergyCapacity = playerEnergyCapacity,
            PlayerSearchRadius = playerSearchRadius,
            PlayerDivisionChance = playerDivisionChance,
            EnemySpeed = enemySpeed,
            EnemyEnergyCapacity = enemyEnergyCapacity,
            EnemySearchRadius = enemySearchRadius,
            EnemyDivisionChance = enemyDivisionChance,
            MapSize = mapSize
        };
    }
}
