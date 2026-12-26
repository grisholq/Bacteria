using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class BenchmarkSpeedPicker : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private RectTransform panel;
    private Button first;
    private bool pinned;

    public void Initialize(Button trigger, System.Action<int> launch)
    {
        panel = new GameObject("BenchmarkSpeeds", typeof(RectTransform)).GetComponent<RectTransform>();
        panel.SetParent(transform, false);
        panel.anchorMin = Vector2.zero;
        panel.anchorMax = Vector2.right;
        panel.pivot = new Vector2(0.5f, 0f);
        panel.anchoredPosition = new Vector2(0, 60);
        panel.sizeDelta = new Vector2(0, 110);
        var background = panel.gameObject.AddComponent<Image>();
        background.sprite = UISprites.Rounded(10f);
        background.type = Image.Type.Sliced;
        background.color = VisualTokens.FieldDeep;
        var title = UiFactory.CreateLabel(panel, "Скорость теста", 18, FontStyle.Bold,
            VisualTokens.UiPaper, TextAnchor.MiddleCenter, "Title", false).rectTransform;
        title.anchorMin = new Vector2(0, 0.63f);
        title.anchorMax = Vector2.one;
        title.sizeDelta = Vector2.zero;
        title.anchoredPosition = Vector2.zero;

        for (int i = 1; i <= 3; i++)
        {
            int speed = i;
            var button = UiFactory.CreateButton(panel, "Speed" + speed, "×" + speed,
                VisualTokens.Mint, VisualTokens.UiPaper, VisualTokens.Accent,
                tintBackground: false, fontSize: 22, labelColor: VisualTokens.FieldDeep);
            var rect = (RectTransform)button.transform;
            rect.anchorMin = new Vector2((i - 1) / 3f, 0);
            rect.anchorMax = new Vector2(i / 3f, 0.63f);
            rect.offsetMin = new Vector2(i == 1 ? 12 : 4, 12);
            rect.offsetMax = new Vector2(i == 3 ? -12 : -4, 0);
            button.onClick.AddListener(() =>
            {
                Close();
                launch(speed);
            });
            if (i == 1) first = button;
        }
        panel.gameObject.SetActive(false);
        trigger.onClick.AddListener(() =>
        {
            pinned = true;
            panel.gameObject.SetActive(true);
            if (Application.isPlaying) first.Select();
        });
    }

    public void OnPointerEnter(PointerEventData data) => panel.gameObject.SetActive(true);

    public void OnPointerExit(PointerEventData data)
    {
        if (!pinned) panel.gameObject.SetActive(false);
    }

    private void OnDisable() => Close();

    private void Close()
    {
        pinned = false;
        if (panel != null) panel.gameObject.SetActive(false);
    }

    private void Update()
    {
        if (!panel.gameObject.activeSelf) return;
        bool escape = Input.GetKeyDown(KeyCode.Escape);
        if (!escape && (!Input.GetMouseButtonDown(0) ||
            RectTransformUtility.RectangleContainsScreenPoint(panel, Input.mousePosition) ||
            RectTransformUtility.RectangleContainsScreenPoint((RectTransform)transform, Input.mousePosition))) return;

        Close();
        if (escape) GetComponent<Button>().Select();
    }
}
