public static class BenchmarkProfile
{
    public const string Name = "Benchmark_v3";
    public const float InitialEnergy = 0.9f;
    public const int Seed = 67321;
    public const int Seconds = 20;
    public const int StepsPerSecond = 50;
    public const int Finish = Seconds * StepsPerSecond;
    public static SimulationSettings Create() => SimulationSettings.CreateDefaults(
        80, 40, 1000, 75, 75, 2, 100, 3, 12, 2, 100, 3, 12, 50);

    public static string HistoryFile(int speed, bool automated, bool editor)
    {
        string suffix = automated ? "-auto" : editor ? "-editor" : "";
        return $"{Name}-{speed}x{suffix}.json";
    }

    public static string LastSpeedFile(bool automated, bool editor)
    {
        string suffix = automated ? "-auto" : editor ? "-editor" : "";
        return $"{Name}-last{suffix}.json";
    }
}
