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
    public float fat;
    public bool FatBonus => fat > 0f && EnergyFraction > .7f && CanDivide;

    public float FatForMaintenance(float cost)
    {
        if (fat <= 0f) return 0f;
        float fraction = EnergyFraction;
        float share = fraction > .7f ? 0f : fraction > .5f ? .5f : fraction > .25f ? .8f : .95f;
        return Mathf.Min(fat, cost * share);
    }

    public void SpendMaintenance(float cost)
    {
        float fromFat = FatForMaintenance(cost);
        fat -= fromFat;
        energy -= cost - fromFat;
    }

    public float speed;
    private BalanceConfig economy;
    public bool SavingEnergy => economy is not null;
    private float SpeedFactor => SavingEnergy ? economy.economySpeed : 1f;
    private float SightFactor => SavingEnergy ? economy.economySight : 1f;
    public float EffectiveSpeed => speed * SpeedFactor * AgeFactor;
    public float EffectiveRadius => detectionRadius * SightFactor * AgeFactor;
    public float EffectiveCapacity => energyCapacity * AgeFactor;

    public void UpdateEnergyMode(BalanceConfig config)
    {
        bool save = energy > 0f && (SavingEnergy ? EnergyFraction < config.economyExit :
            EnergyFraction <= config.economyEnter);
        if (save == SavingEnergy) return;
        economy = save ? config : null;
        RefreshTraitCost();
        sight.remaining = 0f;
    }

    public float detectionRadius; // Radius within which cell notices any objects (food, enemies)
    // Recalculate the curves only when traits or energy mode change.
    public float TraitCostPerSecond { get; private set; }

    public float MaintenancePerSecond(BalanceConfig config)
    {
        // Cached trait costs already include the multiplier.
        return config.baseMaintenanceCost * BacteriaEnergySystem.CostMultiplier + TraitCostPerSecond;
    }

    private void RefreshTraitCost() =>
        TraitCostPerSecond = BacteriaEnergySystem.MaintenanceCost(speed, detectionRadius, energyCapacity, 0f,
            SpeedFactor, SightFactor);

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
    public int lifeLimit;
    private double elapsedLife;
    private float deathAge;
    public bool ExpiredFromAge => lifeLimit > 0 && age >= deathAge;
    public float AgeFactor { get; private set; } = 1f;

    public void SetLifeLimit(int limit, float roll)
    {
        lifeLimit = limit;
        // Sample the cubic cumulative probability once, independently of the update rate.
        deathAge = Mathf.Lerp(.6f * limit, limit, Mathf.Pow(Mathf.Clamp01(roll), 1f / 3f));
    }

    public bool AdvanceAge(float dt)
    {
        if (dt <= 0f || animState == AnimState.Dying) return false;
        if (lifeLimit == 0)
        {
            age += dt;
            return false;
        }
        elapsedLife += dt;
        age = Mathf.Min((float)elapsedLife, deathAge);
        AgeFactor = 1f + .3f * Mathf.Clamp01(2f * age / lifeLimit);
        return ExpiredFromAge;
    }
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
    private BacteriumRef pursuer;
    public Bacterium Pursuer
    {
        get => pursuer.Value;
        set => pursuer = new BacteriumRef(value);
    }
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
    private float visualEnergyScale;
    private float TargetEnergyScale => 1f + .3f * Mathf.InverseLerp(.25f, 1f, EnergyFraction);
    public float VisualEnergyScale => visualEnergyScale > 0f ? visualEnergyScale : TargetEnergyScale;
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
        economy = null;
        Pursuer = null;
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
        age = fat = divisionMemoryEnergy = mutagenRemaining = 0f;
        elapsedLife = deathAge = lifeLimit = 0;
        AgeFactor = 1f;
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
        visualEnergyScale = 0f;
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
            float gain = food.amount * gainMultiplier;
            float usable = Mathf.Min(gain, Mathf.Max(0f, EffectiveCapacity - energy));
            energy += usable;
            fat = Mathf.Min(EffectiveCapacity, fat + (gain - usable));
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
        energyBeforeHit = energy;
        lastDamageTaken = damage;
        damagePopupTimer = DamagePopupDuration;
        visualDamagePopupTimer = DamagePopupDuration;
        energy -= damage;
    }

    public void TickVisualTimers(float deltaTime)
    {
        if (deltaTime <= 0f) return;
        float targetScale = TargetEnergyScale;
        visualEnergyScale = visualEnergyScale == 0f ? targetScale
            : Mathf.MoveTowards(visualEnergyScale, targetScale, 1.5f * deltaTime);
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
        energy = Mathf.Min(energy, EffectiveCapacity);
    }

    public void ClearMutagen()
    {
        if (mutagenRemaining <= 0f) return;
        (speed, energyCapacity, detectionRadius) = beforeMutagen;
        fat = Mathf.Min(fat, EffectiveCapacity);
        RefreshTraitCost();
        mutagenRemaining = 0f;
    }

    public float DivisionCost => BacteriaEnergySystem.DivisionCost(divisionChanceMax, energyCapacity);
    public float EnergyFraction => EffectiveCapacity > 0f ? energy / EffectiveCapacity : 0f;
    public bool CanDivide => divisionChanceMax > 0f && EnergyFraction > BacteriaEnergySystem.DivisionThreshold
        && energy > DivisionCost;

    public float DivisionChance()
    {
        if (!CanDivide) return 0f;
        float chance = BacteriaEnergySystem.DivisionChance(divisionChanceMax, EnergyFraction);
        if (mutagenRemaining > 0f) chance = Mathf.Min(divisionChanceMax, chance * MutagenFactor);
        return Mathf.Min(1f, chance * AgeFactor * (FatBonus ? 1.2f : 1f));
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


