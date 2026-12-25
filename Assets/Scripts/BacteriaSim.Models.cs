using System.Collections.Generic;
using UnityEngine;

public sealed class Bacterium
{
    public Vector2 pos;
    public Vector2 vel;
    public float energy;
    public float energyCapacity;
    public float speed;
    public float detectionRadius; // Radius within which cell notices any objects (food, enemies)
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
    public Bacterium targetEnemy;
    public float targetEnemyTimer;
    public Food targetFood;
    public float postImpulseFleeTimer = 0f; // Flee decision window after collision
    public float battleDamageCooldown = 0f;
    public BacteriumStatus status = BacteriumStatus.Moving;

    // Visual feedback
    public float eatingPulse;
    public int visualGeneration;
    public Vector2 impactNormal;
    public float damageFlashTimer;
    public float damagePopupTimer; // remaining time to show the hit bar/number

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
    public Vector2 damagePopupSpawnPos; // world point of the hit, fixed for the popup lifetime
    public int damagePopupSeq; // increments on every hit so pooled popups restart their tween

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
        }
        mutagenRemaining = MutagenDuration;
    }

    public void TakeDamage(float damage)
    {
        energyBeforeHit = energy;
        lastDamageTaken = damage;
        damagePopupTimer = DamagePopupDuration;
        visualDamagePopupTimer = DamagePopupDuration;
        damagePopupSpawnPos = go != null ? (Vector2)go.transform.position : pos;
        damagePopupSeq++;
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
        mutagenRemaining = 0f;
    }

    public float DivisionChance()
    {
        float fraction = energyCapacity > 0f ? energy / energyCapacity : 0f;
        float chance = BacteriaEnergySystem.DivisionChance(BacteriaEnergySystem.MinDivisionChance, divisionChanceMax, fraction);
        return mutagenRemaining > 0f ? Mathf.Min(1f, chance * MutagenFactor) : chance;
    }

    // Physics runtime
    public GameObject go;
    public Rigidbody2D rb;
    public CircleCollider2D col;
}

public sealed class Food
{
    public const int ShapeCount = 6;
    public bool isMutagen;
    public int SpriteIndex => isMutagen ? ShapeCount : variant;
    public Vector2 pos;
    public Vector2 vel; // velocity for ejected food (death drops)
    public float amount; // energy value
    public float radius;
    public int variant;
    public long eaterId; // 0 = free
    public readonly System.Collections.Generic.List<Bacterium> claimants = new System.Collections.Generic.List<Bacterium>();

    // Physics runtime
    public GameObject go;
    public Rigidbody2D rb;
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

/// <summary>Independent damage numbers that live until their own animation expires.</summary>
public sealed class DamagePopupState
{
    public const float Duration = 0.7f / 1.5f;

    public sealed class Entry
    {
        public Vector2 spawnPos;
        public float damage;
        public Color color;
        public float remaining;
        public bool active;
        public int spawnId;
        public float Progress => 1f - Mathf.Clamp01(remaining / Duration);
    }

    private readonly List<Entry> entries = new List<Entry>();
    private int nextSpawnId;

    public List<Entry> Entries => entries;

    public Entry Spawn(Vector2 pos, float damage, Color color)
    {
        Entry entry = null;
        for (int i = 0; i < entries.Count; i++)
        {
            if (!entries[i].active) { entry = entries[i]; break; }
        }
        if (entry == null)
        {
            entry = new Entry();
            entries.Add(entry);
        }
        nextSpawnId++;
        entry.spawnPos = pos;
        entry.damage = damage;
        entry.color = color;
        entry.remaining = Duration;
        entry.active = true;
        entry.spawnId = nextSpawnId;
        return entry;
    }

    public void Tick(float deltaTime)
    {
        for (int i = 0; i < entries.Count; i++)
        {
            Entry entry = entries[i];
            if (!entry.active) continue;
            entry.remaining -= deltaTime;
            if (entry.remaining <= 0f)
            {
                entry.remaining = 0f;
                entry.active = false;
            }
        }
    }

    public void Clear()
    {
        for (int i = 0; i < entries.Count; i++)
            entries[i].active = false;
    }
}
