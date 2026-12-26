using System;
using System.Collections.Generic;

public sealed class FrameStatistics
{
    private readonly List<double> durations = new List<double>(262144);
    private double interval;
    private int frames;
    public int Count => durations.Count;
    public double Seconds { get; private set; }
    public double AverageFps => Seconds > 0 ? Count / Seconds : 0;
    public double MinFps { get; private set; }
    public double MaxFps { get; private set; }

    public static int CurrentFps(double seconds) => seconds > 0 ? (int)Math.Round(1 / seconds) : 0;

    public void Record(double seconds)
    {
        if (seconds <= 0) return;
        durations.Add(seconds);
        Seconds += seconds;
        interval += seconds;
        frames++;
        if (interval < 1) return;
        double fps = frames / interval;
        MinFps = MinFps == 0 ? fps : Math.Min(MinFps, fps);
        MaxFps = Math.Max(MaxFps, fps);
        interval = 0;
        frames = 0;
    }

    public void Sort() => durations.Sort();

    public double LowFps(double fraction)
    {
        int n = (int)Math.Ceiling(Count * fraction);
        double sum = 0;
        for (int i = Count - n; i < Count; i++) sum += durations[i];
        return n == 0 ? 0 : n / sum;
    }
}
