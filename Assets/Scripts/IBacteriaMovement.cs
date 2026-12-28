using UnityEngine;

/// <summary>Movement abstraction for bacteria: steering, wandering, fleeing.</summary>
public interface IBacteriaMovement
{
    void UpdateMovement(Bacterium cell, float deltaTime, BacteriaFeedingSystem feeding,
        Rect worldBounds, SimulationRandom random);

    float WanderTimerMin { get; }
    float WanderTimerMax { get; }
    float WorldBoundaryMargin { get; }
}
