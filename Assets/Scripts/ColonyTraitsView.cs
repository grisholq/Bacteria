using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public sealed class ColonyTraitsView
{
    readonly RectTransform canvas, panel, toggleRect;
    readonly Scale[] rows = new Scale[8];
    readonly Vector4[] totals = new Vector4[2];
    readonly int[] counts = new int[2];
    float remaining;
    Bacterium lastSelection;

    public ColonyTraitsView(Transform hud)
    {
        canvas = (RectTransform)hud;
        var background = Shape(hud, "ColonyTraits", 0, 0, 284, 464, VisualTokens.Panel);
        background.sprite = UISprites.Rounded(12);
        background.type = Image.Type.Sliced;
        panel = background.rectTransform;
        panel.anchorMin = panel.anchorMax = panel.pivot = new Vector2(1, .5f);
        const string hide = "Скрыть эволюцию";
        var toggle = UiFactory.CreateButton(hud, "ColonyTraitsButton", hide,
            VisualTokens.Panel, VisualTokens.Surface, VisualTokens.UiInkSoft, tintBackground: false);
        toggleRect = (RectTransform)toggle.transform;
        toggleRect.anchorMin = toggleRect.anchorMax = panel.anchorMax;
        toggleRect.pivot = Vector2.right;
        toggleRect.sizeDelta = new Vector2(208, 40);
        var caption = toggle.GetComponentInChildren<Text>();
        toggle.onClick.AddListener(() =>
        {
            panel.gameObject.SetActive(!panel.gameObject.activeSelf);
            caption.text = panel.gameObject.activeSelf ? hide : "Показать эволюцию";
            remaining = 0;
        });
        var dot = UISprites.Rounded(128);
        var ring = UISprites.RoundedBorder(128, 54);
        string[] keys = { "Speed", "Radius", "Capacity", "Chance" };
        string[] names = { "Скорость", "Обзор", "Ёмкость", "Рождение" };
        for (int team = 0; team < 2; team++)
        {
            var group = new GameObject(team == 0 ? "Player" : "Enemy", typeof(RectTransform)).GetComponent<RectTransform>();
            group.SetParent(panel, false);
            Place(group, 142, 116 + team * 232, 284, 232);
            var tint = team == 0 ? VisualTokens.Ally : VisualTokens.Rival;
            Label(group, "Team", team == 0 ? "Игрок" : "Враг", 58, 18, 88, 18, tint, TextAnchor.MiddleLeft);
            Shape(group, "MeanKey", 121, 18, 9, 9, VisualTokens.UiPaper, dot);
            Label(group, "MeanKeyText", "Среднее", 160, 18, 66, 14, VisualTokens.UiPaper);
            Shape(group, "CellKey", 207, 18, 13, 13, Color.white, ring);
            Label(group, "CellKeyText", "Клетка", 244, 18, 56, 14, Color.white);
            for (int i = 0; i < 4; i++)
                rows[team * 4 + i] = new Scale(group, keys[i], names[i], i, dot, ring);
        }
        Shape(panel, "Divider", 142, 232, 256, 1, VisualTokens.FieldGrid);
    }

    public void Reset(Vector4 player, Vector4 enemy)
    {
        for (int i = 0; i < 4; i++)
        {
            rows[i].SetStart(player[i]);
            rows[i + 4].SetStart(enemy[i]);
        }
        remaining = 0;
        lastSelection = null;
    }

    public void Tick(float elapsed, List<Bacterium> cells, Bacterium selected)
    {
        bool narrow = canvas.rect.width < 836;
        panel.localScale = Vector3.one * (narrow ? .55f : 1f);
        panel.anchoredPosition = new Vector2(-24, narrow ? 302 : 0);
        toggleRect.localScale = Vector3.one * (narrow ? .75f : 1f);
        toggleRect.anchoredPosition = panel.anchoredPosition + Vector2.up * (panel.rect.height * panel.localScale.y / 2 + 6);
        if (!panel.gameObject.activeSelf) return;
        remaining -= elapsed;
        if (remaining > 0 && selected == lastSelection) return;
        remaining = .5f;
        lastSelection = selected;
        totals[0] = totals[1] = Vector4.zero;
        counts[0] = counts[1] = 0;
        int selectedTeam = -1;
        Vector4 current = default;
        foreach (var cell in cells)
        {
            if (cell.energy <= 0 || cell.animState == Bacterium.AnimState.Dying) continue;
            var traits = cell.PermanentTraits;
            var values = new Vector4(traits.speed, traits.radius, traits.capacity, cell.divisionChanceMax * 100);
            totals[cell.teamId] += values;
            counts[cell.teamId]++;
            if (cell == selected)
            {
                selectedTeam = cell.teamId;
                current = values;
            }
        }
        for (int team = 0; team < 2; team++)
        {
            var mean = totals[team] / Mathf.Max(1, counts[team]);
            for (int i = 0; i < 4; i++)
                rows[team * 4 + i].Show(counts[team] > 0, mean[i], team == selectedTeam, current[i]);
        }
    }

    sealed class Scale
    {
        readonly Text start, mean, selected;
        readonly Image dot;
        readonly RectTransform ring;
        readonly string suffix;
        float baseline;

        public Scale(Transform parent, string key, string title, int index, Sprite filled, Sprite outline)
        {
            suffix = index == 3 ? "%" : "";
            var row = new GameObject(key, typeof(RectTransform)).GetComponent<RectTransform>();
            row.SetParent(parent, false);
            Place(row, 142, 56 + index * 50, 284, 50);
            Label(row, "Name", title, 60, 15, 92, 16, VisualTokens.UiPaper, TextAnchor.MiddleLeft);
            start = Label(row, "Start", "", 61, 34, 94, 14, VisualTokens.UiPaperEdge, TextAnchor.MiddleLeft);
            Shape(row, "Track", 188, 25, 156, 3, VisualTokens.FieldGrid);
            Shape(row, "Baseline", 188, 25, 2, 13, VisualTokens.UiPaperEdge);
            dot = Shape(row, "Dot", 188, 25, 10, 10, Color.white, filled);
            ring = Shape(row, "Ring", 188, 25, 17, 17, Color.white, outline).rectTransform;
            mean = Label(row, "Mean", "", 188, 9, 88, 15, Color.white);
            selected = Label(row, "Selected", "", 188, 41, 88, 15, Color.white);
        }

        string Format(float value) => value.ToString("F2") + suffix;

        public void SetStart(float value)
        {
            baseline = value;
            start.text = "старт " + Format(value);
        }

        public void Show(bool alive, float average, bool inspecting, float value)
        {
            dot.gameObject.SetActive(alive);
            ring.gameObject.SetActive(inspecting);
            selected.gameObject.SetActive(inspecting);
            mean.text = alive ? Format(average) : "—";
            float delta = alive ? average - baseline : 0;
            mean.color = dot.color = Mathf.Abs(delta) < .005f ? VisualTokens.UiPaper :
                delta > 0 ? VisualTokens.Mint : VisualTokens.Rival;
            // Start at ±10% and expand both halves together for outliers.
            float span = Mathf.Max(Mathf.Max(.01f, baseline * .1f), Mathf.Abs(delta));
            if (inspecting) span = Mathf.Max(span, Mathf.Abs(value - baseline));
            Position(dot.rectTransform, mean, 188 + 78 * delta / span);
            if (!inspecting) return;
            selected.text = Format(value);
            Position(ring, selected, 188 + 78 * (value - baseline) / span);
        }

        static void Position(RectTransform marker, Text label, float x)
        {
            marker.anchoredPosition = new Vector2(x, -25);
            var rect = label.rectTransform;
            rect.anchoredPosition = new Vector2(Mathf.Clamp(x, 145, 232), rect.anchoredPosition.y);
        }
    }

    static void Place(RectTransform rect, float x, float y, float width, float height)
    {
        rect.anchorMin = rect.anchorMax = Vector2.up;
        rect.anchoredPosition = new Vector2(x, -y);
        rect.sizeDelta = new Vector2(width, height);
    }

    static Image Shape(Transform parent, string name, float x, float y, float w, float h, Color color, Sprite sprite = null)
    {
        var image = new GameObject(name, typeof(Image)).GetComponent<Image>();
        image.transform.SetParent(parent, false);
        image.raycastTarget = false;
        image.color = color;
        image.sprite = sprite;
        Place(image.rectTransform, x, y, w, h);
        return image;
    }

    static Text Label(Transform parent, string name, string value, float x, float y, float w, int size, Color color,
        TextAnchor alignment = TextAnchor.MiddleCenter)
    {
        var text = UiFactory.CreateLabel(parent, value, size, FontStyle.Bold, color, alignment, name, false);
        Place(text.rectTransform, x, y, w, 20);
        return text;
    }
}
