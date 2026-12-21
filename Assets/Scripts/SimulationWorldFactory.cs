using System.Collections.Generic;
using UnityEngine;

/// <summary>Creates simulation sprites, background, border lines and world roots.</summary>
public sealed class SimulationWorldFactory
{
    private const float SpriteCenter = 31.5f;
    private const float SpriteAlphaFalloff = 1.1f;
    private const float CellLightingOuterMul = 1.6f;

    private readonly Rect worldRect;
    private Texture2D dotTex;
    private Texture2D backgroundTexture;

    public Sprite DotSprite { get; private set; }
    public Sprite[] FoodSprites { get; private set; }
    public Color[] FoodColors { get; private set; }
    public Dictionary<string, Sprite> CellSprites { get; } = new Dictionary<string, Sprite>();
    public Transform CellsRoot { get; private set; }
    public Transform FoodsRoot { get; private set; }

    public SimulationWorldFactory(Transform parent, Rect worldRect)
    {
        this.worldRect = worldRect;
        CreateDotSprite();
        CreateFoodSprites();
        CreateCellSprites();
        CreateBackground(parent);
        CreateRoots(parent);
    }

    public void Dispose()
    {
        if (dotTex != null) Object.Destroy(dotTex);
        if (backgroundTexture != null) Object.Destroy(backgroundTexture);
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
        CellSprites["player"] = CreateCellSprite(VisualTokens.PlayerMembrane, VisualTokens.PlayerCytoplasm);
        CellSprites["enemy"] = CreateCellSprite(VisualTokens.EnemyMembrane, VisualTokens.EnemyCytoplasm);
    }

    private static Sprite CreateCellSprite(Color membraneColor, Color cytoplasmColor)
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
                    glowColor.a = 0f;
                    pixels[y * size + x] = glowColor;
                    continue;
                }

                float edge = dist / outer;
                float light = Mathf.Clamp01(0.5f + (-dx * 0.55f + dy * 0.83f) / (outer * CellLightingOuterMul));
                Color c = Color.Lerp(cytoplasmColor * 0.55f, Color.Lerp(cytoplasmColor, Color.white, 0.20f), light);
                c = Color.Lerp(c, membraneColor * 0.80f, Mathf.SmoothStep(0.78f, 0.96f, edge));

                float innerRing = Mathf.SmoothStep(0.58f, 0.74f, edge) * (1f - Mathf.SmoothStep(0.74f, 0.86f, edge));
                c = Color.Lerp(c, Color.Lerp(membraneColor, Color.white, 0.35f), innerRing * 0.25f);

                float nucleus = 1f - Mathf.SmoothStep(0f, 0.34f, edge);
                c = Color.Lerp(c, cytoplasmColor * 0.45f, nucleus * 0.55f);

                float hx = dx + outer * 0.35f;
                float hy = dy - outer * 0.35f;
                float spec = Mathf.Clamp01(1f - Mathf.Sqrt(hx * hx + hy * hy) / (outer * 0.28f));
                c = Color.Lerp(c, Color.white, spec * 0.22f);

                float noise = Mathf.PerlinNoise(x * 0.18f, y * 0.18f);
                c *= 0.92f + noise * 0.16f;
                c.a = 1f;
                pixels[y * size + x] = c;
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private void CreateFoodSprites()
    {
        FoodSprites = new Sprite[3];
        FoodColors = new Color[3];

        Color[] membranes = { VisualTokens.FoodGreen, VisualTokens.FoodMint, VisualTokens.FoodLime };

        for (int i = 0; i < FoodSprites.Length; i++)
        {
            FoodSprites[i] = CreateFoodCellSprite(membranes[i], Color.Lerp(membranes[i], Color.white, 0.60f));
            FoodColors[i] = Color.white;
        }
    }

    private static Sprite CreateFoodCellSprite(Color membraneColor, Color innerColor)
    {
        int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        Color[] pixels = new Color[size * size];
        float center = (size - 1) * 0.5f;
        float outer = size * 0.30f;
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
                    Color glow = membraneColor;
                    glow.a = 0f;
                    pixels[y * size + x] = glow;
                    continue;
                }

                float edge = dist / outer;
                Color c = Color.Lerp(innerColor, membraneColor, Mathf.SmoothStep(0.55f, 1f, edge));
                float core = 1f - Mathf.SmoothStep(0f, 0.55f, edge);
                c = Color.Lerp(c, Color.white, core * 0.45f);

                float vertical = Mathf.Clamp01(1f - Mathf.Abs(dx) / (outer * 0.10f)) *
                    Mathf.Clamp01(1f - Mathf.Abs(dy) / (outer * 0.70f));
                float horizontal = Mathf.Clamp01(1f - Mathf.Abs(dy) / (outer * 0.10f)) *
                    Mathf.Clamp01(1f - Mathf.Abs(dx) / (outer * 0.70f));
                c = Color.Lerp(c, Color.white, Mathf.Max(vertical, horizontal) * 0.35f);
                c.a = 1f;
                pixels[y * size + x] = c;
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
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
                Color c = Color.Lerp(deep, lit, cloud);

                float gx = Mathf.Abs(Mathf.Repeat(x / 64f, 1f) - 0.5f) * 2f;
                float gy = Mathf.Abs(Mathf.Repeat(y / 64f, 1f) - 0.5f) * 2f;
                float grid = Mathf.SmoothStep(0.965f, 1f, Mathf.Max(gx, gy)) * 0.045f;
                c += new Color(grid * 0.5f, grid * 0.9f, grid * 0.8f, 0f);

                float speck = Mathf.PerlinNoise(x * 0.09f + 700f, y * 0.09f + 700f);
                if (speck > 0.94f)
                {
                    float a = (speck - 0.94f) * 0.45f;
                    c += new Color(a * 0.35f, a * 0.55f, a * 0.50f, 0f);
                }

                float u = x / (float)(size - 1);
                float v = y / (float)(size - 1);
                float vignette = Mathf.SmoothStep(0.28f, 0.72f,
                    Mathf.Sqrt((u - 0.5f) * (u - 0.5f) + (v - 0.5f) * (v - 0.5f)));
                c *= 1f - vignette * 0.22f;

                pixels[y * size + x] = c;
            }
        }
        backgroundTexture.SetPixels(pixels);
        backgroundTexture.Apply();
        float pixelsPerUnit = size / Mathf.Max(worldRect.width, worldRect.height);
        Sprite backgroundSprite = Sprite.Create(backgroundTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);

        GameObject bgGo = new GameObject("Background");
        bgGo.transform.SetParent(parent, false);
        bgGo.transform.position = new Vector3(0, 0, 10f);
        SpriteRenderer bgRenderer = bgGo.AddComponent<SpriteRenderer>();
        bgRenderer.sprite = backgroundSprite;
        bgRenderer.sortingOrder = -100;

        CreateBorderLines(bgGo.transform);
    }

    private void CreateBorderLines(Transform parent)
    {
        Texture2D lineTex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[16];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
        lineTex.SetPixels(pixels);
        lineTex.Apply();
        Sprite line = Sprite.Create(lineTex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);

        float cx = worldRect.center.x;
        float cy = worldRect.center.y;
        float w = worldRect.width;
        float h = worldRect.height;
        Color glow = new Color(VisualTokens.Accent.r, VisualTokens.Accent.g, VisualTokens.Accent.b, 0.12f);
        Color core = new Color(VisualTokens.Accent.r, VisualTokens.Accent.g, VisualTokens.Accent.b, 0.42f);

        AddBorderLine(parent, line, new Vector2(cx, worldRect.yMin), new Vector2(w, 0.14f), glow, -60);
        AddBorderLine(parent, line, new Vector2(cx, worldRect.yMax), new Vector2(w, 0.14f), glow, -60);
        AddBorderLine(parent, line, new Vector2(worldRect.xMin, cy), new Vector2(0.14f, h), glow, -60);
        AddBorderLine(parent, line, new Vector2(worldRect.xMax, cy), new Vector2(0.14f, h), glow, -60);

        AddBorderLine(parent, line, new Vector2(cx, worldRect.yMin), new Vector2(w, 0.028f), core, -55);
        AddBorderLine(parent, line, new Vector2(cx, worldRect.yMax), new Vector2(w, 0.028f), core, -55);
        AddBorderLine(parent, line, new Vector2(worldRect.xMin, cy), new Vector2(0.028f, h), core, -55);
        AddBorderLine(parent, line, new Vector2(worldRect.xMax, cy), new Vector2(0.028f, h), core, -55);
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
