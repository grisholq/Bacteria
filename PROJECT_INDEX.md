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

Current [task list](tasks/todo.md) and [plan](tasks/plan.md).

### Specs & Plans
| [Benchmark history](spec/SPEC-benchmark-history.md) | Per-speed history and main menu access (implemented) |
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
├── BacteriaSim.cs              # Update, FixedUpdate, input and system wiring
├── BacteriaSimulationSpeedSystem.cs # Pause, playback controls and time scale
├── CellEffects.cs              # Frame-based interaction effects
├── BacteriaSim.Models.cs       # Bacterium, Food, damage and visual timers
├── BacteriaSim.Food.cs         # Food spawning, mutagens and physics
├── BacteriaSim.Rendering.cs    # Sprite pools, hit bars and portraits
├── BacteriaSim.Camera.cs       # Navigation and tracking
├── BacteriaInspectionSystem.cs # Selection and inspection
├── BacteriaMovement.cs         # Steering, acceleration and targeting
├── BacteriaCombat.cs           # Attack decisions, damage and impulse
├── BacteriaPhysicsAgent.cs     # Collision2D callbacks
├── BacteriaDivision.cs         # Division and inheritance
├── BacteriaLifecycleSystem.cs  # Life cycle and death
├── SimulationWorldFactory.cs   # World creation
├── LivingBackground.cs         # Background effects
├── StartScreen.cs              # Simulation setup
├── GameLogger.cs               # Session logs
├── BuildScript.cs              # Windows and Android builds
└── Wander/                     # Status, AI timing and direction selection
```

## ⚙️ Critical Gameplay Parameters (Current)

| Parameter | Value | Location |
|-----------|-------|----------|
| Attack decision interval | 5s | `BacteriaCombat.cs:AttackDecisionInterval` |
| Target enemy cache duration | 0.5s | `BacteriaMovement.cs:TargetEnemyCacheDuration` |
| Battle damage cooldown | 0.25s | `BacteriaCombat.cs:HandleCollision` |
| Damage flash duration | 0.18s | `BacteriaCombat.cs:HandleCollision` |
| Hit bar duration | 0.7s | `BacteriaSim.Models.cs:DamagePopupDuration` |
| Max turn rate | 600°/s | `BacteriaMovement.cs:TurnRateDegPerSec` |
| Wander timer range | 3–8s | `BacteriaMovement.cs:WanderTimerMin/Max` |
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

**Expected results:** EditMode all tests passed, compile exit 0, build exit 0.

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
| Movement | `BacteriaMovement.cs` / `BacteriaCombat.cs` | `UpdateMovement()`, `DetermineAttackChance()` |
| Collision damage | `BacteriaCombat.cs` | `HandleCollision()`, `CalculateDamage()` |
| Division | `BacteriaDivision.cs` | `FinalizeDivision()` |
| Food spawning | `BacteriaSim.Food.cs` | `BacteriaFoodSystem.Update()` |
| Inspect panel | `BacteriaInspectionSystem.cs` | `Refresh()` |
| Logging | `GameLogger.cs` / `LOGGING.md` | `LogBattle()`, `LogDecision()`, `LogDivision()`, `LogDeath()` |
| Performance benchmark | `BenchmarkSpeedPicker.cs`, `BenchmarkRun.cs`, `BenchmarkResultsView.cs`, `Settings/Benchmark*.cs`, `Settings/FrameStatistics.cs` | [Scenario](spec/SPEC-performance-benchmark.md), [reports](LOGGING.md) |

---

## 🎯 Current Status (Dec 26 2026)

- Unity EditMode passed 116/116 with no skips, including the 20-second benchmark, statistics, history storage/UI and menu tests.
- [Playback tests](Assets/Tests/Editor/SimulationPlaybackTests.cs) cover the toolbar, fixed step, pause, reset and frame-based effects.
- Combat feedback uses a hit flash and an energy bar. Floating damage numbers were removed in `d10d9c9`.
- [Combat tests](Assets/Tests/Editor/BacteriaCombatTests.cs) cover damage distribution, repeated hits, bar dimensions and impulse.
- Every player build increments the patch version. Report the version from `bundleVersion` or the build log per [BUILD_GUIDE.md](BUILD_GUIDE.md).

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
2. **Bug in combat?** → `TECHNICAL_DOCS.md` §5 + `README_BATTLE_MECHANICS.md` + `BacteriaCombat.cs` (HandleCollision)
3. **UI change?** → `BacteriaSim.Rendering.cs` + `StartScreen.cs`
4. **AI behavior?** → `Wander/BacteriumStatus.cs` + `Wander/BacteriumAiTiming.cs` + `BacteriaCombat.cs` (DetermineAttackChance)
5. **Build/release?** → `BUILD_GUIDE.md` + `BuildScript.cs`

Keep this file updated when adding new docs or moving code.
