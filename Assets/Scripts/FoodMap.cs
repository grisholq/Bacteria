using UnityEngine;
using UnityEngine.UI;

/// <summary>Read-only world overlay. Colour shows meals, stripes show depleted soil.</summary>
public sealed class FoodMap : System.IDisposable
{
    private const int Size = 512;
    private readonly SimulationMap map;
    private readonly BacteriaFoodSystem food;
    private readonly Transform world;
    private readonly RectTransform canvas, button;
    private readonly Text label;
    private readonly Image legend;
    private SpriteRenderer layer;
    private Color32[] pixels;
    private int[] counts;
    private float remaining;

    public FoodMap(Transform hud, Transform world, SimulationMap map, BacteriaFoodSystem food)
    {
        this.world = world;
        this.map = map;
        this.food = food;
        canvas = (RectTransform)hud;
        var toggle = UiFactory.CreateButton(hud, "FoodMapButton", "Карта еды",
            VisualTokens.Panel, VisualTokens.Surface, VisualTokens.UiInkSoft, tintBackground: false);
        button = (RectTransform)toggle.transform;
        button.anchorMin = button.anchorMax = button.pivot = Vector2.right;
        button.sizeDelta = new Vector2(168, 46);
        label = toggle.GetComponentInChildren<Text>();
        toggle.onClick.AddListener(Toggle);

        legend = new GameObject("Legend", typeof(Image)).GetComponent<Image>();
        legend.transform.SetParent(button, false);
        legend.sprite = UISprites.Rounded(10);
        legend.type = Image.Type.Sliced;
        legend.color = VisualTokens.Panel;
        legend.raycastTarget = false;
        var rect = legend.rectTransform;
        rect.anchorMin = rect.anchorMax = Vector2.one;
        rect.pivot = Vector2.right;
        rect.anchoredPosition = new Vector2(0, 8);
        rect.sizeDelta = new Vector2(280, 88);
        var key = UiFactory.CreateLabel(rect,
            "<color=#7AFFAA>Много</color>     <color=#FFCA64>Мало</color>     <color=#BDCAD6>Пусто</color>\n" +
            "Редкие полосы — рост замедлен\nЧастые полосы — почва истощена",
            15, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter, "FoodKey", false);
        key.supportRichText = true;
        UiFactory.StretchFull(key.rectTransform);
        Hide();
        Tick(0f);
    }

    public void Tick(float dt)
    {
        // Follow the speed controls above the inspection panel on narrow screens.
        button.anchoredPosition = new Vector2(-24, canvas.rect.width < 836 ? 570 : 152);
        if (!legend.gameObject.activeSelf) return;
        remaining -= dt;
        if (remaining <= 0f) Refresh();
    }

    public void Hide()
    {
        if (layer != null) layer.enabled = false;
        label.text = "Карта еды";
        legend.gameObject.SetActive(false);
    }

    private void Toggle()
    {
        if (legend.gameObject.activeSelf)
        {
            Hide();
            return;
        }
        if (layer == null)
        {
            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
                { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            pixels = new Color32[Size * Size];
            layer = new GameObject("Food density").AddComponent<SpriteRenderer>();
            layer.transform.SetParent(world, false);
            layer.sortingOrder = -1;
            layer.sprite = Sprite.Create(texture, new Rect(0, 0, Size, Size), Vector2.one * 0.5f,
                Size, 0, SpriteMeshType.FullRect);
        }
        layer.enabled = true;
        label.text = "Скрыть карту";
        legend.gameObject.SetActive(true);
        Refresh();
    }

    private void Refresh()
    {
        remaining = 0.5f;
        Rect bounds = map.PlayableBounds;
        layer.transform.position = bounds.center;
        layer.transform.localScale = new Vector3(bounds.width, bounds.height, 1);
        float step = food.PatchSize;
        int columns = Mathf.CeilToInt(bounds.width / step);
        int rows = Mathf.CeilToInt(bounds.height / step);
        if (counts == null || counts.Length != columns * rows) counts = new int[columns * rows];
        else System.Array.Clear(counts, 0, counts.Length);

        var items = food.GetFoods();
        for (int i = 0; i < items.Count; i++)
        {
            var meal = items[i];
            if (meal.isMutagen || meal.eaterId != 0 || meal.amount <= 0 || !bounds.Contains(meal.pos)) continue;
            var patch = food.Patch(meal.pos);
            counts[Mathf.Min(patch.y, rows - 1) * columns + Mathf.Min(patch.x, columns - 1)]++;
        }

        for (int y = 0; y < rows; y++)
        for (int x = 0; x < columns; x++)
        {
            float left = x * step, bottom = y * step;
            float width = Mathf.Min(step, bounds.width - left);
            float height = Mathf.Min(step, bounds.height - bottom);
            var center = bounds.min + new Vector2(left + width / 2, bottom + height / 2);
            float density = counts[y * columns + x] * 25f / (width * height);
            Paint(Mathf.RoundToInt(Size * left / bounds.width), Mathf.RoundToInt(Size * bottom / bounds.height),
                Mathf.RoundToInt(Size * (left + width) / bounds.width), Mathf.RoundToInt(Size * (bottom + height) / bounds.height),
                density, food.FertilityAt(center));
        }
        layer.sprite.texture.SetPixels32(pixels);
        layer.sprite.texture.Apply(false);
    }

    private void Paint(int left, int bottom, int right, int top, float density, float fertility)
    {
        Color32 tint = density >= 3f ? new Color32(43, 235, 133, 112) :
            density > 0f ? new Color32(255, 171, 42, 86) : new Color32(155, 171, 188, 45);
        int period = fertility <= 0f ? 6 : fertility < 0.5f ? 14 : 0;
        var stripe = new Color32(10, 20, 36, 166);
        for (int y = bottom; y < top; y++)
        for (int x = left; x < right; x++)
            pixels[y * Size + x] = period > 0 && (x + y) % period < 2 ? stripe : tint;
    }

    public void Dispose()
    {
        if (layer == null) return;
        var sprite = layer.sprite;
        var texture = sprite.texture;
        if (Application.isPlaying)
        {
            Object.Destroy(sprite);
            Object.Destroy(texture);
        }
        else
        {
            Object.DestroyImmediate(sprite);
            Object.DestroyImmediate(texture);
        }
    }
}
