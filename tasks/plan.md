# Implementation Plan: Ally-Aware Wander

Source spec: `spec/SPEC-ally-aware-wander.md`

## Overview
Add a weighted wander chooser that biases a bacterium toward nearby space with fewer allies. Pure chooser lives in a small runtime asmdef; `BacteriaSim.cs` calls it only when no food is found. EditMode tests use the approved Test Framework package.

## Architecture Decisions
- New `WanderDirectionSelector` is pure/static, so it can be unit-tested without instantiating `BacteriaSim`.
- A dedicated runtime asmdef under `Assets/Scripts/Wander/` lets the test assembly reference it; existing scripts stay in `Assembly-CSharp` and can use it via auto-reference.
- 12 candidate angles around current heading; ally count within 6.0 units of a forward probe point; weight `1 / (1 + allies)`; random weighted pick via `SimulationRandom`.
- No new serialized config; constants live in the selector.

## Task List

### Phase 1: Test foundation
- [ ] Task 1: Add Test Framework package and test/runtime asmdefs.
  - Acceptance: `com.unity.test-framework: 1.4.6` in manifest; both asmdef files present and valid.
  - Verify: Unity opens project without package errors; build succeeds.
  - Files: `Packages/manifest.json`, `Assets/Scripts/Wander/BacteriaSim.Wander.asmdef`, `Assets/Tests/Editor/BacteriaSim.EditorTests.asmdef`

- [ ] Task 2: Write failing EditMode tests for the chooser contract.
  - Acceptance: tests compile and fail because `WanderDirectionSelector.Choose` is missing.
  - Verify: focused test command exits with failures naming the missing API.
  - Files: `Assets/Tests/Editor/WanderDirectionSelectorTests.cs`

### Checkpoint: Test foundation
- [ ] Package resolves, tests compile, RED state confirmed.

### Phase 2: Core behavior
- [ ] Task 3: Implement pure chooser, make tests GREEN.
  - Acceptance: 12 candidates, ally radius 6.0, self excluded, lower ally count wins more often, empty case still varies.
  - Verify: focused suite passes.
  - Files: `Assets/Scripts/Wander/WanderDirectionSelector.cs`

- [ ] Task 4: Wire chooser into `UpdateMovement` wander branch.
  - Acceptance: food branch untouched; wander branch calls selector on timer only; existing timer cadence preserved.
  - Verify: full EditMode suite passes; Windows build exit 0.
  - Files: `Assets/Scripts/BacteriaSim.cs`

### Checkpoint: Core complete
- [ ] Tests pass, build clean, manual play shows teams spreading without clumping.

## Risks and Mitigations
| Risk | Impact | Mitigation |
|------|--------|------------|
| asmdef breaks scene script references | High | Keep existing scripts in predefined assembly; new asmdef only wraps new pure helper. |
| 12×N scan cost | Medium | Run only on wander timer; squared distances; no allocations. |
| Bias too strong, looks deterministic | Medium | Weighted random with `1/(1+allies)`; empty/no-ally case still varies. |
| Package version mismatch | Low | Pinned 1.4.6, compatible with Unity 2019.2+ per official registry/docs. |

## Open Questions
None.
