using UnityEngine;

/// <summary>Picks a wander heading biased toward space with fewer allies.</summary>
public static class WanderDirectionSelector
{
    const int CandidateCount = 12;
    const float MaxOffset = 1f;
    const float ProbeDistance = 6f;
    const float AllyRadiusSquared = 36f;

    public static float Choose(Vector2 position, float currentAngle, int teamId,
        Vector2[] allyPositions, int[] allyTeamIds, int allyCount, float pick)
    {
        float total = 0f;
        for (int i = 0; i < CandidateCount; i++)
            total += Weight(position, AngleAt(currentAngle, i), teamId, allyPositions, allyTeamIds, allyCount);

        float target = Mathf.Clamp01(pick) * total;
        float sum = 0f;
        float angle = AngleAt(currentAngle, CandidateCount - 1);
        for (int i = 0; i < CandidateCount; i++)
        {
            angle = AngleAt(currentAngle, i);
            sum += Weight(position, angle, teamId, allyPositions, allyTeamIds, allyCount);
            if (target <= sum) break;
        }
        return angle;
    }

    static float AngleAt(float currentAngle, int index) =>
        currentAngle - MaxOffset + 2f * MaxOffset * index / (CandidateCount - 1);

    static float Weight(Vector2 position, float angle, int teamId,
        Vector2[] allyPositions, int[] allyTeamIds, int allyCount)
    {
        Vector2 probe = position + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * ProbeDistance;
        int count = 0;
        int limit = Mathf.Min(allyCount, Mathf.Min(allyPositions.Length, allyTeamIds.Length));
        for (int i = 0; i < limit; i++)
        {
            if (allyTeamIds[i] != teamId) continue;
            Vector2 offset = allyPositions[i] - position;
            if (offset.sqrMagnitude < 0.0001f) continue;
            if ((allyPositions[i] - probe).sqrMagnitude <= AllyRadiusSquared) count++;
        }
        return 1f / (1f + count);
    }
}
