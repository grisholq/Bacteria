using NUnit.Framework;
using UnityEngine;

public sealed class WanderDirectionSelectorTests
{
    const int CandidateCount = 12;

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
        float sumCos = 0f, sumSin = 0f;

        for (int i = 0; i < CandidateCount * 10; i++)
        {
            float angle = WanderDirectionSelector.Choose(Vector2.zero, 0f, 1, others, teams, others.Length, i / (float)(CandidateCount * 10));
            sumCos += Mathf.Cos(angle);
            sumSin += Mathf.Sin(angle);
        }

        float meanLength = Mathf.Sqrt(sumCos * sumCos + sumSin * sumSin) / (CandidateCount * 10);
        Assert.Less(meanLength, 0.2f, "other team should not bias the direction");
    }

    [Test]
    public void Candidates_cover_full_circle()
    {
        float first = WanderDirectionSelector.Choose(Vector2.zero, 2f, 1, new Vector2[0], new int[0], 0, 0f);
        float last = WanderDirectionSelector.Choose(Vector2.zero, 2f, 1, new Vector2[0], new int[0], 0, 0.999f);
        float step = 2f * Mathf.PI / CandidateCount;

        Assert.That(first, Is.InRange(2f - Mathf.PI - 0.01f, 2f - Mathf.PI + 0.01f));
        Assert.That(last, Is.InRange(2f + Mathf.PI - step - 0.01f, 2f + Mathf.PI + 0.01f));
    }

    [Test]
    public void Seen_wall_is_rarely_chosen()
    {
        // Playable area starts at x=0; the cell sits 0.5 from the left wall, well inside its 3-unit sight radius.
        Rect playable = new Rect(0f, -10f, 20f, 20f);
        Vector2 position = new Vector2(0.5f, 0f);
        int towardWall = 0, awayFromWall = 0;
        const int picks = 1200;

        for (int i = 0; i < picks; i++)
        {
            float angle = WanderDirectionSelector.Choose(
                position, Mathf.PI, 1, new Vector2[0], new int[0], 0, i / (float)picks, playable, 3f);
            float dx = Mathf.Cos(angle);
            if (dx < -0.25f) towardWall++;
            if (dx > 0.5f) awayFromWall++;
        }

        Assert.Less(towardWall / (float)picks, 0.1f, "headings into a seen wall should be rare");
        Assert.Greater(awayFromWall / (float)picks, 0.5f, "headings away from a seen wall should dominate");
    }
}
