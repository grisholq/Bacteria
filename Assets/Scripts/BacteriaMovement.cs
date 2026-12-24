using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>Default movement implementation for bacteria.</summary>
public sealed class BacteriaMovement : IBacteriaMovement
{
    private const float AccelerationTime = 0.5f;
    private const float TurnRateDegPerSec = 600f;

    public float WanderTimerMin => 3f;
    public float WanderTimerMax => 8f;
    public float TargetEnemyCacheDuration => 0.5f;
    public float WorldBoundaryMargin => 1.5f;

    public void UpdateMovement(Bacterium cell, float deltaTime,
        Dictionary<int, List<Bacterium>> bacteriaByTeam, List<Food> allFoods,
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
        Bacterium enemy = GetTargetEnemy(cell, bacteriaByTeam, random);
        bool enemyVisible = enemy != null;
        if (cell.wantsToFlee)
        {
            if (enemyVisible)
            {
                Vector2 enemyPos = enemy.rb != null ? enemy.rb.position : enemy.pos;
                Vector2 toEnemy = enemyPos - currentPos;
                if (toEnemy.sqrMagnitude > 0.0001f) cell.fleeDirection = -toEnemy.normalized;

                // Cornered against a wall: fleeing leads into the wall, so turn and fight.
                if (toEnemy.sqrMagnitude > 0.0001f && IsCorneredByWall(currentPos, cell.fleeDirection, worldBounds))
                {
                    cell.wantsToFlee = false;
                    cell.wantToAttack = true;
                    desiredDir = toEnemy.normalized;
                }
                else desiredDir = cell.fleeDirection;
            }
            else desiredDir = cell.fleeDirection;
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
                        int allyCount = FillWanderAllies(cell, bacteriaByTeam, wanderAllyPositions, wanderAllyTeamIds);
                        cell.wanderAngle = WanderDirectionSelector.Choose(
                            currentPos, cell.wanderAngle, cell.teamId,
                            wanderAllyPositions, wanderAllyTeamIds, allyCount,
                            random.Value(), PlayableBounds(worldBounds), cell.detectionRadius);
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
                    int allyCount = FillWanderAllies(cell, bacteriaByTeam, wanderAllyPositions, wanderAllyTeamIds);
                    cell.wanderAngle = WanderDirectionSelector.Choose(
                        currentPos, cell.wanderAngle, cell.teamId,
                        wanderAllyPositions, wanderAllyTeamIds, allyCount,
                        random.Value(), PlayableBounds(worldBounds), cell.detectionRadius);
                    cell.wanderTimer = random.Range(WanderTimerMin, WanderTimerMax);
                }
                desiredDir = new Vector2(Mathf.Cos(cell.wanderAngle), Mathf.Sin(cell.wanderAngle));
            }
        }

        desiredDir = ApplyWorldBoundaryAvoidance(cell, desiredDir, worldBounds);

        float speedStep = cell.speed / AccelerationTime * deltaTime;
        Vector2 newVel;
        if (desiredDir.sqrMagnitude <= 0.0001f)
        {
            newVel = Vector2.MoveTowards(currentVel, Vector2.zero, speedStep) * Mathf.Exp(-5f * deltaTime);
        }
        else
        {
            float speed = currentVel.magnitude;
            float targetAngle = Mathf.Atan2(desiredDir.y, desiredDir.x) * Mathf.Rad2Deg;
            float angle = speed > 0.0001f
                ? Mathf.MoveTowardsAngle(Mathf.Atan2(currentVel.y, currentVel.x) * Mathf.Rad2Deg,
                    targetAngle, TurnRateDegPerSec * deltaTime)
                : targetAngle;
            float radians = angle * Mathf.Deg2Rad;
            newVel = new Vector2(Mathf.Cos(radians), Mathf.Sin(radians)) *
                Mathf.MoveTowards(speed, cell.speed, speedStep);
        }

        cell.vel = newVel;
        if (cell.rb != null) cell.rb.linearVelocity = newVel;
    }

    private readonly Vector2[] wanderAllyPositions = new Vector2[16];
    private readonly int[] wanderAllyTeamIds = new int[16];

    // Same inset SimulationMap builds its walls from: centers stop on this rect's lines.
    private Rect PlayableBounds(Rect worldBounds)
    {
        float m = Mathf.Min(WorldBoundaryMargin, worldBounds.width * 0.25f);
        return new Rect(worldBounds.xMin + m, worldBounds.yMin + m,
            worldBounds.width - 2f * m, worldBounds.height - 2f * m);
    }

    // Trigger zone extends one body radius past the margin line: a body resting on the
    // wall collider stops with its center exactly on that line, where strict < never fires.
    private float BoundaryTriggerMargin(Rect worldBounds) =>
        Mathf.Min(worldBounds.width * 0.5f, Mathf.Min(WorldBoundaryMargin, worldBounds.width * 0.25f) + 0.3f);

    // True when at a wall and fleeing mostly into it rather than along it (corner included).
    private bool IsCorneredByWall(Vector2 pos, Vector2 fleeDirection, Rect worldBounds)
    {
        if (fleeDirection.sqrMagnitude < 0.0001f) return false;
        Vector2 dir = fleeDirection.normalized;
        float margin = BoundaryTriggerMargin(worldBounds);

        float outwardSq = 0f;
        Vector2 alongWall = dir;
        if (pos.x < worldBounds.xMin + margin && dir.x < 0f) { outwardSq += dir.x * dir.x; alongWall.x = 0f; }
        if (pos.x > worldBounds.xMax - margin && dir.x > 0f) { outwardSq += dir.x * dir.x; alongWall.x = 0f; }
        if (pos.y < worldBounds.yMin + margin && dir.y < 0f) { outwardSq += dir.y * dir.y; alongWall.y = 0f; }
        if (pos.y > worldBounds.yMax - margin && dir.y > 0f) { outwardSq += dir.y * dir.y; alongWall.y = 0f; }

        return outwardSq > alongWall.sqrMagnitude;
    }

    public Vector2 ApplyWorldBoundaryAvoidance(Bacterium cell, Vector2 desiredDir, Rect worldBounds)
    {
        float margin = BoundaryTriggerMargin(worldBounds);
        bool nearLeft = cell.pos.x < worldBounds.xMin + margin;
        bool nearRight = cell.pos.x > worldBounds.xMax - margin;
        bool nearBottom = cell.pos.y < worldBounds.yMin + margin;
        bool nearTop = cell.pos.y > worldBounds.yMax - margin;

        if (!nearLeft && !nearRight && !nearBottom && !nearTop) return desiredDir;

        Vector2 inward = new Vector2((nearLeft ? 1f : 0f) + (nearRight ? -1f : 0f),
            (nearBottom ? 1f : 0f) + (nearTop ? -1f : 0f));
        if (desiredDir.sqrMagnitude < 0.0001f) return inward.normalized;

        // Reflect only the outward normal component; tangential motion slides along the wall.
        Vector2 reflected = desiredDir;
        if ((nearLeft && reflected.x < 0f) || (nearRight && reflected.x > 0f)) reflected.x = -reflected.x;
        if ((nearBottom && reflected.y < 0f) || (nearTop && reflected.y > 0f)) reflected.y = -reflected.y;

        // Purely tangential heading never leaves the margin (e.g. fleeing an enemy
        // directly along the wall): bias it inward so the cell exits the boundary zone.
        float absX = Mathf.Abs(reflected.x), absY = Mathf.Abs(reflected.y);
        if (nearLeft && reflected.x < 0.5f * absY) reflected.x += 0.5f * absY;
        if (nearRight && reflected.x > -0.5f * absY) reflected.x -= 0.5f * absY;
        if (nearBottom && reflected.y < 0.5f * absX) reflected.y += 0.5f * absX;
        if (nearTop && reflected.y > -0.5f * absX) reflected.y -= 0.5f * absX;
        return reflected.normalized;
    }

    public Bacterium GetTargetEnemy(Bacterium cell, Dictionary<int, List<Bacterium>> bacteriaByTeam, SimulationRandom random)
    {
        bool targetValid = IsValidEnemyTarget(cell, cell.targetEnemy);
        if (BacteriumAiTiming.ShouldRetarget(cell.targetEnemyTimer, targetValid))
        {
            cell.targetEnemy = FindNearestEnemyInDetectionRadius(cell, bacteriaByTeam);
            cell.targetEnemyTimer = TargetEnemyCacheDuration;
            targetValid = cell.targetEnemy != null;
        }

        return targetValid ? cell.targetEnemy : null;
    }

    internal static bool IsValidEnemyTarget(Bacterium cell, Bacterium target)
    {
        if (target == null || target == cell) return false;
        if (target.teamId == cell.teamId) return false;
        if (target.animState != Bacterium.AnimState.None) return false;

        float distSq = (target.pos - cell.pos).sqrMagnitude;
        float radiusSq = cell.detectionRadius * cell.detectionRadius;
        return distSq < radiusSq;
    }

    private Bacterium FindNearestEnemyInDetectionRadius(Bacterium cell, Dictionary<int, List<Bacterium>> bacteriaByTeam)
    {
        Bacterium nearest = null;
        float nearestDistSq = cell.detectionRadius * cell.detectionRadius;

        foreach (KeyValuePair<int, List<Bacterium>> team in bacteriaByTeam)
        {
            if (team.Key == cell.teamId) continue;
            List<Bacterium> opponents = team.Value;
            for (int i = 0; i < opponents.Count; i++)
            {
                Bacterium other = opponents[i];
                if (other == cell) continue;
                if (other.animState != Bacterium.AnimState.None) continue;

                float distSq = (other.pos - cell.pos).sqrMagnitude;
                if (distSq >= nearestDistSq) continue;

                nearestDistSq = distSq;
                nearest = other;
            }
        }
        return nearest;
    }

    public int FillWanderAllies(Bacterium self, Dictionary<int, List<Bacterium>> bacteriaByTeam,
        Vector2[] wanderAllyPositions, int[] wanderAllyTeamIds)
    {
        if (!bacteriaByTeam.TryGetValue(self.teamId, out List<Bacterium> allies)) return 0;

        int count = 0;
        for (int i = 0; i < allies.Count; i++)
        {
            Bacterium other = allies[i];
            if (other == self) continue;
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
