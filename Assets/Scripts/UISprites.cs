using UnityEngine;

/// <summary>Runtime 9-slice sprites for uGUI panels, buttons and outlines.</summary>
public static class UISprites
{
    const int Size = 256;
    const float AntiAlias = 0.5f;

    public static Sprite Rounded(float radius) => Create(radius, 0f);

    public static Sprite RoundedBorder(float radius, float thickness) => Create(radius, thickness);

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
