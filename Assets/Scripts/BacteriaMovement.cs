using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Default movement implementation for bacteria.</summary>
public sealed class BacteriaMovement : IBacteriaMovement
{
    public float WanderTimerMin => 3f;
    public float WanderTimerMax => 8f;
    public float MaxTurnRateDegPerSec => 360f;
    public float TargetEnemyCacheDuration => 0.5f;
    public float BoundaryAvoidanceWeight => 2f;
    public float WorldBoundaryMargin => 1.5f;
    public float DivisionSpeedRampDuration => 2f;

    public void UpdateMovement(Bacterium cell, float deltaTime,
        List<Bacterium> allBacteria, List<Food> allFoods,
        Func<Bacterium, int> findNearestFoodIndex,
        Rect worldBounds,
        SimulationRandom random)
    {
        Vector2 currentPos = cell.rb != null ? cell.rb.position : cell.pos;
        Vector2 currentVel = cell.rb != null ? cell.rb.linearVelocity : cell.vel;

        // Physics-driven separation window after division: don't fight the impulse.
        if (cell.divisionSeparationTimer > 0f)
        {
            cell.vel = currentVel;
            cell.pos = currentPos;
            return;
        }

        Vector2 desiredDir = Vector2.zero;

        // Steer toward or away from the cached enemy target; physics handles contact damage.
        Bacterium enemy = GetTargetEnemy(cell, allBacteria, random);
        bool enemyVisible = enemy != null;
        if (cell.wantsToFlee)
        {
            if (enemyVisible)
            {
                Vector2 enemyPos = enemy.rb != null ? enemy.rb.position : enemy.pos;
                Vector2 toEnemy = enemyPos - currentPos;
                if (toEnemy.sqrMagnitude > 0.0001f) cell.fleeDirection = -toEnemy.normalized;
            }
            desiredDir = cell.fleeDirection;
        }
        else if (enemyVisible && cell.wantToAttack)
        {
            Vector2 enemyPos = enemy.rb != null ? enemy.rb.position : enemy.pos;
            desiredDir = (enemyPos - currentPos).normalized;
        }

        if (desiredDir.sqrMagnitude < 0.0001f)
        {
            int foodIndex = findNearestFoodIndex(cell);
            if (foodIndex >= 0)
            {
                Food food = allFoods[foodIndex];
                Vector2 toFood = food.pos - currentPos;
                if (toFood.sqrMagnitude > 0.0001f)
                {
                    desiredDir = toFood.normalized;
                }
                else
                {
                    cell.wanderTimer -= deltaTime;
                    if (cell.wanderTimer <= 0f)
                    {
                        int allyCount = FillWanderAllies(cell, allBacteria, wanderAllyPositions, wanderAllyTeamIds);
                        cell.wanderAngle = WanderDirectionSelector.Choose(
                            currentPos, cell.wanderAngle, cell.teamId,
                            wanderAllyPositions, wanderAllyTeamIds, allyCount,
                            random.Value());
                        cell.wanderTimer = random.Range(WanderTimerMin, WanderTimerMax);
                    }
                    desiredDir = new Vector2(Mathf.Cos(cell.wanderAngle), Mathf.Sin(cell.wanderAngle));
                }
            }
            else
            {
                cell.wanderTimer -= deltaTime;
                if (cell.wanderTimer <= 0f)
                {
                    int allyCount = FillWanderAllies(cell, allBacteria, wanderAllyPositions, wanderAllyTeamIds);
                    cell.wanderAngle = WanderDirectionSelector.Choose(
                        currentPos, cell.wanderAngle, cell.teamId,
                        wanderAllyPositions, wanderAllyTeamIds, allyCount,
                        random.Value());
                    cell.wanderTimer = random.Range(WanderTimerMin, WanderTimerMax);
                }
                desiredDir = new Vector2(Mathf.Cos(cell.wanderAngle), Mathf.Sin(cell.wanderAngle));
            }
        }

        if (cell.currentHeading == 0f && cell.vel.sqrMagnitude > 0.0001f)
            cell.currentHeading = Mathf.Atan2(cell.vel.y, cell.vel.x) * Mathf.Rad2Deg;

        desiredDir = ApplyWorldBoundaryAvoidance(cell, desiredDir, worldBounds);

        float speedMultiplier = 1f;
        if (cell.divisionSpeedRampTimer > 0f)
        {
            float progress = 1f - cell.divisionSpeedRampTimer / DivisionSpeedRampDuration;
            speedMultiplier = Mathf.Clamp01(progress);
        }

        Vector2 targetVel = desiredDir.sqrMagnitude > 0.0001f
            ? desiredDir * (cell.speed * speedMultiplier)
            : Vector2.zero;

        // Limit turn rate
        if (targetVel.sqrMagnitude > 0.0001f && currentVel.sqrMagnitude > 0.0001f)
        {
            float currentAngle = Mathf.Atan2(currentVel.y, currentVel.x) * Mathf.Rad2Deg;
            float targetAngle = Mathf.Atan2(targetVel.y, targetVel.x) * Mathf.Rad2Deg;
            float maxTurn = MaxTurnRateDegPerSec * deltaTime;
            float deltaAngle = Mathf.DeltaAngle(currentAngle, targetAngle);
            if (Mathf.Abs(deltaAngle) > maxTurn)
            {
                targetAngle = currentAngle + Mathf.Sign(deltaAngle) * maxTurn;
                float speed = targetVel.magnitude;
                targetVel = new Vector2(Mathf.Cos(targetAngle * Mathf.Deg2Rad), Mathf.Sin(targetAngle * Mathf.Deg2Rad)) * speed;
            }
        }

        Vector2 newVel = Vector2.MoveTowards(currentVel, targetVel, cell.acceleration * deltaTime);
        if (desiredDir.sqrMagnitude <= 0.0001f)
            newVel *= Mathf.Exp(-5f * deltaTime);

        cell.vel = newVel;
        if (cell.rb != null) cell.rb.linearVelocity = newVel;
    }

    private readonly Vector2[] wanderAllyPositions = new Vector2[16];
    private readonly int[] wanderAllyTeamIds = new int[16];

    public Vector2 ApplyWorldBoundaryAvoidance(Bacterium cell, Vector2 desiredDir, Rect worldBounds)
    {
        float margin = WorldBoundaryMargin;
        Vector2 inward = Vector2.zero;

        if (cell.pos.x < worldBounds.xMin + margin) inward.x = 1f;
        if (cell.pos.x > worldBounds.xMax - margin) inward.x = -1f;
        if (cell.pos.y < worldBounds.yMin + margin) inward.y = 1f;
        if (cell.pos.y > worldBounds.yMax - margin) inward.y = -1f;

        if (inward.sqrMagnitude < 0.0001f) return desiredDir;
        if (desiredDir.sqrMagnitude < 0.0001f) return inward.normalized;
        return (desiredDir.normalized + inward.normalized * BoundaryAvoidanceWeight).normalized;
    }

    public Bacterium GetTargetEnemy(Bacterium cell, List<Bacterium> allBacteria, SimulationRandom random)
    {
        bool targetValid = IsValidEnemyTarget(cell, cell.targetEnemy);
        if (BacteriumAiTiming.ShouldRetarget(cell.targetEnemyTimer, targetValid))
        {
            cell.targetEnemy = FindNearestEnemyInDetectionRadius(cell, allBacteria);
            cell.targetEnemyTimer = TargetEnemyCacheDuration;
            targetValid = cell.targetEnemy != null;
        }

        return targetValid ? cell.targetEnemy : null;
    }

    private bool IsValidEnemyTarget(Bacterium cell, Bacterium target)
    {
        if (target == null || target == cell) return false;
        if (target.teamId == cell.teamId) return false;
        if (target.animState != Bacterium.AnimState.None) return false;

        float distSq = (target.pos - cell.pos).sqrMagnitude;
        float radiusSq = cell.detectionRadius * cell.detectionRadius;
        return distSq < radiusSq;
    }

    private Bacterium FindNearestEnemyInDetectionRadius(Bacterium cell, List<Bacterium> allBacteria)
    {
        Bacterium nearest = null;
        float nearestDistSq = cell.detectionRadius * cell.detectionRadius;

        for (int i = 0; i < allBacteria.Count; i++)
        {
            Bacterium other = allBacteria[i];
            if (other == cell) continue;
            if (other.teamId == cell.teamId) continue;
            if (other.animState != Bacterium.AnimState.None) continue;

            float distSq = (other.pos - cell.pos).sqrMagnitude;
            if (distSq >= nearestDistSq) continue;

            nearestDistSq = distSq;
            nearest = other;
        }
        return nearest;
    }

    public int FillWanderAllies(Bacterium self, List<Bacterium> allBacteria,
        Vector2[] wanderAllyPositions, int[] wanderAllyTeamIds)
    {
        int count = 0;
        for (int i = 0; i < allBacteria.Count; i++)
        {
            Bacterium other = allBacteria[i];
            if (other == self) continue;
            if (other.teamId != self.teamId) continue;
            if (other.animState != Bacterium.AnimState.None) continue;

            if (count >= wanderAllyPositions.Length)
            {
                int newSize = wanderAllyPositions.Length * 2;
                Array.Resize(ref wanderAllyPositions, newSize);
                Array.Resize(ref wanderAllyTeamIds, newSize);
            }

            wanderAllyPositions[count] = other.pos;
            wanderAllyTeamIds[count] = other.teamId;
            count++;
        }
        return count;
    }
}