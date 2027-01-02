using UnityEngine;

/// <summary>Runtime 9-slice sprites for uGUI panels, buttons and outlines.</summary>
public static class UISprites
{
    const int Size = 256;
    const float AntiAlias = 0.5f;

    public static Sprite Rounded(float radius) => Create(radius, 0f);

    public static Sprite RoundedBorder(float radius, float thickness) => Create(radius, thickness);

    private static readonly System.Collections.Generic.Dictionary<string, Sprite> icons = new System.Collections.Generic.Dictionary<string, Sprite>();

    // 0 = pause, 1–2 = slow motion, 3–5 = one to three play triangles.
    public static Sprite Playback(int index)
    {
        string key = "Playback" + index;
        if (icons.TryGetValue(key, out var cached) && cached != null) return cached;
        const int width = 144, height = 96;
        var tex = new Texture2D(width, height, TextureFormat.RGBA32, true);
        var pixels = new Color32[width * height];
        int bars = index == 0 ? 2 : Mathf.Max(0, 3 - index);
        int arrows = index == 0 ? 0 : Mathf.Max(1, index - 2);
        float pitch = arrows == 3 ? 11 : 14;
        for (int i = 0; i < pixels.Length; i++)
        {
            float x = (i % width + 0.5f) / 4 - 18;
            float y = Mathf.Abs((i / width + 0.5f) / 4 - 12);
            bool ink = false;
            if (index == 0) ink = Mathf.Abs(Mathf.Abs(x) - 4) < 2 && y < 8;
            else
            {
                x += (bars * 5 + arrows * pitch - 2) / 2;
                for (int b = 0; b < bars; b++)
                    ink |= x >= b * 5 && x < b * 5 + 2.5f && y < 6;
                x -= bars * 5;
                ink |= x >= 0 && x < arrows * pitch && x % pitch < (pitch - 2) * (1 - y / 8);
            }
            pixels[i] = new Color32(255, 255, 255, ink ? (byte)255 : (byte)0);
        }
        tex.SetPixels32(pixels);
        tex.Apply(true, true);
        return icons[key] = Sprite.Create(tex, new Rect(0, 0, width, height), Vector2.one * 0.5f);
    }

    public static Sprite Stat(string label)
    {
        if (icons.TryGetValue(label, out var cached) && cached != null) return cached;
        const int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        var pixels = new Color32[size * size];
        for (int i = 0; i < pixels.Length; i++)
        {
            Vector2 p = new Vector2(i % size - 31.5f, i / size - 31.5f);
            float distance = 64f;
            void Ring(float x, float y, float radius)
            {
                distance = Mathf.Min(distance, Mathf.Abs((p - new Vector2(x, y)).magnitude - radius));
            }
            void Line(float x, float y, float u, float v)
            {
                var start = new Vector2(x, y);
                var direction = new Vector2(u, v) - start;
                float t = Mathf.Clamp01(Vector2.Dot(p - start, direction) / direction.sqrMagnitude);
                distance = Mathf.Min(distance, (p - start - t * direction).magnitude);
            }
            switch (label)
            {
                case "Производительность":
                    if (p.y >= -12) Ring(0, -7, 23);
                    Line(-22, -12, 22, -12);
                    Line(-16, -6, -21, -6); Line(16, -6, 21, -6);
                    Line(-11, 4, -15, 8); Line(0, 9, 0, 14);
                    Ring(0, -6, 3); Line(2, -4, 13, 7);
                    break;
                case "Скорость":
                    Line(-20, 16, -4, 0); Line(-4, 0, -20, -16);
                    Line(1, 16, 17, 0); Line(17, 0, 1, -16);
                    break;
                case "Атака":
                    Line(-18, -18, 17, 17); Line(-18, 1, -1, -18);
                    Line(17, 17, 5, 16); Line(17, 17, 16, 5);
                    break;
                case "Защита":
                    Line(0, 21, -17, 14); Line(0, 21, 17, 14);
                    Line(-17, 14, -14, -9); Line(17, 14, 14, -9);
                    Line(-14, -9, 0, -21); Line(14, -9, 0, -21);
                    break;
                case "Обзор":
                case "Радиус поиска":
                    Ring(-4, 4, 17); Ring(-4, 4, 3); Line(8, -8, 23, -23);
                    break;
                case "Шанс размножения":
                    Ring(-13, 7, 12); Ring(13, -7, 12); Ring(-13, 7, 2); Ring(13, -7, 2);
                    break;
                case "Мутации от (%)":
                case "Мутации до (%)":
                    Line(-21, 10, -15, 10); Ring(-8, 10, 6); Line(-1, 10, 21, 10);
                    Line(-21, -10, 1, -10); Ring(8, -10, 6); Line(15, -10, 21, -10);
                    break;
                case "Клетки игрока":
                case "Клетки врага":
                    Ring(0, 0, 21); Ring(0, 0, 7); Ring(-10, 9, 1);
                    break;
                case "Еда в секунду":
                    Ring(-12, -10, 9); Ring(13, -6, 7); Ring(0, 14, 8);
                    break;
                default:
                    Line(7, 24, -16, -3); Line(-16, -3, 0, -3); Line(0, -3, -7, -24);
                    Line(-7, -24, 16, 3); Line(16, 3, 0, 3); Line(0, 3, 7, 24);
                    break;
            }
            pixels[i] = new Color(1, 1, 1, Mathf.Clamp01(2.5f - distance));
        }
        tex.SetPixels32(pixels);
        tex.Apply(true, true);
        return icons[label] = Sprite.Create(tex, new Rect(0, 0, size, size), Vector2.one * 0.5f);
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
