# Graph Report - Game  (2026-12-27)

## Corpus Check
- 85 files · ~154,350 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 136 file(s) not represented in the graph (top: .meta 97, .asset 31, .asmdef 4)
- WARNING: 136 of 324 files seen (42%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 1181 nodes · 2664 edges · 74 communities (34 shown, 40 thin omitted)
- Extraction: 94% EXTRACTED · 6% INFERRED · 0% AMBIGUOUS · INFERRED: 158 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `ff4c1482`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- SimulationMap
- unityengine
- SimulationWorldFactory
- BacteriaFoodSystem
- BenchmarkResultsView.ShowHistory
- BacteriaPhysics
- PlaybackHint
- Bacterium
- StartScreen
- CellEffects
- BacteriaSimulationSpeedStateTests
- BenchmarkRun
- SimulationSettings
- manifest.json
- GameLogger
- BacteriaCameraController
- BuildScript.cs
- Food
- BacteriaInspectionSystem
- BacteriaSimulationSpeedSystem
- Test
- InspectionView
- BenchmarkRun.Finish
- FrameStatistics
- BacteriaSim
- BenchmarkResult
- Vector2
- BenchmarkHistory
- MovementAccelerationTests
- FoodVariantTests
- LivingBackground
- Sprite
- com.unity.modules.jsonserialize@1.0.0
- Vector2
- BacteriaSim.UpdateBacteria
- com.unity.modules.assetbundle
- com.unity.modules.audio@1.0.0
- com.unity.modules.physics@1.0.0
- GameAccessibilityOptions
- com.unity.modules.imageconversion
- dependencies
- BacteriaCombatTests
- SimulationMapTests
- BacteriaSim.StartSimulation
- Text
- BacteriaVisualTimerTests
- dependencies
- packages-lock.json
- com.unity.modules.unitywebrequest@1.0.0
- WanderDirectionSelectorTests
- com.unity.ext.nunit
- com.unity.modules.imgui@1.0.0
- com.unity.modules.uielements@1.0.0
- SimulationPlaybackTests
- SettingsStoreTests
- BacteriaEnergySystemTests
- UIKeyboardNavigation.EnsureEventSystem
- BacteriumAiTimingTests
- com.unity.modules.physicscore2d@1.0.0
- SimulationRandom
- Type
- chisle_audit.py
- BacteriaMovementTests
- com.unity.modules.particlesystem
- audit-a11y.sh
- quality-gate.mjs
- idea-refine.sh

## God Nodes (most connected - your core abstractions)
1. `Bacterium` - 71 edges
2. `StartScreen` - 61 edges
3. `BacteriaSim` - 60 edges
4. `SimulationWorldFactory` - 35 edges
5. `BenchmarkRun` - 32 edges
6. `Food` - 32 edges
7. `InspectionView` - 27 edges
8. `BacteriaPhysics` - 25 edges
9. `BacteriaFoodSystem` - 25 edges
10. `SimulationMap` - 24 edges

## Surprising Connections (you probably didn't know these)
- `BenchmarkRun` --calls--> `BenchmarkResult`  [INFERRED]
  Assets/Scripts/BenchmarkRun.cs → Assets/Scripts/Settings/BenchmarkResult.cs
- `BenchmarkRun` --calls--> `FrameStatistics`  [INFERRED]
  Assets/Scripts/BenchmarkRun.cs → Assets/Scripts/Settings/FrameStatistics.cs
- `BacteriaSim` --references--> `IBacteriaPhysics`  [EXTRACTED]
  Assets/Scripts/BacteriaSim.cs → Assets/Scripts/IBacteriaPhysics.cs
- `BacteriaCameraController` --references--> `SimulationMap`  [EXTRACTED]
  Assets/Scripts/BacteriaSim.Camera.cs → Assets/Scripts/SimulationMap.cs
- `BacteriaFoodSystem` --references--> `SimulationMap`  [EXTRACTED]
  Assets/Scripts/BacteriaSim.Food.cs → Assets/Scripts/SimulationMap.cs

## Import Cycles
- None detected.

## Communities (74 total, 40 thin omitted)

### Community 0 - "SimulationMap"
Cohesion: 0.26
Nodes (4): SimulationMap, Bounds, Size, SpawnArea

### Community 1 - "unityengine"
Cohesion: 0.06
Nodes (10): BuildVersionTests, CombatPolicy, Fight, Flee, Situational, UpgradeType, EnergyCapacity, FoodSearch (+2 more)

### Community 2 - "SimulationWorldFactory"
Cohesion: 0.12
Nodes (8): SimulationWorldFactory, CellSprites, CellsRoot, CoreSprite, DotSprite, FoodColors, FoodSprites, FoodsRoot

### Community 5 - "BacteriaPhysics"
Cohesion: 0.05
Nodes (24): BacteriaDivision, BacteriaPhysics, BacteriaLayer, BattleDamageCooldown, BattleImpulse, BoundsLayer, BoundsWallThickness, CellRadius (+16 more)

### Community 6 - "PlaybackHint"
Cohesion: 0.11
Nodes (3): HistoryScrollFocus, BenchmarkSpeedPicker, PlaybackHint

### Community 7 - "Bacterium"
Cohesion: 0.14
Nodes (8): BacteriaDebugGizmos, Bacterium, AnimState, Dividing, Dying, None, VisualPosition, IBacteriaDivision

### Community 8 - "StartScreen"
Cohesion: 0.09
Nodes (20): StartScreen, BenchmarkSpeed, EnemyDivisionChance, EnemyEnergyCapacity, EnemySearchRadius, EnemySpeed, EnemyStartCount, FoodEnergy (+12 more)

### Community 9 - "CellEffects"
Cohesion: 0.16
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

### Community 16 - "BuildScript.cs"
Cohesion: 0.13
Nodes (4): BuildScript, BumpVersionOnBuild, callbackOrder, BuildVersion

### Community 17 - "Food"
Cohesion: 0.22
Nodes (5): BacteriaFeedingSystem, BenchmarkPhysics, Food, SpriteIndex, FoodPhysicsAgent

### Community 18 - "BacteriaInspectionSystem"
Cohesion: 0.06
Nodes (18): BacteriaInspectionSystem, CanAct, Following, InspectedBacterium, Target, Bacterium, Food, None (+10 more)

### Community 19 - "BacteriaSimulationSpeedSystem"
Cohesion: 0.12
Nodes (8): BacteriaSimulationSpeedSystem, Multiplier, Paused, BacteriaSimulationSpeedState, Multiplier, Paused, TimeScale, UISprites

### Community 22 - "BenchmarkRun.Finish"
Cohesion: 0.24
Nodes (3): BenchmarkHistoryStore, LastSpeed, BenchmarkProfile

### Community 24 - "FrameStatistics"
Cohesion: 0.18
Nodes (6): FrameStatistics, AverageFps, Count, MaxFps, MinFps, Seconds

### Community 27 - "Vector2"
Cohesion: 0.14
Nodes (10): BacteriaMovement, TargetEnemyCacheDuration, WanderTimerMax, WanderTimerMin, WorldBoundaryMargin, IBacteriaMovement, TargetEnemyCacheDuration, WanderTimerMax (+2 more)

### Community 31 - "LivingBackground"
Cohesion: 0.22
Nodes (6): LivingBackground, Shape, Dust, Haze, Rod, Strand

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
- **134 isolated node(s):** `BacteriaLayer`, `FoodLayer`, `BoundsLayer`, `CellRadius`, `BoundsWallThickness` (+129 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 328 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **40 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `StartScreen` connect `StartScreen` to `unityengine`, `SimulationWorldFactory`, `BenchmarkResultsView.ShowHistory`, `PlaybackHint`, `SimulationSettings`, `InspectionView`, `Transform`, `Vector2`, `BacteriaSim.Update`, `UIKeyboardNavigation.EnsureEventSystem`?**
  _High betweenness centrality (0.080) - this node is a cross-community bridge._
- **What connects `BacteriaLayer`, `FoodLayer`, `BoundsLayer` to the rest of the system?**
  _134 weakly-connected nodes found - possible missing edges._
- **Should `unityengine` be split into smaller, more focused modules?**
  _Cohesion score 0.05570745044429255 - nodes in this community are weakly interconnected._
- **Why does `Bacterium` connect `Bacterium` to `unityengine`, `BacteriaFoodSystem`, `BacteriaPhysics`, `PlaybackHint`, `CellEffects`, `GameLogger`, `Food`, `BacteriaInspectionSystem`, `InspectionView`, `Vector2`, `Sprite`, `Vector2`, `BacteriaSim.UpdateBacteria`, `SimulationRandom`?**
  _High betweenness centrality (0.078) - this node is a cross-community bridge._
- **Should `SimulationWorldFactory` be split into smaller, more focused modules?**
  _Cohesion score 0.1168091168091168 - nodes in this community are weakly interconnected._
- **Why does `BacteriaSim` connect `BacteriaSim` to `unityengine`, `SimulationWorldFactory`, `BacteriaFoodSystem`, `BenchmarkResultsView.ShowHistory`, `BacteriaPhysics`, `PlaybackHint`, `Bacterium`, `CellEffects`, `BenchmarkRun`, `BacteriaInspectionSystem`, `InspectionView`, `Vector2`, `LivingBackground`, `BacteriaSim.UpdateBacteria`, `BacteriaSim.StartSimulation`, `BacteriaSim.Update`, `BacteriaSim.PerformRestart`?**
  _High betweenness centrality (0.075) - this node is a cross-community bridge._
- **Should `BacteriaPhysics` be split into smaller, more focused modules?**
  _Cohesion score 0.0518326545723806 - nodes in this community are weakly interconnected._