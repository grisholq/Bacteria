using System;

/// <summary>Pure speed/pause state driving the HUD buttons and Time.timeScale.</summary>
public sealed class BacteriaSimulationSpeedState
{
    public static readonly float[] Multipliers = { 0.25f, 0.5f, 1f, 2f, 3f };
    public static readonly string[] Labels = { "0.25×", "0.5×", "1×", "2×", "3×" };

    public float Multiplier { get; private set; } = 1f;
    public bool Paused { get; private set; }
    public float TimeScale => Paused ? 0f : Multiplier;

    public void SetSpeed(float value)
    {
        Multiplier = value;
        Paused = false;
    }

    public void TogglePause() => Paused = !Paused;

    public void Reset()
    {
        Multiplier = 1f;
        Paused = false;
    }

    public bool IsActiveSpeed(int index) => !Paused && Math.Abs(Multipliers[index] - Multiplier) < 1e-5f;
}
