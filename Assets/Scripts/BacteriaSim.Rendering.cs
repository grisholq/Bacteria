using System.Collections.Generic;
using UnityEngine;

/// <summary>Maps simulation state to reusable Unity sprite renderers.</summary>
public sealed class BacteriaRenderSystem
{
    private const float FoodPulseFrequency = 2.4f;
    private const float FoodPulseOffsetPerItem = 0.7f;
    private const float FoodPulseAmplitude = 0.035f;
    private const float FoodSizeMultiplier = 2.4f;

    private readonly Sprite dotSprite;
    private readonly Sprite coreSprite;
    private readonly Sprite[] foodSprites;
    private readonly Color[] foodColors;
    private readonly Dictionary<string, Sprite> cellSprites;
    private readonly BalanceConfig balanceConfig;
    private readonly List<SpriteRenderer> bodyRenderers = new List<SpriteRenderer>();
    private readonly List<SpriteRenderer> mutagenGlows = new List<SpriteRenderer>();
    private readonly List<SpriteRenderer> coreRenderers = new List<SpriteRenderer>();
    private readonly List<SpriteRenderer> foodRenderers = new List<SpriteRenderer>();
    private readonly Transform cellsRoot;
    private readonly Transform foodsRoot;

    public BacteriaRenderSystem(Sprite dotSprite, Sprite[] foodSprites, Color[] foodColors,
        Dictionary<string, Sprite> cellSprites, Sprite coreSprite, BalanceConfig balanceConfig, Transform cellsRoot, Transform foodsRoot)
    {
        this.dotSprite = dotSprite;
        this.coreSprite = coreSprite;
        this.foodSprites = foodSprites;
        this.foodColors = foodColors;
        this.cellSprites = cellSprites;
        this.balanceConfig = balanceConfig;
        this.cellsRoot = cellsRoot;
        this.foodsRoot = foodsRoot;
    }

    public void ClearPools()
    {
        bodyRenderers.Clear();
        mutagenGlows.Clear();
        coreRenderers.Clear();
        foodRenderers.Clear();
    }

    public void Sync(List<Bacterium> bacteria, List<Food> foods, float totalTime)
    {
        SyncPool(foods, foodRenderers, foodsRoot);
        for (int i = 0; i < foods.Count; i++)
        {
            SpriteRenderer renderer = foodRenderers[i];
            int variant = foods[i].SpriteIndex;
            Vector3 position = new Vector3(foods[i].pos.x, foods[i].pos.y, 0f);
            renderer.transform.position = position;
            renderer.sprite = foodSprites[variant];
            float pulse = 1f + Mathf.Sin(totalTime * FoodPulseFrequency + i * FoodPulseOffsetPerItem) * FoodPulseAmplitude;
            float size = foods[i].radius * FoodSizeMultiplier * pulse;
            renderer.transform.localScale = new Vector3(size, size, 1f);
            renderer.color = foodColors[variant];
        }

        SyncBodyAndCorePools(bacteria);

        for (int i = 0; i < bacteria.Count; i++)
        {
            Bacterium bacterium = bacteria[i];
            SpriteRenderer bodyRenderer = bodyRenderers[i];
            SpriteRenderer coreRenderer = coreRenderers[i];
            bodyRenderer.sprite = bacterium.speciesId != null && cellSprites.TryGetValue(bacterium.speciesId, out Sprite cellSprite)
                ? cellSprite : dotSprite;
            coreRenderer.sprite = coreSprite;

            bool dying = bacterium.animState == Bacterium.AnimState.Dying;
            float fade = dying ? 1f - Mathf.Clamp01(bacterium.animTimer / BacteriaLifecycleSystem.DeathAnimDuration) : 1f;
            float animScale = dying ? Mathf.Clamp01(bacterium.animScale) : 1f;
            float energy = bacterium.energyCapacity > 0f
                ? Mathf.Clamp01(bacterium.energy / bacterium.energyCapacity) : 0f;
            float phase = totalTime * 2.5f + bacterium.age * 0.5f + (bacterium.isEnemy ? 2f : 0f);
            float pulse = 1f + bacterium.eatingPulse * 0.18f + Mathf.Sin(phase) * 0.045f;
            float split = Mathf.Clamp01(bacterium.divisionSeparationTimer / BacteriaDivision.DivisionSeparationDuration);
            float maturation = Mathf.Clamp01(bacterium.age / 2f);
            float stretch = 1f + split * 0.15f;
            float motion = Mathf.SmoothStep(0f, 0.06f, Mathf.InverseLerp(1f, 2f, bacterium.vel.magnitude));
            float bodySize = 0.6f * pulse * animScale * Mathf.Lerp(0.86f, 1f, maturation);
            float angle = Mathf.Atan2(bacterium.vel.y, bacterium.vel.x) * Mathf.Rad2Deg;
            float impact = Mathf.Clamp01(bacterium.damageFlashTimer / 0.18f);
            if (impact > 0f)
            {
                Vector2 normal = bacterium.impactNormal;
                float hitAngle = Mathf.Atan2(normal.y, normal.x) * Mathf.Rad2Deg;
                // Compression depends on the axis, so opposite normals have the same orientation.
                angle += Mathf.DeltaAngle(angle * 2f, hitAngle * 2f) * 0.5f * impact;
                stretch = Mathf.Lerp(stretch, 0.76f, impact);
            }
            var rotation = Quaternion.Euler(0f, 0f, angle);
            Vector3 position = bacterium.pos + bacterium.impactNormal * (impact * bodySize * 0.08f);
            // R * scale * inverse(R) stretches along velocity without spinning the texture.
            Transform shape = bodyRenderer.transform.parent;
            shape.SetPositionAndRotation(position, rotation);
            float length = stretch + motion * (1f - impact) * (1f - split);
            shape.localScale = new Vector3(length, 1f / stretch, 1f);
            bodyRenderer.transform.localRotation = Quaternion.Inverse(rotation);
            bodyRenderer.transform.localScale = new Vector3(bodySize, bodySize, 1f);

            Vector3 drift = new Vector3(Mathf.Sin(phase * 0.53f), Mathf.Cos(phase * 0.71f), 0f)
                * (bodySize * 0.055f);
            coreRenderer.transform.position = position + drift;
            float coreSize = bodySize * Mathf.Lerp(0.49f, 0.64f, energy);
            coreRenderer.transform.localScale = new Vector3(coreSize, coreSize, 1f);
            float damageFlash = impact * impact;
            Color bodyColor = Color.Lerp(Color.white, bacterium.baseColor, 0.23f);
            bodyColor = Color.Lerp(bodyColor, Color.white, bacterium.eatingPulse * 0.10f);
            bodyColor = Color.Lerp(bodyColor, VisualTokens.DamageFlash, damageFlash);
            bodyColor.a = fade;
            bodyRenderer.color = bodyColor;
            bodyRenderer.sortingOrder = 10;

            var glow = mutagenGlows[i];
            glow.enabled = bacterium.mutagenRemaining > 0f && !dying;
            if (glow.enabled)
            {
                glow.transform.localScale = Vector3.one * (bodySize * 2.25f);
                glow.color = new Color(0.76f, 0.29f, 1f, 0.9f + 0.1f * Mathf.Sin(phase));
            }

            Color dim = Color.Lerp(new Color(0.12f, 0.16f, 0.2f), bacterium.baseColor, 0.24f);
            Color bright = Color.Lerp(bacterium.baseColor, Color.white, 0.68f);
            Color coreColor = Color.Lerp(dim, bright, energy);
            float growthRemaining = bacterium.divisionSpeedRampTimer / BacteriaDivision.DivisionSpeedRampDuration;
            float evolution = Mathf.Clamp01((bacterium.visualGeneration - growthRemaining) / 4f);
            Color accent = bacterium.isEnemy ? new Color(1f, 0.55f, 0.18f) : new Color(0.28f, 1f, 0.85f);
            coreColor = Color.Lerp(coreColor, accent, evolution * 0.46f);
            coreColor = Color.Lerp(coreColor, Color.white, bacterium.eatingPulse * 0.25f);
            coreColor = Color.Lerp(coreColor, VisualTokens.DamageFlash, damageFlash);
            coreColor.a = fade;
            coreRenderer.color = coreColor;
            coreRenderer.sortingOrder = 11;
        }
    }
    public void UpdatePortrait(int index, InspectionView view)
    {
        view.Portrait(bodyRenderers[index], coreRenderers[index], mutagenGlows[index]);
    }

    private void SyncBodyAndCorePools(List<Bacterium> bacteria)
    {
        // Body pool
        while (bodyRenderers.Count < bacteria.Count)
        {
            var shape = new GameObject("Shape").transform;
            shape.SetParent(cellsRoot, false);
            GameObject go = new GameObject("Body");
            go.transform.SetParent(shape, false);
            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = dotSprite;
            bodyRenderers.Add(renderer);
            var glow = new GameObject("MutagenGlow").AddComponent<SpriteRenderer>();
            glow.transform.SetParent(shape, false);
            glow.sprite = dotSprite;
            glow.sortingOrder = 9;
            mutagenGlows.Add(glow);
        }
        for (int i = 0; i < bodyRenderers.Count; i++)
            bodyRenderers[i].enabled = i < bacteria.Count;
        for (int i = bacteria.Count; i < mutagenGlows.Count; i++)
            mutagenGlows[i].enabled = false;

        // Core pool
        while (coreRenderers.Count < bacteria.Count)
        {
            GameObject go = new GameObject("Core");
            go.transform.SetParent(cellsRoot, false);
            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = dotSprite;
            coreRenderers.Add(renderer);
        }
        for (int i = 0; i < coreRenderers.Count; i++)
            coreRenderers[i].enabled = i < bacteria.Count;
    }

    private void SyncPool<T>(List<T> source, List<SpriteRenderer> pool, Transform root, int sortingOrder = 10)
    {
        while (pool.Count < source.Count)
        {
            GameObject go = new GameObject("Dot");
            go.transform.SetParent(root, false);
            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = dotSprite;
            renderer.sortingOrder = sortingOrder;
            pool.Add(renderer);
        }

        for (int i = 0; i < pool.Count; i++)
            pool[i].enabled = i < source.Count;
    }
}
