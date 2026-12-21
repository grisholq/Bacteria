using System.Collections.Generic;
using UnityEngine;

/// <summary>Food targeting and contact consumption for bacteria.</summary>
public sealed class BacteriaFeedingSystem
{
    private readonly IList<Bacterium> bacteria;
    private readonly IList<Food> foods;
    private readonly IBacteriaPhysics physics;
    private readonly BacteriaFoodSystem foodSystem;
    private readonly BalanceConfig balanceConfig;

    public BacteriaFeedingSystem(IList<Bacterium> bacteria, IList<Food> foods,
        IBacteriaPhysics physics, BacteriaFoodSystem foodSystem, BalanceConfig balanceConfig)
    {
        this.bacteria = bacteria;
        this.foods = foods;
        this.physics = physics;
        this.foodSystem = foodSystem;
        this.balanceConfig = balanceConfig;
    }

    public int FindNearestFoodIndex(Bacterium cell)
    {
        int best = -1;
        float bestDistSq = cell.detectionRadius * cell.detectionRadius;

        for (int i = 0; i < foods.Count; i++)
        {
            Food food = foods[i];
            if (food.eaterId != 0) continue; // Already being eaten

            float distSq = (food.pos - cell.pos).sqrMagnitude;
            if (distSq >= bestDistSq) continue;
            if (IsFoodClaimedByCloserAlly(cell, food, distSq)) continue;

            bestDistSq = distSq;
            best = i;
        }
        return best;
    }

    public void EatOnContact(Bacterium cell)
    {
        Vector2 center = cell.rb != null ? cell.rb.position : cell.pos;
        float eatRadius = physics.CellRadius + balanceConfig.foodRadius;
        Collider2D[] overlaps = Physics2D.OverlapCircleAll(center, eatRadius, 1 << physics.FoodLayer);

        for (int i = 0; i < overlaps.Length; i++)
        {
            FoodPhysicsAgent agent = overlaps[i].GetComponent<FoodPhysicsAgent>();
            if (agent == null || agent.food == null) continue;

            Food food = agent.food;
            if (food.eaterId != 0 || !foods.Contains(food)) continue;

            float energyGained = food.amount * balanceConfig.foodEnergyGainMultiplier;
            cell.energy = Mathf.Min(cell.energy + energyGained, cell.energyCapacity);
            cell.eatingPulse = 1f;
            food.eaterId = cell.teamId + 1;
            foodSystem.RemoveFood(food);
        }
    }

    private bool IsFoodClaimedByCloserAlly(Bacterium self, Food food, float selfDistSq)
    {
        for (int i = 0; i < bacteria.Count; i++)
        {
            Bacterium other = bacteria[i];
            if (other == self) continue;
            if (other.teamId != self.teamId) continue;
            if (other.animState != Bacterium.AnimState.None) continue;

            float otherDistSq = (food.pos - other.pos).sqrMagnitude;
            if (otherDistSq > other.detectionRadius * other.detectionRadius) continue;
            if (otherDistSq < selfDistSq) return true;
        }
        return false;
    }
}
