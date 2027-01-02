# Graph Report - Game  (2027-01-02)

## Corpus Check
- 92 files · ~167,892 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 143 file(s) not represented in the graph (top: .meta 104, .asset 31, .asmdef 4)
- WARNING: 143 of 353 files seen (41%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 1365 nodes · 3273 edges · 78 communities (43 shown, 35 thin omitted)
- Extraction: 94% EXTRACTED · 6% INFERRED · 0% AMBIGUOUS · INFERRED: 199 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `9d9463d0`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- BacteriaSim.Awake
- unityengine
- BacteriaInspectionSystem
- SpriteRenderer
- Rect
- BacteriaPhysics
- PlaybackHint
- BacteriaSim.Awake
- StartScreen
- SimulationRandom
- GameLogger
- BenchmarkRun
- BacteriaSim.Awake
- manifest.json
- Text
- List
- BuildScript.cs
- BacteriaInspectionSystem
- CellEffects
- UIKeyboardNavigation.EnsureEventSystem
- Test
- SimulationWorldFactory
- FrameStatistics
- SimulationSettings
- LivingBackground
- SimulationMap
- IBacteriaPhysics
- BacteriaVisionTests
- BenchmarkHistory
- Vector2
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
- BacteriaSim.UpdateBacteria
- com.unity.ext.nunit
- com.unity.modules.imgui@1.0.0
- BacteriaSim.Divide
- com.unity.modules.uielements@1.0.0
- BacteriumStatus
- FoodMap
- CulturePreview
- Kind
- com.unity.modules.physicscore2d@1.0.0
- Sprite
- SimulationRandom
- chisle_audit.py
- RectTransform
- com.unity.modules.particlesystem
- BacteriaDebugGizmos.Draw
- BacteriaVisualTimerTests
- audit-a11y.sh
- quality-gate.mjs
- idea-refine.sh
- AnimState
- SimulationPlaybackTests

## God Nodes (most connected - your core abstractions)
1. `Bacterium` - 110 edges
2. `StartScreen` - 71 edges
3. `BacteriaSim` - 70 edges
4. `Food` - 36 edges
5. `BacteriaFoodSystem` - 35 edges
6. `SimulationWorldFactory` - 33 edges
7. `BenchmarkRun` - 32 edges
8. `BacteriaVisionTests` - 31 edges
9. `InspectionView` - 27 edges
10. `BacteriaInspectionSystem` - 27 edges

## Surprising Connections (you probably didn't know these)
- `BacteriaSim` --references--> `BacteriaCameraController`  [EXTRACTED]
  Assets/Scripts/BacteriaSim.cs → Assets/Scripts/BacteriaSim.Camera.cs
- `SporeSystem` --references--> `BacteriaFoodSystem`  [EXTRACTED]
  Assets/Scripts/SporeSystem.cs → Assets/Scripts/BacteriaSim.Food.cs
- `SporeSystem` --references--> `Bacterium`  [EXTRACTED]
  Assets/Scripts/SporeSystem.cs → Assets/Scripts/BacteriaSim.Models.cs
- `SporeSystem` --references--> `Food`  [EXTRACTED]
  Assets/Scripts/SporeSystem.cs → Assets/Scripts/BacteriaSim.Models.cs
- `BacteriaInspectionSystem` --references--> `InspectionView`  [EXTRACTED]
  Assets/Scripts/BacteriaInspectionSystem.cs → Assets/Scripts/InspectionView.cs

## Import Cycles
- None detected.

## Communities (78 total, 35 thin omitted)

### Community 0 - "BacteriaSim.Awake"
Cohesion: 0.22
Nodes (3): BalanceConfig, SporeSystem, Spore

### Community 1 - "unityengine"
Cohesion: 0.06
Nodes (14): CombatPolicy, Fight, Flee, Situational, UpgradeType, EnergyCapacity, FoodSearch, Speed (+6 more)

### Community 2 - "BacteriaInspectionSystem"
Cohesion: 0.14
Nodes (8): BacteriaInspectionSystem, CanAct, Following, InspectedBacterium, Target, Bacterium, Food, None

### Community 4 - "Rect"
Cohesion: 0.26
Nodes (4): BacteriaMovement, WanderTimerMax, WanderTimerMin, WorldBoundaryMargin

### Community 5 - "BacteriaPhysics"
Cohesion: 0.13
Nodes (10): BacteriaPhysics, BacteriaLayer, BattleDamageCooldown, BattleImpulse, BoundsLayer, BoundsWallThickness, CellRadius, DamageFlashDuration (+2 more)

### Community 6 - "PlaybackHint"
Cohesion: 0.06
Nodes (11): MutationSlider, BacteriaSimulationSpeedSystem, Multiplier, Paused, BenchmarkSpeedPicker, FoodPhysicsAgent, PlaybackHint, BacteriaSimulationSpeedState (+3 more)

### Community 8 - "StartScreen"
Cohesion: 0.06
Nodes (23): StartScreen, BenchmarkSpeed, EnemyDivisionChance, EnemyEnergyCapacity, EnemyMutations, EnemySearchRadius, EnemySpeed, EnemyStartCount (+15 more)

### Community 9 - "SimulationRandom"
Cohesion: 0.13
Nodes (3): BacteriaCombat, IBacteriaCombat, BacteriaPhysicsAgent

### Community 11 - "BenchmarkRun"
Cohesion: 0.12
Nodes (12): BenchmarkRun, Baseline, Births, Bodies, Done, HistoryWarning, Invalid, Physics (+4 more)

### Community 13 - "manifest.json"
Cohesion: 0.05
Nodes (57): dependencies, com.demigiant.dotween@https://github.com/nikunjkareliya/com..., com.unity.modules.accessibility@1.0.0, com.unity.modules.adaptiveperformance@1.0.0, com.unity.modules.animation@1.0.0, com.unity.modules.assetbundle@1.0.0, com.unity.modules.audio@1.0.0, com.unity.modules.imageconversion@1.0.0 (+49 more)

### Community 15 - "List"
Cohesion: 0.23
Nodes (4): BacteriaFeedingSystem, BenchmarkPhysics, Food, SpriteIndex

### Community 16 - "BuildScript.cs"
Cohesion: 0.13
Nodes (4): BuildScript, BumpVersionOnBuild, callbackOrder, BuildVersion

### Community 17 - "BacteriaInspectionSystem"
Cohesion: 0.11
Nodes (11): inspectedBacterium, Pursuer, targetEnemy, BacteriumRef, Expired, Value, BacteriaVision, BacteriumSight (+3 more)

### Community 20 - "Test"
Cohesion: 0.05
Nodes (8): BacteriaSimulationSpeedStateTests, BacteriumAiTimingTests, BacteriumStatusTests, BenchmarkTests, CellContrastTests, FoodVariantTests, SimulationMapTests, WanderDirectionSelectorTests

### Community 21 - "SimulationWorldFactory"
Cohesion: 0.13
Nodes (8): SimulationWorldFactory, CellSprites, CellsRoot, CoreSprite, DotSprite, FoodColors, FoodSprites, FoodsRoot

### Community 22 - "FrameStatistics"
Cohesion: 0.17
Nodes (6): FrameStatistics, AverageFps, Count, MaxFps, MinFps, Seconds

### Community 25 - "SimulationSettings"
Cohesion: 0.07
Nodes (20): BenchmarkProfile, SettingsStore, SimulationSettings, EnemyDivisionChance, EnemyEnergyCapacity, EnemyMutations, EnemySearchRadius, EnemySpeed (+12 more)

### Community 26 - "LivingBackground"
Cohesion: 0.27
Nodes (6): LivingBackground, Shape, Dust, Haze, Rod, Strand

### Community 27 - "SimulationMap"
Cohesion: 0.16
Nodes (6): InsetBounds, SimulationMap, Bounds, PlayableBounds, Size, SpawnArea

### Community 28 - "IBacteriaPhysics"
Cohesion: 0.11
Nodes (10): IBacteriaPhysics, BacteriaLayer, BattleDamageCooldown, BattleImpulse, BoundsLayer, BoundsWallThickness, CellRadius, DamageFlashDuration (+2 more)

### Community 29 - "BacteriaVisionTests"
Cohesion: 0.10
Nodes (4): BacteriaCombatTests, BacteriaFeedingSystemTests, BacteriaMovementTests, BacteriaVisionTests

### Community 30 - "BenchmarkHistory"
Cohesion: 0.26
Nodes (4): BenchmarkHistory, Latest, BenchmarkResult, Valid

### Community 32 - "BacteriumPoolTests"
Cohesion: 0.10
Nodes (6): DivisionCost, BacteriaEnergySystem, BacteriaEnergySystemTests, BacteriumPoolTests, BuildVersionTests, MovementAccelerationTests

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
Cohesion: 0.20
Nodes (3): BacteriaFoodSystem, PatchSize, WorldBounds

### Community 44 - "Bacterium"
Cohesion: 0.10
Nodes (12): Bacterium, CanDivide, EffectiveRadius, EffectiveSpeed, EnergyFraction, FatBonus, PermanentTraits, SavingEnergy (+4 more)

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

### Community 59 - "Kind"
Cohesion: 0.29
Nodes (7): Kind, Bridge, Eat, Shell, Shock, Spark, Wave

### Community 60 - "com.unity.modules.physicscore2d@1.0.0"
Cohesion: 0.29
Nodes (7): dependencies, dependencies, depth, source, version, com.unity.modules.physicscore2d@1.0.0, com.unity.modules.physicscore2d

### Community 65 - "com.unity.modules.particlesystem"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.particlesystem

### Community 76 - "AnimState"
Cohesion: 0.50
Nodes (4): AnimState, Dividing, Dying, None

## Knowledge Gaps
- **150 isolated node(s):** `Panned`, `Fight`, `Flee`, `Situational`, `EnergyCapacity` (+145 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 352 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **35 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Bacterium` connect `Bacterium` to `BacteriaSim.Awake`, `unityengine`, `BacteriaInspectionSystem`, `SpriteRenderer`, `Rect`, `BacteriaPhysics`, `PlaybackHint`, `BacteriaSim.Awake`, `SimulationRandom`, `GameLogger`, `Text`, `List`, `BacteriaInspectionSystem`, `CellEffects`, `IBacteriaPhysics`, `Vector2`, `BacteriumPoolTests`, `BacteriaSim`, `BacteriaSim.UpdateBacteria`, `BacteriaSim.Divide`, `List`, `BacteriumStatus`, `SimulationRandom`, `BacteriaDebugGizmos.Draw`, `AnimState`?**
  _High betweenness centrality (0.099) - this node is a cross-community bridge._
- **What connects `Panned`, `Fight`, `Flee` to the rest of the system?**
  _150 weakly-connected nodes found - possible missing edges._
- **Should `unityengine` be split into smaller, more focused modules?**
  _Cohesion score 0.06376811594202898 - nodes in this community are weakly interconnected._
- **Why does `StartScreen` connect `StartScreen` to `unityengine`, `PlaybackHint`, `Text`, `BacteriaSim.Update`, `Vector2`, `BenchmarkResultsView.ShowHistory`, `Bacterium`, `Transform`, `CulturePreview`, `RectTransform`?**
  _High betweenness centrality (0.070) - this node is a cross-community bridge._
- **Should `BacteriaInspectionSystem` be split into smaller, more focused modules?**
  _Cohesion score 0.14210526315789473 - nodes in this community are weakly interconnected._
- **Why does `BacteriaSim` connect `BacteriaSim` to `unityengine`, `SpriteRenderer`, `Rect`, `PlaybackHint`, `BacteriaSim.Awake`, `StartScreen`, `SimulationRandom`, `BenchmarkRun`, `BacteriaSim.Awake`, `Text`, `List`, `BacteriaSim.Update`, `BacteriaSim.OnDestroy`, `SimulationMap`, `IBacteriaPhysics`, `BenchmarkResultsView.ShowHistory`, `BacteriaFoodSystem`, `Bacterium`, `Transform`, `BacteriaSim.UpdateBacteria`, `BacteriaSim.Divide`, `List`, `FoodMap`, `CulturePreview`, `BacteriaDebugGizmos.Draw`, `BacteriaSim.StartSimulation`?**
  _High betweenness centrality (0.064) - this node is a cross-community bridge._
- **Should `BacteriaPhysics` be split into smaller, more focused modules?**
  _Cohesion score 0.1323529411764706 - nodes in this community are weakly interconnected._