# Tasks: Ally-Aware Wander

- [ ] Task 1: Add Test Framework package and test/runtime asmdefs
  - Acceptance: `com.unity.test-framework: 1.4.6` in manifest; asmdefs valid
  - Verify: project opens, build succeeds
  - Files: `Packages/manifest.json`, `Assets/Scripts/Wander/BacteriaSim.Wander.asmdef`, `Assets/Tests/Editor/BacteriaSim.EditorTests.asmdef`

- [ ] Task 2: Write failing EditMode tests for `WanderDirectionSelector.Choose`
  - Acceptance: tests compile and fail on missing API
  - Verify: focused test command reports RED
  - Files: `Assets/Tests/Editor/WanderDirectionSelectorTests.cs`

## Checkpoint: Test foundation
- [ ] Package resolves, tests compile, RED confirmed

- [ ] Task 3: Implement pure chooser
  - Acceptance: 12 candidates, radius 6.0, self excluded, fewer allies favoured, no-ally randomness preserved
  - Verify: focused suite GREEN
  - Files: `Assets/Scripts/Wander/WanderDirectionSelector.cs`

- [ ] Task 4: Wire chooser into `UpdateMovement` wander branch
  - Acceptance: food branch unchanged, selector called on wander timer only
  - Verify: full suite passes, build exit 0, manual play check
  - Files: `Assets/Scripts/BacteriaSim.cs`

## Checkpoint: Complete
- [ ] All tests pass, build clean, behavior verified
