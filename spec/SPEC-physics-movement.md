# Spec: Physics-Based Movement & Combat — V1

## Objective
Перевести симуляцию (`BacteriaSim`) с ручной интеграции позиций/скоростей на Unity 2D physics.
Затрагивает: движение бактерий, движение еды, границы мира, боевой контакт.
Пользователь: игрок/наблюдатель симуляции; ожидаемое поведение — те же игровые правила, но физика/коллизии Unity.

## Tech Stack
- Unity 6000.5.4f1 (project), C# runtime scripts
- Unity Physics 2D: `Rigidbody2D`, `Collider2D`, `PhysicsMaterial2D` (as needed)
- Existing render/UI stack unchanged (`SpriteRenderer`, UGUI)

## Commands
- Compile check (batchmode): `& "C:\Program Files\Unity\Hub\Editor\6000.5.4f1\Editor\Unity.exe" -batchmode -nographics -quit -projectPath "C:\Game" -logFile "C:\Game\compile_check.log"`
- Windows build: `powershell -NoProfile -ExecutionPolicy Bypass -File "C:\Game\build_windows.ps1"`
- EditMode tests: `& "C:\Program Files\Unity\Hub\Editor\6000.5.4f1\Editor\Unity.exe" -batchmode -nographics -quit -projectPath "C:\Game" -runTests -testPlatform EditMode -testResults "C:\Game\test_results.xml" -logFile "C:\Game\test_run.log"`

## Project Structure
- `Assets/Scripts/BacteriaSim.cs` — simulation orchestration/state
- `Assets/Scripts/BacteriaSim.Models.cs` — data models (`Bacterium`, `Food`)
- `Assets/Scripts/BacteriaSim.Food.cs` — food spawn/update/eat support
- `Assets/Scripts/BacteriaSim.Rendering.cs` — visual sync (must follow physics positions)
- `Assets/Scripts/BacteriaSim.Camera.cs` — camera (no gameplay physics)
- `Assets/Scripts/StartScreen.cs` — settings/UI
- `Assets/Tests/Editor/` — EditMode tests

## Code Style
- Follow existing C# style/naming in `Assets/Scripts/*`.
- Keep changes minimal/local; no new abstractions unless required by physics migration.
- Runtime-created objects (existing pattern) preferred unless scene/prefab needed for colliders.

Example pattern (target direction):
```csharp
// FixedUpdate drives physics movement
void FixedUpdate() {
    if (!simulationStarted) return;
    float dt = Time.fixedDeltaTime * simulationTimeScale;
    StepFoodPhysics(dt);
    StepBacteriaPhysics(dt);
}

void StepBacteriaPhysics(float dt) {
    Vector2 desired = ComputeDesiredDirection(cell);
    cell.rb.linearVelocity = Vector2.MoveTowards(cell.rb.linearVelocity, desired * effectiveSpeed, cell.acceleration * dt);
}
```

## Requirements (V1)

### R1. World boundaries = physics colliders
- World rect bounds are represented by physical colliders (static boundary colliders/walls).
- Bacteria and food cannot leave world bounds because of collider constraints (not manual clamp as primary mechanism).
- Visual debug boundary matches actual physics boundary.

### R2. Bacteria movement via physics
- Each bacterium has `Rigidbody2D` + collider.
- Movement intent (seek food / wander / attack / flee) remains, but motion applied through physics (velocity/force) in physics step.
- Post-division speed ramp, drag/accel feel preserved approximately.
- Bacteria no longer moved by direct `pos += vel * dt` as source of truth; transform/Rigidbody is source.

### R3. Food movement via physics
- Food pieces have collider; ejected/death food uses physics motion (initial impulse/velocity) with damping.
- Food stays inside world bounds via colliders.
- Food spawned by systems appears at valid positions and is physically interactable.

### R4. Combat via physics/colliders
- Enemy contact/combat uses collider interactions (collision/trigger events or physics overlap queries tied to colliders).
- Damage/impulse on contact uses physics collision context (or physics-driven response) while preserving existing gameplay intent (both take damage, separate, re-evaluate attack/flee).
- No manual boundary-clamp combat movement; separation handled by physics.

### R5. Rendering & selection compatibility
- `BacteriaRenderSystem` reads positions from physics-driven objects/transforms.
- Click inspect (food/bacterium) still works.
- Division/death animations remain functional (or are explicitly adapted) without breaking simulation.

### R6. Lifecycle correctness
- Spawn/destroy of bacteria/food cleans up physics objects/components.
- No orphaned bodies/colliders after death/removal/restart.

## Testing Strategy
- Automated: existing EditMode tests must still pass (`WanderDirectionSelectorTests`).
- Add/adjust EditMode tests only where logic can be tested without scene physics runtime (pure helpers). Physics behavior verified by compile + Play/scene smoke.
- Manual smoke (required):
  1. Start sim: bacteria move, seek food, stay inside bounds.
  2. Food spawns/ejects on death; food stays inside bounds; bacteria can eat it.
  3. Enemy/player contact deals damage and pushes apart (no sticking through walls/bounds).
  4. Division/death/restart work; no missing refs/null spam.

## Boundaries
- Always: preserve existing gameplay parameters/UI controls; keep build green; keep changes scoped to simulation physics migration.
- Ask first: changing gameplay balance constants, adding packages/assets, rewriting unrelated UI/camera systems.
- Never: commit secrets; delete unrelated user files; disable tests to “pass”.

## Success Criteria
- Project compiles (batchmode compile check exit 0).
- Windows build succeeds (`build_windows.ps1` exit 0).
- Bacteria/food/world bounds/combat use Unity 2D physics + colliders for movement/collision (no primary manual clamp/integration path for these systems).
- Manual smoke passes for bounds containment, food ejection reachability, combat separation, restart.

## Out of Scope (Deferred)
- Full deterministic replay of old simulation.
- Nav/pathfinding, new AI behaviors, or balance retuning.
- Refactor of rendering/UI architecture beyond compatibility.

## Decisions (Approved)
1. Bacteria collision: same-team pass through each other; only different-team bacteria collide physically. (User approved)
2. Food: does NOT push bacteria; food is confined by world-boundary physics colliders and is eaten by contact/trigger-style overlap. Implementation detail: food uses Rigidbody2D + collider on a layer that collides with `WorldBounds` only (no physical push on bacteria), eaten via physics overlap query/contact check. (User approved trigger/no-push intent)
3. Combat: physics-driven contact. Movement/impulse via Rigidbody2D; damage applied on enemy collision contacts (`OnCollisionEnter2D` / `OnCollisionStay2D`) with a short per-cell damage cooldown to avoid per-frame burst. Existing attack/flee decision (`wantToAttack`) and damage formula preserved. (Agent decision; user approved delegation)
4. Simulation step: movement/physics integration runs in `FixedUpdate` using `Time.fixedDeltaTime * simulationTimeScale` (simulationTimeScale currently 1). (User approved)
5. Gameplay rules/parameters/UI stay the same; only movement/bounds/combat engine changes to Unity Physics 2D. (User approved)
