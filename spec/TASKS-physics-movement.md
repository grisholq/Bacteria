# Tasks: Physics-Based Movement & Combat (V1)

- [x] 1. Add physics world bootstrap
  - Acceptance: 2D gravity off; worldRect has 4 static boundary colliders; constants/layer masks prepared.
  - Verify: compile check
  - Files: `Assets/Scripts/BacteriaSim.cs`

- [x] 2. Migrate bacteria to Rigidbody2D movement
  - Acceptance: each bacterium has GO+RB2D+CircleCollider2D; movement uses rb velocity in FixedUpdate; same-team collision ignored; different-team collides.
  - Verify: compile check
  - Files: `Assets/Scripts/BacteriaSim.cs`, `Assets/Scripts/BacteriaSim.Models.cs`

- [x] 3. Migrate food to physics bodies
  - Acceptance: food has RB2D+collider; death ejection sets initial velocity; food collides with bounds only; no manual pos integration as source.
  - Verify: compile check
  - Files: `Assets/Scripts/BacteriaSim.Food.cs`, `Assets/Scripts/BacteriaSim.Models.cs`, `Assets/Scripts/BacteriaSim.cs`

- [x] 4. Physics combat/contact + eating
  - Acceptance: enemy collision triggers damage with cooldown + impulse; eating uses physics overlap/contact; no manual battle distance move loop as authority.
  - Verify: compile check
  - Files: `Assets/Scripts/BacteriaSim.cs`, (small agent component)

- [x] 5. Rendering/inspect/restart cleanup + smoke build
  - Acceptance: render reads physics positions; inspect/restart work; no orphan GOs; compile+build pass.
  - Verify: batchmode compile + `build_windows.ps1`
  - Files: `Assets/Scripts/BacteriaSim.Rendering.cs`, `Assets/Scripts/BacteriaSim.cs`
