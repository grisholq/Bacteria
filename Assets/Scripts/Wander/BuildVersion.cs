/// <summary>Pure version bump logic (no Unity deps) so EditMode tests can cover it.</summary>
public static class BuildVersion
{
    // 0.1.X.Y: X in 1..10, Y in 1..20; carry left on overflow.
    private static readonly int[] Min = { 0, 1, 1, 1 };
    private static readonly int[] Max = { 10, 10, 10, 20 };

    public static string NextVersion(string current)
    {
        int[] parts = { 0, 1, 1, 0 };
        string[] split = (current ?? "").Split('.');
        for (int i = 0; i < parts.Length && i < split.Length; i++)
            int.TryParse(split[i].Trim(), out parts[i]);
        for (int i = 1; i < parts.Length - 1; i++)
            if (parts[i] < Min[i]) parts[i] = Min[i];

        for (int i = parts.Length - 1; i >= 0; i--)
        {
            parts[i]++;
            if (parts[i] <= Max[i]) break;
            parts[i] = Min[i];
        }
        return string.Join(".", parts);
    }
}
