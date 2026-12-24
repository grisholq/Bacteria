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

                // Rethink the flee heading every 1-1.5s, like wander but faster and safety-scored.
                cell.fleeTimer -= deltaTime;
                if (cell.fleeTimer <= 0f)
                {
                    int allyCount = FillNearbyAllies(cell, bacteriaByTeam);
                    int foodCount = FillNearbyFoods(cell, allFoods, currentPos);
                    cell.fleeDirection = WanderDirectionSelector.ChooseFlee(
                        currentPos, cell.fleeDirection, enemyPos, cell.teamId,
                        wanderAllyPositions, wanderAllyTeamIds, allyCount,
                        fleeFoodPositions, foodCount, PlayableBounds(worldBounds), cell.detectionRadius);
                    cell.fleeTimer = random.Range(1f, 1.5f);
                }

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
                    MirrorWanderAngleOnWallContact(cell, currentPos, worldBounds);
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
                MirrorWanderAngleOnWallContact(cell, currentPos, worldBounds);
                desiredDir = new Vector2(Mathf.Cos(cell.wanderAngle), Mathf.Sin(cell.wanderAngle));
            }
        }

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

    private Vector2[] wanderAllyPositions = new Vector2[16];
    private int[] wanderAllyTeamIds = new int[16];
    private Vector2[] fleeFoodPositions = new Vector2[16];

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

    // On wall contact, permanently mirror wanderAngle across the wall normal(s) it heads
    // into; the tangential component is preserved. No temporary deflection is applied.
    private void MirrorWanderAngleOnWallContact(Bacterium cell, Vector2 pos, Rect worldBounds)
    {
        Rect playable = PlayableBounds(worldBounds);
        const float contactTolerance = 0.01f;
        bool atLeft = pos.x <= playable.xMin + contactTolerance;
        bool atRight = pos.x >= playable.xMax - contactTolerance;
        bool atBottom = pos.y <= playable.yMin + contactTolerance;
        bool atTop = pos.y >= playable.yMax - contactTolerance;
        if (!atLeft && !atRight && !atBottom && !atTop) return;

        Vector2 dir = new Vector2(Mathf.Cos(cell.wanderAngle), Mathf.Sin(cell.wanderAngle));
        Vector2 mirrored = dir;
        if ((atLeft && mirrored.x < 0f) || (atRight && mirrored.x > 0f)) mirrored.x = -mirrored.x;
        if ((atBottom && mirrored.y < 0f) || (atTop && mirrored.y > 0f)) mirrored.y = -mirrored.y;
        if (mirrored != dir) cell.wanderAngle = Mathf.Atan2(mirrored.y, mirrored.x);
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

    // Same reusable buffers as wander, but only teammates inside sight: flee rethinks are frequent.
    private int FillNearbyAllies(Bacterium self, Dictionary<int, List<Bacterium>> bacteriaByTeam)
    {
        if (!bacteriaByTeam.TryGetValue(self.teamId, out List<Bacterium> allies)) return 0;

        float radiusSq = self.detectionRadius * self.detectionRadius;
        int count = 0;
        for (int i = 0; i < allies.Count; i++)
        {
            Bacterium other = allies[i];
            if (other == self || other.animState != Bacterium.AnimState.None) continue;
            if ((other.pos - self.pos).sqrMagnitude >= radiusSq) continue;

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

    private int FillNearbyFoods(Bacterium self, List<Food> allFoods, Vector2 currentPos)
    {
        if (allFoods == null) return 0;
        float radiusSq = self.detectionRadius * self.detectionRadius;
        int count = 0;
        for (int i = 0; i < allFoods.Count; i++)
        {
            Food food = allFoods[i];
            if (food.eaterId != 0) continue;
            if ((food.pos - currentPos).sqrMagnitude >= radiusSq) continue;

            if (count >= fleeFoodPositions.Length)
                Array.Resize(ref fleeFoodPositions, fleeFoodPositions.Length * 2);

            fleeFoodPositions[count] = food.pos;
            count++;
        }
        return count;
    }
}
