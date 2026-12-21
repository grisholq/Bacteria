using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Movement abstraction for bacteria: steering, wandering, fleeing, boundary avoidance.</summary>
public interface IBacteriaMovement
{
    void UpdateMovement(Bacterium cell, float deltaTime,
        Dictionary<int, List<Bacterium>> bacteriaByTeam, List<Food> allFoods,
        Func<Bacterium, int> findNearestFoodIndex,
        Rect worldBounds,
        SimulationRandom random);

    Vector2 ApplyWorldBoundaryAvoidance(Bacterium cell, Vector2 desiredDir, Rect worldBounds);
    Bacterium GetTargetEnemy(Bacterium cell, Dictionary<int, List<Bacterium>> bacteriaByTeam, SimulationRandom random);
    int FillWanderAllies(Bacterium self, Dictionary<int, List<Bacterium>> bacteriaByTeam,
        Vector2[] wanderAllyPositions, int[] wanderAllyTeamIds);
    float WanderTimerMin { get; }
    float WanderTimerMax { get; }
    float TargetEnemyCacheDuration { get; }
    float BoundaryAvoidanceWeight { get; }
    float WorldBoundaryMargin { get; }
    float DivisionSpeedRampDuration { get; }
}