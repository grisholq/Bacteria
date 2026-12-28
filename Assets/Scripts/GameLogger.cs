using System;
using System.IO;
using System.Text;
using UnityEngine;

public static class GameLogger
{
    private static StreamWriter writer;
    private static double nextFlush;

    public static void Initialize()
    {
        if (writer != null) return;
        string logsDir = Path.Combine(Application.persistentDataPath, "Logs");
        Directory.CreateDirectory(logsDir);
        string logPath = Path.Combine(logsDir, $"game_{DateTime.Now:yyyyMMdd_HHmmss}.log");
        writer = new StreamWriter(logPath, true, Encoding.UTF8, 16 * 1024);
        nextFlush = Time.realtimeSinceStartupAsDouble + 1d;
        Log("=== Game session started ===");
        Log($"Unity version: {Application.unityVersion}");
        Log($"Platform: {Application.platform}");
        Log($"Persistent data path: {Application.persistentDataPath}");
    }

    public static void FlushIfDue(double now)
    {
        if (writer == null || now < nextFlush) return;
        writer.Flush();
        nextFlush = now + 1d;
    }

    private static string WriteLine(string message)
    {
        if (writer == null) Initialize();
        string line = $"[{DateTime.Now:HH:mm:ss.fff}] {message}";
        writer.WriteLine(line);
        return line;
    }

    public static void Log(string message)
    {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        WriteLine(message);
#else
        Debug.Log(WriteLine(message));
#endif
    }

    public static void LogWarning(string message) => Debug.LogWarning(WriteLine(message));
    public static void LogError(string message) => Debug.LogError(WriteLine(message));

    public static void LogFormat(string format, params object[] args)
    {
        Log(string.Format(format, args));
    }

    public static void LogBattle(Bacterium a, Bacterium b, float dmgA, float dmgB)
    {
        LogFormat("BATTLE: Team{0} vs Team{1} | Dmg: {2:F1}/{3:F1} | Energy: {4:F1}/{5:F1} -> {6:F1}/{7:F1}",
            a.teamId, b.teamId, dmgA, dmgB,
            a.energy + dmgA, b.energy + dmgB, a.energy, b.energy);
    }

    public static void LogDecision(Bacterium cell, string decision, string reason = "")
    {
        LogFormat("DECISION: Team{0} ID{1} -> {2} ({3}) | Energy: {4:F1} | Pos: {5}",
            cell.teamId, cell.lifeId, decision, reason, cell.energy, cell.pos);
    }

    public static void LogDivision(Bacterium parent, Bacterium child)
    {
        LogFormat("DIVISION: Team{0} ParentID{1} -> ChildID{2} | Energy: {3:F1}/{4:F1}",
            parent.teamId, parent.lifeId, child.lifeId, parent.energy, child.energy);
    }

    public static void LogDeath(Bacterium cell, string cause)
    {
        LogFormat("DEATH: Team{0} ID{1} | Cause: {2} | Age: {3:F1}s | Pos: {4}",
            cell.teamId, cell.lifeId, cause, cell.age, cell.pos);
    }

    public static void LogSpawn(string type, Vector2 pos, int teamId = -1)
    {
        string team = teamId >= 0 ? $"Team{teamId}" : "Neutral";
        LogFormat("SPAWN: {0} ({1}) at {2}", type, team, pos);
    }

    public static void Shutdown()
    {
        if (writer != null)
        {
            Log("=== Game session ended ===");
            writer.Close();
            writer = null;
        }
    }
}