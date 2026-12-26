using UnityEngine;
using UnityEngine.UI;

/// <summary>Pause followed by the five speeds in ascending order.</summary>
public sealed class BacteriaSimulationSpeedSystem
{
    private readonly BacteriaSimulationSpeedState state = new BacteriaSimulationSpeedState();
    private readonly Button[] buttons = new Button[BacteriaSimulationSpeedState.Multipliers.Length + 1];
    private readonly GameObject[] outlines;
    private readonly RectTransform row;
    private readonly RectTransform canvas;
    private bool benchmark;

    public float Multiplier => state.Multiplier;
    public bool Paused => state.Paused;

    public BacteriaSimulationSpeedSystem(Transform parent)
    {
        canvas = (RectTransform)parent;
        row = new GameObject("SimulationSpeedButtons", typeof(RectTransform)).GetComponent<RectTransform>();
        row.SetParent(parent, false);
        row.anchorMin = row.anchorMax = row.pivot = Vector2.right;
        row.sizeDelta = new Vector2(360, 46);
        var layout = row.gameObject.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 6;
        layout.childControlWidth = layout.childControlHeight = true;
        layout.childForceExpandWidth = layout.childForceExpandHeight = true;

        outlines = new GameObject[buttons.Length];
        var border = UISprites.RoundedBorder(8, 3);
        for (int i = 0; i < buttons.Length; i++)
        {
            int index = i;
            string label = i == 0 ? "Пауза" : BacteriaSimulationSpeedState.Labels[i - 1];
            var button = UiFactory.CreateButton(row, i == 0 ? "PauseButton" : label + "SpeedButton",
                label, VisualTokens.Panel, VisualTokens.Surface, VisualTokens.Panel, tintBackground: false);
            buttons[i] = button;
            button.onClick.AddListener(() => Choose(index));

            var icon = new GameObject("Icon", typeof(Image)).GetComponent<Image>();
            icon.transform.SetParent(button.transform, false);
            icon.raycastTarget = false;
            icon.sprite = UISprites.Playback(i);
            icon.rectTransform.sizeDelta = new Vector2(36, 24);

            var outline = new GameObject("Active", typeof(Image)).GetComponent<Image>();
            outline.transform.SetParent(button.transform, false);
            outline.sprite = border;
            outline.type = Image.Type.Sliced;
            outline.color = VisualTokens.Mint;
            outline.raycastTarget = false;
            UiFactory.StretchFull(outline.rectTransform);
            outlines[i] = outline.gameObject;

            var hint = button.GetComponentInChildren<Text>(true);
            hint.rectTransform.anchorMin = hint.rectTransform.anchorMax = new Vector2(0.5f, 1);
            hint.rectTransform.sizeDelta = new Vector2(78, 28);
            hint.rectTransform.anchoredPosition = new Vector2(0, 20);
            hint.gameObject.AddComponent<Outline>().effectColor = VisualTokens.Panel;
            button.gameObject.AddComponent<PlaybackHint>().Initialize(hint.gameObject);
        }
        SetVisible(true);
        RefreshButtons();
    }

    public void ApplyToTimeScale() => Time.timeScale = state.TimeScale;

    public void SetBenchmarkSpeed(int speed)
    {
        benchmark = true;
        state.SetSpeed(speed);
        for (int i = 0; i < 3; i++) buttons[i].gameObject.SetActive(false);
        row.sizeDelta = new Vector2(177, 46);
        RefreshButtons();
    }

    public void Reset()
    {
        benchmark = false;
        for (int i = 0; i < 3; i++) buttons[i].gameObject.SetActive(true);
        row.sizeDelta = new Vector2(360, 46);
        state.Reset();
        ApplyToTimeScale();
        RefreshButtons();
    }

    public void SetVisible(bool visible)
    {
        if (row.gameObject.activeSelf != visible) row.gameObject.SetActive(visible);
        // Leave room for the 404 x 440 inspection panel on portrait screens.
        if (visible) row.anchoredPosition = new Vector2(-24, canvas.rect.width < 836 ? 480 : 62);
    }

    private void Choose(int index)
    {
        if (index == 0) state.TogglePause();
        else state.SetSpeed(BacteriaSimulationSpeedState.Multipliers[index - 1]);
        if (!benchmark) ApplyToTimeScale();
        RefreshButtons();
    }

    private void RefreshButtons()
    {
        Color active = new Color(0.04f, 0.42f, 0.36f);
        Color highlighted = new Color(0.24f, 0.40f, 0.55f);
        for (int i = 0; i < buttons.Length; i++)
        {
            bool current = i == 0 ? state.Paused : state.IsActiveSpeed(i - 1);
            outlines[i].SetActive(current);
            UiFactory.SetColors(buttons[i], current ? active : VisualTokens.Panel,
                highlighted, VisualTokens.Surface, current ? active : highlighted);
        }
    }
}
