using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class MutationSlider : Slider
{
    RectTransform lower, band;
    float minimum, offset;
    bool? movingLower;
    System.Action<float> changeMinimum;

    public void Initialize(System.Action<float> onMinimum)
    {
        changeMinimum = onMinimum;
        lower = Instantiate(handleRect, handleRect.parent, false);
        lower.name = "Minimum";
        band = fillRect;
        fillRect = null;
        band.SetParent(handleRect.parent, false);
        band.SetAsFirstSibling();
        band.sizeDelta = new Vector2(0, 8);
        band.anchoredPosition = Vector2.zero;
    }

    public void Display(float low, float high)
    {
        minimum = low;
        SetValueWithoutNotify(high);
        lower.anchorMin = new Vector2(low / maxValue, 0);
        lower.anchorMax = new Vector2(low / maxValue, 1);
        band.anchorMin = new Vector2(low / maxValue, .5f);
        band.anchorMax = new Vector2(normalizedValue, .5f);
    }

    float Position(PointerEventData e)
    {
        var area = (RectTransform)handleRect.parent;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(area, e.position, e.pressEventCamera, out var point);
        return Mathf.InverseLerp(area.rect.xMin, area.rect.xMax, point.x) * maxValue;
    }

    public override void OnPointerDown(PointerEventData e)
    {
        if (!IsInteractable() || e.button != PointerEventData.InputButton.Left) return;
        Select();
        float at = Position(e);
        movingLower = at < (minimum + value) * .5f;
        float nearest = movingLower.Value ? minimum : value;
        bool onHandle = RectTransformUtility.RectangleContainsScreenPoint(
            movingLower.Value ? lower : handleRect, e.position, e.pressEventCamera);
        offset = onHandle ? nearest - at : 0;
        if (minimum == value && onHandle) movingLower = null;
        if (!onHandle) OnDrag(e);
    }

    public override void OnDrag(PointerEventData e)
    {
        if (!IsInteractable() || e.button != PointerEventData.InputButton.Left) return;
        float at = Mathf.Clamp(Position(e) + offset, 0, maxValue);
        movingLower ??= at < minimum;
        if (movingLower.Value) changeMinimum(Mathf.Min(at, value));
        else value = Mathf.Max(at, minimum);
    }
}
