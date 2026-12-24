# Project Index — Bacteria Evolution Sim (Unity)

**Start here.** This file maps all project documentation and key source locations. Read this first, then follow links to relevant files.

---

## 📁 Documentation Map

| File | Purpose | When to Read |
|------|---------|--------------|
| [README.md](README.md) | Product overview, gameplay loop, controls, build info | First time on project |
| [LOGGING.md](LOGGING.md) | Game logging system: where logs go, what events are logged, how to use GameLogger | Debugging, error analysis, agent troubleshooting |
| [TECHNICAL_DOCS.md](TECHNICAL_DOCS.md) | Architecture, systems, data structures, logging, determinism | Implementation tasks, detailed debugging |
| [BUILD_GUIDE.md](BUILD_GUIDE.md) | Windows/Android build commands, CI, versioning | Release / build tasks |
| [AGENTS.md](AGENTS.md) | Agent instructions, skill mapping, Unity commands, constraints | Every session (agent rules) |
| [README_BATTLE_MECHANICS.md](README_BATTLE_MECHANICS.md) | Combat formulas, damage, impulse, cooldowns | Combat-related changes |

### Specs & Plans (completed physics migration)
| File | Purpose |
|------|---------|
| [spec/SPEC-physics-movement.md](spec/SPEC-physics-movement.md) | Physics migration requirements |
| [spec/SPEC-acceleration-06.md](spec/SPEC-acceleration-06.md) | 0.6 s acceleration time · [plan](tasks/plan.md) · [checks](tasks/todo.md) |
| [spec/SPEC-turn-03.md](spec/SPEC-turn-03.md) | 0.3 s reversal and 0.5 s acceleration |
| [Food and mutagen](spec/capability-map.md#еда-и-мутаген--утверждённые-этапы) | Food shapes, temporary bonus and inspection UI |
| [spec/PLAN-physics-movement.md](spec/PLAN-physics-movement.md) | Implementation plan |
| [spec/TASKS-physics-movement.md](spec/TASKS-physics-movement.md) | Task breakdown (all done) |
| [spec/SPEC-ally-aware-wander.md](spec/SPEC-ally-aware-wander.md) | Wander behavior spec |

## 🏗️ Source Code Structure

```
Assets/Scripts/
├── BacteriaSim.cs              # Main entry: lifecycle, Update, UI wiring (PARTIAL)
├── BacteriaSim.Models.cs       # Bacterium, Food, enums, AnimState
├── BacteriaSim.World.cs        # Procedural world: sprites, background, borders, food sources
├── BacteriaSim.Population.cs   # Spawning, division, mutation, inheritance, telemetry
├── BacteriaSim.Food.cs         # BacteriaFoodSystem: patches, sources, corpses, physics
├── BacteriaSim.Combat.cs       # Movement, feeding, combat, spores, density hunt
├── BacteriaSim.Species.cs      # SpeciesConfig ScriptableObject
├── BacteriaSim.UpgradeUI.cs    # Upgrade panel UI
├── BacteriaSim.Rendering.cs    # Gizmos, damage flash, inspect panel rendering
├── BacteriaSim.EditorOnly.cs   # Editor utilities
├── BacteriaPhysicsAgent.cs     # Physics bridge: forwards Collision2D to sim
├── FoodPhysicsAgent.cs         # Food physics bridge
├── StartScreen.cs              # Species select, world settings, start UI
├── GameLogger.cs               # Session logging to persistentDataPath/Logs/
├── VisualTokens.cs             # DamageFlash, UI constants
├── BalanceConfig.cs            # ScriptableObject for balance values
├── SimulationRandom.cs         # xorshift64* deterministic RNG
├── SimulationTelemetry.cs      # CSV telemetry every 2s
├── CameraController.cs         # Camera follow/zoom
├── BuildScript.cs              # CI build pipeline
└── Wander/
    ├── BacteriumStatus.cs      # Status resolver (Attacking/Fleeing/Moving/Dividing/Dying)
    ├── BacteriumAiTiming.cs    # Decision/retarget timers (5s/0.5s)
    ├── WanderDirectionSelector.cs
    └── WanderDirectionSelectorTests.cs
```

**Key partial class:** `BacteriaSim` is split across 10+ files — search `BacteriaSim.` for domain-specific logic.

---

## ⚙️ Critical Gameplay Parameters (Current)

| Parameter | Value | Location |
|-----------|-------|----------|
| Attack decision interval | 5s | `BacteriaSim.cs:AttackDecisionInterval` |
| Target enemy cache duration | 0.5s | `BacteriaSim.cs:TargetEnemyCacheDuration` |
| Flee decision duration (post-collision) | **1s** | `BacteriaSim.cs:FleeDecisionDuration` |
| Battle damage cooldown | 0.25s | `BacteriaSim.cs:BattleDamageCooldown` |
| Damage flash duration | 0.18s | `BacteriaSim.cs:DamageFlashDuration` |
| Max turn rate | 600°/s | `BacteriaMovement.cs:TurnRateDegPerSec` |
| Wander timer range | 3–8s | `BacteriaSim.cs:WanderTimerMin/Max` |
| Battle impulse | 2.5 | `BacteriaCombat.cs:ImpulseMagnitude` |

---

## 🧪 Testing & Verification Commands

```powershell
# EditMode tests (run from C:\Game)
& "C:\Program Files\Unity\Hub\Editor\6000.5.4f1\Editor\Unity.exe" -batchmode -nographics -projectPath "C:\Game" -runTests -testPlatform editmode -testResults "C:\Game\test_results.xml" -logFile "C:\Game\test_run.log"

# Batchmode compile check
& "C:\Program Files\Unity\Hub\Editor\6000.5.4f1\Editor\Unity.exe" -batchmode -nographics -quit -projectPath "C:\Game" -logFile "C:\Game\compile_check.log"

# Windows build
powershell -NoProfile -ExecutionPolicy Bypass -File "C:\Game\build_windows.ps1"
```

**Expected results:** EditMode 16/16 passed, compile exit 0, build exit 0.

---

## 📍 Log Files Location

- **Game logs:** `%APPDATA%\..\LocalLow\<Company>\<Product>\Logs\game_<timestamp>.log`
- **Test results:** `C:\Game\test_results.xml`
- **Compile log:** `C:\Game\compile_check.log`
- **Build log:** `C:\Game\build_windows.log`

---

## 🔑 Key Systems Quick Reference

| System | Primary File | Key Methods |
|--------|--------------|-------------|
| Status resolution | `Wander/BacteriumStatus.cs` | `Resolve(...)` |
| AI timing | `Wander/BacteriumAiTiming.cs` | `ShouldDecide()`, `ShouldRetarget()` |
| Movement | `BacteriaSim.Combat.cs` / `BacteriaSim.cs` | `UpdateMovement()`, `DetermineAttackChance()` |
| Collision damage | `BacteriaSim.cs` | `HandleBacteriaCollision()` |
| Division | `BacteriaSim.Population.cs` | `FinalizeDivision()` |
| Food spawning | `BacteriaSim.Food.cs` | `BacteriaFoodSystem.Update()` |
| Inspect panel | `BacteriaSim.Rendering.cs` | `DrawInspectPanel()` |
| Logging | `GameLogger.cs` / `LOGGING.md` | `LogBattle()`, `LogDecision()`, `LogDivision()`, `LogDeath()` |

---

## 🎯 Current Status (Dec 19 2026)

- ✅ Physics 2D migration complete
- ✅ Inspect panel: Статус line (Атакует/Убегает/Двигается/Делится/Умирает)
- ✅ Red damage blink on collision
- ✅ 5s attack decision + 0.5s cached target; flee 1s post-collision
- ✅ Explicit `wantsToFlee` + `fleeDirection` — no Убегает↔Двигается flicker
- ✅ Turn rate limit 600°/s + wander 3–8s
- ✅ Removed 3 world-bounds toggles from start screen
- ✅ `GameLogger` — session logs to persistentDataPath
- ✅ EditMode 16/16, compile OK, Windows build OK
- ✅ Auto version bump on every build (`BumpVersionOnBuild`), `v<version>` label bottom-right in game, agent must report version after every build (`BUILD_GUIDE.md` §5, §10; `AGENTS.md`)
- ⬜ Play Mode manual smoke test (requires Unity Editor)

---

## 🧹 Cleanup Policy (Root Directory)

**Never commit to root:**
- `*.log` — all Unity/build/test logs
- `build_*.txt`, `build_*.log` — build artifacts
- `test_run*.log`, `test_results.xml` — test outputs (regenerated on each run)
- `compile_check.log` — compile verification
- `configure_urp.log`, `urp_migration.log`, `simulation_assets.log` — one-time migration logs
- `game_ui_builder_log*.txt` — UI builder debug logs

**Auto-ignored via `.gitignore`:**
```gitignore
*.log
build_compile*.txt
build_log*.txt
build_windows*.log
build_windows_log*.txt
build_android*.log
configure_urp.log
game_ui_builder_log*.txt
simulation_assets.log
urp_migration.log
test_run*.log
test_results.xml
compile_check.log
```

**Keep in root (committed):**
- `README.md`, `TECHNICAL_DOCS.md`, `BUILD_GUIDE.md`, `AGENTS.md`, `PROJECT_INDEX.md`, `README_BATTLE_MECHANICS.md`
- `build_windows.ps1`, `build_android.ps1` — build scripts
- `Game.sln`, `Assembly-CSharp*.csproj` — Unity-generated (in .gitignore but useful locally)

**Build output:** `Builds/` — ignored entirely (`[Bb]uilds/` in .gitignore).

---

## 📌 How to Use This Index

1. **New task?** Read this file → identify relevant doc/source → read those.
2. **Bug in combat?** → `TECHNICAL_DOCS.md` §7 + `README_BATTLE_MECHANICS.md` + `BacteriaSim.cs` (HandleBacteriaCollision)
3. **UI change?** → `BacteriaSim.Rendering.cs` + `StartScreen.cs`
4. **AI behavior?** → `Wander/BacteriumStatus.cs` + `Wander/BacteriumAiTiming.cs` + `BacteriaSim.cs` (DetermineAttackChance)
5. **Build/release?** → `BUILD_GUIDE.md` + `BuildScript.cs`

Keep this file updated when adding new docs or moving code.
