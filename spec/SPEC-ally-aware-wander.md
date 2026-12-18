# Spec: Ally-Aware Wander — V1

Status: approved

## Objective
When a bacterium has no food in its search radius, its random wander direction should be biased toward directions with fewer allied bacteria. The goal is visible self-spreading within a team without removing randomness or changing food seeking.

Russian request: «когда бактерия рандомно двигается, она старается при выборе направления движения двигаться в сторону в которой меньше всего союзных бактерий».

Assumptions confirmed with the user:
1. «Союзники» = bacteria with the same `teamId`, excluding the bacterium itself.
2. Bias applies only in the existing wander branch (`FindNearestFoodIndex < 0`); food pursuit stays unchanged.
3. «Старается» means weighted preference, not a hard rule: crowded directions remain possible.
4. Existing `SimulationRandom` stays the only RNG; no `UnityEngine.Random`.
5. No new settings UI or serialized config: V1 uses local constants.

Approved parameters:
- Candidate directions: `12` (every 30°).
- Ally search radius around the forward probe point: `6.0` world units.
- Add `com.unity.test-framework` 1.4.6 for real EditMode tests.

## Tech Stack
- Unity `6000.5.4f1`, C#, uGUI 2.5.0.
- Simulation state: `List<Bacterium>` in `BacteriaSim.cs`; ally identity: `Bacterium.teamId`.
- `com.unity.test-framework` 1.4.6 adds NUnit 3.5 EditMode tests.

## Commands
- Build: `powershell -ExecutionPolicy Bypass -File .\build_windows.ps1`
- Focused test:
  `& 'C:\Program Files\Unity\Hub\Editor\6000.5.4f1\Editor\Unity.exe' -batchmode -nographics -quit -projectPath 'C:\Users\drowe\OneDrive\Рабочий стол\Game' -runTests -testPlatform EditMode -testFilter 'WanderDirectionSelectorTests' -testResults 'C:\Users\drowe\AppData\Local\Temp\opencode\wander-tests.xml' -logFile -`

## Project Structure
- `Assets/Scripts/BacteriaSim.cs` — calls the chooser only in the wander branch.
- `Assets/Scripts/BacteriaSim.Models.cs` — existing `Bacterium` model; no V1 field changes.
- `Assets/Scripts/Wander/WanderDirectionSelector.cs` — new pure chooser, no MonoBehaviour.
- `Assets/Scripts/Wander/BacteriaSim.Wander.asmdef` — runtime asmdef so EditMode tests can reference the chooser without restructuring existing scripts.
- `Assets/Tests/Editor/BacteriaSim.EditorTests.asmdef` — EditMode test assembly.
- `Assets/Tests/Editor/WanderDirectionSelectorTests.cs` — new tests.
- `Packages/manifest.json` — add `com.unity.test-framework`.
- `spec/SPEC-ally-aware-wander.md` — this spec.

## Code Style
Match existing style: `private`/`public static`, `float`/`Vector2`, no LINQ in hot loops, squared distances for proximity.

Intended API (pure, no project types so the test asmdef can reference it directly):
```csharp
public static class WanderDirectionSelector
{
    public static float Choose(Vector2 position, float currentAngle, int teamId,
        Vector2[] allyPositions, int[] allyTeamIds, int allyCount, float pick);
}
```
`BacteriaSim.cs` fills reused `allyPositions`/`allyTeamIds` buffers and passes `simulationRandom.Value()` as `pick`. Candidate offsets span the existing ±1 rad wander range.

## Testing Strategy
- RED first: write failing EditMode tests before the chooser exists.
- Unit tests, small/EditMode: crowded direction loses to empty direction with a fixed seed; no-allies case still varies; self is not counted; enemy with same position is ignored; candidate set stays near current heading.
- GREEN: minimal chooser implementation.
- Full test run, then Windows build, then manual play check that teams spread without clumping.

## Boundaries
- Always: keep food seeking unchanged; keep determinism through `SimulationRandom`; use squared distances; do not touch UI or world rendering.
- Ask first: adding packages beyond the approved `com.unity.test-framework`; changing serialized balance settings; adding a settings UI.
- Never: use `UnityEngine.Random`; edit `.unity`/`.prefab`/`.meta` YAML by hand; remove or skip failing tests; change combat, division, spawn or food logic.

## Success Criteria
- With no food nearby, a bacterium picks a wander direction using a weighted score where lower allied density gives higher probability.
- With no allies nearby, direction remains random and close to the previous heading (no teleporting or hard snapping).
- With food nearby, movement still goes straight to food; no extra ally scan runs in that branch.
- Self is excluded from ally count.
- Full EditMode suite passes.
- Build exits `0` with no `error CS`.
- No per-frame O(n²) scan: ally scoring runs only on the existing wander timer (`0.5–2 s`), using exactly 12 candidate directions.

## Out of Scope (Deferred)
- Avoiding enemies or mixed-team density — V1 counts allies only.
- Player-facing slider for spread strength — no settings UI in V1.
- Changing food/chase radius to make cells spread faster.
- GPU-side or spatial-grid optimization — unnecessary until profiling shows a cost.

## Open Questions
None. Approved by the user on 2026-12-17 with 12 directions, 6.0 radius, and Test Framework package.
