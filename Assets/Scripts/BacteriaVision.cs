using System.Collections.Generic;
using UnityEngine;

internal readonly struct FoodRef
{
    private readonly Food food;
    private readonly long generation;

    public FoodRef(Food food)
    {
        this.food = food;
        generation = food.generation;
    }

    public Food Value => food != null && food.generation == generation ? food : null;
}

internal sealed class BacteriumSight
{
    public readonly List<BacteriumRef> allies = new List<BacteriumRef>();
    public readonly List<BacteriumRef> enemies = new List<BacteriumRef>();
    public readonly List<FoodRef> foods = new List<FoodRef>();
    public float remaining = -1f;

    public void Reset()
    {
        remaining = -1f;
        Clear();
    }

    public void Clear()
    {
        allies.Clear();
        enemies.Clear();
        foods.Clear();
    }
}

// One query buffer per simulation. Only the versioned references survive a scan.
internal sealed class BacteriaVision
{
    private const float TargetHoldTime = 0.5f;
    private readonly List<Collider2D> hits = new List<Collider2D>(32);
    private readonly int foodLayer;
    private readonly ContactFilter2D filter;
    private int nextSlot;

    public BacteriaVision(IBacteriaPhysics physics)
    {
        foodLayer = physics.FoodLayer;
        var layers = new ContactFilter2D();
        layers.SetLayerMask((1 << physics.BacteriaLayer) | (1 << foodLayer));
        filter = layers;
    }

    public void Reset()
    {
        nextSlot = 0;
        hits.Clear();
    }

    public void Tick(Bacterium cell, PhysicsScene2D scene, float dt, float interval)
    {
        var sight = cell.sight;
        interval = Mathf.Max(dt, interval);
        if (sight.remaining < 0f)
        {
            // Spread first scans over a period without consuming simulation randomness.
            int slots = Mathf.Max(1, Mathf.RoundToInt(interval / dt));
            sight.remaining = (nextSlot++ % slots) * interval / slots;
        }
        else sight.remaining -= dt;

        // 0.25 s spans 12.5 fixed steps at 50 Hz. Keep the remainder and
        // tolerate float roundoff at the end of every second period.
        if (sight.remaining <= 0.000001f)
        {
            sight.remaining += interval;
            Scan(cell, scene);
        }

        // OverlapCircle tests collider edges. Perception uses center distances,
        // including between scans when objects can leave or return to the pool.
        float radiusSq = cell.detectionRadius * cell.detectionRadius;
        Prune(sight.allies, cell.pos, radiusSq);
        Prune(sight.enemies, cell.pos, radiusSq, true);
        for (int i = sight.foods.Count - 1; i >= 0; i--)
        {
            Food food = sight.foods[i].Value;
            if (food == null || food.eaterId != 0 || (food.pos - cell.pos).sqrMagnitude >= radiusSq)
                sight.foods.RemoveAt(i);
        }

        if (sight.enemies.Count == 0)
        {
            cell.targetEnemy = null;
            cell.targetEnemyTimer = 0f;
            return;
        }
        cell.targetEnemyTimer = Mathf.Max(0f, cell.targetEnemyTimer - dt);
        if (!BacteriumAiTiming.ShouldRetarget(cell.targetEnemyTimer,
            BacteriaMovement.IsValidEnemyTarget(cell, cell.targetEnemy))) return;

        Bacterium nearest = null;
        float best = radiusSq;
        foreach (var candidate in sight.enemies)
        {
            var enemy = candidate.Value;
            float distance = (enemy.pos - cell.pos).sqrMagnitude;
            if (distance >= best) continue;
            nearest = enemy;
            best = distance;
        }
        cell.targetEnemy = nearest;
        cell.targetEnemyTimer = TargetHoldTime;
    }

    private void Scan(Bacterium cell, PhysicsScene2D scene)
    {
        var sight = cell.sight;
        sight.Clear();
        if (cell.detectionRadius <= 0f) return;
        scene.OverlapCircle(cell.pos, cell.detectionRadius, filter, hits);
        foreach (var hit in hits)
        {
            if (hit.gameObject.layer == foodLayer)
            {
                if (hit.TryGetComponent(out FoodPhysicsAgent agent) && agent.food != null)
                    sight.foods.Add(new FoodRef(agent.food));
            }
            else if (hit.TryGetComponent(out BacteriaPhysicsAgent body))
            {
                var other = body.cell;
                if (other == null || other == cell) continue;
                var group = other.teamId == cell.teamId ? sight.allies : sight.enemies;
                group.Add(new BacteriumRef(other));
            }
        }
    }

    private static void Prune(List<BacteriumRef> group, Vector2 center, float radiusSq, bool enemies = false)
    {
        for (int i = group.Count - 1; i >= 0; i--)
        {
            var other = group[i].Value;
            if (other == null || other.animState != Bacterium.AnimState.None ||
                (other.pos - center).sqrMagnitude >= radiusSq * (enemies ? other.visibility * other.visibility : 1f))
                group.RemoveAt(i);
        }
    }
}
