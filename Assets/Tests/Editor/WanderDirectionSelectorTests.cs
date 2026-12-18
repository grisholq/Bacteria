using NUnit.Framework;
using UnityEngine;

public sealed class WanderDirectionSelectorTests
{
    const int CandidateCount = 12;
    const float MaxOffset = 1f;

    [Test]
    public void Chooses_less_crowded_direction()
    {
        Vector2 position = Vector2.zero;
        Vector2[] allies = { new Vector2(10f, 0f), new Vector2(10f, 1f), new Vector2(10f, -1f) };
        int[] teams = { 1, 1, 1 };
        int crowded = 0;

        for (int i = 0; i < 200; i++)
        {
            float angle = WanderDirectionSelector.Choose(position, 0f, 1, allies, teams, allies.Length, i / 200f);
            if (Mathf.Abs(angle) < 0.2f) crowded++;
        }

        Assert.Less(crowded, 20, "center direction should be avoided when allies are ahead");
    }

    [Test]
    public void No_allies_preserves_random_variation()
    {
        float first = WanderDirectionSelector.Choose(Vector2.zero, 0f, 1, new Vector2[0], new int[0], 0, 0.05f);
        float second = WanderDirectionSelector.Choose(Vector2.zero, 0f, 1, new Vector2[0], new int[0], 0, 0.95f);

        Assert.Greater(second - first, 1f, "empty space should still produce different directions");
    }

    [Test]
    public void Other_team_is_not_an_ally()
    {
        Vector2[] others = { new Vector2(10f, 0f) };
        int[] teams = { 999 };
        float sum = 0f;

        for (int i = 0; i < CandidateCount * 10; i++)
            sum += WanderDirectionSelector.Choose(Vector2.zero, 0f, 1, others, teams, others.Length, i / (float)(CandidateCount * 10));

        Assert.Less(Mathf.Abs(sum / (CandidateCount * 10)), 0.2f, "other team should not bias the angle");
    }

    [Test]
    public void Candidate_angles_stay_near_current_heading()
    {
        float first = WanderDirectionSelector.Choose(Vector2.zero, 2f, 1, new Vector2[0], new int[0], 0, 0f);
        float last = WanderDirectionSelector.Choose(Vector2.zero, 2f, 1, new Vector2[0], new int[0], 0, 0.999f);

        Assert.That(first, Is.InRange(2f - MaxOffset - 0.01f, 2f - MaxOffset + 0.01f));
        Assert.That(last, Is.InRange(2f + MaxOffset - 0.2f, 2f + MaxOffset + 0.01f));
    }
}
