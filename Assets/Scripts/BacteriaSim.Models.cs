using UnityEngine;

public sealed class Bacterium
{
    public Vector2 pos;
    public Vector2 vel;
    public float energy;
    public float energyCapacity;
    public float speed;
    public float foodSearchRadius;
    public float attack;
    public float defense;
    public float age;
    public Color baseColor;
    public string speciesId;
    public bool isEnemy;
    public int teamId;

    // Movement
    public float wanderAngle;
    public float wanderTimer;
    public float acceleration = 50f;

    // Visual feedback
    public float eatingPulse;

    // Energy memorized at division (30% of parent split between 2 daughters = 15% each)
    // Drops as food on death
    public float divisionMemoryEnergy;

    // Animation
    public enum AnimState { None, Dividing, Dying }
    public AnimState animState = AnimState.None;
    public float animTimer = 0f;
    public Vector2 animDirection; // For division: direction child flies
    public float animScale = 1f; // Scale multiplier for animations

    // Post-division speed ramp-up (0 to 1 over 2 seconds)
    public float divisionSpeedRampTimer = 0f;
}

public sealed class Food
{
    public Vector2 pos;
    public Vector2 vel; // velocity for ejected food (death drops)
    public float amount; // energy value
    public float radius;
    public int variant;
    public long eaterId; // 0 = free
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