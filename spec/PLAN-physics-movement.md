# Plan: Physics-Based Movement & Combat (V1)

Spec: `spec/SPEC-physics-movement.md` (approved decisions 1-5)

## Approach
- Runtime-created physics objects (no prefab/scene dependency). Existing sprite renderer pools remain for visuals.
- Physics 2D layers configured in code via `Physics2D.IgnoreLayerCollision` (no project settings asset edits required).
- Simulation logic keeps current rules/parameters; only locomotion/contact/bounds engine changes.

## Components / Changes

1. **Physics bootstrap (`BacteriaSim.cs`)**
- Create layers/constants (by name fallback to default handling) or use fixed layer indices selected at runtime? (Unity layers must exist in TagManager; code cannot create editor layers reliably). Safer: use 3 GameObjects with components and set layer by name if present, else use default + per-collider `IgnoreCollision` rules.
- Simpler/safe: assign layers at runtime only if project layers exist; otherwise enforce with collision matrix via `Physics2D.IgnoreCollision` on spawn and `Collider2D` include/exclude layer overrides (LayerOverride) where available.
- Chosen: use `Rigidbody2D` + `Collider2D` with per-object `Collider2D.excludeLayers`/`includeLayers` (Unity 6 supports). Define layer masks by component type (bounds/food/bacteria) using dedicated layer names if present; fallback to explicit per-collider excludes. Also set `Physics2D.gravity = Vector2.zero`.

2. **World bounds (`BacteriaSim.cs`)**
- Build 4 static edge colliders (thin `BoxCollider2D`) matching `worldRect`.
- Add debug/visual alignment: gizmos draw `worldRect` (hard collider bounds) and effective spawn/food bounds.
- Remove primary manual clamp as movement authority; keep defensive clamp only as emergency (optional) — not used in normal path.

3. **Bacteria model/runtime (`BacteriaSim.Models.cs`, `BacteriaSim.cs`)**
- Extend `Bacterium` with runtime refs: `GameObject go`, `Rigidbody2D rb`, `Collider2D col`, `BacteriaPhysicsAgent agent`.
- `CreateBacterium(...)` creates GO with `Rigidbody2D` (Dynamic, gravityScale 0, freezeRotation true, linearDamping small), `CircleCollider2D`.
- Team collision rule: same-team ignore collision (`Physics2D.IgnoreCollision` pairwise on spawn) or layer overrides. Different teams collide.
- Movement in `FixedUpdate`: compute desiredDir as now (seek/eat/wander/attack), set `rb.linearVelocity` via `MoveTowards`/force-like accel; speed ramp preserved.
- Position source of truth = `rb.position`; sync `cell.pos` from rb for legacy logic/render/inspect.

4. **Food model/runtime (`BacteriaSim.Models.cs`, `BacteriaSim.Food.cs`, `BacteriaSim.cs`)**
- Extend `Food` with `GameObject go`, `Rigidbody2D rb`, `Collider2D col`.
- Food spawn creates dynamic RB + circle collider; collides with bounds only (exclude bacteria layers). No push on bacteria.
- Ejection on death: set initial `rb.linearVelocity` (random dir/speed) + linear damping; no manual per-frame integration.
- Eating: physics overlap query (`Physics2D.OverlapCircle`) against food colliders/layer mask; on eat destroy food GO and remove from list.
- Bounds containment by wall colliders.

5. **Combat (`BacteriaSim.cs` + small bridge)**
- Add `BacteriaPhysicsAgent : MonoBehaviour` holding bacterium id/ref and forwarding `OnCollisionEnter2D/Stay2D` to `BacteriaSim`.
- On enemy collision: apply damage with cooldown timer, apply separation impulse via `rb.linearVelocity`/`AddForce` impulse (physics response also natural). Keep `wantToAttack`/post-impulse flee timer logic.
- Remove manual overlap-distance combat as primary path.

6. **Render/inspect/restart compatibility (`BacteriaSim.Rendering.cs`, `BacteriaSim.cs`)**
- Rendering reads `cell.pos` (synced from rb) / food pos synced from rb.
- Inspect click uses world point distance as before (positions synced).
- Death/division: destroy old physics GOs safely; create new ones for child. Restart destroys all spawned physics objects.

7. **Cleanup**
- Central destroy helpers for bacterium/food GOs.
- On restart/OnDestroy clear pools and physics objects.

## Risks / Mitigations
- **Unity layer availability**: don't depend on editor TagManager layers; use collider exclude/include layer overrides + explicit IgnoreCollision.
- **Physics/query timing**: use FixedUpdate for movement; keep render sync in Update.
- **Behavior drift**: preserve formulas/parameters; only engine changes.
- **Orphan GOs**: all runtime GOs tracked by model lists and destroyed on removal/restart.

## Verification
- `compile_check.log` clean (batchmode exit 0)
- `build_windows.ps1` exit 0
- Existing EditMode tests pass
- Manual smoke: bounds contain, food ejects but stays reachable, eat works, enemy contact damages/separates, restart clean
