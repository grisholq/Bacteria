# Graph Report - Game  (2026-12-31)

## Corpus Check
- 91 files · ~164,986 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 142 file(s) not represented in the graph (top: .meta 103, .asset 31, .asmdef 4)
- WARNING: 142 of 346 files seen (41%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 1336 nodes · 3197 edges · 75 communities (39 shown, 36 thin omitted)
- Extraction: 93% EXTRACTED · 7% INFERRED · 0% AMBIGUOUS · INFERRED: 213 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `e9f2032e`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- BacteriaSim.Awake
- unityengine
- GameLogger
- List
- Vector2
- BacteriaPhysics
- PlaybackHint
- BacteriaDivision
- StartScreen
- SimulationRandom
- BacteriaSimulationSpeedStateTests
- BenchmarkRun
- BacteriaSim.Update
- manifest.json
- Text
- List
- BuildScript.cs
- BacteriaInspectionSystem
- BacteriumStatus
- Test
- SimulationWorldFactory
- Vector2
- InterfaceTests
- BenchmarkHistoryStore
- SimulationSettings
- BenchmarkResult
- SimulationMap
- IBacteriaPhysics
- BacteriaVisionTests
- FoodVariantTests
- BacteriumPoolTests
- BacteriumPoolTests
- com.unity.modules.jsonserialize@1.0.0
- BenchmarkResultsView.ShowHistory
- FrameStatistics
- com.unity.modules.assetbundle
- com.unity.modules.audio@1.0.0
- com.unity.modules.physics@1.0.0
- GameAccessibilityOptions
- com.unity.modules.imageconversion
- dependencies
- BacteriaFoodSystem
- SimulationMapTests
- Bacterium
- BacteriaSim
- dependencies
- packages-lock.json
- com.unity.modules.unitywebrequest@1.0.0
- WanderDirectionSelectorTests
- com.unity.ext.nunit
- com.unity.modules.imgui@1.0.0
- com.unity.modules.uielements@1.0.0
- BacteriaCombatTests
- BacteriaVisualTimerTests
- FoodMap
- CulturePreview
- BacteriumAiTimingTests
- com.unity.modules.physicscore2d@1.0.0
- BacteriaLifecycleSystem
- SimulationRandom
- chisle_audit.py
- RectTransform
- com.unity.modules.particlesystem
- SimulationSettingsText.cs
- audit-a11y.sh
- quality-gate.mjs
- idea-refine.sh
- CellContrastTests

## God Nodes (most connected - your core abstractions)
1. `Bacterium` - 106 edges
2. `BacteriaSim` - 70 edges
3. `StartScreen` - 68 edges
4. `BacteriaFoodSystem` - 35 edges
5. `SimulationWorldFactory` - 34 edges
6. `Food` - 32 edges
7. `BenchmarkRun` - 32 edges
8. `BacteriaVisionTests` - 30 edges
9. `SimulationSettings` - 29 edges
10. `BacteriaInspectionSystem` - 27 edges

## Surprising Connections (you probably didn't know these)
- `inspectedBacterium` --calls--> `BacteriumRef`  [INFERRED]
  Assets/Scripts/BacteriaInspectionSystem.cs → Assets/Scripts/BacteriaSim.Models.cs
- `Effect` --references--> `BacteriumRef`  [EXTRACTED]
  Assets/Scripts/CellEffects.cs → Assets/Scripts/BacteriaSim.Models.cs
- `BacteriaFeedingSystem` --references--> `Bacterium`  [EXTRACTED]
  Assets/Scripts/BacteriaFeedingSystem.cs → Assets/Scripts/BacteriaSim.Models.cs
- `BacteriaInspectionSystem` --references--> `Bacterium`  [EXTRACTED]
  Assets/Scripts/BacteriaInspectionSystem.cs → Assets/Scripts/BacteriaSim.Models.cs
- `BacteriaPhysics` --references--> `Bacterium`  [EXTRACTED]
  Assets/Scripts/BacteriaPhysics.cs → Assets/Scripts/BacteriaSim.Models.cs

## Import Cycles
- None detected.

## Communities (75 total, 36 thin omitted)

### Community 0 - "BacteriaSim.Awake"
Cohesion: 0.27
Nodes (3): BalanceConfig, SporeSystem, Spore

### Community 1 - "unityengine"
Cohesion: 0.06
Nodes (12): CombatPolicy, Fight, Flee, Situational, UpgradeType, EnergyCapacity, FoodSearch, Speed (+4 more)

### Community 4 - "Vector2"
Cohesion: 0.18
Nodes (8): BacteriaMovement, WanderTimerMax, WanderTimerMin, WorldBoundaryMargin, IBacteriaMovement, WanderTimerMax, WanderTimerMin, WorldBoundaryMargin

### Community 5 - "BacteriaPhysics"
Cohesion: 0.12
Nodes (10): BacteriaPhysics, BacteriaLayer, BattleDamageCooldown, BattleImpulse, BoundsLayer, BoundsWallThickness, CellRadius, DamageFlashDuration (+2 more)

### Community 6 - "PlaybackHint"
Cohesion: 0.09
Nodes (5): HistoryScrollFocus, BacteriaPhysicsAgent, BenchmarkSpeedPicker, FoodPhysicsAgent, PlaybackHint

### Community 8 - "StartScreen"
Cohesion: 0.07
Nodes (22): StartScreen, BenchmarkSpeed, EnemyDivisionChance, EnemyEnergyCapacity, EnemyMutations, EnemySearchRadius, EnemySpeed, EnemyStartCount (+14 more)

### Community 11 - "BenchmarkRun"
Cohesion: 0.12
Nodes (12): BenchmarkRun, Baseline, Births, Bodies, Done, HistoryWarning, Invalid, Physics (+4 more)

### Community 12 - "BacteriaSim.Update"
Cohesion: 0.08
Nodes (9): BacteriaCameraController, Panned, BacteriaSimulationSpeedSystem, Multiplier, Paused, BacteriaSimulationSpeedState, Multiplier, Paused (+1 more)

### Community 13 - "manifest.json"
Cohesion: 0.05
Nodes (57): dependencies, com.demigiant.dotween@https://github.com/nikunjkareliya/com..., com.unity.modules.accessibility@1.0.0, com.unity.modules.adaptiveperformance@1.0.0, com.unity.modules.animation@1.0.0, com.unity.modules.assetbundle@1.0.0, com.unity.modules.audio@1.0.0, com.unity.modules.imageconversion@1.0.0 (+49 more)

### Community 15 - "List"
Cohesion: 0.22
Nodes (4): BacteriaFeedingSystem, BenchmarkPhysics, Food, SpriteIndex

### Community 16 - "BuildScript.cs"
Cohesion: 0.13
Nodes (4): BuildScript, BumpVersionOnBuild, callbackOrder, BuildVersion

### Community 17 - "BacteriaInspectionSystem"
Cohesion: 0.06
Nodes (18): BacteriaInspectionSystem, CanAct, Following, inspectedBacterium, InspectedBacterium, Target, Bacterium, Food (+10 more)

### Community 18 - "BacteriumStatus"
Cohesion: 0.20
Nodes (8): BacteriumStatus, Attacking, Dividing, Dying, Fleeing, Moving, BacteriumStatusLabels, BacteriumStatusResolver

### Community 21 - "SimulationWorldFactory"
Cohesion: 0.07
Nodes (18): CellEffects, Effect, Kind, Bridge, Eat, Shell, Shock, Spark (+10 more)

### Community 24 - "BenchmarkHistoryStore"
Cohesion: 0.18
Nodes (4): BenchmarkHistoryStore, LastSpeed, BenchmarkHistory, Latest

### Community 25 - "SimulationSettings"
Cohesion: 0.07
Nodes (20): BenchmarkProfile, SettingsStore, SimulationSettings, EnemyDivisionChance, EnemyEnergyCapacity, EnemyMutations, EnemySearchRadius, EnemySpeed (+12 more)

### Community 27 - "SimulationMap"
Cohesion: 0.18
Nodes (6): InsetBounds, SimulationMap, Bounds, PlayableBounds, Size, SpawnArea

### Community 28 - "IBacteriaPhysics"
Cohesion: 0.17
Nodes (10): IBacteriaPhysics, BacteriaLayer, BattleDamageCooldown, BattleImpulse, BoundsLayer, BoundsWallThickness, CellRadius, DamageFlashDuration (+2 more)

### Community 29 - "BacteriaVisionTests"
Cohesion: 0.11
Nodes (4): BacteriaFeedingSystemTests, BacteriaMovementTests, BacteriaVisionTests, SimulationPlaybackTests

### Community 31 - "BacteriumPoolTests"
Cohesion: 0.10
Nodes (5): DivisionCost, BacteriaEnergySystem, BacteriaEnergySystemTests, BuildVersionTests, MovementAccelerationTests

### Community 32 - "BacteriumPoolTests"
Cohesion: 0.16
Nodes (7): BacteriumPoolTests, LivingBackground, Shape, Dust, Haze, Rod, Strand

### Community 33 - "com.unity.modules.jsonserialize@1.0.0"
Cohesion: 0.11
Nodes (18): dependencies, depth, source, version, dependencies, depth, source, version (+10 more)

### Community 35 - "FrameStatistics"
Cohesion: 0.18
Nodes (6): FrameStatistics, AverageFps, Count, MaxFps, MinFps, Seconds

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

### Community 42 - "BacteriaFoodSystem"
Cohesion: 0.19
Nodes (3): BacteriaFoodSystem, PatchSize, WorldBounds

### Community 44 - "Bacterium"
Cohesion: 0.10
Nodes (10): Bacterium, AnimState, Dividing, Dying, None, CanDivide, EnergyFraction, PermanentTraits (+2 more)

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
- **144 isolated node(s):** `Expired`, `Value`, `VisualPosition`, `TraitCostPerSecond`, `None` (+139 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 347 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **36 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Bacterium` connect `Bacterium` to `BacteriaSim.Awake`, `unityengine`, `GameLogger`, `List`, `Vector2`, `BacteriaPhysics`, `PlaybackHint`, `BacteriaDivision`, `SimulationRandom`, `Text`, `List`, `BacteriaInspectionSystem`, `BacteriumStatus`, `BacteriaSim.StartSimulation`, `SimulationWorldFactory`, `Vector2`, `IBacteriaPhysics`, `BacteriumPoolTests`, `BacteriaSim`, `BacteriaLifecycleSystem`?**
  _High betweenness centrality (0.106) - this node is a cross-community bridge._
- **What connects `Expired`, `Value`, `VisualPosition` to the rest of the system?**
  _144 weakly-connected nodes found - possible missing edges._
- **Should `unityengine` be split into smaller, more focused modules?**
  _Cohesion score 0.05506329113924051 - nodes in this community are weakly interconnected._
- **Why does `StartScreen` connect `StartScreen` to `unityengine`, `BacteriaPhysics`, `PlaybackHint`, `BacteriaSim.Update`, `Text`, `Vector2`, `SimulationSettings`, `BacteriumPoolTests`, `BenchmarkResultsView.ShowHistory`, `Bacterium`, `Transform`, `BacteriaSim`, `CulturePreview`?**
  _High betweenness centrality (0.082) - this node is a cross-community bridge._
- **Should `BacteriaPhysics` be split into smaller, more focused modules?**
  _Cohesion score 0.125 - nodes in this community are weakly interconnected._
- **Why does `BacteriaSim` connect `BacteriaSim` to `unityengine`, `List`, `BacteriaPhysics`, `PlaybackHint`, `BacteriaDivision`, `StartScreen`, `SimulationRandom`, `BenchmarkRun`, `BacteriaSim.Update`, `Text`, `List`, `BacteriaInspectionSystem`, `BacteriaSim.StartSimulation`, `SimulationWorldFactory`, `BacteriumPoolTests`, `BenchmarkResultsView.ShowHistory`, `BacteriaFoodSystem`, `Bacterium`, `BacteriaSim.OnDestroy`, `BacteriaLifecycleSystem`?**
  _High betweenness centrality (0.080) - this node is a cross-community bridge._
- **Should `PlaybackHint` be split into smaller, more focused modules?**
  _Cohesion score 0.08669354838709678 - nodes in this community are weakly interconnected._