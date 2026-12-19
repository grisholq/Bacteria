using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BacteriaSim : MonoBehaviour
{
    private readonly List<Bacterium> bacteria = new List<Bacterium>();
    private readonly List<Food> foods = new List<Food>();
    private readonly Rect worldRect = new Rect(-25f, -25f, 50f, 50f);
    private const float CellRadius = 0.3f;
    private const float BattleDamageCooldown = 0.25f;
    private const float DamageFlashDuration = 0.18f;
    private const float AttackDecisionInterval = 5f;
    private const float FleeDecisionDuration = 1f;
    private const float TargetEnemyCacheDuration = 0.5f;
    private const float WanderTimerMin = 3f;
    private const float WanderTimerMax = 8f;
    private const float MaxTurnRateDegPerSec = 360f;
    private const float BattleImpulse = 2.5f;
    private const int BacteriaLayer = 8;
    private const int FoodLayer = 9;
    private const int BoundsLayer = 10;
    private const float BoundsWallThickness = 2f;

    private BalanceConfig balanceConfig;
    private SimulationRandom simulationRandom;
    private float totalTime;

    private Texture2D dotTex;
    private Sprite dotSprite;
    private Texture2D backgroundTexture;
    private Sprite backgroundSprite;
    private Sprite[] foodSprites;
    private Color[] foodColors;
    private readonly Dictionary<string, Sprite> cellSprites = new Dictionary<string, Sprite>();
    private BacteriaFoodSystem foodSystem;
    private BacteriaRenderSystem renderSystem;
    private Transform cellsRoot;
    private Transform foodsRoot;
    private Camera cam;
    private BacteriaCameraController cameraController;
    private StartScreen startScreen;

    private const float mapViewportWidth = 1f; // Full screen
    private const float simulationTimeScale = 1f;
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

    // Energy cost model (also used by start-screen preview)
    private const float MaintenanceSpeedFactor = 0.08f;
    private const float MaintenanceSearchFactor = 0.05f;
    private const float MaintenanceCapacityFactor = 0.15f;
    private const float DivisionCostPerPercent = 0.8f;

    // Wander ally sampling buffers (reused)
    private Vector2[] wanderAllyPositions = new Vector2[64];
    private int[] wanderAllyTeamIds = new int[64];

    private float enemySpawnAccumulator = 0f;
    private int enemyCarryingCapacity = 20;
    private float enemySpawnRate = 0.5f;

    // Division
    private float divisionCheckTimer = 0f;
    private const float divisionCheckInterval = 1f; // Check every second
    private const float minDivisionChance = 0.01f;  // 1% at near-zero energy
    private const float maxDivisionChance = 0.07f;  // 7% at max energy
    private const float divisionEnergyToFoodFraction = 0.30f; // 30% of energy becomes food
    private const float divisionEnergyToDaughtersFraction = 0.70f; // 70% of energy to daughters
    private const int divisionFoodPieceCountMin = 2;
    private const int divisionFoodPieceCountMax = 3;

    // Animation
    private const float divisionAnimDuration = 0.5f; // Fly apart only
    private const float deathAnimDuration = 0.5f; // Shrink + food burst
    private const float divisionFlyDistance = 0.4f; // Even smaller fly distance
    private const float divisionSpeedRampDuration = 2f; // Speed ramp-up after division

    // Inspect panel
    private enum InspectType { None, Food, Bacterium }
    private InspectType inspectType = InspectType.None;
    private Food inspectedFood;
    private Bacterium inspectedBacterium;

    // HUD (Unity UI)
    private GameObject hudCanvasGo;
    private GameObject inspectPanelGo;
    private Text inspectTitleText;
    private Text inspectBodyText;
    private Button inspectDivideButton;
    private Button inspectKillButton;
    private GameObject inspectActionsRow;
    private Button restartButton;
    private bool inspectPanelWasVisible;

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
        CreateWorldBounds();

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
        cameraController = new BacteriaCameraController(cam, worldRect, mapViewportWidth);
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = VisualTokens.FieldDeep;

        CreateDotSprite();
        CreateFoodSprites();
        CreateCellSprites();
        CreateBackground();
        CreateRoots();

        // Find start screen
        startScreen = FindObjectOfType<StartScreen>();

        foodSystem = new BacteriaFoodSystem(foods, foodSprites, worldRect, balanceConfig, simulationRandom);
        if (foodSystem.UsePhysicsBodies)
        {
            foodSystem.OnFoodCreated = AttachFoodBody;
            foodSystem.OnFoodDestroyed = DestroyFoodBody;
        }
        renderSystem = new BacteriaRenderSystem(dotSprite, foodSprites, foodColors, cellSprites,
            balanceConfig, cellsRoot, foodsRoot);

        UIKeyboardNavigation.EnsureEventSystem();
        CreateGameHUD();

        // Hide any leftover UI panels from scene
        HideLegacyUIPanels();

        // Don't auto-start - wait for start screen
        if (startScreen == null)
        {
            Debug.LogWarning("StartScreen not found, starting simulation with defaults");
            StartSimulation();
        }
    }

    private void CreateWorldBounds()
    {
        Rect effective = new Rect(worldRect.xMin + WorldBoundaryMargin, worldRect.yMin + WorldBoundaryMargin,
            worldRect.width - WorldBoundaryMargin * 2f, worldRect.height - WorldBoundaryMargin * 2f);
        float innerLeft = effective.xMin - CellRadius;
        float innerRight = effective.xMax + CellRadius;
        float innerBottom = effective.yMin - CellRadius;
        float innerTop = effective.yMax + CellRadius;
        float half = BoundsWallThickness * 0.5f;
        float horizontalSpan = effective.width + CellRadius * 2f + BoundsWallThickness * 2f;
        float verticalSpan = effective.height + CellRadius * 2f + BoundsWallThickness * 2f;

        CreateBoundsWall("WorldBounds_Left", new Vector2(innerLeft - half, effective.center.y),
            new Vector2(BoundsWallThickness, verticalSpan));
        CreateBoundsWall("WorldBounds_Right", new Vector2(innerRight + half, effective.center.y),
            new Vector2(BoundsWallThickness, verticalSpan));
        CreateBoundsWall("WorldBounds_Bottom", new Vector2(effective.center.x, innerBottom - half),
            new Vector2(horizontalSpan, BoundsWallThickness));
        CreateBoundsWall("WorldBounds_Top", new Vector2(effective.center.x, innerTop + half),
            new Vector2(horizontalSpan, BoundsWallThickness));
    }

    private void CreateBoundsWall(string name, Vector2 center, Vector2 size)
    {
        GameObject go = new GameObject(name);
        go.layer = BoundsLayer;
        go.transform.SetParent(transform, false);
        go.transform.position = new Vector3(center.x, center.y, 0f);
        BoxCollider2D col = go.AddComponent<BoxCollider2D>();
        col.size = size;
    }

    private void AttachFoodBody(Food food)
    {
        if (food == null || food.go != null) return;

        GameObject go = new GameObject("FoodBody");
        go.layer = FoodLayer;
        go.transform.SetParent(foodsRoot, false);
        go.transform.position = new Vector3(food.pos.x, food.pos.y, 0f);

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.linearDamping = 3f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.position = food.pos;
        rb.linearVelocity = food.vel;

        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.radius = Mathf.Max(0.01f, food.radius);

        FoodPhysicsAgent agent = go.AddComponent<FoodPhysicsAgent>();
        agent.food = food;

        food.go = go;
        food.rb = rb;
        food.col = col;

        // Food must not push bacteria or other food; wall colliders still contain it.
        for (int i = 0; i < bacteria.Count; i++)
        {
            if (bacteria[i].col != null) Physics2D.IgnoreCollision(col, bacteria[i].col, true);
        }
        for (int i = 0; i < foods.Count; i++)
        {
            Food other = foods[i];
            if (other != food && other.col != null) Physics2D.IgnoreCollision(col, other.col, true);
        }
    }

    private void DestroyFoodBody(Food food)
    {
        if (food == null) return;
        if (food.go != null) Destroy(food.go);
        food.go = null;
        food.rb = null;
        food.col = null;
    }

    private void AttachBacteriumBody(Bacterium cell, Vector2 position)
    {
        if (cell == null || cell.go != null) return;

        GameObject go = new GameObject("BacteriumBody");
        go.layer = BacteriaLayer;
        go.transform.SetParent(cellsRoot, false);
        go.transform.position = new Vector3(position.x, position.y, 0f);

        Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.linearDamping = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.position = position;
        rb.linearVelocity = cell.vel;

        CircleCollider2D col = go.AddComponent<CircleCollider2D>();
        col.radius = CellRadius;

        BacteriaPhysicsAgent agent = go.AddComponent<BacteriaPhysicsAgent>();
        agent.sim = this;
        agent.cell = cell;

        cell.go = go;
        cell.rb = rb;
        cell.col = col;
        cell.pos = position;

        for (int i = 0; i < bacteria.Count; i++)
        {
            Bacterium other = bacteria[i];
            if (other != cell && other.teamId == cell.teamId && other.col != null)
                Physics2D.IgnoreCollision(col, other.col, true);
        }
        for (int i = 0; i < foods.Count; i++)
        {
            if (foods[i].col != null) Physics2D.IgnoreCollision(col, foods[i].col, true);
        }
    }

    private void DestroyBacteriumBody(Bacterium cell)
    {
        if (cell == null) return;
        if (cell.go != null) Destroy(cell.go);
        cell.go = null;
        cell.rb = null;
        cell.col = null;
    }

    private void SyncBacteriumFromBody(Bacterium cell)
    {
        if (cell == null || cell.rb == null) return;
        cell.pos = cell.rb.position;
        cell.vel = cell.rb.linearVelocity;
    }

    private void SyncPhysicsState()
    {
        for (int i = 0; i < bacteria.Count; i++) SyncBacteriumFromBody(bacteria[i]);
        for (int i = 0; i < foods.Count; i++)
        {
            Food food = foods[i];
            if (food.rb == null) continue;
            food.pos = food.rb.position;
            food.vel = food.rb.linearVelocity;
        }
    }

    private void ClearPhysicsBodies()
    {
        for (int i = 0; i < bacteria.Count; i++) DestroyBacteriumBody(bacteria[i]);
        for (int i = 0; i < foods.Count; i++) DestroyFoodBody(foods[i]);
    }

    private void HideLegacyUIPanels()
    {
        // Hide leftover scene canvases only; runtime HUD/start canvases stay visible.
        var canvases = FindObjectsOfType<Canvas>();
        foreach (var canvas in canvases)
        {
            if (canvas.gameObject == hudCanvasGo ||
                (startScreen != null && canvas.transform.IsChildOf(startScreen.transform)))
                continue;

            canvas.gameObject.SetActive(false);
        }
    }

    private void ApplyStartScreenSettings()
    {
        if (startScreen == null) return;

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
        ClearPhysicsBodies();
        bacteria.Clear();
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
                worldRect.xMin + 5f + simulationRandom.Range(-2f, 2f),
                worldRect.center.y + simulationRandom.Range(-5f, 5f)
            );
            Bacterium playerCell = CreateBacterium(spawnPos, 0, false); // teamId 0 = player (blue)
            playerCell.energy = playerEnergyCapacity * balanceConfig.initialPlayerEnergyFraction;
            bacteria.Add(playerCell);
        }

        // Spawn initial enemies (red)
        for (int i = 0; i < enemyStartCount; i++)
        {
            Vector2 enemyPos = new Vector2(
                worldRect.xMax - 5f + simulationRandom.Range(-3f, 3f),
                worldRect.center.y + simulationRandom.Range(-8f, 8f)
            );
            Bacterium enemy = CreateBacterium(enemyPos, 1, true); // teamId 1 = enemy (red)
            enemy.energy = enemyEnergyCapacity * balanceConfig.initialEnemyEnergyFraction;
            bacteria.Add(enemy);
        }

        // Spawn initial food - use custom food energy
        int initialFoodPieces = 30;
        for (int i = 0; i < initialFoodPieces; i++)
        {
            Vector2 pos = new Vector2(
                simulationRandom.Range(worldRect.xMin + 1f, worldRect.xMax - 1f),
                simulationRandom.Range(worldRect.yMin + 1f, worldRect.yMax - 1f)
            );
            foodSystem.AddFood(pos, foodEnergy);
        }
        GameLogger.Log("SIM INIT COMPLETE");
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
            UpdateHUDVisibility();
        }
        else if (!simulationStarted && startScreen == null)
        {
            // No start screen - start with defaults
            StartSimulation();
            simulationStarted = true;
            UpdateHUDVisibility();
        }

        cameraController.UpdateNavigation(false);
        SyncPhysicsState();

        // Handle inspect panel clicks
        HandleInspectInput();
        UIKeyboardNavigation.Cycle(hudCanvasGo.transform);

        renderSystem.Sync(bacteria, foods, totalTime);
        RefreshInspectPanel();
    }

    private void FixedUpdate()
    {
        if (!simulationStarted || (startScreen != null && !startScreen.IsDone)) return;

        float dt = Time.fixedDeltaTime * simulationTimeScale;
        totalTime += dt;
        foodSystem.Update(dt);
        UpdateBacteria(dt);
    }

    private void RequestRestart()
    {
        restartRequested = true;
    }

    private void PerformRestart()
    {
        // Reset simulation state
        ClearInspection();
        ClearPhysicsBodies();
        simulationStarted = false;
        totalTime = 0f;
        enemySpawnAccumulator = 0f;
        bacteria.Clear();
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

    private void HandleInspectInput()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (Input.GetMouseButtonDown(0))
        {

            // Raycast to find what was clicked
            Vector2 mouseWorldPos = cam.ScreenToWorldPoint(Input.mousePosition);

            // Check food first (top layer)
            bool found = false;
            float clickRadius = 0.5f;
            for (int i = foods.Count - 1; i >= 0; i--)
            {
                Food food = foods[i];
                if ((food.pos - mouseWorldPos).sqrMagnitude <= clickRadius * clickRadius)
                {
                    inspectedFood = food;
                    inspectedBacterium = null;
                    inspectType = InspectType.Food;
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                // Check bacteria
                for (int i = bacteria.Count - 1; i >= 0; i--)
                {
                    Bacterium cell = bacteria[i];
                    if ((cell.pos - mouseWorldPos).sqrMagnitude <= clickRadius * clickRadius)
                    {
                        inspectedBacterium = cell;
                        inspectedFood = null;
                        inspectType = InspectType.Bacterium;
                        found = true;
                        break;
                    }
                }
            }

            if (!found)
            {
                // Clicked empty space - clear inspection
                inspectType = InspectType.None;
                inspectedFood = null;
                inspectedBacterium = null;
            }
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
        restartBg.color = new Color(0.70f, 0.26f, 0.26f, 1f);
        restartButton = restartGo.AddComponent<Button>();
        restartButton.targetGraphic = restartBg;
        SetButtonColors(restartButton, new Color(0.70f, 0.26f, 0.26f, 1f), new Color(0.82f, 0.34f, 0.34f, 1f), new Color(0.56f, 0.18f, 0.18f, 1f));
        restartButton.onClick.AddListener(RequestRestart);
        CreateHUDLabel(restartGo.transform, "Заново", 18, FontStyle.Bold, new Color(0.98f, 0.95f, 0.95f, 1f), TextAnchor.MiddleCenter);
        StretchFull(restartGo.transform.Find("Label").GetComponent<RectTransform>());

        // Inspect panel (bottom-left)
        inspectPanelGo = new GameObject("InspectPanel");
        inspectPanelGo.transform.SetParent(hudCanvasGo.transform, false);
        RectTransform panelRect = inspectPanelGo.AddComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0f, 0f);
        panelRect.anchorMax = new Vector2(0f, 0f);
        panelRect.pivot = new Vector2(0f, 0f);
        panelRect.anchoredPosition = new Vector2(24f, 24f);
        panelRect.sizeDelta = new Vector2(420f, 360f);

        Image panelBg = inspectPanelGo.AddComponent<Image>();
        panelBg.sprite = UISprites.Rounded(12f);
        panelBg.type = Image.Type.Sliced;
        panelBg.color = new Color(0.11f, 0.17f, 0.24f, 0.99f);
        panelBg.raycastTarget = false;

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

        inspectTitleText = CreateHUDLabel(inspectPanelGo.transform, "", 20, FontStyle.Bold, new Color(0.98f, 0.99f, 1f, 1f), TextAnchor.MiddleLeft).GetComponent<Text>();
        inspectBodyText = CreateHUDLabel(inspectPanelGo.transform, "", 18, FontStyle.Normal, new Color(0.88f, 0.93f, 0.97f, 1f), TextAnchor.UpperLeft).GetComponent<Text>();
        inspectBodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
        inspectBodyText.verticalOverflow = VerticalWrapMode.Overflow;
        LayoutElement bodyLayout = inspectBodyText.GetComponent<LayoutElement>();
        bodyLayout.flexibleHeight = 1;
        bodyLayout.minHeight = 140f;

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

        inspectDivideButton = CreateActionButton(inspectActionsRow.transform, "Делить", new Color(0.20f, 0.50f, 0.76f, 1f), new Color(0.28f, 0.62f, 0.88f, 1f), new Color(0.15f, 0.40f, 0.64f, 1f));
        inspectDivideButton.onClick.AddListener(OnInspectDivideClicked);

        inspectKillButton = CreateActionButton(inspectActionsRow.transform, "Убить", new Color(0.66f, 0.26f, 0.26f, 1f), new Color(0.78f, 0.34f, 0.34f, 1f), new Color(0.52f, 0.18f, 0.18f, 1f));
        inspectKillButton.onClick.AddListener(OnInspectKillClicked);

        UIKeyboardNavigation.Prepare(hudCanvasGo.transform, null);
        inspectPanelGo.SetActive(false);
        UpdateHUDVisibility();
    }

    private void UpdateHUDVisibility()
    {
        if (restartButton != null)
            restartButton.gameObject.SetActive(simulationStarted);

        bool showInspect = inspectType != InspectType.None;
        if (inspectPanelGo != null)
            inspectPanelGo.SetActive(showInspect);

        if (EventSystem.current == null) return;

        if (simulationStarted && restartButton != null && restartButton.gameObject.activeInHierarchy &&
            (EventSystem.current.currentSelectedGameObject == null || !EventSystem.current.currentSelectedGameObject.activeInHierarchy))
        {
            EventSystem.current.SetSelectedGameObject(restartButton.gameObject);
        }

        if (showInspect && !inspectPanelWasVisible && inspectDivideButton != null && inspectDivideButton.gameObject.activeInHierarchy)
            EventSystem.current.SetSelectedGameObject(inspectDivideButton.gameObject);

        inspectPanelWasVisible = showInspect;
    }

    private void RefreshInspectPanel()
    {
        if (inspectPanelGo == null) return;

        if (inspectType == InspectType.Bacterium && (inspectedBacterium == null || !bacteria.Contains(inspectedBacterium)))
            ClearInspection();

        if (inspectType == InspectType.Food && (inspectedFood == null || !foods.Contains(inspectedFood)))
            ClearInspection();

        if (inspectType == InspectType.None)
        {
            UpdateHUDVisibility();
            return;
        }

        if (inspectType == InspectType.Food && inspectedFood != null)
        {
            inspectTitleText.text = "Еда";
            inspectBodyText.text =
                $"Энергия: {inspectedFood.amount:F1}\n" +
                $"Радиус: {inspectedFood.radius:F2}";
            if (inspectActionsRow != null) inspectActionsRow.SetActive(false);
        }
        else if (inspectType == InspectType.Bacterium && inspectedBacterium != null)
        {
            string teamName = inspectedBacterium.isEnemy ? "враг" : "игрок";
            float energyFraction = inspectedBacterium.energyCapacity > 0 ? inspectedBacterium.energy / inspectedBacterium.energyCapacity : 0f;
            float maxChance = Mathf.Max(0.0001f, inspectedBacterium.divisionChanceMax);
            float minChance = Mathf.Min(minDivisionChance, maxChance);
            float divisionChancePercent = minChance * Mathf.Pow(maxChance / minChance, energyFraction) * 100f;
            float energyCost = CalculateEnergyMaintenanceCost(inspectedBacterium);
            float deathFoodEnergy = inspectedBacterium.divisionMemoryEnergy;

            inspectTitleText.text = $"Бактерия ({teamName})";
            inspectBodyText.text =
                $"Статус: {BacteriumStatusLabels.Get(inspectedBacterium.status)}\n" +
                $"Скорость: {inspectedBacterium.speed:F1}\n" +
                $"Шанс деления: {divisionChancePercent:F1}% / сек\n" +
                $"Энергия: {inspectedBacterium.energy:F1} / {inspectedBacterium.energyCapacity:F1}\n" +
                $"Радиус обнаружения: {inspectedBacterium.detectionRadius:F1}\n" +
                $"Расход: {energyCost:F2} / сек\n" +
                $"Плата за деление: {DivisionCost(inspectedBacterium):F1}\n" +
                $"При смерти: {deathFoodEnergy:F1} энергии еды";
            if (inspectActionsRow != null) inspectActionsRow.SetActive(true);
        }

        UpdateHUDVisibility();
    }

    private void ClearInspection()
    {
        inspectType = InspectType.None;
        inspectedFood = null;
        inspectedBacterium = null;
    }

    private void OnInspectDivideClicked()
    {
        if (inspectType == InspectType.Bacterium && inspectedBacterium != null && bacteria.Contains(inspectedBacterium))
            StartDivisionAnimation(inspectedBacterium);
    }

    private void OnInspectKillClicked()
    {
        if (inspectType == InspectType.Bacterium && inspectedBacterium != null && bacteria.Contains(inspectedBacterium))
            StartDeathAnimation(inspectedBacterium);
    }

    private Button CreateActionButton(Transform parent, string label, Color normal, Color highlighted, Color pressed)
    {
        GameObject go = new GameObject(label + "Button");
        go.transform.SetParent(parent, false);
        Image bg = go.AddComponent<Image>();
        bg.sprite = UISprites.Rounded(8f);
        bg.type = Image.Type.Sliced;
        bg.color = normal;
        Button button = go.AddComponent<Button>();
        button.targetGraphic = bg;
        SetButtonColors(button, normal, highlighted, pressed);

        LayoutElement le = go.AddComponent<LayoutElement>();
        le.minHeight = 38f;
        le.preferredHeight = 38f;
        le.flexibleWidth = 1f;

        GameObject textGo = CreateHUDLabel(go.transform, label, 18, FontStyle.Bold, new Color(0.98f, 0.99f, 1f, 1f), TextAnchor.MiddleCenter);
        StretchFull(textGo.GetComponent<RectTransform>());
        return button;
    }

    private void SetButtonColors(Button button, Color normal, Color highlighted, Color pressed)
    {
        ColorBlock colors = button.colors;
        colors.normalColor = normal;
        colors.highlightedColor = highlighted;
        colors.pressedColor = pressed;
        colors.selectedColor = highlighted;
        colors.disabledColor = new Color(0.3f, 0.3f, 0.3f, 0.6f);
        colors.colorMultiplier = 1f;
        colors.fadeDuration = 0.08f;
        button.colors = colors;
    }

    private GameObject CreateHUDLabel(Transform parent, string text, int fontSize, FontStyle style, Color color, TextAnchor alignment)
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

        LayoutElement le = go.AddComponent<LayoutElement>();
        le.minHeight = fontSize + 8;
        le.flexibleWidth = 1f;
        return go;
    }

    private void StretchFull(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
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
            SyncBacteriumFromBody(cell);
            cell.age += deltaTime;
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

            // Skip simulation updates for animating cells
            if (cell.animState != Bacterium.AnimState.None)
            {
                if (cell.rb != null) cell.rb.linearVelocity = Vector2.zero;
                cell.status = BacteriumStatusResolver.Resolve(
                    cell.animState == Bacterium.AnimState.Dividing,
                    cell.animState == Bacterium.AnimState.Dying,
                    false, cell.wantToAttack, cell.wantsToFlee, cell.postImpulseFleeTimer > 0f);

                // Update animation timer
                cell.animTimer += deltaTime;

                if (cell.animState == Bacterium.AnimState.Dividing)
                {
                    // Division animation
                    float t = Mathf.Clamp01(cell.animTimer / divisionAnimDuration);
                    cell.animScale = 1f - t; // Shrink to 0

                    if (t >= 1f)
                    {
                        // Animation complete: finalize division
                        FinalizeDivision(cell);
                    }
                    continue; // Skip other updates during animation
                }
                else if (cell.animState == Bacterium.AnimState.Dying)
                {
                    // Death animation: shrink then burst food
                    float t = Mathf.Clamp01(cell.animTimer / deathAnimDuration);
                    cell.animScale = 1f - t; // Shrink to 0

                    if (t >= 1f)
                    {
                        // Animation complete: spawn food and remove
                        foodSystem.SpawnDeathFood(cell, cell.divisionMemoryEnergy);
                        DestroyBacteriumBody(cell);
                        bacteria.RemoveAt(i);
                    }
                    continue; // Skip other updates during animation
                }
            }

            // Update post-division speed ramp timer
            if (cell.divisionSpeedRampTimer > 0f)
            {
                cell.divisionSpeedRampTimer -= deltaTime;
                if (cell.divisionSpeedRampTimer < 0f) cell.divisionSpeedRampTimer = 0f;
            }

            // Determine attack chance based on enemy presence, ally density, and energy
            DetermineAttackChance(cell);

            // Energy maintenance cost per second
            float energyCost = CalculateEnergyMaintenanceCost(cell);
            cell.energy -= energyCost * deltaTime;

            // Update movement
            UpdateMovement(cell, deltaTime);

            // Check food contact and eat
            EatFoodOnContact(cell);

            // Clamp energy (upper bound)
            cell.energy = Mathf.Min(cell.energy, cell.energyCapacity);

            // IMMEDIATE death check: die as soon as energy reaches 0 (before division check)
            if (cell.energy <= 0f)
            {
                StartDeathAnimation(cell);
                continue;
            }

            // Division check (once per second) - only for non-animating cells with positive energy
            if (checkDivisionThisFrame && cell.energy > 0f)
            {
                float energyFraction = cell.energyCapacity > 0f ? cell.energy / cell.energyCapacity : 0f;
                // Exponential growth: chance = min * (max/min)^energyFraction
                float maxChance = Mathf.Max(0.0001f, cell.divisionChanceMax);
                float minChance = Mathf.Min(minDivisionChance, maxChance);
                float divisionChance = minChance * Mathf.Pow(maxChance / minChance, energyFraction);
                if (simulationRandom.Value() < divisionChance)
                {
                    StartDivisionAnimation(cell);
                }
            }

        }

        // Simple enemy population control
        UpdateEnemyPopulation(deltaTime);
    }

    private void UpdateMovement(Bacterium cell, float deltaTime)
    {
        Vector2 desiredDir = Vector2.zero;
        Vector2 currentPos = cell.rb != null ? cell.rb.position : cell.pos;
        Vector2 currentVel = cell.rb != null ? cell.rb.linearVelocity : cell.vel;

        // Steer toward or away from the cached enemy target; physics handles contact damage.
        Bacterium enemy = GetTargetEnemy(cell);
        bool enemyVisible = enemy != null;
        if (cell.wantsToFlee)
        {
            if (enemyVisible)
            {
                Vector2 enemyPos = enemy.rb != null ? enemy.rb.position : enemy.pos;
                Vector2 toEnemy = enemyPos - currentPos;
                if (toEnemy.sqrMagnitude > 0.0001f) cell.fleeDirection = -toEnemy.normalized;
            }
            desiredDir = cell.fleeDirection;
        }
        else if (enemyVisible && cell.wantToAttack)
        {
            Vector2 enemyPos = enemy.rb != null ? enemy.rb.position : enemy.pos;
            desiredDir = (enemyPos - currentPos).normalized;
        }

        // If still no desired direction, seek food or wander
        if (desiredDir.sqrMagnitude < 0.0001f)
        {
            int foodIndex = FindNearestFoodIndex(cell);
            if (foodIndex >= 0)
            {
                Food food = foods[foodIndex];
                Vector2 toFood = food.pos - currentPos;
                if (toFood.sqrMagnitude > 0.0001f)
                {
                    desiredDir = toFood.normalized;
                }
                else
                {
                    cell.wanderTimer -= deltaTime;
                    if (cell.wanderTimer <= 0f)
                    {
                        int allyCount = FillWanderAllies(cell);
                        cell.wanderAngle = WanderDirectionSelector.Choose(
                            currentPos, cell.wanderAngle, cell.teamId,
                            wanderAllyPositions, wanderAllyTeamIds, allyCount,
                            simulationRandom.Value());
                        cell.wanderTimer = simulationRandom.Range(WanderTimerMin, WanderTimerMax);
                    }
                    desiredDir = new Vector2(Mathf.Cos(cell.wanderAngle), Mathf.Sin(cell.wanderAngle));
                }
            }
            else
            {
                cell.wanderTimer -= deltaTime;
                if (cell.wanderTimer <= 0f)
                {
                    int allyCount = FillWanderAllies(cell);
                    cell.wanderAngle = WanderDirectionSelector.Choose(
                        currentPos, cell.wanderAngle, cell.teamId,
                        wanderAllyPositions, wanderAllyTeamIds, allyCount,
                        simulationRandom.Value());
                    cell.wanderTimer = simulationRandom.Range(WanderTimerMin, WanderTimerMax);
                }
                desiredDir = new Vector2(Mathf.Cos(cell.wanderAngle), Mathf.Sin(cell.wanderAngle));
            }
        }

        // Initialize heading from current velocity if not set
        if (cell.currentHeading == 0f && cell.vel.sqrMagnitude > 0.0001f)
            cell.currentHeading = Mathf.Atan2(cell.vel.y, cell.vel.x) * Mathf.Rad2Deg;

        desiredDir = ApplyWorldBoundaryAvoidance(cell, desiredDir);
        cell.status = BacteriumStatusResolver.Resolve(
            false, false, enemyVisible, cell.wantToAttack, cell.wantsToFlee, cell.postImpulseFleeTimer > 0f);

        float speedMultiplier = 1f;
        if (cell.divisionSpeedRampTimer > 0f)
        {
            float progress = 1f - cell.divisionSpeedRampTimer / divisionSpeedRampDuration;
            speedMultiplier = Mathf.Clamp01(progress);
        }

        Vector2 targetVel = desiredDir.sqrMagnitude > 0.0001f
            ? desiredDir * (cell.speed * speedMultiplier)
            : Vector2.zero;

        // Limit turn rate
        if (targetVel.sqrMagnitude > 0.0001f && currentVel.sqrMagnitude > 0.0001f)
        {
            float currentAngle = Mathf.Atan2(currentVel.y, currentVel.x) * Mathf.Rad2Deg;
            float targetAngle = Mathf.Atan2(targetVel.y, targetVel.x) * Mathf.Rad2Deg;
            float maxTurn = MaxTurnRateDegPerSec * deltaTime;
            float deltaAngle = Mathf.DeltaAngle(currentAngle, targetAngle);
            if (Mathf.Abs(deltaAngle) > maxTurn)
            {
                targetAngle = currentAngle + Mathf.Sign(deltaAngle) * maxTurn;
                float speed = targetVel.magnitude;
                targetVel = new Vector2(Mathf.Cos(targetAngle * Mathf.Deg2Rad), Mathf.Sin(targetAngle * Mathf.Deg2Rad)) * speed;
            }
        }

        Vector2 newVel = Vector2.MoveTowards(currentVel, targetVel, cell.acceleration * deltaTime);
        if (desiredDir.sqrMagnitude <= 0.0001f)
            newVel *= Mathf.Exp(-5f * deltaTime);

        cell.vel = newVel;
        if (cell.rb != null) cell.rb.linearVelocity = newVel;
    }

    private void EatFoodOnContact(Bacterium cell)
    {
        Vector2 center = cell.rb != null ? cell.rb.position : cell.pos;
        float eatRadius = CellRadius + balanceConfig.foodRadius;
        Collider2D[] overlaps = Physics2D.OverlapCircleAll(center, eatRadius, 1 << FoodLayer);

        for (int i = 0; i < overlaps.Length; i++)
        {
            FoodPhysicsAgent agent = overlaps[i].GetComponent<FoodPhysicsAgent>();
            if (agent == null || agent.food == null) continue;

            Food food = agent.food;
            if (food.eaterId != 0 || !foods.Contains(food)) continue;

            float energyGained = food.amount * balanceConfig.foodEnergyGainMultiplier;
            cell.energy = Mathf.Min(cell.energy + energyGained, cell.energyCapacity);
            cell.eatingPulse = 1f;
            food.eaterId = cell.teamId + 1;
            foodSystem.RemoveFood(food);
        }
    }

    public static float PreviewMaintenanceCost(float speed, float searchRadius, float energyCapacity)
    {
        return MaintenanceSpeedFactor * speed * speed +
            MaintenanceSearchFactor * searchRadius +
            MaintenanceCapacityFactor * Mathf.Sqrt(Mathf.Max(0f, energyCapacity));
    }

    public static float PreviewDivisionCost(float divisionChancePercent)
    {
        return Mathf.Max(0f, divisionChancePercent) * DivisionCostPerPercent;
    }

    private float DivisionCost(Bacterium cell)
    {
        return cell.divisionChanceMax * 100f * DivisionCostPerPercent;
    }

    private float CalculateEnergyMaintenanceCost(Bacterium cell)
    {
        return balanceConfig.baseMaintenanceCost +
            MaintenanceSpeedFactor * cell.speed * cell.speed +
            MaintenanceSearchFactor * cell.detectionRadius +
            balanceConfig.kAttack * cell.attack +
            balanceConfig.kDefense * cell.defense +
            MaintenanceCapacityFactor * Mathf.Sqrt(Mathf.Max(0f, cell.energyCapacity));
    }

    private int FindNearestFoodIndex(Bacterium cell)
    {
        int best = -1;
        float bestDistSq = cell.detectionRadius * cell.detectionRadius;

        for (int i = 0; i < foods.Count; i++)
        {
            Food food = foods[i];
            if (food.eaterId != 0) continue; // Already being eaten

            float distSq = (food.pos - cell.pos).sqrMagnitude;
            if (distSq >= bestDistSq) continue;
            if (IsFoodClaimedByCloserAlly(cell, i, distSq)) continue;

            bestDistSq = distSq;
            best = i;
        }
        return best;
    }

    private bool IsFoodClaimedByCloserAlly(Bacterium self, int foodIndex, float selfDistSq)
    {
        Food food = foods[foodIndex];
        for (int i = 0; i < bacteria.Count; i++)
        {
            Bacterium other = bacteria[i];
            if (other == self) continue;
            if (other.teamId != self.teamId) continue;
            if (other.animState != Bacterium.AnimState.None) continue;

            float otherDistSq = (food.pos - other.pos).sqrMagnitude;
            if (otherDistSq > other.detectionRadius * other.detectionRadius) continue;
            if (otherDistSq < selfDistSq) return true;
        }
        return false;
    }

    private const float WorldBoundaryMargin = 1.5f;

    private Vector2 ApplyWorldBoundaryAvoidance(Bacterium cell, Vector2 desiredDir)
    {
        Rect bounds = foodSystem.GetWorldBounds();
        float margin = WorldBoundaryMargin;
        Vector2 inward = Vector2.zero;

        if (cell.pos.x < bounds.xMin + margin) inward.x = 1f;
        if (cell.pos.x > bounds.xMax - margin) inward.x = -1f;
        if (cell.pos.y < bounds.yMin + margin) inward.y = 1f;
        if (cell.pos.y > bounds.yMax - margin) inward.y = -1f;

        if (inward.sqrMagnitude < 0.0001f) return desiredDir;
        if (desiredDir.sqrMagnitude < 0.0001f) return inward.normalized;
        return (desiredDir.normalized + inward.normalized * 2f).normalized;
    }

    /// <summary>Returns the cached enemy target, retargeting only when needed.</summary>
    private Bacterium GetTargetEnemy(Bacterium cell)
    {
        bool targetValid = IsValidEnemyTarget(cell, cell.targetEnemy);
        if (BacteriumAiTiming.ShouldRetarget(cell.targetEnemyTimer, targetValid))
        {
            cell.targetEnemy = FindNearestEnemyInDetectionRadius(cell);
            cell.targetEnemyTimer = TargetEnemyCacheDuration;
            targetValid = cell.targetEnemy != null;
        }

        return targetValid ? cell.targetEnemy : null;
    }

    private bool IsValidEnemyTarget(Bacterium cell, Bacterium target)
    {
        if (target == null || target == cell) return false;
        if (target.teamId == cell.teamId) return false;
        if (target.animState != Bacterium.AnimState.None) return false;
        if (!bacteria.Contains(target)) return false;

        float radiusSq = cell.detectionRadius * cell.detectionRadius;
        return (target.pos - cell.pos).sqrMagnitude < radiusSq;
    }

    /// <summary>Finds the nearest enemy cell within this cell's detection radius.</summary>
    private Bacterium FindNearestEnemyInDetectionRadius(Bacterium cell)
    {
        Bacterium nearest = null;
        float nearestDistSq = cell.detectionRadius * cell.detectionRadius;

        for (int i = 0; i < bacteria.Count; i++)
        {
            Bacterium other = bacteria[i];
            if (other == cell) continue;
            if (other.teamId == cell.teamId) continue; // Same team = ignore
            if (other.animState != Bacterium.AnimState.None) continue; // Dying/dividing cells don't count

            float distSq = (other.pos - cell.pos).sqrMagnitude;
            if (distSq >= nearestDistSq) continue;

            nearestDistSq = distSq;
            nearest = other;
        }
        return nearest;
    }

    /// <summary>Physics collision callback: damages both cells and separates their bodies.</summary>
    public void HandleBacteriaCollision(Bacterium cell, Collision2D collision)
    {
        if (cell == null || collision == null) return;
        BacteriaPhysicsAgent otherAgent = collision.collider.GetComponent<BacteriaPhysicsAgent>();
        if (otherAgent == null || otherAgent.cell == null) return;

        Bacterium other = otherAgent.cell;
        if (other == cell || other.teamId == cell.teamId) return;
        if (cell.animState != Bacterium.AnimState.None || other.animState != Bacterium.AnimState.None) return;
        if (cell.battleDamageCooldown > 0f || other.battleDamageCooldown > 0f) return;

        float damageToCell = Mathf.Max(1f, cell.attack - other.defense);
        float damageToOther = Mathf.Max(1f, other.attack - cell.defense);
        cell.energy -= damageToCell;
        other.energy -= damageToOther;

        cell.battleDamageCooldown = BattleDamageCooldown;
        other.battleDamageCooldown = BattleDamageCooldown;
        cell.damageFlashTimer = DamageFlashDuration;
        other.damageFlashTimer = DamageFlashDuration;

        Vector2 cellPos = cell.rb != null ? cell.rb.position : cell.pos;
        Vector2 otherPos = other.rb != null ? other.rb.position : other.pos;
        Vector2 toOther = otherPos - cellPos;
        Vector2 impulseDir = toOther.sqrMagnitude > 0.0001f ? toOther.normalized : simulationRandom.InsideUnitCircle().normalized;
        if (impulseDir.sqrMagnitude < 0.0001f) impulseDir = Vector2.right;

        cell.postImpulseFleeTimer = FleeDecisionDuration;
        other.postImpulseFleeTimer = FleeDecisionDuration;
        cell.wantToAttack = false;
        other.wantToAttack = false;
        cell.wantsToFlee = true;
        other.wantsToFlee = true;
        cell.fleeDirection = -impulseDir;
        other.fleeDirection = impulseDir;
        cell.attackDecisionTimer = FleeDecisionDuration;
        other.attackDecisionTimer = FleeDecisionDuration;
        cell.attackDecisionHadEnemy = true;
        other.attackDecisionHadEnemy = true;
        GameLogger.LogDecision(cell, "FLEE", "post_collision");
        GameLogger.LogDecision(other, "FLEE", "post_collision");

        cell.vel = -impulseDir * BattleImpulse;
        other.vel = impulseDir * BattleImpulse;
        if (cell.rb != null) cell.rb.linearVelocity = cell.vel;
        if (other.rb != null) other.rb.linearVelocity = other.vel;

        if (cell.energy <= 0f) StartDeathAnimation(cell);
        if (other.energy <= 0f) StartDeathAnimation(other);
        GameLogger.LogBattle(cell, other, damageToCell, damageToOther);
    }

    /// <summary>
    /// Determines attack chance using formula: P = allyEnergy / (allyEnergy + 3 × enemyEnergy)
    // This naturally gives: 100% if allies have all energy,
    // 0% if enemies have all energy, 25% if equal energy
    /// </summary>
    private void DetermineAttackChance(Bacterium cell)
    {
        // Flee decision is committed until its window ends; enemy blinking in/out of range must not flip it.
        if (cell.postImpulseFleeTimer > 0f) return;

        bool hasEnemy = FindNearestEnemyInDetectionRadius(cell) != null;
        if (!BacteriumAiTiming.ShouldDecide(cell.attackDecisionTimer, cell.attackDecisionHadEnemy, hasEnemy))
            return;

        if (!hasEnemy)
        {
            cell.wantToAttack = false;
            cell.wantsToFlee = false;
            cell.attackDecisionHadEnemy = false;
            cell.attackDecisionTimer = AttackDecisionInterval;
            GameLogger.LogDecision(cell, "IDLE", "no_enemy_in_range");
            return;
        }

        // Sum total energy of allies and enemies within detection radius
        float allyEnergySum = 0f;
        float enemyEnergySum = 0f;

        for (int i = 0; i < bacteria.Count; i++)
        {
            Bacterium other = bacteria[i];
            if (other == cell) continue;

            float distSq = (other.pos - cell.pos).sqrMagnitude;
            float radiusSq = cell.detectionRadius * cell.detectionRadius;

            if (distSq >= radiusSq) continue;

            if (other.teamId == cell.teamId)
            {
                allyEnergySum += other.energy;
            }
            else
            {
                enemyEnergySum += other.energy;
            }
        }

        // Formula: P = allyEnergy / (allyEnergy + 3 × enemyEnergy)
        // The factor 3 makes enemies count 3x more than allies in the decision
        float denominator = allyEnergySum + 3f * enemyEnergySum;
        float attackChance = denominator > 0f ? allyEnergySum / denominator : 0.5f;
        attackChance = Mathf.Clamp01(attackChance);

        cell.wantToAttack = simulationRandom.Value() < attackChance;
        cell.wantsToFlee = !cell.wantToAttack;
        cell.attackDecisionHadEnemy = true;
        cell.attackDecisionTimer = AttackDecisionInterval;
        GameLogger.LogDecision(cell, cell.wantToAttack ? "ATTACK" : "FLEE", $"chance={attackChance:P0} allyE={allyEnergySum:F1} enemyE={enemyEnergySum:F1}");
    }

    private int FillWanderAllies(Bacterium self)
    {
        int count = 0;
        for (int i = 0; i < bacteria.Count; i++)
        {
            Bacterium other = bacteria[i];
            if (other == self) continue;
            if (other.teamId != self.teamId) continue;
            if (other.animState != Bacterium.AnimState.None) continue;

            if (count >= wanderAllyPositions.Length)
            {
                int newSize = wanderAllyPositions.Length * 2;
                System.Array.Resize(ref wanderAllyPositions, newSize);
                System.Array.Resize(ref wanderAllyTeamIds, newSize);
            }

            wanderAllyPositions[count] = other.pos;
            wanderAllyTeamIds[count] = other.teamId;
            count++;
        }
        return count;
    }

    private void UpdateEnemyPopulation(float deltaTime)
    {
        int enemyCount = 0;
        for (int i = 0; i < bacteria.Count; i++)
            if (bacteria[i].isEnemy) enemyCount++;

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

    private void DivideBacterium(Bacterium parent)
    {
        float totalEnergy = parent.energy;

        // 30% of energy -> memorized in each daughter (15% each), drops as food on death
        float divisionMemoryEnergy = totalEnergy * divisionEnergyToFoodFraction * 0.5f;

        // 70% of energy -> split in half, given to each daughter as their current energy
        float daughterEnergy = (totalEnergy * divisionEnergyToDaughtersFraction) * 0.5f;

        // Create offspring at slightly offset position
        Vector2 childOffset = simulationRandom.InsideUnitCircle() * 0.5f;
        Vector2 childPos = parent.pos + childOffset;

        Bacterium child = new Bacterium
        {
            pos = childPos,
            vel = simulationRandom.InsideUnitCircle() * parent.speed * 0.5f,
            energy = daughterEnergy,
            energyCapacity = parent.energyCapacity,
            speed = parent.speed,
            detectionRadius = parent.detectionRadius,
            attack = parent.attack,
            defense = parent.defense,
            age = 0f,
            baseColor = parent.baseColor,
            speciesId = parent.speciesId,
            isEnemy = parent.isEnemy,
            teamId = parent.teamId,
            wanderAngle = simulationRandom.Range(0f, 360f) * Mathf.Deg2Rad,
            wanderTimer = simulationRandom.Range(WanderTimerMin, WanderTimerMax),
            acceleration = 50f,
            currentHeading = simulationRandom.Range(0f, 360f),
            divisionMemoryEnergy = divisionMemoryEnergy,
            divisionChanceMax = parent.divisionChanceMax
        };

        // Parent becomes one daughter: new energy + memorized division energy
        parent.energy = daughterEnergy;
        parent.divisionMemoryEnergy = divisionMemoryEnergy;
        parent.age = 0f; // Reset age on division

        bacteria.Add(child);
    }

    private void StartDivisionAnimation(Bacterium parent)
    {
        if (parent.animState != Bacterium.AnimState.None) return;

        float cost = DivisionCost(parent);
        if (parent.energy <= cost)
        {
            parent.energy = 0f;
            StartDeathAnimation(parent);
            return;
        }
        parent.energy -= cost;

        // Pick random direction for the two cells to fly apart
        float angle = simulationRandom.Range(0f, 360f) * Mathf.Deg2Rad;
        parent.animDirection = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        parent.animState = Bacterium.AnimState.Dividing;
        parent.animTimer = 0f;
        parent.animScale = 1f;
        if (parent.rb != null) parent.rb.linearVelocity = Vector2.zero;
    }

    private void FinalizeDivision(Bacterium parent)
    {
        float totalEnergy = parent.energy;

        // 30% of energy -> memorized in each daughter (15% each), drops as food on death
        float divisionMemoryEnergy = totalEnergy * divisionEnergyToFoodFraction * 0.5f;

        // 70% of energy -> split in half, given to each daughter as their current energy
        float daughterEnergy = (totalEnergy * divisionEnergyToDaughtersFraction) * 0.5f;

        // Create offspring flying in animDirection
        Vector2 childOffset = parent.animDirection * divisionFlyDistance;
        Vector2 childPos = parent.pos + childOffset;

        Bacterium child = new Bacterium
        {
            pos = childPos,
            vel = parent.animDirection * parent.speed * 0.1f, // Very small initial velocity
            energy = daughterEnergy,
            energyCapacity = parent.energyCapacity,
            speed = parent.speed,
            detectionRadius = parent.detectionRadius,
            attack = parent.attack,
            defense = parent.defense,
            age = 0f,
            baseColor = parent.baseColor,
            speciesId = parent.speciesId,
            isEnemy = parent.isEnemy,
            teamId = parent.teamId,
            wanderAngle = simulationRandom.Range(0f, 360f) * Mathf.Deg2Rad,
            wanderTimer = simulationRandom.Range(WanderTimerMin, WanderTimerMax),
            acceleration = 50f,
            currentHeading = simulationRandom.Range(0f, 360f),
            divisionMemoryEnergy = divisionMemoryEnergy,
            divisionSpeedRampTimer = divisionSpeedRampDuration, // Start at max, counts down to 0
            animState = Bacterium.AnimState.None,
            animTimer = 0f,
            animScale = 1f,
            divisionChanceMax = parent.divisionChanceMax
        };

        AttachBacteriumBody(child, childPos);

        // Parent becomes one daughter: flies in opposite direction
        Vector2 parentPos = parent.pos - childOffset;
        parent.pos = parentPos;
        parent.vel = -parent.animDirection * parent.speed * 0.1f;
        parent.energy = daughterEnergy;
        parent.divisionMemoryEnergy = divisionMemoryEnergy;
        parent.age = 0f; // Reset age on division
        parent.animState = Bacterium.AnimState.None;
        parent.animTimer = 0f;
        parent.animScale = 1f;
        parent.divisionSpeedRampTimer = divisionSpeedRampDuration; // Start at max, counts down to 0
        parent.attackDecisionTimer = 0f;
        parent.attackDecisionHadEnemy = false;
        parent.wantsToFlee = false;
        parent.fleeDirection = Vector2.zero;
        parent.postImpulseFleeTimer = 0f;
        parent.targetEnemy = null;
        parent.targetEnemyTimer = 0f;
        if (parent.rb != null)
        {
            parent.rb.position = parentPos;
            parent.rb.linearVelocity = parent.vel;
        }

        bacteria.Add(child);
        GameLogger.LogDivision(parent, child);
    }

    private void StartDeathAnimation(Bacterium cell)
    {
        if (cell.animState != Bacterium.AnimState.None) return;

        cell.animState = Bacterium.AnimState.Dying;
        cell.animTimer = 0f;
        cell.animScale = 1f;
        if (cell.rb != null) cell.rb.linearVelocity = Vector2.zero;
        GameLogger.LogDeath(cell, "energy_depleted");
    }

    private void SpawnEnemyCell()
    {
        Vector2 position = new Vector2(
            foodSystem.GetWorldBounds().xMax - 3f,
            simulationRandom.Range(foodSystem.GetWorldBounds().yMin + 2f, foodSystem.GetWorldBounds().yMax - 2f)
        );
        Bacterium enemy = CreateBacterium(position, 1, true);
        enemy.energy = enemyEnergyCapacity * balanceConfig.initialEnemyEnergyFraction;
        bacteria.Add(enemy);
        GameLogger.LogSpawn("Enemy", position, 1);
    }

    Bacterium CreateBacterium(Vector2 position, int teamId, bool isEnemy)
    {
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
            vel = simulationRandom.InsideUnitCircle() * speed * 0.5f,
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
            wanderTimer = simulationRandom.Range(WanderTimerMin, WanderTimerMax),
            acceleration = 50f,
            currentHeading = simulationRandom.Range(0f, 360f),
            divisionMemoryEnergy = 0f,
            divisionChanceMax = divisionChanceMax
        };

        AttachBacteriumBody(b, position);
        return b;
    }

    private void CreateDotSprite()
    {
        // Base white sprite for tinting - simple circle with soft edge
        dotTex = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        dotTex.filterMode = FilterMode.Bilinear;
        Color[] pixels = new Color[64 * 64];
        for (int y = 0; y < 64; y++)
        {
            for (int x = 0; x < 64; x++)
            {
                float dx = (x - 31.5f) / 31.5f;
                float dy = (y - 31.5f) / 31.5f;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                float alpha = Mathf.Clamp01(1f - dist * 1.1f);
                alpha = Mathf.SmoothStep(0f, 1f, alpha);
                pixels[y * 64 + x] = new Color(1f, 1f, 1f, alpha);
            }
        }
        dotTex.SetPixels(pixels);
        dotTex.Apply();
        dotSprite = Sprite.Create(dotTex, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f), 64f);
    }

    private void CreateCellSprites()
    {
        // Create detailed cell-like sprites for player and enemy
        cellSprites["player"] = CreateCellSprite(VisualTokens.PlayerMembrane, VisualTokens.PlayerCytoplasm);
        cellSprites["enemy"] = CreateCellSprite(VisualTokens.EnemyMembrane, VisualTokens.EnemyCytoplasm);
    }

    private Sprite CreateCellSprite(Color membraneColor, Color cytoplasmColor)
    {
        int size = 96;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        Color[] pixels = new Color[size * size];
        float center = (size - 1) * 0.5f;
        float outer = size * 0.37f;
        float halo = size * 0.49f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                if (dist > halo)
                {
                    pixels[y * size + x] = Color.clear;
                    continue;
                }

                if (dist > outer)
                {
                    float t = (halo - dist) / (halo - outer);
                    Color glowColor = membraneColor;
                    glowColor.a = 0f;
                    pixels[y * size + x] = glowColor;
                    continue;
                }

                float edge = dist / outer;
                float light = Mathf.Clamp01(0.5f + (-dx * 0.55f + dy * 0.83f) / (outer * 1.6f));
                Color c = Color.Lerp(cytoplasmColor * 0.55f, Color.Lerp(cytoplasmColor, Color.white, 0.20f), light);
                c = Color.Lerp(c, membraneColor * 0.80f, Mathf.SmoothStep(0.78f, 0.96f, edge));

                float innerRing = Mathf.SmoothStep(0.58f, 0.74f, edge) * (1f - Mathf.SmoothStep(0.74f, 0.86f, edge));
                c = Color.Lerp(c, Color.Lerp(membraneColor, Color.white, 0.35f), innerRing * 0.25f);

                float nucleus = 1f - Mathf.SmoothStep(0f, 0.34f, edge);
                c = Color.Lerp(c, cytoplasmColor * 0.45f, nucleus * 0.55f);

                float hx = dx + outer * 0.35f;
                float hy = dy - outer * 0.35f;
                float spec = Mathf.Clamp01(1f - Mathf.Sqrt(hx * hx + hy * hy) / (outer * 0.28f));
                c = Color.Lerp(c, Color.white, spec * 0.22f);

                float noise = Mathf.PerlinNoise(x * 0.18f, y * 0.18f);
                c *= 0.92f + noise * 0.16f;
                c.a = 1f;
                pixels[y * size + x] = c;
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private void CreateFoodSprites()
    {
        foodSprites = new Sprite[3];
        foodColors = new Color[3];

        Color[] membranes = { VisualTokens.FoodGreen, VisualTokens.FoodMint, VisualTokens.FoodLime };

        for (int i = 0; i < foodSprites.Length; i++)
        {
            foodSprites[i] = CreateFoodCellSprite(membranes[i], Color.Lerp(membranes[i], Color.white, 0.60f));
            foodColors[i] = Color.white;
        }
    }

    private Sprite CreateFoodCellSprite(Color membraneColor, Color innerColor)
    {
        int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        Color[] pixels = new Color[size * size];
        float center = (size - 1) * 0.5f;
        float outer = size * 0.30f;
        float halo = size * 0.49f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                if (dist > halo)
                {
                    pixels[y * size + x] = Color.clear;
                    continue;
                }

                if (dist > outer)
                {
                    float t = (halo - dist) / (halo - outer);
                    Color glow = membraneColor;
                    glow.a = 0f;
                    pixels[y * size + x] = glow;
                    continue;
                }

                float edge = dist / outer;
                Color c = Color.Lerp(innerColor, membraneColor, Mathf.SmoothStep(0.55f, 1f, edge));
                float core = 1f - Mathf.SmoothStep(0f, 0.55f, edge);
                c = Color.Lerp(c, Color.white, core * 0.45f);

                float vertical = Mathf.Clamp01(1f - Mathf.Abs(dx) / (outer * 0.10f)) *
                    Mathf.Clamp01(1f - Mathf.Abs(dy) / (outer * 0.70f));
                float horizontal = Mathf.Clamp01(1f - Mathf.Abs(dy) / (outer * 0.10f)) *
                    Mathf.Clamp01(1f - Mathf.Abs(dx) / (outer * 0.70f));
                c = Color.Lerp(c, Color.white, Mathf.Max(vertical, horizontal) * 0.35f);
                c.a = 1f;
                pixels[y * size + x] = c;
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), size);
    }

    private void CreateBackground()
    {
        int size = 1024;
        backgroundTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        backgroundTexture.filterMode = FilterMode.Bilinear;
        backgroundTexture.wrapMode = TextureWrapMode.Clamp;
        Color[] pixels = new Color[size * size];

        Color deep = VisualTokens.FieldDeep;
        Color lit = VisualTokens.FieldLit;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float cloud = Mathf.PerlinNoise(x * 0.004f, y * 0.004f) * 0.65f +
                    Mathf.PerlinNoise(x * 0.014f + 40f, y * 0.014f + 40f) * 0.35f;
                Color c = Color.Lerp(deep, lit, cloud);

                float gx = Mathf.Abs(Mathf.Repeat(x / 64f, 1f) - 0.5f) * 2f;
                float gy = Mathf.Abs(Mathf.Repeat(y / 64f, 1f) - 0.5f) * 2f;
                float grid = Mathf.SmoothStep(0.965f, 1f, Mathf.Max(gx, gy)) * 0.045f;
                c += new Color(grid * 0.5f, grid * 0.9f, grid * 0.8f, 0f);

                float speck = Mathf.PerlinNoise(x * 0.09f + 700f, y * 0.09f + 700f);
                if (speck > 0.94f)
                {
                    float a = (speck - 0.94f) * 0.45f;
                    c += new Color(a * 0.35f, a * 0.55f, a * 0.50f, 0f);
                }

                float u = x / (float)(size - 1);
                float v = y / (float)(size - 1);
                float vignette = Mathf.SmoothStep(0.28f, 0.72f,
                    Mathf.Sqrt((u - 0.5f) * (u - 0.5f) + (v - 0.5f) * (v - 0.5f)));
                c *= 1f - vignette * 0.22f;

                pixels[y * size + x] = c;
            }
        }
        backgroundTexture.SetPixels(pixels);
        backgroundTexture.Apply();
        float pixelsPerUnit = size / Mathf.Max(worldRect.width, worldRect.height);
        backgroundSprite = Sprite.Create(backgroundTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), pixelsPerUnit);

        GameObject bgGo = new GameObject("Background");
        bgGo.transform.SetParent(transform, false);
        bgGo.transform.position = new Vector3(0, 0, 10f);
        SpriteRenderer bgRenderer = bgGo.AddComponent<SpriteRenderer>();
        bgRenderer.sprite = backgroundSprite;
        bgRenderer.sortingOrder = -100;

        CreateBorderLines(bgGo.transform);
    }

    private void CreateBorderLines(Transform parent)
    {
        Texture2D lineTex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
        Color[] pixels = new Color[16];
        for (int i = 0; i < pixels.Length; i++) pixels[i] = Color.white;
        lineTex.SetPixels(pixels);
        lineTex.Apply();
        Sprite line = Sprite.Create(lineTex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 4f);

        float cx = worldRect.center.x;
        float cy = worldRect.center.y;
        float w = worldRect.width;
        float h = worldRect.height;
        Color glow = new Color(VisualTokens.Accent.r, VisualTokens.Accent.g, VisualTokens.Accent.b, 0.12f);
        Color core = new Color(VisualTokens.Accent.r, VisualTokens.Accent.g, VisualTokens.Accent.b, 0.42f);

        AddBorderLine(parent, line, new Vector2(cx, worldRect.yMin), new Vector2(w, 0.14f), glow, -60);
        AddBorderLine(parent, line, new Vector2(cx, worldRect.yMax), new Vector2(w, 0.14f), glow, -60);
        AddBorderLine(parent, line, new Vector2(worldRect.xMin, cy), new Vector2(0.14f, h), glow, -60);
        AddBorderLine(parent, line, new Vector2(worldRect.xMax, cy), new Vector2(0.14f, h), glow, -60);

        AddBorderLine(parent, line, new Vector2(cx, worldRect.yMin), new Vector2(w, 0.028f), core, -55);
        AddBorderLine(parent, line, new Vector2(cx, worldRect.yMax), new Vector2(w, 0.028f), core, -55);
        AddBorderLine(parent, line, new Vector2(worldRect.xMin, cy), new Vector2(0.028f, h), core, -55);
        AddBorderLine(parent, line, new Vector2(worldRect.xMax, cy), new Vector2(0.028f, h), core, -55);
    }

    private void AddBorderLine(Transform parent, Sprite sprite, Vector2 pos, Vector2 size, Color color, int order)
    {
        GameObject go = new GameObject("Border");
        go.transform.SetParent(parent, false);
        go.transform.position = new Vector3(pos.x, pos.y, 9f);
        go.transform.localScale = new Vector3(size.x, size.y, 1f);
        SpriteRenderer renderer = go.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.color = color;
        renderer.sortingOrder = order;
    }

    private void CreateRoots()
    {
        GameObject cellsGo = new GameObject("CellsRoot");
        cellsGo.transform.SetParent(transform, false);
        cellsRoot = cellsGo.transform;

        GameObject foodsGo = new GameObject("FoodsRoot");
        foodsGo.transform.SetParent(transform, false);
        foodsRoot = foodsGo.transform;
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
        ClearPhysicsBodies();
        if (dotTex != null) Destroy(dotTex);
        if (backgroundTexture != null) Destroy(backgroundTexture);
        GameLogger.Shutdown();
    }

    private void OnDrawGizmos()
    {
        bool showWorldBounds = startScreen == null || startScreen.showWorldBounds;
        bool showFoodSpawnBounds = startScreen == null || startScreen.showFoodSpawnBounds;
        bool showDetectionRanges = startScreen == null || startScreen.showDetectionRanges;
        Rect bounds = foodSystem != null ? foodSystem.GetWorldBounds() : worldRect;

        if (showWorldBounds)
        {
            // Effective movement boundary: physics wall inner faces stop body centers here.
            float m = WorldBoundaryMargin;
            Gizmos.color = new Color(0.2f, 0.9f, 0.9f, 0.45f);
            Gizmos.DrawWireCube(new Vector3(bounds.center.x, bounds.center.y, 0f),
                new Vector3(bounds.width - m * 2f, bounds.height - m * 2f, 1f));

            // Hard world edge; food and cells are contained by colliders.
            Gizmos.color = new Color(0.2f, 0.7f, 0.9f, 0.2f);
            Gizmos.DrawWireCube(new Vector3(bounds.center.x, bounds.center.y, 0f),
                new Vector3(bounds.width, bounds.height, 1f));
        }

        if (showFoodSpawnBounds)
        {
            // Food spawns inside the reachable inset; collision walls keep it there.
            Gizmos.color = new Color(1f, 0.8f, 0.2f, 0.35f);
            Gizmos.DrawWireCube(new Vector3(bounds.center.x, bounds.center.y, 0f),
                new Vector3(bounds.width - WorldBoundaryMargin * 2f, bounds.height - WorldBoundaryMargin * 2f, 1f));
        }

        if (showDetectionRanges || inspectedBacterium != null)
        {
            Gizmos.color = new Color(0.8f, 0.5f, 0.2f, 0.4f);
            if (showDetectionRanges)
            {
                foreach (var cell in bacteria)
                {
                    DrawDetectionRadius(cell);
                }
            }
            if (inspectedBacterium != null)
            {
                DrawDetectionRadius(inspectedBacterium);
            }
        }
    }

    private void DrawDetectionRadius(Bacterium cell)
    {
        if (cell == null || cell.detectionRadius <= 0f) return;
        Gizmos.DrawWireSphere(new Vector3(cell.pos.x, cell.pos.y, 0f), cell.detectionRadius);
    }
}