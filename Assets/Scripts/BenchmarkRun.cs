using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class BenchmarkRun
{
    private readonly FrameStatistics frames = new FrameStatistics();
    private readonly int width = Screen.width, height = Screen.height;
    private readonly int vsync = QualitySettings.vSyncCount, limit = Application.targetFrameRate;
    private readonly System.Random visuals = new System.Random(BenchmarkProfile.Seed);
    private readonly Action restoreRandom;
    private readonly Scene scene;
    public Transform Bodies { get; }
    public PhysicsScene2D Physics { get; }
    private long allocated;
    private ProfilerRecorder frameAllocations;
    private long recordedBytes;
    private int collections;
    private double foodTime, cellTime, visualTime;
    private double frameStart;
    public int Step { get; private set; }
    public int Speed { get; }
    public int Births { get; private set; }
    private int initialCount;
    public void RecordBirth() => Births++;
    public bool Done => Step >= BenchmarkProfile.Finish;
    public string Invalid { get; private set; }
    public readonly BenchmarkResult Result = new BenchmarkResult();
    public BenchmarkResult Baseline { get; private set; }
    public string Warning { get; private set; }
    public string HistoryWarning { get; private set; }
    public string Progress => $"Замер ×{Speed}   {Step / BenchmarkProfile.StepsPerSecond} / {BenchmarkProfile.Seconds} игр. с";

    public BenchmarkRun(SimulationRandom random, int speed)
    {
        // A new Box2D world resets the contact ordering left by the previous run.
        scene = SceneManager.CreateScene($"Benchmark-{Time.frameCount}", new CreateSceneParameters(LocalPhysicsMode.Physics2D));
        Physics = scene.GetPhysicsScene2D();
        Bodies = new GameObject("BenchmarkBodies").transform;
        SceneManager.MoveGameObjectToScene(Bodies.gameObject, scene);
        Speed = speed;
        restoreRandom = random.UseTemporarySeed(BenchmarkProfile.Seed);
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        frameAllocations = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
        Result.version = Application.version;
        Result.conditions = FormattableString.Invariant(
            $"{BenchmarkProfile.Name} seed={BenchmarkProfile.Seed} Unity={Application.unityVersion} platform={Application.platform} CPU={SystemInfo.processorType} GPU={SystemInfo.graphicsDeviceName} API={SystemInfo.graphicsDeviceType} resolution={width}x{height} quality={QualitySettings.GetQualityLevel()} vSync={QualitySettings.vSyncCount} targetFPS={Application.targetFrameRate} dt={Time.fixedDeltaTime:R}");
        Result.conditions += $" playback={Speed} physics=isolated";
        var p = BenchmarkProfile.Create();
        GameLogger.Log($"BENCHMARK START build={Result.version} {Result.conditions} map={p.MapSize}x{p.MapSize} allies={p.PlayerStartCount} enemies={p.EnemyStartCount} food={p.InitialFoodCount} spawn={p.FoodSpawnRate} energy={p.FoodEnergy} speed={p.PlayerSpeed} capacity={p.PlayerEnergyCapacity} radius={p.PlayerSearchRadius} division={p.PlayerDivisionChance}% initialEnergy={BenchmarkProfile.InitialEnergy:P0} warmup=0 measure={BenchmarkProfile.Finish}");
    }

    public void PrepareFood(Food food)
    {
        food.visualSpin = visuals.Next(6, 19) * (visuals.Next(2) == 0 ? -1.1f : 1.1f);
    }

    public void LoseFocus() => Invalid = "Потеря фокуса окна";

    public void Restore()
    {
        restoreRandom();
        frameAllocations.Dispose();
        QualitySettings.vSyncCount = vsync;
        Application.targetFrameRate = limit;
        if (scene.IsValid() && scene.isLoaded) SceneManager.UnloadSceneAsync(scene);
    }

    public void Begin(List<Bacterium> cells, List<Food> food)
    {
        initialCount = cells.Count;
        Checkpoint(cells, food);
        GameLogger.Log("BENCHMARK MEASURE");
        allocated = AllocatedBytes();
        collections = GC.CollectionCount(0);
    }

    private void Checkpoint(List<Bacterium> cells, List<Food> food)
    {
        uint hash = 2166136261;
        void Add(int value) => hash = unchecked((hash ^ (uint)value) * 16777619);
        void Number(float value) => Add(BitConverter.SingleToInt32Bits(value));
        void Vector(Vector2 v) { Number(v.x); Number(v.y); }
        Add(cells.Count);
        int alive = 0, available = 0;
        foreach (var cell in cells)
        {
            if (cell.animState != Bacterium.AnimState.Dying && cell.energy > 0) alive++;
            Add(cell.teamId);
            Vector(cell.pos);
            Vector(cell.vel);
            Number(cell.energy);
            Number(cell.wanderAngle);
            Number(cell.wanderTimer);
        }
        Add(food.Count);
        foreach (var f in food)
        {
            if (f.eaterId == 0 && f.amount > 0) available++;
            Vector(f.pos);
            Vector(f.vel);
            Number(f.amount);
            Add(f.SpriteIndex);
            Number(f.visualSpin);
        }
        Result.checkpoints[Step / 500] = hash.ToString("X8");
        GameLogger.Log($"BENCHMARK step={Step} cells={cells.Count} alive={alive} births={Births} deaths={initialCount + Births - alive} food={food.Count} available={available} checksum={hash:X8}");
    }

    public void EndStep(IBacteriaPhysics bodies, List<Bacterium> cells, List<Food> food, double foodSeconds, double cellSeconds)
    {
        if (!Physics.Simulate(Time.fixedDeltaTime))
        {
            Invalid = "Не удалось выполнить шаг физики";
            return;
        }
        bodies.SyncPhysicsState(cells, food);
        Step++;
        foodTime += foodSeconds;
        cellTime += cellSeconds;
        if (Step % 500 == 0) Checkpoint(cells, food);
    }

    private static long AllocatedBytes()
    {
        try { return GC.GetAllocatedBytesForCurrentThread(); }
        catch (NotSupportedException) { return -1; }
        catch (NotImplementedException) { return -1; }
    }

    // Measure between visual updates, excluding setup but including the final physics steps.
    public void Frame(double visualSeconds)
    {
        if (Screen.width != width || Screen.height != height) Invalid = "Изменилось разрешение";
        double now = Time.realtimeSinceStartupAsDouble - visualSeconds;
        if (frameStart > 0)
        {
            frames.Record(now - frameStart);
            if (frameAllocations.Valid) recordedBytes += frameAllocations.LastValue;
        }
        frameStart = now;
        visualTime += visualSeconds;
    }

    public void Finish(int cells, int food, bool automated)
    {
        long end = AllocatedBytes();
        long bytes = recordedBytes > 0 ? recordedBytes : allocated >= 0 && end > allocated ? end - allocated : -1;
        string source = recordedBytes > 0 ? "frame" : bytes > 0 ? "main-thread" : "N/A";
        Result.allocationSource = source;
        int gc = GC.CollectionCount(0) - collections;
        frames.Sort();
        double steps = Step;
        Result.values = new[] {
            frames.AverageFps, frames.MinFps, frames.MaxFps, frames.LowFps(0.01), frames.LowFps(0.001),
            1000 / frames.AverageFps, cellTime * 1000 / steps, foodTime * 1000 / steps, visualTime * 1000 / frames.Count,
            bytes < 0 ? -1 : bytes / 1048576.0, gc
        };
        Result.utcTicks = DateTime.UtcNow.Ticks;
        string path = Path.Combine(Application.persistentDataPath, BenchmarkProfile.HistoryFile(Speed, automated, Application.isEditor));
        var history = BenchmarkHistoryStore.Load(path, out string loadError);
        if (loadError != null)
        {
            GameLogger.LogWarning("BENCHMARK history unavailable: " + loadError);
            HistoryWarning = BenchmarkHistoryStore.PreserveCorrupt(path)
                ? "Файл истории был повреждён; прежний файл сохранён рядом как .bak"
                : "Файл истории был повреждён и не сохранён";
        }

        var last = history.Latest;
        Baseline = history.Push(Result);
        Warning = Baseline == null ? "Первый замер" : Result.Mismatch(Baseline);
        var log = new StringBuilder();
        log.AppendLine($"========== PERFORMANCE BENCHMARK build={Result.version} ==========");
        log.AppendLine($"frames={frames.Count} seconds={frames.Seconds:F3} steps={steps} cells={cells} food={food} allocations={source}");
        if (last != null && last != Baseline) AppendComparison(log, last, Result.Mismatch(last));
        AppendComparison(log, Baseline, Warning);
        log.Append("BENCHMARK COMPLETED");
        GameLogger.Log(log.ToString());
        string saveError = BenchmarkHistoryStore.Save(path, history);
        if (saveError != null)
        {
            GameLogger.LogError("BENCHMARK save failed: " + saveError);
            HistoryWarning = (HistoryWarning == null ? "" : HistoryWarning + " ") + "Не удалось сохранить историю замеров";
        }
        else
        {
            string lastError = BenchmarkHistoryStore.SaveLastSpeed(Application.persistentDataPath, Speed, automated, Application.isEditor);
            if (lastError != null) GameLogger.LogError("BENCHMARK last speed save failed: " + lastError);
        }
        if (HistoryWarning != null) GameLogger.LogWarning("BENCHMARK history warning: " + HistoryWarning);
    }

    private void AppendComparison(StringBuilder log, BenchmarkResult baseline, string warning)
    {
        log.AppendLine($"baseline={baseline?.version ?? "none"} {warning ?? "MATCH"}");
        for (int i = 0; i < Result.values.Length; i++)
        {
            double value = Result.values[i];
            log.Append(BenchmarkResult.Labels[i]).Append(" = ").Append(value < 0 ? "N/A" : value.ToString("F4"));
            if (warning == null && value >= 0 && baseline.values[i] >= 0 && Result.CanCompare(i, baseline))
            {
                double before = baseline.values[i];
                log.Append($" delta={value - before:+0.0000;-0.0000;0}");
                if (BenchmarkResult.Percent(before, value) is double percent) log.Append($" ({percent:+0.00;-0.00;0}%)");
            }
            log.AppendLine();
        }
    }
}
