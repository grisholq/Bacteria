# Graph Report - Game  (2026-12-31)

## Corpus Check
- 91 files · ~166,771 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 142 file(s) not represented in the graph (top: .meta 103, .asset 31, .asmdef 4)
- WARNING: 142 of 350 files seen (41%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 1345 nodes · 3234 edges · 81 communities (43 shown, 38 thin omitted)
- Extraction: 94% EXTRACTED · 6% INFERRED · 0% AMBIGUOUS · INFERRED: 206 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `c1bc36ad`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- BacteriaSim.Awake
- BacteriaInspectionSystem
- BacteriaRenderSystem
- Vector2
- BacteriaPhysics
- PlaybackHint
- BacteriaDivision
- StartScreen
- SimulationRandom
- GameLogger
- BenchmarkRun
- BacteriaSim.Update
- manifest.json
- Text
- List
- BuildScript.cs
- BacteriaInspectionSystem
- FoodVariantTests
- CellEffects
- Test
- SimulationWorldFactory
- FrameStatistics
- BacteriaSimulationSpeedSystem
- LivingBackground
- SimulationSettings
- Sprite
- SimulationMap
- IBacteriaPhysics
- BacteriaVisionTests
- BenchmarkHistory
- BacteriumPoolTests
- BacteriumPoolTests
- com.unity.modules.jsonserialize@1.0.0
- BenchmarkResultsView.ShowHistory
- InterfaceTests
- com.unity.modules.assetbundle
- com.unity.modules.audio@1.0.0
- com.unity.modules.physics@1.0.0
- GameAccessibilityOptions
- com.unity.modules.imageconversion
- dependencies
- BacteriaFoodSystem
- BenchmarkRun.Finish
- Bacterium
- BacteriaSim
- dependencies
- packages-lock.json
- com.unity.modules.unitywebrequest@1.0.0
- com.unity.ext.nunit
- com.unity.modules.imgui@1.0.0
- SimulationMapTests
- com.unity.modules.uielements@1.0.0
- BacteriaSim.ApplyStartScreenSettings
- BacteriumStatus
- FoodMap
- CulturePreview
- BacteriaCombatTests
- com.unity.modules.physicscore2d@1.0.0
- WanderDirectionSelectorTests
- SimulationRandom
- chisle_audit.py
- RectTransform
- com.unity.modules.particlesystem
- BacteriaVisualTimerTests
- BacteriaSim.Models.cs
- audit-a11y.sh
- quality-gate.mjs
- idea-refine.sh
- BacteriumStatusTests
- IBacteriaMovement
- CellContrastTests
- VisualTokens.cs

## God Nodes (most connected - your core abstractions)
1. `Bacterium` - 120 edges
2. `BacteriaSim` - 70 edges
3. `StartScreen` - 68 edges
4. `BacteriaFoodSystem` - 37 edges
5. `Food` - 37 edges
6. `SimulationWorldFactory` - 33 edges
7. `BenchmarkRun` - 32 edges
8. `BacteriaVisionTests` - 31 edges
9. `InspectionView` - 29 edges
10. `BacteriaInspectionSystem` - 27 edges

## Surprising Connections (you probably didn't know these)
- `BacteriaDivision` --references--> `BacteriaFoodSystem`  [EXTRACTED]
  Assets/Scripts/BacteriaDivision.cs → Assets/Scripts/BacteriaSim.Food.cs
- `BacteriaSim` --references--> `BacteriaFoodSystem`  [EXTRACTED]
  Assets/Scripts/BacteriaSim.cs → Assets/Scripts/BacteriaSim.Food.cs
- `BacteriaFoodSystem` --references--> `Food`  [EXTRACTED]
  Assets/Scripts/BacteriaSim.Food.cs → Assets/Scripts/BacteriaSim.Models.cs
- `FoodMap` --references--> `BacteriaFoodSystem`  [EXTRACTED]
  Assets/Scripts/FoodMap.cs → Assets/Scripts/BacteriaSim.Food.cs
- `SporeSystem` --references--> `BacteriaFoodSystem`  [EXTRACTED]
  Assets/Scripts/SporeSystem.cs → Assets/Scripts/BacteriaSim.Food.cs

## Import Cycles
- None detected.

## Communities (81 total, 38 thin omitted)

### Community 2 - "BacteriaInspectionSystem"
Cohesion: 0.12
Nodes (9): BacteriaDebugGizmos, BacteriaInspectionSystem, CanAct, Following, InspectedBacterium, Target, Bacterium, Food (+1 more)

### Community 4 - "Vector2"
Cohesion: 0.19
Nodes (5): BacteriaMovement, WanderTimerMax, WanderTimerMin, WorldBoundaryMargin, WanderDirectionSelector

### Community 5 - "BacteriaPhysics"
Cohesion: 0.12
Nodes (10): BacteriaPhysics, BacteriaLayer, BattleDamageCooldown, BattleImpulse, BoundsLayer, BoundsWallThickness, CellRadius, DamageFlashDuration (+2 more)

### Community 6 - "PlaybackHint"
Cohesion: 0.10
Nodes (4): HistoryScrollFocus, BenchmarkSpeedPicker, FoodPhysicsAgent, PlaybackHint

### Community 8 - "StartScreen"
Cohesion: 0.08
Nodes (22): StartScreen, BenchmarkSpeed, EnemyDivisionChance, EnemyEnergyCapacity, EnemyMutations, EnemySearchRadius, EnemySpeed, EnemyStartCount (+14 more)

### Community 9 - "SimulationRandom"
Cohesion: 0.12
Nodes (3): BacteriaCombat, IBacteriaCombat, BacteriaPhysicsAgent

### Community 11 - "BenchmarkRun"
Cohesion: 0.09
Nodes (12): BenchmarkRun, Baseline, Births, Bodies, Done, HistoryWarning, Invalid, Physics (+4 more)

### Community 13 - "manifest.json"
Cohesion: 0.05
Nodes (57): dependencies, com.demigiant.dotween@https://github.com/nikunjkareliya/com..., com.unity.modules.accessibility@1.0.0, com.unity.modules.adaptiveperformance@1.0.0, com.unity.modules.animation@1.0.0, com.unity.modules.assetbundle@1.0.0, com.unity.modules.audio@1.0.0, com.unity.modules.imageconversion@1.0.0 (+49 more)

### Community 15 - "List"
Cohesion: 0.17
Nodes (4): BacteriaFeedingSystem, BenchmarkPhysics, Food, SpriteIndex

### Community 16 - "BuildScript.cs"
Cohesion: 0.13
Nodes (4): BuildScript, BumpVersionOnBuild, callbackOrder, BuildVersion

### Community 17 - "BacteriaInspectionSystem"
Cohesion: 0.11
Nodes (11): inspectedBacterium, Pursuer, targetEnemy, BacteriumRef, Expired, Value, BacteriaVision, BacteriumSight (+3 more)

### Community 19 - "CellEffects"
Cohesion: 0.16
Nodes (9): CellEffects, Effect, Kind, Bridge, Eat, Shell, Shock, Spark (+1 more)

### Community 20 - "Test"
Cohesion: 0.11
Nodes (3): BacteriaSimulationSpeedStateTests, BacteriumAiTimingTests, BenchmarkTests

### Community 21 - "SimulationWorldFactory"
Cohesion: 0.13
Nodes (8): SimulationWorldFactory, CellSprites, CellsRoot, CoreSprite, DotSprite, FoodColors, FoodSprites, FoodsRoot

### Community 22 - "FrameStatistics"
Cohesion: 0.17
Nodes (6): FrameStatistics, AverageFps, Count, MaxFps, MinFps, Seconds

### Community 23 - "BacteriaSimulationSpeedSystem"
Cohesion: 0.19
Nodes (7): BacteriaSimulationSpeedSystem, Multiplier, Paused, BacteriaSimulationSpeedState, Multiplier, Paused, TimeScale

### Community 24 - "LivingBackground"
Cohesion: 0.27
Nodes (6): LivingBackground, Shape, Dust, Haze, Rod, Strand

### Community 25 - "SimulationSettings"
Cohesion: 0.06
Nodes (21): BenchmarkProfile, SettingsStore, SimulationSettings, EnemyDivisionChance, EnemyEnergyCapacity, EnemyMutations, EnemySearchRadius, EnemySpeed (+13 more)

### Community 27 - "SimulationMap"
Cohesion: 0.15
Nodes (6): InsetBounds, SimulationMap, Bounds, PlayableBounds, Size, SpawnArea

### Community 28 - "IBacteriaPhysics"
Cohesion: 0.13
Nodes (10): IBacteriaPhysics, BacteriaLayer, BattleDamageCooldown, BattleImpulse, BoundsLayer, BoundsWallThickness, CellRadius, DamageFlashDuration (+2 more)

### Community 29 - "BacteriaVisionTests"
Cohesion: 0.11
Nodes (5): BacteriaFeedingSystemTests, BacteriaMovementTests, BacteriaVisionTests, IsolatedVisionTests, SimulationPlaybackTests

### Community 30 - "BenchmarkHistory"
Cohesion: 0.24
Nodes (4): BenchmarkHistory, Latest, BenchmarkResult, Valid

### Community 31 - "BacteriumPoolTests"
Cohesion: 0.12
Nodes (5): DivisionCost, BacteriaEnergySystem, BacteriaEnergySystemTests, BuildVersionTests, MovementAccelerationTests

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

### Community 42 - "BacteriaFoodSystem"
Cohesion: 0.24
Nodes (3): BacteriaFoodSystem, PatchSize, WorldBounds

### Community 44 - "Bacterium"
Cohesion: 0.07
Nodes (18): BacteriaLifecycleSystem, Bacterium, AnimState, Dividing, Dying, None, CanDivide, EffectiveRadius (+10 more)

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

### Community 56 - "BacteriumStatus"
Cohesion: 0.22
Nodes (8): BacteriumStatus, Attacking, Dividing, Dying, Fleeing, Moving, BacteriumStatusLabels, BacteriumStatusResolver

### Community 60 - "com.unity.modules.physicscore2d@1.0.0"
Cohesion: 0.29
Nodes (7): dependencies, dependencies, depth, source, version, com.unity.modules.physicscore2d@1.0.0, com.unity.modules.physicscore2d

### Community 65 - "com.unity.modules.particlesystem"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.particlesystem

### Community 68 - "BacteriaSim.Models.cs"
Cohesion: 0.22
Nodes (8): CombatPolicy, Fight, Flee, Situational, UpgradeType, EnergyCapacity, FoodSearch, Speed

### Community 78 - "IBacteriaMovement"
Cohesion: 0.40
Nodes (4): IBacteriaMovement, WanderTimerMax, WanderTimerMin, WorldBoundaryMargin

## Knowledge Gaps
- **150 isolated node(s):** `WorldBounds`, `PatchSize`, `Expired`, `Value`, `VisualPosition` (+145 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 347 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **38 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Bacterium` connect `Bacterium` to `BacteriaSim.Awake`, `BacteriaInspectionSystem`, `BacteriaRenderSystem`, `Vector2`, `BacteriaPhysics`, `PlaybackHint`, `BacteriaDivision`, `SimulationRandom`, `GameLogger`, `BenchmarkRun`, `Text`, `List`, `BacteriaInspectionSystem`, `CellEffects`, `IBacteriaPhysics`, `BacteriumPoolTests`, `BacteriaFoodSystem`, `BacteriaSim`, `BacteriumStatus`, `SimulationRandom`, `RectTransform`, `BacteriaSim.Models.cs`?**
  _High betweenness centrality (0.118) - this node is a cross-community bridge._
- **What connects `WorldBounds`, `PatchSize`, `Expired` to the rest of the system?**
  _150 weakly-connected nodes found - possible missing edges._
- **Should `BacteriaInspectionSystem` be split into smaller, more focused modules?**
  _Cohesion score 0.11594202898550725 - nodes in this community are weakly interconnected._
- **Why does `BacteriaSim` connect `BacteriaSim` to `BacteriaSim.Awake`, `unityengine`, `BacteriaInspectionSystem`, `BacteriaRenderSystem`, `PlaybackHint`, `BacteriaDivision`, `StartScreen`, `SimulationRandom`, `BenchmarkRun`, `BacteriaSim.Update`, `Text`, `List`, `Sprite`, `SimulationMap`, `IBacteriaPhysics`, `BenchmarkResultsView.ShowHistory`, `BacteriaFoodSystem`, `Bacterium`, `BacteriaSim.ApplyStartScreenSettings`, `FoodMap`, `RectTransform`, `BacteriaSim.Awake`?**
  _High betweenness centrality (0.068) - this node is a cross-community bridge._
- **Should `BacteriaPhysics` be split into smaller, more focused modules?**
  _Cohesion score 0.12418300653594772 - nodes in this community are weakly interconnected._
- **Why does `StartScreen` connect `StartScreen` to `unityengine`, `Vector2`, `PlaybackHint`, `Text`, `SimulationSettings`, `BenchmarkResultsView.ShowHistory`, `Bacterium`, `Transform`, `BacteriaSim`, `CulturePreview`, `RectTransform`, `BacteriaSim.Awake`?**
  _High betweenness centrality (0.055) - this node is a cross-community bridge._
- **Should `PlaybackHint` be split into smaller, more focused modules?**
  _Cohesion score 0.10317460317460317 - nodes in this community are weakly interconnected._