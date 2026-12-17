using System.Collections.Generic;
using UnityEngine;

public class BacteriaSim : MonoBehaviour
{
    private readonly List<Bacterium> bacteria = new List<Bacterium>();
    private readonly List<Food> foods = new List<Food>();
    private readonly Rect worldRect = new Rect(-25f, -25f, 50f, 50f);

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
    private float playerFoodSearchRadius = 3f;
    private const float playerAttack = 5f;
    private const float playerDefense = 5f;

    // Enemy species stats
    private float enemySpeed = 2f;
    private float enemyEnergyCapacity = 100f;
    private float enemyFoodSearchRadius = 3f;
    private const float enemyAttack = 5f;
    private const float enemyDefense = 5f;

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
    private Vector2 inspectPanelPos = new Vector2(10, 10); // bottom-left
    private const float inspectPanelWidth = 458f;  // 2x * 0.8
    private const float inspectPanelHeight = 368f; // 2x * 0.8
    private GUIStyle inspectPanelStyle;
    private GUIStyle inspectLabelStyle;
    private GUIStyle inspectTitleStyle;
    private GUIStyle inspectButtonStyle;
    private GUIStyle restartButtonStyle;
    private bool stylesInitialized = false;

    // Restart
    private bool restartRequested = false;

    private void Awake()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        balanceConfig = Resources.Load<BalanceConfig>("Simulation/BalanceConfig");
        if (balanceConfig == null)
        {
            balanceConfig = ScriptableObject.CreateInstance<BalanceConfig>();
            Debug.LogWarning("BalanceConfig asset missing; using its default values.");
        }
        simulationRandom = new SimulationRandom(balanceConfig.randomSeed);

        // Apply balance config to local vars
        playerSpeed = balanceConfig.kSpeed > 0 ? 2f : 2f;
        playerEnergyCapacity = 100f * balanceConfig.globalEnergyCapacityMultiplier;
        playerFoodSearchRadius = 3f;
        enemySpeed = 2f;
        enemyEnergyCapacity = 100f * balanceConfig.globalEnergyCapacityMultiplier;
        enemyFoodSearchRadius = 3f;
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
        cam.backgroundColor = new Color(0.043f, 0.071f, 0.125f, 1f);

        CreateDotSprite();
        CreateFoodSprites();
        CreateCellSprites();
        CreateBackground();
        CreateRoots();

        // Find start screen
        startScreen = FindObjectOfType<StartScreen>();

        foodSystem = new BacteriaFoodSystem(foods, foodSprites, worldRect, balanceConfig, simulationRandom);
        renderSystem = new BacteriaRenderSystem(dotSprite, foodSprites, foodColors, cellSprites,
            balanceConfig, cellsRoot, foodsRoot);

        // Hide any leftover UI panels from scene
        HideLegacyUIPanels();

        // Don't auto-start - wait for start screen
        if (startScreen == null)
        {
            Debug.LogWarning("StartScreen not found, starting simulation with defaults");
            StartSimulation();
        }
    }

    private void HideLegacyUIPanels()
    {
        // Find and disable any Canvas with UI panels
        var canvases = FindObjectsOfType<Canvas>();
        foreach (var canvas in canvases)
        {
            // Hide all child panels that might be start/settings/hud panels
            foreach (Transform child in canvas.transform)
            {
                if (child.name.Contains("Panel") || child.name.Contains("panel") ||
                    child.name.Contains("Start") || child.name.Contains("start") ||
                    child.name.Contains("Settings") || child.name.Contains("settings") ||
                    child.name.Contains("HUD") || child.name.Contains("hud") ||
                    child.name.Contains("Inspect") || child.name.Contains("inspect") ||
                    child.name.Contains("Economy") || child.name.Contains("economy"))
                {
                    child.gameObject.SetActive(false);
                }
            }
        }
    }

    private void ApplyStartScreenSettings()
    {
        if (startScreen == null) return;

        // Apply custom food spawn rate and energy to food system
        foodSystem.SetCustomSpawnRate(startScreen.FoodSpawnRate);
        foodSystem.SetCustomFoodEnergy(startScreen.FoodEnergy);
    }

    private void StartSimulation()
    {
        bacteria.Clear();
        foods.Clear();
        totalTime = 0f;
        enemySpawnAccumulator = 0f;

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
            return;
        }

        if (!simulationStarted && startScreen != null)
        {
            // Start screen just completed - apply settings and start
            ApplyStartScreenSettings();
            StartSimulation();
            simulationStarted = true;
        }
        else if (!simulationStarted && startScreen == null)
        {
            // No start screen - start with defaults
            StartSimulation();
            simulationStarted = true;
        }

        cameraController.UpdateNavigation(false);

        // Handle inspect panel clicks
        HandleInspectInput();

        float dt = Mathf.Min(Time.deltaTime, 0.05f) * simulationTimeScale;
        totalTime += dt;
        foodSystem.Update(dt);
        UpdateBacteria(dt);
        renderSystem.Sync(bacteria, foods, totalTime);
    }

    private void RequestRestart()
    {
        restartRequested = true;
    }

    private void PerformRestart()
    {
        // Reset simulation state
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
        if (Input.GetMouseButtonDown(0))
        {
            // Check if click is on inspect panel itself - if so, don't change selection
            // Panel is at bottom-left in screen coords: inspectPanelPos = (10, 10) from bottom-left
            Rect panelRect = new Rect(inspectPanelPos.x, inspectPanelPos.y, inspectPanelWidth, inspectPanelHeight);
            if (panelRect.Contains(Input.mousePosition))
                return;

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

    private void OnGUI()
    {
        InitStyles();

        // Restart button (top-right, always visible during gameplay)
        if (simulationStarted && startScreen != null)
        {
            float btnW = 160f;
            float btnH = 40f;
            float margin = 20f;
            Rect restartRect = new Rect(Screen.width - btnW - margin, margin, btnW, btnH);
            if (GUI.Button(restartRect, "ЗАНОВО", restartButtonStyle))
            {
                RequestRestart();
            }
        }

        if (inspectType == InspectType.None) return;

        Rect panelRect = new Rect(inspectPanelPos.x, Screen.height - inspectPanelPos.y - inspectPanelHeight, inspectPanelWidth, inspectPanelHeight);
        GUI.Box(panelRect, "", inspectPanelStyle);

        float y = panelRect.y + 13f;    // 2x * 0.8
        float x = panelRect.x + 16f;    // 2x * 0.8
        float lineHeight = 35f;         // 2x * 0.8
        float labelWidth = inspectPanelWidth - 32f; // 2x * 0.8 margin

        if (inspectType == InspectType.Food && inspectedFood != null)
        {
            // Title
            GUI.Label(new Rect(x, y, labelWidth, lineHeight), "ЕДА", inspectTitleStyle);
            y += lineHeight + 3f;       // 2x * 0.8 spacing

            // Energy (same as what it gives since multiplier = 1)
            GUI.Label(new Rect(x, y, labelWidth, lineHeight), $"Энергия: {inspectedFood.amount:F1}", inspectLabelStyle);
            y += lineHeight;

            // Radius
            GUI.Label(new Rect(x, y, labelWidth, lineHeight), $"Радиус: {inspectedFood.radius:F2}", inspectLabelStyle);
        }
        else if (inspectType == InspectType.Bacterium && inspectedBacterium != null)
        {
            // Title with team color
            string teamName = inspectedBacterium.isEnemy ? "ВРАГ" : "ИГРОК";
            GUI.Label(new Rect(x, y, labelWidth, lineHeight), $"БАКТЕРИЯ ({teamName})", inspectTitleStyle);
            y += lineHeight + 3f;

            // Base speed (not current velocity)
            GUI.Label(new Rect(x, y, labelWidth, lineHeight), $"Скорость: {inspectedBacterium.speed:F1}", inspectLabelStyle);
            y += lineHeight;

            // Division chance - exponential growth from 1% to 7% per second
            float energyFraction = inspectedBacterium.energyCapacity > 0 ? inspectedBacterium.energy / inspectedBacterium.energyCapacity : 0f;
            float divisionChancePercent = minDivisionChance * Mathf.Pow(maxDivisionChance / minDivisionChance, energyFraction) * 100f;
            GUI.Label(new Rect(x, y, labelWidth, lineHeight), $"Шанс деления: {divisionChancePercent:F1}%/сек", inspectLabelStyle);
            y += lineHeight;

            // Current energy
            GUI.Label(new Rect(x, y, labelWidth, lineHeight), $"Энергия: {inspectedBacterium.energy:F1} / {inspectedBacterium.energyCapacity:F1}", inspectLabelStyle);
            y += lineHeight;

            // Search radius
            GUI.Label(new Rect(x, y, labelWidth, lineHeight), $"Радиус поиска: {inspectedBacterium.foodSearchRadius:F1}", inspectLabelStyle);
            y += lineHeight;

            // Energy cost/sec
            float energyCost = CalculateEnergyMaintenanceCost(inspectedBacterium);
            GUI.Label(new Rect(x, y, labelWidth, lineHeight), $"Расход/сек: {energyCost:F2}", inspectLabelStyle);
            y += lineHeight;

            // Food drop on death (memorized division energy)
            float deathFoodEnergy = inspectedBacterium.divisionMemoryEnergy;
            GUI.Label(new Rect(x, y, labelWidth, lineHeight), $"При смерти: {deathFoodEnergy:F1} энергии еды", inspectLabelStyle);
            y += lineHeight + 6f;

            // Force division button
            if (GUI.Button(new Rect(x, y, labelWidth, lineHeight + 6f), "ДЕЛИТЬСЯ СЕЙЧАС", inspectButtonStyle))
            {
                StartDivisionAnimation(inspectedBacterium);
            }
            y += lineHeight + 10f;

            // Kill button
            if (GUI.Button(new Rect(x, y, labelWidth, lineHeight + 6f), "УБИТЬ", inspectButtonStyle))
            {
                StartDeathAnimation(inspectedBacterium);
            }
        }
    }

    private void InitStyles()
    {
        if (stylesInitialized) return;

        inspectPanelStyle = new GUIStyle(GUI.skin.box);
        inspectPanelStyle.normal.background = MakeTex(2, 2, new Color(0.05f, 0.08f, 0.12f, 0.95f));
        inspectPanelStyle.border = new RectOffset(6, 6, 6, 6); // 2x * 0.8

        inspectTitleStyle = new GUIStyle(GUI.skin.label);
        inspectTitleStyle.fontSize = 22; // 28 * 0.8
        inspectTitleStyle.fontStyle = FontStyle.Bold;
        inspectTitleStyle.normal.textColor = new Color(0.9f, 0.9f, 1f, 1f);

        inspectLabelStyle = new GUIStyle(GUI.skin.label);
        inspectLabelStyle.fontSize = 19; // 24 * 0.8
        inspectLabelStyle.normal.textColor = new Color(0.8f, 0.85f, 0.9f, 1f);

        inspectButtonStyle = new GUIStyle(GUI.skin.button);
        inspectButtonStyle.fontSize = 19; // 24 * 0.8
        inspectButtonStyle.fontStyle = FontStyle.Bold;
        inspectButtonStyle.normal.textColor = Color.white;
        inspectButtonStyle.hover.textColor = Color.yellow;
        inspectButtonStyle.active.textColor = Color.cyan;
        inspectButtonStyle.normal.background = MakeTex(2, 2, new Color(0.2f, 0.3f, 0.5f, 1f));
        inspectButtonStyle.hover.background = MakeTex(2, 2, new Color(0.3f, 0.4f, 0.6f, 1f));
        inspectButtonStyle.active.background = MakeTex(2, 2, new Color(0.4f, 0.5f, 0.7f, 1f));
        inspectButtonStyle.border = new RectOffset(6, 6, 6, 6); // 2x * 0.8
        inspectButtonStyle.padding = new RectOffset(13, 13, 6, 6); // 2x * 0.8

        // Restart button style
        restartButtonStyle = new GUIStyle(GUI.skin.button);
        restartButtonStyle.fontSize = 18;
        restartButtonStyle.fontStyle = FontStyle.Bold;
        restartButtonStyle.normal.textColor = new Color(0.9f, 0.9f, 1f, 1f);
        restartButtonStyle.hover.textColor = Color.yellow;
        restartButtonStyle.active.textColor = Color.cyan;
        restartButtonStyle.normal.background = MakeTex(2, 2, new Color(0.5f, 0.2f, 0.2f, 1f));
        restartButtonStyle.hover.background = MakeTex(2, 2, new Color(0.7f, 0.3f, 0.3f, 1f));
        restartButtonStyle.active.background = MakeTex(2, 2, new Color(0.8f, 0.4f, 0.4f, 1f));
        restartButtonStyle.border = new RectOffset(6, 6, 6, 6);
        restartButtonStyle.padding = new RectOffset(10, 10, 5, 5);

        stylesInitialized = true;
    }

    private Texture2D MakeTex(int width, int height, Color col)
    {
        Color[] pix = new Color[width * height];
        for (int i = 0; i < pix.Length; i++) pix[i] = col;
        Texture2D result = new Texture2D(width, height);
        result.SetPixels(pix);
        result.Apply();
        return result;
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
            cell.age += deltaTime;

            // Skip simulation updates for animating cells
            if (cell.animState != Bacterium.AnimState.None)
            {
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

            // Energy maintenance cost per second
            float energyCost = CalculateEnergyMaintenanceCost(cell);
            cell.energy -= energyCost * deltaTime;

            // Update movement
            UpdateMovement(cell, deltaTime);

            // Check food contact and eat
            EatFoodOnContact(cell, deltaTime);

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
                float divisionChance = minDivisionChance * Mathf.Pow(maxDivisionChance / minDivisionChance, energyFraction);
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

        // Find nearest food within search radius
        int foodIndex = FindNearestFoodIndex(cell.pos, cell.foodSearchRadius);
        if (foodIndex >= 0)
        {
            Food food = foods[foodIndex];
            Vector2 toFood = food.pos - cell.pos;
            if (toFood.sqrMagnitude > 0.0001f)
            {
                desiredDir = toFood.normalized;
            }
        }
        else
        {
            // Wander behavior
            cell.wanderTimer -= deltaTime;
            if (cell.wanderTimer <= 0f)
            {
                cell.wanderAngle += simulationRandom.Range(-1f, 1f);
                cell.wanderTimer = simulationRandom.Range(0.5f, 2f);
            }
            desiredDir = new Vector2(Mathf.Cos(cell.wanderAngle), Mathf.Sin(cell.wanderAngle));
        }

        // Speed multiplier for post-division ramp-up (0% to 100% over 2 seconds)
        float speedMultiplier = 1f;
        if (cell.divisionSpeedRampTimer > 0f)
        {
            float progress = 1f - cell.divisionSpeedRampTimer / divisionSpeedRampDuration;
            speedMultiplier = progress; // 0 at start, 1 at end
        }

        // Acceleration-based movement
        if (desiredDir.sqrMagnitude > 0.0001f)
        {
            float effectiveSpeed = cell.speed * speedMultiplier;
            Vector2 targetVel = desiredDir * effectiveSpeed;
            Vector2 accel = (targetVel - cell.vel) * cell.acceleration * deltaTime;
            cell.vel += accel;

            // Clamp to max speed
            if (cell.vel.sqrMagnitude > effectiveSpeed * effectiveSpeed)
            {
                cell.vel = cell.vel.normalized * effectiveSpeed;
            }
        }
        else
        {
            // Decelerate
            cell.vel *= Mathf.Exp(-5f * deltaTime);
        }

        // Update position
        cell.pos += cell.vel * deltaTime;

        // Clamp to world bounds
        ClampCellToWorld(cell);
    }

    private void EatFoodOnContact(Bacterium cell, float deltaTime)
    {
        float cellRadius = 0.3f; // Fixed cell radius for collision
        float eatRadius = cellRadius + balanceConfig.foodRadius;

        for (int i = foods.Count - 1; i >= 0; i--)
        {
            Food food = foods[i];
            if (food.eaterId != 0) continue; // Already being eaten

            Vector2 toFood = food.pos - cell.pos;
            if (toFood.sqrMagnitude <= eatRadius * eatRadius)
            {
                // Consume food instantly
                float energyGained = food.amount * balanceConfig.foodEnergyGainMultiplier;
                cell.energy += energyGained;
                cell.energy = Mathf.Min(cell.energy, cell.energyCapacity);

                // Visual feedback
                cell.eatingPulse = 1f; // for visual effect

                // Remove food
                foods.RemoveAt(i);
            }
        }
    }

    private float CalculateEnergyMaintenanceCost(Bacterium cell)
    {
        return balanceConfig.baseMaintenanceCost +
            balanceConfig.kSpeed * cell.speed +
            balanceConfig.kSearch * cell.foodSearchRadius +
            balanceConfig.kAttack * cell.attack +
            balanceConfig.kDefense * cell.defense;
    }

    private int FindNearestFoodIndex(Vector2 position, float maxRadius)
    {
        int best = -1;
        float bestDistSq = maxRadius * maxRadius;

        for (int i = 0; i < foods.Count; i++)
        {
            Food food = foods[i];
            if (food.eaterId != 0) continue; // Already being eaten

            float distSq = (food.pos - position).sqrMagnitude;
            if (distSq < bestDistSq)
            {
                bestDistSq = distSq;
                best = i;
            }
        }
        return best;
    }

    private void ClampCellToWorld(Bacterium cell)
    {
        Rect bounds = foodSystem.GetWorldBounds();
        float margin = 0.5f;

        if (cell.pos.x < bounds.xMin + margin) { cell.pos.x = bounds.xMin + margin; cell.vel.x = Mathf.Abs(cell.vel.x); }
        if (cell.pos.x > bounds.xMax - margin) { cell.pos.x = bounds.xMax - margin; cell.vel.x = -Mathf.Abs(cell.vel.x); }
        if (cell.pos.y < bounds.yMin + margin) { cell.pos.y = bounds.yMin + margin; cell.vel.y = Mathf.Abs(cell.vel.y); }
        if (cell.pos.y > bounds.yMax - margin) { cell.pos.y = bounds.yMax - margin; cell.vel.y = -Mathf.Abs(cell.vel.y); }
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
            foodSearchRadius = parent.foodSearchRadius,
            attack = parent.attack,
            defense = parent.defense,
            age = 0f,
            baseColor = parent.baseColor,
            speciesId = parent.speciesId,
            isEnemy = parent.isEnemy,
            teamId = parent.teamId,
            wanderAngle = simulationRandom.Range(0f, 360f) * Mathf.Deg2Rad,
            wanderTimer = simulationRandom.Range(0.5f, 2f),
            acceleration = 50f,
            divisionMemoryEnergy = divisionMemoryEnergy
        };

        // Parent becomes one daughter: new energy + memorized division energy
        parent.energy = daughterEnergy;
        parent.divisionMemoryEnergy = divisionMemoryEnergy;
        parent.age = 0f; // Reset age on division

        bacteria.Add(child);
    }

    private void StartDivisionAnimation(Bacterium parent)
    {
        // Pick random direction for the two cells to fly apart
        float angle = simulationRandom.Range(0f, 360f) * Mathf.Deg2Rad;
        parent.animDirection = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        parent.animState = Bacterium.AnimState.Dividing;
        parent.animTimer = 0f;
        parent.animScale = 1f;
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
            foodSearchRadius = parent.foodSearchRadius,
            attack = parent.attack,
            defense = parent.defense,
            age = 0f,
            baseColor = parent.baseColor,
            speciesId = parent.speciesId,
            isEnemy = parent.isEnemy,
            teamId = parent.teamId,
            wanderAngle = simulationRandom.Range(0f, 360f) * Mathf.Deg2Rad,
            wanderTimer = simulationRandom.Range(0.5f, 2f),
            acceleration = 50f,
            divisionMemoryEnergy = divisionMemoryEnergy,
            divisionSpeedRampTimer = divisionSpeedRampDuration, // Start at max, counts down to 0
            animState = Bacterium.AnimState.None,
            animTimer = 0f,
            animScale = 1f
        };

        // Parent becomes one daughter: flies in opposite direction
        parent.pos = parent.pos - childOffset;
        parent.vel = -parent.animDirection * parent.speed * 0.1f;
        parent.energy = daughterEnergy;
        parent.divisionMemoryEnergy = divisionMemoryEnergy;
        parent.age = 0f; // Reset age on division
        parent.animState = Bacterium.AnimState.None;
        parent.animTimer = 0f;
        parent.animScale = 1f;
        parent.divisionSpeedRampTimer = divisionSpeedRampDuration; // Start at max, counts down to 0

        bacteria.Add(child);
    }

    private void StartDeathAnimation(Bacterium cell)
    {
        cell.animState = Bacterium.AnimState.Dying;
        cell.animTimer = 0f;
        cell.animScale = 1f;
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
    }

    Bacterium CreateBacterium(Vector2 position, int teamId, bool isEnemy)
    {
        float energyCapacity = isEnemy ? enemyEnergyCapacity : playerEnergyCapacity;
        float speed = isEnemy ? enemySpeed : playerSpeed;
        float foodSearchRadius = isEnemy ? enemyFoodSearchRadius : playerFoodSearchRadius;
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
            foodSearchRadius = foodSearchRadius,
            attack = attack,
            defense = defense,
            age = 0f,
            baseColor = teamColor,
            speciesId = isEnemy ? "enemy" : "player",
            isEnemy = isEnemy,
            teamId = teamId,
            wanderAngle = simulationRandom.Range(0f, 360f) * Mathf.Deg2Rad,
            wanderTimer = simulationRandom.Range(0.5f, 2f),
            acceleration = 50f,
            divisionMemoryEnergy = 0f
        };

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
        cellSprites["player"] = CreateCellSprite(new Color(0.24f, 0.58f, 1f, 1f), new Color(0.4f, 0.7f, 1f, 1f));
        cellSprites["enemy"] = CreateCellSprite(new Color(1f, 0.26f, 0.22f, 1f), new Color(1f, 0.5f, 0.4f, 1f));
    }

    private Sprite CreateCellSprite(Color membraneColor, Color cytoplasmColor)
    {
        int size = 64;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        Color[] pixels = new Color[size * size];
        float center = size * 0.5f - 0.5f;
        float outerRadius = size * 0.45f;
        float innerRadius = outerRadius * 0.75f;
        float nucleusRadius = outerRadius * 0.35f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                if (dist > outerRadius)
                {
                    pixels[y * size + x] = new Color(0, 0, 0, 0);
                    continue;
                }

                // Membrane (outer ring)
                float membraneThickness = outerRadius * 0.12f;
                float membraneAlpha = 0f;
                if (dist > outerRadius - membraneThickness)
                {
                    float t = (dist - (outerRadius - membraneThickness)) / membraneThickness;
                    membraneAlpha = Mathf.SmoothStep(1f, 0f, t) * 0.9f;
                }

                // Cytoplasm (inner area)
                float cytoAlpha = 0f;
                if (dist <= outerRadius - membraneThickness)
                {
                    cytoAlpha = Mathf.Lerp(0.6f, 0.9f, 1f - dist / (outerRadius - membraneThickness));
                }

                // Nucleus (center)
                float nucleusAlpha = 0f;
                if (dist < nucleusRadius)
                {
                    nucleusAlpha = Mathf.SmoothStep(0.8f, 0.3f, dist / nucleusRadius);
                }

                // Combine layers
                Color c = Color.clear;
                if (dist > outerRadius - membraneThickness)
                {
                    c = Color.Lerp(cytoplasmColor, membraneColor, membraneAlpha);
                    c.a = Mathf.Max(cytoAlpha, membraneAlpha);
                }
                else if (dist < nucleusRadius)
                {
                    // Nucleus - slightly darker version of cytoplasm
                    Color nucleusColor = cytoplasmColor * 0.7f;
                    c = Color.Lerp(cytoplasmColor, nucleusColor, nucleusAlpha);
                    c.a = cytoAlpha;
                }
                else
                {
                    c = cytoplasmColor;
                    c.a = cytoAlpha;
                }

                // Add some organelle noise
                float noise = Mathf.PerlinNoise(x * 0.15f, y * 0.15f);
                c.r = Mathf.Lerp(c.r, c.r * 0.9f, noise * 0.1f);
                c.g = Mathf.Lerp(c.g, c.g * 0.9f, noise * 0.1f);
                c.b = Mathf.Lerp(c.b, c.b * 0.9f, noise * 0.1f);

                pixels[y * size + x] = c;
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 64f);
    }

    private void CreateFoodSprites()
    {
        foodSprites = new Sprite[1];
        foodColors = new Color[1];

        // All food - green nutrient cells
        foodSprites[0] = CreateFoodCellSprite(new Color(0.3f, 0.9f, 0.4f, 1f), new Color(0.5f, 1f, 0.6f, 1f));
        foodColors[0] = new Color(0.3f, 0.9f, 0.4f, 1f);
    }

    private Sprite CreateFoodCellSprite(Color membraneColor, Color innerColor)
    {
        int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        Color[] pixels = new Color[size * size];
        float center = size * 0.5f - 0.5f;
        float outerRadius = size * 0.42f;
        float innerRadius = outerRadius * 0.6f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = x - center;
                float dy = y - center;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);

                if (dist > outerRadius)
                {
                    pixels[y * size + x] = new Color(0, 0, 0, 0);
                    continue;
                }

                // Membrane
                float membraneThickness = outerRadius * 0.18f;
                float membraneAlpha = 0f;
                if (dist > outerRadius - membraneThickness)
                {
                    float t = (dist - (outerRadius - membraneThickness)) / membraneThickness;
                    membraneAlpha = Mathf.SmoothStep(1f, 0f, t) * 0.95f;
                }

                // Inner content
                float innerAlpha = 0f;
                if (dist <= outerRadius - membraneThickness)
                {
                    innerAlpha = Mathf.Lerp(0.7f, 0.95f, 1f - dist / (outerRadius - membraneThickness));
                }

                Color c;
                if (dist > outerRadius - membraneThickness)
                {
                    c = Color.Lerp(innerColor, membraneColor, membraneAlpha);
                    c.a = Mathf.Max(innerAlpha, membraneAlpha);
                }
                else if (dist < innerRadius)
                {
                    // Core
                    Color coreColor = innerColor * 1.2f;
                    c = Color.Lerp(innerColor, coreColor, 1f - dist / innerRadius);
                    c.a = innerAlpha;
                }
                else
                {
                    c = innerColor;
                    c.a = innerAlpha;
                }

                pixels[y * size + x] = c;
            }
        }
        tex.SetPixels(pixels);
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32f);
    }

    private void CreateBackground()
    {
        // Create a bacterial environment background
        int size = 512;
        backgroundTexture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        backgroundTexture.filterMode = FilterMode.Bilinear;
        backgroundTexture.wrapMode = TextureWrapMode.Repeat;
        Color[] pixels = new Color[size * size];

        // Base color - ~55% brightness bluish/greenish microscopic environment
        Color baseColor = new Color(0.38f, 0.43f, 0.50f, 1f);

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                // Multi-layered noise for organic feel
                float noise1 = Mathf.PerlinNoise(x * 0.01f, y * 0.01f);
                float noise2 = Mathf.PerlinNoise(x * 0.03f + 100f, y * 0.03f + 100f);
                float noise3 = Mathf.PerlinNoise(x * 0.08f + 500f, y * 0.08f + 500f);

                // Combine noises for organic texture
                float combined = noise1 * 0.5f + noise2 * 0.3f + noise3 * 0.2f;

                // Add subtle grid-like structure (microscopic grid)
                float gridX = Mathf.Abs(Mathf.Repeat(x * 0.05f, 1f) - 0.5f) * 2f;
                float gridY = Mathf.Abs(Mathf.Repeat(y * 0.05f, 1f) - 0.5f) * 2f;
                float grid = Mathf.Max(gridX, gridY);
                float gridPattern = Mathf.SmoothStep(0f, 1f, grid - 0.95f) * 0.02f;

                // Add some "floating particles" in the medium
                float particles = 0f;
                float p1 = Mathf.PerlinNoise(x * 0.1f + 1000f, y * 0.1f + 1000f);
                float p2 = Mathf.PerlinNoise(x * 0.15f + 2000f, y * 0.15f + 2000f);
                if (p1 > 0.97f) particles += (p1 - 0.97f) * 0.1f;
                if (p2 > 0.98f) particles += (p2 - 0.98f) * 0.08f;

                Color c = baseColor;
                // Subtle color variation
                c.r += combined * 0.015f;
                c.g += combined * 0.02f;
                c.b += combined * 0.025f;
                // Grid lines
                c.r += gridPattern;
                c.g += gridPattern * 0.5f;
                c.b += gridPattern * 0.3f;
                // Particles
                c.r += particles;
                c.g += particles * 0.8f;
                c.b += particles * 0.6f;

                pixels[y * size + x] = c;
            }
        }
        backgroundTexture.SetPixels(pixels);
        backgroundTexture.Apply();
        backgroundSprite = Sprite.Create(backgroundTexture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);

        // Create background GameObject
        GameObject bgGo = new GameObject("Background");
        bgGo.transform.SetParent(transform, false);
        bgGo.transform.position = new Vector3(0, 0, 10f); // Behind everything
        SpriteRenderer bgRenderer = bgGo.AddComponent<SpriteRenderer>();
        bgRenderer.sprite = backgroundSprite;
        bgRenderer.sortingOrder = -100;
        bgRenderer.drawMode = SpriteDrawMode.Tiled;
        bgRenderer.size = new Vector2(worldRect.width, worldRect.height);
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
            new Color(0.24f, 0.58f, 1f, 1f), // Blue for player
            new Color(1f, 0.26f, 0.22f, 1f)  // Red for enemy
        };
        return teamPalette[Mathf.Clamp(teamId, 0, teamPalette.Length - 1)];
    }

    private void OnDestroy()
    {
        if (dotTex != null) Destroy(dotTex);
        if (backgroundTexture != null) Destroy(backgroundTexture);
    }
}