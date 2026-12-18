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

    // Player bacteria
    private Slider playerSpeedSlider;
    private InputField playerSpeedInput;
    private Slider playerEnergySlider;
    private InputField playerEnergyInput;
    private Slider playerSearchSlider;
    private InputField playerSearchInput;
    private Slider playerDivisionSlider;
    private InputField playerDivisionInput;
    private Text playerCostText;

    // Enemy bacteria
    private Slider enemySpeedSlider;
    private InputField enemySpeedInput;
    private Slider enemyEnergySlider;
    private InputField enemyEnergyInput;
    private Slider enemySearchSlider;
    private InputField enemySearchInput;
    private Slider enemyDivisionSlider;
    private InputField enemyDivisionInput;
    private Text enemyCostText;

    private Button startButton;
    private Text errorText;

    private GameObject worldPanel;
    private GameObject playerPanel;
    private GameObject enemyPanel;
    private Button worldTabButton;
    private Button playerTabButton;
    private Button enemyTabButton;

    [Header("Default Values")]
    [SerializeField] private float defaultFoodSpawnRate = 10f;
    [SerializeField] private float defaultFoodEnergy = 10f;
    [SerializeField] private int defaultPlayerStartCount = 1;
    [SerializeField] private int defaultEnemyStartCount = 3;
    [SerializeField] private float defaultPlayerSpeed = 2f;
    [SerializeField] private float defaultPlayerEnergyCapacity = 100f;
    [SerializeField] private float defaultPlayerSearchRadius = 3f;
    [SerializeField] private float defaultPlayerDivisionChance = 4f;
    [SerializeField] private float defaultEnemySpeed = 2f;
    [SerializeField] private float defaultEnemyEnergyCapacity = 100f;
    [SerializeField] private float defaultEnemySearchRadius = 3f;
    [SerializeField] private float defaultEnemyDivisionChance = 4f;

    // Ranges
    private const float MinFoodSpawnRate = 1f;
    private const float MaxFoodSpawnRate = 40f;
    private const float MinFoodEnergy = 1f;
    private const float MaxFoodEnergy = 50f;
    private const int MinPlayerStart = 1;
    private const int MaxPlayerStart = 10;
    private const int MinEnemyStart = 0;
    private const int MaxEnemyStart = 50;
    private const float MinBacteriaSpeed = 0.5f;
    private const float MaxBacteriaSpeed = 10f;
    private const float MinBacteriaEnergy = 10f;
    private const float MaxBacteriaEnergy = 500f;
    private const float MinBacteriaSearch = 0.5f;
    private const float MaxBacteriaSearch = 15f;
    private const float MinDivisionChance = 0f;
    private const float MaxDivisionChance = 20f;

    private const string PrefFoodSpawnRate = "GameSettings_FoodSpawnRate";
    private const string PrefFoodEnergy = "GameSettings_FoodEnergy";
    private const string PrefPlayerStartCount = "GameSettings_PlayerStartCount";
    private const string PrefEnemyStartCount = "GameSettings_EnemyStartCount";
    private const string PrefPlayerSpeed = "GameSettings_PlayerSpeed";
    private const string PrefPlayerEnergy = "GameSettings_PlayerEnergy";
    private const string PrefPlayerSearch = "GameSettings_PlayerSearch";
    private const string PrefPlayerDivision = "GameSettings_PlayerDivision";
    private const string PrefEnemySpeed = "GameSettings_EnemySpeed";
    private const string PrefEnemyEnergy = "GameSettings_EnemyEnergy";
    private const string PrefEnemySearch = "GameSettings_EnemySearch";
    private const string PrefEnemyDivision = "GameSettings_EnemyDivision";

    public float FoodSpawnRate { get; private set; }
    public float FoodEnergy { get; private set; }
    public int PlayerStartCount { get; private set; }
    public int EnemyStartCount { get; private set; }
    public float PlayerSpeed { get; private set; }
    public float PlayerEnergyCapacity { get; private set; }
    public float PlayerSearchRadius { get; private set; }
    public float PlayerDivisionChance { get; private set; }
    public float EnemySpeed { get; private set; }
    public float EnemyEnergyCapacity { get; private set; }
    public float EnemySearchRadius { get; private set; }
    public float EnemyDivisionChance { get; private set; }

    public bool IsDone { get; private set; }
    public bool IsVisible { get; private set; }

    // Boundary visualization toggles
    public bool showWorldBounds = true;
    public bool showFoodSpawnBounds = true;
    public bool showDetectionRanges = true;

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
        PlayerSpeed = PlayerPrefs.GetFloat(PrefPlayerSpeed, defaultPlayerSpeed);
        PlayerEnergyCapacity = PlayerPrefs.GetFloat(PrefPlayerEnergy, defaultPlayerEnergyCapacity);
        PlayerSearchRadius = PlayerPrefs.GetFloat(PrefPlayerSearch, defaultPlayerSearchRadius);
        PlayerDivisionChance = PlayerPrefs.GetFloat(PrefPlayerDivision, defaultPlayerDivisionChance);
        EnemySpeed = PlayerPrefs.GetFloat(PrefEnemySpeed, defaultEnemySpeed);
        EnemyEnergyCapacity = PlayerPrefs.GetFloat(PrefEnemyEnergy, defaultEnemyEnergyCapacity);
        EnemySearchRadius = PlayerPrefs.GetFloat(PrefEnemySearch, defaultEnemySearchRadius);
        EnemyDivisionChance = PlayerPrefs.GetFloat(PrefEnemyDivision, defaultEnemyDivisionChance);

        FoodSpawnRate = Mathf.Clamp(FoodSpawnRate, MinFoodSpawnRate, MaxFoodSpawnRate);
        FoodEnergy = Mathf.Clamp(FoodEnergy, MinFoodEnergy, MaxFoodEnergy);
        PlayerStartCount = Mathf.Clamp(PlayerStartCount, MinPlayerStart, MaxPlayerStart);
        EnemyStartCount = Mathf.Clamp(EnemyStartCount, MinEnemyStart, MaxEnemyStart);
        PlayerSpeed = Mathf.Clamp(PlayerSpeed, MinBacteriaSpeed, MaxBacteriaSpeed);
        PlayerEnergyCapacity = Mathf.Clamp(PlayerEnergyCapacity, MinBacteriaEnergy, MaxBacteriaEnergy);
        PlayerSearchRadius = Mathf.Clamp(PlayerSearchRadius, MinBacteriaSearch, MaxBacteriaSearch);
        PlayerDivisionChance = Mathf.Clamp(PlayerDivisionChance, MinDivisionChance, MaxDivisionChance);
        EnemySpeed = Mathf.Clamp(EnemySpeed, MinBacteriaSpeed, MaxBacteriaSpeed);
        EnemyEnergyCapacity = Mathf.Clamp(EnemyEnergyCapacity, MinBacteriaEnergy, MaxBacteriaEnergy);
        EnemySearchRadius = Mathf.Clamp(EnemySearchRadius, MinBacteriaSearch, MaxBacteriaSearch);
        EnemyDivisionChance = Mathf.Clamp(EnemyDivisionChance, MinDivisionChance, MaxDivisionChance);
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
        panelRect.sizeDelta = new Vector2(920, 820);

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
        CreateTabs(startPanel.transform);

        worldPanel = CreateTabPanel(startPanel.transform);
        playerPanel = CreateTabPanel(startPanel.transform);
        enemyPanel = CreateTabPanel(startPanel.transform);

        CreateSectionLabel(worldPanel.transform, "ПАРАМЕТРЫ МИРА");
        CreateToggleButton(worldPanel.transform, "Показывать границы мира", showWorldBounds, v => showWorldBounds = v,
            "Показывать прямоугольник границ мира для бактерий");
        CreateToggleButton(worldPanel.transform, "Показывать границы спавна еды", showFoodSpawnBounds, v => showFoodSpawnBounds = v,
            "Показывать зону случайного спавна еды");
        CreateToggleButton(worldPanel.transform, "Показывать радиус поиска бактерий", showDetectionRanges, v => showDetectionRanges = v,
            "Показывать круг радиуса обнаружения бактерий");
        CreateDivider(worldPanel.transform, 0.16f);
        CreateSliderInputRow(worldPanel.transform, "Еда в секунду", "Сколько еды появляется каждую секунду",
            FoodSpawnRate, MinFoodSpawnRate, MaxFoodSpawnRate, "F1",
            out foodSpawnRateSlider, out foodSpawnRateInput,
            onValueChanged: v => { FoodSpawnRate = v; SyncSliderInput(foodSpawnRateSlider, foodSpawnRateInput, v, "F1"); });
        CreateSliderInputRow(worldPanel.transform, "Энергия еды", "Сколько энергии даёт один кусочек",
            FoodEnergy, MinFoodEnergy, MaxFoodEnergy, "F1",
            out foodEnergySlider, out foodEnergyInput,
            onValueChanged: v => { FoodEnergy = v; SyncSliderInput(foodEnergySlider, foodEnergyInput, v, "F1"); });

        CreateSectionLabel(playerPanel.transform, "БАКТЕРИЯ ИГРОКА");
        CreateSliderInputRow(playerPanel.transform, "Стартовые клетки", "Сколько ваших бактерий будет в начале",
            PlayerStartCount, MinPlayerStart, MaxPlayerStart, "0",
            out playerStartCountSlider, out playerStartCountInput,
            onValueChanged: v => { PlayerStartCount = Mathf.RoundToInt(v); SyncSliderInput(playerStartCountSlider, playerStartCountInput, v, "0"); },
            wholeNumbers: true);
        CreateSliderInputRow(playerPanel.transform, "Скорость", "Скорость передвижения бактерий игрока",
            PlayerSpeed, MinBacteriaSpeed, MaxBacteriaSpeed, "F1",
            out playerSpeedSlider, out playerSpeedInput,
            onValueChanged: v => { PlayerSpeed = v; SyncSliderInput(playerSpeedSlider, playerSpeedInput, v, "F1"); RefreshCostTexts(); });
        CreateSliderInputRow(playerPanel.transform, "Макс. энергия", "Запас энергии бактерий игрока",
            PlayerEnergyCapacity, MinBacteriaEnergy, MaxBacteriaEnergy, "F0",
            out playerEnergySlider, out playerEnergyInput,
            onValueChanged: v => { PlayerEnergyCapacity = v; SyncSliderInput(playerEnergySlider, playerEnergyInput, v, "F0"); RefreshCostTexts(); });
        CreateSliderInputRow(playerPanel.transform, "Радиус поиска", "Как далеко бактерия видит еду",
            PlayerSearchRadius, MinBacteriaSearch, MaxBacteriaSearch, "F1",
            out playerSearchSlider, out playerSearchInput,
            onValueChanged: v => { PlayerSearchRadius = v; SyncSliderInput(playerSearchSlider, playerSearchInput, v, "F1"); RefreshCostTexts(); });
        CreateSliderInputRow(playerPanel.transform, "Шанс размножения", "Средний шанс деления в секунду (%)",
            PlayerDivisionChance, MinDivisionChance, MaxDivisionChance, "F1",
            out playerDivisionSlider, out playerDivisionInput,
            onValueChanged: v => { PlayerDivisionChance = v; SyncSliderInput(playerDivisionSlider, playerDivisionInput, v, "F1"); RefreshCostTexts(); });
        CreateInfoRow(playerPanel.transform, "Расход энергии", "Сколько энергии тратит одна бактерия", out playerCostText);

        CreateSectionLabel(enemyPanel.transform, "БАКТЕРИЯ ВРАГА");
        CreateSliderInputRow(enemyPanel.transform, "Стартовые клетки", "Сколько вражеских бактерий будет в начале",
            EnemyStartCount, MinEnemyStart, MaxEnemyStart, "0",
            out enemyStartCountSlider, out enemyStartCountInput,
            onValueChanged: v => { EnemyStartCount = Mathf.RoundToInt(v); SyncSliderInput(enemyStartCountSlider, enemyStartCountInput, v, "0"); },
            wholeNumbers: true);
        CreateSliderInputRow(enemyPanel.transform, "Скорость", "Скорость передвижения бактерий врага",
            EnemySpeed, MinBacteriaSpeed, MaxBacteriaSpeed, "F1",
            out enemySpeedSlider, out enemySpeedInput,
            onValueChanged: v => { EnemySpeed = v; SyncSliderInput(enemySpeedSlider, enemySpeedInput, v, "F1"); RefreshCostTexts(); });
        CreateSliderInputRow(enemyPanel.transform, "Макс. энергия", "Запас энергии бактерий врага",
            EnemyEnergyCapacity, MinBacteriaEnergy, MaxBacteriaEnergy, "F0",
            out enemyEnergySlider, out enemyEnergyInput,
            onValueChanged: v => { EnemyEnergyCapacity = v; SyncSliderInput(enemyEnergySlider, enemyEnergyInput, v, "F0"); RefreshCostTexts(); });
        CreateSliderInputRow(enemyPanel.transform, "Радиус поиска", "Как далеко бактерия видит еду",
            EnemySearchRadius, MinBacteriaSearch, MaxBacteriaSearch, "F1",
            out enemySearchSlider, out enemySearchInput,
            onValueChanged: v => { EnemySearchRadius = v; SyncSliderInput(enemySearchSlider, enemySearchInput, v, "F1"); RefreshCostTexts(); });
        CreateSliderInputRow(enemyPanel.transform, "Шанс размножения", "Средний шанс деления в секунду (%)",
            EnemyDivisionChance, MinDivisionChance, MaxDivisionChance, "F1",
            out enemyDivisionSlider, out enemyDivisionInput,
            onValueChanged: v => { EnemyDivisionChance = v; SyncSliderInput(enemyDivisionSlider, enemyDivisionInput, v, "F1"); RefreshCostTexts(); });
        CreateInfoRow(enemyPanel.transform, "Расход энергии", "Сколько энергии тратит одна бактерия", out enemyCostText);

        ShowTab(worldPanel);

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
        overlayImage.sprite = UISprites.Backdrop();
        overlayImage.type = Image.Type.Simple;
        overlayImage.color = new Color(1f, 1f, 1f, 0.82f);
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
        topImg.color = new Color(VisualTokens.Accent.r, VisualTokens.Accent.g, VisualTokens.Accent.b, 0.08f);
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
        bottomImg.color = new Color(VisualTokens.UiInkSoft.r, VisualTokens.UiInkSoft.g, VisualTokens.UiInkSoft.b, 0.14f);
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

    private void CreateTabs(Transform parent)
    {
        GameObject row = new GameObject("Tabs");
        row.transform.SetParent(parent, false);
        HorizontalLayoutGroup h = row.AddComponent<HorizontalLayoutGroup>();
        h.spacing = 8;
        h.childAlignment = TextAnchor.MiddleCenter;
        h.childControlWidth = true;
        h.childControlHeight = true;
        h.childForceExpandWidth = true;
        h.childForceExpandHeight = false;
        LayoutElement le = row.AddComponent<LayoutElement>();
        le.minHeight = 40;
        le.preferredHeight = 40;
        le.flexibleWidth = 1;

        worldTabButton = CreateTabButton(row.transform, "Мир", () => ShowTab(worldPanel));
        playerTabButton = CreateTabButton(row.transform, "Бактерии игрока", () => ShowTab(playerPanel));
        enemyTabButton = CreateTabButton(row.transform, "Бактерии врага", () => ShowTab(enemyPanel));
    }

    private Button CreateTabButton(Transform parent, string label, UnityEngine.Events.UnityAction onClick)
    {
        GameObject go = new GameObject("Tab_" + label);
        go.transform.SetParent(parent, false);
        Image bg = go.AddComponent<Image>();
        bg.sprite = UISprites.Rounded(8f);
        bg.type = Image.Type.Sliced;
        bg.color = new Color(0.18f, 0.26f, 0.35f, 1f);
        Button btn = go.AddComponent<Button>();
        btn.targetGraphic = bg;
        btn.onClick.AddListener(onClick);

        ColorBlock colors = btn.colors;
        colors.normalColor = new Color(0.18f, 0.26f, 0.35f, 1f);
        colors.highlightedColor = new Color(0.24f, 0.35f, 0.46f, 1f);
        colors.pressedColor = new Color(0.14f, 0.20f, 0.28f, 1f);
        colors.selectedColor = new Color(0.24f, 0.35f, 0.46f, 1f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.08f;
        btn.colors = colors;

        GameObject textGo = new GameObject("Text");
        textGo.transform.SetParent(go.transform, false);
        Text t = textGo.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = 17;
        t.fontStyle = FontStyle.Bold;
        t.color = new Color(0.92f, 0.96f, 1f, 1f);
        t.alignment = TextAnchor.MiddleCenter;
        t.text = label;
        t.raycastTarget = false;
        RectTransform tr = textGo.GetComponent<RectTransform>();
        tr.anchorMin = Vector2.zero;
        tr.anchorMax = Vector2.one;
        tr.offsetMin = Vector2.zero;
        tr.offsetMax = Vector2.zero;

        LayoutElement le = go.AddComponent<LayoutElement>();
        le.minHeight = 38;
        le.preferredHeight = 38;
        le.flexibleWidth = 1;
        return btn;
    }

    private GameObject CreateTabPanel(Transform parent)
    {
        GameObject panel = new GameObject("TabPanel");
        panel.transform.SetParent(parent, false);
        VerticalLayoutGroup v = panel.AddComponent<VerticalLayoutGroup>();
        v.spacing = 10;
        v.childAlignment = TextAnchor.UpperCenter;
        v.childControlWidth = true;
        v.childControlHeight = true;
        v.childForceExpandWidth = true;
        v.childForceExpandHeight = false;
        LayoutElement le = panel.AddComponent<LayoutElement>();
        le.flexibleWidth = 1;
        le.minHeight = 220;
        return panel;
    }

    private void ShowTab(GameObject panel)
    {
        if (worldPanel != null) worldPanel.SetActive(panel == worldPanel);
        if (playerPanel != null) playerPanel.SetActive(panel == playerPanel);
        if (enemyPanel != null) enemyPanel.SetActive(panel == enemyPanel);
        SetTabActive(worldTabButton, panel == worldPanel);
        SetTabActive(playerTabButton, panel == playerPanel);
        SetTabActive(enemyTabButton, panel == enemyPanel);
    }

    private void SetTabActive(Button button, bool active)
    {
        if (button == null) return;
        Image bg = button.GetComponent<Image>();
        if (bg != null) bg.color = active ? new Color(0.20f, 0.52f, 0.72f, 1f) : new Color(0.18f, 0.26f, 0.35f, 1f);
        Text t = button.GetComponentInChildren<Text>();
        if (t != null) t.color = active ? new Color(1f, 1f, 1f, 1f) : new Color(0.86f, 0.92f, 0.96f, 1f);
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
        rowLayout.minHeight = 54;
        rowLayout.preferredHeight = 54;
        rowLayout.flexibleWidth = 1;
        rowLayout.flexibleHeight = 0;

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
        sliderLayout.minHeight = 18;
        sliderLayout.preferredHeight = 18;
        sliderLayout.flexibleHeight = 0;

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
        inputLayout.preferredHeight = 30;
        inputLayout.flexibleWidth = 0;
    }

    private void SyncSliderInput(Slider slider, InputField input, float value, string format)
    {
        if (slider != null) slider.SetValueWithoutNotify(value);
        if (input != null) input.SetTextWithoutNotify(value.ToString(format));
    }

    private void CreateInfoRow(Transform parent, string label, string tooltip, out Text valueText)
    {
        GameObject row = new GameObject("Info_" + label);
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
        rowLayout.minHeight = 54;
        rowLayout.preferredHeight = 54;
        rowLayout.flexibleWidth = 1;
        rowLayout.flexibleHeight = 0;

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

        valueText = CreateLabel(row.transform, "", 18, FontStyle.Bold, new Color(0.55f, 0.92f, 0.72f, 1f), TextAnchor.MiddleRight);
        LayoutElement valueLayout = valueText.GetComponent<LayoutElement>();
        valueLayout.flexibleWidth = 1;
        valueLayout.minWidth = 260;
    }

    private void RefreshCostTexts()
    {
        if (playerCostText != null)
            playerCostText.text = $"{BacteriaSim.PreviewMaintenanceCost(PlayerSpeed, PlayerSearchRadius, PlayerEnergyCapacity):F2} / сек\n" +
                $"деление: {BacteriaSim.PreviewDivisionCost(PlayerDivisionChance):F1}";
        if (enemyCostText != null)
            enemyCostText.text = $"{BacteriaSim.PreviewMaintenanceCost(EnemySpeed, EnemySearchRadius, EnemyEnergyCapacity):F2} / сек\n" +
                $"деление: {BacteriaSim.PreviewDivisionCost(EnemyDivisionChance):F1}";
    }

    private Toggle CreateToggleButton(Transform parent, string label, bool initialValue, System.Action<bool> onValueChanged, string tooltip = "")
    {
        GameObject go = new GameObject("Toggle_" + label);
        go.transform.SetParent(parent, false);
        Image bg = go.AddComponent<Image>();
        bg.sprite = UISprites.Rounded(8f);
        bg.type = Image.Type.Sliced;
        bg.color = new Color(0.18f, 0.26f, 0.35f, 1f);
        Toggle toggle = go.AddComponent<Toggle>();
        toggle.targetGraphic = bg;
        toggle.isOn = initialValue;
        toggle.onValueChanged.AddListener(v => onValueChanged(v));

        ColorBlock colors = toggle.colors;
        colors.normalColor = new Color(0.18f, 0.26f, 0.35f, 1f);
        colors.highlightedColor = new Color(0.24f, 0.35f, 0.46f, 1f);
        colors.pressedColor = new Color(0.14f, 0.20f, 0.28f, 1f);
        colors.selectedColor = new Color(0.24f, 0.35f, 0.46f, 1f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.08f;
        toggle.colors = colors;

        GameObject textGo = new GameObject("Text");
        textGo.transform.SetParent(go.transform, false);
        Text t = textGo.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.fontSize = 17;
        t.fontStyle = FontStyle.Bold;
        t.color = new Color(0.92f, 0.96f, 1f, 1f);
        t.alignment = TextAnchor.MiddleCenter;
        t.text = label;
        t.raycastTarget = false;
        RectTransform tr = textGo.GetComponent<RectTransform>();
        tr.anchorMin = Vector2.zero;
        tr.anchorMax = Vector2.one;
        tr.offsetMin = Vector2.zero;
        tr.offsetMax = Vector2.zero;

        LayoutElement le = go.AddComponent<LayoutElement>();
        le.minHeight = 36;
        le.preferredHeight = 36;
        le.flexibleWidth = 1;
        return toggle;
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
        buttonText.fontSize = 22;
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
        buttonLayout.minHeight = 62;
        buttonLayout.preferredHeight = 62;
        buttonLayout.minWidth = 340;
        buttonLayout.preferredWidth = 380;

        startButton.onClick.AddListener(OnStartClicked);
    }

    private Text CreateLabel(Transform parent, string text, int fontSize, FontStyle style, Color color, TextAnchor alignment = TextAnchor.MiddleCenter)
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
        return label;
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
        SyncSliderInput(playerSpeedSlider, playerSpeedInput, PlayerSpeed, "F1");
        SyncSliderInput(playerEnergySlider, playerEnergyInput, PlayerEnergyCapacity, "F0");
        SyncSliderInput(playerSearchSlider, playerSearchInput, PlayerSearchRadius, "F1");
        SyncSliderInput(playerDivisionSlider, playerDivisionInput, PlayerDivisionChance, "F1");
        SyncSliderInput(enemySpeedSlider, enemySpeedInput, EnemySpeed, "F1");
        SyncSliderInput(enemyEnergySlider, enemyEnergyInput, EnemyEnergyCapacity, "F0");
        SyncSliderInput(enemySearchSlider, enemySearchInput, EnemySearchRadius, "F1");
        SyncSliderInput(enemyDivisionSlider, enemyDivisionInput, EnemyDivisionChance, "F1");
        RefreshCostTexts();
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

        if (!float.TryParse(playerSpeedInput.text, out float pSpeed) || pSpeed < MinBacteriaSpeed || pSpeed > MaxBacteriaSpeed)
        { ShowError($"Скорость игрока: {MinBacteriaSpeed:0.#} - {MaxBacteriaSpeed:0.#}"); return false; }
        if (!float.TryParse(playerEnergyInput.text, out float pEnergy) || pEnergy < MinBacteriaEnergy || pEnergy > MaxBacteriaEnergy)
        { ShowError($"Энергия игрока: {MinBacteriaEnergy:0} - {MaxBacteriaEnergy:0}"); return false; }
        if (!float.TryParse(playerSearchInput.text, out float pSearch) || pSearch < MinBacteriaSearch || pSearch > MaxBacteriaSearch)
        { ShowError($"Поиск игрока: {MinBacteriaSearch:0.#} - {MaxBacteriaSearch:0.#}"); return false; }
        if (!float.TryParse(enemySpeedInput.text, out float eSpeed) || eSpeed < MinBacteriaSpeed || eSpeed > MaxBacteriaSpeed)
        { ShowError($"Скорость врага: {MinBacteriaSpeed:0.#} - {MaxBacteriaSpeed:0.#}"); return false; }
        if (!float.TryParse(enemyEnergyInput.text, out float eEnergy) || eEnergy < MinBacteriaEnergy || eEnergy > MaxBacteriaEnergy)
        { ShowError($"Энергия врага: {MinBacteriaEnergy:0} - {MaxBacteriaEnergy:0}"); return false; }
        if (!float.TryParse(enemySearchInput.text, out float eSearch) || eSearch < MinBacteriaSearch || eSearch > MaxBacteriaSearch)
        { ShowError($"Поиск врага: {MinBacteriaSearch:0.#} - {MaxBacteriaSearch:0.#}"); return false; }
        if (!float.TryParse(playerDivisionInput.text, out float pDivision) || pDivision < MinDivisionChance || pDivision > MaxDivisionChance)
        { ShowError($"Размножение игрока: {MinDivisionChance:0.#} - {MaxDivisionChance:0.#}%"); return false; }
        if (!float.TryParse(enemyDivisionInput.text, out float eDivision) || eDivision < MinDivisionChance || eDivision > MaxDivisionChance)
        { ShowError($"Размножение врага: {MinDivisionChance:0.#} - {MaxDivisionChance:0.#}%"); return false; }

        // Apply validated values
        FoodSpawnRate = spawnRate;
        FoodEnergy = energy;
        PlayerStartCount = playerCount;
        EnemyStartCount = enemyCount;
        PlayerSpeed = pSpeed;
        PlayerEnergyCapacity = pEnergy;
        PlayerSearchRadius = pSearch;
        PlayerDivisionChance = pDivision;
        EnemySpeed = eSpeed;
        EnemyEnergyCapacity = eEnergy;
        EnemySearchRadius = eSearch;
        EnemyDivisionChance = eDivision;

        return true;
    }

    private void SaveSettings()
    {
        PlayerPrefs.SetFloat(PrefFoodSpawnRate, FoodSpawnRate);
        PlayerPrefs.SetFloat(PrefFoodEnergy, FoodEnergy);
        PlayerPrefs.SetInt(PrefPlayerStartCount, PlayerStartCount);
        PlayerPrefs.SetInt(PrefEnemyStartCount, EnemyStartCount);
        PlayerPrefs.SetFloat(PrefPlayerSpeed, PlayerSpeed);
        PlayerPrefs.SetFloat(PrefPlayerEnergy, PlayerEnergyCapacity);
        PlayerPrefs.SetFloat(PrefPlayerSearch, PlayerSearchRadius);
        PlayerPrefs.SetFloat(PrefPlayerDivision, PlayerDivisionChance);
        PlayerPrefs.SetFloat(PrefEnemySpeed, EnemySpeed);
        PlayerPrefs.SetFloat(PrefEnemyEnergy, EnemyEnergyCapacity);
        PlayerPrefs.SetFloat(PrefEnemySearch, EnemySearchRadius);
        PlayerPrefs.SetFloat(PrefEnemyDivision, EnemyDivisionChance);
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