using System;
using UnityEngine;

/// <summary>Default movement implementation for bacteria.</summary>
public sealed class BacteriaMovement : IBacteriaMovement
{
    private const float AccelerationTime = 0.5f;
    private const float TurnRateDegPerSec = 600f;

    public float WanderTimerMin => 3f;
    public float WanderTimerMax => 8f;
    public float WorldBoundaryMargin => 1.5f;

    public void UpdateMovement(Bacterium cell, float deltaTime, BacteriaFeedingSystem feeding,
        Rect worldBounds, SimulationRandom random)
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
        float targetSpeed = cell.EffectiveSpeed;

        // Steer toward or away from the cached enemy target; physics handles contact damage.
        Bacterium enemy = cell.wantsToFlee ? cell.Pursuer : cell.targetEnemy;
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
                    int allyCount = FillNearbyAllies(cell);
                    int foodCount = FillNearbyFoods(cell);
                    cell.fleeDirection = WanderDirectionSelector.ChooseFlee(
                        currentPos, cell.fleeDirection, enemyPos, cell.teamId,
                        wanderAllyPositions, wanderAllyTeamIds, allyCount,
                        fleeFoodPositions, foodCount, PlayableBounds(worldBounds), cell.EffectiveRadius);
                    cell.fleeTimer = random.Range(1f, 1.5f);
                }

                // Cornered against a wall: fleeing leads into the wall, so turn and fight.
                if (toEnemy.sqrMagnitude > 0.0001f && IsCorneredByWall(currentPos, cell.fleeDirection, worldBounds))
                {
                    cell.wantsToFlee = false;
                    cell.wantToAttack = true;
                    cell.targetEnemy = enemy;
                    cell.Pursuer = null;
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
            Food food = feeding.FindNearestFood(cell);
            Vector2 toFood = food != null ? food.pos - currentPos : Vector2.zero;
            float distance = toFood.magnitude;
            if (distance > 0.01f)
            {
                desiredDir = toFood / distance;
                // Keep the turning diameter (2v / angular speed) within the approach distance.
                targetSpeed = Mathf.Min(cell.EffectiveSpeed, distance * (TurnRateDegPerSec * Mathf.Deg2Rad * 0.5f));
            }
            else
            {
                cell.wanderTimer -= deltaTime;
                if (cell.wanderTimer <= 0f)
                {
                    int allyCount = FillNearbyAllies(cell);
                    cell.wanderAngle = WanderDirectionSelector.Choose(
                        currentPos, cell.wanderAngle, cell.teamId,
                        wanderAllyPositions, wanderAllyTeamIds, allyCount,
                        random.Value(), PlayableBounds(worldBounds), cell.EffectiveRadius);
                    cell.wanderTimer = random.Range(WanderTimerMin, WanderTimerMax);
                }
                MirrorWanderAngleOnWallContact(cell, currentPos, worldBounds);
                desiredDir = new Vector2(Mathf.Cos(cell.wanderAngle), Mathf.Sin(cell.wanderAngle));
            }
        }
        else feeding.ReleaseClaim(cell);

        float speedStep = cell.EffectiveSpeed / AccelerationTime * deltaTime;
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
                Mathf.MoveTowards(speed, angle == targetAngle ? cell.EffectiveSpeed : targetSpeed, speedStep);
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

    internal static bool IsValidEnemyTarget(Bacterium cell, Bacterium target)
    {
        if (target == null || target == cell) return false;
        if (target.teamId == cell.teamId) return false;
        if (target.animState != Bacterium.AnimState.None) return false;

        float distSq = (target.pos - cell.pos).sqrMagnitude;
        float radiusSq = cell.EffectiveRadius * cell.EffectiveRadius;
        return distSq < radiusSq;
    }

    private int FillNearbyAllies(Bacterium self)
    {
        var allies = self.sight.allies;
        if (allies.Count > wanderAllyPositions.Length)
        {
            int size = Mathf.NextPowerOfTwo(allies.Count);
            Array.Resize(ref wanderAllyPositions, size);
            Array.Resize(ref wanderAllyTeamIds, size);
        }
        for (int i = 0; i < allies.Count; i++)
        {
            wanderAllyPositions[i] = allies[i].Value.pos;
            wanderAllyTeamIds[i] = self.teamId;
        }
        return allies.Count;
    }

    private int FillNearbyFoods(Bacterium self)
    {
        var foods = self.sight.foods;
        if (foods.Count > fleeFoodPositions.Length)
            Array.Resize(ref fleeFoodPositions, Mathf.NextPowerOfTwo(foods.Count));
        for (int i = 0; i < foods.Count; i++)
            fleeFoodPositions[i] = foods[i].Value.pos;
        return foods.Count;
    }
}
