using System.Collections.Generic;
using System.Globalization;
using DG.Tweening;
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
    private readonly List<SpriteRenderer> damageBarBackgrounds = new List<SpriteRenderer>();
    private readonly List<SpriteRenderer> damageBarShadows = new List<SpriteRenderer>();
    private readonly List<SpriteRenderer> damageBarFills = new List<SpriteRenderer>();
    private readonly List<SpriteRenderer> damageBarGhosts = new List<SpriteRenderer>();
    private readonly DamagePopupState popupState = new DamagePopupState();
    private readonly List<PopupVisual> popupVisuals = new List<PopupVisual>();
    private sealed class PopupVisual
    {
        public TextMesh number;
        public TextMesh shadow;
        public MeshRenderer numberRenderer;
        public MeshRenderer shadowRenderer;
        public int lastSpawnId = -1;
    }
    private const float DamageBarWidth = 1.428f * 0.8f * 0.85f;
    private const float DamageBarHeight = 0.17f * 0.85f;
    private const float DamageBarOffsetY = 0.56f;
    private const float DamageBarPadding = 0.03f * 0.85f;
    private const float DamageNumberStartScale = 0f;
    private const float DamageNumberMaxScale = 0.85f;
    private const float DamageNumberFadeOutStartProgress = 0.7f;
    // Rounded-rect sprite (128x32 @64ppu) is 2 x 0.5 world units at scale 1.
    private const float PillSpriteWidth = 2f;
    private const float PillSpriteHeight = 0.5f;
    private Sprite pillSprite;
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

    public void EnqueueDamagePopup(Bacterium bacterium)
    {
        if (FormatDamage(bacterium.lastDamageTaken) == null) return;
        Color accent = bacterium.isEnemy ? new Color(1f, 0.55f, 0.18f) : new Color(0.28f, 1f, 0.85f);
        popupState.Spawn(bacterium.damagePopupSpawnPos, bacterium.lastDamageTaken, accent);
    }

    // One decimal digit when fractional ("-3.5"), bare integer otherwise ("-3"); null when rounds to zero.
    private static string FormatDamage(float damage)
    {
        float rounded = Mathf.Round(damage * 10f) / 10f;
        if (rounded <= 0f) return null;
        string s = rounded.ToString("0.0", CultureInfo.InvariantCulture);
        if (s.EndsWith(".0")) s = s.Substring(0, s.Length - 2);
        return "-" + s;
    }

    public void ClearPools()
    {
        bodyRenderers.Clear();
        mutagenGlows.Clear();
        coreRenderers.Clear();
        damageBarBackgrounds.Clear();
        damageBarShadows.Clear();
        damageBarFills.Clear();
        damageBarGhosts.Clear();
        popupState.Clear();
        for (int i = 0; i < popupVisuals.Count; i++)
        {
            DOTween.Kill(popupVisuals[i].number.transform);
            DOTween.Kill(popupVisuals[i].shadow.transform);
            popupVisuals[i].lastSpawnId = -1;
        }
        popupVisuals.Clear();
        foodRenderers.Clear();
    }

    public void Sync(List<Bacterium> bacteria, List<Food> foods, float totalTime)
    {
        SyncPool(foods, foodRenderers, foodsRoot);
        for (int i = 0; i < foods.Count; i++)
        {
            SpriteRenderer renderer = foodRenderers[i];
            int variant = foods[i].SpriteIndex;
            Vector3 position = foods[i].go != null
                ? foods[i].go.transform.position
                : new Vector3(foods[i].pos.x, foods[i].pos.y, 0f);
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
            float fade = dying ? 1f - Mathf.Clamp01(bacterium.visualAnimTimer / BacteriaLifecycleSystem.DeathAnimDuration) : 1f;
            float animScale = dying ? Mathf.Clamp01(bacterium.animScale) : 1f;
            float energy = bacterium.energyCapacity > 0f
                ? Mathf.Clamp01(bacterium.energy / bacterium.energyCapacity) : 0f;
            float phase = totalTime * 2.5f + bacterium.age * 0.5f + (bacterium.isEnemy ? 2f : 0f);
            float pulse = 1f + bacterium.visualEatingPulse * 0.18f + Mathf.Sin(phase) * 0.045f;
            float split = Mathf.Clamp01(bacterium.visualDivisionSeparationTimer / BacteriaDivision.DivisionSeparationDuration);
            float maturation = Mathf.Clamp01(bacterium.age / 2f);
            float stretch = 1f + split * 0.15f;
            float motion = Mathf.SmoothStep(0f, 0.06f, Mathf.InverseLerp(1f, 2f, bacterium.vel.magnitude));
            float bodySize = 0.6f * pulse * animScale * Mathf.Lerp(0.86f, 1f, maturation);
            float angle = Mathf.Atan2(bacterium.vel.y, bacterium.vel.x) * Mathf.Rad2Deg;
            float impact = Mathf.Clamp01(bacterium.visualDamageFlashTimer / 0.18f);
            if (impact > 0f)
            {
                Vector2 normal = bacterium.impactNormal;
                float hitAngle = Mathf.Atan2(normal.y, normal.x) * Mathf.Rad2Deg;
                // Compression depends on the axis, so opposite normals have the same orientation.
                angle += Mathf.DeltaAngle(angle * 2f, hitAngle * 2f) * 0.5f * impact;
                stretch = Mathf.Lerp(stretch, 0.76f, impact);
            }
            var rotation = Quaternion.Euler(0f, 0f, angle);
            Vector2 visualPos = bacterium.go != null ? (Vector2)bacterium.go.transform.position : bacterium.pos;
            Vector3 position = visualPos + bacterium.impactNormal * (impact * bodySize * 0.08f);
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
            bodyColor = Color.Lerp(bodyColor, Color.white, bacterium.visualEatingPulse * 0.10f);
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
            float growthRemaining = bacterium.visualDivisionSpeedRampTimer / BacteriaDivision.DivisionSpeedRampDuration;
            float evolution = Mathf.Clamp01((bacterium.visualGeneration - growthRemaining) / 4f);
            Color accent = bacterium.isEnemy ? new Color(1f, 0.55f, 0.18f) : new Color(0.28f, 1f, 0.85f);
            coreColor = Color.Lerp(coreColor, accent, evolution * 0.46f);
            coreColor = Color.Lerp(coreColor, Color.white, bacterium.visualEatingPulse * 0.25f);
            coreColor = Color.Lerp(coreColor, VisualTokens.DamageFlash, damageFlash);
            coreColor.a = fade;
            coreRenderer.color = coreColor;
            coreRenderer.sortingOrder = 11;

            // Hit bar: colored fill shows current energy; pure-white chip shows damage just lost and drains into it.
            // Damage numbers live independently in popupState and are synced after the cell loop.
            bool showPopup = bacterium.visualDamagePopupTimer > 0f && !dying;
            SpriteRenderer barBg = damageBarBackgrounds[i];
            SpriteRenderer barShadow = damageBarShadows[i];
            SpriteRenderer barFill = damageBarFills[i];
            SpriteRenderer barGhost = damageBarGhosts[i];
            barBg.enabled = showPopup;
            barShadow.enabled = showPopup;
            barFill.enabled = showPopup;
            barGhost.enabled = false;
            if (showPopup)
            {
                float progress = 1f - Mathf.Clamp01(bacterium.visualDamagePopupTimer / Bacterium.DamagePopupDuration);
                // Fade in fast, hold, fade out over the last third — no hard cut-off.
                float alpha = progress < 0.12f ? progress / 0.12f
                    : progress > 0.7f ? 1f - (progress - 0.7f) / 0.3f : 1f;
                float displayedEnergy = Mathf.Lerp(bacterium.energyBeforeHit, bacterium.energy, progress);
                float capacity = bacterium.energyCapacity;
                float fraction = capacity > 0f ? Mathf.Clamp01(bacterium.energy / capacity) : 0f;
                float displayedFraction = capacity > 0f ? Mathf.Clamp01(displayedEnergy / capacity) : 0f;
                Vector3 barCenter = visualPos + new Vector2(0f, DamageBarOffsetY);
                float innerWidth = DamageBarWidth - DamageBarPadding * 2f;
                float innerHeight = DamageBarHeight - DamageBarPadding * 2f;
                float innerLeft = barCenter.x - innerWidth * 0.5f;

                barShadow.transform.position = barCenter + new Vector3(0f, -0.02f, 0f);
                barShadow.transform.localScale = new Vector3(
                    DamageBarWidth / PillSpriteWidth, DamageBarHeight / PillSpriteHeight, 1f);
                barShadow.color = new Color(0f, 0f, 0f, 0.35f * alpha);

                barBg.transform.position = barCenter;
                barBg.transform.localScale = barShadow.transform.localScale;
                barBg.color = new Color(0.04f, 0.08f, 0.12f, 0.92f * alpha);

                float fillWidth = innerWidth * fraction;
                float fillRight = innerLeft + fillWidth;
                barFill.transform.position = new Vector3(innerLeft + fillWidth * 0.5f, barCenter.y, 0f);
                barFill.transform.localScale = new Vector3(
                    Mathf.Max(fillWidth, 0.001f) / PillSpriteWidth, innerHeight / PillSpriteHeight, 1f);
                Color fillColor = bacterium.baseColor;
                fillColor.a = alpha;
                barFill.color = fillColor;
                barFill.enabled = fillWidth > 0.004f;

                // Just-lost energy: pure-white segment right of the fill (damage dealt),
                // shrinking left toward the health edge until it reaches current energy.
                float ghostWidth = Mathf.Max(0f, innerWidth * displayedFraction - fillWidth);
                if (ghostWidth > 0.004f)
                {
                    barGhost.enabled = true;
                    barGhost.transform.position = new Vector3(fillRight + ghostWidth * 0.5f, barCenter.y, 0f);
                    barGhost.transform.localScale = new Vector3(
                        ghostWidth / PillSpriteWidth, innerHeight / PillSpriteHeight, 1f);
                    barGhost.color = new Color(1f, 1f, 1f, alpha);
                }
            }
        }
        SyncDamagePopups();
    }

    private void SyncDamagePopups()
    {
        popupState.Tick(Time.deltaTime);
        while (popupVisuals.Count < popupState.Entries.Count)
        {
            TextMesh numberShadow = MakeDamageNumber("DamageNumberShadow", 23);
            TextMesh number = MakeDamageNumber("DamageNumber", 24);
            popupVisuals.Add(new PopupVisual
            {
                number = number,
                shadow = numberShadow,
                numberRenderer = number.GetComponent<MeshRenderer>(),
                shadowRenderer = numberShadow.GetComponent<MeshRenderer>()
            });
        }
        for (int i = 0; i < popupVisuals.Count; i++)
        {
            PopupVisual visual = popupVisuals[i];
            bool active = i < popupState.Entries.Count && popupState.Entries[i].active;
            if (!active)
            {
                if (visual.lastSpawnId != -1)
                {
                    DOTween.Kill(visual.number.transform);
                    DOTween.Kill(visual.shadow.transform);
                    visual.lastSpawnId = -1;
                }
                visual.numberRenderer.enabled = false;
                visual.shadowRenderer.enabled = false;
                continue;
            }

            DamagePopupState.Entry entry = popupState.Entries[i];
            if (visual.lastSpawnId != entry.spawnId)
            {
                Transform numberTf = visual.number.transform;
                Transform shadowTf = visual.shadow.transform;
                DOTween.Kill(numberTf);
                DOTween.Kill(shadowTf);
                numberTf.localScale = Vector3.one * DamageNumberStartScale;
                shadowTf.localScale = numberTf.localScale;
                numberTf.localRotation = Quaternion.identity;
                shadowTf.localRotation = Quaternion.identity;
                visual.lastSpawnId = entry.spawnId;
            }

            float progress = entry.Progress;
            // Appear by growing 0 -> max over the visible (pre-fade) life, disappear by fading out.
            float alpha = progress > DamageNumberFadeOutStartProgress
                ? 1f - (progress - DamageNumberFadeOutStartProgress) / (1f - DamageNumberFadeOutStartProgress) : 1f;
            float scale;
            if (progress < DamageNumberFadeOutStartProgress)
            {
                float t = progress / DamageNumberFadeOutStartProgress;
                float eased = 1f - (1f - t) * (1f - t);
                scale = Mathf.Lerp(DamageNumberStartScale, DamageNumberMaxScale, eased);
            }
            else
            {
                scale = DamageNumberMaxScale;
            }
            visual.number.transform.localScale = Vector3.one * scale;
            visual.shadow.transform.localScale = visual.number.transform.localScale;
            string text = FormatDamage(entry.damage);
            // Static: stays at cell center (spawnPos) for whole life.
            Vector3 numberPos = new Vector3(entry.spawnPos.x, entry.spawnPos.y, 0f);
            visual.number.text = text;
            Color numberColor = entry.color;
            numberColor.a = alpha;
            visual.number.color = numberColor;
            visual.number.transform.position = numberPos;
            visual.shadow.text = text;
            visual.shadow.color = new Color(0f, 0f, 0f, 0.55f * alpha);
            visual.shadow.transform.position = numberPos + new Vector3(0.018f, -0.018f, 0f);
            visual.numberRenderer.enabled = true;
            visual.shadowRenderer.enabled = true;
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

        // Damage bar pool: shadow/bg/fill/ghost pill per bacterium; numbers live in popupVisuals.
        if (pillSprite == null) pillSprite = MakePillSprite();
        while (damageBarBackgrounds.Count < bacteria.Count)
        {
            damageBarShadows.Add(MakePillRenderer("DamageBarShadow", 19));
            damageBarBackgrounds.Add(MakePillRenderer("DamageBarBg", 20));
            damageBarFills.Add(MakePillRenderer("DamageBarFill", 21));
            damageBarGhosts.Add(MakePillRenderer("DamageBarGhost", 22));
        }
        for (int i = bacteria.Count; i < damageBarBackgrounds.Count; i++)
        {
            damageBarBackgrounds[i].enabled = false;
            damageBarShadows[i].enabled = false;
            damageBarFills[i].enabled = false;
            damageBarGhosts[i].enabled = false;
        }
    }

    private SpriteRenderer MakePillRenderer(string name, int sortingOrder)
    {
        var go = new GameObject(name);
        go.transform.SetParent(cellsRoot, false);
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = pillSprite;
        renderer.sortingOrder = sortingOrder;
        renderer.enabled = false;
        return renderer;
    }

    private TextMesh MakeDamageNumber(string name, int sortingOrder)
    {
        var go = new GameObject(name);
        go.transform.SetParent(cellsRoot, false);
        TextMesh number = go.AddComponent<TextMesh>();
        number.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        number.fontSize = 72;
        number.fontStyle = FontStyle.Bold;
        number.characterSize = 0.049f;
        number.alignment = TextAlignment.Center;
        number.anchor = TextAnchor.MiddleCenter;
        number.GetComponent<MeshRenderer>().sortingOrder = sortingOrder;
        number.GetComponent<MeshRenderer>().enabled = false;
        return number;
    }

    // White pill with a baked vertical gloss (bright top, shaded bottom); tinted per layer.
    private static Sprite MakePillSprite()
    {
        const int w = 128, h = 32, radius = 16;
        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        var pixels = new Color32[w * h];
        for (int y = 0; y < h; y++)
        {
            float shade = Mathf.Lerp(0.78f, 1.05f, y / (h - 1f));
            for (int x = 0; x < w; x++)
            {
                // Rounded-rect SDF, 1px anti-aliased edge.
                float dx = Mathf.Abs(x + 0.5f - w * 0.5f) - (w * 0.5f - radius);
                float dy = Mathf.Abs(y + 0.5f - h * 0.5f) - (h * 0.5f - radius);
                float outside = Mathf.Sqrt(Mathf.Max(dx, 0f) * Mathf.Max(dx, 0f)
                    + Mathf.Max(dy, 0f) * Mathf.Max(dy, 0f));
                float inside = Mathf.Min(Mathf.Max(dx, dy), 0f);
                float alpha = Mathf.Clamp01(0.5f - (outside + inside - radius) / 1.5f);
                byte a = (byte)(alpha * 255f);
                pixels[y * w + x] = new Color32(
                    (byte)Mathf.Clamp(shade * 255f, 0f, 255f),
                    (byte)Mathf.Clamp(shade * 255f, 0f, 255f),
                    (byte)Mathf.Clamp(shade * 255f, 0f, 255f), a);
            }
        }
        tex.SetPixels32(pixels);
        tex.Apply(false, true);
        return Sprite.Create(tex, new Rect(0, 0, w, h), Vector2.one * 0.5f, 64f, 0, SpriteMeshType.FullRect);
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
