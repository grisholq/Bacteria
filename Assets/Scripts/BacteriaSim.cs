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
    private float visualTime; // accumulated in Update for smooth pulse phase between FixedUpdate steps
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
    private BacteriaSimulationSpeedSystem speedSystem;
    private bool simulationStarted = false;

    // Player stats (replacing upgrade system)
    private float playerSpeed = 2f;
    private float playerEnergyCapacity = 100f;
    private float playerDetectionRadius = 3f;
    private float playerDivisionChancePercent = 4f;

    // Enemy species stats
    private float enemySpeed = 2f;
    private float enemyEnergyCapacity = 100f;
    private float enemyDetectionRadius = 3f;
    private float enemyDivisionChancePercent = 4f;

    // Division
    private float divisionCheckTimer = 0f;
    private const float divisionCheckInterval = 1f; // Check every second

    // HUD (Unity UI)
    private GameObject hudCanvasGo;
    private InspectionView inspectionView;
    private Text population;
    private int lastAllies = -1;
    private int lastEnemies = -1;
    private Button restartButton;
    private BacteriaInspectionSystem inspectionSystem;

    // FPS
    private Text fpsText;
    private int displayedFps = -1;
    private readonly string[] fpsLabels = new string[8192];
    private float fpsAccumulator;
    private int fpsFrameCount;
    private int fixedSteps;
    private double foodSeconds, bacteriaSeconds;

    // Restart
    private bool restartRequested = false;
    private BenchmarkRun benchmark;
    private int automatedRuns;
    private int automatedSpeed = 1;
    private Text benchmarkProgress;
    private Text restartLabel;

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
            foodSystem.OnFoodCreated = f =>
            {
                benchmark?.PrepareFood(f);
                physics.AttachFoodBody(f, benchmark?.Bodies ?? worldFactory.FoodsRoot, bacteria, foods);
            };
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
        inspectionSystem = new BacteriaInspectionSystem(inspectionView, cam, bacteria, foods, balanceConfig,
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
        if (startScreen != null)
        {
            startScreen.BindPreview(worldFactory);
            startScreen.BindEnergyPreview(PreviewMaintenanceCost);
            string[] args = System.Environment.GetCommandLineArgs();
            int option = System.Array.IndexOf(args, "-benchmarkRuns");
            if (!Application.isEditor && option >= 0 && option + 1 < args.Length &&
                int.TryParse(args[option + 1], out int count) && count > 0)
            {
                automatedRuns = count;
                int playback = System.Array.IndexOf(args, "-benchmarkSpeed");
                if (playback >= 0 && playback + 1 < args.Length && int.TryParse(args[playback + 1], out int speed)
                    && speed >= 1 && speed <= 3) automatedSpeed = speed;
            }
        }
    }

    private float EffectiveEnergyCapacity(float configuredCapacity)
    {
        return configuredCapacity * balanceConfig.globalEnergyCapacityMultiplier;
    }

    private float PreviewMaintenanceCost(bool isEnemy, float speed, float searchRadius, float energyCapacity)
    {
        return BacteriaEnergySystem.MaintenanceCost(speed, searchRadius,
            EffectiveEnergyCapacity(energyCapacity), balanceConfig.baseMaintenanceCost);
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
        playerEnergyCapacity = EffectiveEnergyCapacity(startScreen.PlayerEnergyCapacity);
        playerDetectionRadius = startScreen.PlayerSearchRadius;
        playerDivisionChancePercent = startScreen.PlayerDivisionChance;
        enemySpeed = startScreen.EnemySpeed;
        enemyEnergyCapacity = EffectiveEnergyCapacity(startScreen.EnemyEnergyCapacity);
        enemyDetectionRadius = startScreen.EnemySearchRadius;
        enemyDivisionChancePercent = startScreen.EnemyDivisionChance;
    }

    private Vector2 BenchmarkPosition(int side)
    {
        Rect area = map.InsetBounds(BacteriaFoodSystem.FoodEdgeMargin);
        return new Vector2(side * simulationRandom.Range(0.5f, area.xMax), simulationRandom.Range(area.yMin, area.yMax));
    }

    private void StartSimulation()
    {
        physics.ClearPhysicsBodies(bacteria, foods);
        ClearBacteria();
        foods.Clear();
        totalTime = 0f;
        visualTime = 0f;
        foodSystem.ResetSpawnTimer();

        // Use start screen values if available
        float foodEnergy = startScreen != null ? startScreen.FoodEnergy : 10f;
        int playerStartCount = startScreen != null ? startScreen.PlayerStartCount : 1;
        int enemyStartCount = startScreen != null ? startScreen.EnemyStartCount : 3;
        int initialFoodCount = startScreen != null ? startScreen.InitialFoodCount : 30;

        GameLogger.LogFormat("SIM START: Player cells={0}, Enemy cells={1}, Food={2}, FoodEnergy={3}",
            playerStartCount, enemyStartCount, initialFoodCount, foodEnergy);

        // Spawn initial player cells (blue)
        for (int i = 0; i < playerStartCount; i++)
        {
            Vector2 spawnPos = benchmark != null ? BenchmarkPosition(-1) : new Vector2(
                map.SpawnArea.xMin + 5f + simulationRandom.Range(-2f, 2f),
                map.SpawnArea.center.y + simulationRandom.Range(-5f, 5f)
            );
            Bacterium playerCell = CreateBacterium(spawnPos, 0, false); // teamId 0 = player (blue)
            playerCell.energy = playerEnergyCapacity * (benchmark != null ? BenchmarkProfile.InitialEnergy : balanceConfig.initialPlayerEnergyFraction);
            AddBacterium(playerCell);
        }

        // Spawn initial enemies (red)
        for (int i = 0; i < enemyStartCount; i++)
        {
            Vector2 enemyPos = benchmark != null ? BenchmarkPosition(1) : new Vector2(
                map.SpawnArea.xMax - 5f + simulationRandom.Range(-3f, 3f),
                map.SpawnArea.center.y + simulationRandom.Range(-8f, 8f)
            );
            Bacterium enemy = CreateBacterium(enemyPos, 1, true); // teamId 1 = enemy (red)
            enemy.energy = enemyEnergyCapacity * (benchmark != null ? BenchmarkProfile.InitialEnergy : balanceConfig.initialEnemyEnergyFraction);
            AddBacterium(enemy);
        }

        // Spawn initial food - use custom food energy
        // Initial food spreads over the whole map (inset caps proportionally, so tiny maps never collapse to a point)
        int initialFoodPieces = initialFoodCount;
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
        backdrop?.Tick(benchmark != null ? visualTime : Time.time, cam.transform.position, foods);
    }

    private void TickVisualTimers()
    {
        float dt = Time.deltaTime;
        visualTime += dt;
        effects.Tick(dt);
        for (int i = 0; i < bacteria.Count; i++)
            bacteria[i].TickVisualTimers(dt);
    }

    private void Update()
    {
        if (benchmark != null && (restartRequested || benchmark.Invalid != null || benchmark.Done || speedSystem.Multiplier != benchmark.Speed))
        {
            EndBenchmark();
            return;
        }
        // Handle restart request
        if (restartRequested)
        {
            PerformRestart();
            restartRequested = false;
        }

        // Wait for start screen to complete
        if (startScreen != null && !startScreen.IsDone)
        {
            if (automatedRuns > 0 && Time.frameCount > 15) startScreen.StartBenchmark(automatedSpeed);
            // Still show camera movement on start screen
            cameraController.UpdateNavigation(false);
            TickVisualTimers();
            renderSystem.Sync(bacteria, foods, visualTime);
            UpdateHUDVisibility();
            return;
        }

        if (!simulationStarted && startScreen != null)
        {
            // Start screen just completed - apply settings and start
            ApplyStartScreenSettings();
            if (startScreen.IsBenchmark)
            {
                benchmark = new BenchmarkRun(simulationRandom, startScreen.BenchmarkSpeed);
                map.ConfigurePhysics(movement.WorldBoundaryMargin, physics.CellRadius, benchmark.Bodies);
                feedingSystem.BenchmarkPhysics = benchmark.Physics;
                playerEnergyCapacity = enemyEnergyCapacity = startScreen.PlayerEnergyCapacity;
                speedSystem.SetBenchmarkSpeed(benchmark.Speed);
                cameraController.ResetToCenter();
                cam.orthographicSize = 26f / Mathf.Min(1f, cam.aspect);
                restartLabel.text = "Прервать";
                benchmarkProgress.gameObject.SetActive(true);
                benchmarkProgress.text = benchmark.Progress;
            }
            StartSimulation();
            benchmark?.Begin(bacteria, foods);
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

        if (benchmark == null)
        {
            bool overUI = inspectionView.ContainsPointer();
            cameraController.UpdateNavigation(overUI);
            physics.SyncPhysicsState(bacteria, foods);
            inspectionSystem.HandleInput(overUI, cameraController.Panned);
        }
        UIKeyboardNavigation.Cycle(hudCanvasGo.transform);

        double visualStart = benchmark == null ? 0 : Time.realtimeSinceStartupAsDouble;
        TickVisualTimers();
        renderSystem.Sync(bacteria, foods, visualTime);
        benchmark?.Frame(Time.realtimeSinceStartupAsDouble - visualStart);
        int inspectedIndex = inspectionSystem.Refresh();
        if (inspectedIndex >= 0)
        {
            if (inspectionSystem.Following) cameraController.Focus(bacteria[inspectedIndex].VisualPosition);
            renderSystem.UpdatePortrait(inspectedIndex, inspectionView);
        }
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
        int current = FrameStatistics.CurrentFps(Time.unscaledDeltaTime);
        if (current != displayedFps)
        {
            displayedFps = current;
            fpsText.text = current < fpsLabels.Length
                ? (fpsLabels[current] ??= $"FPS: {current}") : $"FPS: {current}";
        }
        fpsAccumulator += Time.unscaledDeltaTime;
        fpsFrameCount++;
        if (fpsAccumulator >= 1f)
        {
            int fps = Mathf.RoundToInt(fpsFrameCount / fpsAccumulator);
            fpsAccumulator = 0f;
            fpsFrameCount = 0;
            GameLogger.Log($"FPS: {fps} steps={fixedSteps} foodMs={foodSeconds * 1000:F2} bacteriaMs={bacteriaSeconds * 1000:F2} cells={bacteria.Count}");
            if (benchmark != null) benchmarkProgress.text = benchmark.Progress;
            fixedSteps = 0;
            foodSeconds = bacteriaSeconds = 0;
        }
    }

    private void FixedUpdate()
    {
        if (!simulationStarted || (startScreen != null && !startScreen.IsDone)) return;
        if (benchmark != null && (benchmark.Done || benchmark.Invalid != null || restartRequested || speedSystem.Multiplier != benchmark.Speed)) return;

        // Unity scales the number of fixed steps, not their simulated duration.
        float dt = Time.fixedDeltaTime;
        totalTime += dt;
        double start = Time.realtimeSinceStartupAsDouble;
        foodSystem.Update(dt);
        double afterFood = Time.realtimeSinceStartupAsDouble;
        UpdateBacteria(dt);
        foodSeconds += afterFood - start;
        double elapsed = Time.realtimeSinceStartupAsDouble - afterFood;
        bacteriaSeconds += elapsed;
        benchmark?.EndStep(physics, bacteria, foods, afterFood - start, elapsed);
        fixedSteps++;
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused) benchmark?.LoseFocus();
    }

    private void EndBenchmark()
    {
        var run = benchmark;
        run.Frame(0);
        bool changeSpeed = !restartRequested && run.Invalid == null && speedSystem.Multiplier != run.Speed;
        bool success = run.Done && run.Invalid == null && !restartRequested && !changeSpeed;
        int nextSpeed = (int)speedSystem.Multiplier;
        if (success) run.Finish(bacteria.Count, foods.Count, automatedRuns > 0);
        else GameLogger.Log($"BENCHMARK ABORTED step={run.Step} reason={run.Invalid ?? (changeSpeed ? "speed-change" : "cancelled")}");
        benchmark = null;
        feedingSystem.BenchmarkPhysics = null;
        restartRequested = false;
        restartLabel.text = "Заново";
        benchmarkProgress.gameObject.SetActive(false);
        PerformRestart();
        map.ConfigurePhysics(movement.WorldBoundaryMargin, physics.CellRadius, transform);
        run.Restore();
        if (!changeSpeed) map.Apply(startScreen.MapSize);
        renderSystem.Sync(bacteria, foods, visualTime);
        UpdateHUDVisibility();
        if (changeSpeed)
        {
            startScreen.StartBenchmark(nextSpeed);
            return;
        }
        if (automatedRuns > 0)
        {
            if (--automatedRuns == 0 || !success) Application.Quit(success ? 0 : 1);
        }
        else
        {
            if (success) BenchmarkResultsView.Show(startScreen, run.Result, run.Baseline, run.Warning, run.Speed);
        }
    }

    private void RequestRestart()
    {
        restartRequested = true;
    }

    private void PerformRestart()
    {
        // Reset simulation state
        speedSystem.Reset();
        fpsAccumulator = 0;
        fpsFrameCount = fixedSteps = 0;
        foodSeconds = bacteriaSeconds = 0;
        inspectionSystem.Clear();
        effects.Clear();
        physics.ClearPhysicsBodies(bacteria, foods);
        simulationStarted = false;
        totalTime = 0f;
        visualTime = 0f;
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

        restartLabel = restartButton.GetComponentInChildren<Text>();
        benchmarkProgress = UiFactory.CreateLabel(hudCanvasGo.transform, "", 20, FontStyle.Bold,
            VisualTokens.Mint, TextAnchor.MiddleLeft, "BenchmarkProgress", false);
        var progressRect = benchmarkProgress.rectTransform;
        progressRect.anchorMin = progressRect.anchorMax = new Vector2(0, 1);
        progressRect.sizeDelta = new Vector2(320, 44);
        progressRect.anchoredPosition = new Vector2(186, -46);
        var hint = UiFactory.CreateLabel(progressRect, "Смена скорости начнёт тест заново", 16, FontStyle.Normal,
            Color.white, TextAnchor.MiddleLeft, "SpeedHint", false);
        hint.rectTransform.sizeDelta = new Vector2(320, 30);
        hint.rectTransform.anchoredPosition = new Vector2(0, -28);
        benchmarkProgress.gameObject.SetActive(false);
        inspectionView = new InspectionView(hudCanvasGo.transform);
        UiFactory.CreateVersionLabel(hudCanvasGo.transform);

        UIKeyboardNavigation.Prepare(hudCanvasGo.transform, null);
        UpdateHUDVisibility();
    }

    private void UpdateHUDVisibility()
    {
        worldFactory?.SetBordersVisible(simulationStarted);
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
            cell.TickMutagen(deltaTime);
            cell.eatingPulse = Mathf.Max(0f, cell.eatingPulse - deltaTime / 0.28f);
            if (cell.battleDamageCooldown > 0f)
                cell.battleDamageCooldown = Mathf.Max(0f, cell.battleDamageCooldown - deltaTime);
            if (cell.postImpulseFleeTimer > 0f)
                cell.postImpulseFleeTimer = Mathf.Max(0f, cell.postImpulseFleeTimer - deltaTime);
            if (cell.damageFlashTimer > 0f)
                cell.damageFlashTimer = Mathf.Max(0f, cell.damageFlashTimer - deltaTime);
            if (cell.damagePopupTimer > 0f)
                cell.damagePopupTimer = Mathf.Max(0f, cell.damagePopupTimer - deltaTime);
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
                cell.energyCapacity, balanceConfig.baseMaintenanceCost);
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
                if (simulationRandom.Value() < cell.DivisionChance())
                {
                    Divide(cell);
                }
            }

        }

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
        division.StartDivisionAnimation(cell, bacteria, benchmark?.Bodies ?? worldFactory.CellsRoot);
        if (bacteria.Count == previousCount) return;
        benchmark?.RecordBirth();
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

    Bacterium CreateBacterium(Vector2 position, int teamId, bool isEnemy)
    {
        // Absolute spawn offsets overflow tiny maps; clamp before body creation (all spawns pass here)
        position = map.ClampInsideBounds(position, movement.WorldBoundaryMargin);

        float energyCapacity = isEnemy ? enemyEnergyCapacity : playerEnergyCapacity;
        float speed = isEnemy ? enemySpeed : playerSpeed;
        float detectionRadius = isEnemy ? enemyDetectionRadius : playerDetectionRadius;
        float divisionChanceMax = (isEnemy ? enemyDivisionChancePercent : playerDivisionChancePercent) * 0.01f;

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

        physics.AttachBacteriumBody(b, position, benchmark?.Bodies ?? worldFactory.CellsRoot, bacteria, foods);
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
        benchmark?.Restore();
        physics.ClearPhysicsBodies(bacteria, foods);
        backdrop?.Dispose();
        effects?.Dispose();
        if (worldFactory != null) worldFactory.Dispose();
        GameLogger.Shutdown();
    }

    private void OnDrawGizmos()
    {
        if (Application.isPlaying && !simulationStarted) return;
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
