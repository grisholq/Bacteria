using System.Collections.Generic;
using UnityEngine;

/// <summary>Simple food system - spawns food randomly, bacteria eat on contact.</summary>
public sealed class BacteriaFoodSystem
{
    public const float FoodEdgeMargin = 1.8f; // boundary margin (1.5) + a bit, so food never lies on the visual border

    private readonly List<Food> foods;
    private readonly Stack<Food> freeFoods = new Stack<Food>();
    private readonly Sprite[] foodSprites;
    private readonly SimulationMap map;
    private Rect WorldBounds => map != null ? map.Bounds : default(Rect);
    private Rect InsetBounds => map != null ? map.InsetBounds(FoodEdgeMargin)
        : new Rect(WorldBounds.xMin + FoodEdgeMargin, WorldBounds.yMin + FoodEdgeMargin,
            WorldBounds.width - FoodEdgeMargin * 2f, WorldBounds.height - FoodEdgeMargin * 2f);
    private readonly BalanceConfig config;
    private readonly SimulationRandom random;
    private float spawnAccumulator;
    // Store only depleted patches. Recover lazily in simulation time.
    private readonly Dictionary<Vector2Int, (float level, double time)> soil = new();
    private double elapsed;

    internal float PatchSize => Mathf.Max(0.1f, config.soilSize);
    internal Vector2Int Patch(Vector2 point) =>
        Vector2Int.FloorToInt((point - map.PlayableBounds.min) / PatchSize);

    public float FertilityAt(Vector2 point)
    {
        if (!soil.TryGetValue(Patch(point), out var patch)) return 1f;
        return Mathf.Clamp01(patch.level + (float)(elapsed - patch.time) / Mathf.Max(1f, config.soilRecovery));
    }

    public void ConsumeFood(Food food)
    {
        if (!food.isMutagen && !food.deathDrop)
            soil[Patch(food.pos)] = (Mathf.Max(0f, FertilityAt(food.pos) - config.soilCost), elapsed);
        RemoveFood(food);
    }

    // Override values from start screen (0 = use config default)
    private float customFoodSpawnRate = 0f;
    private float customFoodEnergy = 0f;

    // Physics hooks provided by the simulation (null in pure-data tests).
    public System.Action<Food> OnFoodCreated;
    public System.Action<Food> OnFoodReleased;
    public bool UsePhysicsBodies = true;

    public BacteriaFoodSystem(List<Food> foods, Sprite[] foodSprites, SimulationMap map, BalanceConfig config, SimulationRandom random)
    {
        this.foods = foods;
        this.foodSprites = foodSprites;
        this.map = map;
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
        elapsed += deltaTime;
        // Spawn food at rate (use custom if set, otherwise config)
        float spawnRate = customFoodSpawnRate > 0f ? customFoodSpawnRate : config.foodSpawnRate;
        spawnAccumulator += spawnRate * deltaTime;
        int toSpawn = Mathf.FloorToInt(spawnAccumulator);
        spawnAccumulator -= toSpawn;

        for (int i = 0; i < toSpawn && foods.Count < config.maxFood; i++)
        {
            SpawnRandomFood();
        }

        // Physics bodies own food motion. Data-only mode keeps the old fallback for pure-data callers.
        const float foodDrag = 3f; // How quickly food slows down
        float minX = InsetBounds.xMin;
        float maxX = InsetBounds.xMax;
        float minY = InsetBounds.yMin;
        float maxY = InsetBounds.yMax;
        for (int i = 0; i < foods.Count; i++)
        {
            Food food = foods[i];
            if (UsePhysicsBodies && food.rb != null)
            {
                food.pos = food.rb.position;
                food.vel = food.rb.linearVelocity;
                continue;
            }

            if (food.vel.sqrMagnitude > 0.0001f)
            {
                food.pos += food.vel * deltaTime;
                food.vel *= Mathf.Exp(-foodDrag * deltaTime);
                if (food.vel.sqrMagnitude < 0.0001f)
                    food.vel = Vector2.zero;
            }

            if (food.pos.x < minX)
            {
                food.pos.x = minX;
                if (food.vel.x < 0f) food.vel.x = 0f;
            }
            if (food.pos.x > maxX)
            {
                food.pos.x = maxX;
                if (food.vel.x > 0f) food.vel.x = 0f;
            }
            if (food.pos.y < minY)
            {
                food.pos.y = minY;
                if (food.vel.y < 0f) food.vel.y = 0f;
            }
            if (food.pos.y > maxY)
            {
                food.pos.y = maxY;
                if (food.vel.y > 0f) food.vel.y = 0f;
            }
        }

        // Clean up eaten food (eaterId != 0 but amount <= 0)
        for (int i = foods.Count - 1; i >= 0; i--)
        {
            Food food = foods[i];
            if (food.amount <= 0f && food.eaterId != 0)
                ReleaseAt(i);
        }
    }

    public void SpawnInitialFood(int playerPieces, int enemyPiecesPerCell, int enemyCount, float energyScale)
    {
        // Spawn near player start area (left side)
        for (int i = 0; i < playerPieces; i++)
        {
            Vector2 pos = new Vector2(
                WorldBounds.xMin + 5f + random.Range(-3f, 3f),
                WorldBounds.center.y + random.Range(-5f, 5f)
            );
            SpawnAt(pos, config.foodEnergy * energyScale);
        }

        // Spawn near enemy areas (right side)
        for (int e = 0; e < enemyCount; e++)
        {
            for (int i = 0; i < enemyPiecesPerCell; i++)
            {
                Vector2 pos = new Vector2(
                    WorldBounds.xMax - 5f + random.Range(-3f, 3f),
                    WorldBounds.center.y + random.Range(-5f, 5f)
                );
                SpawnAt(pos, config.foodEnergy * energyScale);
            }
        }
    }

    public void SpawnDeathFood(Bacterium bacterium, float divisionMemoryEnergy)
    {
        // divisionMemoryEnergy is already the amount to drop (15% of the post-cost energy at birth)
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
            SpawnAt(spawnPos, energyPerPiece, velocity, deathDrop: true);
        }
    }

    public void SpawnRandomFood()
    {
        Rect bounds = InsetBounds;
        Vector2 pos = new Vector2(random.Range(bounds.xMin, bounds.xMax), random.Range(bounds.yMin, bounds.yMax));
        float fertility = FertilityAt(pos);
        if (fertility < 1f && random.Value() >= fertility) return;
        float energy = customFoodEnergy > 0f ? customFoodEnergy : config.foodEnergy;
        SpawnAt(pos, energy);
    }

    private void SpawnAt(Vector2 pos, float energy, Vector2 velocity = default, bool deathDrop = false)
    {
        if (foodSprites == null || foodSprites.Length == 0) return;

        // Clamp food to reachable bounds so bacteria can reach it (matches cell boundary margin).
        pos = new Vector2(
            Mathf.Clamp(pos.x, InsetBounds.xMin, InsetBounds.xMax),
            Mathf.Clamp(pos.y, InsetBounds.yMin, InsetBounds.yMax));

        // One seeded draw per spawn. Each of the 100 buckets contains all six shapes.
        int roll = random.Range(0, 100 * Food.ShapeCount);
        bool mutagen = !deathDrop && roll < 3 * Food.ShapeCount;
        Food food = freeFoods.Count == 0 ? new Food() : freeFoods.Pop();
        food.pos = pos;
        food.vel = velocity;
        food.deathDrop = deathDrop;
        food.isMutagen = mutagen;
        food.amount = mutagen ? 0f : energy;
        food.radius = config.foodRadius;
        food.variant = roll % Food.ShapeCount;
        food.eaterId = 0;
        food.visualSpawnTime = -1f;
        food.visualSpin = 0f;
        foods.Add(food);
        if (UsePhysicsBodies) OnFoodCreated?.Invoke(food);
    }

    public void RemoveFood(Food food)
    {
        if (food == null) return;
        int index = foods.IndexOf(food);
        if (index >= 0) ReleaseAt(index);
    }

    private void ReleaseAt(int index)
    {
        Food food = foods[index];
        foods.RemoveAt(index);
        food.generation++; // Invalidate sight references before this instance can be reused.
        for (int i = 0; i < food.claimants.Count; i++)
        {
            Bacterium claimant = food.claimants[i];
            if (claimant != null && claimant.targetFood == food)
                claimant.targetFood = null;
        }
        food.claimants.Clear();
        OnFoodReleased?.Invoke(food);
        freeFoods.Push(food);
    }

    // Bodies belong to the current physics scene, which may be unloaded on restart.
    public void Clear()
    {
        soil.Clear();
        elapsed = 0;
        while (foods.Count > 0) ReleaseAt(foods.Count - 1);
        while (freeFoods.Count > 0)
        {
            Food food = freeFoods.Pop();
            if (food.go == null) continue;
            if (Application.isPlaying) Object.Destroy(food.go);
            else Object.DestroyImmediate(food.go);
        }
    }

    public void AddFood(Vector2 pos, float energy)
    {
        SpawnAt(pos, energy, Vector2.zero);
    }

    public IReadOnlyList<Food> GetFoods() => foods;
}
