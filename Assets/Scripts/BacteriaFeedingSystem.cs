using System.Collections.Generic;
using UnityEngine;

/// <summary>Food targeting and contact consumption for bacteria.</summary>
public sealed class BacteriaFeedingSystem
{
    public event System.Action<Bacterium, Food> Eaten;
    private readonly IList<Bacterium> bacteria;
    private readonly IList<Food> foods;
    private readonly IBacteriaPhysics physics;
    private readonly BacteriaFoodSystem foodSystem;
    private readonly BalanceConfig balanceConfig;
    public PhysicsScene2D? BenchmarkPhysics { get; set; }
    private readonly List<Collider2D> benchmarkHits = new List<Collider2D>();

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
            if (food.eaterId != 0) continue;
            if (IsClaimedByOtherAlly(cell, food)) continue;
            float distSq = (food.pos - cell.pos).sqrMagnitude;
            if (distSq < bestDistSq)
            {
                bestDistSq = distSq;
                best = i;
            }
        }

        Food chosen = best >= 0 ? foods[best] : null;
        SetClaim(cell, chosen);
        return best;
    }

    public void EatOnContact(Bacterium cell)
    {
        Vector2 center = cell.pos;
        float radius = physics.CellRadius + balanceConfig.foodRadius;
        int mask = 1 << physics.FoodLayer;
        IReadOnlyList<Collider2D> hits;
        if (BenchmarkPhysics is PhysicsScene2D scene)
        {
            var filter = new ContactFilter2D();
            filter.SetLayerMask(mask);
            scene.OverlapCircle(center, radius, filter, benchmarkHits);
            hits = benchmarkHits;
        }
        else hits = Physics2D.OverlapCircleAll(center, radius, mask);
        for (int h = 0; h < hits.Count; h++)
        {
            Collider2D hit = hits[h];
            if (hit == null) continue;
            FoodPhysicsAgent agent = hit.GetComponent<FoodPhysicsAgent>();
            Food food = agent != null ? agent.food : null;
            if (food == null) continue;
            if (food.eaterId != 0 || !foods.Contains(food)) continue;

            cell.Consume(food, balanceConfig.foodEnergyGainMultiplier);
            cell.eatingPulse = 1f;
            cell.visualEatingPulse = 1f;
            Eaten?.Invoke(cell, food);
            food.eaterId = cell.teamId + 1;
            ReleaseClaim(cell);
            ClearClaimants(food);
            foodSystem.RemoveFood(food);
        }
    }

    public void ReleaseClaim(Bacterium cell)
    {
        if (cell == null || cell.targetFood == null) return;
        cell.targetFood.claimants.Remove(cell);
        cell.targetFood = null;
    }

    private void SetClaim(Bacterium cell, Food food)
    {
        if (cell.targetFood == food) return;
        ReleaseClaim(cell);
        if (food == null) return;
        food.claimants.Add(cell);
        cell.targetFood = food;
    }

    private static void ClearClaimants(Food food)
    {
        for (int i = 0; i < food.claimants.Count; i++)
        {
            Bacterium claimant = food.claimants[i];
            if (claimant != null && claimant.targetFood == food)
                claimant.targetFood = null;
        }
        food.claimants.Clear();
    }

    private static bool IsClaimedByOtherAlly(Bacterium self, Food food)
    {
        for (int i = food.claimants.Count - 1; i >= 0; i--)
        {
            Bacterium claimant = food.claimants[i];
            if (claimant == null || claimant == self)
                continue;
            if (claimant.targetFood != food)
            {
                food.claimants.RemoveAt(i);
                continue;
            }
            if (claimant.teamId == self.teamId)
                return true;
        }
        return false;
    }
}
