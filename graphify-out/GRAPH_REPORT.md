# Graph Report - Game  (2027-01-02)

## Corpus Check
- 93 files · ~170,261 words
- Verdict: corpus is large enough that graph structure adds value.
- Unclassified: 144 file(s) not represented in the graph (top: .meta 105, .asset 31, .asmdef 4)
- WARNING: 144 of 357 files seen (40%) have no supported extractor and are missing from this graph entirely. It may look complete while representing only part of the codebase.

## Summary
- 1387 nodes · 3386 edges · 77 communities (42 shown, 35 thin omitted)
- Extraction: 93% EXTRACTED · 7% INFERRED · 0% AMBIGUOUS · INFERRED: 233 edges (avg confidence: 0.85)
- Token cost: 0 input · 0 output

## Graph Freshness
- Built from commit: `56a83130`
- Run `git rev-parse HEAD` and compare to check if the graph is stale.
- Run `graphify update .` after code changes (no API cost).

## Community Hubs (Navigation)
- BacteriaSim.Awake
- unityengine
- SpriteRenderer
- BacteriumPoolTests
- FoodMap
- BacteriaPhysics
- PlaybackHint
- StartScreen
- GameLogger
- BenchmarkRun
- Sprite
- manifest.json
- Text
- Food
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
- FoodVariantTests
- SimulationMap
- IBacteriaPhysics
- BacteriaVisionTests
- BacteriaSimulationSpeedSystem
- SimulationMapTests
- SporeSystem
- com.unity.modules.jsonserialize@1.0.0
- BenchmarkResultsView.ShowHistory
- BacteriaEnergySystem.MaintenanceCost
- com.unity.modules.assetbundle
- com.unity.modules.audio@1.0.0
- com.unity.modules.physics@1.0.0
- GameAccessibilityOptions
- com.unity.modules.imageconversion
- dependencies
- BacteriaCombatTests
- BenchmarkHistory
- Bacterium
- BacteriaSim
- dependencies
- packages-lock.json
- com.unity.modules.unitywebrequest@1.0.0
- WanderDirectionSelectorTests
- com.unity.ext.nunit
- com.unity.modules.imgui@1.0.0
- BacteriaSimulationSpeedStateTests
- com.unity.modules.uielements@1.0.0
- BacteriumAiTimingTests
- BacteriaSim.UpdateBacteria
- SimulationSettingsText.cs
- CulturePreview
- com.unity.modules.physicscore2d@1.0.0
- BacteriaSim.Update
- Vector2
- chisle_audit.py
- RectTransform
- com.unity.modules.particlesystem
- audit-a11y.sh
- quality-gate.mjs
- idea-refine.sh
- FrameStatistics
- InterfaceTests
- SimulationRandom
- BenchmarkHistory
- DominanceView

## God Nodes (most connected - your core abstractions)
1. `Bacterium` - 125 edges
2. `StartScreen` - 79 edges
3. `BacteriaSim` - 70 edges
4. `Food` - 37 edges
5. `BacteriaFoodSystem` - 34 edges
6. `SimulationSettings` - 33 edges
7. `SimulationWorldFactory` - 33 edges
8. `BenchmarkRun` - 32 edges
9. `BacteriaVisionTests` - 31 edges
10. `InspectionView` - 29 edges

## Surprising Connections (you probably didn't know these)
- `BacteriaSim` --references--> `BacteriaLifecycleSystem`  [EXTRACTED]
  Assets/Scripts/BacteriaSim.cs → Assets/Scripts/BacteriaLifecycleSystem.cs
- `inspectedBacterium` --calls--> `BacteriumRef`  [INFERRED]
  Assets/Scripts/BacteriaInspectionSystem.cs → Assets/Scripts/BacteriaSim.Models.cs
- `Effect` --references--> `BacteriumRef`  [EXTRACTED]
  Assets/Scripts/CellEffects.cs → Assets/Scripts/BacteriaSim.Models.cs
- `BacteriaFeedingSystem` --references--> `Bacterium`  [EXTRACTED]
  Assets/Scripts/BacteriaFeedingSystem.cs → Assets/Scripts/BacteriaSim.Models.cs
- `BacteriaInspectionSystem` --references--> `Bacterium`  [EXTRACTED]
  Assets/Scripts/BacteriaInspectionSystem.cs → Assets/Scripts/BacteriaSim.Models.cs

## Import Cycles
- None detected.

## Communities (77 total, 35 thin omitted)

### Community 1 - "unityengine"
Cohesion: 0.07
Nodes (10): CombatPolicy, Fight, Flee, Situational, UpgradeType, EnergyCapacity, FoodSearch, Speed (+2 more)

### Community 2 - "SpriteRenderer"
Cohesion: 0.20
Nodes (3): BacteriaRenderSystem, CellContrastTests, InteractionTests

### Community 5 - "BacteriaPhysics"
Cohesion: 0.13
Nodes (10): BacteriaPhysics, BacteriaLayer, BattleDamageCooldown, BattleImpulse, BoundsLayer, BoundsWallThickness, CellRadius, DamageFlashDuration (+2 more)

### Community 6 - "PlaybackHint"
Cohesion: 0.10
Nodes (5): HistoryScrollFocus, BenchmarkSpeedPicker, MutationSlider, FoodPhysicsAgent, PlaybackHint

### Community 8 - "StartScreen"
Cohesion: 0.07
Nodes (22): StartScreen, BenchmarkSpeed, EnemyDivisionChance, EnemyEnergyCapacity, EnemyMutations, EnemySearchRadius, EnemySpeed, EnemyStartCount (+14 more)

### Community 11 - "BenchmarkRun"
Cohesion: 0.11
Nodes (12): BenchmarkRun, Baseline, Births, Bodies, Done, HistoryWarning, Invalid, Physics (+4 more)

### Community 13 - "manifest.json"
Cohesion: 0.05
Nodes (57): dependencies, com.demigiant.dotween@https://github.com/nikunjkareliya/com..., com.unity.modules.accessibility@1.0.0, com.unity.modules.adaptiveperformance@1.0.0, com.unity.modules.animation@1.0.0, com.unity.modules.assetbundle@1.0.0, com.unity.modules.audio@1.0.0, com.unity.modules.imageconversion@1.0.0 (+49 more)

### Community 15 - "Food"
Cohesion: 0.16
Nodes (4): BacteriaFeedingSystem, BenchmarkPhysics, Food, SpriteIndex

### Community 16 - "BuildScript.cs"
Cohesion: 0.13
Nodes (4): BuildScript, BumpVersionOnBuild, callbackOrder, BuildVersion

### Community 17 - "BacteriaInspectionSystem"
Cohesion: 0.07
Nodes (19): BacteriaInspectionSystem, CanAct, Following, inspectedBacterium, InspectedBacterium, Target, Bacterium, Food (+11 more)

### Community 18 - "CellEffects"
Cohesion: 0.14
Nodes (9): CellEffects, Effect, Kind, Bridge, Eat, Shell, Shock, Spark (+1 more)

### Community 19 - "List"
Cohesion: 0.27
Nodes (6): LivingBackground, Shape, Dust, Haze, Rod, Strand

### Community 21 - "SimulationWorldFactory"
Cohesion: 0.15
Nodes (8): SimulationWorldFactory, CellSprites, CellsRoot, CoreSprite, DotSprite, FoodColors, FoodSprites, FoodsRoot

### Community 23 - "BacteriaFoodSystem"
Cohesion: 0.18
Nodes (4): BacteriaFoodSystem, InsetBounds, PatchSize, WorldBounds

### Community 25 - "SimulationSettings"
Cohesion: 0.07
Nodes (22): BenchmarkProfile, SettingsStore, SimulationSettings, EnemyDivisionChance, EnemyEnergyCapacity, EnemyLifeLimit, EnemyMutations, EnemySearchRadius (+14 more)

### Community 27 - "SimulationMap"
Cohesion: 0.17
Nodes (5): SimulationMap, Bounds, PlayableBounds, Size, SpawnArea

### Community 28 - "IBacteriaPhysics"
Cohesion: 0.17
Nodes (10): IBacteriaPhysics, BacteriaLayer, BattleDamageCooldown, BattleImpulse, BoundsLayer, BoundsWallThickness, CellRadius, DamageFlashDuration (+2 more)

### Community 29 - "BacteriaVisionTests"
Cohesion: 0.09
Nodes (6): BacteriaFeedingSystemTests, BacteriaMovementTests, BacteriaVisionTests, IsolatedVisionTests, MovementAccelerationTests, SimulationPlaybackTests

### Community 30 - "BacteriaSimulationSpeedSystem"
Cohesion: 0.17
Nodes (7): BacteriaSimulationSpeedSystem, Multiplier, Paused, BacteriaSimulationSpeedState, Multiplier, Paused, TimeScale

### Community 32 - "SporeSystem"
Cohesion: 0.13
Nodes (3): BalanceConfig, SporeSystem, Spore

### Community 33 - "com.unity.modules.jsonserialize@1.0.0"
Cohesion: 0.11
Nodes (18): dependencies, depth, source, version, dependencies, depth, source, version (+10 more)

### Community 35 - "BacteriaEnergySystem.MaintenanceCost"
Cohesion: 0.24
Nodes (3): DivisionCost, BacteriaEnergySystem, BacteriaEnergySystemTests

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

### Community 44 - "Bacterium"
Cohesion: 0.06
Nodes (22): Bacterium, AgeFactor, AnimState, Dividing, Dying, None, CanDivide, EffectiveCapacity (+14 more)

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

### Community 56 - "BacteriaSim.UpdateBacteria"
Cohesion: 0.09
Nodes (8): BacteriumStatus, Attacking, Dividing, Dying, Fleeing, Moving, BacteriumStatusLabels, BacteriumStatusResolver

### Community 60 - "com.unity.modules.physicscore2d@1.0.0"
Cohesion: 0.29
Nodes (7): dependencies, dependencies, depth, source, version, com.unity.modules.physicscore2d@1.0.0, com.unity.modules.physicscore2d

### Community 62 - "Vector2"
Cohesion: 0.18
Nodes (5): BacteriaMovement, WanderTimerMax, WanderTimerMin, WorldBoundaryMargin, WanderDirectionSelector

### Community 65 - "com.unity.modules.particlesystem"
Cohesion: 0.40
Nodes (5): dependencies, depth, source, version, com.unity.modules.particlesystem

### Community 76 - "FrameStatistics"
Cohesion: 0.17
Nodes (6): FrameStatistics, AverageFps, Count, MaxFps, MinFps, Seconds

### Community 78 - "SimulationRandom"
Cohesion: 0.10
Nodes (7): BacteriaCombat, IBacteriaCombat, IBacteriaMovement, WanderTimerMax, WanderTimerMin, WorldBoundaryMargin, BacteriaPhysicsAgent

### Community 82 - "BenchmarkHistory"
Cohesion: 0.19
Nodes (4): BenchmarkHistory, Latest, BenchmarkResult, Valid

## Knowledge Gaps
- **156 isolated node(s):** `Expired`, `Value`, `VisualPosition`, `FatBonus`, `SavingEnergy` (+151 more)
  These have ≤1 connection - possible missing edges. (Counts symbols only; 354 node(s) total have ≤1 connection when file, concept and rationale nodes are included.)
- **35 thin communities (<3 nodes) omitted from report** — run `graphify query` to explore isolated nodes.

## Suggested Questions
_Questions this graph is uniquely positioned to answer:_

- **Why does `Bacterium` connect `Bacterium` to `BacteriaSim.Awake`, `unityengine`, `SpriteRenderer`, `BacteriaPhysics`, `SimulationRandom.Range`, `GameLogger`, `BenchmarkRun`, `Text`, `Food`, `BacteriaInspectionSystem`, `CellEffects`, `FoodVariantTests`, `IBacteriaPhysics`, `SporeSystem`, `BacteriaEnergySystem.MaintenanceCost`, `Transform`, `BacteriaSim`, `BacteriaSim.UpdateBacteria`, `Vector2`, `SimulationRandom`?**
  _High betweenness centrality (0.112) - this node is a cross-community bridge._
- **What connects `Expired`, `Value`, `VisualPosition` to the rest of the system?**
  _156 weakly-connected nodes found - possible missing edges._
- **Should `BacteriaSim.Awake` be split into smaller, more focused modules?**
  _Cohesion score 0.11904761904761904 - nodes in this community are weakly interconnected._
- **Why does `StartScreen` connect `StartScreen` to `BacteriaSim.Awake`, `unityengine`, `PlaybackHint`, `Text`, `SimulationSettings`, `BenchmarkResultsView.ShowHistory`, `Transform`, `BacteriaSim`, `BacteriaSim.UpdateBacteria`, `CulturePreview`, `BacteriaSim.Update`, `Vector2`, `RectTransform`?**
  _High betweenness centrality (0.086) - this node is a cross-community bridge._
- **Should `unityengine` be split into smaller, more focused modules?**
  _Cohesion score 0.06672519754170325 - nodes in this community are weakly interconnected._
- **Why does `BacteriaSim` connect `BacteriaSim` to `BacteriaSim.Awake`, `unityengine`, `SpriteRenderer`, `FoodMap`, `PlaybackHint`, `BacteriaSim.OnDestroy`, `StartScreen`, `SimulationRandom.Range`, `BenchmarkRun`, `Sprite`, `Text`, `Food`, `BacteriaInspectionSystem`, `CellEffects`, `List`, `BacteriaFoodSystem`, `FoodVariantTests`, `SporeSystem`, `BenchmarkResultsView.ShowHistory`, `Bacterium`, `Transform`, `BacteriaSim.UpdateBacteria`, `BacteriaSim.Update`, `Vector2`, `SimulationRandom`?**
  _High betweenness centrality (0.077) - this node is a cross-community bridge._
- **Should `BacteriaPhysics` be split into smaller, more focused modules?**
  _Cohesion score 0.1323529411764706 - nodes in this community are weakly interconnected._