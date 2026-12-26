using System;
using UnityEngine;

/// <summary>Seedable random source with helpers used by simulation systems.</summary>
public sealed class SimulationRandom
{
    private System.Random random;
    private bool hasSpareGaussian;
    private double spareGaussian;

    public SimulationRandom(int seed)
    {
        Reset(seed);
    }

    public void Reset(int seed)
    {
        random = new System.Random(seed);
        hasSpareGaussian = false;
        spareGaussian = 0d;
    }

    // Keep the stream object shared by physics, food and division, then resume the original sequence.
    public Action UseTemporarySeed(int seed)
    {
        var saved = (random, hasSpareGaussian, spareGaussian);
        Reset(seed);
        return () => (random, hasSpareGaussian, spareGaussian) = saved;
    }

    public float Value()
    {
        return (float)random.NextDouble();
    }

    public float Range(float minimum, float maximum)
    {
        return minimum + (maximum - minimum) * Value();
    }

    public int Range(int minimumInclusive, int maximumExclusive)
    {
        if (maximumExclusive <= minimumInclusive) return minimumInclusive;
        return random.Next(minimumInclusive, maximumExclusive);
    }

    public Vector2 InsideUnitCircle()
    {
        float angle = Range(0f, Mathf.PI * 2f);
        float radius = Mathf.Sqrt(Value());
        return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
    }

    public float Normal(float mean, float standardDeviation)
    {
        if (standardDeviation <= 0f) return mean;
        if (hasSpareGaussian)
        {
            hasSpareGaussian = false;
            return mean + (float)spareGaussian * standardDeviation;
        }

        double u1 = Math.Max(double.Epsilon, random.NextDouble());
        double u2 = random.NextDouble();
        double magnitude = Math.Sqrt(-2d * Math.Log(u1));
        double angle = 2d * Math.PI * u2;
        spareGaussian = magnitude * Math.Sin(angle);
        hasSpareGaussian = true;
        return mean + (float)(magnitude * Math.Cos(angle)) * standardDeviation;
    }
}
