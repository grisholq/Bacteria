using UnityEngine;
using UnityEngine.UI;

/// <summary>Start screen with persistent game settings. Creates UI at runtime.</summary>
public sealed class StartScreen : MonoBehaviour
{
    // UI elements (created at runtime)
    private GameObject canvasGo;
    private GameObject mainMenu;
    private Button customButton;
    private RectTransform performanceMenu;
    private RectTransform speedPicker;
    private GameObject startPanel;
    private CulturePreview preview;
    private BalanceConfig previewConfig;
    private event System.Action SettingsApplied;
    public GameObject MenuCanvas => canvasGo;
    public void BindPreview(SimulationWorldFactory world) => preview.Bind(world);
    public void BindEnergyPreview(BalanceConfig config)
    {
        previewConfig = config;
        RefreshCostTexts();
    }
    
    // Food spawn rate
    private Slider foodSpawnRateSlider;
    private InputField foodSpawnRateInput;

    // Food energy
    private Slider foodEnergySlider;
    private InputField foodEnergyInput;

    // Initial food count
    private Slider initialFoodCountSlider;
    private InputField initialFoodCountInput;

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

    private Slider mapSizeSlider;
    private InputField mapSizeInput;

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
    [SerializeField] private int defaultInitialFoodCount = 30;
    [SerializeField] private int defaultPlayerStartCount = SettingsStore.DefaultStartCount;
    [SerializeField] private int defaultEnemyStartCount = SettingsStore.DefaultStartCount;
    [SerializeField] private float defaultPlayerSpeed = 2f;
    [SerializeField] private float defaultPlayerEnergyCapacity = 100f;
    [SerializeField] private float defaultPlayerSearchRadius = 3f;
    [SerializeField] private float defaultPlayerDivisionChance = 4f;
    [SerializeField] private float defaultEnemySpeed = 2f;
    [SerializeField] private float defaultEnemyEnergyCapacity = 100f;
    [SerializeField] private float defaultEnemySearchRadius = 3f;
    [SerializeField] private float defaultEnemyDivisionChance = 4f;
    [SerializeField] private float defaultMapSize = 12.5f;

    private SimulationSettings settings;
    public int LifeLimit(int team) => team == 0 ? settings.PlayerLifeLimit : settings.EnemyLifeLimit;
    public Vector2 PlayerMutations => settings.PlayerMutations;
    public Vector2 EnemyMutations => settings.EnemyMutations;
    private SimulationSettings savedSettings;
    public bool IsBenchmark => savedSettings != null;

    public float FoodSpawnRate { get => settings.FoodSpawnRate; set => settings.FoodSpawnRate = value; }
    public float FoodEnergy { get => settings.FoodEnergy; set => settings.FoodEnergy = value; }
    public int InitialFoodCount { get => settings.InitialFoodCount; set => settings.InitialFoodCount = value; }
    public int PlayerStartCount { get => settings.PlayerStartCount; set => settings.PlayerStartCount = value; }
    public int EnemyStartCount { get => settings.EnemyStartCount; set => settings.EnemyStartCount = value; }
    public float PlayerSpeed { get => settings.PlayerSpeed; set => settings.PlayerSpeed = value; }
    public float PlayerEnergyCapacity { get => settings.PlayerEnergyCapacity; set => settings.PlayerEnergyCapacity = value; }
    public float PlayerSearchRadius { get => settings.PlayerSearchRadius; set => settings.PlayerSearchRadius = value; }
    public float PlayerDivisionChance { get => settings.PlayerDivisionChance; set => settings.PlayerDivisionChance = value; }
    public float EnemySpeed { get => settings.EnemySpeed; set => settings.EnemySpeed = value; }
    public float EnemyEnergyCapacity { get => settings.EnemyEnergyCapacity; set => settings.EnemyEnergyCapacity = value; }
    public float EnemySearchRadius { get => settings.EnemySearchRadius; set => settings.EnemySearchRadius = value; }
    public float EnemyDivisionChance { get => settings.EnemyDivisionChance; set => settings.EnemyDivisionChance = value; }
    public float MapSize
    {
        get { EnsureSettingsLoaded(); return settings.MapSize; }
        set { EnsureSettingsLoaded(); settings.MapSize = value; }
    }

    private void EnsureSettingsLoaded()
    {
        if (settings == null)
            settings = SettingsStore.Load(CreateDefaultSettings());
    }

    public bool IsDone { get; private set; }
    public bool IsVisible { get; private set; }

    // Boundary visualization toggles
    public bool showWorldBounds = true;
    public bool showFoodSpawnBounds = true;
    public bool showDetectionRanges = true;

    private void Awake()
    {
        UIKeyboardNavigation.EnsureEventSystem();
        EnsureSettingsLoaded();
        CreateUI();
        ApplySettingsToUI();
        ShowMainMenu();
    }

    private void Update()
    {
        if (!IsVisible) return;
        UIKeyboardNavigation.Cycle(canvasGo.transform);
        if (performanceMenu.gameObject.activeInHierarchy)
        {
            bool escape = Input.GetKeyDown(KeyCode.Escape);
            bool Inside(RectTransform rect) => RectTransformUtility.RectangleContainsScreenPoint(rect, Input.mousePosition);
            if (escape || (Input.GetMouseButtonDown(0) && !Inside((RectTransform)performanceMenu.parent)
                && !Inside(performanceMenu) && !(speedPicker.gameObject.activeSelf && Inside(speedPicker))))
            {
                performanceMenu.gameObject.SetActive(false);
                if (escape) performanceMenu.parent.GetComponent<Button>().Select();
            }
        }
        if (mainMenu.activeSelf) preview.TickMenu(Time.unscaledTime);
        else preview.Tick(Time.unscaledDeltaTime);
    }

    private SimulationSettings CreateDefaultSettings()
    {
        return SimulationSettings.CreateDefaults(defaultFoodSpawnRate, defaultFoodEnergy,
            defaultInitialFoodCount, defaultPlayerStartCount, defaultEnemyStartCount, defaultPlayerSpeed,
            defaultPlayerEnergyCapacity, defaultPlayerSearchRadius, defaultPlayerDivisionChance,
            defaultEnemySpeed, defaultEnemyEnergyCapacity, defaultEnemySearchRadius,
            defaultEnemyDivisionChance, defaultMapSize);
    }

    public void ShowMainMenu() => ShowScreen(true);

    public void Show() => ShowScreen(false);

    private void ShowScreen(bool home)
    {
        IsVisible = true;
        Time.timeScale = 0f;
        if (canvasGo == null) return;
        performanceMenu.gameObject.SetActive(false);
        canvasGo.SetActive(true);
        mainMenu.SetActive(home);
        startPanel.SetActive(!home);
        preview.SetVisible(!home);
        var events = UnityEngine.EventSystems.EventSystem.current;
        if (events != null)
            events.SetSelectedGameObject(home ? customButton.gameObject :
                worldPanel.activeSelf ? foodSpawnRateSlider.gameObject : worldTabButton.gameObject);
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
        scaler.referenceResolution = new Vector2(1440f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        canvasGo.AddComponent<GraphicRaycaster>();
        if (Application.isPlaying) DontDestroyOnLoad(canvasGo);

        // Full-screen dim + vignette layers
        CreateBackdrop(canvasGo.transform);
        preview = new CulturePreview(canvasGo.transform, this);
        CreateMainMenu();

        UiFactory.CreateVersionLabel(canvasGo.transform);

        // Main panel
        startPanel = new GameObject("StartPanel");
        startPanel.transform.SetParent(canvasGo.transform, false);
        RectTransform panelRect = startPanel.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.5f, 0.5f);
        panelRect.anchorMax = new Vector2(0.5f, 0.5f);
        panelRect.pivot = new Vector2(0.5f, 0.5f);
        panelRect.sizeDelta = new Vector2(856, 950);
        panelRect.anchoredPosition = new Vector2(262, 0);

        Image panelImage = startPanel.AddComponent<Image>();
        panelImage.color = VisualTokens.Panel;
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
        borderImage.color = new Color(0.36f, 0.82f, 0.86f, 0.38f);
        borderImage.sprite = UISprites.RoundedBorder(20f, 2f);
        borderImage.type = Image.Type.Sliced;
        borderImage.raycastTarget = false;
        LayoutElement borderLayout = borderGo.AddComponent<LayoutElement>();
        borderLayout.ignoreLayout = true;
        borderGo.transform.SetAsFirstSibling();

        VerticalLayoutGroup layout = startPanel.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(36, 36, 30, 30);
        layout.spacing = 12;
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
        CreateDivider(worldPanel.transform, 0.16f);
        CreateSliderInputRow(worldPanel.transform, "Размер карты", "Размер игровой области (ширина и высота)",
            MapSize, SettingsStore.MinMapSize, SettingsStore.MaxMapSize, "0",
            out mapSizeSlider, out mapSizeInput,
            onValueChanged: v => { MapSize = v; SyncSliderInput(mapSizeSlider, mapSizeInput, v, "0"); },
            wholeNumbers: true);
        CreateSliderInputRow(worldPanel.transform, "Еда в секунду", "Сколько еды появляется каждую секунду",
            FoodSpawnRate, SettingsStore.MinFoodSpawnRate, SettingsStore.MaxFoodSpawnRate, "F1",
            out foodSpawnRateSlider, out foodSpawnRateInput,
            onValueChanged: v => { FoodSpawnRate = v; SyncSliderInput(foodSpawnRateSlider, foodSpawnRateInput, v, "F1"); });
        CreateSliderInputRow(worldPanel.transform, "Энергия еды", "Сколько энергии даёт один кусочек",
            FoodEnergy, SettingsStore.MinFoodEnergy, SettingsStore.MaxFoodEnergy, "F1",
            out foodEnergySlider, out foodEnergyInput,
            onValueChanged: v => { FoodEnergy = v; SyncSliderInput(foodEnergySlider, foodEnergyInput, v, "F1"); });
        CreateSliderInputRow(worldPanel.transform, "Еда в начале", "Количество еды при старте игры",
            InitialFoodCount, SettingsStore.MinInitialFood, SettingsStore.MaxInitialFood, "0",
            out initialFoodCountSlider, out initialFoodCountInput,
            onValueChanged: v => { InitialFoodCount = Mathf.RoundToInt(v); SyncSliderInput(initialFoodCountSlider, initialFoodCountInput, v, "0"); },
            wholeNumbers: true);

        CreateSectionLabel(worldPanel.transform, "СТАРТОВАЯ ПОПУЛЯЦИЯ");
        CreateSliderInputRow(worldPanel.transform, "Клетки игрока", "Сколько ваших бактерий будет в начале",
            PlayerStartCount, SettingsStore.MinStartCount, SettingsStore.MaxStartCount, "0",
            out playerStartCountSlider, out playerStartCountInput,
            onValueChanged: v => { PlayerStartCount = Mathf.RoundToInt(v); SyncSliderInput(playerStartCountSlider, playerStartCountInput, v, "0"); },
            wholeNumbers: true);
        CreateSliderInputRow(worldPanel.transform, "Клетки врага", "Сколько вражеских бактерий будет в начале",
            EnemyStartCount, SettingsStore.MinStartCount, SettingsStore.MaxStartCount, "0",
            out enemyStartCountSlider, out enemyStartCountInput,
            onValueChanged: v => { EnemyStartCount = Mathf.RoundToInt(v); SyncSliderInput(enemyStartCountSlider, enemyStartCountInput, v, "0"); },
            wholeNumbers: true);
        CreateSectionLabel(playerPanel.transform, "ХАРАКТЕРИСТИКИ ИГРОКА");
        CreateSliderInputRow(playerPanel.transform, "Скорость", "Скорость передвижения бактерий игрока",
            PlayerSpeed, SettingsStore.MinBacteriaSpeed, SettingsStore.MaxBacteriaSpeed, "F1",
            out playerSpeedSlider, out playerSpeedInput,
            onValueChanged: v => { PlayerSpeed = v; SyncSliderInput(playerSpeedSlider, playerSpeedInput, v, "F1"); RefreshCostTexts(); });
        CreateSliderInputRow(playerPanel.transform, "Макс. энергия", "Запас энергии бактерий игрока",
            PlayerEnergyCapacity, SettingsStore.MinBacteriaEnergy, SettingsStore.MaxBacteriaEnergy, "F0",
            out playerEnergySlider, out playerEnergyInput,
            onValueChanged: v => { PlayerEnergyCapacity = v; SyncSliderInput(playerEnergySlider, playerEnergyInput, v, "F0"); RefreshCostTexts(); });
        CreateSliderInputRow(playerPanel.transform, "Радиус поиска", "Как далеко бактерия видит еду",
            PlayerSearchRadius, SettingsStore.MinBacteriaSearch, SettingsStore.MaxBacteriaSearch, "F1",
            out playerSearchSlider, out playerSearchInput,
            onValueChanged: v => { PlayerSearchRadius = v; SyncSliderInput(playerSearchSlider, playerSearchInput, v, "F1"); RefreshCostTexts(); });
        CreateSliderInputRow(playerPanel.transform, "Шанс размножения", "Макс. шанс за секунду (%)",
            PlayerDivisionChance, SettingsStore.MinDivisionChance, SettingsStore.MaxDivisionChance, "F1",
            out playerDivisionSlider, out playerDivisionInput,
            onValueChanged: v => { PlayerDivisionChance = v; SyncSliderInput(playerDivisionSlider, playerDivisionInput, v, "F1"); RefreshCostTexts(); });
        CreateLifeLimitRow(playerPanel.transform, 0);
        CreateMutationRows(playerPanel.transform, true);
        CreateInfoRow(playerPanel.transform, "Расход энергии", "Сколько энергии тратит одна бактерия", out playerCostText);

        CreateSectionLabel(enemyPanel.transform, "ХАРАКТЕРИСТИКИ ВРАГА");
        CreateSliderInputRow(enemyPanel.transform, "Скорость", "Скорость передвижения бактерий врага",
            EnemySpeed, SettingsStore.MinBacteriaSpeed, SettingsStore.MaxBacteriaSpeed, "F1",
            out enemySpeedSlider, out enemySpeedInput,
            onValueChanged: v => { EnemySpeed = v; SyncSliderInput(enemySpeedSlider, enemySpeedInput, v, "F1"); RefreshCostTexts(); });
        CreateSliderInputRow(enemyPanel.transform, "Макс. энергия", "Запас энергии бактерий врага",
            EnemyEnergyCapacity, SettingsStore.MinBacteriaEnergy, SettingsStore.MaxBacteriaEnergy, "F0",
            out enemyEnergySlider, out enemyEnergyInput,
            onValueChanged: v => { EnemyEnergyCapacity = v; SyncSliderInput(enemyEnergySlider, enemyEnergyInput, v, "F0"); RefreshCostTexts(); });
        CreateSliderInputRow(enemyPanel.transform, "Радиус поиска", "Как далеко бактерия видит еду",
            EnemySearchRadius, SettingsStore.MinBacteriaSearch, SettingsStore.MaxBacteriaSearch, "F1",
            out enemySearchSlider, out enemySearchInput,
            onValueChanged: v => { EnemySearchRadius = v; SyncSliderInput(enemySearchSlider, enemySearchInput, v, "F1"); RefreshCostTexts(); });
        CreateSliderInputRow(enemyPanel.transform, "Шанс размножения", "Макс. шанс за секунду (%)",
            EnemyDivisionChance, SettingsStore.MinDivisionChance, SettingsStore.MaxDivisionChance, "F1",
            out enemyDivisionSlider, out enemyDivisionInput,
            onValueChanged: v => { EnemyDivisionChance = v; SyncSliderInput(enemyDivisionSlider, enemyDivisionInput, v, "F1"); RefreshCostTexts(); });
        CreateLifeLimitRow(enemyPanel.transform, 1);
        CreateMutationRows(enemyPanel.transform, false);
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

        if (Application.isPlaying) UIKeyboardNavigation.Prepare(canvasGo.transform, null);
    }

    private void CreateMainMenu()
    {
        mainMenu = new GameObject("MainMenu", typeof(RectTransform));
        var root = (RectTransform)mainMenu.transform;
        root.SetParent(canvasGo.transform, false);
        UiFactory.StretchFull(root);
        preview.CreateMenuCells(root);
        var title = UiFactory.CreateLabel(root, "Эволюция бактерий", 76, FontStyle.Bold,
            Color.white, TextAnchor.MiddleCenter, "Title", false);
        title.rectTransform.sizeDelta = new Vector2(960, 112);
        title.rectTransform.anchoredPosition = new Vector2(0, 144);
        title.gameObject.AddComponent<Shadow>().effectColor = VisualTokens.Panel;

        var campaign = UiFactory.CreateButton(root, "CampaignButton", "Кампания",
            VisualTokens.Panel, VisualTokens.Surface, VisualTokens.Surface, VisualTokens.Panel,
            tintBackground: false, radius: 16, fontSize: 30, labelColor: VisualTokens.UiPaper);
        campaign.interactable = false;
        customButton = UiFactory.CreateButton(root, "CustomButton", "Своя симуляция",
            VisualTokens.Mint, Color.Lerp(VisualTokens.Mint, Color.white, .35f), VisualTokens.Accent,
            tintBackground: false, radius: 16, fontSize: 30, labelColor: VisualTokens.Panel);
        customButton.onClick.AddListener(Show);
        var top = (RectTransform)campaign.transform;
        var bottom = (RectTransform)customButton.transform;
        top.sizeDelta = bottom.sizeDelta = new Vector2(460, 84);
        top.anchoredPosition = new Vector2(0, -10);
        bottom.anchoredPosition = new Vector2(0, -114);
        CreatePerformanceMenu(root);
        mainMenu.SetActive(false);
    }

    private void CreatePerformanceMenu(Transform root)
    {
        var toggle = UiFactory.CreateButton(root, "PerformanceButton", "",
            VisualTokens.Surface, VisualTokens.UiInkSoft, VisualTokens.Panel, tintBackground: false, radius: 128);
        var circle = (RectTransform)toggle.transform;
        circle.anchorMin = circle.anchorMax = circle.pivot = Vector2.right;
        circle.sizeDelta = new Vector2(64, 64);
        circle.anchoredPosition = new Vector2(-28, 64);
        UiFactory.StatIcon(circle, "Производительность", VisualTokens.Mint);
        ((RectTransform)circle.Find("Icon")).sizeDelta = new Vector2(46, 46);

        performanceMenu = new GameObject("PerformanceMenu", typeof(RectTransform)).GetComponent<RectTransform>();
        performanceMenu.SetParent(circle, false);
        performanceMenu.anchorMin = performanceMenu.anchorMax = Vector2.one;
        performanceMenu.pivot = Vector2.right;
        performanceMenu.anchoredPosition = new Vector2(0, 12);
        performanceMenu.sizeDelta = new Vector2(392, 140);
        var bg = performanceMenu.gameObject.AddComponent<Image>();
        bg.sprite = UISprites.Rounded(16);
        bg.type = Image.Type.Sliced;
        bg.color = VisualTokens.Panel;

        var benchmark = UiFactory.CreateButton(performanceMenu, "BenchmarkButton",
            "Запустить тест производительности", VisualTokens.Surface, VisualTokens.Accent,
            VisualTokens.Mint, tintBackground: false, radius: 10f);
        var history = UiFactory.CreateButton(performanceMenu, "HistoryButton", "История замеров",
            VisualTokens.Surface, VisualTokens.Accent, VisualTokens.Mint, tintBackground: false, radius: 10f);
        var top = (RectTransform)benchmark.transform;
        var bottom = (RectTransform)history.transform;
        top.sizeDelta = bottom.sizeDelta = new Vector2(368, 54);
        top.anchoredPosition = new Vector2(0, 31);
        bottom.anchoredPosition = new Vector2(0, -31);
        benchmark.gameObject.AddComponent<BenchmarkSpeedPicker>().Initialize(benchmark, StartBenchmark);
        speedPicker = (RectTransform)top.Find("BenchmarkSpeeds");
        history.onClick.AddListener(() => BenchmarkResultsView.OpenHistory(this));
        performanceMenu.gameObject.SetActive(false);
        toggle.onClick.AddListener(() =>
        {
            performanceMenu.gameObject.SetActive(!performanceMenu.gameObject.activeSelf);
            if (performanceMenu.gameObject.activeSelf) benchmark.Select();
        });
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
        overlayImage.color = new Color(0.015f, 0.04f, 0.085f, 0.42f);
    }

    private void CreateTitleSection(Transform parent)
    {
        CreateLabel(parent, "Своя симуляция", 34, FontStyle.Bold, Color.white, TextAnchor.MiddleLeft);
    }
    private void CreateSectionLabel(Transform parent, string text)
    {
        CreateLabel(parent, text, 18, FontStyle.Bold, VisualTokens.Mint, TextAnchor.MiddleLeft);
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
        Button btn = UiFactory.CreateButton(parent, "Tab_" + label, label,
            new Color(0.18f, 0.26f, 0.35f, 1f), new Color(0.24f, 0.35f, 0.46f, 1f),
            new Color(0.14f, 0.20f, 0.28f, 1f), fontSize: 17,
            labelColor: new Color(0.92f, 0.96f, 1f, 1f));
        btn.onClick.AddListener(onClick);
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
        bg.color = Color.white;
        Color accent = button == enemyTabButton ? VisualTokens.Rival : button == playerTabButton ? VisualTokens.Ally : VisualTokens.Mint;
        Color normal = active ? accent : VisualTokens.Surface;
        Color focus = active ? Color.Lerp(accent, Color.white, 0.35f) : new Color(0.16f, 0.32f, 0.41f);
        UiFactory.SetColors(button, normal, focus, focus, focus);
        Text t = button.GetComponentInChildren<Text>();
        if (t != null) t.color = active ? VisualTokens.Panel : new Color(0.86f, 0.92f, 0.96f, 1f);
    }

    private void CreateLifeLimitRow(Transform parent, int team)
    {
        Slider slider = null;
        InputField input = null;
        void Display() => SyncSliderInput(slider, input, LifeLimit(team), "0");
        CreateSliderInputRow(parent, "Предел жизни", "1 такт = 1 секунда симуляции",
            LifeLimit(team), SettingsStore.MinLifeLimit, SettingsStore.MaxLifeLimit, "0",
            out slider, out input, value =>
            {
                if (team == 0) settings.PlayerLifeLimit = (int)value;
                else settings.EnemyLifeLimit = (int)value;
                Display();
            }, wholeNumbers: true);
        SettingsApplied += Display;
    }

    private void CreateMutationRows(Transform parent, bool player)
    {
        parent.GetComponent<VerticalLayoutGroup>().spacing = 5;
        var header = new GameObject("MutationHeader", typeof(HorizontalLayoutGroup)).GetComponent<HorizontalLayoutGroup>();
        header.transform.SetParent(parent, false);
        header.childAlignment = TextAnchor.MiddleLeft;
        header.childControlWidth = header.childControlHeight = true;
        header.childForceExpandWidth = false;
        var summary = CreateLabel(header.transform, "", 17, FontStyle.Bold, VisualTokens.Mint, TextAnchor.MiddleLeft);
        summary.GetComponent<LayoutElement>().flexibleWidth = 1;
        var reset = UiFactory.CreateButton(header.transform, "ResetMutations", "Сбросить до 0–10%",
            VisualTokens.Surface, VisualTokens.Accent, VisualTokens.Mint, tintBackground: false, fontSize: 15);
        var size = reset.GetComponent<LayoutElement>();
        size.flexibleWidth = 0;
        size.minWidth = 184;

        Vector2 Range() => player ? PlayerMutations : EnemyMutations;
        MutationSlider slider = null;
        InputField lowInput = null, highInput = null;
        void Display()
        {
            var range = Range();
            slider.Display(range.x, range.y);
            lowInput.SetTextWithoutNotify(range.x.ToString("F1"));
            highInput.SetTextWithoutNotify(range.y.ToString("F1"));
            summary.text = $"Изменение при рождении   ·   в среднем {(range.x + range.y) / 2f:0.##}%";
        }
        void Set(Vector2 range)
        {
            if (player) settings.PlayerMutations = SettingsStore.MutationRange(range);
            else settings.EnemyMutations = SettingsStore.MutationRange(range);
            Display();
        }
        CreateSliderInputRow(parent, "Мутации (%)", "От минимума до максимума",
            Range().y, 0, SettingsStore.MaxMutation, "F1", out var high, out highInput,
            v => Set(new Vector2(Mathf.Min(v, Range().x), v)), mutation: true);
        slider = (MutationSlider)high;
        void SetLow(float v) => Set(new Vector2(v, Mathf.Max(v, Range().y)));
        slider.Initialize(SetLow);
        lowInput = Instantiate(highInput, highInput.transform.parent, false);
        lowInput.name = "MinimumInput";
        lowInput.transform.SetAsFirstSibling();
        lowInput.onEndEdit.AddListener(text =>
        {
            if (ParseMutation(text, out float value)) SetLow(Mathf.Clamp(value, 0, SettingsStore.MaxMutation));
            else Display();
        });
        reset.onClick.AddListener(() => Set(SimulationSettings.DefaultMutations));
        SettingsApplied += Display;
        Display();
    }

    private static bool ParseMutation(string text, out float value) =>
        float.TryParse(text.Replace(',', '.'), System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture, out value) && float.IsFinite(value);

    private void CreateSliderInputRow(Transform parent, string label, string tooltip, float defaultValue,
        float min, float max, string format,
        out Slider slider, out InputField input,
        System.Action<float> onValueChanged, bool wholeNumbers = false, bool mutation = false)
    {
        GameObject row = new GameObject("Row_" + label);
        row.transform.SetParent(parent, false);
        Image rowBg = row.AddComponent<Image>();
        rowBg.color = VisualTokens.Surface;
        rowBg.sprite = UISprites.Rounded(10f);
        rowBg.type = Image.Type.Sliced;
        rowBg.raycastTarget = false;

        HorizontalLayoutGroup hLayout = row.AddComponent<HorizontalLayoutGroup>();
        hLayout.padding = new RectOffset(14, 14, 4, 4);
        hLayout.spacing = 16;
        hLayout.childAlignment = TextAnchor.MiddleCenter;
        hLayout.childControlWidth = true;
        hLayout.childControlHeight = true;
        hLayout.childForceExpandWidth = false;
        hLayout.childForceExpandHeight = false;

        LayoutElement rowLayout = row.AddComponent<LayoutElement>();
        rowLayout.minHeight = rowLayout.preferredHeight = parent == worldPanel.transform ? 76 : 60;
        rowLayout.flexibleWidth = 1;
        rowLayout.flexibleHeight = 0;

        UiFactory.StatIcon(row.transform, label, parent == enemyPanel.transform || label == "Клетки врага"
            ? VisualTokens.Rival : parent == playerPanel.transform || label == "Клетки игрока" ? VisualTokens.Ally : VisualTokens.Mint);
        GameObject labelContainer = new GameObject("LabelContainer");
        labelContainer.transform.SetParent(row.transform, false);
        VerticalLayoutGroup labelVLayout = labelContainer.AddComponent<VerticalLayoutGroup>();
        labelVLayout.spacing = 3;
        labelVLayout.childAlignment = TextAnchor.MiddleLeft;
        labelVLayout.childControlWidth = true;
        labelVLayout.childControlHeight = true;
        labelVLayout.childForceExpandHeight = false;

        CreateLabel(labelContainer.transform, label, 18, FontStyle.Bold, new Color(0.96f, 0.98f, 1f, 1f), TextAnchor.MiddleLeft);
        CreateLabel(labelContainer.transform, tooltip, 15, FontStyle.Normal, new Color(0.78f, 0.85f, 0.91f, 1f), TextAnchor.MiddleLeft);

        LayoutElement labelLayout = labelContainer.AddComponent<LayoutElement>();
        labelLayout.minWidth = mutation ? 220 : 280;
        labelLayout.preferredWidth = mutation ? 220 : 334;
        labelLayout.flexibleWidth = 0;

        GameObject sliderInputContainer = new GameObject("SliderInputContainer");
        sliderInputContainer.transform.SetParent(row.transform, false);
        HorizontalLayoutGroup siLayout = sliderInputContainer.AddComponent<HorizontalLayoutGroup>();
        siLayout.spacing = 12;
        siLayout.childAlignment = TextAnchor.MiddleCenter;
        siLayout.childControlWidth = true;
        siLayout.childControlHeight = true;
        siLayout.childForceExpandWidth = false;
        siLayout.childForceExpandHeight = false;

        LayoutElement siLayoutEl = sliderInputContainer.AddComponent<LayoutElement>();
        siLayoutEl.flexibleWidth = 1;
        siLayoutEl.minWidth = 260;

        // Slider
        GameObject sliderGo = new GameObject("Slider");
        sliderGo.transform.SetParent(sliderInputContainer.transform, false);
        slider = mutation ? sliderGo.AddComponent<MutationSlider>() : sliderGo.AddComponent<Slider>();
        slider.wholeNumbers = wholeNumbers;
        slider.minValue = min;
        slider.maxValue = max;
        slider.value = defaultValue;

        Image sliderBg = sliderGo.AddComponent<Image>();
        sliderBg.color = new Color(0.22f, 0.29f, 0.37f, 1f);
        sliderBg.sprite = UISprites.Rounded(6f);
        sliderBg.type = Image.Type.Sliced;

        GameObject fillArea = new GameObject("FillArea");
        fillArea.transform.SetParent(sliderGo.transform, false);
        RectTransform fillAreaRect = fillArea.AddComponent<RectTransform>();
        fillAreaRect.anchorMin = new Vector2(0, 0.25f);
        fillAreaRect.anchorMax = new Vector2(1, 0.75f);
        fillAreaRect.offsetMin = Vector2.zero;
        fillAreaRect.offsetMax = Vector2.zero;
        Image fillImg = fillArea.AddComponent<Image>();
        fillImg.color = parent == enemyPanel.transform || label == "Клетки врага" ? VisualTokens.Rival
            : parent == playerPanel.transform || label == "Клетки игрока" ? VisualTokens.Ally : VisualTokens.Mint;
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
        handleRect.sizeDelta = new Vector2(20, 6);
        Image handleImg = handle.AddComponent<Image>();
        handleImg.color = new Color(0.95f, 0.98f, 0.96f, 1f);
        handleImg.sprite = UISprites.Rounded(9f);
        handleImg.type = Image.Type.Sliced;
        handleImg.raycastTarget = false;
        slider.handleRect = handleRect;
        slider.targetGraphic = handleImg;

        ColorBlock sliderColors = slider.colors;
        sliderColors.normalColor = Color.white;
        sliderColors.highlightedColor = new Color(0.88f, 0.96f, 0.92f, 1f);
        sliderColors.pressedColor = new Color(0.80f, 0.90f, 0.86f, 1f);
        sliderColors.selectedColor = new Color(1f, 0.83f, 0.34f);
        sliderColors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 1f);
        sliderColors.colorMultiplier = 1f;
        sliderColors.fadeDuration = 0.08f;
        slider.colors = sliderColors;



        LayoutElement sliderLayout = sliderGo.AddComponent<LayoutElement>();
        sliderLayout.flexibleWidth = 1;
        sliderLayout.minWidth = 180;
        sliderLayout.minHeight = 14;
        sliderLayout.preferredHeight = 14;
        sliderLayout.flexibleHeight = 0;

        // Input field
        GameObject inputGo = new GameObject("InputField");
        inputGo.transform.SetParent(sliderInputContainer.transform, false);
        Image inputBg = inputGo.AddComponent<Image>();
        inputBg.color = Color.white;
        inputBg.sprite = UISprites.Rounded(8f);
        inputBg.type = Image.Type.Sliced;

        input = inputGo.AddComponent<InputField>();
        input.targetGraphic = inputBg;
        input.text = defaultValue.ToString(format);
        input.contentType = wholeNumbers ? InputField.ContentType.IntegerNumber : InputField.ContentType.DecimalNumber;
        if (mutation) input.contentType = InputField.ContentType.Standard;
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

        Color original = rowBg.color;
        SettingsApplied += () =>
        {
            defaultValue = capturedSlider.value;
            rowBg.color = original;
            capturedInput.textComponent.color = Color.white;
        };
        void Change(float value)
        {
            onValueChanged(value);
            bool changed = !Mathf.Approximately(defaultValue, value);
            rowBg.color = changed ? Color.Lerp(original, fillImg.color, 0.16f) : original;
            capturedInput.textComponent.color = changed ? fillImg.color : Color.white;
            preview.Invalidate();
            errorText.text = "";
        }
        slider.onValueChanged.AddListener(Change);
        input.onEndEdit.AddListener(s => {
            bool parsed = mutation
                ? ParseMutation(s, out float val)
                : float.TryParse(s, out val);
            if (parsed && !float.IsNaN(val) && !float.IsInfinity(val))
            {
                val = Mathf.Clamp(val, capturedMin, capturedMax);
                if (capturedWholeNumbers) val = Mathf.Round(val);
                capturedSlider.SetValueWithoutNotify(val);
                capturedInput.SetTextWithoutNotify(val.ToString(capturedFormat));
                Change(val);
            }
            else
            {
                capturedInput.SetTextWithoutNotify(capturedSlider.value.ToString(capturedFormat));
            }
        });

        LayoutElement inputLayout = inputGo.AddComponent<LayoutElement>();
        inputLayout.minWidth = 84;
        inputLayout.preferredWidth = 92;
        inputLayout.preferredHeight = 40;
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
        rowBg.color = VisualTokens.Surface;
        rowBg.sprite = UISprites.Rounded(10f);
        rowBg.type = Image.Type.Sliced;
        rowBg.raycastTarget = false;

        HorizontalLayoutGroup hLayout = row.AddComponent<HorizontalLayoutGroup>();
        hLayout.padding = new RectOffset(14, 14, 4, 4);
        hLayout.spacing = 16;
        hLayout.childAlignment = TextAnchor.MiddleCenter;
        hLayout.childControlWidth = true;
        hLayout.childControlHeight = true;
        hLayout.childForceExpandWidth = false;
        hLayout.childForceExpandHeight = false;

        LayoutElement rowLayout = row.AddComponent<LayoutElement>();
        rowLayout.minHeight = rowLayout.preferredHeight = 60;
        rowLayout.flexibleWidth = 1;
        rowLayout.flexibleHeight = 0;

        UiFactory.StatIcon(row.transform, label, parent == enemyPanel.transform || label == "Клетки врага"
            ? VisualTokens.Rival : parent == playerPanel.transform || label == "Клетки игрока" ? VisualTokens.Ally : VisualTokens.Mint);
        GameObject labelContainer = new GameObject("LabelContainer");
        labelContainer.transform.SetParent(row.transform, false);
        VerticalLayoutGroup labelVLayout = labelContainer.AddComponent<VerticalLayoutGroup>();
        labelVLayout.spacing = 3;
        labelVLayout.childAlignment = TextAnchor.MiddleLeft;
        labelVLayout.childControlWidth = true;
        labelVLayout.childControlHeight = true;
        labelVLayout.childForceExpandHeight = false;
        CreateLabel(labelContainer.transform, label, 18, FontStyle.Bold, new Color(0.96f, 0.98f, 1f, 1f), TextAnchor.MiddleLeft);
        CreateLabel(labelContainer.transform, tooltip, 15, FontStyle.Normal, new Color(0.78f, 0.85f, 0.91f, 1f), TextAnchor.MiddleLeft);
        LayoutElement labelLayout = labelContainer.AddComponent<LayoutElement>();
        labelLayout.minWidth = 280;
        labelLayout.preferredWidth = 334;
        labelLayout.flexibleWidth = 0;

        valueText = CreateLabel(row.transform, "", 18, FontStyle.Bold, new Color(0.55f, 0.92f, 0.72f, 1f), TextAnchor.MiddleRight);
        LayoutElement valueLayout = valueText.GetComponent<LayoutElement>();
        valueLayout.flexibleWidth = 1;
        valueLayout.minWidth = 260;
    }

    private void RefreshCostTexts()
    {
        if (previewConfig == null) return;
        if (playerCostText != null)
            playerCostText.text = CostText(PlayerSpeed, PlayerSearchRadius, PlayerEnergyCapacity, PlayerDivisionChance);
        if (enemyCostText != null)
            enemyCostText.text = CostText(EnemySpeed, EnemySearchRadius, EnemyEnergyCapacity, EnemyDivisionChance);
    }

    private string CostText(float speed, float radius, float capacity, float chancePercent)
    {
        float actualCapacity = previewConfig.EffectiveEnergyCapacity(capacity);
        float drain = BacteriaEnergySystem.MaintenanceCost(speed, radius, actualCapacity, previewConfig.baseMaintenanceCost);
        float cost = BacteriaEnergySystem.DivisionCost(chancePercent * 0.01f, actualCapacity);
        return $"{drain:F2} / сек\nрождение: {cost:F1}";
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

        UiFactory.SetColors(toggle, new Color(0.18f, 0.26f, 0.35f, 1f), new Color(0.24f, 0.35f, 0.46f, 1f),
            new Color(0.14f, 0.20f, 0.28f, 1f), new Color(0.24f, 0.35f, 0.46f, 1f));

        UiFactory.StretchFull(UiFactory.CreateLabel(go.transform, label, 17, FontStyle.Bold,
            new Color(0.92f, 0.96f, 1f, 1f), TextAnchor.MiddleCenter, "Text", false).rectTransform);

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
        rowLayout.childControlWidth = true;
        rowLayout.childControlHeight = true;
        rowLayout.childForceExpandWidth = false;
        rowLayout.childForceExpandHeight = false;

        rowLayout.spacing = 12;
        var back = UiFactory.CreateButton(buttonRow.transform, "BackButton", "Назад",
            VisualTokens.Surface, VisualTokens.Accent, VisualTokens.Mint, tintBackground: false, fontSize: 20);
        var backSize = back.GetComponent<LayoutElement>();
        backSize.minWidth = backSize.preferredWidth = 180;
        backSize.flexibleWidth = 0;
        backSize.minHeight = backSize.preferredHeight = 62;
        back.onClick.AddListener(ShowMainMenu);

        GameObject buttonGo = new GameObject("StartButton");
        buttonGo.transform.SetParent(buttonRow.transform, false);
        startButton = buttonGo.AddComponent<Button>();

        Image buttonBg = buttonGo.AddComponent<Image>();
        buttonBg.color = Color.white;
        buttonBg.sprite = UISprites.Rounded(10f);
        buttonBg.type = Image.Type.Sliced;
        startButton.targetGraphic = buttonBg;

        Color focus = Color.Lerp(VisualTokens.Mint, Color.white, 0.35f);
        UiFactory.SetColors(startButton, VisualTokens.Mint, focus, VisualTokens.Accent, focus);
        UiFactory.StretchFull(UiFactory.CreateLabel(buttonGo.transform, "Начать симуляцию", 22, FontStyle.Bold,
            VisualTokens.Panel, TextAnchor.MiddleCenter, "Text", false).rectTransform);
        LayoutElement buttonLayout = buttonGo.AddComponent<LayoutElement>();
        buttonLayout.minHeight = 62;
        buttonLayout.preferredHeight = 62;
        buttonLayout.minWidth = 340;
        buttonLayout.preferredWidth = 380;
        buttonLayout.flexibleWidth = 1;

        startButton.onClick.AddListener(OnStartClicked);

    }

    public int BenchmarkSpeed { get; private set; } = 1;

    public void StartBenchmark(int speed)
    {
        if (IsDone) return;
        BenchmarkSpeed = speed;
        savedSettings = settings;
        settings = BenchmarkProfile.Create();
        Hide();
        Time.timeScale = 1f;
        IsDone = true;
    }

    private Text CreateLabel(Transform parent, string text, int fontSize, FontStyle style, Color color, TextAnchor alignment = TextAnchor.MiddleCenter)
    {
        return UiFactory.CreateLabel(parent, text, fontSize, style, color, alignment);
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
        SyncSliderInput(mapSizeSlider, mapSizeInput, MapSize, "0");
        SyncSliderInput(foodSpawnRateSlider, foodSpawnRateInput, FoodSpawnRate, "F1");
        SyncSliderInput(foodEnergySlider, foodEnergyInput, FoodEnergy, "F1");
        SyncSliderInput(initialFoodCountSlider, initialFoodCountInput, InitialFoodCount, "0");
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
        SettingsApplied?.Invoke();
        preview.Invalidate();
        errorText.text = "";
        RefreshCostTexts();
    }

    private void OnStartClicked()
    {
        SimulationSettingsText raw = new SimulationSettingsText
        {
            MapSize = mapSizeInput.text,
            FoodSpawnRate = foodSpawnRateInput.text,
            FoodEnergy = foodEnergyInput.text,
            InitialFoodCount = initialFoodCountInput.text,
            PlayerStartCount = playerStartCountInput.text,
            EnemyStartCount = enemyStartCountInput.text,
            PlayerSpeed = playerSpeedInput.text,
            PlayerEnergyCapacity = playerEnergyInput.text,
            PlayerSearchRadius = playerSearchInput.text,
            PlayerDivisionChance = playerDivisionInput.text,
            EnemySpeed = enemySpeedInput.text,
            EnemyEnergyCapacity = enemyEnergyInput.text,
            EnemySearchRadius = enemySearchInput.text,
            EnemyDivisionChance = enemyDivisionInput.text
        };

        if (!SettingsStore.TryValidate(raw, out SimulationSettings validated, out string validationError))
        {
            ShowError(validationError);
            return;
        }

        validated.PlayerLifeLimit = settings.PlayerLifeLimit;
        validated.EnemyLifeLimit = settings.EnemyLifeLimit;
        validated.PlayerMutations = PlayerMutations;
        validated.EnemyMutations = EnemyMutations;
        settings = validated;
        SettingsStore.Save(settings);

        Hide();
        Time.timeScale = 1f;
        IsDone = true;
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
        if (IsBenchmark)
        {
            settings = savedSettings;
            savedSettings = null;
            ShowMainMenu();
            return;
        }
        settings = SettingsStore.Load(CreateDefaultSettings()); // Reload in case they were changed externally
        ApplySettingsToUI();
        ShowTab(worldPanel);
        Show();
    }
}
