# Graph Report - Game  (2027-01-02)

## Corpus Check
- 93 files · ~168,721 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 144 file(s) not represented in the graph (top: .meta 105, .asset 31, .asmdef 4)
- WARNING: 144 of 355 files seen (41%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 1375 nodes · 3320 edges · 88 communities (42 shown, 46 thin omitted)
- Extraction: 94% EXTRACTED · 6% INFERRED · 0% AMBIGUOUS · INFERRED: 204 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `9c78f4c9`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- FoodVariantTests
- unityengine
- BacteriaInspectionSystem
- BacteriumPoolTests
- BacteriaSimulationSpeedSystem
- BacteriaPhysics
- PlaybackHint
- BacteriaSim.Awake
- StartScreen
- TestCase
- GameLogger
- BenchmarkRun
- SpriteRenderer
- manifest.json
- Text
- List
- BuildScript.cs
- BacteriaInspectionSystem
- CellEffects
- List
- Test
- SimulationWorldFactory
- SimulationRandom.Range
- BacteriaFoodSystem
- BacteriaVisualTimerTests
- SimulationSettings
- SimulationMapTests
- SimulationMap
- IBacteriaPhysics
- BacteriaVisionTests
- FoodMap
- BacteriaCombatTests
- SporeSystem
- com.unity.modules.jsonserialize@1.0.0
- BenchmarkResultsView.ShowHistory
- Sprite
- com.unity.modules.assetbundle
- com.unity.modules.audio@1.0.0
- com.unity.modules.physics@1.0.0
- GameAccessibilityOptions
- com.unity.modules.imageconversion
- dependencies
- WanderDirectionSelectorTests
- BenchmarkHistory
- Bacterium
- Transform
- BacteriaSim
- dependencies
- packages-lock.json
- com.unity.modules.unitywebrequest@1.0.0
- SimulationRandom
- com.unity.ext.nunit
- com.unity.modules.imgui@1.0.0
- BacteriaDebugGizmos.Draw
- com.unity.modules.uielements@1.0.0
- BacteriaSimulationSpeedStateTests
- BacteriumStatus
- BacteriumAiTimingTests
- CulturePreview
- AnimState
- com.unity.modules.physicscore2d@1.0.0
- Rect
- chisle_audit.py
- RectTransform
- com.unity.modules.particlesystem
- Vector2
- BacteriaSim.UpdateBacteria
- BacteriaCameraController
- audit-a11y.sh
- quality-gate.mjs
- idea-refine.sh
- FrameStatistics
- InterfaceTests
- BacteriaCombat.HandleCollision
- BacteriaSim.ApplyStartScreenSettings
- BenchmarkResult
- DominanceView
- UIKeyboardNavigation.EnsureEventSystem
- CellContrastTests

## God Nodes (most connected - your core abstractions)
1. `Bacterium` - 110 edges
2. `StartScreen` - 75 edges
3. `BacteriaSim` - 70 edges
4. `Food` - 36 edges
5. `BacteriaFoodSystem` - 35 edges
6. `SimulationWorldFactory` - 33 edges
7. `BenchmarkRun` - 32 edges
8. `BacteriaVisionTests` - 31 edges
9. `InspectionView` - 27 edges
10. `BacteriaInspectionSystem` - 27 edges

## Surprising Connections (you probably didn't know these)
- `BacteriaSim` --references--> `DominanceView`  [EXTRACTED]
  Assets/Scripts/BacteriaSim.cs → Assets/Scripts/DominanceView.cs
- `BacteriaRenderSystem` --references--> `BalanceConfig`  [EXTRACTED]
  Assets/Scripts/BacteriaSim.Rendering.cs → Assets/Scripts/BalanceConfig.cs
- `BacteriaInspectionSystem` --references--> `InspectionView`  [EXTRACTED]
  Assets/Scripts/BacteriaInspectionSystem.cs → Assets/Scripts/InspectionView.cs
- `BacteriaFeedingSystem` --references--> `Bacterium`  [EXTRACTED]
  Assets/Scripts/BacteriaFeedingSystem.cs → Assets/Scripts/BacteriaSim.Models.cs
- `BacteriaFeedingSystem` --references--> `BalanceConfig`  [EXTRACTED]
  Assets/Scripts/BacteriaFeedingSystem.cs → Assets/Scripts/BalanceConfig.cs

## Import Cycles
- None detected.

## Communities (88 total, 46 thin omitted)

### Community 1 - "unityengine"
Cohesion: 0.06
Nodes (9): CombatPolicy, Fight, Flee, Situational, UpgradeType, EnergyCapacity, FoodSearch, Speed (+1 more)

### Community 2 - "BacteriaInspectionSystem"
Cohesion: 0.15
Nodes (8): BacteriaInspectionSystem, CanAct, Following, InspectedBacterium, Target, Bacterium, Food, None

### Community 4 - "BacteriaSimulationSpeedSystem"
Cohesion: 0.18
Nodes (7): BacteriaSimulationSpeedSystem, Multiplier, Paused, BacteriaSimulationSpeedState, Multiplier, Paused, TimeScale

### Community 5 - "BacteriaPhysics"
Cohesion: 0.14
Nodes (10): BacteriaPhysics, BacteriaLayer, BattleDamageCooldown, BattleImpulse, BoundsLayer, BoundsWallThickness, CellRadius, DamageFlashDuration (+2 more)

### Community 6 - "PlaybackHint"
Cohesion: 0.06
Nodes (7): HistoryScrollFocus, BenchmarkSpeedPicker, IBacteriaCombat, MutationSlider, BacteriaPhysicsAgent, FoodPhysicsAgent, PlaybackHint

### Community 8 - "StartScreen"
Cohesion: 0.07
Nodes (23): StartScreen, BenchmarkSpeed, EnemyDivisionChance, EnemyEnergyCapacity, EnemyMutations, EnemySearchRadius, EnemySpeed, EnemyStartCount (+15 more)

### Community 9 - "TestCase"
Cohesion: 0.11
Nodes (5): DivisionCost, BacteriaEnergySystem, BacteriaEnergySystemTests, BuildVersionTests, MovementAccelerationTests

### Community 11 - "BenchmarkRun"
Cohesion: 0.11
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

### Community 18 - "CellEffects"
Cohesion: 0.16
Nodes (9): CellEffects, Effect, Kind, Bridge, Eat, Shell, Shock, Spark (+1 more)

### Community 19 - "List"
Cohesion: 0.27
Nodes (6): LivingBackground, Shape, Dust, Haze, Rod, Strand

### Community 21 - "SimulationWorldFactory"
Cohesion: 0.16
Nodes (8): SimulationWorldFactory, CellSprites, CellsRoot, CoreSprite, DotSprite, FoodColors, FoodSprites, FoodsRoot

### Community 23 - "BacteriaFoodSystem"
Cohesion: 0.20
Nodes (3): BacteriaFoodSystem, PatchSize, WorldBounds

### Community 25 - "SimulationSettings"
Cohesion: 0.07
Nodes (20): BenchmarkProfile, SettingsStore, SimulationSettings, EnemyDivisionChance, EnemyEnergyCapacity, EnemyMutations, EnemySearchRadius, EnemySpeed (+12 more)

### Community 27 - "SimulationMap"
Cohesion: 0.16
Nodes (6): InsetBounds, SimulationMap, Bounds, PlayableBounds, Size, SpawnArea

### Community 28 - "IBacteriaPhysics"
Cohesion: 0.15
Nodes (10): IBacteriaPhysics, BacteriaLayer, BattleDamageCooldown, BattleImpulse, BoundsLayer, BoundsWallThickness, CellRadius, DamageFlashDuration (+2 more)

### Community 29 - "BacteriaVisionTests"
Cohesion: 0.11
Nodes (5): BacteriaFeedingSystemTests, BacteriaMovementTests, BacteriaVisionTests, IsolatedVisionTests, SimulationPlaybackTests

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

### Community 43 - "BenchmarkHistory"
Cohesion: 0.21
Nodes (4): BenchmarkHistoryStore, LastSpeed, BenchmarkHistory, Latest

### Community 44 - "Bacterium"
Cohesion: 0.10
Nodes (13): Bacterium, CanDivide, EffectiveRadius, EffectiveSpeed, EnergyFraction, FatBonus, PermanentTraits, SavingEnergy (+5 more)

### Community 47 - "dependencies"
Cohesion: 0.15
Nodes (13): dependencies, depth, source, version, dependencies, depth, source, version (+5 more)

### Community 48 - "packages-lock.json"
Cohesion: 0.17
Nodes (11): dependencies, depth, hash, source, version, depth, source, version (+3 more)

### Community 49 - "com.unity.modules.unitywebrequest@1.0.0"
Cohesion: 0.17
Nodes (12): dependencies, depth, source, version, dependencies, depth, source, version (+4 more)

### Community 50 - "SimulationRandom"
Cohesion: 0.20
Nodes (4): IBacteriaMovement, WanderTimerMax, WanderTimerMin, WorldBoundaryMargin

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
Cohesion: 0.19
Nodes (8): BacteriumStatus, Attacking, Dividing, Dying, Fleeing, Moving, BacteriumStatusLabels, BacteriumStatusResolver

### Community 59 - "AnimState"
Cohesion: 0.50
Nodes (4): AnimState, Dividing, Dying, None

### Community 60 - "com.unity.modules.physicscore2d@1.0.0"
Cohesion: 0.29
Nodes (7): dependencies, dependencies, depth, source, version, com.unity.modules.physicscore2d@1.0.0, com.unity.modules.physicscore2d

### Community 62 - "Rect"
Cohesion: 0.33
Nodes (4): BacteriaMovement, WanderTimerMax, WanderTimerMin, WorldBoundaryMargin

### Community 65 - "com.unity.modules.particlesystem"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.particlesystem

### Community 76 - "FrameStatistics"
Cohesion: 0.18
Nodes (6): FrameStatistics, AverageFps, Count, MaxFps, MinFps, Seconds

## Knowledge Gaps
- **150 isolated node(s):** `Fight`, `Flee`, `Situational`, `EnergyCapacity`, `FoodSearch` (+145 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 352 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **46 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Bacterium` connect `Bacterium` to `unityengine`, `BacteriaInspectionSystem`, `BacteriaPhysics`, `PlaybackHint`, `BacteriaSim.Awake`, `TestCase`, `GameLogger`, `BenchmarkRun`, `SpriteRenderer`, `Text`, `List`, `BacteriaInspectionSystem`, `CellEffects`, `BacteriaFoodSystem`, `IBacteriaPhysics`, `SporeSystem`, `BenchmarkResultsView.ShowHistory`, `SimulationRandom`, `BacteriaDebugGizmos.Draw`, `BacteriumStatus`, `AnimState`, `Rect`, `Vector2`, `BacteriaSim.UpdateBacteria`, `BacteriaCombat.HandleCollision`, `Bacterium`, `BacteriaSim.CreateBacterium`?**
  _High betweenness centrality (0.094) - this node is a cross-community bridge._
- **What connects `Fight`, `Flee`, `Situational` to the rest of the system?**
  _150 weakly-connected nodes found - possible missing edges._
- **Should `unityengine` be split into smaller, more focused modules?**
  _Cohesion score 0.05842259006815969 - nodes in this community are weakly interconnected._
- **Why does `StartScreen` connect `StartScreen` to `unityengine`, `PlaybackHint`, `Text`, `BenchmarkResultsView.ShowHistory`, `Bacterium`, `Transform`, `CulturePreview`, `RectTransform`, `Vector2`, `CulturePreview.Bind`?**
  _High betweenness centrality (0.077) - this node is a cross-community bridge._
- **Should `BacteriaPhysics` be split into smaller, more focused modules?**
  _Cohesion score 0.14166666666666666 - nodes in this community are weakly interconnected._
- **Why does `BacteriaSim` connect `BacteriaSim` to `unityengine`, `PlaybackHint`, `BacteriaSim.Awake`, `BenchmarkRun`, `SpriteRenderer`, `Text`, `List`, `BacteriaFoodSystem`, `IBacteriaPhysics`, `FoodMap`, `Sprite`, `Bacterium`, `Transform`, `SimulationRandom`, `BacteriaDebugGizmos.Draw`, `BacteriaSim.Update`, `BacteriaSim.UpdateBacteria`, `BacteriaCameraController`, `BacteriaCombat.HandleCollision`, `Bacterium`, `BacteriaSim.ApplyStartScreenSettings`, `BacteriaSim.CreateBacterium`, `DominanceView`, `BacteriaSim.OnDestroy`, `CulturePreview.Bind`?**
  _High betweenness centrality (0.068) - this node is a cross-community bridge._
- **Should `PlaybackHint` be split into smaller, more focused modules?**
  _Cohesion score 0.0647342995169082 - nodes in this community are weakly interconnected._