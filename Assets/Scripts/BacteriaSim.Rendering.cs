using System.Collections.Generic;
using UnityEngine;

/// <summary>Maps simulation state to reusable Unity sprite renderers.</summary>
public sealed class BacteriaRenderSystem
{
    private const float FoodPulseFrequency = 2.4f;
    private const float FoodPulseOffsetPerItem = 0.7f;
    private const float FoodPulseAmplitude = 0.10f;
    private const float FoodSizeMultiplier = 2.4f;

    private readonly Sprite dotSprite;
    private readonly Sprite[] foodSprites;
    private readonly Color[] foodColors;
    private readonly Dictionary<string, Sprite> cellSprites;
    private readonly BalanceConfig balanceConfig;
    private readonly List<SpriteRenderer> bodyRenderers = new List<SpriteRenderer>();
    private readonly List<SpriteRenderer> coreRenderers = new List<SpriteRenderer>();
    private readonly List<SpriteRenderer> foodRenderers = new List<SpriteRenderer>();
    private readonly List<SpriteRenderer> animBodyRenderers = new List<SpriteRenderer>(); // For division ghost cells
    private readonly List<SpriteRenderer> animCoreRenderers = new List<SpriteRenderer>();
    private readonly Transform cellsRoot;
    private readonly Transform foodsRoot;

    public BacteriaRenderSystem(Sprite dotSprite, Sprite[] foodSprites, Color[] foodColors,
        Dictionary<string, Sprite> cellSprites, BalanceConfig balanceConfig, Transform cellsRoot, Transform foodsRoot)
    {
        this.dotSprite = dotSprite;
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
        coreRenderers.Clear();
        foodRenderers.Clear();
        animBodyRenderers.Clear();
        animCoreRenderers.Clear();
    }

    public void Sync(List<Bacterium> bacteria, List<Food> foods, float totalTime)
    {
        SyncPool(foods, foodRenderers, foodsRoot);
        for (int i = 0; i < foods.Count; i++)
        {
            SpriteRenderer renderer = foodRenderers[i];
            int variant = Mathf.Clamp(foods[i].variant, 0, foodSprites.Length - 1);
            Vector3 position = new Vector3(foods[i].pos.x, foods[i].pos.y, 0f);
            renderer.transform.position = position;
            renderer.sprite = foodSprites[variant];
            float pulse = 1f + Mathf.Sin(totalTime * FoodPulseFrequency + i * FoodPulseOffsetPerItem) * FoodPulseAmplitude;
            float size = foods[i].radius * FoodSizeMultiplier * pulse;
            renderer.transform.localScale = new Vector3(size, size, 1f);
            renderer.color = foodColors[variant];
        }

        SyncBodyAndCorePools(bacteria);

        // Count dividing cells for anim pool capacity (2 ghost cells each)
        int dividingCount = 0;
        for (int i = 0; i < bacteria.Count; i++)
            if (bacteria[i].animState == Bacterium.AnimState.Dividing) dividingCount++;
        EnsureAnimPoolCapacity(dividingCount * 2);

        int animIndex = 0;
        for (int i = 0; i < bacteria.Count; i++)
        {
            Bacterium bacterium = bacteria[i];
            SpriteRenderer bodyRenderer = bodyRenderers[i];
            SpriteRenderer coreRenderer = coreRenderers[i];
            Sprite cellSprite;
            if (cellSprites.TryGetValue(bacterium.speciesId, out cellSprite))
            {
                bodyRenderer.sprite = cellSprite;
                coreRenderer.sprite = cellSprite;
            }

            // Apply animation scale
            float animScale = bacterium.animScale > 0f ? bacterium.animScale : 1f;

            if (bacterium.animState == Bacterium.AnimState.Dividing)
            {
                // Division animation: ONLY two ghost cells flying apart from center (no center cell)
                float t = bacterium.animTimer / 0.5f; // divisionAnimDuration
                t = Mathf.Clamp01(t);

                // Disable main renderers (no center cell)
                bodyRenderer.enabled = false;
                coreRenderer.enabled = false;

                // Two ghost cells flying apart from center
                float flyDist = 0.4f * t; // divisionFlyDistance (must match BacteriaSim.divisionFlyDistance)
                Vector2 dir = bacterium.animDirection;
                Vector3 centerPos = new Vector3(bacterium.pos.x, bacterium.pos.y, 0f);
                Vector3 pos1 = centerPos + new Vector3(dir.x * flyDist, dir.y * flyDist, 0f);
                Vector3 pos2 = centerPos - new Vector3(dir.x * flyDist, dir.y * flyDist, 0f);

                // Ghost 1 (future parent position)
                if (animIndex < animBodyRenderers.Count)
                {
                    SpriteRenderer ghostBody = animBodyRenderers[animIndex];
                    SpriteRenderer ghostCore = animCoreRenderers[animIndex];
                    ghostBody.sprite = cellSprite;
                    ghostCore.sprite = cellSprite;
                    ghostBody.transform.position = pos1;
                    ghostCore.transform.position = pos1;
                    float ghostScale = t; // Growing in
                    ghostBody.transform.localScale = new Vector3(0.6f * ghostScale, 0.6f * ghostScale, 1f);
                    ghostCore.transform.localScale = new Vector3(0.6f * 0.55f * ghostScale, 0.6f * 0.55f * ghostScale, 1f);
                    // Ghost body color
                    Color ghostBodyColor = Color.Lerp(bacterium.baseColor, Color.white, 0.05f);
                    ghostBodyColor.a = t;
                    ghostBody.color = ghostBodyColor;
                    // Ghost core color (energy-based)
                    float energyFraction = bacterium.energyCapacity > 0f
                        ? Mathf.Clamp01(bacterium.energy / bacterium.energyCapacity)
                        : 0f;
                    Color ghostCoreColor = Color.Lerp(new Color(0.02f, 0.02f, 0.02f, 1f), Color.white, energyFraction);
                    ghostCoreColor.a = t;
                    ghostCore.color = ghostCoreColor;
                    ghostBody.enabled = true;
                    ghostCore.enabled = true;
                    ghostBody.sortingOrder = 10;
                    ghostCore.sortingOrder = 11;
                    animIndex++;
                }

                // Ghost 2 (future child position)
                if (animIndex < animBodyRenderers.Count)
                {
                    SpriteRenderer ghostBody = animBodyRenderers[animIndex];
                    SpriteRenderer ghostCore = animCoreRenderers[animIndex];
                    ghostBody.sprite = cellSprite;
                    ghostCore.sprite = cellSprite;
                    ghostBody.transform.position = pos2;
                    ghostCore.transform.position = pos2;
                    float ghostScale = t;
                    ghostBody.transform.localScale = new Vector3(0.6f * ghostScale, 0.6f * ghostScale, 1f);
                    ghostCore.transform.localScale = new Vector3(0.6f * 0.55f * ghostScale, 0.6f * 0.55f * ghostScale, 1f);
                    Color ghostBodyColor = Color.Lerp(bacterium.baseColor, Color.white, 0.05f);
                    ghostBodyColor.a = t;
                    ghostBody.color = ghostBodyColor;
                    float energyFraction = bacterium.energyCapacity > 0f
                        ? Mathf.Clamp01(bacterium.energy / bacterium.energyCapacity)
                        : 0f;
                    Color ghostCoreColor = Color.Lerp(new Color(0.02f, 0.02f, 0.02f, 1f), Color.white, energyFraction);
                    ghostCoreColor.a = t;
                    ghostCore.color = ghostCoreColor;
                    ghostBody.enabled = true;
                    ghostCore.enabled = true;
                    ghostBody.sortingOrder = 10;
                    ghostCore.sortingOrder = 11;
                    animIndex++;
                }
            }
            else if (bacterium.animState == Bacterium.AnimState.Dying)
            {
                // Death animation: shrink at center
                float t = bacterium.animTimer / 0.5f; // deathAnimDuration
                t = Mathf.Clamp01(t);

                Vector3 position = new Vector3(bacterium.pos.x, bacterium.pos.y, 0f);
                bodyRenderer.transform.position = position;
                coreRenderer.transform.position = position;

                float pulse = 1f + bacterium.eatingPulse * 0.35f;
                float bodySize = 0.6f * pulse * animScale;
                float coreSize = bodySize * 0.55f;
                bodyRenderer.transform.localScale = new Vector3(bodySize, bodySize, 1f);
                coreRenderer.transform.localScale = new Vector3(coreSize, coreSize, 1f);

                // Fade out, with a red flash when damaged
                float damageFlash = bacterium.damageFlashTimer > 0f
                    ? Mathf.Abs(Mathf.Sin(bacterium.damageFlashTimer * 50f))
                    : 0f;
                Color bodyColor = Color.Lerp(
                    Color.Lerp(bacterium.baseColor, Color.white, 0.05f), VisualTokens.DamageFlash, damageFlash);
                bodyColor.a = 1f - t;
                bodyRenderer.color = bodyColor;
                bodyRenderer.sortingOrder = 10;

                float energyFraction = bacterium.energyCapacity > 0f
                    ? Mathf.Clamp01(bacterium.energy / bacterium.energyCapacity)
                    : 0f;
                Color coreBright = Color.white;
                Color coreDim = new Color(0.02f, 0.02f, 0.02f, 1f);
                Color coreColor = Color.Lerp(coreDim, coreBright, energyFraction);
                coreColor = Color.Lerp(coreColor, VisualTokens.DamageFlash, damageFlash);
                coreColor.a = 1f - t;
                coreRenderer.color = coreColor;
                coreRenderer.sortingOrder = 11;
            }
            else
            {
                // Normal rendering
                Vector3 position = new Vector3(bacterium.pos.x, bacterium.pos.y, 0f);
                bodyRenderer.transform.position = position;
                coreRenderer.transform.position = position;

                float pulse = 1f + bacterium.eatingPulse * 0.35f;
                float bodySize = 0.6f * pulse;
                float coreSize = bodySize * 0.55f;
                bodyRenderer.transform.localScale = new Vector3(bodySize, bodySize, 1f);
                coreRenderer.transform.localScale = new Vector3(coreSize, coreSize, 1f);

                Vector2 facing = Vector2.right;
                if (bacterium.vel.sqrMagnitude > 0.001f)
                {
                    facing = bacterium.vel.normalized;
                }
                else
                {
                    facing = new Vector2(Mathf.Cos(bacterium.wanderAngle), Mathf.Sin(bacterium.wanderAngle));
                }
                float targetAngle = Mathf.Atan2(facing.y, facing.x) * Mathf.Rad2Deg;
                bodyRenderer.transform.rotation = Quaternion.Euler(0f, 0f, targetAngle);
                coreRenderer.transform.rotation = Quaternion.Euler(0f, 0f, targetAngle);

                // Body: constant color (no energy dimming), with a red flash when damaged
                float damageFlash = bacterium.damageFlashTimer > 0f
                    ? Mathf.Abs(Mathf.Sin(bacterium.damageFlashTimer * 50f))
                    : 0f;
                Color bodyColor = Color.Lerp(bacterium.baseColor, Color.white, 0.05f);
                bodyColor = Color.Lerp(bodyColor, Color.white, bacterium.eatingPulse * 0.10f);
                bodyColor = Color.Lerp(bodyColor, VisualTokens.DamageFlash, damageFlash);
                bodyRenderer.color = bodyColor;
                bodyRenderer.sortingOrder = 10;

                // Core (inner ball): WHITE at full energy, BLACK at 0 energy
                float energyFraction = bacterium.energyCapacity > 0f
                    ? Mathf.Clamp01(bacterium.energy / bacterium.energyCapacity)
                    : 0f;
                Color coreBright = Color.white; // Pure white at max energy
                Color coreDim = new Color(0.02f, 0.02f, 0.02f, 1f); // Almost pure black at 0 energy
                Color coreColor = Color.Lerp(coreDim, coreBright, energyFraction);
                coreColor = Color.Lerp(coreColor, Color.white, bacterium.eatingPulse * 0.25f);
                coreColor = Color.Lerp(coreColor, VisualTokens.DamageFlash, damageFlash);
                coreRenderer.color = coreColor;
                coreRenderer.sortingOrder = 11; // Render on top of body
            }
        }

        // Disable unused anim renderers
        for (int i = animIndex; i < animBodyRenderers.Count; i++)
        {
            animBodyRenderers[i].enabled = false;
            animCoreRenderers[i].enabled = false;
        }
    }

    private void SyncBodyAndCorePools(List<Bacterium> bacteria)
    {
        // Body pool
        while (bodyRenderers.Count < bacteria.Count)
        {
            GameObject go = new GameObject("Body");
            go.transform.SetParent(cellsRoot, false);
            SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = dotSprite;
            bodyRenderers.Add(renderer);
        }
        for (int i = 0; i < bodyRenderers.Count; i++)
            bodyRenderers[i].enabled = i < bacteria.Count;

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

    private void SyncAnimPools()
    {
        // Animation pools need 2 renderers per dividing cell (2 ghost cells)
        // Max 2 per cell, so allocate 2 * bacteria.Count
        int maxAnim = 0;
        // Expand on demand
    }

    private void EnsureAnimPoolCapacity(int required)
    {
        while (animBodyRenderers.Count < required)
        {
            GameObject goBody = new GameObject("AnimBody");
            goBody.transform.SetParent(cellsRoot, false);
            SpriteRenderer rendererBody = goBody.AddComponent<SpriteRenderer>();
            rendererBody.sprite = dotSprite;
            animBodyRenderers.Add(rendererBody);

            GameObject goCore = new GameObject("AnimCore");
            goCore.transform.SetParent(cellsRoot, false);
            SpriteRenderer rendererCore = goCore.AddComponent<SpriteRenderer>();
            rendererCore.sprite = dotSprite;
            animCoreRenderers.Add(rendererCore);
        }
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