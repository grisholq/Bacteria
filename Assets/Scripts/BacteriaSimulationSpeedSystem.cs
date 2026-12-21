using UnityEngine;
using UnityEngine.UI;

/// <summary>HUD buttons and time-scale control for simulation speed.</summary>
public sealed class BacteriaSimulationSpeedSystem
{
    private static readonly float[] Multipliers = { 1f, 2f, 3f };
    private static readonly string[] Labels = { "1×", "2×", "3×" };

    private readonly Button[] buttons = new Button[3];
    private float multiplier = 1f;

    public float Multiplier => multiplier;

    public BacteriaSimulationSpeedSystem(Transform parent)
    {
        CreateUi(parent);
        RefreshButtons();
    }

    public void ApplyToTimeScale()
    {
        Time.timeScale = multiplier;
    }

    public void Reset()
    {
        multiplier = 1f;
        RefreshButtons();
        Time.timeScale = 1f;
    }

    public void SetVisible(bool visible)
    {
        for (int i = 0; i < buttons.Length; i++)
            buttons[i].gameObject.SetActive(visible);
    }

    private void SetSpeed(float value)
    {
        multiplier = value;
        Time.timeScale = multiplier;
        RefreshButtons();
    }

    private void RefreshButtons()
    {
        Color normal = VisualTokens.Panel;
        Color active = new Color(0.04f, 0.42f, 0.36f);
        Color highlighted = new Color(0.24f, 0.40f, 0.55f, 1f);
        Color pressed = new Color(0.12f, 0.20f, 0.28f, 1f);

        for (int i = 0; i < buttons.Length; i++)
        {
            bool current = Mathf.Approximately(Multipliers[i], multiplier);
            buttons[i].GetComponentInChildren<Text>(true).text = current ? "• " + Labels[i] : Labels[i];
            UiFactory.SetColors(buttons[i], current ? active : normal,
                highlighted, pressed, current ? active : highlighted, new Color(0.3f, 0.3f, 0.3f, 0.6f));
        }
    }

    private void CreateUi(Transform parent)
    {
        GameObject row = new GameObject("SimulationSpeedButtons");
        row.transform.SetParent(parent, false);
        RectTransform rect = row.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = new Vector2(24f, -24f);
        rect.sizeDelta = new Vector2(210f, 44f);

        HorizontalLayoutGroup layout = row.AddComponent<HorizontalLayoutGroup>();
        layout.spacing = 6f;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = true;

        for (int i = 0; i < buttons.Length; i++)
        {
            Button button = UiFactory.CreateButton(row.transform, Labels[i] + "SpeedButton", Labels[i],
                new Color(0.16f, 0.25f, 0.34f, 1f), new Color(0.24f, 0.40f, 0.55f, 1f),
                new Color(0.12f, 0.20f, 0.28f, 1f), new Color(0.3f, 0.3f, 0.3f, 0.6f), tintBackground: false);
            float speed = Multipliers[i];
            button.onClick.AddListener(() => SetSpeed(speed));
            buttons[i] = button;
        }
    }
}
