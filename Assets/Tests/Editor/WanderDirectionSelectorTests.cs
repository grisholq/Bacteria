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

    [Test]
    public void Wander_probe_uses_detection_radius_not_fixed_distance()
    {
        // Allies sit 10 units ahead. With a 3-unit sight radius the probe (3 ahead)
        // never reaches them, so the crowded heading is picked as often as any other.
        // With a 12-unit radius the probe lands past them and the heading is avoided.
        Vector2[] allies = { new Vector2(10f, 0f), new Vector2(10f, 1f), new Vector2(10f, -1f) };
        int[] teams = { 1, 1, 1 };
        Rect farWalls = new Rect(-100f, -100f, 200f, 200f);
        const int picks = 1200;
        int smallSight = 0, largeSight = 0;

        for (int i = 0; i < picks; i++)
        {
            float pick = i / (float)picks;
            float small = WanderDirectionSelector.Choose(Vector2.zero, 0f, 1, allies, teams, allies.Length, pick, farWalls, 3f);
            float large = WanderDirectionSelector.Choose(Vector2.zero, 0f, 1, allies, teams, allies.Length, pick, farWalls, 12f);
            if (Mathf.Abs(small) < 0.2f) smallSight++;
            if (Mathf.Abs(large) < 0.2f) largeSight++;
        }

        Assert.Less(largeSight, smallSight / 2, "crowded heading should be avoided only when the probe can see the allies");
    }

    static Vector2 ChooseFlee(Vector2 enemyPos, Vector2 currentDir, Vector2[] foods, Rect playable, float detectionRadius)
    {
        return WanderDirectionSelector.ChooseFlee(
            Vector2.zero, currentDir, enemyPos, 1,
            new Vector2[0], new int[0], 0, foods, foods.Length, playable, detectionRadius);
    }

    [Test]
    public void Flee_prefers_direction_with_food()
    {
        // Enemy 3 west, fleeing east. Food waits at the 60-degree probe point.
        Rect farWalls = new Rect(-100f, -100f, 200f, 200f);
        Vector2[] withFood = { new Vector2(5f, 8.66f) };

        Vector2 fed = ChooseFlee(new Vector2(-3f, 0f), Vector2.right, withFood, farWalls, 10f);
        Vector2 hungry = ChooseFlee(new Vector2(-3f, 0f), Vector2.right, new Vector2[0], farWalls, 10f);

        Assert.Greater(fed.y, 0.8f, "food ahead-side should pull the flee heading toward it");
        Assert.Greater(hungry.x, 0.8f, "without food the cell should run straight away from the enemy");
    }

    [Test]
    public void Flee_avoids_wall_when_enemy_is_on_the_other_side()
    {
        // Cell 0.5 from the left wall, enemy east: straight away is into the wall.
        Rect playable = new Rect(0f, -100f, 200f, 200f);
        Vector2 dir = WanderDirectionSelector.ChooseFlee(
            new Vector2(0.5f, 0f), Vector2.left, new Vector2(5.5f, 0f), 1,
            new Vector2[0], new int[0], 0, new Vector2[0], 0, playable, 10f);

        Assert.Greater(dir.x, -0.2f, "flee heading must not dive into the nearby wall");
    }
}
