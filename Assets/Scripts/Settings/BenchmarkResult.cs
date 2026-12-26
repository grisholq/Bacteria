using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public sealed class BenchmarkHistory : ISerializationCallbackReceiver
{
    public List<BenchmarkResult> entries = new List<BenchmarkResult>();
    public BenchmarkResult Latest => entries.Count == 0 ? null : entries[0];

    [SerializeField] private BenchmarkResult latest;
    [SerializeField] private BenchmarkResult previous;

    public void OnBeforeSerialize() { }

    public void OnAfterDeserialize()
    {
        entries ??= new List<BenchmarkResult>();
        if (entries.Count == 0)
        {
            if (previous?.Valid == true) Push(previous);
            if (latest?.Valid == true) Push(latest);
        }
        latest = previous = null;
    }

    public BenchmarkResult Push(BenchmarkResult result)
    {
        var baseline = Latest;
        if (result?.Valid != true) return baseline;
        result.Compare(entries);
        entries.Insert(0, result);
        if (entries.Count > 10) entries.RemoveRange(10, entries.Count - 10);
        return baseline;
    }
}

[Serializable]
public sealed class BenchmarkResult
{
    public static readonly string[] Labels = {
        "Средний FPS", "Минимальный FPS", "Максимальный FPS", "1% Low", "0,1% Low",
        "Кадр, мс", "Клетки, мс/шаг", "Еда, мс/шаг", "Визуализация, мс/кадр",
        "Выделено памяти, МиБ", "Сборки мусора"
    };
    public string version;
    public string conditions;
    public string allocationSource;
    public bool CanCompare(int metric, BenchmarkResult other) => metric != 9 || allocationSource == other.allocationSource;
    public string[] checkpoints = new string[BenchmarkProfile.Finish / 500 + 1];
    public double[] values;
    public long utcTicks;
    public string previousVersion, warning;
    public double[] before, mean;
    public int[] counts;

    // Snapshot both bases before eviction so older rows keep their original percentages.
    public void Compare(List<BenchmarkResult> history)
    {
        var last = history.Count > 0 ? history[0] : null;
        previousVersion = last?.version;
        warning = last == null ? "Первый замер" : Mismatch(last);
        before = new double[Labels.Length];
        Array.Fill(before, -1d);
        mean = new double[Labels.Length];
        counts = new int[Labels.Length];
        for (int j = 0; j < Math.Min(5, history.Count); j++)
        {
            var other = history[j];
            if (Mismatch(other) != null) continue;
            for (int i = 0; i < Labels.Length; i++)
            {
                if (!CanCompare(i, other) || other.values[i] < 0) continue;
                if (j == 0) before[i] = other.values[i];
                mean[i] += other.values[i];
                counts[i]++;
            }
        }
        for (int i = 0; i < Labels.Length; i++)
            if (counts[i] > 0) mean[i] /= counts[i];
    }

    public double? Change(int metric, bool average) =>
        Percent((average ? mean : before)[metric], values[metric]);
    public bool Valid => !string.IsNullOrEmpty(version) && !string.IsNullOrEmpty(conditions)
        && checkpoints?.Length == BenchmarkProfile.Finish / 500 + 1 && Array.TrueForAll(checkpoints, s => !string.IsNullOrEmpty(s))
        && values?.Length == Labels.Length && values[0] > 0 && Array.TrueForAll(values, v => !double.IsInfinity(v) && !double.IsNaN(v));

    public string Mismatch(BenchmarkResult other)
    {
        if (conditions != other.conditions) return "Разные условия теста";
        for (int i = 0; i < checkpoints.Length; i++)
            if (checkpoints[i] != other.checkpoints[i]) return $"Мир отличается на шаге {i * 500}";
        return null;
    }

    public static double? Percent(double before, double now) => before > 0 && now >= 0
        ? (now - before) * 100 / before : (double?)null;
}
