using UnityEngine;

/// <summary>Death animation and post-division timers for bacteria.</summary>
public sealed class BacteriaLifecycleSystem
{
    public event System.Action<Bacterium> DeathStarted;
    public const float DeathAnimDuration = 0.5f;

    private readonly IBacteriaPhysics physics;
    private readonly BacteriaFoodSystem foodSystem;
    private readonly BacteriaFeedingSystem feedingSystem;

    public BacteriaLifecycleSystem(IBacteriaPhysics physics, BacteriaFoodSystem foodSystem, BacteriaFeedingSystem feedingSystem)
    {
        this.physics = physics;
        this.foodSystem = foodSystem;
        this.feedingSystem = feedingSystem;
    }

    public void StartDeath(Bacterium cell)
    {
        if (cell.animState != Bacterium.AnimState.None) return;

        feedingSystem.ReleaseClaim(cell);
        cell.animState = Bacterium.AnimState.Dying;
        DeathStarted?.Invoke(cell);
        cell.animTimer = 0f;
        cell.visualAnimTimer = 0f;
        cell.animScale = 1f;
        if (cell.rb != null) cell.rb.linearVelocity = Vector2.zero;
        GameLogger.LogDeath(cell, "energy_depleted");
    }

    /// <summary>Ticks the dying cell; returns true once it should be removed.</summary>
    public bool TickDying(Bacterium cell, float deltaTime)
    {
        if (cell.rb != null) cell.rb.linearVelocity = Vector2.zero;
        cell.status = BacteriumStatusResolver.Resolve(
            false,
            true,
            false, cell.wantToAttack, cell.wantsToFlee, cell.postImpulseFleeTimer > 0f);

        cell.animTimer += deltaTime;
        float t = Mathf.Clamp01(cell.animTimer / DeathAnimDuration);
        cell.animScale = 1f - t;
        if (t < 1f) return false;

        foodSystem.SpawnDeathFood(cell, cell.divisionMemoryEnergy);
        physics.DestroyBacteriumBody(cell);
        return true;
    }

    public void TickDivisionTimers(Bacterium cell, float deltaTime)
    {
        if (cell.divisionSeparationTimer > 0f)
        {
            cell.divisionSeparationTimer -= deltaTime;
            if (cell.divisionSeparationTimer < 0f) cell.divisionSeparationTimer = 0f;
        }
        if (cell.divisionSpeedRampTimer > 0f)
        {
            cell.divisionSpeedRampTimer -= deltaTime;
            if (cell.divisionSpeedRampTimer < 0f) cell.divisionSpeedRampTimer = 0f;
        }
    }
}
