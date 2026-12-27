using System.Collections.Generic;
using UnityEngine;

/// <summary>Transient visual effects, advanced by the simulation clock.</summary>
public sealed class CellEffects : System.IDisposable
{
    private enum Kind { Eat, Bridge, Shock, Spark, Shell, Wave }

    private sealed class Effect
    {
        public SpriteRenderer renderer;
        public Kind kind;
        public BacteriumRef cell, child;
        public Vector2 origin, direction;
        public float age, duration, size;
        public bool firstFrame;
        public Color color;
    }

    private const int Limit = 256;
    private readonly List<Effect> pool = new List<Effect>(Limit);
    private readonly Transform parent;
    private readonly Sprite dot, wave, fragment;
    private readonly Sprite[] foodSprites;
    private int active;

    public CellEffects(Transform parent, Sprite dot, Sprite[] foodSprites)
    {
        this.parent = parent;
        this.dot = dot;
        this.foodSprites = foodSprites;
        wave = MakeRing(false);
        fragment = MakeRing(true);
    }

    private static Sprite MakeRing(bool arc)
    {
        const int size = 96;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color32[size * size];
        for (int i = 0; i < pixels.Length; i++)
        {
            float x = (i % size + 0.5f) * 2 / size - 1;
            float y = (i / size + 0.5f) * 2 / size - 1;
            float distance = Mathf.Abs(Mathf.Sqrt(x * x + y * y) - 0.78f);
            float alpha = Mathf.Clamp01(1 - distance / 0.09f);
            if (arc) alpha *= Mathf.Clamp01((x - 0.64f) * 12f);
            pixels[i] = new Color(1, 1, 1, alpha);
        }
        tex.SetPixels32(pixels);
        tex.Apply(false, true);
        Vector2 pivot = arc ? new Vector2(0.89f, 0.5f) : Vector2.one * 0.5f;
        return Sprite.Create(tex, new Rect(0, 0, size, size), pivot, size, 0, SpriteMeshType.FullRect);
    }

    public void Eat(Bacterium cell, Food food)
    {
        var sprite = foodSprites[food.SpriteIndex];
        Play(Kind.Eat, sprite, food.pos, Color.white, 0.19f, food.radius * 2.4f, cell);
    }

    public void Split(Bacterium cell, Bacterium child)
    {
        Play(Kind.Bridge, dot, cell.pos, cell.baseColor, BacteriaDivision.DivisionSeparationDuration,
            0.38f, cell, child);
    }

    public void Hit(Vector2 point, Vector2 normal)
    {
        var light = new Color(1f, 0.9f, 0.65f);
        Play(Kind.Shock, wave, point, light, 0.22f, 0.78f);
        Vector2 tangent = Vector2.Perpendicular(normal);
        for (int i = -1; i <= 1; i += 2)
        {
            Play(Kind.Spark, dot, point, light, 0.16f, 0.24f, direction: tangent * i);
            Play(Kind.Spark, dot, point, Color.white, 0.13f, 0.15f, direction: (tangent + normal * 0.45f).normalized * i);
        }
    }

    public void Burst(Bacterium cell)
    {
        for (int i = 0; i < 7; i++)
        {
            float angle = cell.wanderAngle + i * (2f * Mathf.PI / 7f);
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Play(Kind.Shell, fragment, cell.pos + dir * 0.16f, Color.Lerp(cell.baseColor, Color.white, 0.38f),
                0.34f + i % 3 * 0.07f, 0.44f, direction: dir);
        }
    }

    public void Mature(Bacterium cell)
    {
        Play(Kind.Wave, wave, cell.pos, new Color(0.86f, 0.68f, 1f), 0.58f, 1.25f, cell);
    }

    private void Play(Kind kind, Sprite sprite, Vector2 origin, Color color, float duration, float size,
        Bacterium cell = null, Bacterium child = null, Vector2 direction = default)
    {
        if (active == Limit) return;
        if (active == pool.Count)
        {
            var renderer = new GameObject("Interaction").AddComponent<SpriteRenderer>();
            renderer.transform.SetParent(parent, false);
            pool.Add(new Effect { renderer = renderer });
        }
        Effect e = pool[active++];
        e.kind = kind;
        e.cell = new BacteriumRef(cell);
        e.child = new BacteriumRef(child);
        e.origin = origin;
        e.direction = direction;
        e.color = color;
        e.duration = duration;
        e.age = 0;
        e.firstFrame = true;
        e.size = size;
        e.renderer.sprite = sprite;
        e.renderer.sortingOrder = kind == Kind.Bridge || kind == Kind.Wave ? 9 : 12;
        e.renderer.enabled = true;
        Draw(e);
    }

    public void Tick(float dt)
    {
        for (int i = active - 1; i >= 0; i--)
        {
            Effect e = pool[i];
            // An effect spawned during physics hasn't appeared on screen yet.
            if (!e.firstFrame) e.age += dt;
            e.firstFrame = false;
            if (e.age >= e.duration || e.cell.Expired || e.child.Expired ||
                e.cell.Value?.animState == Bacterium.AnimState.Dying ||
                e.child.Value?.animState == Bacterium.AnimState.Dying)
            {
                e.renderer.enabled = false;
                e.cell = e.child = default;
                pool[i] = pool[--active];
                pool[active] = e;
                continue;
            }
            Draw(e);
        }
    }

    private static void Draw(Effect e)
    {
        float t = e.age / e.duration;
        float progress = 1 - (1 - t) * (1 - t);
        Vector2 position = e.origin;
        Vector2 axis = e.direction;
        Vector2 scale = Vector2.one * e.size;
        Color tint = e.color;
        tint.a *= 1f - t;
        switch (e.kind)
        {
            case Kind.Eat:
                position = Vector2.Lerp(e.origin, e.cell.Value.VisualPosition, progress);
                scale *= 1 - t * 0.8f;
                tint.a = 1 - t * t;
                break;
            case Kind.Bridge:
                axis = e.child.Value.VisualPosition - e.cell.Value.VisualPosition;
                position = e.cell.Value.VisualPosition + axis * 0.5f;
                scale = new Vector2(axis.magnitude * 1.45f, e.size * (1 - progress));
                break;
            case Kind.Shock:
            case Kind.Wave:
                if (e.cell.Value != null) position = e.cell.Value.VisualPosition;
                scale *= Mathf.Lerp(0.24f, 1f, progress);
                break;
            case Kind.Spark:
                position += axis * (0.32f * progress);
                scale.y *= 0.32f;
                break;
            case Kind.Shell:
                position += axis * (0.38f * progress);
                scale *= 1 - t * 0.65f;
                break;
        }
        float angle = Mathf.Atan2(axis.y, axis.x) * Mathf.Rad2Deg;
        if (e.kind == Kind.Shell) angle += 75f * t;
        e.renderer.transform.SetPositionAndRotation(position, Quaternion.Euler(0, 0, angle));
        e.renderer.transform.localScale = new Vector3(scale.x, scale.y, 1);
        e.renderer.color = tint;
    }

    public void Clear()
    {
        while (active > 0)
        {
            Effect e = pool[--active];
            e.renderer.enabled = false;
            e.cell = e.child = default;
        }
    }

    public void Dispose()
    {
        Clear();
        foreach (var sprite in new[] { wave, fragment })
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
