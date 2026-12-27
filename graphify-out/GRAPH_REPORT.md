# Graph Report - Game  (2026-12-27)

## Corpus Check
- cluster-only mode — file stats not available

## Summary
- 685 nodes · 1840 edges · 33 communities (22 shown, 11 thin omitted)
- Extraction: 90% EXTRACTED · 10% INFERRED · 0% AMBIGUOUS · INFERRED: 192 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `40638810`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- Transform
- unityengine
- SimulationWorldFactory
- Vector2
- BacteriaMovement.UpdateMovement
- SimulationRandom
- PlaybackHint
- Bacterium
- StartScreen
- CellEffects
- BacteriaSim.Awake
- BenchmarkRun
- SimulationSettings
- List
- GameLogger
- BuildScript.cs
- BacteriaFeedingSystem
- BacteriaInspectionSystem
- BacteriaPhysics
- IBacteriaPhysics
- BacteriaSim
- BenchmarkRun.Finish
- BacteriumStatus
- FrameStatistics
- SettingsStore.Load
- BenchmarkResult
- StartScreen.ResetForRestart
- BenchmarkHistory
- BacteriaEnergySystem
- Target
- AnimState

## God Nodes (most connected - your core abstractions)
1. `Bacterium` - 96 edges
2. `StartScreen` - 65 edges
3. `BacteriaSim` - 62 edges
4. `Food` - 40 edges
5. `SimulationWorldFactory` - 37 edges
6. `BenchmarkRun` - 34 edges
7. `InspectionView` - 29 edges
8. `BacteriaFoodSystem` - 28 edges
9. `SimulationRandom` - 27 edges
10. `BacteriaInspectionSystem` - 25 edges

## Surprising Connections (you probably didn't know these)
- `BenchmarkRun` --calls--> `BenchmarkResult`  [INFERRED]
  BenchmarkRun.cs → Settings/BenchmarkResult.cs
- `BenchmarkRun` --calls--> `FrameStatistics`  [INFERRED]
  BenchmarkRun.cs → Settings/FrameStatistics.cs
- `BacteriaSimulationSpeedSystem` --calls--> `BacteriaSimulationSpeedState`  [INFERRED]
  BacteriaSimulationSpeedSystem.cs → Settings/BacteriaSimulationSpeedState.cs
- `StartScreen` --references--> `SimulationSettings`  [EXTRACTED]
  StartScreen.cs → Settings/SimulationSettings.cs
- `Bacterium` --references--> `BacteriumStatus`  [EXTRACTED]
  BacteriaSim.Models.cs → Wander/BacteriumStatus.cs

## Import Cycles
- None detected.

## Communities (33 total, 11 thin omitted)

### Community 0 - "Transform"
Cohesion: 0.07
Nodes (12): BacteriaSimulationSpeedSystem, Multiplier, Paused, BenchmarkResultsView, CulturePreview, InspectionView, BacteriaSimulationSpeedState, Multiplier (+4 more)

### Community 1 - "unityengine"
Cohesion: 0.06
Nodes (15): BacteriaDebugGizmos, CombatPolicy, Fight, Flee, Situational, UpgradeType, EnergyCapacity, FoodSearch (+7 more)

### Community 2 - "SimulationWorldFactory"
Cohesion: 0.07
Nodes (16): BacteriaRenderSystem, LivingBackground, Shape, Dust, Haze, Rod, Strand, SimulationWorldFactory (+8 more)

### Community 3 - "Vector2"
Cohesion: 0.08
Nodes (9): BacteriaFoodSystem, InsetBounds, WorldBounds, SimulationMap, Bounds, PlayableBounds, Size, SpawnArea (+1 more)

### Community 4 - "BacteriaMovement.UpdateMovement"
Cohesion: 0.13
Nodes (6): BacteriaMovement, TargetEnemyCacheDuration, WanderTimerMax, WanderTimerMin, WorldBoundaryMargin, BacteriumAiTiming

### Community 5 - "SimulationRandom"
Cohesion: 0.15
Nodes (4): BacteriaCombat, BacteriaPhysicsAgent, IBacteriaCombat, SimulationRandom

### Community 7 - "Bacterium"
Cohesion: 0.19
Nodes (4): BacteriaDivision, Bacterium, VisualPosition, IBacteriaDivision

### Community 8 - "StartScreen"
Cohesion: 0.10
Nodes (19): StartScreen, BenchmarkSpeed, EnemyDivisionChance, EnemyEnergyCapacity, EnemySearchRadius, EnemySpeed, EnemyStartCount, FoodEnergy (+11 more)

### Community 9 - "CellEffects"
Cohesion: 0.16
Nodes (9): CellEffects, Effect, Kind, Bridge, Eat, Shell, Shock, Spark (+1 more)

### Community 10 - "BacteriaSim.Awake"
Cohesion: 0.12
Nodes (4): BacteriaLifecycleSystem, BacteriaCameraController, Panned, BalanceConfig

### Community 11 - "BenchmarkRun"
Cohesion: 0.11
Nodes (12): BenchmarkRun, Baseline, Births, Bodies, Done, HistoryWarning, Invalid, Physics (+4 more)

### Community 12 - "SimulationSettings"
Cohesion: 0.11
Nodes (15): SimulationSettings, EnemyDivisionChance, EnemyEnergyCapacity, EnemySearchRadius, EnemySpeed, EnemyStartCount, FoodEnergy, FoodSpawnRate (+7 more)

### Community 13 - "List"
Cohesion: 0.27
Nodes (3): Food, SpriteIndex, FoodPhysicsAgent

### Community 16 - "BuildScript.cs"
Cohesion: 0.13
Nodes (4): BuildScript, BumpVersionOnBuild, callbackOrder, BuildVersion

### Community 18 - "BacteriaInspectionSystem"
Cohesion: 0.23
Nodes (4): BacteriaInspectionSystem, CanAct, Following, InspectedBacterium

### Community 19 - "BacteriaPhysics"
Cohesion: 0.14
Nodes (10): BacteriaPhysics, BacteriaLayer, BattleDamageCooldown, BattleImpulse, BoundsLayer, BoundsWallThickness, CellRadius, DamageFlashDuration (+2 more)

### Community 20 - "IBacteriaPhysics"
Cohesion: 0.14
Nodes (10): IBacteriaPhysics, BacteriaLayer, BattleDamageCooldown, BattleImpulse, BoundsLayer, BoundsWallThickness, CellRadius, DamageFlashDuration (+2 more)

### Community 22 - "BenchmarkRun.Finish"
Cohesion: 0.22
Nodes (3): BenchmarkHistoryStore, LastSpeed, BenchmarkProfile

### Community 23 - "BacteriumStatus"
Cohesion: 0.20
Nodes (8): BacteriumStatus, Attacking, Dividing, Dying, Fleeing, Moving, BacteriumStatusLabels, BacteriumStatusResolver

### Community 24 - "FrameStatistics"
Cohesion: 0.18
Nodes (6): FrameStatistics, AverageFps, Count, MaxFps, MinFps, Seconds

### Community 31 - "Target"
Cohesion: 0.50
Nodes (4): Target, Bacterium, Food, None

### Community 32 - "AnimState"
Cohesion: 0.50
Nodes (4): AnimState, Dividing, Dying, None

## Knowledge Gaps
- **127 isolated node(s):** `Multiplier`, `Paused`, `Multiplier`, `Paused`, `TimeScale` (+122 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 170 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **11 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `BacteriaSim` connect `BacteriaSim` to `Transform`, `unityengine`, `SimulationWorldFactory`, `Vector2`, `BacteriaMovement.UpdateMovement`, `SimulationRandom`, `PlaybackHint`, `Bacterium`, `StartScreen`, `CellEffects`, `BacteriaSim.Awake`, `BenchmarkRun`, `List`, `GameLogger`, `BacteriaSim.Update`, `BacteriaFeedingSystem`, `BacteriaInspectionSystem`, `IBacteriaPhysics`, `StartScreen.RefreshCostTexts`?**
  _High betweenness centrality (0.224) - this node is a cross-community bridge._
- **Are the 2 inferred relationships involving `Bacterium` (e.g. with `BacteriaDivision.StartDivisionAnimation()` and `BacteriaSim.CreateBacterium()`) actually correct?**
  _`Bacterium` has 2 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Multiplier`, `Paused`, `Multiplier` to the rest of the system?**
  _127 weakly-connected nodes found - possible missing edges._
- **Should `Transform` be split into smaller, more focused modules?**
  _Cohesion score 0.0664843256890385 - nodes in this community are weakly interconnected._
- **Why does `StartScreen` connect `StartScreen` to `Transform`, `unityengine`, `BacteriaMovement.UpdateMovement`, `PlaybackHint`, `BacteriaSim.Awake`, `SimulationSettings`, `BacteriaSim.Update`, `BacteriaSim`, `SettingsStore.Load`, `StartScreen.ResetForRestart`, `StartScreen.RefreshCostTexts`?**
  _High betweenness centrality (0.181) - this node is a cross-community bridge._
- **Are the 2 inferred relationships involving `BacteriaSim` (e.g. with `SimulationMap` and `SimulationMap.SimulationMap()`) actually correct?**
  _`BacteriaSim` has 2 INFERRED edges - model-reasoned connections that need verification._
- **Should `unityengine` be split into smaller, more focused modules?**
  _Cohesion score 0.05706214689265537 - nodes in this community are weakly interconnected._