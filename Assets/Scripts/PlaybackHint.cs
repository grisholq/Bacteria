using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>Show the exact multiplier on hover or keyboard focus.</summary>
public sealed class PlaybackHint : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
    ISelectHandler, IDeselectHandler, IPointerDownHandler
{
    private GameObject hint;

    public void Initialize(GameObject label)
    {
        hint = label;
        hint.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData data) => hint.SetActive(true);
    public void OnPointerExit(PointerEventData data) => hint.SetActive(false);
    public void OnPointerDown(PointerEventData data) => hint.SetActive(false);
    public void OnSelect(BaseEventData data) => hint.SetActive(!(data is PointerEventData));
    public void OnDeselect(BaseEventData data) => hint.SetActive(false);

    private void OnDisable()
    {
        if (hint != null) hint.SetActive(false);
    }
}
