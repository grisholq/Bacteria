# Technical Documentation — Bacteria Simulation

## Overview
Unity 2D simulation of competing bacterial populations in a petri dish. Player controls one species with upgrade progression; enemy species spawns via logistic growth and hunts via density-dependent predation.

**Target platform:** Windows / Android  
**Unity version:** 2022.x (URP)  
**Language:** C# (.NET Standard 2.1)

---

## Architecture

### Entry Point
`BacteriaSim : MonoBehaviour` — partial class split across 10+ files by domain.

```
BacteriaSim.cs           — lifecycle, init, Update loop, UI wiring
BacteriaSim.Models.cs    — data structures (Bacterium, Food, enums)
BacteriaSim.World.cs     — procedural world generation (sprites, background, borders, food sources)
BacteriaSim.Population.cs — spawning, division, mutation, inheritance, telemetry
BacteriaSim.Food.cs      — BacteriaFoodSystem: food spawning, patches, sources, corpse drops, physics
BacteriaSim.Combat.cs    — movement, feeding, combat, spores, density hunt, overlap resolution
BacteriaSim.Species.cs   — SpeciesConfig ScriptableObject definition
BacteriaSim.UpgradeUI.cs — upgrade purchase UI, food bank, card layout
BacteriaSim.UpgradeCardView.cs — individual upgrade card rendering
BacteriaSim.EconomyUI.cs — food bank display, colony/enemy counters
BacteriaSim.SelectionUI.cs — species selection screen
BacteriaSim.InspectPanel.cs — runtime cell inspection panel
BacteriaSim.FloatingText.cs — damage/energy floating numbers
BacteriaSim.Rendering.cs — sprite pooling, batch rendering sync
BacteriaSim.Camera.cs    — BacteriaCameraController (pan/zoom, world clamp)
BacteriaSim.Teams.cs     — team IDs, colors, relationships
BacteriaSim.UIHelpers.cs — UI factory methods
BalanceConfig.cs         — all balance constants (ScriptableObject)
UpgradeDefinition.cs     — upgrade metadata + log-step curve
SimulationRandom.cs      — deterministic xorshift RNG
SimulationTelemetry.cs   — CSV logging (time, population, stats)
BuildScript.cs           — CI build automation (Windows/Android)
```

### Data Flow (per frame)
```
Update(dt)
  ├─ FoodSystem.SpawnOverTime(dt, rate)
  ├─ SpawnEnemyPopulationLogistic(dt)
  └─ UpdateBacteria(dt)  ← main simulation loop
        ├─ Starvation / age / spore death
        ├─ Movement (wander + food + enemy + colony)
        ├─ ConsumeFoodByBodyContact
        ├─ Energy maintenance
        ├─ DensityHunt (enemies only)
        ├─ ResolveContactCombat
        ├─ Division (energy-threshold + probability)
        └─ ResolveCellOverlaps
  └─ RenderSystem.Sync(bacteria, foods, totalTime)
```

---

## Core Systems

### 1. Bacterium Model (`Bacterium`, `BacteriumSizing`)
```csharp
public sealed class Bacterium {
    // Physics
    Vector2 pos, vel;
    // Energy
    float energy, energyCapacity, structureEnergy, foodGainBonus;
    // Stats (mutate on division)
    float speed, division, foodSearchRadius, attack, defense, size,
          handlingTime, divisionK, divisionExponent, mutability,
          awarenessRadius, wanderRate;
    // Life history
    float age, starvationTime;
    int generation;
    long genealogyId, parentId;
    // Identity
    Color baseColor;
    string speciesId;
    bool isEnemy;
    int teamId;
    // Traits (inherit with probability)
    bool phototaxis, colony, aggression, spore;
    // State
    bool isSpore;
    float sporeCooldown, wanderAngle, wanderTimer, attackCooldown,
          eatingPulse, hitFlash;
    Food eatingFood;
    float eatingEnergyAccum;
    bool pendingCombatDeath;
    // Division animation
    float divisionTimer, divisionDuration;
    Vector2 divisionOrigin, divisionDirection;
}
```
**Sizing:** Visual size scales with energy reserve (`growthEnergyStartFraction` → `growthMaximumScale`).

### 2. Food System (`BacteriaFoodSystem`)
- **World-spawned food:** Perlin-noise patches (`foodPatchScale`, `foodDensityNoiseScale`), logistic regeneration (`foodRegenerationFloor`).
- **Sources:** 3 fixed nutrient springs; mature portions become mini-sources (grow, shed scraps).
- **Corpse drops:** On death, `structureEnergy + deathFoodEnergyAmount` converted to food pieces scattered near corpse.
- **Physics:** Velocity + exponential damping, wall bounce with energy loss.
- **Eating:** Contact-based (cell radius + food radius × 2.5). One eater per piece; energy accrues until piece depleted → floating number.

### 3. Division & Evolution
**Trigger:** Energy reserve fraction → Hill equation (`divisionK`, `divisionExponent`) → per-second probability × `divisionRatePerSecond`.

**On division:**
- Parent energy split: `divisionStructureFraction` invested into structure (both daughters), rest shared × `divisionChildEnergyFraction`.
- Child stats = parent stats × (1 + N(0, `statMutationSigma` × mutability)), clamped.
- Traits inherited with probability `generation × traitInheritanceRate`, else baseline; then `traitMutationRate` chance to flip.
- Visual division animation: parent + child slide apart over 1–1.5s.

**Population caps:** Player `playerPopulationLimit` (250), Enemy `enemyCarryingCapacity` (12).

### 4. Movement & Behaviours
| Behaviour | Condition | Force |
|-----------|-----------|-------|
| Wander | always | random angle, rate = `wanderRate` |
| Food seeking | food in `foodSearchRadius` | approach, slow near eat range |
| Enemy pursuit | opponent in `awarenessRadius` (enemy: `enemyPreySearchRadius`) | strong attraction |
| Spring homing | no food found | toward world center |
| Colony cohesion | `colony` trait | attraction to nearby same-team cells + short-range separation |
| Spore mode | `spore` trait + energy < 18% | near-zero velocity, reduced maintenance |

### 5. Combat
**Contact combat** (distance < `size_a + size_b + contactRangePadding`):
- Always: separation push + small recoil + hit flash.
- Attack if `attackCooldown` ready + `ShouldFight()`:
  - Damage = `attack × contactDamageScale / (1 + defense × defenseResistanceScale)`
  - Attacker gains `damage × combatEnergyGainFraction` energy.
  - Cooldown = `contactAttackInterval`.

**Policy (player only):**
- `Flee` — never initiate.
- `Fight` — always initiate.
- `Situational` — score comparison (energy fraction × 0.75 + attack × 0.025 + defense × 0.015) ≥ opponent × 0.94.

**Density Hunt (enemies only):**
- Count prey in `enemyPreySearchRadius` → density → Holling Type II functional response → continuous damage to nearest prey.

### 6. Upgrades (7 types)
| Type | Target | Mode | Base Cost | First Step |
|------|--------|------|-----------|------------|
| FoodGainPercent | `foodGainBonus` | additive | 15 | +0.10 |
| Speed | `speed` | multiplicative | 20 | +0.15 |
| Division | `division` | multiplicative | 25 | +0.12 |
| EnergyCapacity | `energyCapacity` | multiplicative | 20 | +0.15 |
| FoodSearch | `foodSearchRadius` | multiplicative | 18 | +0.12 |
| Attack | `attack` | multiplicative | 30 | +0.10 |
| Defense | `defense` | multiplicative | 30 | +0.10 |

**Cost curve:** `Cost(level) = BaseCost × (1.5^level)` (approx). Step value decays: `FirstStep / (1 + 0.7 × level)`.

**Currency:** Food Bank — integer from player's eaten energy (fractional remainder carried over).

### 7. Enemy Ecology
- **Immigration:** constant rate `enemyImmigrationRate` (0.035/s).
- **Logistic growth:** `enemyPerCapitaGrowthRate × pop × (1 - pop/K)`.
- **Spawn position:** right edge inset (`enemySpawnInset`), random Y.
- **Starting generation:** matches current `maxGeneration`.
- **Evolution toggle:** simple spawn mechanism removed; enemies spawn only via profile start count.

### 8. Rendering (`BacteriaRenderSystem`)
- Object pools for cell sprites + food sprites.
- `Sync(bacteria, foods, time)` — activates/deactivates pooled objects, updates transform, color, scale, rotation (bacillus/spirochete), eating pulse, hit flash, division animation.
- Sorting order by Y (back-to-front).

### 9. Camera (`BacteriaCameraController`)
- Orthographic, viewport rect = left 74% (right 26% reserved for UI).
- Pan: RMB / middle mouse / touch drag.
- Zoom: scroll wheel / pinch (clamped 3–20).
- Auto-clamp to world bounds.

### 10. Determinism & Telemetry
- `SimulationRandom` — xorshift64*, seed from `BalanceConfig.randomSeed`. Reset on new game.
- `SimulationTelemetry` — CSV every `csvLogInterval` (2s): time, populations, mean stats, food count, max generation.

### 11. Debug Logging (`GameLogger.cs`)
Centralized session logging to `Application.persistentDataPath/Logs/game_<timestamp>.log` with auto-flush. Also mirrors to Unity Console.

**Initialization:** Called in `BacteriaSim.Awake()` via `GameLogger.Initialize()`.

**Log events:**
| Event | When | Key fields |
|-------|------|------------|
| `SIM START` | New simulation | player/enemy counts, food, foodEnergy |
| `SIM INIT COMPLETE` | After spawns | — |
| `BATTLE` | Collision damage | teams, dmg dealt, energy before/after |
| `DECISION` | AI intent change | team, ATTACK/FLEE/IDLE/post_collision, chance, ally/enemy energy sums |
| `DIVISION` | Cell splits | parent/child IDs, energies |
| `DEATH` | Energy ≤ 0 | team, cause, age, position |
| `SPAWN` | Enemy spawn | type, position, team |
| `=== Game session started/ended ===` | Session boundaries | Unity version, platform |

**Usage example:**
```csharp
GameLogger.LogBattle(cell, other, damageToCell, damageToOther);
GameLogger.LogDecision(cell, "ATTACK", $"chance={attackChance:P0} allyE={allyEnergySum:F1}");
GameLogger.LogDivision(parent, child);
GameLogger.LogDeath(cell, "energy_depleted");
```

**Shutdown:** `GameLogger.Shutdown()` called in `OnDestroy()` to close file cleanly.

**Log location:** Windows: `%APPDATA%\..\LocalLow\<Company>\<Product>\Logs\game_*.log`

---

## Configuration (ScriptableObjects)

### BalanceConfig (key fields)
```csharp
// Energy
baseMaintenanceCost = 2.2, kSpeed = 0.14, kSearch = 0.05,
kAttack = 0.008, kDefense = 0.008
foodEnergyGainMultiplier = 1.0
globalEnergyCapacityMultiplier = 1.2

// Growth
growthEnergyStartFraction = 0.35, growthMaximumScale = 1.35

// Food
foodSpawnRate = 1.17647, maxFood = 1200
foodPatchScale = 0.075, foodPatchMinimum = 0.25, foodPatchMaximum = 1.8
foodDensityNoiseScale = 0.11, foodRegenerationFloor = 0.08

// Division
divisionRatePerSecond = 0.10, divisionChildEnergyFraction = 0.5
divisionStructureFraction = 0.3, divisionMinimumKFraction = 0.65

// Starvation/age
starvationGraceSeconds = 3, sporeMaintenanceFraction = 0.15
maxCellAgeSeconds = 0 (disabled)

// Population
playerPopulationLimit = 250

// Enemy
enemyCarryingCapacity = 12, enemyImmigrationRate = 0.035
enemyPerCapitaGrowthRate = 0.005, enemySpawnInset = 0.35
enemyPreySearchRadius = 7, enemyHuntAttackScale = 0.10
preyDensityAreaScale = 20, defenseResistanceScale = 0.04
contactDamageScale = 0.30, combatEnergyGainFraction = 0.35
contactRangePadding = 0.12, contactAttackInterval = 0.9

// Evolution
statMutationSigma = 0.05, traitInheritanceRate = 0.08
traitMutationRate = 0.015, minimumStat = 0.01, maximumStat = 500

// Initial state
initialPlayerEnergyFraction = 0.9, initialEnemyEnergyFraction = 0.72
initialPlayerFoodPieces = 2, initialEnemyFoodPiecesPerCell = 1
initialSideFoodAmountScale = 0.5

// Death drops
deathFoodMinimumPieces = 3, deathFoodMaximumPieces = 5
deathFoodEnergyAmount = 10
```

### SpeciesConfig (per species)
- Baseline stats: `foodYield`, `speed`, `division`, `energyCapacity`, `foodSearchRadius`, `attack`, `defense`
- Behaviour: `size`, `handlingTime`, `divisionK`, `divisionExponent`, `mutability`, `awarenessRadius`, `wanderRate`
- Traits: `phototaxis`, `colonyBehavior`, `aggression`, `sporeBehavior`
- Visual: `color`, `shape` (Coccus/Bacillus/Spirochete/Armored), sprites

---

## Build & CI
`BuildScript.cs` — menu items:
- **Build/Windows** → `Builds/Windows/Game.exe`
- **Build/Android** → `Builds/Android/Game.apk` (requires keystore setup)

Command line:
```bash
# Windows
Unity -batchmode -executeMethod BuildScript.BuildWindows -quit

# Android
Unity -batchmode -executeMethod BuildScript.BuildAndroid -quit
```

---

## Performance Notes
- **O(n²) only in `ResolveCellOverlaps`** — capped at 250 player + 12 enemy = 262 entities → ~34k checks/frame, trivial.
- **Colony sampling** — random subset (≤18) instead of all neighbours.
- **Food search** — linear scan (≤1200), acceptable; could spatial-hash if needed.
- **Rendering** — pooling eliminates GC; single `Sync` call per frame.
- **RNG** — xorshift64* is fast and deterministic.

---

## Extending the Simulation

### Add a new upgrade
1. Add enum value to `UpgradeType` (Models.cs).
2. Add `UpgradeDefinition` in `UpgradeDefinitions` array (BacteriaSim.cs).
3. Implement `ReadBacteriumValue`, `ReadSpeciesValue`, `ApplyToBacterium`.
4. Add icon to `upgradeIconSprites` (World.cs) + card layout (UpgradeUI.cs).

### Add a new trait
1. Add `bool` field to `Bacterium` + `SpeciesConfig`.
2. Initialise in `CreateBacterium` (Population.cs).
3. Inherit in `InheritTrait` (Population.cs).
4. Add behaviour in `UpdateMovement` (Combat.cs) or new system.

### Add a new food type
1. Extend `Food` with type field.
2. Modify `BacteriaFoodSystem` spawn logic.
3. Add sprites + rendering case in `BacteriaRenderSystem`.

---

## Known Limitations / TODO
- No spatial partitioning for food/neighbour queries.
- Enemy AI is purely reactive (no strategic positioning).
- Single-player only; no multiplayer sync.
- Telemetry writes to `Application.persistentDataPath` — not exposed in UI.
- Android build requires manual keystore configuration.

---

## File Map (Assets/Scripts/)
```
BacteriaSim.cs                 ← main entry
BacteriaSim.Models.cs
BacteriaSim.World.cs
BacteriaSim.Population.cs
BacteriaSim.Food.cs
BacteriaSim.Combat.cs
BacteriaSim.Species.cs
BacteriaSim.UpgradeUI.cs
BacteriaSim.UpgradeCardView.cs
BacteriaSim.EconomyUI.cs
BacteriaSim.SelectionUI.cs
BacteriaSim.InspectPanel.cs
BacteriaSim.FloatingText.cs
BacteriaSim.Rendering.cs
BacteriaSim.Camera.cs
BacteriaSim.Teams.cs
BacteriaSim.UIHelpers.cs
UpgradeDefinition.cs
SpeciesConfig.cs
BalanceConfig.cs
SimulationRandom.cs
SimulationTelemetry.cs
BuildScript.cs
```

---

*Generated from codebase analysis — update when architecture changes.*