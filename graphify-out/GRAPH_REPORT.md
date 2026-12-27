# Graph Report - Game  (2026-12-27)

## Corpus Check
- 85 files · ~154,380 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 136 file(s) not represented in the graph (top: .meta 97, .asset 31, .asmdef 4)
- WARNING: 136 of 324 files seen (42%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 1159 nodes · 2712 edges · 61 communities (37 shown, 24 thin omitted)
- Extraction: 93% EXTRACTED · 7% INFERRED · 0% AMBIGUOUS · INFERRED: 201 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `72c2556d`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- SimulationMap
- unityengine
- SimulationWorldFactory
- BacteriaFoodSystem
- BacteriumStatusTests
- SimulationRandom
- PlaybackHint
- Bacterium
- StartScreen
- CellEffects
- BacteriaSimulationSpeedStateTests
- BenchmarkRun
- SimulationSettings
- manifest.json
- GameLogger
- BacteriaSim.Awake
- BuildScript.cs
- Bacterium
- BacteriaInspectionSystem
- BacteriaPhysics
- Test
- BenchmarkRun.Finish
- FrameStatistics
- BenchmarkResult
- Vector2
- BenchmarkHistory
- Type
- FoodVariantTests
- AnimState
- com.unity.modules.jsonserialize@1.0.0
- com.unity.modules.assetbundle
- com.unity.modules.audio@1.0.0
- com.unity.modules.physics@1.0.0
- GameAccessibilityOptions
- com.unity.modules.imageconversion
- dependencies
- SimulationMapTests
- Text
- dependencies
- packages-lock.json
- com.unity.modules.unitywebrequest@1.0.0
- WanderDirectionSelectorTests
- com.unity.ext.nunit
- com.unity.modules.imgui@1.0.0
- com.unity.modules.uielements@1.0.0
- SettingsStoreTests
- BacteriaEnergySystemTests
- BacteriumAiTimingTests
- com.unity.modules.physicscore2d@1.0.0
- CellContrastTests
- chisle_audit.py
- com.unity.modules.particlesystem
- BacteriaSim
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
- `BacteriaSim` --references--> `BenchmarkRun`  [EXTRACTED]
  Assets/Scripts/BacteriaSim.cs → Assets/Scripts/BenchmarkRun.cs
- `StartScreen` --references--> `SimulationSettings`  [EXTRACTED]
  Assets/Scripts/StartScreen.cs → Assets/Scripts/Settings/SimulationSettings.cs

## Import Cycles
- None detected.

## Communities (61 total, 24 thin omitted)

### Community 0 - "SimulationMap"
Cohesion: 0.18
Nodes (5): SimulationMap, Bounds, PlayableBounds, Size, SpawnArea

### Community 1 - "unityengine"
Cohesion: 0.06
Nodes (9): CombatPolicy, Fight, Flee, Situational, UpgradeType, EnergyCapacity, FoodSearch, Speed (+1 more)

### Community 2 - "SimulationWorldFactory"
Cohesion: 0.06
Nodes (16): BacteriaRenderSystem, LivingBackground, Shape, Dust, Haze, Rod, Strand, SimulationWorldFactory (+8 more)

### Community 3 - "BacteriaFoodSystem"
Cohesion: 0.22
Nodes (3): BacteriaFoodSystem, InsetBounds, WorldBounds

### Community 5 - "SimulationRandom"
Cohesion: 0.13
Nodes (5): BacteriaCombat, BacteriaPhysicsAgent, IBacteriaCombat, SimulationRandom, BacteriumAiTiming

### Community 6 - "PlaybackHint"
Cohesion: 0.07
Nodes (10): HistoryScrollFocus, BacteriaSimulationSpeedSystem, Multiplier, Paused, BenchmarkSpeedPicker, PlaybackHint, BacteriaSimulationSpeedState, Multiplier (+2 more)

### Community 7 - "Bacterium"
Cohesion: 0.12
Nodes (5): BacteriaDivision, BacteriaLifecycleSystem, Bacterium, VisualPosition, IBacteriaDivision

### Community 8 - "StartScreen"
Cohesion: 0.05
Nodes (25): BenchmarkResultsView, CulturePreview, InspectionView, StartScreen, BenchmarkSpeed, EnemyDivisionChance, EnemyEnergyCapacity, EnemySearchRadius (+17 more)

### Community 9 - "CellEffects"
Cohesion: 0.18
Nodes (9): CellEffects, Effect, Kind, Bridge, Eat, Shell, Shock, Spark (+1 more)

### Community 11 - "BenchmarkRun"
Cohesion: 0.11
Nodes (12): BenchmarkRun, Baseline, Births, Bodies, Done, HistoryWarning, Invalid, Physics (+4 more)

### Community 12 - "SimulationSettings"
Cohesion: 0.09
Nodes (17): SettingsStore, SimulationSettings, EnemyDivisionChance, EnemyEnergyCapacity, EnemySearchRadius, EnemySpeed, EnemyStartCount, FoodEnergy (+9 more)

### Community 13 - "manifest.json"
Cohesion: 0.05
Nodes (57): dependencies, com.demigiant.dotween@https://github.com/nikunjkareliya/com..., com.unity.modules.accessibility@1.0.0, com.unity.modules.adaptiveperformance@1.0.0, com.unity.modules.animation@1.0.0, com.unity.modules.assetbundle@1.0.0, com.unity.modules.audio@1.0.0, com.unity.modules.imageconversion@1.0.0 (+49 more)

### Community 15 - "BacteriaSim.Awake"
Cohesion: 0.17
Nodes (3): BacteriaCameraController, Panned, BalanceConfig

### Community 16 - "BuildScript.cs"
Cohesion: 0.13
Nodes (4): BuildScript, BumpVersionOnBuild, callbackOrder, BuildVersion

### Community 17 - "Bacterium"
Cohesion: 0.16
Nodes (5): BacteriaFeedingSystem, BenchmarkPhysics, Food, SpriteIndex, FoodPhysicsAgent

### Community 18 - "BacteriaInspectionSystem"
Cohesion: 0.06
Nodes (18): BacteriaDebugGizmos, BacteriaInspectionSystem, CanAct, Following, InspectedBacterium, Target, Bacterium, Food (+10 more)

### Community 19 - "BacteriaPhysics"
Cohesion: 0.09
Nodes (20): BacteriaPhysics, BacteriaLayer, BattleDamageCooldown, BattleImpulse, BoundsLayer, BoundsWallThickness, CellRadius, DamageFlashDuration (+12 more)

### Community 22 - "BenchmarkRun.Finish"
Cohesion: 0.24
Nodes (3): BenchmarkHistoryStore, LastSpeed, BenchmarkProfile

### Community 24 - "FrameStatistics"
Cohesion: 0.18
Nodes (6): FrameStatistics, AverageFps, Count, MaxFps, MinFps, Seconds

### Community 27 - "Vector2"
Cohesion: 0.12
Nodes (11): BacteriaMovement, TargetEnemyCacheDuration, WanderTimerMax, WanderTimerMin, WorldBoundaryMargin, IBacteriaMovement, TargetEnemyCacheDuration, WanderTimerMax (+3 more)

### Community 29 - "Type"
Cohesion: 0.07
Nodes (8): BacteriaCombatTests, BacteriaFeedingSystemTests, BacteriaMovementTests, BacteriaVisualTimerTests, CellType, BuildVersionTests, MovementAccelerationTests, SimulationPlaybackTests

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

### Community 65 - "com.unity.modules.particlesystem"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.particlesystem

## Knowledge Gaps
- **134 isolated node(s):** `Baseline`, `Births`, `Bodies`, `Done`, `HistoryWarning` (+129 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 308 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **24 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Bacterium` connect `Bacterium` to `unityengine`, `SimulationWorldFactory`, `BacteriaFoodSystem`, `SimulationRandom`, `PlaybackHint`, `StartScreen`, `CellEffects`, `GameLogger`, `Bacterium`, `BacteriaInspectionSystem`, `BacteriaPhysics`, `Vector2`, `AnimState`, `BacteriaSim.Update`, `BacteriaSim`?**
  _High betweenness centrality (0.100) - this node is a cross-community bridge._
- **Are the 2 inferred relationships involving `Bacterium` (e.g. with `BacteriaDivision.StartDivisionAnimation()` and `BacteriaSim.CreateBacterium()`) actually correct?**
  _`Bacterium` has 2 INFERRED edges - model-reasoned connections that need verification._
- **What connects `Baseline`, `Births`, `Bodies` to the rest of the system?**
  _134 weakly-connected nodes found - possible missing edges._
- **Should `unityengine` be split into smaller, more focused modules?**
  _Cohesion score 0.05765765765765766 - nodes in this community are weakly interconnected._
- **Why does `BacteriaSim` connect `BacteriaSim` to `SimulationMap`, `unityengine`, `SimulationWorldFactory`, `BacteriaFoodSystem`, `SimulationRandom`, `PlaybackHint`, `Bacterium`, `StartScreen`, `CellEffects`, `BenchmarkRun`, `BacteriaSim.Awake`, `Bacterium`, `BacteriaInspectionSystem`, `BacteriaPhysics`, `Vector2`, `BacteriaSim.Update`?**
  _High betweenness centrality (0.100) - this node is a cross-community bridge._
- **Are the 2 inferred relationships involving `BacteriaSim` (e.g. with `SimulationMap` and `SimulationMap.SimulationMap()`) actually correct?**
  _`BacteriaSim` has 2 INFERRED edges - model-reasoned connections that need verification._
- **Should `SimulationWorldFactory` be split into smaller, more focused modules?**
  _Cohesion score 0.06298701298701298 - nodes in this community are weakly interconnected._