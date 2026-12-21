using System.Collections.Generic;
using UnityEngine;

/// <summary>Decorative layers only. No simulation RNG or physics objects.</summary>
public sealed class LivingBackground : System.IDisposable
{
    private readonly Transform distant, plankton, nutrients;
    private readonly Sprite[] sprites = new Sprite[4];
    private readonly SpriteRenderer[] particles = new SpriteRenderer[240];
    private readonly Vector2[] origins = new Vector2[240];
    private const int Grid = 33; // Centers from -64 to 64 at four-unit intervals.
    private readonly List<int> litBins = new List<int>();
    private readonly SpriteRenderer[] lights = new SpriteRenderer[Grid * Grid];
    private readonly Vector2[] centers = new Vector2[Grid * Grid];
    private readonly int[] counts = new int[Grid * Grid];
    private float nextScan;
    private float lastTime;

    private enum Shape { Haze, Rod, Strand, Dust }

    public LivingBackground(Transform parent)
    {
        distant = Layer(parent, "Distant");
        plankton = Layer(parent, "Plankton");
        nutrients = Layer(parent, "Nutrients");
        for (int i = 0; i < sprites.Length; i++)
            sprites[i] = Paint((Shape)i);

        var random = new System.Random(3819);
        float Range(float min, float max) => Mathf.Lerp(min, max, (float)random.NextDouble());
        for (int i = 0; i < particles.Length; i++)
        {
            Shape shape = i < 12 ? Shape.Haze : i < 58 ? Shape.Rod : i < 90 ? Shape.Strand : Shape.Dust;
            bool far = i < 90;
            var r = Add(far ? distant : plankton, shape, far ? -94 : -85);
            origins[i] = new Vector2(Range(-36, 36), Range(-28, 28));
            float size = shape == Shape.Haze ? Range(9, 20) : shape == Shape.Strand ? Range(2, 5)
                : shape == Shape.Rod ? Range(0.9f, 2.6f) : Range(0.14f, 0.48f);
            r.transform.localScale = new Vector3(size, size, 1);
            r.transform.localRotation = Quaternion.Euler(0, 0, Range(0, 360));
            r.color = Color.Lerp(new Color(0.13f, 0.9f, 0.89f), new Color(0.52f, 0.48f, 1f), Range(0, 1));
            particles[i] = r;
        }
    }

    private static Transform Layer(Transform parent, string name)
    {
        var layer = new GameObject(name).transform;
        layer.SetParent(parent, false);
        layer.localPosition = new Vector3(0, 0, 8);
        return layer;
    }

    private SpriteRenderer Add(Transform parent, Shape shape, int order)
    {
        var r = new GameObject(shape.ToString()).AddComponent<SpriteRenderer>();
        r.transform.SetParent(parent, false);
        r.sprite = sprites[(int)shape];
        r.sortingOrder = order;
        return r;
    }

    private static Sprite Paint(Shape shape)
    {
        const int size = 96;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, true);
        tex.wrapMode = TextureWrapMode.Clamp;
        var pixels = new Color32[size * size];
        for (int i = 0; i < pixels.Length; i++)
        {
            float x = (i % size + 0.5f) * 2f / size - 1;
            float y = (i / size + 0.5f) * 2f / size - 1;
            float d = x * x + y * y;
            float a = Mathf.Max(0, 1 - d);
            a *= a * a;
            if (shape == Shape.Rod)
            {
                float u = Mathf.Max(0, Mathf.Abs(x) - 0.42f);
                float v = y + 0.18f * Mathf.Cos(x * 3f);
                float radius = Mathf.Sqrt(u * u + v * v);
                a = 0.44f * Mathf.Exp(-12 * radius * radius)
                    + 0.56f * Mathf.Exp(-85 * (radius - 0.22f) * (radius - 0.22f));
            }
            else if (shape == Shape.Strand)
            {
                float v = y - 0.25f * Mathf.Sin(5 * x) - 0.12f * Mathf.Sin(8 * x);
                a = (1 - x * x) * Mathf.Exp(-410 * v * v);
            }
            else if (shape == Shape.Dust)
                a = 0.25f * a + 0.75f * Mathf.Exp(-55 * d);
            pixels[i] = new Color(1, 1, 1, a);
        }
        tex.SetPixels32(pixels);
        tex.Apply(true, true);
        return Sprite.Create(tex, new Rect(0, 0, size, size), Vector2.one * 0.5f, size, 0, SpriteMeshType.FullRect);
    }

    public void Tick(float time, Vector2 camera, List<Food> foods)
    {
        distant.localPosition = new Vector3(camera.x * 0.32f, camera.y * 0.32f, 8);
        plankton.localPosition = new Vector3(camera.x * 0.12f, camera.y * 0.12f, 8);
        Vector2 farCenter = camera - (Vector2)distant.localPosition;
        Vector2 nearCenter = camera - (Vector2)plankton.localPosition;
        for (int i = 0; i < particles.Length; i++)
        {
            var p = origins[i];
            float phase = time * 0.22f + p.y * 0.38f;
            float drift = Mathf.Sin(phase + p.x * 0.13f);
            var r = particles[i];
            // Repeat the particle field around the viewport while preserving parallax.
            Vector2 center = i < 90 ? farCenter : nearCenter;
            float x = p.x + 1.3f * drift;
            float y = p.y + 0.76f * Mathf.Cos(phase * 0.7f + p.x * 0.23f);
            x += 72f * Mathf.Round((center.x - x) / 72f);
            y += 56f * Mathf.Round((center.y - y) / 56f);
            r.transform.localPosition = new Vector3(x, y, 0);
            Color c = r.color;
            c.a = (i < 12 ? 0.085f : i < 90 ? 0.115f : 0.48f) * (0.78f + 0.22f * Mathf.Sin(phase + i));
            r.color = c;
        }

        if (time >= nextScan || time < lastTime)
        {
            Scan(foods);
            nextScan = time + 0.25f;
        }
        float blend = 1 - Mathf.Exp(-5 * Mathf.Abs(time - lastTime));
        lastTime = time;
        for (int j = litBins.Count - 1; j >= 0; j--)
        {
            int i = litBins[j];
            var r = lights[i];
            float target = Mathf.Clamp01((counts[i] - 2) * 0.16f);
            float alpha = Mathf.Lerp(r.color.a, target * 0.24f, blend);
            if (target == 0 && alpha <= 0.002f)
            {
                r.enabled = false;
                r.color = Color.clear;
                litBins.RemoveAt(j);
                continue;
            }
            r.transform.localPosition = centers[i];
            r.transform.localScale = Vector3.one * (4 + 3 * target);
            r.color = new Color(0.18f, 1f, 0.65f, alpha);
        }
    }

    private void Scan(List<Food> foods)
    {
        System.Array.Clear(counts, 0, counts.Length);
        foreach (var food in foods)
        {
            int x = Mathf.Clamp(Mathf.RoundToInt(food.pos.x / 4f) + Grid / 2, 0, Grid - 1);
            int y = Mathf.Clamp(Mathf.RoundToInt(food.pos.y / 4f) + Grid / 2, 0, Grid - 1);
            int i = y * Grid + x;
            counts[i]++;
            centers[i] += (food.pos - centers[i]) / counts[i];
            if (counts[i] != 3) continue;
            if (lights[i] == null)
            {
                lights[i] = Add(nutrients, Shape.Haze, -75);
                lights[i].color = Color.clear;
            }
            else if (lights[i].enabled) continue;
            lights[i].enabled = true;
            litBins.Add(i);
        }
    }
    public void Dispose()
    {
        foreach (var sprite in sprites)
        {
            if (Application.isPlaying)
            {
                Object.Destroy(sprite.texture);
                Object.Destroy(sprite);
            }
            else
            {
                Object.DestroyImmediate(sprite.texture);
                Object.DestroyImmediate(sprite);
            }
        }
    }
}
