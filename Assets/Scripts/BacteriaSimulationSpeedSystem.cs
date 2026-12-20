using UnityEngine;
using UnityEngine.UI;

/// <summary>HUD buttons and time-scale control for simulation speed.</summary>
public sealed class BacteriaSimulationSpeedSystem
{
    private static readonly float[] Multipliers = { 1f, 2f, 3f };
    private static readonly string[] Labels = { "▶", "▶▶", "▶▶▶" };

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
        Color normal = new Color(0.16f, 0.25f, 0.34f, 1f);
        Color active = new Color(0.20f, 0.50f, 0.76f, 1f);
        Color highlighted = new Color(0.24f, 0.40f, 0.55f, 1f);
        Color pressed = new Color(0.12f, 0.20f, 0.28f, 1f);

        for (int i = 0; i < buttons.Length; i++)
            SetButtonColors(buttons[i], Mathf.Approximately(Multipliers[i], multiplier) ? active : normal,
                highlighted, pressed);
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
            Button button = CreateButton(row.transform, Labels[i]);
            float speed = Multipliers[i];
            button.onClick.AddListener(() => SetSpeed(speed));
            buttons[i] = button;
        }
    }

    private static Button CreateButton(Transform parent, string label)
    {
        GameObject go = new GameObject(label + "SpeedButton");
        go.transform.SetParent(parent, false);

        Image background = go.AddComponent<Image>();
        background.sprite = UISprites.Rounded(8f);
        background.type = Image.Type.Sliced;

        Button button = go.AddComponent<Button>();
        button.targetGraphic = background;

        LayoutElement element = go.AddComponent<LayoutElement>();
        element.minHeight = 38f;
        element.preferredHeight = 38f;
        element.flexibleWidth = 1f;

        GameObject labelGo = new GameObject("Label");
        labelGo.transform.SetParent(go.transform, false);
        Text text = labelGo.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 18;
        text.fontStyle = FontStyle.Bold;
        text.color = new Color(0.98f, 0.99f, 1f, 1f);
        text.alignment = TextAnchor.MiddleCenter;
        text.text = label;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.supportRichText = false;
        text.raycastTarget = false;

        RectTransform textRect = labelGo.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        return button;
    }

    private static void SetButtonColors(Button button, Color normal, Color highlighted, Color pressed)
    {
        ColorBlock colors = button.colors;
        colors.normalColor = normal;
        colors.highlightedColor = highlighted;
        colors.pressedColor = pressed;
        colors.selectedColor = highlighted;
        colors.disabledColor = new Color(0.3f, 0.3f, 0.3f, 0.6f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.08f;
        button.colors = colors;
    }
}
