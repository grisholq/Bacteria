using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class BenchmarkResultsView
{
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    static readonly string[] Names = { "Кедр", "Сокол", "Атлас", "Маяк", "Ирис", "Лис", "Орион", "Риф" };

    static string Code(BenchmarkResult run)
    {
        uint id = (uint)run.utcTicks.GetHashCode();
        foreach (char c in run.version) id = unchecked(id * 31 + c);
        return $"{Names[id % Names.Length]}-{id / Names.Length % 10000:D4}";
    }

    public static void OpenHistory(StartScreen menu) =>
        ShowHistory(menu, BenchmarkHistoryStore.LastSpeedOrDefault(
            Application.persistentDataPath, false, Application.isEditor));

    public static void ShowHistory(StartScreen menu, int initialSpeed,
        Func<int, BenchmarkHistory> load = null, Func<int, string> loadError = null, string notice = null)
    {
        if (load == null)
        {
            var errors = new Dictionary<int, string>();
            load = speed =>
            {
                var history = BenchmarkHistoryStore.Load(Path.Combine(Application.persistentDataPath,
                    BenchmarkProfile.HistoryFile(speed, false, Application.isEditor)), out string error);
                if (error != null) errors[speed] = error;
                return history;
            };
            loadError ??= speed => errors.TryGetValue(speed, out string e) ? e : null;
        }
        loadError ??= _ => null;

        menu.Hide();
        var root = new GameObject("BenchmarkHistory", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 110;
        var scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 900);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        var dim = new GameObject("Overlay", typeof(Image)).GetComponent<Image>();
        dim.transform.SetParent(root.transform, false);
        UiFactory.StretchFull(dim.rectTransform);
        dim.color = new Color(0, 0.03f, 0.06f, 0.68f);
        var panel = new GameObject("Panel", typeof(Image)).GetComponent<Image>();
        panel.transform.SetParent(root.transform, false);
        panel.sprite = UISprites.Rounded(18);
        panel.type = Image.Type.Sliced;
        panel.color = VisualTokens.Panel;
        panel.rectTransform.sizeDelta = new Vector2(960, 786);

        // Local label in panel coordinates: y grows downward from the panel top.
        Text Label(Transform parent, string text, float x, float y, float width, float height, int font, Color color,
            bool right = false, string name = "Metric")
        {
            var label = UiFactory.CreateLabel(parent, text, font, FontStyle.Bold, color,
                right ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft, name, false);
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            var rect = label.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(x + width / 2 - 480, 393 - y - height / 2);
            return label;
        }

        Label(panel.transform, "История замеров", 40, 32, 880, 40, 30, Color.white);

        string Date(BenchmarkResult r) => r.utcTicks > 0
            ? new DateTime(r.utcTicks, DateTimeKind.Utc).ToLocalTime().ToString("dd.MM.yy HH:mm", Inv) : "—";
        string Format(double v, int i) => v < 0 ? "—" : v.ToString(i == 10 ? "F0" : i >= 5 ? "F3" : "F1", Inv);
        string Pct(double? v) => v.HasValue ? v.Value.ToString("+0.00;-0.00;0", Inv) + "%" : "—";
        double? Change(BenchmarkResult r, int i, bool average) =>
            r.values == null || (average ? r.mean : r.before) == null ? null : r.Change(i, average);
        Color DeltaColor(int i, double? delta) => !delta.HasValue || delta.Value == 0 ? Color.white
            : (i < 5 ? delta.Value > 0 : delta.Value < 0) ? VisualTokens.Mint : VisualTokens.Rival;

        void Clear(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                var child = parent.GetChild(i).gameObject;
                if (Application.isPlaying) UnityEngine.Object.Destroy(child); else UnityEngine.Object.DestroyImmediate(child);
            }
        }

        var speedButtons = new Button[4];
        for (int s = 1; s <= 3; s++)
        {
            var btn = UiFactory.CreateButton(panel.transform, "HistorySpeed" + s, "×" + s,
                VisualTokens.Surface, VisualTokens.Accent, VisualTokens.Mint, tintBackground: false,
                radius: 8f, fontSize: 19, labelColor: Color.white);
            var rect = (RectTransform)btn.transform;
            rect.sizeDelta = new Vector2(130, 40);
            rect.anchoredPosition = new Vector2(40 + (s - 1) * 140 + 65 - 480, 393 - 100);
            speedButtons[s] = btn;
        }
        var errorLabel = Label(panel.transform, "", 40, 124, 880, 24, 16, VisualTokens.Rival, name: "HistoryError");

        var viewportGo = new GameObject("HistoryRows");
        viewportGo.transform.SetParent(panel.transform, false);
        var viewportRect = viewportGo.AddComponent<RectTransform>();
        viewportRect.sizeDelta = new Vector2(400, 470);
        viewportRect.anchoredPosition = new Vector2(-240, 393 - 158 - 235);
        viewportGo.AddComponent<Image>().color = new Color(1, 1, 1, 0.04f);
        viewportGo.AddComponent<RectMask2D>();
        var contentGo = new GameObject("Content");
        contentGo.transform.SetParent(viewportGo.transform, false);
        var contentRect = contentGo.AddComponent<RectTransform>();
        contentRect.anchorMin = contentRect.anchorMax = new Vector2(0, 1);
        contentRect.pivot = new Vector2(0, 1);
        contentRect.sizeDelta = new Vector2(400, 470);
        var scroll = viewportGo.AddComponent<ScrollRect>();
        scroll.vertical = true;
        scroll.horizontal = false;
        scroll.content = contentRect;
        scroll.viewport = viewportRect;

        var barGo = new GameObject("HistoryScrollbar");
        barGo.transform.SetParent(panel.transform, false);
        var barRect = barGo.AddComponent<RectTransform>();
        barRect.sizeDelta = new Vector2(14, 470);
        barRect.anchoredPosition = new Vector2(-240 + 207, 393 - 158 - 235);
        barGo.AddComponent<Image>().color = VisualTokens.Surface;
        var handleGo = new GameObject("Handle");
        handleGo.transform.SetParent(barGo.transform, false);
        var handleRect = handleGo.AddComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(10, 60);
        handleGo.AddComponent<Image>().color = VisualTokens.Mint;
        var bar = barGo.AddComponent<Scrollbar>();
        bar.direction = Scrollbar.Direction.BottomToTop;
        bar.handleRect = handleRect;
        scroll.verticalScrollbar = bar;
        scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHide;

        var emptyLabel = Label(panel.transform, "На этой скорости ещё нет замеров", 40, 360, 400, 30, 18,
            VisualTokens.UiPaperEdge, name: "HistoryEmpty");
        emptyLabel.rectTransform.gameObject.SetActive(false);

        var detail = new GameObject("HistoryDetail", typeof(RectTransform));
        detail.transform.SetParent(panel.transform, false);
        UiFactory.StretchFull(detail.GetComponent<RectTransform>());

        var rowButtons = new List<Button>();
        var rowImages = new List<Image>();
        int selectedSpeed = initialSpeed, selectedRow = -1;

        void ShowDetail(BenchmarkResult entry)
        {
            Clear(detail.transform);
            if (entry == null) return;
            Label(detail.transform, $"{Date(entry)} · версия {entry.version}", 470, 158, 450, 30, 20, Color.white);
            if (!string.IsNullOrEmpty(entry.warning))
                Label(detail.transform, entry.warning, 470, 192, 450, 24, 16, VisualTokens.Rival, name: "DetailWarning");
            Label(detail.transform, "Показатель", 470, 222, 175, 24, 15, VisualTokens.Ally);
            Label(detail.transform, "Значение", 648, 222, 82, 24, 15, VisualTokens.Ally, true);
            Label(detail.transform, "К пред.", 733, 222, 85, 24, 15, VisualTokens.Ally, true);
            Label(detail.transform, "К сред.", 821, 222, 99, 24, 15, VisualTokens.Ally, true);
            for (int i = 0; i < BenchmarkResult.Labels.Length; i++)
            {
                int y = 252 + 34 * i;
                double now = entry.values == null ? -1 : entry.values[i];
                var prev = Change(entry, i, false);
                var mean = Change(entry, i, true);
                Label(detail.transform, BenchmarkResult.Labels[i], 470, y, 175, 26, 15, Color.white);
                Label(detail.transform, Format(now, i), 648, y, 82, 26, 15, Color.white, true);
                Label(detail.transform, Pct(prev), 733, y, 85, 26, 15, DeltaColor(i, prev), true);
                int count = entry.counts != null && i < entry.counts.Length ? entry.counts[i] : 0;
                Label(detail.transform, mean.HasValue ? Pct(mean) + (count > 0 ? $" ({count})" : "") : "—",
                    821, y, 99, 26, 15, DeltaColor(i, mean), true);
            }
        }

        void Refresh(int speed)
        {
            selectedSpeed = speed;
            selectedRow = -1;
            for (int s = 1; s <= 3; s++)
            {
                bool active = s == speed;
                UiFactory.SetColors(speedButtons[s], active ? VisualTokens.Mint : VisualTokens.Surface,
                    VisualTokens.Accent, VisualTokens.Accent, VisualTokens.Accent);
                var t = speedButtons[s].GetComponentInChildren<Text>();
                if (t != null) t.color = active ? VisualTokens.Panel : Color.white;
                speedButtons[s].onClick.RemoveAllListeners();
                int captured = s;
                speedButtons[s].onClick.AddListener(() => Refresh(captured));
            }
            Clear(contentRect);
            rowButtons.Clear();
            rowImages.Clear();
            var history = load(speed) ?? new BenchmarkHistory();
            errorLabel.text = !string.IsNullOrEmpty(notice) && speed == initialSpeed ? notice : loadError(speed) ?? "";
            var entries = history.entries;
            emptyLabel.rectTransform.gameObject.SetActive(entries.Count == 0);
            contentRect.sizeDelta = new Vector2(400, Math.Max(470, entries.Count * 62 + 8));
            scroll.verticalNormalizedPosition = 1f;
            for (int i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                var row = new GameObject("HistoryRow" + i, typeof(Image), typeof(Button));
                row.transform.SetParent(contentRect, false);
                var img = row.GetComponent<Image>();
                img.color = VisualTokens.Surface;
                var rect = (RectTransform)row.transform;
                rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
                rect.pivot = new Vector2(0, 1);
                rect.sizeDelta = new Vector2(392, 56);
                rect.anchoredPosition = new Vector2(4, -6 - i * 62);
                var btn = row.GetComponent<Button>();
                btn.targetGraphic = img;
                UiFactory.SetColors(btn, VisualTokens.Surface, VisualTokens.FieldLit, VisualTokens.Accent, VisualTokens.FieldLit);
                void RowLabel(string text, float x, float y, int font, Color color)
                {
                    var label = UiFactory.CreateLabel(row.transform, text, font, FontStyle.Bold, color,
                        TextAnchor.MiddleLeft, "RowText", false);
                    var lr = label.rectTransform;
                    lr.anchorMin = lr.anchorMax = new Vector2(0, 1);
                    lr.pivot = new Vector2(0, 1);
                    lr.sizeDelta = new Vector2(372, 24);
                    lr.anchoredPosition = new Vector2(x, -y);
                }
                string version = entry.version.StartsWith("v", StringComparison.OrdinalIgnoreCase)
                    ? entry.version : "v" + entry.version;
                RowLabel($"{Code(entry)} · {Date(entry)} · {version}", 10, 16, 16, Color.white);
                int index = i;
                btn.onClick.AddListener(() =>
                {
                    selectedRow = index;
                    for (int j = 0; j < rowImages.Count; j++)
                        rowImages[j].color = j == index ? VisualTokens.FieldLit : VisualTokens.Surface;
                    ShowDetail(entry);
                });
                rowButtons.Add(btn);
                rowImages.Add(img);
            }
            if (entries.Count > 0)
            {
                selectedRow = 0;
                rowImages[0].color = VisualTokens.FieldLit;
                ShowDetail(entries[0]);
                EventSystem.current?.SetSelectedGameObject(rowButtons[0].gameObject);
            }
            else ShowDetail(null);
        }

        var close = UiFactory.CreateButton(panel.transform, "Close", "Вернуться в меню", VisualTokens.Mint,
            Color.white, VisualTokens.Accent, tintBackground: false, labelColor: VisualTokens.Panel);
        var closeRect = (RectTransform)close.transform;
        closeRect.sizeDelta = new Vector2(340, 56);
        closeRect.anchoredPosition = new Vector2(0, -327);
        close.onClick.AddListener(() => { if (Application.isPlaying) UnityEngine.Object.Destroy(root); else UnityEngine.Object.DestroyImmediate(root); menu.Show(); });

        Refresh(Mathf.Clamp(initialSpeed, 1, 3));
    }
}
