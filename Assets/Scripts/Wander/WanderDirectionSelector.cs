using UnityEngine;

/// <summary>Picks a wander heading biased toward space with fewer allies and away from seen walls.</summary>
public static class WanderDirectionSelector
{
    const int CandidateCount = 12;
    const int FleeCandidateCount = 9; // -120..+120 degrees around the away-from-enemy heading, every 30
    const float FallbackProbeDistance = 6f; // only for callers that pass no sight radius (tests)
    const float FleeOnAlliesWeight = 0.15f; // per ally near the probe, capped
    const float FleeOnFoodWeight = 0.5f; // per food near the probe, capped
    const float FleeContinuityWeight = 0.2f;
    const float WallTowardWeight = 0.02f;
    const float WallAlongWeight = 0.05f;

    public static float Choose(Vector2 position, float currentAngle, int teamId,
        Vector2[] allyPositions, int[] allyTeamIds, int allyCount, float pick) =>
        ChooseCore(position, currentAngle, teamId, allyPositions, allyTeamIds, allyCount, pick,
            false, default, 0f);

    public static float Choose(Vector2 position, float currentAngle, int teamId,
        Vector2[] allyPositions, int[] allyTeamIds, int allyCount, float pick,
        Rect playableBounds, float detectionRadius) =>
        ChooseCore(position, currentAngle, teamId, allyPositions, allyTeamIds, allyCount, pick,
            true, playableBounds, detectionRadius);

    static float ChooseCore(Vector2 position, float currentAngle, int teamId,
        Vector2[] allyPositions, int[] allyTeamIds, int allyCount, float pick,
        bool useWalls, Rect playableBounds, float detectionRadius)
    {
        // The probe sits at the edge of sight: a cell only weighs what it can see.
        float probeDistance = detectionRadius > 0f ? detectionRadius : FallbackProbeDistance;
        float total = 0f;
        for (int i = 0; i < CandidateCount; i++)
            total += Weight(position, AngleAt(currentAngle, i), teamId, allyPositions, allyTeamIds, allyCount,
                useWalls, playableBounds, detectionRadius, probeDistance);

        float target = Mathf.Clamp01(pick) * total;
        float sum = 0f;
        float angle = AngleAt(currentAngle, CandidateCount - 1);
        for (int i = 0; i < CandidateCount; i++)
        {
            angle = AngleAt(currentAngle, i);
            sum += Weight(position, angle, teamId, allyPositions, allyTeamIds, allyCount,
                useWalls, playableBounds, detectionRadius, probeDistance);
            if (target <= sum) break;
        }
        return angle;
    }

    /// <summary>Best flee heading: candidate probes around the away-from-enemy heading,
    /// scored by enemy distance, allies and food near the probe, seen walls, and continuity.</summary>
    public static Vector2 ChooseFlee(Vector2 position, Vector2 currentFleeDir, Vector2 enemyPos, int teamId,
        Vector2[] allyPositions, int[] allyTeamIds, int allyCount,
        Vector2[] foodPositions, int foodCount, Rect playableBounds, float detectionRadius)
    {
        float probeDistance = detectionRadius > 0f ? detectionRadius : FallbackProbeDistance;
        float nearRadiusSq = probeDistance * probeDistance * 0.25f; // allies/food count within half a sight radius of the probe

        Vector2 away = position - enemyPos;
        if (away.sqrMagnitude < 0.0001f) away = currentFleeDir;
        if (away.sqrMagnitude < 0.0001f) away = Vector2.right;
        away.Normalize();
        float centerAngle = Mathf.Atan2(away.y, away.x);
        Vector2 currentDir = currentFleeDir.sqrMagnitude > 0.0001f ? currentFleeDir.normalized : Vector2.zero;

        Vector2 bestDir = away;
        float bestScore = -1f;
        for (int i = 0; i < FleeCandidateCount; i++)
        {
            float angle = centerAngle + (i - (FleeCandidateCount - 1) / 2f) * (Mathf.PI / 6f);
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Vector2 probe = position + dir * probeDistance;

            float enemyFactor = (probe - enemyPos).magnitude / probeDistance;
            int allies = CountNear(probe, nearRadiusSq, allyPositions, allyTeamIds, allyCount, teamId);
            int foods = CountNear(probe, nearRadiusSq, foodPositions, null, foodCount, 0);
            float continuity = currentDir == Vector2.zero ? 1f
                : 1f + FleeContinuityWeight * Mathf.Max(0f, Vector2.Dot(dir, currentDir));

            float score = (0.05f + enemyFactor)
                * (1f + FleeOnAlliesWeight * Mathf.Min(allies, 5))
                * (1f + FleeOnFoodWeight * Mathf.Min(foods, 3))
                * continuity
                * WallWeight(position, dir, playableBounds, detectionRadius);
            if (score > bestScore)
            {
                bestScore = score;
                bestDir = dir;
            }
        }
        return bestDir;
    }

    static int CountNear(Vector2 probe, float radiusSq, Vector2[] positions, int[] teamIds, int count, int teamId)
    {
        int found = 0;
        int limit = Mathf.Min(count, positions.Length);
        if (teamIds != null) limit = Mathf.Min(limit, teamIds.Length);
        for (int i = 0; i < limit; i++)
        {
            if (teamIds != null && teamIds[i] != teamId) continue;
            if ((positions[i] - probe).sqrMagnitude <= radiusSq) found++;
        }
        return found;
    }

    static float WallWeight(Vector2 position, Vector2 dir, Rect playableBounds, float sightRadius)
    {
        if (sightRadius <= 0f) return 1f;
        float weight = 1f;
        if (position.x - playableBounds.xMin <= sightRadius) weight *= WallFactor(dir.x);
        if (playableBounds.xMax - position.x <= sightRadius) weight *= WallFactor(-dir.x);
        if (position.y - playableBounds.yMin <= sightRadius) weight *= WallFactor(dir.y);
        if (playableBounds.yMax - position.y <= sightRadius) weight *= WallFactor(-dir.y);
        return weight;
    }

    static float AngleAt(float currentAngle, int index) =>
        currentAngle - Mathf.PI + 2f * Mathf.PI * index / CandidateCount;

    static float Weight(Vector2 position, float angle, int teamId,
        Vector2[] allyPositions, int[] allyTeamIds, int allyCount,
        bool useWalls, Rect playableBounds, float detectionRadius, float probeDistance)
    {
        Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        Vector2 probe = position + dir * probeDistance;
        float allyRadiusSquared = probeDistance * probeDistance;
        int count = 0;
        int limit = Mathf.Min(allyCount, Mathf.Min(allyPositions.Length, allyTeamIds.Length));
        for (int i = 0; i < limit; i++)
        {
            if (allyTeamIds[i] != teamId) continue;
            Vector2 offset = allyPositions[i] - position;
            if (offset.sqrMagnitude < 0.0001f) continue;
            if ((allyPositions[i] - probe).sqrMagnitude <= allyRadiusSquared) count++;
        }

        float weight = 1f / (1f + count);
        if (useWalls) weight *= WallWeight(position, dir, playableBounds, detectionRadius);
        return weight;
    }

    // inwardComponent is the candidate's component pointing away from the wall (-1..1).
    static float WallFactor(float inwardComponent) =>
        inwardComponent >= 0.45f ? 1f :
        inwardComponent <= -0.45f ? WallTowardWeight :
        WallAlongWeight;
}
