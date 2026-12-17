using UnityEngine;
using UnityEngine.UI;

/// <summary>Start screen with persistent game settings. Creates UI at runtime.</summary>
public sealed class StartScreen : MonoBehaviour
{
    // UI elements (created at runtime)
    private GameObject canvasGo;
    private GameObject startPanel;
    
    // Food spawn rate
    private Slider foodSpawnRateSlider;
    private InputField foodSpawnRateInput;

    // Food energy
    private Slider foodEnergySlider;
    private InputField foodEnergyInput;

    // Player start count
    private Slider playerStartCountSlider;
    private InputField playerStartCountInput;

    // Enemy start count
    private Slider enemyStartCountSlider;
    private InputField enemyStartCountInput;

    private Button startButton;
    private Text errorText;

    [Header("Default Values")]
    [SerializeField] private float defaultFoodSpawnRate = 10f;
    [SerializeField] private float defaultFoodEnergy = 10f;
    [SerializeField] private int defaultPlayerStartCount = 1;
    [SerializeField] private int defaultEnemyStartCount = 3;

    // Ranges
    private const float MinFoodSpawnRate = 0.1f;
    private const float MaxFoodSpawnRate = 100f;
    private const float MinFoodEnergy = 0.1f;
    private const float MaxFoodEnergy = 1000f;
    private const int MinPlayerStart = 1;
    private const int MaxPlayerStart = 10;
    private const int MinEnemyStart = 0;
    private const int MaxEnemyStart = 50;

    private const string PrefFoodSpawnRate = "GameSettings_FoodSpawnRate";
    private const string PrefFoodEnergy = "GameSettings_FoodEnergy";
    private const string PrefPlayerStartCount = "GameSettings_PlayerStartCount";
    private const string PrefEnemyStartCount = "GameSettings_EnemyStartCount";

    public float FoodSpawnRate { get; private set; }
    public float FoodEnergy { get; private set; }
    public int PlayerStartCount { get; private set; }
    public int EnemyStartCount { get; private set; }

    public bool IsDone { get; private set; }
    public bool IsVisible { get; private set; }

    private void Awake()
    {
        UIKeyboardNavigation.EnsureEventSystem();
        LoadSettings();
        CreateUI();
        ApplySettingsToUI();
        Show();
    }

    private void Update()
    {
        if (IsVisible) UIKeyboardNavigation.Cycle(canvasGo.transform);
    }

    private void LoadSettings()
    {
        FoodSpawnRate = PlayerPrefs.GetFloat(PrefFoodSpawnRate, defaultFoodSpawnRate);
        FoodEnergy = PlayerPrefs.GetFloat(PrefFoodEnergy, defaultFoodEnergy);
        PlayerStartCount = PlayerPrefs.GetInt(PrefPlayerStartCount, defaultPlayerStartCount);
        EnemyStartCount = PlayerPrefs.GetInt(PrefEnemyStartCount, defaultEnemyStartCount);

        FoodSpawnRate = Mathf.Clamp(FoodSpawnRate, MinFoodSpawnRate, MaxFoodSpawnRate);
        FoodEnergy = Mathf.Clamp(FoodEnergy, MinFoodEnergy, MaxFoodEnergy);
        PlayerStartCount = Mathf.Clamp(PlayerStartCount, MinPlayerStart, MaxPlayerStart);
        EnemyStartCount = Mathf.Clamp(EnemyStartCount, MinEnemyStart, MaxEnemyStart);
    }

    public void Show()
    {
        IsVisible = true;
        Time.timeScale = 0f;
        if (canvasGo != null)
            canvasGo.SetActive(true);
    }

    public void Hide()
    {
        IsVisible = false;
        if (canvasGo != null)
            canvasGo.SetActive(false);
    }

    private void CreateUI()
    {
        // Canvas
        canvasGo = new GameObject("StartScreenCanvas");
        Canvas canvas = canvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 1f;
        canvasGo.AddComponent<GraphicRaycaster>();
        DontDestroyOnLoad(canvasGo);

        // Full-screen dim + vignette layers
        CreateBackdrop(canvasGo.transform);

        // Main panel
        startPanel = new GameObject("StartPanel");
        startPanel.transform.SetParent(canvasGo.transform, false);
        RectTransform panelRect = startPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(760, 820);

        Image panelImage = startPanel.AddComponent<Image>();
        panelImage.color = new Color(0.12f, 0.18f, 0.25f, 0.99f);
        panelImage.sprite = UISprites.Rounded(18f);
        panelImage.type = Image.Type.Sliced;
        panelImage.raycastTarget = false;

        // Border
        GameObject borderGo = new GameObject("Border");
        borderGo.transform.SetParent(startPanel.transform, false);
        RectTransform borderRect = borderGo.AddComponent<RectTransform>();
        borderRect.anchorMin = Vector2.zero;
        borderRect.anchorMax = Vector2.one;
        borderRect.offsetMin = new Vector2(-1, -1);
        borderRect.offsetMax = new Vector2(1, 1);
        Image borderImage = borderGo.AddComponent<Image>();
        borderImage.color = new Color(0.55f, 0.78f, 0.95f, 0.85f);
        borderImage.sprite = UISprites.RoundedBorder(20f, 2f);
        borderImage.type = Image.Type.Sliced;
        borderImage.raycastTarget = false;
        LayoutElement borderLayout = borderGo.AddComponent<LayoutElement>();
        borderLayout.ignoreLayout = true;
        borderGo.transform.SetAsFirstSibling();

        VerticalLayoutGroup layout = startPanel.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(44, 44, 36, 32);
        layout.spacing = 14;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        CreateTitleSection(startPanel.transform);

        CreateDivider(startPanel.transform, 0.16f);
        CreateSectionLabel(startPanel.transform, "ПАРАМЕТРЫ СИМУЛЯЦИИ");

        CreateSliderInputRow(startPanel.transform, "Еда в секунду", "Сколько еды появляется каждую секунду",
            FoodSpawnRate, MinFoodSpawnRate, MaxFoodSpawnRate, "F1",
            out foodSpawnRateSlider, out foodSpawnRateInput,
            onValueChanged: v => { FoodSpawnRate = v; SyncSliderInput(foodSpawnRateSlider, foodSpawnRateInput, v, "F1"); });

        CreateSliderInputRow(startPanel.transform, "Энергия еды", "Сколько энергии даёт один кусочек",
            FoodEnergy, MinFoodEnergy, MaxFoodEnergy, "F1",
            out foodEnergySlider, out foodEnergyInput,
            onValueChanged: v => { FoodEnergy = v; SyncSliderInput(foodEnergySlider, foodEnergyInput, v, "F1"); });

        CreateSliderInputRow(startPanel.transform, "Стартовые клетки игрока", "Сколько ваших бактерий будет в начале",
            PlayerStartCount, MinPlayerStart, MaxPlayerStart, "0",
            out playerStartCountSlider, out playerStartCountInput,
            onValueChanged: v => { PlayerStartCount = Mathf.RoundToInt(v); SyncSliderInput(playerStartCountSlider, playerStartCountInput, v, "0"); },
            wholeNumbers: true);

        CreateSliderInputRow(startPanel.transform, "Стартовые клетки врага", "Сколько вражеских бактерий будет в начале",
            EnemyStartCount, MinEnemyStart, MaxEnemyStart, "0",
            out enemyStartCountSlider, out enemyStartCountInput,
            onValueChanged: v => { EnemyStartCount = Mathf.RoundToInt(v); SyncSliderInput(enemyStartCountSlider, enemyStartCountInput, v, "0"); },
            wholeNumbers: true);

        GameObject errorGo = new GameObject("ErrorText");
        errorGo.transform.SetParent(startPanel.transform, false);
        errorText = errorGo.AddComponent<Text>();
        errorText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        errorText.fontSize = 18;
        errorText.color = new Color(1f, 0.70f, 0.70f, 1f);
        errorText.alignment = TextAnchor.MiddleLeft;
        errorText.text = "";
        errorText.raycastTarget = false;
        LayoutElement errorLayout = errorGo.AddComponent<LayoutElement>();
        errorLayout.minHeight = 20;

        GameObject spacer = new GameObject("Spacer");
        spacer.transform.SetParent(startPanel.transform, false);
        LayoutElement spacerLayout = spacer.AddComponent<LayoutElement>();
        spacerLayout.flexibleHeight = 1;
        spacerLayout.minHeight = 8;

        CreateStartButton(startPanel.transform);
        CreateLabel(startPanel.transform, "Настройки сохраняются автоматически", 18, FontStyle.Normal, new Color(0.79f, 0.85f, 0.91f, 1f), TextAnchor.MiddleCenter);

        UIKeyboardNavigation.Prepare(canvasGo.transform, foodSpawnRateSlider);
    }

    private void CreateBackdrop(Transform parent)
    {
        GameObject overlay = new GameObject("Overlay");
        overlay.transform.SetParent(parent, false);
        RectTransform overlayRect = overlay.AddComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;
        Image overlayImage = overlay.AddComponent<Image>();
        overlayImage.color = new Color(0.04f, 0.07f, 0.10f, 0.72f);
        overlayImage.raycastTarget = true;

        // Soft top highlight
        GameObject topGlow = new GameObject("TopGlow");
        topGlow.transform.SetParent(parent, false);
        RectTransform topRect = topGlow.AddComponent<RectTransform>();
        topRect.anchorMin = new Vector2(0f, 0.55f);
        topRect.anchorMax = new Vector2(1f, 1f);
        topRect.offsetMin = Vector2.zero;
        topRect.offsetMax = Vector2.zero;
        Image topImg = topGlow.AddComponent<Image>();
        topImg.color = new Color(0.20f, 0.45f, 0.60f, 0.10f);
        topImg.raycastTarget = false;

        // Bottom vignette
        GameObject bottom = new GameObject("BottomShade");
        bottom.transform.SetParent(parent, false);
        RectTransform bottomRect = bottom.AddComponent<RectTransform>();
        bottomRect.anchorMin = new Vector2(0f, 0f);
        bottomRect.anchorMax = new Vector2(1f, 0.45f);
        bottomRect.offsetMin = Vector2.zero;
        bottomRect.offsetMax = Vector2.zero;
        Image bottomImg = bottom.AddComponent<Image>();
        bottomImg.color = new Color(0f, 0f, 0f, 0.22f);
        bottomImg.raycastTarget = false;
    }

    private void CreateTitleSection(Transform parent)
    {
        GameObject titleContainer = new GameObject("TitleContainer");
        titleContainer.transform.SetParent(parent, false);
        VerticalLayoutGroup vLayout = titleContainer.AddComponent<VerticalLayoutGroup>();
        vLayout.spacing = 6;
        vLayout.childAlignment = TextAnchor.MiddleCenter;
        vLayout.childControlWidth = true;
        vLayout.childControlHeight = true;
        vLayout.childForceExpandHeight = false;

        CreateLabel(titleContainer.transform, "BACTERIA EVOLUTION", 18, FontStyle.Bold, new Color(0.72f, 0.92f, 0.82f, 1f), TextAnchor.MiddleCenter);
        CreateLabel(titleContainer.transform, "Настройка симуляции", 38, FontStyle.Bold, new Color(0.98f, 0.99f, 1f, 1f), TextAnchor.MiddleCenter);
        CreateLabel(titleContainer.transform, "Задайте стартовые условия и запустите мир", 18, FontStyle.Normal, new Color(0.80f, 0.87f, 0.93f, 1f), TextAnchor.MiddleCenter);

        LayoutElement layout = titleContainer.AddComponent<LayoutElement>();
        layout.minHeight = 96;
    }

    private void CreateSectionLabel(Transform parent, string text)
    {
        CreateLabel(parent, text, 18, FontStyle.Bold, new Color(0.74f, 0.87f, 0.98f, 1f), TextAnchor.MiddleLeft);
    }

    private void CreateDivider(Transform parent, float alpha)
    {
        GameObject line = new GameObject("Divider");
        line.transform.SetParent(parent, false);
        Image img = line.AddComponent<Image>();
        img.color = new Color(1f, 1f, 1f, alpha);
        img.raycastTarget = false;
        LayoutElement le = line.AddComponent<LayoutElement>();
        le.minHeight = 1;
        le.preferredHeight = 1;
        le.flexibleWidth = 1;
    }

    private void CreateSliderInputRow(Transform parent, string label, string tooltip, float defaultValue,
        float min, float max, string format,
        out Slider slider, out InputField input,
        System.Action<float> onValueChanged, bool wholeNumbers = false)
    {
        GameObject row = new GameObject("Row_" + label);
        row.transform.SetParent(parent, false);
        Image rowBg = row.AddComponent<Image>();
        rowBg.color = new Color(0.16f, 0.23f, 0.31f, 0.95f);
        rowBg.sprite = UISprites.Rounded(10f);
        rowBg.type = Image.Type.Sliced;
        rowBg.raycastTarget = false;

        HorizontalLayoutGroup hLayout = row.AddComponent<HorizontalLayoutGroup>();
        hLayout.padding = new RectOffset(14, 14, 10, 10);
        hLayout.spacing = 16;
        hLayout.childAlignment = TextAnchor.MiddleCenter;
        hLayout.childControlWidth = true;
        hLayout.childControlHeight = true;
        hLayout.childForceExpandWidth = false;
        hLayout.childForceExpandHeight = false;

        LayoutElement rowLayout = row.AddComponent<LayoutElement>();
        rowLayout.minHeight = 72;
        rowLayout.preferredHeight = 72;
        rowLayout.flexibleWidth = 1;

        GameObject labelContainer = new GameObject("LabelContainer");
        labelContainer.transform.SetParent(row.transform, false);
        VerticalLayoutGroup labelVLayout = labelContainer.AddComponent<VerticalLayoutGroup>();
        labelVLayout.spacing = 3;
        labelVLayout.childAlignment = TextAnchor.MiddleLeft;
        labelVLayout.childControlWidth = true;
        labelVLayout.childControlHeight = true;
        labelVLayout.childForceExpandHeight = false;

        CreateLabel(labelContainer.transform, label, 18, FontStyle.Bold, new Color(0.96f, 0.98f, 1f, 1f), TextAnchor.MiddleLeft);
        CreateLabel(labelContainer.transform, tooltip, 18, FontStyle.Normal, new Color(0.78f, 0.85f, 0.91f, 1f), TextAnchor.MiddleLeft);

        LayoutElement labelLayout = labelContainer.AddComponent<LayoutElement>();
        labelLayout.minWidth = 280;
        labelLayout.preferredWidth = 320;
        labelLayout.flexibleWidth = 0;

        GameObject sliderInputContainer = new GameObject("SliderInputContainer");
        sliderInputContainer.transform.SetParent(row.transform, false);
        HorizontalLayoutGroup siLayout = sliderInputContainer.AddComponent<HorizontalLayoutGroup>();
        siLayout.spacing = 12;
        siLayout.childAlignment = TextAnchor.MiddleCenter;
        siLayout.childControlWidth = true;
        siLayout.childControlHeight = true;
        siLayout.childForceExpandWidth = false;

        LayoutElement siLayoutEl = sliderInputContainer.AddComponent<LayoutElement>();
        siLayoutEl.flexibleWidth = 1;
        siLayoutEl.minWidth = 260;

        // Slider
        GameObject sliderGo = new GameObject("Slider");
        sliderGo.transform.SetParent(sliderInputContainer.transform, false);
        slider = sliderGo.AddComponent<Slider>();
        slider.wholeNumbers = wholeNumbers;
        slider.minValue = min;
        slider.maxValue = max;
        slider.value = defaultValue;

        Image sliderBg = sliderGo.AddComponent<Image>();
        sliderBg.color = new Color(0.22f, 0.29f, 0.37f, 1f);
        sliderBg.sprite = UISprites.Rounded(6f);
        sliderBg.type = Image.Type.Sliced;
        slider.targetGraphic = sliderBg;

        GameObject fillArea = new GameObject("FillArea");
        fillArea.transform.SetParent(sliderGo.transform, false);
        RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = new Vector2(0, 0.25f);
        fillAreaRect.anchorMax = new Vector2(1, 0.75f);
        fillAreaRect.offsetMin = new Vector2(6, 0);
        fillAreaRect.offsetMax = new Vector2(-6, 0);
        Image fillImg = fillArea.AddComponent<Image>();
        fillImg.color = new Color(0.30f, 0.72f, 0.55f, 1f);
        fillImg.sprite = UISprites.Rounded(5f);
        fillImg.type = Image.Type.Sliced;
        fillImg.raycastTarget = false;
        slider.fillRect = fillAreaRect;

        GameObject handleArea = new GameObject("HandleSlideArea");
        handleArea.transform.SetParent(sliderGo.transform, false);
        RectTransform handleAreaRect = handleArea.AddComponent<RectTransform>();
        handleAreaRect.anchorMin = Vector2.zero;
        handleAreaRect.anchorMax = Vector2.one;
        handleAreaRect.offsetMin = new Vector2(10, 0);
        handleAreaRect.offsetMax = new Vector2(-10, 0);

        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(handleArea.transform, false);
        RectTransform handleRect = handle.AddComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(18, 18);
        Image handleImg = handle.AddComponent<Image>();
        handleImg.color = new Color(0.95f, 0.98f, 0.96f, 1f);
        handleImg.sprite = UISprites.Rounded(9f);
        handleImg.type = Image.Type.Sliced;
        handleImg.raycastTarget = false;
        slider.handleRect = handleRect;

        ColorBlock sliderColors = slider.colors;
        sliderColors.normalColor = Color.white;
        sliderColors.highlightedColor = new Color(0.88f, 0.96f, 0.92f, 1f);
        sliderColors.pressedColor = new Color(0.80f, 0.90f, 0.86f, 1f);
        sliderColors.selectedColor = new Color(0.92f, 0.98f, 0.95f, 1f);
        sliderColors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 1f);
        sliderColors.colorMultiplier = 1f;
        sliderColors.fadeDuration = 0.08f;
        slider.colors = sliderColors;

        slider.onValueChanged.AddListener(new UnityEngine.Events.UnityAction<float>(onValueChanged));

        LayoutElement sliderLayout = sliderGo.AddComponent<LayoutElement>();
        sliderLayout.flexibleWidth = 1;
        sliderLayout.minWidth = 180;
        sliderLayout.preferredHeight = 24;

        // Input field
        GameObject inputGo = new GameObject("InputField");
        inputGo.transform.SetParent(sliderInputContainer.transform, false);
        Image inputBg = inputGo.AddComponent<Image>();
        inputBg.color = new Color(0.10f, 0.16f, 0.23f, 1f);
        inputBg.sprite = UISprites.Rounded(8f);
        inputBg.type = Image.Type.Sliced;

        input = inputGo.AddComponent<InputField>();
        input.targetGraphic = inputBg;
        input.text = defaultValue.ToString(format);
        input.contentType = wholeNumbers ? InputField.ContentType.IntegerNumber : InputField.ContentType.DecimalNumber;
        input.lineType = InputField.LineType.SingleLine;
        input.textComponent = CreateInputText(inputGo.transform);
        input.placeholder = CreatePlaceholder(inputGo.transform, wholeNumbers ? "0" : "0.0");

        ColorBlock inputColors = input.colors;
        inputColors.normalColor = new Color(0.10f, 0.16f, 0.23f, 1f);
        inputColors.highlightedColor = new Color(0.15f, 0.23f, 0.32f, 1f);
        inputColors.pressedColor = new Color(0.08f, 0.13f, 0.19f, 1f);
        inputColors.selectedColor = new Color(0.16f, 0.25f, 0.35f, 1f);
        inputColors.colorMultiplier = 1f;
        inputColors.fadeDuration = 0.08f;
        input.colors = inputColors;

        var capturedSlider = slider;
        var capturedInput = input;
        var capturedFormat = format;
        var capturedWholeNumbers = wholeNumbers;
        var capturedMin = min;
        var capturedMax = max;

        input.onEndEdit.AddListener(s => {
            if (float.TryParse(s, out float val))
            {
                val = Mathf.Clamp(val, capturedMin, capturedMax);
                if (capturedWholeNumbers) val = Mathf.Round(val);
                capturedSlider.SetValueWithoutNotify(val);
                capturedInput.SetTextWithoutNotify(val.ToString(capturedFormat));
                onValueChanged(val);
            }
            else
            {
                capturedInput.SetTextWithoutNotify(capturedSlider.value.ToString(capturedFormat));
            }
        });

        LayoutElement inputLayout = inputGo.AddComponent<LayoutElement>();
        inputLayout.minWidth = 84;
        inputLayout.preferredWidth = 92;
        inputLayout.preferredHeight = 38;
        inputLayout.flexibleWidth = 0;
    }

    private void SyncSliderInput(Slider slider, InputField input, float value, string format)
    {
        if (slider != null) slider.SetValueWithoutNotify(value);
        if (input != null) input.SetTextWithoutNotify(value.ToString(format));
    }

    private void CreateStartButton(Transform parent)
    {
        GameObject buttonRow = new GameObject("ButtonRow");
        buttonRow.transform.SetParent(parent, false);
        HorizontalLayoutGroup rowLayout = buttonRow.AddComponent<HorizontalLayoutGroup>();
        rowLayout.childAlignment = TextAnchor.MiddleCenter;
        rowLayout.childControlWidth = false;
        rowLayout.childControlHeight = true;
        rowLayout.childForceExpandWidth = true;
        rowLayout.childForceExpandHeight = false;

        GameObject buttonGo = new GameObject("StartButton");
        buttonGo.transform.SetParent(buttonRow.transform, false);
        startButton = buttonGo.AddComponent<Button>();

        Image buttonBg = buttonGo.AddComponent<Image>();
        buttonBg.color = new Color(0.17f, 0.60f, 0.44f, 1f);
        buttonBg.sprite = UISprites.Rounded(10f);
        buttonBg.type = Image.Type.Sliced;
        startButton.targetGraphic = buttonBg;

        ColorBlock colors = startButton.colors;
        colors.normalColor = new Color(0.17f, 0.60f, 0.44f, 1f);
        colors.highlightedColor = new Color(0.23f, 0.72f, 0.52f, 1f);
        colors.pressedColor = new Color(0.13f, 0.48f, 0.35f, 1f);
        colors.selectedColor = new Color(0.23f, 0.72f, 0.52f, 1f);
        colors.disabledColor = new Color(0.30f, 0.36f, 0.33f, 1f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.08f;
        startButton.colors = colors;

        GameObject buttonTextGo = new GameObject("Text");
        buttonTextGo.transform.SetParent(buttonGo.transform, false);
        Text buttonText = buttonTextGo.AddComponent<Text>();
        buttonText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        buttonText.fontSize = 20;
        buttonText.fontStyle = FontStyle.Bold;
        buttonText.color = new Color(0.99f, 1f, 0.99f, 1f);
        buttonText.alignment = TextAnchor.MiddleCenter;
        buttonText.text = "Начать симуляцию";
        buttonText.raycastTarget = false;
        RectTransform buttonTextRect = buttonTextGo.GetComponent<RectTransform>();
        buttonTextRect.anchorMin = Vector2.zero;
        buttonTextRect.anchorMax = Vector2.one;
        buttonTextRect.offsetMin = Vector2.zero;
        buttonTextRect.offsetMax = Vector2.zero;

        LayoutElement buttonLayout = buttonGo.AddComponent<LayoutElement>();
        buttonLayout.minHeight = 52;
        buttonLayout.preferredHeight = 52;
        buttonLayout.minWidth = 280;
        buttonLayout.preferredWidth = 320;

        startButton.onClick.AddListener(OnStartClicked);
    }

    private void CreateLabel(Transform parent, string text, int fontSize, FontStyle style, Color color, TextAnchor alignment = TextAnchor.MiddleCenter)
    {
        GameObject go = new GameObject("Label");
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

        LayoutElement layout = go.AddComponent<LayoutElement>();
        layout.minHeight = fontSize + 8;
        layout.flexibleWidth = 1;
    }

    private Text CreateInputText(Transform parent)
    {
        GameObject go = new GameObject("Text");
        go.transform.SetParent(parent, false);
        Text text = go.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 18;
        text.fontStyle = FontStyle.Bold;
        text.color = new Color(0.96f, 0.98f, 1f, 1f);
        text.alignment = TextAnchor.MiddleCenter;
        text.supportRichText = false;
        text.raycastTarget = false;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(10, 0);
        rt.offsetMax = new Vector2(-10, 0);
        return text;
    }

    private Text CreatePlaceholder(Transform parent, string placeholderText)
    {
        GameObject go = new GameObject("Placeholder");
        go.transform.SetParent(parent, false);
        Text text = go.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 18;
        text.fontStyle = FontStyle.Italic;
        text.color = new Color(0.78f, 0.85f, 0.91f, 0.75f);
        text.alignment = TextAnchor.MiddleCenter;
        text.text = placeholderText;
        text.raycastTarget = false;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(10, 0);
        rt.offsetMax = new Vector2(-10, 0);
        return text;
    }

    private void ApplySettingsToUI()
    {
        SyncSliderInput(foodSpawnRateSlider, foodSpawnRateInput, FoodSpawnRate, "F1");
        SyncSliderInput(foodEnergySlider, foodEnergyInput, FoodEnergy, "F1");
        SyncSliderInput(playerStartCountSlider, playerStartCountInput, PlayerStartCount, "0");
        SyncSliderInput(enemyStartCountSlider, enemyStartCountInput, EnemyStartCount, "0");
    }

    private void OnStartClicked()
    {
        // Validate all inputs
        if (!ValidateAll())
            return;

        // Save settings
        SaveSettings();

        // Hide start screen, start simulation
        Hide();
        Time.timeScale = 1f;
        IsDone = true;
    }

    private bool ValidateAll()
    {
        // Food spawn rate
        if (!float.TryParse(foodSpawnRateInput.text, out float spawnRate) || spawnRate < MinFoodSpawnRate || spawnRate > MaxFoodSpawnRate)
        {
            ShowError($"Еда в сек: {MinFoodSpawnRate} - {MaxFoodSpawnRate}");
            return false;
        }

        // Food energy
        if (!float.TryParse(foodEnergyInput.text, out float energy) || energy < MinFoodEnergy || energy > MaxFoodEnergy)
        {
            ShowError($"Энергия еды: {MinFoodEnergy} - {MaxFoodEnergy}");
            return false;
        }

        // Player start
        if (!int.TryParse(playerStartCountInput.text, out int playerCount) || playerCount < MinPlayerStart || playerCount > MaxPlayerStart)
        {
            ShowError($"Игрок: {MinPlayerStart} - {MaxPlayerStart}");
            return false;
        }

        // Enemy start
        if (!int.TryParse(enemyStartCountInput.text, out int enemyCount) || enemyCount < MinEnemyStart || enemyCount > MaxEnemyStart)
        {
            ShowError($"Враги: {MinEnemyStart} - {MaxEnemyStart}");
            return false;
        }

        // Apply validated values
        FoodSpawnRate = spawnRate;
        FoodEnergy = energy;
        PlayerStartCount = playerCount;
        EnemyStartCount = enemyCount;

        return true;
    }

    private void SaveSettings()
    {
        PlayerPrefs.SetFloat(PrefFoodSpawnRate, FoodSpawnRate);
        PlayerPrefs.SetFloat(PrefFoodEnergy, FoodEnergy);
        PlayerPrefs.SetInt(PrefPlayerStartCount, PlayerStartCount);
        PlayerPrefs.SetInt(PrefEnemyStartCount, EnemyStartCount);
        PlayerPrefs.Save();
    }

    private void ShowError(string message)
    {
        if (errorText != null)
        {
            errorText.text = "! " + message;
        }
    }

    // Public method to reset IsDone for restart
    public void ResetForRestart()
    {
        IsDone = false;
        LoadSettings(); // Reload in case they were changed externally
        ApplySettingsToUI();
        Show();
    }
}