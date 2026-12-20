using UnityEngine;

/// <summary>Runtime 9-slice sprites for uGUI panels, buttons and outlines.</summary>
public static class UISprites
{
    const int Size = 256;
    const float AntiAlias = 0.5f;
    const float BackdropGlowScale = 1.6f;
    const float CellRingEnd = 1.05f;
    const float CellNucleusScale = 2.4f;

    public static Sprite Rounded(float radius) => Create(radius, 0f);

    public static Sprite RoundedBorder(float radius, float thickness) => Create(radius, thickness);

    public static Sprite Backdrop()
    {
        const int size = 512;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] pixels = new Color[size * size];

        float[,] cells = {
            { 0.14f, 0.26f, 0.075f }, { 0.82f, 0.20f, 0.065f }, { 0.38f, 0.70f, 0.085f },
            { 0.90f, 0.74f, 0.070f }, { 0.18f, 0.88f, 0.060f }, { 0.62f, 0.44f, 0.095f }
        };
        Color ink = VisualTokens.UiInkSoft;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float u = x / (float)(size - 1);
                float v = y / (float)(size - 1);
                float dx = u - 0.5f;
                float dy = v - 0.55f;
                float glow = Mathf.Clamp01(1f - Mathf.Sqrt(dx * dx + dy * dy) * BackdropGlowScale);
                float noise = Mathf.PerlinNoise(u * 7f, v * 7f) * 0.5f + Mathf.PerlinNoise(u * 23f, v * 23f) * 0.5f;

                Color c = Color.Lerp(VisualTokens.UiPaperEdge, VisualTokens.UiPaper, glow);
                c += new Color(noise * 0.012f, noise * 0.014f, noise * 0.014f, 0f);

                float gx = Mathf.Abs(Mathf.Repeat(u * 16f, 1f) - 0.5f) * 2f;
                float gy = Mathf.Abs(Mathf.Repeat(v * 16f, 1f) - 0.5f) * 2f;
                float grid = Mathf.SmoothStep(0.975f, 1f, Mathf.Max(gx, gy)) * 0.018f;
                c -= ink * grid;

                for (int i = 0; i < cells.GetLength(0); i++)
                {
                    float sx = u - cells[i, 0];
                    float sy = v - cells[i, 1];
                    float d = Mathf.Sqrt(sx * sx + sy * sy) / cells[i, 2];
                    float ring = Mathf.SmoothStep(0.86f, 0.94f, d) * (1f - Mathf.SmoothStep(0.97f, CellRingEnd, d)) * 0.055f;
                    float nucleus = Mathf.Clamp01(1f - d * CellNucleusScale) * 0.030f;
                    c -= ink * (ring + nucleus);
                }

                pixels[y * size + x] = c;
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
    }

    static Sprite Create(float radius, float thickness)
    {
        Texture2D tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color[] pixels = new Color[Size * Size];
        float r = Mathf.Clamp(radius, 1f, Size * 0.5f);
        float t = thickness > 0f ? Mathf.Clamp(thickness, 1f, r) : 0f;

        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                float dx = Mathf.Max(Mathf.Max(r - x, 0f), x - (Size - 1f - r));
                float dy = Mathf.Max(Mathf.Max(r - y, 0f), y - (Size - 1f - r));
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = t > 0f
                    ? Mathf.Clamp01((t * 0.5f + AntiAlias - Mathf.Abs(dist - r)) / (2f * AntiAlias))
                    : Mathf.Clamp01((r + AntiAlias - dist) / (2f * AntiAlias));
                pixels[y * Size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), Size, 0,
            SpriteMeshType.FullRect, new Vector4(r, r, r, r));
    }
}
