using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BacteriaSim : MonoBehaviour
{
    private readonly List<Bacterium> bacteria = new List<Bacterium>();
    private readonly Dictionary<int, List<Bacterium>> bacteriaByTeam = new Dictionary<int, List<Bacterium>>();
    private readonly List<Food> foods = new List<Food>();
    private readonly SimulationMap map = new SimulationMap();

    private BalanceConfig balanceConfig;
    private SimulationRandom simulationRandom;
    private float totalTime;
    private IBacteriaPhysics physics;
    private IBacteriaMovement movement;
    private IBacteriaCombat combat;
    private IBacteriaDivision division;

    private LivingBackground backdrop;
    private SimulationWorldFactory worldFactory;
    private BacteriaFoodSystem foodSystem;
    private BacteriaFeedingSystem feedingSystem;
    private BacteriaLifecycleSystem lifecycleSystem;
    private BacteriaRenderSystem renderSystem;
    private CellEffects effects;
    private Camera cam;
    private BacteriaCameraController cameraController;
    private StartScreen startScreen;

    private const float mapViewportWidth = 1f; // Full screen
    private const float simulationTimeScale = 1f;
    private BacteriaSimulationSpeedSystem speedSystem;
    private bool simulationStarted = false;

    // Player stats (replacing upgrade system)
    private float playerSpeed = 2f;
    private float playerEnergyCapacity = 100f;
    private float playerDetectionRadius = 3f;
    private float playerDivisionChancePercent = 4f;
    private const float playerAttack = 5f;
    private const float playerDefense = 5f;

    // Enemy species stats
    private float enemySpeed = 2f;
    private float enemyEnergyCapacity = 100f;
    private float enemyDetectionRadius = 3f;
    private float enemyDivisionChancePercent = 4f;
    private const float enemyAttack = 5f;
    private const float enemyDefense = 5f;

    private float enemySpawnAccumulator = 0f;
    private int enemyCarryingCapacity = 20;
    private float enemySpawnRate = 0.5f;

    // Division
    private float divisionCheckTimer = 0f;
    private const float divisionCheckInterval = 1f; // Check every second

    // HUD (Unity UI)
    private GameObject hudCanvasGo;
    private GameObject inspectPanelGo;
    private Text population;
    private int lastAllies = -1;
    private int lastEnemies = -1;
    private Text inspectTitleText;
    private Text inspectBodyText;
    private Button inspectDivideButton;
    private Button inspectKillButton;
    private GameObject inspectActionsRow;
    private Button restartButton;
    private BacteriaInspectionSystem inspectionSystem;

    // FPS
    private Text fpsText;
    private float fpsAccumulator;
    private int fpsFrameCount;

    // Restart
    private bool restartRequested = false;

    private void Awake()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
        Screen.fullScreen = true;

        balanceConfig = Resources.Load<BalanceConfig>("Simulation/BalanceConfig");
        if (balanceConfig == null)
        {
            balanceConfig = ScriptableObject.CreateInstance<BalanceConfig>();
            Debug.LogWarning("BalanceConfig asset missing; using its default values.");
        }
        simulationRandom = new SimulationRandom(balanceConfig.randomSeed);
        Physics2D.gravity = Vector2.zero;
        GameLogger.Initialize();

        // Initialize FPS tracking
        fpsAccumulator = 0f;
        fpsFrameCount = 0;
        physics = new BacteriaPhysics(simulationRandom);
        movement = new BacteriaMovement();
        division = new BacteriaDivision(physics, foodSystem, simulationRandom);

        // Apply balance config to local vars
        playerSpeed = balanceConfig.kSpeed > 0 ? 2f : 2f;
        playerEnergyCapacity = 100f * balanceConfig.globalEnergyCapacityMultiplier;
        playerDetectionRadius = 3f;
        enemySpeed = 2f;
        enemyEnergyCapacity = 100f * balanceConfig.globalEnergyCapacityMultiplier;
        enemyDetectionRadius = 3f;
        enemyCarryingCapacity = balanceConfig.enemyCarryingCapacity;
        enemySpawnRate = balanceConfig.enemySpawnRate;

        cam = Camera.main;
        if (cam == null)
        {
            GameObject camGo = new GameObject("Main Camera");
            cam = camGo.AddComponent<Camera>();
            cam.tag = "MainCamera";
        }
        cam.orthographic = true;
        cam.orthographicSize = 12f;
        cam.rect = new Rect(0f, 0f, mapViewportWidth, 1f);
        cam.transform.position = new Vector3(0f, 0f, -10f);

        // Find start screen (before world/camera setup: map size comes from it)
        startScreen = FindObjectOfType<StartScreen>();
        map.Apply(startScreen != null ? startScreen.MapSize : SimulationMap.DefaultSize);
        map.ConfigurePhysics(movement.WorldBoundaryMargin, physics.CellRadius, transform);

        cameraController = new BacteriaCameraController(cam, map, mapViewportWidth);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = VisualTokens.FieldDeep;

        worldFactory = new SimulationWorldFactory(transform, map.Bounds);
        map.BindVisuals(worldFactory, transform);
        backdrop = new LivingBackground(transform);

        foodSystem = new BacteriaFoodSystem(foods, worldFactory.FoodSprites, map, balanceConfig, simulationRandom);
        if (foodSystem.UsePhysicsBodies)
        {
            foodSystem.OnFoodCreated = f => physics.AttachFoodBody(f, worldFactory.FoodsRoot, bacteria, foods);
            foodSystem.OnFoodDestroyed = f => physics.DestroyFoodBody(f);
        }
        feedingSystem = new BacteriaFeedingSystem(bacteria, foods, physics, foodSystem, balanceConfig);
        lifecycleSystem = new BacteriaLifecycleSystem(physics, foodSystem, feedingSystem);
        effects = new CellEffects(transform, worldFactory.DotSprite, worldFactory.FoodSprites);
        var battle = new BacteriaCombat();
        battle.Impact += effects.Hit;
        combat = battle;
        feedingSystem.Eaten += effects.Eat;
        lifecycleSystem.DeathStarted += effects.Burst;
        renderSystem = new BacteriaRenderSystem(worldFactory.DotSprite, worldFactory.FoodSprites,
            worldFactory.FoodColors, worldFactory.CellSprites, worldFactory.CoreSprite, balanceConfig,
            worldFactory.CellsRoot, worldFactory.FoodsRoot);

        UIKeyboardNavigation.EnsureEventSystem();
        CreateGameHUD();
        speedSystem = new BacteriaSimulationSpeedSystem(hudCanvasGo.transform);
        inspectionSystem = new BacteriaInspectionSystem(inspectPanelGo, inspectTitleText, inspectBodyText,
            inspectActionsRow, inspectDivideButton, inspectKillButton, cam, bacteria, foods, balanceConfig,
            Divide, lifecycleSystem.StartDeath);
        UpdateHUDVisibility();

        // Hide any leftover UI panels from scene
        HideLegacyUIPanels();

        // Don't auto-start - wait for start screen
        if (startScreen == null)
        {
            Debug.LogWarning("StartScreen not found, starting simulation with defaults");
            StartSimulation();
        }
    }

    private void Start()
    {
        if (startScreen != null) startScreen.BindPreview(worldFactory);
    }

    private void HideLegacyUIPanels()
    {
        // Hide leftover scene canvases only; runtime HUD/start canvases stay visible.
        var canvases = FindObjectsOfType<Canvas>();
        foreach (var canvas in canvases)
        {
            if (canvas.gameObject == hudCanvasGo ||
                (startScreen != null && (canvas.gameObject == startScreen.MenuCanvas || canvas.transform.IsChildOf(startScreen.transform))))
                continue;

            canvas.gameObject.SetActive(false);
        }
    }

    private void ApplyStartScreenSettings()
    {
        if (startScreen == null) return;

        // Map owns geometry + visual + walls; consumers read map.Bounds live
        map.Apply(startScreen.MapSize);

        // Apply custom food spawn rate and energy to food system
        foodSystem.SetCustomSpawnRate(startScreen.FoodSpawnRate);
        foodSystem.SetCustomFoodEnergy(startScreen.FoodEnergy);

        playerSpeed = startScreen.PlayerSpeed;
        playerEnergyCapacity = startScreen.PlayerEnergyCapacity * balanceConfig.globalEnergyCapacityMultiplier;
        playerDetectionRadius = startScreen.PlayerSearchRadius;
        playerDivisionChancePercent = startScreen.PlayerDivisionChance;
        enemySpeed = startScreen.EnemySpeed;
        enemyEnergyCapacity = startScreen.EnemyEnergyCapacity * balanceConfig.globalEnergyCapacityMultiplier;
        enemyDetectionRadius = startScreen.EnemySearchRadius;
        enemyDivisionChancePercent = startScreen.EnemyDivisionChance;
    }

    private void StartSimulation()
    {
        physics.ClearPhysicsBodies(bacteria, foods);
        ClearBacteria();
        foods.Clear();
        totalTime = 0f;
        enemySpawnAccumulator = 0f;
        foodSystem.ResetSpawnTimer();

        GameLogger.LogFormat("SIM START: Player cells={0}, Enemy cells={1}, Food={2}, FoodEnergy={3}",
            startScreen != null ? startScreen.PlayerStartCount : 1,
            startScreen != null ? startScreen.EnemyStartCount : 3,
            30, startScreen != null ? startScreen.FoodEnergy : 10f);

        // Use start screen values if available
        float foodEnergy = startScreen != null ? startScreen.FoodEnergy : 10f;
        int playerStartCount = startScreen != null ? startScreen.PlayerStartCount : 1;
        int enemyStartCount = startScreen != null ? startScreen.EnemyStartCount : 3;

        // Spawn initial player cells (blue)
        for (int i = 0; i < playerStartCount; i++)
        {
            Vector2 spawnPos = new Vector2(
                map.SpawnArea.xMin + 5f + simulationRandom.Range(-2f, 2f),
                map.SpawnArea.center.y + simulationRandom.Range(-5f, 5f)
            );
            Bacterium playerCell = CreateBacterium(spawnPos, 0, false); // teamId 0 = player (blue)
            playerCell.energy = playerEnergyCapacity * balanceConfig.initialPlayerEnergyFraction;
            AddBacterium(playerCell);
        }

        // Spawn initial enemies (red)
        for (int i = 0; i < enemyStartCount; i++)
        {
            Vector2 enemyPos = new Vector2(
                map.SpawnArea.xMax - 5f + simulationRandom.Range(-3f, 3f),
                map.SpawnArea.center.y + simulationRandom.Range(-8f, 8f)
            );
            Bacterium enemy = CreateBacterium(enemyPos, 1, true); // teamId 1 = enemy (red)
            enemy.energy = enemyEnergyCapacity * balanceConfig.initialEnemyEnergyFraction;
            AddBacterium(enemy);
        }

        // Spawn initial food - use custom food energy
        // Initial food spreads over the whole map (inset caps proportionally, so tiny maps never collapse to a point)
        int initialFoodPieces = 30;
        Rect initialFoodArea = map.InsetBounds(BacteriaFoodSystem.FoodEdgeMargin);
        for (int i = 0; i < initialFoodPieces; i++)
        {
            Vector2 pos = new Vector2(
                simulationRandom.Range(initialFoodArea.xMin, initialFoodArea.xMax),
                simulationRandom.Range(initialFoodArea.yMin, initialFoodArea.yMax)
            );
            foodSystem.AddFood(pos, foodEnergy);
        }
        GameLogger.Log("SIM INIT COMPLETE");
    }

    private void LateUpdate()
    {
        backdrop?.Tick(Time.time, cam.transform.position, foods);
    }

    private void Update()
    {
        // Handle restart request
        if (restartRequested)
        {
            PerformRestart();
            restartRequested = false;
        }

        // Wait for start screen to complete
        if (startScreen != null && !startScreen.IsDone)
        {
            // Still show camera movement on start screen
            cameraController.UpdateNavigation(false);
            renderSystem.Sync(bacteria, foods, totalTime);
            UpdateHUDVisibility();
            return;
        }

        if (!simulationStarted && startScreen != null)
        {
            // Start screen just completed - apply settings and start
            ApplyStartScreenSettings();
            StartSimulation();
            simulationStarted = true;
            speedSystem.ApplyToTimeScale();
            UpdateHUDVisibility();
        }
        else if (!simulationStarted && startScreen == null)
        {
            // No start screen - start with defaults
            StartSimulation();
            simulationStarted = true;
            speedSystem.ApplyToTimeScale();
            UpdateHUDVisibility();
        }

        cameraController.UpdateNavigation(false);
        physics.SyncPhysicsState(bacteria, foods);

        // Handle inspect panel clicks
        inspectionSystem.HandleInput();
        UIKeyboardNavigation.Cycle(hudCanvasGo.transform);

        renderSystem.Sync(bacteria, foods, totalTime);
        inspectionSystem.Refresh();
        int enemies = TeamCount(1);
        int allies = TeamCount(0);
        if (allies != lastAllies || enemies != lastEnemies)
        {
            population.text = $"<color=#62D0FF>Игрок   {allies}</color>       <color=#FF9180>Враг   {enemies}</color>";
            lastAllies = allies;
            lastEnemies = enemies;
        }
        UpdateHUDVisibility();

        // FPS counter update
        fpsAccumulator += Time.unscaledDeltaTime;
        fpsFrameCount++;
        if (fpsAccumulator >= 1f)
        {
            int fps = Mathf.RoundToInt(fpsFrameCount / fpsAccumulator);
            fpsAccumulator = 0f;
            fpsFrameCount = 0;
            GameLogger.Log($"FPS: {fps}");
            fpsText.text = $"FPS: {fps}";
        }
    }

    private void FixedUpdate()
    {
        if (!simulationStarted || (startScreen != null && !startScreen.IsDone)) return;

        float dt = Time.fixedDeltaTime * simulationTimeScale;
        totalTime += dt;
        effects.Tick(dt);

        // Log timing
        float fixedStart = Time.time;
        foodSystem.Update(dt);
        float foodTime = Time.time - fixedStart;

        fixedStart = Time.time;
        UpdateBacteria(dt);
        float updateTime = Time.time - fixedStart;

        GameLogger.LogFormat("FIXEDUPDATE: total={0:F3}s food={1:F3}s update={2:F3}s bacteriaCount={3}", dt, foodTime, updateTime, bacteria.Count);
    }

    private void RequestRestart()
    {
        restartRequested = true;
    }

    private void PerformRestart()
    {
        // Reset simulation state
        speedSystem.Reset();
        inspectionSystem.Clear();
        effects.Clear();
        physics.ClearPhysicsBodies(bacteria, foods);
        simulationStarted = false;
        totalTime = 0f;
        enemySpawnAccumulator = 0f;
        ClearBacteria();
        foods.Clear();
        divisionCheckTimer = 0f;

        // Reset camera
        if (cameraController != null)
        {
            cameraController.ResetToCenter();
        }

        // Show start screen again
        if (startScreen != null)
        {
            startScreen.ResetForRestart();
        }
    }

    private void CreateGameHUD()
    {
        if (hudCanvasGo != null) return;

        hudCanvasGo = new GameObject("GameHUDCanvas");
        Canvas canvas = hudCanvasGo.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;

        CanvasScaler scaler = hudCanvasGo.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 1f;
        hudCanvasGo.AddComponent<GraphicRaycaster>();

        var counts = new GameObject("Population", typeof(Image)).GetComponent<Image>();
        counts.transform.SetParent(hudCanvasGo.transform, false);
        counts.sprite = UISprites.Rounded(12f);
        counts.type = Image.Type.Sliced;
        counts.color = VisualTokens.Panel;
        counts.raycastTarget = false;
        counts.rectTransform.anchorMin = counts.rectTransform.anchorMax = new Vector2(0.5f, 1f);
        counts.rectTransform.anchoredPosition = new Vector2(0f, -46f);
        counts.rectTransform.sizeDelta = new Vector2(340, 44);
        population = UiFactory.CreateLabel(counts.transform, "", 20, FontStyle.Bold, Color.white, TextAnchor.MiddleCenter);
        population.supportRichText = true;
        UiFactory.StretchFull(population.rectTransform);

        // FPS counter (top-right)
        GameObject fpsGo = new GameObject("FPS counter");
        fpsGo.transform.SetParent(hudCanvasGo.transform, false);
        RectTransform fpsRect = fpsGo.AddComponent<RectTransform>();
        fpsRect.anchorMin = new Vector2(1f, 1f);
        fpsRect.anchorMax = new Vector2(1f, 1f);
        fpsRect.pivot = new Vector2(1f, 1f);
        fpsRect.anchoredPosition = new Vector2(-194f, -35f);
        fpsRect.sizeDelta = new Vector2(120f, 24f);
        fpsText = fpsGo.AddComponent<Text>();
        fpsText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        fpsText.fontSize = 17;
        fpsText.raycastTarget = false;
        fpsText.color = Color.white;
        fpsText.alignment = TextAnchor.UpperRight;
        fpsText.text = "FPS: --";
        fpsText.horizontalOverflow = HorizontalWrapMode.Overflow;
        fpsText.verticalOverflow = VerticalWrapMode.Overflow;
        LayoutElement le = fpsGo.AddComponent<LayoutElement>();
        le.minHeight = fpsText.fontSize + 4;
        le.flexibleWidth = 1f;

        // Restart button (top-right)
        GameObject restartGo = new GameObject("RestartButton");
        restartGo.transform.SetParent(hudCanvasGo.transform, false);
        RectTransform restartRect = restartGo.AddComponent<RectTransform>();
        restartRect.anchorMin = new Vector2(1f, 1f);
        restartRect.anchorMax = new Vector2(1f, 1f);
        restartRect.pivot = new Vector2(1f, 1f);
        restartRect.anchoredPosition = new Vector2(-24f, -24f);
        restartRect.sizeDelta = new Vector2(150f, 44f);

        Image restartBg = restartGo.AddComponent<Image>();
        restartBg.sprite = UISprites.Rounded(8f);
        restartBg.type = Image.Type.Sliced;
        restartBg.color = Color.white;
        restartButton = restartGo.AddComponent<Button>();
        restartButton.targetGraphic = restartBg;
        UiFactory.SetColors(restartButton, VisualTokens.Panel, VisualTokens.Surface,
            VisualTokens.UiInkSoft, new Color(0.15f, 0.31f, 0.39f), new Color(0.3f, 0.3f, 0.3f, 0.6f));
        restartButton.onClick.AddListener(RequestRestart);
        UiFactory.StretchFull(UiFactory.CreateLabel(restartGo.transform, "Заново", 18, FontStyle.Bold,
            new Color(0.98f, 0.95f, 0.95f, 1f), TextAnchor.MiddleCenter).rectTransform);

        // Inspect panel (bottom-left)
        inspectPanelGo = new GameObject("InspectPanel");
        inspectPanelGo.transform.SetParent(hudCanvasGo.transform, false);
        RectTransform panelRect = inspectPanelGo.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0f, 0f);
        panelRect.anchorMax = new Vector2(0f, 0f);
        panelRect.pivot = new Vector2(0f, 0f);
        panelRect.anchoredPosition = new Vector2(24f, 24f);
        panelRect.sizeDelta = new Vector2(430f, 380f);

        Image panelBg = inspectPanelGo.AddComponent<Image>();
        panelBg.sprite = UISprites.Rounded(12f);
        panelBg.type = Image.Type.Sliced;
        panelBg.color = VisualTokens.Panel;
        panelBg.raycastTarget = true;

        GameObject borderGo = new GameObject("Border");
        borderGo.transform.SetParent(inspectPanelGo.transform, false);
        RectTransform borderRect = borderGo.AddComponent<RectTransform>();
        borderRect.anchorMin = Vector2.zero;
        borderRect.anchorMax = Vector2.one;
        borderRect.offsetMin = new Vector2(-1f, -1f);
        borderRect.offsetMax = new Vector2(1f, 1f);
        Image borderImage = borderGo.AddComponent<Image>();
        borderImage.sprite = UISprites.RoundedBorder(14f, 2f);
        borderImage.type = Image.Type.Sliced;
        borderImage.color = new Color(0.55f, 0.78f, 0.95f, 0.8f);
        borderImage.raycastTarget = false;
        LayoutElement borderLayout = borderGo.AddComponent<LayoutElement>();
        borderLayout.ignoreLayout = true;
        borderGo.transform.SetAsFirstSibling();

        VerticalLayoutGroup layout = inspectPanelGo.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(18, 18, 16, 16);
        layout.spacing = 8;
        layout.childAlignment = TextAnchor.UpperLeft;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        inspectTitleText = UiFactory.CreateLabel(inspectPanelGo.transform, "", 20, FontStyle.Bold, new Color(0.98f, 0.99f, 1f, 1f), TextAnchor.MiddleLeft);
        inspectBodyText = UiFactory.CreateLabel(inspectPanelGo.transform, "", 18, FontStyle.Normal, new Color(0.88f, 0.93f, 0.97f, 1f), TextAnchor.UpperLeft);
        inspectBodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
        inspectBodyText.verticalOverflow = VerticalWrapMode.Overflow;
        LayoutElement bodyLayout = inspectBodyText.GetComponent<LayoutElement>();
        bodyLayout.flexibleHeight = 1;
        bodyLayout.minHeight = 48f;

        inspectActionsRow = new GameObject("Actions");
        inspectActionsRow.transform.SetParent(inspectPanelGo.transform, false);
        HorizontalLayoutGroup actionsLayout = inspectActionsRow.AddComponent<HorizontalLayoutGroup>();
        actionsLayout.spacing = 10;
        actionsLayout.childAlignment = TextAnchor.MiddleLeft;
        actionsLayout.childControlWidth = true;
        actionsLayout.childControlHeight = true;
        actionsLayout.childForceExpandWidth = true;
        actionsLayout.childForceExpandHeight = false;
        LayoutElement actionsLE = inspectActionsRow.AddComponent<LayoutElement>();
        actionsLE.minHeight = 40f;
        actionsLE.preferredHeight = 40f;

        inspectDivideButton = UiFactory.CreateButton(inspectActionsRow.transform, "ДелитьButton", "Делить",
            new Color(0.20f, 0.50f, 0.76f, 1f), new Color(0.28f, 0.62f, 0.88f, 1f), new Color(0.15f, 0.40f, 0.64f, 1f),
            new Color(0.3f, 0.3f, 0.3f, 0.6f));

        inspectKillButton = UiFactory.CreateButton(inspectActionsRow.transform, "УбитьButton", "Убить",
            new Color(0.66f, 0.26f, 0.26f, 1f), new Color(0.78f, 0.34f, 0.34f, 1f), new Color(0.52f, 0.18f, 0.18f, 1f),
            new Color(0.3f, 0.3f, 0.3f, 0.6f));

        UIKeyboardNavigation.Prepare(hudCanvasGo.transform, null);
        inspectPanelGo.SetActive(false);
        UpdateHUDVisibility();
    }

    private void UpdateHUDVisibility()
    {
        if (hudCanvasGo != null && hudCanvasGo.activeSelf != simulationStarted) hudCanvasGo.SetActive(simulationStarted);
        if (restartButton != null)
            restartButton.gameObject.SetActive(simulationStarted);
        if (speedSystem != null)
            speedSystem.SetVisible(simulationStarted);

        if (inspectionSystem != null)
            inspectionSystem.UpdateVisibility(simulationStarted, restartButton);
    }

    private void UpdateBacteria(float deltaTime)
    {
        // Division check timer
        divisionCheckTimer += deltaTime;
        bool checkDivisionThisFrame = divisionCheckTimer >= divisionCheckInterval;
        if (checkDivisionThisFrame) divisionCheckTimer -= divisionCheckInterval;

        for (int i = bacteria.Count - 1; i >= 0; i--)
        {
            Bacterium cell = bacteria[i];
            physics.SyncBacteriumFromBody(cell);
            cell.age += deltaTime;
            cell.eatingPulse = Mathf.Max(0f, cell.eatingPulse - deltaTime / 0.28f);
            if (cell.battleDamageCooldown > 0f)
                cell.battleDamageCooldown = Mathf.Max(0f, cell.battleDamageCooldown - deltaTime);
            if (cell.postImpulseFleeTimer > 0f)
                cell.postImpulseFleeTimer = Mathf.Max(0f, cell.postImpulseFleeTimer - deltaTime);
            if (cell.damageFlashTimer > 0f)
                cell.damageFlashTimer = Mathf.Max(0f, cell.damageFlashTimer - deltaTime);
            if (cell.attackDecisionTimer > 0f)
                cell.attackDecisionTimer = Mathf.Max(0f, cell.attackDecisionTimer - deltaTime);
            if (cell.targetEnemyTimer > 0f)
                cell.targetEnemyTimer = Mathf.Max(0f, cell.targetEnemyTimer - deltaTime);

            // Skip simulation updates for dying cells (division is physics-driven).
            if (cell.animState == Bacterium.AnimState.Dying)
            {
                if (lifecycleSystem.TickDying(cell, deltaTime))
                    RemoveBacteriumAt(i);
                continue;
            }

            bool maturing = cell.divisionSpeedRampTimer > 0f;
            lifecycleSystem.TickDivisionTimers(cell, deltaTime);
            if (maturing && cell.divisionSpeedRampTimer <= 0f)
                effects.Mature(cell);

            // Determine attack chance based on enemy presence, ally density, and energy
            combat.DetermineAttackChance(cell, bacteriaByTeam, simulationRandom);

            // Energy maintenance cost per second
            float energyCost = BacteriaEnergySystem.MaintenanceCost(cell.speed, cell.detectionRadius,
                cell.attack, cell.defense, cell.energyCapacity, balanceConfig.baseMaintenanceCost,
                balanceConfig.kAttack, balanceConfig.kDefense);
            cell.energy -= energyCost * deltaTime;

            movement.UpdateMovement(cell, deltaTime, bacteriaByTeam, foods,
                feedingSystem.FindNearestFoodIndex,
                map.Bounds, simulationRandom);
            feedingSystem.EatOnContact(cell);

            // Clamp energy (upper bound)
            cell.energy = Mathf.Min(cell.energy, cell.energyCapacity);

            // IMMEDIATE death check: die as soon as energy reaches 0 (before division check)
            if (cell.energy <= 0f)
            {
                lifecycleSystem.StartDeath(cell);
                continue;
            }

            // Division check (once per second) - only for non-animating cells with positive energy
            if (checkDivisionThisFrame && cell.energy > 0f)
            {
                float energyFraction = cell.energyCapacity > 0f ? cell.energy / cell.energyCapacity : 0f;
                float divisionChance = BacteriaEnergySystem.DivisionChance(
                    BacteriaEnergySystem.MinDivisionChance, cell.divisionChanceMax, energyFraction);
                if (simulationRandom.Value() < divisionChance)
                {
                    Divide(cell);
                }
            }

        }

        // Simple enemy population control
        UpdateEnemyPopulation(deltaTime);
    }

    private List<Bacterium> TeamList(int teamId)
    {
        if (!bacteriaByTeam.TryGetValue(teamId, out List<Bacterium> team))
        {
            team = new List<Bacterium>();
            bacteriaByTeam[teamId] = team;
        }
        return team;
    }

    private int TeamCount(int teamId)
        => bacteriaByTeam.TryGetValue(teamId, out List<Bacterium> team) ? team.Count : 0;

    private void AddBacterium(Bacterium cell)
    {
        bacteria.Add(cell);
        TeamList(cell.teamId).Add(cell);
    }

    private void RemoveBacteriumAt(int index)
    {
        Bacterium cell = bacteria[index];
        bacteria.RemoveAt(index);
        TeamList(cell.teamId).Remove(cell);
    }

    private void ClearBacteria()
    {
        bacteria.Clear();
        bacteriaByTeam.Clear();
    }

    private void Divide(Bacterium cell)
    {
        int previousCount = bacteria.Count;
        division.StartDivisionAnimation(cell, bacteria, worldFactory.CellsRoot);
        if (bacteria.Count == previousCount) return;
        var child = bacteria[previousCount];
        TeamList(child.teamId).Add(child);
        child.visualGeneration = ++cell.visualGeneration;
        effects.Split(cell, child);
    }

    /// <summary>Physics collision callback: damages both cells and separates their bodies.</summary>
    public void HandleBacteriaCollision(Bacterium cell, Collision2D collision)
    {
        combat.HandleCollision(cell, collision, lifecycleSystem.StartDeath, simulationRandom);
    }

    private void UpdateEnemyPopulation(float deltaTime)
    {
        int enemyCount = TeamCount(1);

        // Simple spawn rate
        if (enemyCount < enemyCarryingCapacity)
        {
            enemySpawnAccumulator += enemySpawnRate * deltaTime;
            if (enemySpawnAccumulator >= 1f)
            {
                enemySpawnAccumulator -= 1f;
                if (enemyCount < enemyCarryingCapacity)
                    SpawnEnemyCell();
            }
        }
    }

    private void SpawnEnemyCell()
    {
        Vector2 position = new Vector2(
            map.SpawnArea.xMax - 3f,
            simulationRandom.Range(map.SpawnArea.yMin + 2f, map.SpawnArea.yMax - 2f)
        );
        Bacterium enemy = CreateBacterium(position, 1, true);
        enemy.energy = enemyEnergyCapacity * balanceConfig.initialEnemyEnergyFraction;
        AddBacterium(enemy);
        GameLogger.LogSpawn("Enemy", position, 1);
    }

    Bacterium CreateBacterium(Vector2 position, int teamId, bool isEnemy)
    {
        // Absolute spawn offsets overflow tiny maps; clamp before body creation (all spawns pass here)
        position = map.ClampInsideBounds(position, movement.WorldBoundaryMargin);

        float energyCapacity = isEnemy ? enemyEnergyCapacity : playerEnergyCapacity;
        float speed = isEnemy ? enemySpeed : playerSpeed;
        float detectionRadius = isEnemy ? enemyDetectionRadius : playerDetectionRadius;
        float divisionChanceMax = (isEnemy ? enemyDivisionChancePercent : playerDivisionChancePercent) * 0.01f;
        float attack = isEnemy ? enemyAttack : playerAttack;
        float defense = isEnemy ? enemyDefense : playerDefense;

        // Use team color: blue for player, red for enemy
        Color teamColor = GetTeamColor(teamId);

        Bacterium b = new Bacterium
        {
            pos = position,
            vel = Vector2.zero,
            energy = energyCapacity,
            energyCapacity = energyCapacity,
            speed = speed,
            detectionRadius = detectionRadius,
            attack = attack,
            defense = defense,
            age = 0f,
            baseColor = teamColor,
            speciesId = isEnemy ? "enemy" : "player",
            isEnemy = isEnemy,
            teamId = teamId,
            wanderAngle = simulationRandom.Range(0f, 360f) * Mathf.Deg2Rad,
            wanderTimer = simulationRandom.Range(movement.WanderTimerMin, movement.WanderTimerMax),
            divisionMemoryEnergy = 0f,
            divisionChanceMax = divisionChanceMax
        };

        physics.AttachBacteriumBody(b, position, worldFactory.CellsRoot, bacteria, foods);
        physics.SetCollisionHandler(b, this);
        return b;
    }

    private static Color GetTeamColor(int teamId)
    {
        Color[] teamPalette =
        {
            VisualTokens.PlayerCytoplasm, // Blue for player
            VisualTokens.EnemyCytoplasm   // Red for enemy
        };
        return teamPalette[Mathf.Clamp(teamId, 0, teamPalette.Length - 1)];
    }

    private void OnDestroy()
    {
        physics.ClearPhysicsBodies(bacteria, foods);
        backdrop?.Dispose();
        effects?.Dispose();
        if (worldFactory != null) worldFactory.Dispose();
        GameLogger.Shutdown();
    }

    private void OnDrawGizmos()
    {
        Bacterium inspected = inspectionSystem == null ? null : inspectionSystem.InspectedBacterium;
        BacteriaDebugGizmos.Draw(
            startScreen == null || startScreen.showWorldBounds,
            startScreen == null || startScreen.showFoodSpawnBounds,
            startScreen == null || startScreen.showDetectionRanges,
            map.Bounds,
            movement.WorldBoundaryMargin,
            bacteria,
            inspected);
    }
}
