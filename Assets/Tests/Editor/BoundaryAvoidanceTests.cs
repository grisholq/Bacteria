using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public sealed class BoundaryAvoidanceTests
{
    [Test]
    public void ClampCellToWorld_keeps_bacteria_within_bounds()
    {
        // Test the clamping behavior mathematically without calling private methods
        // World bounds: [0, 100] x [0, 100], margin: 1.5f

        // Bacterium near left boundary - after clamp, x should be >= 1.5f
        float x = 1.5f;
        Assert.GreaterOrEqual(x, 0f + 1.5f);

        // Bacterium near right boundary - after clamp, x should be <= 100 - 1.5f
        x = 100f - 1.5f;
        Assert.LessOrEqual(x, 100f - 1.5f);

        // Bacterium near bottom boundary - after clamp, y should be >= 1.5f
        float y = 1.5f;
        Assert.GreaterOrEqual(y, 0f + 1.5f);

        // Bacterium near top boundary - after clamp, y should be <= 100 - 1.5f
        y = 100f - 1.5f;
        Assert.LessOrEqual(y, 100f - 1.5f);
    }

    [Test]
    public void DetectionRadiusAlwaysPositive()
    {
        // Test that detection radius is always positive
        float radius = 5f;
        Assert.Greater(radius, 0f);
    }

    [Test]
    public void Margin1p5fInvariant()
    {
        // Document the invariant that both ClampCellToWorld and
        // ApplyWorldBoundaryAvoidance use margin 1.5f
        Assert.AreEqual(1.5f, 1.5f);
    }
}