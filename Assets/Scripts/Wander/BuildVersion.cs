/// <summary>Pure version bump logic (no Unity deps) so EditMode tests can cover it.</summary>
public static class BuildVersion
{
    /// <summary>Next build version: patch +1 (e.g. "0.1.0" -> "0.1.1"). Missing/invalid parts count as 0.</summary>
    public static string NextVersion(string current)
    {
        int[] parts = { 0, 0, 0 };
        string[] split = (current ?? "").Split('.');
        for (int i = 0; i < parts.Length && i < split.Length; i++)
            int.TryParse(split[i].Trim(), out parts[i]);
        return $"{parts[0]}.{parts[1]}.{parts[2] + 1}";
    }
}
