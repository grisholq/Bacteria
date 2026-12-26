using System.IO;
using NUnit.Framework;

public class BenchmarkTests
{
    static BenchmarkResult Sample(double fps)
    {
        var r = new BenchmarkResult { version = "1", conditions = "PC", checkpoints = new[] {"a", "b", "c"},
            values = new double[BenchmarkResult.Labels.Length] };
        r.values[0] = fps;
        return r;
    }

    [Test]
    public void TenNewestKeepTheirOriginalComparisonsAfterReload()
    {
        var history = new BenchmarkHistory();
        foreach (int fps in new[] { 20, 80, 90, 100, 110, 120, 132 }) history.Push(Sample(fps));
        for (int i = 0; i < 9; i++) history.Push(Sample(200 + i));
        var copy = UnityEngine.JsonUtility.FromJson<BenchmarkHistory>(UnityEngine.JsonUtility.ToJson(history));
        Assert.AreEqual(10, copy.entries.Count);
        Assert.AreEqual(208, copy.Latest.values[0]);
        var oldest = copy.entries[9];
        Assert.AreEqual(5, oldest.counts[0]);
        Assert.AreEqual(10, oldest.Change(0, false));
        Assert.AreEqual(32, oldest.Change(0, true));
    }

    [Test]
    public void LegacyHistoryFiltersIncompatibleRunsPerMetric()
    {
        var json = "{\"previous\":" + UnityEngine.JsonUtility.ToJson(Sample(80))
            + ",\"latest\":" + UnityEngine.JsonUtility.ToJson(Sample(100)) + "}";
        var history = UnityEngine.JsonUtility.FromJson<BenchmarkHistory>(json);
        Assert.AreEqual(25, history.Latest.Change(0, false));
        var incompatible = Sample(500);
        incompatible.conditions = "other";
        history.Push(incompatible);
        var result = Sample(135);
        result.allocationSource = "frame";
        history.Push(result);
        Assert.IsNull(result.Change(0, false));
        Assert.AreEqual(50, result.Change(0, true));
        Assert.AreEqual(2, result.counts[0]);
        Assert.AreEqual(0, result.counts[9]);
        Assert.IsNull(result.Change(10, true));
    }

    [Test]
    public void HistoriesSeparateSpeedsAndLeaveV1Alone()
    {
        var names = new System.Collections.Generic.HashSet<string>();
        for (int speed = 1; speed <= 3; speed++)
        {
            Assert.IsTrue(names.Add(BenchmarkProfile.HistoryFile(speed, false, false)));
            Assert.IsTrue(names.Add(BenchmarkProfile.HistoryFile(speed, false, true)));
            Assert.IsTrue(names.Add(BenchmarkProfile.HistoryFile(speed, true, false)));
        }
        Assert.IsFalse(names.Contains("benchmark.json"));
    }

    [Test]
    public void TemporarySeedRepeatsAndResumesTheOrdinaryStream()
    {
        var type = System.Type.GetType("SimulationRandom, Assembly-CSharp", true);
        object Generator(int seed) => System.Activator.CreateInstance(type, seed);
        object Next(object rng) => type.GetMethod("Value").Invoke(rng, null);
        var rng = Generator(9);
        var reference = Generator(9);
        for (int i = 0; i < 2; i++)
        {
            var restore = (System.Action)type.GetMethod("UseTemporarySeed").Invoke(rng, new object[] { BenchmarkProfile.Seed });
            Assert.AreEqual(Next(Generator(BenchmarkProfile.Seed)), Next(rng));
            restore();
            Assert.AreEqual(Next(reference), Next(rng));
        }
    }

    [Test]
    public void JsonRoundTripKeepsFirstBaselineAndDoesNotInventOlderBuild()
    {
        var history = new BenchmarkHistory();
        var result = new BenchmarkResult { version = "1", conditions = "test", values = new double[BenchmarkResult.Labels.Length] };
        result.values[0] = 60;
        for (int i = 0; i < result.checkpoints.Length; i++) result.checkpoints[i] = i.ToString();
        history.Push(result);
        var copy = UnityEngine.JsonUtility.FromJson<BenchmarkHistory>(UnityEngine.JsonUtility.ToJson(history));
        Assert.IsTrue(copy.Latest.Valid);
        Assert.AreEqual("1", copy.Push(result).version);
        Assert.AreEqual(2, copy.entries.Count);
        Assert.IsNull(copy.entries[1].Change(0, false));
    }

    [Test]
    public void RepeatsCompareWithImmediatelyPrecedingRun()
    {
        var history = new BenchmarkHistory();
        BenchmarkResult Make(string version)
        {
            var result = new BenchmarkResult { version = version, conditions = "PC", values = new double[BenchmarkResult.Labels.Length] };
            result.values[0] = 60;
            for (int i = 0; i < result.checkpoints.Length; i++) result.checkpoints[i] = i.ToString();
            return result;
        }
        var a = Make("1");
        var b = Make("2");
        var repeat = Make("2");
        Assert.IsNull(history.Push(a));
        Assert.AreSame(a, history.Push(b));
        Assert.AreSame(b, history.Push(repeat));
        Assert.AreSame(repeat, history.Push(Make("3")));
        Assert.IsNull(a.Mismatch(b));
        b.checkpoints[2] = "other";
        StringAssert.Contains("1000", a.Mismatch(b));
        b.conditions = "other PC";
        Assert.IsNotNull(a.Mismatch(b));
        Assert.IsNull(BenchmarkResult.Percent(0, 100));
        Assert.AreEqual(25, BenchmarkResult.Percent(80, 100));
    }

    [Test]
    public void ProfileIsIndependentOfPreviousRun()
    {
        var first = BenchmarkProfile.Create();
        first.MapSize = 9;
        var next = BenchmarkProfile.Create();
        Assert.AreEqual(50, next.MapSize);
        Assert.AreEqual("Benchmark_v3", BenchmarkProfile.Name);
        Assert.AreEqual(75, next.PlayerStartCount);
        Assert.AreEqual(75, next.EnemyStartCount);
        Assert.AreEqual(1000, next.InitialFoodCount);
        Assert.GreaterOrEqual(next.FoodSpawnRate, 80);
        Assert.AreEqual(40, next.FoodEnergy);
        Assert.AreEqual(12, next.PlayerDivisionChance);
        Assert.AreEqual(12, next.EnemyDivisionChance);
        Assert.AreEqual(67321, BenchmarkProfile.Seed);
    }

    [Test]
    public void TwentySecondsStartAtZeroAndKeepThePreviousHistorySeparate()
    {
        Assert.AreEqual(1000, BenchmarkProfile.Finish);
        Assert.AreEqual(3, new BenchmarkResult().checkpoints.Length);
        Assert.AreNotEqual("Benchmark_v2-1x.json", BenchmarkProfile.HistoryFile(1, false, false));
    }

    [Test]
    public void DisplayUsesCurrentFrameEvenBeforeFirstSecond()
    {
        Assert.AreEqual(100, FrameStatistics.CurrentFps(0.01));
        Assert.AreEqual(50, FrameStatistics.CurrentFps(0.02));
        Assert.AreEqual(0, FrameStatistics.CurrentFps(0));
    }

    [Test]
    public void LowsUseMeanDurationOfSlowestFrames()
    {
        var stats = new FrameStatistics();
        for (int i = 0; i < 990; i++) stats.Record(0.01);
        for (int i = 0; i < 9; i++) stats.Record(0.02);
        stats.Record(0.04);
        stats.Sort();
        Assert.AreEqual(1000 / 10.12, stats.AverageFps, 0.001);
        Assert.AreEqual(1000 / 22.0, stats.LowFps(0.01), 0.001);
        Assert.AreEqual(25, stats.LowFps(0.001), 0.001);
        Assert.AreEqual(100, stats.MaxFps, 0.01);
        Assert.Less(stats.MinFps, 100);
    }

    static string TempPath(string name) =>
        Path.Combine(Path.GetTempPath(), "bacteria-history-" + System.Guid.NewGuid().ToString("N"), name);

    [Test]
    public void HistoryStoreRoundTripsEntriesInOrder()
    {
        string path = TempPath("h.json");
        try
        {
            var history = new BenchmarkHistory();
            var ticks = new System.DateTime(2026, 12, 26, 10, 30, 0, System.DateTimeKind.Utc).Ticks;
            var first = Sample(80); first.utcTicks = ticks;
            history.Push(first);
            history.Push(Sample(100));
            Assert.IsNull(BenchmarkHistoryStore.Save(path, history));
            var loaded = BenchmarkHistoryStore.Load(path, out string error);
            Assert.IsNull(error);
            Assert.AreEqual(2, loaded.entries.Count);
            Assert.AreEqual(100, loaded.entries[0].values[0]);
            Assert.AreEqual(ticks, loaded.entries[1].utcTicks);
            Assert.AreEqual(25, loaded.entries[0].Change(0, false));
        }
        finally { if (File.Exists(path)) File.Delete(path); if (File.Exists(path + ".bak")) File.Delete(path + ".bak"); }
    }

    [Test]
    public void MissingHistoryFileLoadsEmptyWithoutError()
    {
        var loaded = BenchmarkHistoryStore.Load(TempPath("missing.json"), out string error);
        Assert.IsNull(error);
        Assert.AreEqual(0, loaded.entries.Count);
        Assert.AreEqual(1, BenchmarkHistoryStore.LastSpeedOrDefault(TempPath("dir"), false, false));
    }

    [Test]
    public void CorruptHistoryIsReportedAndOriginalPreservedAsBackup()
    {
        string path = TempPath("corrupt.json");
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        try
        {
            File.WriteAllText(path, "{broken json");
            var loaded = BenchmarkHistoryStore.Load(path, out string error);
            Assert.IsNotNull(error);
            Assert.AreEqual(0, loaded.entries.Count);
            Assert.IsTrue(BenchmarkHistoryStore.PreserveCorrupt(path));
            Assert.AreEqual("{broken json", File.ReadAllText(path + ".bak"));
            Assert.IsTrue(File.Exists(path), "original must stay until replaced by a successful save");
        }
        finally { if (File.Exists(path)) File.Delete(path); if (File.Exists(path + ".bak")) File.Delete(path + ".bak"); }
    }

    [Test]
    public void LastSpeedRoundTripsAndDefaultsOnInvalidValue()
    {
        string dir = Path.Combine(Path.GetTempPath(), "bacteria-history-" + System.Guid.NewGuid().ToString("N"));
        try
        {
            Assert.IsNull(BenchmarkHistoryStore.SaveLastSpeed(dir, 3, false, false));
            Assert.AreEqual(3, BenchmarkHistoryStore.LastSpeedOrDefault(dir, false, false));
            File.WriteAllText(Path.Combine(dir, BenchmarkProfile.LastSpeedFile(false, false)), "{\"speed\":9}");
            Assert.AreEqual(1, BenchmarkHistoryStore.LastSpeedOrDefault(dir, false, false));
        }
        finally { if (Directory.Exists(dir)) Directory.Delete(dir, true); }
    }

    [Test]
    public void ShortWindowHasNoFullSecond()
    {
        var stats = new FrameStatistics();
        stats.Record(0.02);
        Assert.AreEqual(0, stats.MinFps);
        Assert.AreEqual(50, stats.LowFps(0.001), 0.001);
    }
}
