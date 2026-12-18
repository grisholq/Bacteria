using System.Collections.Generic;
using UnityEngine;

/// <summary>Simple food system - spawns food randomly, bacteria eat on contact.</summary>
public sealed class BacteriaFoodSystem
{
    private readonly List<Food> foods;
    private readonly Sprite[] foodSprites;
    private readonly Rect worldBounds;
    private readonly BalanceConfig config;
    private readonly SimulationRandom random;
    private float spawnAccumulator;

    // Override values from start screen (0 = use config default)
    private float customFoodSpawnRate = 0f;
    private float customFoodEnergy = 0f;

    public BacteriaFoodSystem(List<Food> foods, Sprite[] foodSprites, Rect worldBounds, BalanceConfig config, SimulationRandom random)
    {
        this.foods = foods;
        this.foodSprites = foodSprites;
        this.worldBounds = worldBounds;
        this.config = config;
        this.random = random;
    }

    public void SetCustomSpawnRate(float rate)
    {
        customFoodSpawnRate = rate;
    }

    public void SetCustomFoodEnergy(float energy)
    {
        customFoodEnergy = energy;
    }

    public void ResetSpawnTimer()
    {
        spawnAccumulator = 0f;
    }

    public void Update(float deltaTime)
    {
        // Spawn food at rate (use custom if set, otherwise config)
        float spawnRate = customFoodSpawnRate > 0f ? customFoodSpawnRate : config.foodSpawnRate;
        spawnAccumulator += spawnRate * deltaTime;
        int toSpawn = Mathf.FloorToInt(spawnAccumulator);
        spawnAccumulator -= toSpawn;

        for (int i = 0; i < toSpawn && foods.Count < config.maxFood; i++)
        {
            SpawnRandomFood();
        }

        // Update food physics - move ejected food and apply drag
        const float foodDrag = 3f; // How quickly food slows down
        for (int i = 0; i < foods.Count; i++)
        {
            Food food = foods[i];
            if (food.vel.sqrMagnitude > 0.0001f)
            {
                food.pos += food.vel * deltaTime;
                // Apply drag to slow down over time
                food.vel *= Mathf.Exp(-foodDrag * deltaTime);
                // Stop very small velocities
                if (food.vel.sqrMagnitude < 0.0001f)
                    food.vel = Vector2.zero;
            }
            // Keep food within world bounds - clamp position if it went outside
            if (food.pos.x < worldBounds.xMin) food.pos.x = worldBounds.xMin;
            if (food.pos.x > worldBounds.xMax) food.pos.x = worldBounds.xMax;
            if (food.pos.y < worldBounds.yMin) food.pos.y = worldBounds.yMin;
            if (food.pos.y > worldBounds.yMax) food.pos.y = worldBounds.yMax;
        }

        // Clean up eaten food (eaterId != 0 but amount <= 0)
        for (int i = foods.Count - 1; i >= 0; i--)
        {
            if (foods[i].amount <= 0f && foods[i].eaterId != 0)
            {
                foods.RemoveAt(i);
            }
        }
    }

    public void SpawnInitialFood(int playerPieces, int enemyPiecesPerCell, int enemyCount, float energyScale)
    {
        // Spawn near player start area (left side)
        for (int i = 0; i < playerPieces; i++)
        {
            Vector2 pos = new Vector2(
                worldBounds.xMin + 5f + random.Range(-3f, 3f),
                worldBounds.center.y + random.Range(-5f, 5f)
            );
            SpawnAt(pos, config.foodEnergy * energyScale);
        }

        // Spawn near enemy areas (right side)
        for (int e = 0; e < enemyCount; e++)
        {
            for (int i = 0; i < enemyPiecesPerCell; i++)
            {
                Vector2 pos = new Vector2(
                    worldBounds.xMax - 5f + random.Range(-3f, 3f),
                    worldBounds.center.y + random.Range(-5f, 5f)
                );
                SpawnAt(pos, config.foodEnergy * energyScale);
            }
        }
    }

    public void SpawnDeathFood(Bacterium bacterium, float divisionMemoryEnergy)
    {
        // divisionMemoryEnergy is already the amount to drop (15% of parent energy at division)
        if (divisionMemoryEnergy <= 0f) return;

        int pieceCount = random.Range(2, 4); // 2 or 3 pieces
        float energyPerPiece = divisionMemoryEnergy / pieceCount;
        for (int i = 0; i < pieceCount; i++)
        {
            // All pieces spawn from center of bacterium
            Vector2 spawnPos = bacterium.pos;
            // Random direction and speed for ejection
            float angle = random.Range(0f, 360f) * Mathf.Deg2Rad;
            float speed = random.Range(2f, 5f);
            Vector2 velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
            SpawnAt(spawnPos, energyPerPiece, velocity);
        }
    }

    public void SpawnRandomFood()
    {
        Vector2 pos = new Vector2(
            random.Range(worldBounds.xMin + 1f, worldBounds.xMax - 1f),
            random.Range(worldBounds.yMin + 1f, worldBounds.yMax - 1f)
        );
        float energy = customFoodEnergy > 0f ? customFoodEnergy : config.foodEnergy;
        SpawnAt(pos, energy);
    }

    private void SpawnAt(Vector2 pos, float energy, Vector2 velocity = default)
    {
        if (foodSprites == null || foodSprites.Length == 0) return;

        // Clamp food position to world bounds to prevent spawning outside the world
        pos.x = Mathf.Clamp(pos.x, worldBounds.xMin, worldBounds.xMax);
        pos.y = Mathf.Clamp(pos.y, worldBounds.yMin, worldBounds.yMax);

        Food food = new Food
        {
            pos = pos,
            vel = velocity,
            amount = energy,
            radius = config.foodRadius,
            variant = random.Range(0, foodSprites.Length),
            eaterId = 0
        };
        foods.Add(food);
    }

    public void AddFood(Vector2 pos, float energy)
    {
        SpawnAt(pos, energy, Vector2.zero);
    }

    public Rect GetWorldBounds() => worldBounds;
    public IReadOnlyList<Food> GetFoods() => foods;
}