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
    private Text foodSpawnRateValueText;
    
    // Food energy
    private Slider foodEnergySlider;
    private InputField foodEnergyInput;
    private Text foodEnergyValueText;
    
    // Player start count
    private Slider playerStartCountSlider;
    private InputField playerStartCountInput;
    private Text playerStartCountValueText;
    
    // Enemy start count
    private Slider enemyStartCountSlider;
    private InputField enemyStartCountInput;
    private Text enemyStartCountValueText;

    private Button startButton;
    private Text errorText;
    private GameObject titleDecoration;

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
        LoadSettings();
        CreateUI();
        ApplySettingsToUI();
        Show();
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
        canvasGo.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasGo.AddComponent<GraphicRaycaster>();
        DontDestroyOnLoad(canvasGo);

        // Full-screen dark overlay background
        GameObject overlay = new GameObject("Overlay");
        overlay.transform.SetParent(canvasGo.transform, false);
        RectTransform overlayRect = overlay.AddComponent<RectTransform>();
        overlayRect.anchorMin = Vector2.zero;
        overlayRect.anchorMax = Vector2.one;
        overlayRect.offsetMin = Vector2.zero;
        overlayRect.offsetMax = Vector2.zero;
        Image overlayImage = overlay.AddComponent<Image>();
        overlayImage.color = new Color(0f, 0f, 0f, 0.7f);
        overlayImage.raycastTarget = true;

        // Main panel
        startPanel = new GameObject("StartPanel");
        startPanel.transform.SetParent(canvasGo.transform, false);
        RectTransform panelRect = startPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(520, 620);
        
        Image panelImage = startPanel.AddComponent<Image>();
        panelImage.color = new Color(0.06f, 0.09f, 0.14f, 0.98f);
        panelImage.sprite = MakeRoundedSprite(12f);
        panelImage.type = Image.Type.Sliced;

        // Add subtle border glow
        GameObject borderGo = new GameObject("BorderGlow");
        borderGo.transform.SetParent(startPanel.transform, false);
        RectTransform borderRect = borderGo.AddComponent<RectTransform>();
        borderRect.anchorMin = Vector2.zero;
        borderRect.anchorMax = Vector2.one;
        borderRect.offsetMin = new Vector2(-2, -2);
        borderRect.offsetMax = new Vector2(2, 2);
        Image borderImage = borderGo.AddComponent<Image>();
        borderImage.color = new Color(0.2f, 0.4f, 0.6f, 0.3f);
        borderImage.sprite = MakeRoundedSprite(14f);
        borderImage.type = Image.Type.Sliced;
        borderGo.transform.SetAsFirstSibling();

        // Vertical layout
        VerticalLayoutGroup layout = startPanel.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(40, 40, 35, 35);
        layout.spacing = 22;
        layout.childAlignment = TextAnchor.UpperCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = true;

        // Title section with decoration
        CreateTitleSection(startPanel.transform);

        // Parameter rows
        CreateSliderInputRow(startPanel.transform, "ЕДА В СЕКУНДУ", "Кол-во еды, появляющейся каждый секунд",
            FoodSpawnRate, MinFoodSpawnRate, MaxFoodSpawnRate, "F1",
            out foodSpawnRateSlider, out foodSpawnRateInput, out foodSpawnRateValueText,
            onValueChanged: v => { FoodSpawnRate = v; SyncSliderInput(foodSpawnRateSlider, foodSpawnRateInput, foodSpawnRateValueText, v, "F1"); });

        CreateSliderInputRow(startPanel.transform, "ЭНЕРГИЯ В 1 ЕДЕ", "Сколько энергии даёт один кусочек еды",
            FoodEnergy, MinFoodEnergy, MaxFoodEnergy, "F1",
            out foodEnergySlider, out foodEnergyInput, out foodEnergyValueText,
            onValueChanged: v => { FoodEnergy = v; SyncSliderInput(foodEnergySlider, foodEnergyInput, foodEnergyValueText, v, "F1"); });

        CreateSliderInputRow(startPanel.transform, "КЛЕТОК ИГРОКА", "Стартовое количество ваших бактерий",
            PlayerStartCount, MinPlayerStart, MaxPlayerStart, "0",
            out playerStartCountSlider, out playerStartCountInput, out playerStartCountValueText,
            onValueChanged: v => { PlayerStartCount = Mathf.RoundToInt(v); SyncSliderInput(playerStartCountSlider, playerStartCountInput, playerStartCountValueText, v, "0"); },
            wholeNumbers: true);

        CreateSliderInputRow(startPanel.transform, "КЛЕТОК ВРАГА", "Стартовое количество вражеских бактерий",
            EnemyStartCount, MinEnemyStart, MaxEnemyStart, "0",
            out enemyStartCountSlider, out enemyStartCountInput, out enemyStartCountValueText,
            onValueChanged: v => { EnemyStartCount = Mathf.RoundToInt(v); SyncSliderInput(enemyStartCountSlider, enemyStartCountInput, enemyStartCountValueText, v, "0"); },
            wholeNumbers: true);

        // Error text
        GameObject errorGo = new GameObject("ErrorText");
        errorGo.transform.SetParent(startPanel.transform, false);
        errorText = errorGo.AddComponent<Text>();
        errorText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        errorText.fontSize = 15;
        errorText.color = new Color(1f, 0.4f, 0.4f, 1f);
        errorText.alignment = TextAnchor.MiddleCenter;
        errorText.text = "";
        LayoutElement errorLayout = errorGo.AddComponent<LayoutElement>();
        errorLayout.minHeight = 22;

        // Spacer
        GameObject spacer = new GameObject("Spacer");
        spacer.transform.SetParent(startPanel.transform, false);
        LayoutElement spacerLayout = spacer.AddComponent<LayoutElement>();
        spacerLayout.flexibleHeight = 1;

        // Start button
        CreateStartButton(startPanel.transform);

        // Version/info text at bottom
        CreateLabel(startPanel.transform, "Bacteria Evolution Sim  •  Настройки сохраняются автоматически", 12, FontStyle.Normal, new Color(0.45f, 0.55f, 0.65f, 1f));
    }

    private void CreateTitleSection(Transform parent)
    {
        GameObject titleContainer = new GameObject("TitleContainer");
        titleContainer.transform.SetParent(parent, false);
        VerticalLayoutGroup vLayout = titleContainer.AddComponent<VerticalLayoutGroup>();
        vLayout.spacing = 8;
        vLayout.childAlignment = TextAnchor.MiddleCenter;
        vLayout.childControlWidth = true;
        vLayout.childControlHeight = true;

        // Decorative line top
        GameObject lineTop = new GameObject("LineTop");
        lineTop.transform.SetParent(titleContainer.transform, false);
        Image lineTopImg = lineTop.AddComponent<Image>();
        lineTopImg.color = new Color(0.2f, 0.5f, 0.8f, 0.6f);
        LayoutElement lineTopLayout = lineTop.AddComponent<LayoutElement>();
        lineTopLayout.minHeight = 2;
        lineTopLayout.preferredWidth = 120;

        // Main title
        CreateLabel(titleContainer.transform, "BACTERIA EVOLUTION", 36, FontStyle.Bold, new Color(0.95f, 0.95f, 1f, 1f));

        // Subtitle
        CreateLabel(titleContainer.transform, "НАСТРОЙКИ МИРА", 16, FontStyle.Normal, new Color(0.6f, 0.75f, 0.9f, 1f));

        // Decorative line bottom
        GameObject lineBottom = new GameObject("LineBottom");
        lineBottom.transform.SetParent(titleContainer.transform, false);
        Image lineBottomImg = lineBottom.AddComponent<Image>();
        lineBottomImg.color = new Color(0.2f, 0.5f, 0.8f, 0.6f);
        LayoutElement lineBottomLayout = lineBottom.AddComponent<LayoutElement>();
        lineBottomLayout.minHeight = 2;
        lineBottomLayout.preferredWidth = 120;
    }

    private void CreateSliderInputRow(Transform parent, string label, string tooltip, float defaultValue,
        float min, float max, string format,
        out Slider slider, out InputField input, out Text valueText,
        System.Action<float> onValueChanged, bool wholeNumbers = false)
    {
        GameObject row = new GameObject("Row_" + label);
        row.transform.SetParent(parent, false);
        HorizontalLayoutGroup hLayout = row.AddComponent<HorizontalLayoutGroup>();
        hLayout.spacing = 12;
        hLayout.childAlignment = TextAnchor.MiddleCenter;
        hLayout.childControlWidth = true;
        hLayout.childForceExpandWidth = true;

        // Label with tooltip
        GameObject labelContainer = new GameObject("LabelContainer");
        labelContainer.transform.SetParent(row.transform, false);
        VerticalLayoutGroup labelVLayout = labelContainer.AddComponent<VerticalLayoutGroup>();
        labelVLayout.spacing = 2;
        labelVLayout.childAlignment = TextAnchor.MiddleLeft;
        labelVLayout.childControlWidth = true;
        labelVLayout.childControlHeight = true;

        CreateLabel(labelContainer.transform, label, 15, FontStyle.Bold, new Color(0.9f, 0.92f, 0.98f, 1f));
        CreateLabel(labelContainer.transform, tooltip, 11, FontStyle.Italic, new Color(0.5f, 0.6f, 0.75f, 1f));

        LayoutElement labelLayout = labelContainer.AddComponent<LayoutElement>();
        labelLayout.minWidth = 180;
        labelLayout.preferredWidth = 180;

        // Slider + Input container
        GameObject sliderInputContainer = new GameObject("SliderInputContainer");
        sliderInputContainer.transform.SetParent(row.transform, false);
        HorizontalLayoutGroup siLayout = sliderInputContainer.AddComponent<HorizontalLayoutGroup>();
        siLayout.spacing = 10;
        siLayout.childAlignment = TextAnchor.MiddleCenter;
        siLayout.childControlWidth = true;
        siLayout.childForceExpandWidth = true;

        // Slider
        GameObject sliderGo = new GameObject("Slider");
        sliderGo.transform.SetParent(sliderInputContainer.transform, false);
        slider = sliderGo.AddComponent<Slider>();
        slider.wholeNumbers = wholeNumbers;
        slider.minValue = min;
        slider.maxValue = max;
        slider.value = defaultValue;

        Image sliderBg = sliderGo.AddComponent<Image>();
        sliderBg.color = new Color(0.1f, 0.15f, 0.22f, 1f);
        sliderBg.sprite = MakeRoundedSprite(4f);
        sliderBg.type = Image.Type.Sliced;
        slider.targetGraphic = sliderBg;

        GameObject fillArea = new GameObject("Fill Area");
        fillArea.transform.SetParent(sliderGo.transform, false);
        RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = new Vector2(0, 0.25f);
        fillAreaRect.anchorMax = new Vector2(1, 0.75f);
        fillAreaRect.offsetMin = new Vector2(5, 0);
        fillAreaRect.offsetMax = new Vector2(-5, 0);
        Image fillImg = fillArea.AddComponent<Image>();
        fillImg.color = new Color(0.2f, 0.55f, 0.9f, 1f);
        fillImg.sprite = MakeRoundedSprite(3f);
        fillImg.type = Image.Type.Sliced;
        slider.fillRect = fillAreaRect;

        GameObject handleArea = new GameObject("Handle Slide Area");
        handleArea.transform.SetParent(sliderGo.transform, false);
        RectTransform handleAreaRect = handleArea.AddComponent<RectTransform>();
        handleAreaRect.anchorMin = Vector2.zero;
        handleAreaRect.anchorMax = Vector2.one;
        handleAreaRect.offsetMin = new Vector2(10, 0);
        handleAreaRect.offsetMax = new Vector2(-10, 0);

        GameObject handle = new GameObject("Handle");
        handle.transform.SetParent(handleArea.transform, false);
        RectTransform handleRect = handle.AddComponent<RectTransform>();
        handleRect.sizeDelta = new Vector2(20, 28);
        Image handleImg = handle.AddComponent<Image>();
        handleImg.color = Color.white;
        handleImg.sprite = MakeRoundedSprite(4f);
        handleImg.type = Image.Type.Sliced;
        slider.handleRect = handleRect;

        ColorBlock sliderColors = slider.colors;
        sliderColors.normalColor = Color.white;
        sliderColors.highlightedColor = new Color(0.9f, 0.95f, 1f, 1f);
        sliderColors.pressedColor = new Color(0.8f, 0.9f, 1f, 1f);
        sliderColors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 1f);
        slider.colors = sliderColors;

        // Wrap in UnityAction<float>
        slider.onValueChanged.AddListener(new UnityEngine.Events.UnityAction<float>(onValueChanged));

        LayoutElement sliderLayout = sliderGo.AddComponent<LayoutElement>();
        sliderLayout.flexibleWidth = 1;
        sliderLayout.minWidth = 150;
        sliderLayout.preferredHeight = 28;

        // Input field
        GameObject inputGo = new GameObject("InputField");
        inputGo.transform.SetParent(sliderInputContainer.transform, false);
        Image inputBg = inputGo.AddComponent<Image>();
        inputBg.color = new Color(0.08f, 0.12f, 0.18f, 1f);
        inputBg.sprite = MakeRoundedSprite(4f);
        inputBg.type = Image.Type.Sliced;

        input = inputGo.AddComponent<InputField>();
        input.targetGraphic = inputBg;
        input.text = defaultValue.ToString(format);
        input.contentType = wholeNumbers ? InputField.ContentType.IntegerNumber : InputField.ContentType.DecimalNumber;
        input.textComponent = CreateInputText(inputGo.transform);
        input.placeholder = CreatePlaceholder(inputGo.transform, wholeNumbers ? "целое" : "число");

        ColorBlock inputColors = input.colors;
        inputColors.normalColor = new Color(0.08f, 0.12f, 0.18f, 1f);
        inputColors.highlightedColor = new Color(0.12f, 0.18f, 0.25f, 1f);
        inputColors.pressedColor = new Color(0.06f, 0.1f, 0.15f, 1f);
        inputColors.selectedColor = new Color(0.15f, 0.22f, 0.3f, 1f);
        input.colors = inputColors;

        // Capture for lambda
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
                capturedSlider.value = val;
            }
            else
            {
                capturedInput.text = capturedSlider.value.ToString(capturedFormat);
            }
        });

        LayoutElement inputLayout = inputGo.AddComponent<LayoutElement>();
        inputLayout.minWidth = 70;
        inputLayout.preferredWidth = 80;
        inputLayout.preferredHeight = 28;

        // Value display text (optional, shows current value)
        GameObject valueGo = new GameObject("ValueText");
        valueGo.transform.SetParent(sliderInputContainer.transform, false);
        valueText = valueGo.AddComponent<Text>();
        valueText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        valueText.fontSize = 14;
        valueText.fontStyle = FontStyle.Bold;
        valueText.color = new Color(0.4f, 0.7f, 1f, 1f);
        valueText.alignment = TextAnchor.MiddleRight;
        valueText.text = defaultValue.ToString(format);
        LayoutElement valueLayout = valueGo.AddComponent<LayoutElement>();
        valueLayout.minWidth = 50;
        valueLayout.preferredWidth = 55;
    }

    private void SyncSliderInput(Slider slider, InputField input, Text valueText, float value, string format)
    {
        if (slider != null) slider.SetValueWithoutNotify(value);
        if (input != null) input.SetTextWithoutNotify(value.ToString(format));
        if (valueText != null) valueText.text = value.ToString(format);
    }

    private void CreateStartButton(Transform parent)
    {
        GameObject buttonGo = new GameObject("StartButton");
        buttonGo.transform.SetParent(parent, false);
        startButton = buttonGo.AddComponent<Button>();

        // Button background with gradient-like effect
        Image buttonBg = buttonGo.AddComponent<Image>();
        buttonBg.color = new Color(0.15f, 0.45f, 0.25f, 1f);
        buttonBg.sprite = MakeRoundedSprite(8f);
        buttonBg.type = Image.Type.Sliced;
        startButton.targetGraphic = buttonBg;

        // Add shine overlay
        GameObject shineGo = new GameObject("Shine");
        shineGo.transform.SetParent(buttonGo.transform, false);
        RectTransform shineRect = shineGo.AddComponent<RectTransform>();
        shineRect.anchorMin = Vector2.zero;
        shineRect.anchorMax = Vector2.one;
        shineRect.offsetMin = Vector2.zero;
        shineRect.offsetMax = Vector2.zero;
        Image shineImg = shineGo.AddComponent<Image>();
        shineImg.color = new Color(1f, 1f, 1f, 0.08f);
        shineImg.sprite = MakeRoundedSprite(8f);
        shineImg.type = Image.Type.Sliced;

        ColorBlock colors = startButton.colors;
        colors.normalColor = new Color(0.15f, 0.45f, 0.25f, 1f);
        colors.highlightedColor = new Color(0.2f, 0.55f, 0.3f, 1f);
        colors.pressedColor = new Color(0.1f, 0.35f, 0.2f, 1f);
        colors.disabledColor = new Color(0.08f, 0.15f, 0.12f, 1f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.1f;
        startButton.colors = colors;

        // Button text
        GameObject buttonTextGo = new GameObject("Text");
        buttonTextGo.transform.SetParent(buttonGo.transform, false);
        Text buttonText = buttonTextGo.AddComponent<Text>();
        buttonText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        buttonText.fontSize = 24;
        buttonText.fontStyle = FontStyle.Bold;
        buttonText.color = Color.white;
        buttonText.alignment = TextAnchor.MiddleCenter;
        buttonText.text = "НАЧАТЬ ИГРУ";
        RectTransform buttonTextRect = buttonTextGo.GetComponent<RectTransform>();
        buttonTextRect.anchorMin = Vector2.zero;
        buttonTextRect.anchorMax = Vector2.one;
        buttonTextRect.offsetMin = new Vector2(0, 2);
        buttonTextRect.offsetMax = Vector2.zero;

        // Shadow for text
        GameObject shadowGo = new GameObject("Shadow");
        shadowGo.transform.SetParent(buttonTextGo.transform, false);
        RectTransform shadowRect = shadowGo.AddComponent<RectTransform>();
        shadowRect.anchorMin = Vector2.zero;
        shadowRect.anchorMax = Vector2.one;
        shadowRect.offsetMin = new Vector2(1, -1);
        shadowRect.offsetMax = new Vector2(1, -1);
        Text shadowText = shadowGo.AddComponent<Text>();
        shadowText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        shadowText.fontSize = 24;
        shadowText.fontStyle = FontStyle.Bold;
        shadowText.color = new Color(0f, 0f, 0f, 0.4f);
        shadowText.alignment = TextAnchor.MiddleCenter;
        shadowText.text = "НАЧАТЬ ИГРУ";
        shadowGo.transform.SetSiblingIndex(0);

        LayoutElement buttonLayout = buttonGo.AddComponent<LayoutElement>();
        buttonLayout.minHeight = 56;
        buttonLayout.preferredHeight = 56;

        startButton.onClick.AddListener(OnStartClicked);
    }

    private void CreateLabel(Transform parent, string text, int fontSize, FontStyle style, Color color)
    {
        GameObject go = new GameObject("Label");
        go.transform.SetParent(parent, false);
        Text label = go.AddComponent<Text>();
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.fontSize = fontSize;
        label.fontStyle = style;
        label.color = color;
        label.alignment = TextAnchor.MiddleCenter;
        label.text = text;
        label.resizeTextForBestFit = false;
        LayoutElement layout = go.AddComponent<LayoutElement>();
        layout.minHeight = fontSize + 6;
    }

    private Text CreateInputText(Transform parent)
    {
        GameObject go = new GameObject("Text");
        go.transform.SetParent(parent, false);
        Text text = go.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 16;
        text.color = Color.white;
        text.alignment = TextAnchor.MiddleCenter;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(8, 0);
        rt.offsetMax = new Vector2(-8, 0);
        return text;
    }

    private Text CreatePlaceholder(Transform parent, string placeholderText)
    {
        GameObject go = new GameObject("Placeholder");
        go.transform.SetParent(parent, false);
        Text text = go.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = 16;
        text.color = new Color(0.5f, 0.55f, 0.65f, 0.6f);
        text.alignment = TextAnchor.MiddleCenter;
        text.text = placeholderText;
        RectTransform rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(8, 0);
        rt.offsetMax = new Vector2(-8, 0);
        return text;
    }

    private Sprite MakeRoundedSprite(float radius)
    {
        int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        Color[] pixels = new Color[size * size];
        float r = radius * (size / 16f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Max(0, Mathf.Max(x - r, (size - r) - x));
                float dy = Mathf.Max(0, Mathf.Max(y - r, (size - r) - y));
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = dist > 0 ? Mathf.SmoothStep(1f, 0f, dist / 2f) : 1f;
                pixels[y * size + x] = new Color(1, 1, 1, alpha);
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 64f, 0, SpriteMeshType.FullRect, new Vector4(r, r, r, r));
    }

    private void ApplySettingsToUI()
    {
        SyncSliderInput(foodSpawnRateSlider, foodSpawnRateInput, foodSpawnRateValueText, FoodSpawnRate, "F1");
        SyncSliderInput(foodEnergySlider, foodEnergyInput, foodEnergyValueText, FoodEnergy, "F1");
        SyncSliderInput(playerStartCountSlider, playerStartCountInput, playerStartCountValueText, PlayerStartCount, "0");
        SyncSliderInput(enemyStartCountSlider, enemyStartCountInput, enemyStartCountValueText, EnemyStartCount, "0");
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
            errorText.text = "⚠ " + message;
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