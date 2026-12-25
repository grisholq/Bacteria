using UnityEngine;
using UnityEngine.UI;

/// <summary>HUD buttons and time-scale control for simulation speed and pause.</summary>
public sealed class BacteriaSimulationSpeedSystem
{
    private readonly BacteriaSimulationSpeedState state = new BacteriaSimulationSpeedState();
    private readonly Button[] buttons = new Button[BacteriaSimulationSpeedState.Multipliers.Length + 1];
    private Button pauseButton;

    public float Multiplier => state.Multiplier;
    public bool Paused => state.Paused;

    public BacteriaSimulationSpeedSystem(Transform parent)
    {
        CreateUi(parent);
        RefreshButtons();
    }

    public void ApplyToTimeScale()
    {
        Time.timeScale = state.TimeScale;
    }

    public void Reset()
    {
        state.Reset();
        RefreshButtons();
        Time.timeScale = state.TimeScale;
    }

    public void SetVisible(bool visible)
    {
        for (int i = 0; i < buttons.Length; i++)
            buttons[i].gameObject.SetActive(visible);
    }

    private void SetSpeed(float value)
    {
        state.SetSpeed(value);
        ApplyToTimeScale();
        RefreshButtons();
    }

    private void TogglePause()
    {
        state.TogglePause();
        ApplyToTimeScale();
        RefreshButtons();
    }

    private void RefreshButtons()
    {
        Color normal = VisualTokens.Panel;
        Color active = new Color(0.04f, 0.42f, 0.36f);
        Color highlighted = new Color(0.24f, 0.40f, 0.55f, 1f);
        Color pressed = new Color(0.12f, 0.20f, 0.28f, 1f);

        for (int i = 0; i < buttons.Length - 1; i++)
        {
            bool current = state.IsActiveSpeed(i);
            buttons[i].GetComponentInChildren<Text>(true).text = current
                ? "• " + BacteriaSimulationSpeedState.Labels[i] : BacteriaSimulationSpeedState.Labels[i];
            UiFactory.SetColors(buttons[i], current ? active : normal,
                highlighted, pressed, current ? active : highlighted, new Color(0.3f, 0.3f, 0.3f, 0.6f));
        }

        pauseButton.GetComponentInChildren<Text>(true).text = state.Paused ? "• Пауза" : "Пауза";
        UiFactory.SetColors(pauseButton, state.Paused ? active : normal,
            highlighted, pressed, state.Paused ? active : highlighted, new Color(0.3f, 0.3f, 0.3f, 0.6f));
    }

    private void CreateUi(Transform parent)
    {
        GameObject row = new GameObject("SimulationSpeedButtons");
        row.transform.SetParent(parent, false);
        RectTransform rect = row.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(1f, 0f);
        rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(1f, 0f);
        rect.anchoredPosition = new Vector2(-24f, 62f); // above version label at bottom-right
        rect.sizeDelta = new Vector2(360f, 35f);

        HorizontalLayoutGroup layout = row.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 6f;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = true;

        for (int i = 0; i < buttons.Length - 1; i++)
        {
            string label = BacteriaSimulationSpeedState.Labels[i];
            Button button = UiFactory.CreateButton(row.transform, label + "SpeedButton", label,
                new Color(0.16f, 0.25f, 0.34f, 1f), new Color(0.24f, 0.40f, 0.55f, 1f),
                new Color(0.12f, 0.20f, 0.28f, 1f), new Color(0.3f, 0.3f, 0.3f, 0.6f), tintBackground: false, fontSize: 15);
            float speed = BacteriaSimulationSpeedState.Multipliers[i];
            button.onClick.AddListener(() => SetSpeed(speed));
            buttons[i] = button;
        }

        pauseButton = UiFactory.CreateButton(row.transform, "PauseButton", "Пауза",
            new Color(0.16f, 0.25f, 0.34f, 1f), new Color(0.24f, 0.40f, 0.55f, 1f),
            new Color(0.12f, 0.20f, 0.28f, 1f), new Color(0.3f, 0.3f, 0.3f, 0.6f), tintBackground: false, fontSize: 15);
        pauseButton.onClick.AddListener(TogglePause);
        buttons[buttons.Length - 1] = pauseButton;
    }
}
