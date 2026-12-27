using System;
using UnityEngine;

/// <summary>Physics abstraction for bacteria simulation: world bounds, body lifecycle, collision callbacks.</summary>
public interface IBacteriaPhysics
{
    void ClearPhysicsBodies(System.Collections.Generic.List<Bacterium> bacteria, System.Collections.Generic.List<Food> foods);
    Bacterium RentBacterium();
    void AttachBacteriumBody(Bacterium cell, Vector2 position, Transform cellsRoot, System.Collections.Generic.List<Bacterium> allBacteria, BacteriaSim sim);
    void ReleaseBacterium(Bacterium cell);
    void AttachFoodBody(Food food, Transform foodsRoot);
    void DestroyFoodBody(Food food);
    void SyncBacteriumFromBody(Bacterium cell);
    void SyncPhysicsState(System.Collections.Generic.List<Bacterium> bacteria, System.Collections.Generic.List<Food> foods);
    void HandleBacteriaCollision(Bacterium cell, Collision2D collision, System.Action<Bacterium> onDeath, SimulationRandom random);
    int BacteriaLayer { get; }
    int FoodLayer { get; }
    int BoundsLayer { get; }
    float CellRadius { get; }
    float BoundsWallThickness { get; }
    float BattleDamageCooldown { get; }
    float DamageFlashDuration { get; }
    float FleeDecisionDuration { get; }
    float BattleImpulse { get; }
}