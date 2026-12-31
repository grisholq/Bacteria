using System.Collections.Generic;
using UnityEngine;

// A reference kept across simulation steps must belong to the same life.
internal readonly struct BacteriumRef
{
    private readonly Bacterium cell;
    private readonly long id;

    public BacteriumRef(Bacterium cell)
    {
        this.cell = cell;
        id = cell?.lifeId ?? 0;
    }

    public bool Expired => cell != null && cell.lifeId != id;
    public Bacterium Value => Expired ? null : cell;
}

public sealed class Bacterium
{
    public Vector2 pos;
    public Vector2 VisualPosition => go != null ? (Vector2)go.transform.position : pos;
    public Vector2 vel;
    public float energy;
    public float energyCapacity;
    public float speed;
    public bool sleeping;
    internal float visibility = 1f;
    private float withoutFood, awakeRemaining, wakeDelay;

    public void TickSleep(float dt, BalanceConfig config)
    {
        awakeRemaining = Mathf.Max(0f, awakeRemaining - dt);
        float radius = detectionRadius * (sleeping ? config.sleepSight : 1f);
        foreach (var item in sight.foods)
        {
            Food food = item.Value;
            if (food == null || food.eaterId != 0 || food.isMutagen || (food.pos - pos).sqrMagnitude > radius * radius) continue;
            withoutFood = 0f;
            if (sleeping) Wake();
            return;
        }
        withoutFood += dt;
        if (sleeping || awakeRemaining > 0f || withoutFood < config.sleepDelay || energy <= 0f ||
            EnergyFraction >= config.sleepThreshold || divisionSeparationTimer > 0f ||
            battleDamageCooldown > 0f || targetEnemy != null) return;
        sleeping = true;
        visibility = config.sleepVisibility;
        wakeDelay = config.wakeCooldown;
        wantToAttack = wantsToFlee = attackDecisionHadEnemy = false;
        attackDecisionTimer = 0f;
    }

    private void Wake()
    {
        sleeping = false;
        visibility = 1f;
        awakeRemaining = wakeDelay;
        withoutFood = 0f;
    }

    public float detectionRadius; // Radius within which cell notices any objects (food, enemies)
    // Recalculate the three power curves only when the traits change.
    public float TraitCostPerSecond { get; private set; }

    public float MaintenancePerSecond(BalanceConfig config)
    {
        // Cached trait costs already include the multiplier.
        float cost = config.baseMaintenanceCost * BacteriaEnergySystem.CostMultiplier + TraitCostPerSecond;
        return sleeping ? cost * config.sleepCost : cost;
    }

    private void RefreshTraitCost() =>
        TraitCostPerSecond = BacteriaEnergySystem.MaintenanceCost(speed, detectionRadius, energyCapacity, 0f);

    internal void MutateInheritedTraits(SimulationRandom random, Vector2 range)
    {
        if (range.y == 0f) return;
        float Mutate(float value)
        {
            float delta = random.Range(range.x, range.y);
            return value * (random.Value() < 0.5f ? 1f - delta : 1f + delta);
        }

        speed = Mutate(speed);
        detectionRadius = Mutate(detectionRadius);
        energyCapacity = Mutate(energyCapacity);
        divisionChanceMax = Mathf.Clamp01(Mutate(divisionChanceMax));
        RefreshTraitCost();
    }

    public float age;
    public Color baseColor;
    public string speciesId;
    public bool isEnemy;
    public int teamId;

    // Movement
    public float wanderAngle;
    public float wanderTimer;

    public bool wantToAttack = true; // Whether cell currently wants to attack (for compatibility)
    public bool wantsToFlee;
    public Vector2 fleeDirection;
    public float fleeTimer; // countdown to the next flee-heading rethink
    public float attackDecisionTimer;
    public bool attackDecisionHadEnemy;
    private BacteriumRef enemy;
    public Bacterium targetEnemy
    {
        get => enemy.Value;
        set => enemy = new BacteriumRef(value);
    }
    public float targetEnemyTimer;
    public Food targetFood;
    internal readonly BacteriumSight sight = new BacteriumSight();
    public float postImpulseFleeTimer = 0f; // Flee decision window after collision
    public float battleDamageCooldown = 0f;
    public BacteriumStatus status = BacteriumStatus.Moving;

    // Visual feedback
    public float eatingPulse;
    public int visualGeneration;
    public Vector2 impactNormal;
    public float damageFlashTimer;
    public float damagePopupTimer; // remaining time to show the hit bar

    // Render-side copies ticked in Update (Time.deltaTime) so visuals stay smooth
    // between FixedUpdate steps at low simulation speeds. Gameplay uses the originals.
    public float visualEatingPulse;
    public float visualDamageFlashTimer;
    public float visualDamagePopupTimer;
    public float visualAnimTimer;
    public float visualDivisionSeparationTimer;
    public float visualDivisionSpeedRampTimer;
    public float lastDamageTaken;
    public float energyBeforeHit;

    // Energy memorized at division (30% of parent split between 2 daughters = 15% each)
    // Drops as food on death
    public float divisionMemoryEnergy;

    // Animation (death only; division is physics-driven)
    public enum AnimState { None, Dividing, Dying }
    public AnimState animState = AnimState.None;
    public float animTimer = 0f;
    public Vector2 animDirection; // legacy, unused
    public float animScale = 1f; // Scale multiplier for animations

    // Post-division separation and visual growth
    public float divisionSeparationTimer = 0f;
    public float divisionSpeedRampTimer = 0f;

    // Per-bacterium tunables (from start settings)
    public float divisionChanceMax = 0.07f;

    public const float DamagePopupDuration = 0.7f;
    public const float MutagenDuration = 10f;
    public const int MutagenPercent = 5;
    private const float MutagenFactor = 1f + MutagenPercent / 100f;
    public float mutagenRemaining;
    private (float speed, float capacity, float radius) beforeMutagen;

    internal (float speed, float capacity, float radius) PermanentTraits =>
        mutagenRemaining > 0f ? beforeMutagen : (speed, energyCapacity, detectionRadius);

    private static long nextLifeId;
    public long lifeId;

    public void Initialize(Vector2 position, int team, bool hostile, string species, Color color,
        float moveSpeed, float capacity, float radius, float chance, float angle, float timer)
    {
        lifeId = ++nextLifeId;
        sleeping = false;
        visibility = 1f;
        awakeRemaining = withoutFood = wakeDelay = 0f;
        sight.Reset();
        pos = position;
        teamId = team;
        isEnemy = hostile;
        speciesId = species;
        baseColor = color;
        speed = moveSpeed;
        energy = energyCapacity = capacity;
        detectionRadius = radius;
        RefreshTraitCost();
        divisionChanceMax = chance;
        wanderAngle = angle;
        wanderTimer = timer;

        vel = fleeDirection = impactNormal = animDirection = Vector2.zero;
        age = divisionMemoryEnergy = mutagenRemaining = 0f;
        beforeMutagen = default;
        status = BacteriumStatus.Moving;
        wantToAttack = true;
        wantsToFlee = attackDecisionHadEnemy = false;
        targetEnemy = null;
        targetFood = null;
        targetEnemyTimer = attackDecisionTimer = fleeTimer = postImpulseFleeTimer = battleDamageCooldown = 0f;
        lastDamageTaken = energyBeforeHit = 0f;
        eatingPulse = damageFlashTimer = damagePopupTimer = 0f;
        visualEatingPulse = visualDamageFlashTimer = visualDamagePopupTimer = 0f;
        visualGeneration = 0;
        animState = AnimState.None;
        animScale = 1f;
        animTimer = visualAnimTimer = 0f;
        divisionSeparationTimer = visualDivisionSeparationTimer = 0f;
        divisionSpeedRampTimer = visualDivisionSpeedRampTimer = 0f;
    }

    public void Consume(Food food, float gainMultiplier)
    {
        if (!food.isMutagen)
        {
            energy = Mathf.Min(energy + food.amount * gainMultiplier, energyCapacity);
            return;
        }

        if (mutagenRemaining <= 0f)
        {
            beforeMutagen = (speed, energyCapacity, detectionRadius);
            speed *= MutagenFactor;
            energyCapacity *= MutagenFactor;
            detectionRadius *= MutagenFactor;
            RefreshTraitCost();
        }
        mutagenRemaining = MutagenDuration;
    }

    public void TakeDamage(float damage)
    {
        if (sleeping && damage > 0f) Wake();
        energyBeforeHit = energy;
        lastDamageTaken = damage;
        damagePopupTimer = DamagePopupDuration;
        visualDamagePopupTimer = DamagePopupDuration;
        energy -= damage;
    }

    public void TickVisualTimers(float deltaTime)
    {
        if (deltaTime <= 0f) return;
        visualDamageFlashTimer = Mathf.Max(0f, visualDamageFlashTimer - deltaTime);
        visualDamagePopupTimer = Mathf.Max(0f, visualDamagePopupTimer - deltaTime);
        visualDivisionSeparationTimer = Mathf.Max(0f, visualDivisionSeparationTimer - deltaTime);
        visualDivisionSpeedRampTimer = Mathf.Max(0f, visualDivisionSpeedRampTimer - deltaTime);
        visualEatingPulse = Mathf.Max(0f, visualEatingPulse - deltaTime / 0.28f);
        if (animState == AnimState.Dying) visualAnimTimer += deltaTime;
    }

    public void TickMutagen(float deltaTime)
    {
        if (mutagenRemaining <= 0f) return;
        if (mutagenRemaining > deltaTime)
        {
            mutagenRemaining -= deltaTime;
            return;
        }
        ClearMutagen();
        energy = Mathf.Min(energy, energyCapacity);
    }

    public void ClearMutagen()
    {
        if (mutagenRemaining <= 0f) return;
        (speed, energyCapacity, detectionRadius) = beforeMutagen;
        RefreshTraitCost();
        mutagenRemaining = 0f;
    }

    public float DivisionCost => BacteriaEnergySystem.DivisionCost(divisionChanceMax, energyCapacity);
    private float EnergyFraction => energyCapacity > 0f ? energy / energyCapacity : 0f;
    public bool CanDivide => !sleeping && divisionChanceMax > 0f && EnergyFraction > BacteriaEnergySystem.DivisionThreshold
        && energy > DivisionCost;

    public float DivisionChance()
    {
        if (!CanDivide) return 0f;
        float chance = BacteriaEnergySystem.DivisionChance(divisionChanceMax, EnergyFraction);
        return mutagenRemaining > 0f ? Mathf.Min(divisionChanceMax, chance * MutagenFactor) : chance;
    }

    // Physics runtime
    internal BacteriaPhysicsAgent agent;
    public GameObject go;
    public Rigidbody2D rb;
    public CircleCollider2D col;
}

public sealed class Food
{
    public const int ShapeCount = 6;
    internal long generation;
    public bool isMutagen, deathDrop;
    public int SpriteIndex => isMutagen ? ShapeCount : variant;
    public Vector2 pos;
    public Vector2 vel; // velocity for ejected food (death drops)
    public float amount; // energy value
    public float radius;
    public int variant;
    public float visualSpawnTime = -1f;
    public float visualSpin;
    public long eaterId; // 0 = free
    public readonly System.Collections.Generic.List<Bacterium> claimants = new System.Collections.Generic.List<Bacterium>();

    // Physics runtime
    public GameObject go;
    public Rigidbody2D rb;
    public FoodPhysicsAgent agent;
    public CircleCollider2D col;
}

public enum CombatPolicy
{
    Flee,
    Situational,
    Fight
}

public enum UpgradeType
{
    Speed,
    EnergyCapacity,
    FoodSearch
}


