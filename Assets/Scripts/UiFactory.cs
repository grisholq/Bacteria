using UnityEngine;
using UnityEngine.UI;

/// <summary>Shared uGUI construction helpers.</summary>
public static class UiFactory
{
    public static void CreateVersionLabel(Transform parent)
    {
        Text label = CreateLabel(parent, "v" + Application.version, 18, FontStyle.Bold,
            Color.white, TextAnchor.LowerRight, "VersionLabel", false);
        label.gameObject.AddComponent<Outline>().effectColor = VisualTokens.Panel;
        RectTransform rect = label.rectTransform;
        rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.right;
        rect.anchoredPosition = new Vector2(-28f, 24f);
        rect.sizeDelta = new Vector2(140f, 28f);
    }

    public static Text CreateLabel(Transform parent, string text, int fontSize, FontStyle style, Color color,
        TextAnchor alignment, string name = "Label", bool addLayoutElement = true)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);
        Text label = go.AddComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = fontSize;
        label.fontStyle = style;
        label.color = color;
        label.alignment = alignment;
        label.text = text;
        label.horizontalOverflow = HorizontalWrapMode.Wrap;
        label.verticalOverflow = VerticalWrapMode.Overflow;
        label.supportRichText = false;
        label.raycastTarget = false;

        if (addLayoutElement)
        {
            LayoutElement le = go.AddComponent<LayoutElement>();
            le.minHeight = fontSize + 8;
            le.flexibleWidth = 1f;
        }

        return label;
    }

    public static Button CreateButton(Transform parent, string name, string label, Color normal,
        Color highlighted, Color pressed, Color? disabled = null, bool tintBackground = true,
        float radius = 8f, int fontSize = 18, Color? labelColor = null)
    {
        GameObject go = new GameObject(name);
        go.transform.SetParent(parent, false);

        Image background = go.AddComponent<Image>();
        background.sprite = UISprites.Rounded(radius);
        background.type = Image.Type.Sliced;
        if (tintBackground) background.color = normal;

        Button button = go.AddComponent<Button>();
        button.targetGraphic = background;

        LayoutElement le = go.AddComponent<LayoutElement>();
        le.minHeight = 38f;
        le.preferredHeight = 38f;
        le.flexibleWidth = 1f;

        Text text = CreateLabel(go.transform, label, fontSize, FontStyle.Bold,
            labelColor ?? new Color(0.98f, 0.99f, 1f, 1f), TextAnchor.MiddleCenter, "Label", false);
        StretchFull(text.rectTransform);

        SetColors(button, normal, highlighted, pressed, highlighted, disabled);
        return button;
    }

    public static void StatIcon(Transform parent, string label, Color color)
    {
        var icon = new GameObject("Icon", typeof(Image)).GetComponent<Image>();
        icon.transform.SetParent(parent, false);
        icon.sprite = UISprites.Stat(label);
        icon.color = color;
        icon.raycastTarget = false;
        var size = icon.gameObject.AddComponent<LayoutElement>();
        size.preferredHeight = size.preferredWidth = 32;
        size.minHeight = size.minWidth = 32;
    }

    public static void StretchFull(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    public static void SetColors(Selectable selectable, Color normal, Color highlighted, Color pressed,
        Color selected, Color? disabled = null)
    {
        ColorBlock colors = selectable.colors;
        colors.normalColor = normal;
        colors.highlightedColor = highlighted;
        colors.pressedColor = pressed;
        colors.selectedColor = selected;
        if (disabled.HasValue) colors.disabledColor = disabled.Value;
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.08f;
        selectable.colors = colors;
    }
}
