using UnityEngine;

/// <summary>Picks a wander heading biased toward space with fewer allies and away from seen walls.</summary>
public static class WanderDirectionSelector
{
    const int CandidateCount = 12;
    const float ProbeDistance = 6f;
    const float AllyRadiusSquared = 36f;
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
        float total = 0f;
        for (int i = 0; i < CandidateCount; i++)
            total += Weight(position, AngleAt(currentAngle, i), teamId, allyPositions, allyTeamIds, allyCount,
                useWalls, playableBounds, detectionRadius);

        float target = Mathf.Clamp01(pick) * total;
        float sum = 0f;
        float angle = AngleAt(currentAngle, CandidateCount - 1);
        for (int i = 0; i < CandidateCount; i++)
        {
            angle = AngleAt(currentAngle, i);
            sum += Weight(position, angle, teamId, allyPositions, allyTeamIds, allyCount,
                useWalls, playableBounds, detectionRadius);
            if (target <= sum) break;
        }
        return angle;
    }

    static float AngleAt(float currentAngle, int index) =>
        currentAngle - Mathf.PI + 2f * Mathf.PI * index / CandidateCount;

    static float Weight(Vector2 position, float angle, int teamId,
        Vector2[] allyPositions, int[] allyTeamIds, int allyCount,
        bool useWalls, Rect playableBounds, float detectionRadius)
    {
        Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        Vector2 probe = position + dir * ProbeDistance;
        int count = 0;
        int limit = Mathf.Min(allyCount, Mathf.Min(allyPositions.Length, allyTeamIds.Length));
        for (int i = 0; i < limit; i++)
        {
            if (allyTeamIds[i] != teamId) continue;
            Vector2 offset = allyPositions[i] - position;
            if (offset.sqrMagnitude < 0.0001f) continue;
            if ((allyPositions[i] - probe).sqrMagnitude <= AllyRadiusSquared) count++;
        }

        float weight = 1f / (1f + count);
        if (useWalls && detectionRadius > 0f)
        {
            // A wall counts as seen when its line is within the cell's sight radius.
            if (position.x - playableBounds.xMin <= detectionRadius) weight *= WallFactor(dir.x);
            if (playableBounds.xMax - position.x <= detectionRadius) weight *= WallFactor(-dir.x);
            if (position.y - playableBounds.yMin <= detectionRadius) weight *= WallFactor(dir.y);
            if (playableBounds.yMax - position.y <= detectionRadius) weight *= WallFactor(-dir.y);
        }
        return weight;
    }

    // inwardComponent is the candidate's component pointing away from the wall (-1..1).
    static float WallFactor(float inwardComponent) =>
        inwardComponent >= 0.45f ? 1f :
        inwardComponent <= -0.45f ? WallTowardWeight :
        WallAlongWeight;
}
