# Graph Report - Game  (2026-12-27)

## Corpus Check
- 86 files · ~156,026 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 137 file(s) not represented in the graph (top: .meta 98, .asset 31, .asmdef 4)
- WARNING: 137 of 327 files seen (42%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 1199 nodes · 2683 edges · 66 communities (36 shown, 30 thin omitted)
- Extraction: 94% EXTRACTED · 6% INFERRED · 0% AMBIGUOUS · INFERRED: 173 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `09b91498`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- BacteriaInspectionSystem
- unityengine
- SimulationWorldFactory
- CellEffects
- BenchmarkResultsView.ShowHistory
- BacteriaPhysics
- PlaybackHint
- RectTransform
- StartScreen
- BacteriaEnergySystem
- BacteriaSimulationSpeedStateTests
- BenchmarkRun
- SimulationSettings
- manifest.json
- BacteriaSim.Models.cs
- BacteriumStatusTests
- BuildScript.cs
- Food
- BacteriumStatus
- BacteriaSimulationSpeedSystem
- Test
- InspectionView
- BenchmarkRun.Finish
- Transform
- FrameStatistics
- BacteriaSim
- BenchmarkResult
- List
- BenchmarkHistory
- Type
- FoodVariantTests
- LivingBackground
- CellContrastTests
- com.unity.modules.jsonserialize@1.0.0
- com.unity.modules.assetbundle
- com.unity.modules.audio@1.0.0
- com.unity.modules.physics@1.0.0
- GameAccessibilityOptions
- com.unity.modules.imageconversion
- dependencies
- SimulationMapTests
- Bacterium
- Text
- dependencies
- packages-lock.json
- com.unity.modules.unitywebrequest@1.0.0
- WanderDirectionSelectorTests
- com.unity.ext.nunit
- com.unity.modules.imgui@1.0.0
- BacteriaSim.Update
- com.unity.modules.uielements@1.0.0
- SettingsStoreTests
- BacteriaEnergySystemTests
- UIKeyboardNavigation.EnsureEventSystem
- BacteriumAiTimingTests
- com.unity.modules.physicscore2d@1.0.0
- chisle_audit.py
- com.unity.modules.particlesystem
- GameLogger
- audit-a11y.sh
- quality-gate.mjs
- idea-refine.sh

## God Nodes (most connected - your core abstractions)
1. `BacteriaSim` - 62 edges
2. `StartScreen` - 61 edges
3. `Bacterium` - 60 edges
4. `SimulationWorldFactory` - 35 edges
5. `BenchmarkRun` - 32 edges
6. `BacteriaInspectionSystem` - 28 edges
7. `BacteriaPhysics` - 26 edges
8. `InspectionView` - 26 edges
9. `SimulationMap` - 24 edges
10. `SimulationSettings` - 23 edges

## Surprising Connections (you probably didn't know these)
- `BenchmarkRun` --calls--> `BenchmarkResult`  [INFERRED]
  Assets/Scripts/BenchmarkRun.cs → Assets/Scripts/Settings/BenchmarkResult.cs
- `BenchmarkRun` --calls--> `FrameStatistics`  [INFERRED]
  Assets/Scripts/BenchmarkRun.cs → Assets/Scripts/Settings/FrameStatistics.cs
- `BacteriaDivision` --references--> `IBacteriaPhysics`  [EXTRACTED]
  Assets/Scripts/BacteriaDivision.cs → Assets/Scripts/IBacteriaPhysics.cs
- `BacteriaInspectionSystem` --references--> `Bacterium`  [EXTRACTED]
  Assets/Scripts/BacteriaInspectionSystem.cs → Assets/Scripts/BacteriaSim.Models.cs
- `BacteriaInspectionSystem` --references--> `Food`  [EXTRACTED]
  Assets/Scripts/BacteriaInspectionSystem.cs → Assets/Scripts/BacteriaSim.Models.cs

## Import Cycles
- None detected.

## Communities (66 total, 30 thin omitted)

### Community 0 - "BacteriaInspectionSystem"
Cohesion: 0.11
Nodes (13): BacteriaInspectionSystem, CanAct, Following, inspectedBacterium, InspectedBacterium, Target, Bacterium, Food (+5 more)

### Community 1 - "unityengine"
Cohesion: 0.06
Nodes (5): BacteriaCombat, BacteriaPhysicsAgent, IBacteriaCombat, IBacteriaDivision, VisualTokens

### Community 2 - "SimulationWorldFactory"
Cohesion: 0.07
Nodes (11): InteractionTests, BacteriaRenderSystem, SimulationWorldFactory, CellSprites, CellsRoot, CoreSprite, DotSprite, FoodColors (+3 more)

### Community 3 - "CellEffects"
Cohesion: 0.16
Nodes (9): CellEffects, Effect, Kind, Bridge, Eat, Shell, Shock, Spark (+1 more)

### Community 5 - "BacteriaPhysics"
Cohesion: 0.07
Nodes (22): BacteriaPhysics, BacteriaLayer, BattleDamageCooldown, BattleImpulse, BoundsLayer, BoundsWallThickness, CellRadius, DamageFlashDuration (+14 more)

### Community 6 - "PlaybackHint"
Cohesion: 0.10
Nodes (4): HistoryScrollFocus, BenchmarkSpeedPicker, FoodPhysicsAgent, PlaybackHint

### Community 8 - "StartScreen"
Cohesion: 0.09
Nodes (20): StartScreen, BenchmarkSpeed, EnemyDivisionChance, EnemyEnergyCapacity, EnemySearchRadius, EnemySpeed, EnemyStartCount, FoodEnergy (+12 more)

### Community 11 - "BenchmarkRun"
Cohesion: 0.11
Nodes (12): BenchmarkRun, Baseline, Births, Bodies, Done, HistoryWarning, Invalid, Physics (+4 more)

### Community 12 - "SimulationSettings"
Cohesion: 0.09
Nodes (17): SettingsStore, SimulationSettings, EnemyDivisionChance, EnemyEnergyCapacity, EnemySearchRadius, EnemySpeed, EnemyStartCount, FoodEnergy (+9 more)

### Community 13 - "manifest.json"
Cohesion: 0.05
Nodes (57): dependencies, com.demigiant.dotween@https://github.com/nikunjkareliya/com..., com.unity.modules.accessibility@1.0.0, com.unity.modules.adaptiveperformance@1.0.0, com.unity.modules.animation@1.0.0, com.unity.modules.assetbundle@1.0.0, com.unity.modules.audio@1.0.0, com.unity.modules.imageconversion@1.0.0 (+49 more)

### Community 14 - "BacteriaSim.Models.cs"
Cohesion: 0.22
Nodes (8): CombatPolicy, Fight, Flee, Situational, UpgradeType, EnergyCapacity, FoodSearch, Speed

### Community 16 - "BuildScript.cs"
Cohesion: 0.13
Nodes (4): BuildScript, BumpVersionOnBuild, callbackOrder, BuildVersion

### Community 17 - "Food"
Cohesion: 0.12
Nodes (4): BacteriaDebugGizmos, BacteriaFeedingSystem, BenchmarkPhysics, BalanceConfig

### Community 18 - "BacteriumStatus"
Cohesion: 0.20
Nodes (8): BacteriumStatus, Attacking, Dividing, Dying, Fleeing, Moving, BacteriumStatusLabels, BacteriumStatusResolver

### Community 19 - "BacteriaSimulationSpeedSystem"
Cohesion: 0.17
Nodes (7): BacteriaSimulationSpeedSystem, Multiplier, Paused, BacteriaSimulationSpeedState, Multiplier, Paused, TimeScale

### Community 22 - "BenchmarkRun.Finish"
Cohesion: 0.24
Nodes (3): BenchmarkHistoryStore, LastSpeed, BenchmarkProfile

### Community 24 - "FrameStatistics"
Cohesion: 0.18
Nodes (6): FrameStatistics, AverageFps, Count, MaxFps, MinFps, Seconds

### Community 27 - "List"
Cohesion: 0.05
Nodes (21): BacteriaMovement, TargetEnemyCacheDuration, WanderTimerMax, WanderTimerMin, WorldBoundaryMargin, BacteriaFoodSystem, InsetBounds, WorldBounds (+13 more)

### Community 29 - "Type"
Cohesion: 0.07
Nodes (8): BacteriaCombatTests, BacteriaFeedingSystemTests, BacteriaMovementTests, BacteriaVisualTimerTests, CellType, BuildVersionTests, MovementAccelerationTests, SimulationPlaybackTests

### Community 31 - "LivingBackground"
Cohesion: 0.17
Nodes (7): BacteriumPoolTests, LivingBackground, Shape, Dust, Haze, Rod, Strand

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
Cohesion: 0.14
Nodes (9): GameAccessibilityOptions, ColourPalette, Default, Deuteranopia, HighContrast, Protanopia, Tritanopia, Current (+1 more)

### Community 40 - "com.unity.modules.imageconversion"
Cohesion: 0.12
Nodes (16): dependencies, depth, source, version, dependencies, depth, source, version (+8 more)

### Community 41 - "dependencies"
Cohesion: 0.13
Nodes (15): dependencies, depth, source, version, depth, source, version, dependencies (+7 more)

### Community 44 - "Bacterium"
Cohesion: 0.12
Nodes (7): BacteriaDivision, Bacterium, AnimState, Dividing, Dying, None, VisualPosition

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
- **136 isolated node(s):** `None`, `Food`, `Bacterium`, `Following`, `InspectedBacterium` (+131 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 329 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **30 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `StartScreen` connect `StartScreen` to `unityengine`, `SimulationWorldFactory`, `BenchmarkResultsView.ShowHistory`, `PlaybackHint`, `RectTransform`, `BacteriaEnergySystem`, `SimulationSettings`, `InspectionView`, `Transform`, `List`, `BacteriaSim.Update`?**
  _High betweenness centrality (0.074) - this node is a cross-community bridge._
- **What connects `None`, `Food`, `Bacterium` to the rest of the system?**
  _136 weakly-connected nodes found - possible missing edges._
- **Should `BacteriaInspectionSystem` be split into smaller, more focused modules?**
  _Cohesion score 0.10846560846560846 - nodes in this community are weakly interconnected._
- **Why does `BacteriaSim` connect `BacteriaSim` to `BacteriaInspectionSystem`, `unityengine`, `CellEffects`, `BenchmarkResultsView.ShowHistory`, `BacteriaPhysics`, `PlaybackHint`, `BacteriaEnergySystem`, `BenchmarkRun`, `Food`, `InspectionView`, `Transform`, `List`, `LivingBackground`, `Bacterium`, `BacteriaSim.Update`, `GameLogger`?**
  _High betweenness centrality (0.070) - this node is a cross-community bridge._
- **Should `unityengine` be split into smaller, more focused modules?**
  _Cohesion score 0.06376811594202898 - nodes in this community are weakly interconnected._
- **Why does `Bacterium` connect `Bacterium` to `BacteriaInspectionSystem`, `unityengine`, `CellEffects`, `BacteriaPhysics`, `PlaybackHint`, `BacteriaEnergySystem`, `BacteriaSim.Models.cs`, `BacteriumStatus`, `InspectionView`, `BacteriaSim`, `List`, `BacteriaSim.Update`, `GameLogger`?**
  _High betweenness centrality (0.063) - this node is a cross-community bridge._
- **Should `SimulationWorldFactory` be split into smaller, more focused modules?**
  _Cohesion score 0.06938775510204082 - nodes in this community are weakly interconnected._