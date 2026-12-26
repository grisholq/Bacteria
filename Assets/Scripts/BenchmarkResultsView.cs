using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class BenchmarkResultsView
{
    public static void Show(StartScreen menu, BenchmarkResult result, BenchmarkResult baseline, string warning, int speed)
    {
        menu.Hide();
        var root = new GameObject("BenchmarkResults", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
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
        var panel = new GameObject("Report", typeof(Image)).GetComponent<Image>();
        panel.transform.SetParent(root.transform, false);
        panel.sprite = UISprites.Rounded(18);
        panel.type = Image.Type.Sliced;
        panel.color = VisualTokens.Panel;
        panel.rectTransform.sizeDelta = new Vector2(960, 786);

        void Label(string text, float x, float y, float width, int font, Color color, bool right = false)
        {
            var label = UiFactory.CreateLabel(panel.transform, text, font, FontStyle.Bold, color,
                right ? TextAnchor.MiddleRight : TextAnchor.MiddleLeft, "Metric", false);
            label.rectTransform.sizeDelta = new Vector2(width, 40);
            label.rectTransform.anchoredPosition = new Vector2(x + width / 2 - 480, 393 - y);
        }

        Label($"Результаты теста производительности   ×{speed}", 40, 52, 880, 30, Color.white);
        Label(warning ?? (baseline.version == result.version ? "Повторный замер этой сборки" : "Сравнение с предыдущей сборкой"),
            40, 99, 880, 19, warning != null && baseline != null ? VisualTokens.Rival : VisualTokens.Mint);
        Label("Показатель", 40, 155, 345, 19, VisualTokens.Ally);
        Label(baseline == null ? "Ранее" : "Было · " + baseline.version, 390, 155, 170, 18, VisualTokens.Ally, true);
        Label("Сейчас · " + result.version, 570, 155, 190, 18, VisualTokens.Mint, true);
        Label("Разница", 770, 155, 150, 18, VisualTokens.Ally, true);
        for (int i = 0; i < result.values.Length; i++)
        {
            int y = 204 + 42 * i;
            double before = baseline?.values[i] ?? -1;
            double now = result.values[i];
            string Format(double v) => v < 0 ? "—" : v.ToString(i == 10 ? "F0" : i >= 5 ? "F3" : "F1");
            Label(BenchmarkResult.Labels[i], 40, y, 350, 18, Color.white);
            Label(Format(before), 390, y, 170, 19, VisualTokens.UiPaperEdge, true);
            Label(Format(now), 570, y, 190, 19, Color.white, true);
            double? delta = warning == null && result.CanCompare(i, baseline) ? BenchmarkResult.Percent(before, now) : null;
            bool improved = i < 5 ? now > before : now < before;
            Label(delta.HasValue ? delta.Value.ToString("+0.00;-0.00;0") + "%" : "—", 770, y, 150, 18,
                !delta.HasValue || now == before ? Color.white : improved ? VisualTokens.Mint : VisualTokens.Rival, true);
        }

        var close = UiFactory.CreateButton(panel.transform, "Close", "Вернуться в меню", VisualTokens.Mint,
            Color.white, VisualTokens.Accent, tintBackground: false, labelColor: VisualTokens.Panel);
        var rect = (RectTransform)close.transform;
        rect.sizeDelta = new Vector2(340, 56);
        rect.anchoredPosition = new Vector2(0, -327);
        close.onClick.AddListener(() => { Object.Destroy(root); menu.Show(); });
        EventSystem.current?.SetSelectedGameObject(close.gameObject);
    }
}
