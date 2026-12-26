using System;
using System.IO;
using UnityEngine;

// File access for per-speed benchmark histories. Load never writes:
// a corrupt file stays untouched until PreserveCorrupt copies it aside.
public static class BenchmarkHistoryStore
{
    [Serializable]
    private sealed class LastSpeed { public int speed; }

    public static BenchmarkHistory Load(string path, out string error)
    {
        error = null;
        if (!File.Exists(path)) return new BenchmarkHistory();
        try
        {
            var history = JsonUtility.FromJson<BenchmarkHistory>(File.ReadAllText(path));
            if (history == null || (history.entries.Count > 0 && history.Latest?.Valid != true))
            {
                error = "Файл истории повреждён";
                return new BenchmarkHistory();
            }
            return history;
        }
        catch (Exception e)
        {
            error = "Файл истории повреждён: " + e.Message;
            return new BenchmarkHistory();
        }
    }

    public static bool PreserveCorrupt(string path)
    {
        try
        {
            if (!File.Exists(path)) return false;
            string dest = path + ".bak";
            for (int n = 1; File.Exists(dest); n++) dest = path + ".bak" + n;
            File.Copy(path, dest);
            return true;
        }
        catch { return false; }
    }

    public static string Save(string path, BenchmarkHistory history)
    {
        try
        {
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(path + ".tmp", JsonUtility.ToJson(history, true));
            if (File.Exists(path)) File.Replace(path + ".tmp", path, null);
            else File.Move(path + ".tmp", path);
            return null;
        }
        catch (Exception e) { return e.Message; }
    }

    public static string SaveLastSpeed(string dir, int speed, bool automated, bool editor) =>
        SaveJson(Path.Combine(dir, BenchmarkProfile.LastSpeedFile(automated, editor)),
            JsonUtility.ToJson(new LastSpeed { speed = speed }));

    public static int LastSpeedOrDefault(string dir, bool automated, bool editor)
    {
        try
        {
            string path = Path.Combine(dir, BenchmarkProfile.LastSpeedFile(automated, editor));
            if (!File.Exists(path)) return 1;
            var saved = JsonUtility.FromJson<LastSpeed>(File.ReadAllText(path));
            return saved != null && saved.speed >= 1 && saved.speed <= 3 ? saved.speed : 1;
        }
        catch { return 1; }
    }

    private static string SaveJson(string path, string json)
    {
        try
        {
            string dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            File.WriteAllText(path + ".tmp", json);
            if (File.Exists(path)) File.Replace(path + ".tmp", path, null);
            else File.Move(path + ".tmp", path);
            return null;
        }
        catch (Exception e) { return e.Message; }
    }
}
