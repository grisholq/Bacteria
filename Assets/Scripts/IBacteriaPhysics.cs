using System;
using UnityEngine;

/// <summary>Physics abstraction for bacteria simulation: world bounds, body lifecycle, collision callbacks.</summary>
public interface IBacteriaPhysics
{
    void CreateWorldBounds(Rect worldRect, float worldBoundaryMargin, float cellRadius, Transform parent);
    void ClearPhysicsBodies(System.Collections.Generic.List<Bacterium> bacteria, System.Collections.Generic.List<Food> foods);
    void AttachBacteriumBody(Bacterium cell, Vector2 position, Transform cellsRoot, System.Collections.Generic.List<Bacterium> allBacteria, System.Collections.Generic.List<Food> allFoods);
    void DestroyBacteriumBody(Bacterium cell);
    void AttachFoodBody(Food food, Transform foodsRoot, System.Collections.Generic.List<Bacterium> allBacteria, System.Collections.Generic.List<Food> allFoods);
    void DestroyFoodBody(Food food);
    void SyncBacteriumFromBody(Bacterium cell);
    void SyncPhysicsState(System.Collections.Generic.List<Bacterium> bacteria, System.Collections.Generic.List<Food> foods);
    void HandleBacteriaCollision(Bacterium cell, Collision2D collision, System.Action<Bacterium> onDeath, SimulationRandom random);
    void SetCollisionHandler(Bacterium cell, object sim);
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