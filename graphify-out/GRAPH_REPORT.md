# Graph Report - Game  (2026-12-27)

## Corpus Check
- 85 files · ~154,233 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 136 file(s) not represented in the graph (top: .meta 97, .asset 31, .asmdef 4)
- WARNING: 136 of 324 files seen (42%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 1158 nodes · 2687 edges · 76 communities (39 shown, 37 thin omitted)
- Extraction: 93% EXTRACTED · 7% INFERRED · 0% AMBIGUOUS · INFERRED: 192 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `53ede424`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- StartScreen.CreateUI
- unityengine
- SimulationWorldFactory
- BacteriaSim
- BacteriaMovement.UpdateMovement
- SimulationRandom
- PlaybackHint
- BacteriaDivision
- StartScreen
- CellEffects
- Transform
- BenchmarkRun
- SimulationSettings
- manifest.json
- GameLogger
- BacteriaSim.Update
- BuildScript.cs
- Bacterium
- BacteriaInspectionSystem
- BacteriaPhysics
- Test
- BacteriaRenderSystem
- BenchmarkRun.Finish
- BacteriumStatus
- FrameStatistics
- SettingsStore.Load
- BenchmarkResult
- Vector2
- BenchmarkHistory
- Type
- FoodVariantTests
- BacteriaSimulationSpeedSystem
- AnimState
- com.unity.modules.jsonserialize@1.0.0
- MovementAccelerationTests
- com.unity.modules.assetbundle
- com.unity.modules.audio@1.0.0
- com.unity.modules.physics@1.0.0
- GameAccessibilityOptions
- com.unity.modules.imageconversion
- dependencies
- SimulationMapTests
- InspectionView
- Text
- RectTransform
- dependencies
- packages-lock.json
- com.unity.modules.unitywebrequest@1.0.0
- WanderDirectionSelectorTests
- com.unity.ext.nunit
- com.unity.modules.imgui@1.0.0
- BacteriaVisualTimerTests
- com.unity.modules.uielements@1.0.0
- SettingsStoreTests
- BacteriaEnergySystemTests
- BacteriaMovementTests
- BacteriumAiTimingTests
- com.unity.modules.physicscore2d@1.0.0
- CellContrastTests
- chisle_audit.py
- IBacteriaMovement
- com.unity.modules.particlesystem
- CombatPolicy
- UpgradeType
- audit-a11y.sh
- quality-gate.mjs
- idea-refine.sh

## God Nodes (most connected - your core abstractions)
1. `Bacterium` - 96 edges
2. `StartScreen` - 63 edges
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
  Assets/Scripts/BenchmarkRun.cs → Assets/Scripts/Settings/BenchmarkResult.cs
- `BenchmarkRun` --calls--> `FrameStatistics`  [INFERRED]
  Assets/Scripts/BenchmarkRun.cs → Assets/Scripts/Settings/FrameStatistics.cs
- `BacteriaSim` --calls--> `SimulationMap`  [INFERRED]
  Assets/Scripts/BacteriaSim.cs → Assets/Scripts/SimulationMap.cs
- `BacteriaSim` --references--> `BacteriaSimulationSpeedSystem`  [EXTRACTED]
  Assets/Scripts/BacteriaSim.cs → Assets/Scripts/BacteriaSimulationSpeedSystem.cs
- `BacteriaSimulationSpeedSystem` --calls--> `BacteriaSimulationSpeedState`  [INFERRED]
  Assets/Scripts/BacteriaSimulationSpeedSystem.cs → Assets/Scripts/Settings/BacteriaSimulationSpeedState.cs

## Import Cycles
- None detected.

## Communities (76 total, 37 thin omitted)

### Community 2 - "SimulationWorldFactory"
Cohesion: 0.07
Nodes (13): SimulationMap, Bounds, Size, SpawnArea, SimulationWorldFactory, CellSprites, CellsRoot, CoreSprite (+5 more)

### Community 3 - "BacteriaSim"
Cohesion: 0.08
Nodes (7): BacteriaLifecycleSystem, BacteriaSim, BacteriaFoodSystem, InsetBounds, WorldBounds, BalanceConfig, PlayableBounds

### Community 5 - "SimulationRandom"
Cohesion: 0.27
Nodes (3): BacteriaCombat, BacteriaPhysicsAgent, IBacteriaCombat

### Community 6 - "PlaybackHint"
Cohesion: 0.08
Nodes (5): BenchmarkResultsView, HistoryScrollFocus, BenchmarkSpeedPicker, FoodPhysicsAgent, PlaybackHint

### Community 8 - "StartScreen"
Cohesion: 0.08
Nodes (20): StartScreen, BenchmarkSpeed, EnemyDivisionChance, EnemyEnergyCapacity, EnemySearchRadius, EnemySpeed, EnemyStartCount, FoodEnergy (+12 more)

### Community 9 - "CellEffects"
Cohesion: 0.15
Nodes (9): CellEffects, Effect, Kind, Bridge, Eat, Shell, Shock, Spark (+1 more)

### Community 11 - "BenchmarkRun"
Cohesion: 0.10
Nodes (12): BenchmarkRun, Baseline, Births, Bodies, Done, HistoryWarning, Invalid, Physics (+4 more)

### Community 12 - "SimulationSettings"
Cohesion: 0.12
Nodes (15): SimulationSettings, EnemyDivisionChance, EnemyEnergyCapacity, EnemySearchRadius, EnemySpeed, EnemyStartCount, FoodEnergy, FoodSpawnRate (+7 more)

### Community 13 - "manifest.json"
Cohesion: 0.05
Nodes (57): dependencies, com.demigiant.dotween@https://github.com/nikunjkareliya/com..., com.unity.modules.accessibility@1.0.0, com.unity.modules.adaptiveperformance@1.0.0, com.unity.modules.animation@1.0.0, com.unity.modules.assetbundle@1.0.0, com.unity.modules.audio@1.0.0, com.unity.modules.imageconversion@1.0.0 (+49 more)

### Community 16 - "BuildScript.cs"
Cohesion: 0.13
Nodes (4): BuildScript, BumpVersionOnBuild, callbackOrder, BuildVersion

### Community 17 - "Bacterium"
Cohesion: 0.11
Nodes (6): BacteriaFeedingSystem, BenchmarkPhysics, Bacterium, VisualPosition, Food, SpriteIndex

### Community 18 - "BacteriaInspectionSystem"
Cohesion: 0.09
Nodes (10): BacteriaDebugGizmos, BacteriaInspectionSystem, CanAct, Following, InspectedBacterium, Target, Bacterium, Food (+2 more)

### Community 19 - "BacteriaPhysics"
Cohesion: 0.07
Nodes (20): BacteriaPhysics, BacteriaLayer, BattleDamageCooldown, BattleImpulse, BoundsLayer, BoundsWallThickness, CellRadius, DamageFlashDuration (+12 more)

### Community 20 - "Test"
Cohesion: 0.11
Nodes (3): BacteriaSimulationSpeedStateTests, BacteriumStatusTests, BenchmarkTests

### Community 21 - "BacteriaRenderSystem"
Cohesion: 0.10
Nodes (8): SimulationPlaybackTests, BacteriaRenderSystem, LivingBackground, Shape, Dust, Haze, Rod, Strand

### Community 22 - "BenchmarkRun.Finish"
Cohesion: 0.23
Nodes (3): BenchmarkHistoryStore, LastSpeed, BenchmarkProfile

### Community 23 - "BacteriumStatus"
Cohesion: 0.22
Nodes (8): BacteriumStatus, Attacking, Dividing, Dying, Fleeing, Moving, BacteriumStatusLabels, BacteriumStatusResolver

### Community 24 - "FrameStatistics"
Cohesion: 0.17
Nodes (6): FrameStatistics, AverageFps, Count, MaxFps, MinFps, Seconds

### Community 27 - "Vector2"
Cohesion: 0.22
Nodes (6): BacteriaMovement, TargetEnemyCacheDuration, WanderTimerMax, WanderTimerMin, WorldBoundaryMargin, WanderDirectionSelector

### Community 31 - "BacteriaSimulationSpeedSystem"
Cohesion: 0.18
Nodes (7): BacteriaSimulationSpeedSystem, Multiplier, Paused, BacteriaSimulationSpeedState, Multiplier, Paused, TimeScale

### Community 32 - "AnimState"
Cohesion: 0.50
Nodes (4): AnimState, Dividing, Dying, None

### Community 33 - "com.unity.modules.jsonserialize@1.0.0"
Cohesion: 0.11
Nodes (18): dependencies, depth, source, version, dependencies, depth, source, version (+10 more)

### Community 36 - "com.unity.modules.assetbundle"
Cohesion: 0.12
Nodes (17): dependencies, depth, source, version, dependencies, depth, source, version (+9 more)

### Community 37 - "com.unity.modules.audio@1.0.0"
Cohesion: 0.12
Nodes (17): dependencies, depth, source, version, dependencies, depth, source, version (+9 more)

### Community 38 - "com.unity.modules.physics@1.0.0"
Cohesion: 0.12
Nodes (17): depth, source, version, dependencies, depth, source, version, dependencies (+9 more)

### Community 39 - "GameAccessibilityOptions"
Cohesion: 0.15
Nodes (9): GameAccessibilityOptions, ColourPalette, Default, Deuteranopia, HighContrast, Protanopia, Tritanopia, Current (+1 more)

### Community 40 - "com.unity.modules.imageconversion"
Cohesion: 0.12
Nodes (16): dependencies, depth, source, version, dependencies, depth, source, version (+8 more)

### Community 41 - "dependencies"
Cohesion: 0.13
Nodes (15): dependencies, depth, source, version, depth, source, version, dependencies (+7 more)

### Community 47 - "dependencies"
Cohesion: 0.15
Nodes (13): dependencies, depth, source, version, dependencies, depth, source, version (+5 more)

### Community 48 - "packages-lock.json"
Cohesion: 0.17
Nodes (11): dependencies, depth, hash, source, version, depth, source, version (+3 more)

### Community 49 - "com.unity.modules.unitywebrequest@1.0.0"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, version, dependencies, depth, source, version (+4 more)

### Community 51 - "com.unity.ext.nunit"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 52 - "com.unity.modules.imgui@1.0.0"
Cohesion: 0.18
Nodes (11): dependencies, depth, source, version, dependencies, depth, source, version (+3 more)

### Community 54 - "com.unity.modules.uielements@1.0.0"
Cohesion: 0.20
Nodes (10): depth, source, version, dependencies, depth, source, version, com.unity.modules.uielements@1.0.0 (+2 more)

### Community 60 - "com.unity.modules.physicscore2d@1.0.0"
Cohesion: 0.29
Nodes (7): dependencies, dependencies, depth, source, version, com.unity.modules.physicscore2d@1.0.0, com.unity.modules.physicscore2d

### Community 64 - "IBacteriaMovement"
Cohesion: 0.40
Nodes (5): IBacteriaMovement, TargetEnemyCacheDuration, WanderTimerMax, WanderTimerMin, WorldBoundaryMargin

### Community 65 - "com.unity.modules.particlesystem"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.particlesystem

### Community 67 - "CombatPolicy"
Cohesion: 0.50
Nodes (4): CombatPolicy, Fight, Flee, Situational

### Community 68 - "UpgradeType"
Cohesion: 0.50
Nodes (4): UpgradeType, EnergyCapacity, FoodSearch, Speed

## Knowledge Gaps
- **134 isolated node(s):** `Default`, `Protanopia`, `Deuteranopia`, `Tritanopia`, `HighContrast` (+129 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 308 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **37 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `BacteriaSim` connect `BacteriaSim` to `StartScreen.CreateUI`, `unityengine`, `SimulationWorldFactory`, `BacteriaMovement.UpdateMovement`, `SimulationRandom`, `PlaybackHint`, `BacteriaDivision`, `StartScreen`, `CellEffects`, `BenchmarkRun`, `BacteriaSim.Update`, `Bacterium`, `BacteriaInspectionSystem`, `BacteriaPhysics`, `BacteriaRenderSystem`, `BacteriaSimulationSpeedSystem`, `InspectionView`, `Text`, `IBacteriaMovement`, `BacteriaSim.OnDestroy`?**
  _High betweenness centrality (0.109) - this node is a cross-community bridge._
- **Are the 2 inferred relationships involving `Bacterium` (e.g. with `BacteriaDivision.StartDivisionAnimation()` and `BacteriaSim.CreateBacterium()`) actually correct?**
  _`Bacterium` has 2 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Default`, `Protanopia`, `Deuteranopia` to the rest of the system?**
  _134 weakly-connected nodes found - possible missing edges._
- **Should `SimulationWorldFactory` be split into smaller, more focused modules?**
  _Cohesion score 0.07053140096618357 - nodes in this community are weakly interconnected._
- **Why does `Bacterium` connect `Bacterium` to `unityengine`, `BacteriaSim`, `BacteriaMovement.UpdateMovement`, `SimulationRandom`, `PlaybackHint`, `BacteriaDivision`, `CellEffects`, `GameLogger`, `BacteriaInspectionSystem`, `BacteriaPhysics`, `BacteriaRenderSystem`, `BacteriumStatus`, `Vector2`, `AnimState`, `InspectionView`?**
  _High betweenness centrality (0.080) - this node is a cross-community bridge._
- **Are the 2 inferred relationships involving `BacteriaSim` (e.g. with `SimulationMap` and `SimulationMap.SimulationMap()`) actually correct?**
  _`BacteriaSim` has 2 INFERRED edges - model-reasoned connections that need verification._
- **Should `BacteriaSim` be split into smaller, more focused modules?**
  _Cohesion score 0.07510204081632653 - nodes in this community are weakly interconnected._