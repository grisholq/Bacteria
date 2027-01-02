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
    static readonly Color[] RunColors = {
        VisualTokens.Ally, new Color32(255, 206, 104, 255), new Color32(201, 170, 255, 255),
        VisualTokens.Mint, new Color32(255, 154, 198, 255)
    };

    static void TintRun(Button button, Color tint)
    {
        var focus = Color.Lerp(tint, Color.white, 0.45f);
        UiFactory.SetColors(button, tint, focus, Color.Lerp(tint, VisualTokens.FieldDeep, 0.18f), focus);
    }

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
        float panelWidth = Mathf.Clamp(900f * Screen.width / Mathf.Max(1, Screen.height) - 40, 980, 1280);
        scaler.referenceResolution = new Vector2(panelWidth + 40, 900);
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
        panel.rectTransform.sizeDelta = new Vector2(panelWidth, 850);

        // Local label in panel coordinates: y grows downward from the panel top.
        Text Label(Transform parent, string text, float x, float y, float width, float height, int font, Color color,
            bool right = false, string name = "Metric")
        {
            var label = UiFactory.CreateLabel(parent, text, font, FontStyle.Bold, color,
                right ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft, name, false);
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            var rect = label.rectTransform;
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.up;
            rect.sizeDelta = new Vector2(width, height);
            rect.anchoredPosition = new Vector2(x, -y);
            return label;
        }

        Label(panel.transform, "История замеров", 40, 32, 880, 40, 30, Color.white);

        string Date(BenchmarkResult r) => r.utcTicks > 0 && r.utcTicks <= DateTime.MaxValue.Ticks
            ? new DateTime(r.utcTicks, DateTimeKind.Utc).ToLocalTime().ToString("dd.MM.yy HH:mm", Inv) : "—";
        string Format(double v, int i) => v < 0 ? "—" :
            v.ToString(v >= 100000 ? "0.##E+0" : i == 10 ? "F0" : i >= 5 ? "F3" : "F1", Inv);
        string Pct(double? v) => !v.HasValue || double.IsInfinity(v.Value) ? "—" :
            v.Value.ToString(Math.Abs(v.Value) >= 10000 ? "+0.#E+0;-0.#E+0" : "+0.00;-0.00;0", Inv) + "%";
        double? Change(BenchmarkResult r, int i, bool average) =>
            r.values == null || (average ? r.mean : r.before) == null ? null : r.Change(i, average);
        Color DeltaColor(int i, double? delta) => !delta.HasValue || delta.Value == 0 ? Color.white
            : (i < 5 ? delta.Value > 0 : delta.Value < 0) ? VisualTokens.Mint : VisualTokens.Rival;

        void Clear(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                var child = parent.GetChild(i).gameObject;
                child.SetActive(false);
                if (Application.isPlaying) UnityEngine.Object.Destroy(child); else UnityEngine.Object.DestroyImmediate(child);
            }
        }

        var focusColor = Color.Lerp(VisualTokens.Surface, VisualTokens.Accent, 0.22f);
        var speedButtons = new Button[4];
        for (int s = 1; s <= 3; s++)
        {
            var btn = UiFactory.CreateButton(panel.transform, "HistorySpeed" + s, "×" + s,
                VisualTokens.Surface, VisualTokens.Accent, VisualTokens.Mint, tintBackground: false,
                radius: 8f, fontSize: 19, labelColor: Color.white);
            var rect = (RectTransform)btn.transform;
            rect.sizeDelta = new Vector2(130, 40);
            rect.anchoredPosition = new Vector2(40 + (s - 1) * 140 + 65 - panelWidth / 2, 425 - 100);
            speedButtons[s] = btn;
        }
        var errorLabel = Label(panel.transform, "", 40, 124, 880, 24, 16, VisualTokens.Rival, name: "HistoryError");

        var viewportGo = new GameObject("HistoryRows");
        viewportGo.transform.SetParent(panel.transform, false);
        var viewportRect = viewportGo.AddComponent<RectTransform>();
        viewportRect.sizeDelta = new Vector2(400, 470);
        viewportRect.anchoredPosition = new Vector2(240 - panelWidth / 2, 425 - 158 - 235);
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
        barRect.anchoredPosition = new Vector2(240 - panelWidth / 2 + 207, 425 - 158 - 235);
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
        var codes = new Dictionary<BenchmarkResult, string>();
        var histories = new BenchmarkHistory[4];
        var selected = new List<(int speed, BenchmarkResult run, Color tint)>();
        int Index(int speed, BenchmarkResult run) => selected.FindIndex(s => s.speed == speed && s.run == run);
        void SelectRun(int speed, BenchmarkResult run)
        {
            foreach (var tint in RunColors)
            {
                if (selected.Exists(s => s.tint == tint)) continue;
                selected.Add((speed, run, tint));
                return;
            }
        }
        int selectedSpeed = 0;
        var countLabel = Label(panel.transform, "", 480, 80, 300, 40, 20, VisualTokens.Mint);
        var reset = UiFactory.CreateButton(panel.transform, "HistoryReset", "Сбросить",
            VisualTokens.Surface, focusColor, VisualTokens.Accent, tintBackground: false);
        var resetRect = (RectTransform)reset.transform;
        resetRect.sizeDelta = new Vector2(150, 40);
        resetRect.anchoredPosition = new Vector2(panelWidth / 2 - 115, 325);
        reset.onClick.AddListener(() => { selected.Clear(); Render(); });

        void ShowDetail(BenchmarkResult entry)
        {
            if (entry == null)
            {
                Label(detail.transform, "Выберите замеры для сравнения", 480, 340, 550, 50, 20, Color.white);
                return;
            }
            Label(detail.transform, $"{codes[entry]} · ×{selected[0].speed} · {Date(entry)} · {entry.version}", 470, 158, panelWidth - 490, 30, 18, selected[0].tint);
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

        void Render()
        {
            Clear(detail.transform);
            countLabel.text = $"Выбрано {selected.Count} из 5";
            reset.interactable = selected.Count > 0;
            for (int i = 0; i < rowButtons.Count; i++)
            {
                int index = Index(selectedSpeed, histories[selectedSpeed].entries[i]);
                var button = rowButtons[i];
                button.interactable = index >= 0 || selected.Count < 5;
                var mark = button.transform.Find("Mark").GetComponent<Text>();
                mark.text = index < 0 ? "–" : (index + 1).ToString();
                mark.color = index < 0 ? VisualTokens.UiPaperEdge : VisualTokens.FieldDeep;
                button.transform.Find("RowText").GetComponent<Text>().color = index < 0 ? Color.white : VisualTokens.FieldDeep;
                if (index >= 0) TintRun(button, selected[index].tint);
                else UiFactory.SetColors(button, VisualTokens.Surface, focusColor, VisualTokens.Accent, focusColor, VisualTokens.Surface);
            }
            if (selected.Count < 2)
            {
                ShowDetail(selected.Count == 0 ? null : selected[0].run);
                return;
            }

            var table = detail.transform;
            var baseline = selected[0].run;
            Label(table, "Показатель", 470, 158, 195, 46, 17, VisualTokens.Ally);
            Label(table, "Нажмите заголовок,\nчтобы убрать замер", 470, 210, 195, 44, 14, VisualTokens.UiPaperEdge);
            const int stride = 116;
            var columns = new GameObject("ComparisonColumns", typeof(Image), typeof(RectMask2D), typeof(ScrollRect))
                .GetComponent<ScrollRect>();
            var viewport = (RectTransform)columns.transform;
            viewport.SetParent(table, false);
            viewport.anchorMin = viewport.anchorMax = viewport.pivot = Vector2.up;
            viewport.anchoredPosition = new Vector2(668, -158);
            viewport.sizeDelta = new Vector2(panelWidth - 700, 572);
            columns.GetComponent<Image>().color = new Color(1, 1, 1, 0.035f);
            columns.viewport = viewport;
            columns.vertical = false;
            columns.movementType = ScrollRect.MovementType.Clamped;
            columns.scrollSensitivity = 48;
            var data = new GameObject("Values", typeof(RectTransform)).GetComponent<RectTransform>();
            data.SetParent(viewport, false);
            data.anchorMin = data.anchorMax = data.pivot = Vector2.up;
            data.sizeDelta = new Vector2(selected.Count * stride, 572);
            columns.content = data;
            if (data.rect.width > viewport.rect.width)
            {
                var track = UnityEngine.Object.Instantiate(bar, table);
                track.name = "ColumnScroll";
                track.direction = Scrollbar.Direction.LeftToRight;
                var trackRect = (RectTransform)track.transform;
                trackRect.sizeDelta = new Vector2(viewport.rect.width, 16);
                trackRect.anchoredPosition = new Vector2(318, -319);
                track.handleRect.sizeDelta = Vector2.zero;
                track.targetGraphic = track.handleRect.GetComponent<Image>();
                columns.horizontalScrollbar = track;
                track.gameObject.SetActive(true);
            }
            for (int i = 0; i < BenchmarkResult.Labels.Length; i++)
                Label(table, BenchmarkResult.Labels[i], 470, 264 + i * 42, 195, 42, 16, Color.white);

            for (int j = 0; j < selected.Count; j++)
            {
                var item = selected[j];
                var run = item.run;
                int x = j * stride;
                int column = j;
                var header = UiFactory.CreateButton(data, "RemoveRun" + j,
                    $"{codes[run]}\n{(j == 0 ? "База " : "")}×{item.speed}   ×",
                    item.tint, focusColor, VisualTokens.Accent, tintBackground: false, fontSize: 15,
                    labelColor: VisualTokens.FieldDeep);
                TintRun(header, item.tint);
                var rect = (RectTransform)header.transform;
                rect.sizeDelta = new Vector2(112, 52);
                rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.up;
                rect.anchoredPosition = new Vector2(x + 2, 0);
                header.gameObject.AddComponent<HistoryScrollFocus>().scroll = columns;
                header.onClick.AddListener(() =>
                {
                    selected.RemoveAt(column);
                    Render();
                    EventSystem.current?.SetSelectedGameObject(reset.gameObject);
                });
                string mismatch = baseline.Mismatch(run);
                string warning = mismatch ?? (!baseline.CanCompare(9, run) ? "Другой источник памяти" : null);
                if (warning != null)
                    Label(data, warning, x + 4, 53, 109, 52, 13, VisualTokens.Rival).alignment = TextAnchor.MiddleCenter;
                for (int i = 0; i < BenchmarkResult.Labels.Length; i++)
                {
                    int y = 106 + i * 42;
                    Label(data, Format(run.values[i], i), x, y, 105, j == 0 ? 42 : 22, 16, Color.white, true);
                    if (j == 0) continue;
                    double? delta = mismatch == null && baseline.CanCompare(i, run)
                        ? BenchmarkResult.Percent(baseline.values[i], run.values[i]) : null;
                    Label(data, Pct(delta), x, y + 21, 105, 20, 14, DeltaColor(i, delta), true);
                }
            }
        }

        void Refresh(int speed)
        {
            bool first = selectedSpeed == 0;
            selectedSpeed = speed;

            for (int s = 1; s <= 3; s++)
            {
                bool active = s == speed;
                UiFactory.SetColors(speedButtons[s], active ? VisualTokens.Mint : VisualTokens.Surface,
                    active ? VisualTokens.Accent : focusColor, VisualTokens.Accent, active ? VisualTokens.Mint : focusColor);
                var t = speedButtons[s].GetComponentInChildren<Text>();
                if (t != null) t.color = active ? VisualTokens.Panel : Color.white;
                speedButtons[s].onClick.RemoveAllListeners();
                int captured = s;
                speedButtons[s].onClick.AddListener(() => Refresh(captured));
            }
            Clear(contentRect);
            rowButtons.Clear();
            var history = histories[speed] ??= load(speed) ?? new BenchmarkHistory();
            errorLabel.text = !string.IsNullOrEmpty(notice) && speed == initialSpeed ? notice : loadError(speed) ?? "";
            var entries = history.entries;
            // Resolve short-code collisions oldest first so inserting a new result keeps earlier names.
            var used = new HashSet<string>();
            for (int i = entries.Count - 1; i >= 0; i--)
            {
                string code = Code(entries[i]);
                string unique = code;
                for (int n = 2; !used.Add(unique); n++) unique = code + "-" + n;
                codes[entries[i]] = unique;
            }
            if (first && entries.Count > 0) SelectRun(speed, entries[0]);
            emptyLabel.rectTransform.gameObject.SetActive(entries.Count == 0);
            contentRect.sizeDelta = new Vector2(400, Math.Max(470, entries.Count * 62 + 8));
            scroll.verticalNormalizedPosition = 1f;
            for (int i = 0; i < entries.Count; i++)
            {
                var entry = entries[i];
                var row = new GameObject("HistoryRow" + i, typeof(Image), typeof(Button));
                row.transform.SetParent(contentRect, false);
                var img = row.GetComponent<Image>();
                img.color = Color.white;
                var rect = (RectTransform)row.transform;
                rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
                rect.pivot = new Vector2(0, 1);
                rect.sizeDelta = new Vector2(392, 56);
                rect.anchoredPosition = new Vector2(4, -6 - i * 62);
                var btn = row.GetComponent<Button>();
                btn.targetGraphic = img;
                row.AddComponent<HistoryScrollFocus>().scroll = scroll;
                void RowLabel(string text, string name, int x, int width)
                {
                    var label = UiFactory.CreateLabel(row.transform, text, 16, FontStyle.Bold, Color.white,
                        TextAnchor.MiddleLeft, name, false);
                    var lr = label.rectTransform;
                    lr.anchorMin = lr.anchorMax = lr.pivot = new Vector2(0, 1);
                    lr.sizeDelta = new Vector2(width, 56);
                    lr.anchoredPosition = new Vector2(x, 0);
                }
                RowLabel("", "Mark", 10, 22);
                string version = entry.version.StartsWith("v", StringComparison.OrdinalIgnoreCase)
                    ? entry.version : "v" + entry.version;
                RowLabel($"{codes[entry]} · {Date(entry)} · {version}", "RowText", 34, 354);
                btn.onClick.AddListener(() =>
                {
                    int index = Index(speed, entry);
                    if (index >= 0) selected.RemoveAt(index);
                    else SelectRun(speed, entry);
                    Render();
                });
                rowButtons.Add(btn);
            }
            Render();
            if (first) EventSystem.current?.SetSelectedGameObject(entries.Count > 0
                ? rowButtons[0].gameObject : speedButtons[speed].gameObject);
        }

        var close = UiFactory.CreateButton(panel.transform, "Close", "Вернуться в меню", VisualTokens.Mint,
            Color.white, VisualTokens.Accent, tintBackground: false, labelColor: VisualTokens.Panel);
        var closeRect = (RectTransform)close.transform;
        closeRect.sizeDelta = new Vector2(340, 56);
        closeRect.anchoredPosition = new Vector2(0, -375);
        close.onClick.AddListener(() => { if (Application.isPlaying) UnityEngine.Object.Destroy(root); else UnityEngine.Object.DestroyImmediate(root); menu.ShowMainMenu(); });

        Refresh(Mathf.Clamp(initialSpeed, 1, 3));
    }
}

// Keep keyboard focus visible without intercepting pointer drags from the parent ScrollRect.
sealed class HistoryScrollFocus : MonoBehaviour, ISelectHandler
{
    public ScrollRect scroll;

    public void OnSelect(BaseEventData eventData)
    {
        if (eventData is PointerEventData) return;
        var item = (RectTransform)transform;
        bool horizontal = scroll.horizontal;
        float extent = horizontal ? scroll.viewport.rect.width : scroll.viewport.rect.height;
        float start = horizontal ? item.anchoredPosition.x : -item.anchoredPosition.y;
        float end = start + (horizontal ? item.rect.width : item.rect.height);
        var pos = scroll.content.anchoredPosition;
        if (horizontal) pos.x = -Mathf.Clamp(-pos.x, end - extent, start);
        else pos.y = Mathf.Clamp(pos.y, end - extent, start);
        scroll.StopMovement();
        scroll.content.anchoredPosition = pos;
    }
}
