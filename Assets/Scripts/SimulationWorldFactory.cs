using System.Collections.Generic;
using UnityEngine;

/// <summary>Creates simulation sprites, background, border lines and world roots.</summary>
public sealed class SimulationWorldFactory
{
    private const float SpriteCenter = 31.5f;
    private const float SpriteAlphaFalloff = 1.1f;
    private const float CellLightingOuterMul = 1.6f;

    private Rect worldRect;
    private Rect borderRect;
    private readonly Transform parent;
    private GameObject backgroundGo;
    private GameObject borders;
    private Sprite backgroundSprite;
    private Texture2D dotTex;
    private Texture2D backgroundTexture;

    public Sprite DotSprite { get; private set; }
    public Sprite CoreSprite { get; private set; }
    public Sprite[] FoodSprites { get; private set; }
    public Color[] FoodColors { get; private set; }
    public Dictionary<string, Sprite> CellSprites { get; } = new Dictionary<string, Sprite>();
    public Transform CellsRoot { get; private set; }
    public Transform FoodsRoot { get; private set; }

    public SimulationWorldFactory(Transform parent, Rect worldRect)
    {
        this.parent = parent;
        this.worldRect = worldRect;
        borderRect = worldRect;
        CreateDotSprite();
        CreateFoodSprites();
        CreateCellSprites();
        CoreSprite = CreateCoreSprite();
        CreateBackground(parent);
        CreateRoots(parent);
    }

    public void SetWorldRect(Rect rect) => SetWorldRect(rect, rect);

    public void SetWorldRect(Rect rect, Rect border)
    {
        if (rect == worldRect && border == borderRect) return;
        worldRect = rect;
        borderRect = border;
        // Destroy is deferred in EditMode, leaving the old border visible next to the new one
        if (backgroundGo != null) { if (Application.isPlaying) Object.Destroy(backgroundGo); else Object.DestroyImmediate(backgroundGo); }
        if (backgroundSprite != null) { if (Application.isPlaying) Object.Destroy(backgroundSprite); else Object.DestroyImmediate(backgroundSprite); }
        if (backgroundTexture != null) { if (Application.isPlaying) Object.Destroy(backgroundTexture); else Object.DestroyImmediate(backgroundTexture); }
        CreateBackground(parent);
    }

    public void Dispose()
    {
        foreach (var sprite in FoodSprites)
        {
            Object.Destroy(sprite.texture);
            Object.Destroy(sprite);
        }
        if (dotTex != null) Object.Destroy(dotTex);
        if (backgroundTexture != null) Object.Destroy(backgroundTexture);
        if (CoreSprite != null)
        {
            Object.Destroy(CoreSprite.texture);
            Object.Destroy(CoreSprite);
        }
    }

    private void CreateDotSprite()
    {
        // Base white sprite for tinting - simple circle with soft edge
        dotTex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        dotTex.filterMode = FilterMode.Bilinear;
        Color[] pixels = new Color[64 * 64];
        for (int y = 0; y < 64; y++)
        {
            for (int x = 0; x < 64; x++)
            {
                float dx = (x - SpriteCenter) / SpriteCenter;
                float dy = (y - SpriteCenter) / SpriteCenter;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Clamp01(1f - dist * SpriteAlphaFalloff);
                alpha = Mathf.SmoothStep(0f, 1f, alpha);
                pixels[y * 64 + x] = new Color(1f, 1f, 1f, alpha);
            }
        }
        dotTex.SetPixels(pixels);
        dotTex.Apply();
        DotSprite = Sprite.Create(dotTex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 64f);
    }

    private void CreateCellSprites()
    {
        CellSprites["player"] = CreateCellSprite(VisualTokens.PlayerMembrane, VisualTokens.PlayerCytoplasm, segmented: false);
        CellSprites["enemy"] = CreateCellSprite(VisualTokens.EnemyMembrane, VisualTokens.EnemyCytoplasm, segmented: true);
    }

    private static Sprite CreateCellSprite(Color membraneColor, Color cytoplasmColor, bool segmented)
    {
        int size = 96;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        Color[] pixels = new Color[size * size];
        float center = (size - 1) * 0.5f;
        float outer = size * 0.37f;
        float halo = size * 0.49f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                if (dist > halo)
                {
                    pixels[y * size + x] = Color.clear;
                    continue;
                }

                if (dist > outer)
                {
                    float t = (halo - dist) / (halo - outer);
                    Color glowColor = membraneColor;
                    glowColor.a = 0.24f * t * t;
                    pixels[y * size + x] = glowColor;
                    continue;
                }

                float edge = dist / outer;
                float light = Mathf.Clamp01(0.5f + (-dx * 0.55f + dy * 0.83f) / (outer * CellLightingOuterMul));
                Color c = Color.Lerp(cytoplasmColor * 0.55f, Color.Lerp(cytoplasmColor, Color.white, 0.20f), light);
                float rim = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.84f, 0.96f, edge));
                c = Color.Lerp(c, membraneColor * 0.68f, rim);
                float noise = Mathf.PerlinNoise(x * 0.16f, y * 0.16f);
                c *= 0.94f + noise * 0.12f;

                if (edge < 0.7f)
                {
                    float grain = Mathf.InverseLerp(0.67f, 0.82f, noise);
                    c = Color.Lerp(c, cytoplasmColor * 0.32f, grain * 0.8f);
                    float granule = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.62f, 0.83f,
                        Mathf.PerlinNoise(x * 0.29f + 19f, y * 0.29f + 37f)));
                    c = Color.Lerp(c, Color.white, granule * 0.38f);
                    float hx = dx / outer + 0.38f;
                    float hy = dy / outer - 0.4f;
                    float shine = Mathf.Clamp01(1f - hx * hx * 15f - hy * hy * 30f);
                    c = Color.Lerp(c, Color.white, shine * shine * 0.65f);
                }

                float ring = Mathf.Clamp01(1f - Mathf.Abs(edge - 0.8f) / 0.075f);
                if (segmented && ring > 0f)
                    ring *= Mathf.Clamp01(0.8f + 2f * Mathf.Cos(8f * Mathf.Atan2(dy, dx)));
                c = Color.Lerp(c, Color.white, ring * 0.72f);
                c = Color.Lerp(c, cytoplasmColor, Mathf.InverseLerp(0.95f, 1f, edge) * light);
                c.a = Mathf.Lerp(0.76f, 1f, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.48f, 0.8f, edge)));
                pixels[y * size + x] = c;
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private static Sprite CreateCoreSprite()
    {
        const int size = 96;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        var pixels = new Color[size * size];
        Vector2[] inclusions =
        {
            new Vector2(-0.28f, 0.18f), new Vector2(0.2f, -0.25f),
            new Vector2(0.32f, 0.16f), new Vector2(-0.06f, -0.35f)
        };
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            Vector2 p = new Vector2((x + 0.5f) / size * 2f - 1f, (y + 0.5f) / size * 2f - 1f);
            float angle = Mathf.Atan2(p.y, p.x);
            float radius = 0.79f + 0.08f * Mathf.Sin(angle * 3f + 0.7f)
                + 0.04f * Mathf.Cos(angle * 5f);
            float d = new Vector2(p.x * 0.95f, p.y * 1.08f).magnitude / radius;
            float alpha = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.55f, 1f, d));
            float light = Mathf.Clamp01(0.64f - p.x * 0.24f + p.y * 0.26f);
            float texture = Mathf.PerlinNoise(x * 0.12f + 12f, y * 0.12f);
            float value = Mathf.Lerp(0.29f, 0.86f, light) * (0.8f + texture * 0.25f);
            foreach (Vector2 inclusion in inclusions)
            {
                float distance = (p - inclusion).sqrMagnitude;
                value = Mathf.Max(value, 0.97f * Mathf.Exp(-distance * 95f));
            }
            pixels[y * size + x] = new Color(value, value, value, alpha * 0.93f);
        }
        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), Vector2.one * 0.5f, size);
    }

    private void CreateFoodSprites()
    {
        FoodSprites = new Sprite[Food.ShapeCount + 1];
        FoodColors = new Color[FoodSprites.Length];
        for (int i = 0; i < FoodSprites.Length; i++)
        {
            FoodSprites[i] = CreateFoodCellSprite(i);
            FoodColors[i] = Color.white;
        }
    }

    private static float FoodDistance(int shape, Vector2 p)
    {
        switch (shape)
        {
            case 1: return new Vector2(p.x * 0.83f, p.y * 1.22f).magnitude;
            case 2: return new Vector2(Mathf.Abs(p.x) - 0.31f, p.y).magnitude * 1.55f;
            case 3: return p.magnitude / (0.95f - 0.15f * Mathf.Sin(3f * Mathf.Atan2(p.y, p.x)));
            case 4:
                float angle = Mathf.Atan2(p.y, p.x);
                return p.magnitude / (0.95f + 0.12f * Mathf.Cos(5f * angle) + 0.09f * Mathf.Sin(3f * angle));
            case 5: return new Vector2(p.x, Mathf.Max(0f, Mathf.Abs(p.y) - 0.51f)).magnitude * 1.7f;
            case Food.ShapeCount: return (Mathf.Abs(p.x) + Mathf.Abs(p.y)) * 0.77f;
            default: return p.magnitude;
        }
    }

    private static Sprite CreateFoodCellSprite(int shape)
    {
        const int size = 64;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        var pixels = new Color[size * size];
        bool mutagen = shape == Food.ShapeCount;
        Color membrane = mutagen ? new Color(0.72f, 0.26f, 1f) : new Color(0.16f, 0.94f, 0.42f);
        Color center = new Color(0.84f, 1f, 0.54f);
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            Vector2 p = new Vector2(x - SpriteCenter, y - SpriteCenter) / (size * 0.32f);
            float d = FoodDistance(shape, p);
            float coverage = Mathf.Clamp01((1.04f - d) * 12f);
            float halo = Mathf.Clamp01(1f - p.magnitude / 1.54f);
            Color c = Color.Lerp(membrane, center, 1f - Mathf.SmoothStep(0f, 1f, d));
            if (mutagen)
            {
                float core = Mathf.InverseLerp(0.48f, 0.34f, p.magnitude);
                c = Color.Lerp(membrane, new Color(1f, 0.81f, 0.18f), core);
            }
            float rim = Mathf.Clamp01(1f - Mathf.Abs(d - 0.88f) * 12f);
            float glint = Mathf.Clamp01(1f - (p - new Vector2(-0.25f, 0.34f)).sqrMagnitude * 23f);
            c = Color.Lerp(c, Color.white, 0.34f * rim + 0.8f * glint);
            c.a = Mathf.Lerp(0.45f * halo, 1f - 0.23f * d + 0.19f * rim, coverage);
            pixels[y * size + x] = c;
        }
        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), Vector2.one * 0.5f, size);
    }

    private void CreateBackground(Transform parent)
    {
        int size = 1024;
        backgroundTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        backgroundTexture.filterMode = FilterMode.Bilinear;
        backgroundTexture.wrapMode = TextureWrapMode.Clamp;
        Color[] pixels = new Color[size * size];

        Color deep = VisualTokens.FieldDeep;
        Color lit = VisualTokens.FieldLit;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float cloud = Mathf.PerlinNoise(x * 0.004f, y * 0.004f) * 0.65f +
                    Mathf.PerlinNoise(x * 0.014f + 40f, y * 0.014f + 40f) * 0.35f;
                float u = 2f * x / (size - 1) - 1f;
                float v = 2f * y / (size - 1) - 1f;
                float light = Mathf.Clamp01(1f - 0.95f * (u * u + v * v) + 0.12f * (v - u));
                float zone = Mathf.SmoothStep(0f, 1f, 0.5f + u + (cloud - 0.5f) * 0.8f);
                Color water = Color.Lerp(new Color(0.16f, 0.13f, 0.29f), lit, zone);
                Color c = Color.Lerp(deep, water, cloud * 0.32f + light * 0.68f);

                // Warped contours fade in patches, keeping silhouettes softer than live cells.
                float warp = Mathf.PerlinNoise(u * 6f + 11f, v * 6f + 17f);
                float tissue = Mathf.PerlinNoise(21f + u * 9f + warp, 31f + v * 7f + cloud);
                float wall = Mathf.Clamp01(1f - Mathf.Abs(tissue - 0.5f) * 11f);
                float threads = Mathf.Clamp01(1f - Mathf.Abs(warp + 0.22f * tissue - 0.6f) * 23f);
                float relief = wall * wall * Mathf.Clamp01(2f * cloud - 0.65f) + threads * tissue;
                c += new Color(0.024f, 0.047f, 0.055f, 0f) * relief;
                c *= (0.91f + tissue * 0.18f) * (0.65f + 0.35f * light);
                c.a = 1f;
                pixels[y * size + x] = c;
            }
        }
        backgroundTexture.SetPixels(pixels);
        backgroundTexture.Apply();
        float pixelsPerUnit = size / Mathf.Max(72f, worldRect.width, worldRect.height);
        backgroundSprite = Sprite.Create(backgroundTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);

        GameObject bgGo = new GameObject("Background");
        backgroundGo = bgGo;
        bgGo.transform.SetParent(parent, false);
        bgGo.transform.position = new Vector3(0, 0, 10f);
        SpriteRenderer bgRenderer = bgGo.AddComponent<SpriteRenderer>();
        bgRenderer.sprite = backgroundSprite;
        bgRenderer.sortingOrder = -100;

        borders = new GameObject("Borders");
        borders.transform.SetParent(bgGo.transform, false);
        CreateBorderLines(borders.transform);
    }

    public void SetBordersVisible(bool visible)
    {
        if (borders.activeSelf != visible) borders.SetActive(visible);
    }

    private void CreateBorderLines(Transform parent)
    {
        Texture2D lineTex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[16];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
        lineTex.SetPixels(pixels);
        lineTex.Apply();
        Sprite line = Sprite.Create(lineTex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);

        // Borders mark the playable rect (where physics walls hold bacteria), not the full bounds
        float cx = borderRect.center.x;
        float cy = borderRect.center.y;
        float w = borderRect.width;
        float h = borderRect.height;
        Color glow = new Color(VisualTokens.Accent.r, VisualTokens.Accent.g, VisualTokens.Accent.b, 0.12f);
        Color core = new Color(VisualTokens.Accent.r, VisualTokens.Accent.g, VisualTokens.Accent.b, 0.42f);

        AddBorderLine(parent, line, new Vector2(cx, borderRect.yMin), new Vector2(w, 0.14f), glow, -60);
        AddBorderLine(parent, line, new Vector2(cx, borderRect.yMax), new Vector2(w, 0.14f), glow, -60);
        AddBorderLine(parent, line, new Vector2(borderRect.xMin, cy), new Vector2(0.14f, h), glow, -60);
        AddBorderLine(parent, line, new Vector2(borderRect.xMax, cy), new Vector2(0.14f, h), glow, -60);

        AddBorderLine(parent, line, new Vector2(cx, borderRect.yMin), new Vector2(w, 0.028f), core, -55);
        AddBorderLine(parent, line, new Vector2(cx, borderRect.yMax), new Vector2(w, 0.028f), core, -55);
        AddBorderLine(parent, line, new Vector2(borderRect.xMin, cy), new Vector2(0.028f, h), core, -55);
        AddBorderLine(parent, line, new Vector2(borderRect.xMax, cy), new Vector2(0.028f, h), core, -55);
    }

    private static void AddBorderLine(Transform parent, Sprite sprite, Vector2 pos, Vector2 size, Color color, int order)
    {
        GameObject go = new GameObject("Border");
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(pos.x, pos.y, 9f);
        go.transform.localScale = new Vector3(size.x, size.y, 1f);
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = order;
    }

    private void CreateRoots(Transform parent)
    {
        GameObject cellsGo = new GameObject("CellsRoot");
        cellsGo.transform.SetParent(parent, false);
        CellsRoot = cellsGo.transform;

        GameObject foodsGo = new GameObject("FoodsRoot");
        foodsGo.transform.SetParent(parent, false);
        FoodsRoot = foodsGo.transform;
    }
}
