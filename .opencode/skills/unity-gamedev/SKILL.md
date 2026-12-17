---
name: unity-gamedev
description: "Entry point for Unity game development: picks which Unity skill to load for a game idea, a new feature, UI, performance or code-quality task. Use when the user asks to make or plan a Unity game or feature and no more specific Unity skill clearly applies. Not for a task one Unity skill already covers."
license: MIT
compatibility: Unity 6 (6000.0+). Any agent that reads Agent Skills (SKILL.md).
metadata:
  version: "1.1.0"
---

# Unity game development router

Load the **one or two** skills the task needs, never all of them. Each skill loads its own `references/` only when a step needs them.

| Task | Skill |
|---|---|
| A game idea, scope, core loop, GDD, balancing, playtest plan | `game-design-doc` |
| Folders, assemblies, scenes, save system, input, version control, build profiles | `unity-project-architecture` |
| Writing or reviewing C#: leaks, `GetComponent`, `Update`, GC, SOLID | `unity-clean-code` |
| Building a screen from a mockup or screenshot, Canvas Scaler, anchors, 9-slice, desktop UI scale | `unity-ui-from-reference` |
| Notch, Dynamic Island, cutouts, home indicator, UI hidden under the edge | `unity-safe-area` |
| Phone and tablet UI: touch targets, aspect ratios, keyboard, back button, scroll lists, UI Toolkit runtime | `unity-mobile-ui` |
| Text size, subtitles, colour-blind cues, flashes, remapping, hold alternatives, screen readers | `unity-game-accessibility` |
| PC, Mac, Linux, Steam Deck display and graphics options: resolution, fullscreen, vsync, presets, upscaling | `unity-desktop-settings` |
| Changing controls, key bindings, button prompts, gamepad-only menus | `unity-input-rebinding` |
| Mobile start-up time, download size, heat and battery over long sessions, store launch prep | `unity-mobile-launch` |
| Casual meta: save versions, remote tuning, onboarding, daily rewards, timers, notifications | `unity-casual-meta` |
| Hit stop, screen shake, tweens, feedback, "it feels flat" | `unity-game-feel` |
| Low FPS, spikes, memory, draw calls, shader stutter, desktop specs | `unity-performance-profiling` |
| Pixel-art camera, blurry or jittering sprites | `unity-pixel-art` |

## Order for a new mobile casual game

1. `game-design-doc`: core loop, session length, economy.
2. `unity-project-architecture`: Boot scene, saves, build profiles.
3. Features with `unity-clean-code` rules in force; `unity-casual-meta` for onboarding, rewards and tuning.
4. UI: `unity-ui-from-reference`, `unity-safe-area`, `unity-mobile-ui`, `unity-game-accessibility`.
5. `unity-game-feel`, then `unity-performance-profiling` on a low-end phone.
6. `unity-mobile-launch` before the soft launch.

## Order for a new desktop game

1. `game-design-doc`.
2. `unity-project-architecture`: platform interfaces, build profiles per store.
3. Features with `unity-clean-code`; input with `unity-input-rebinding` from the start.
4. UI: `unity-ui-from-reference` (desktop UI notes), `unity-desktop-settings`, `unity-game-accessibility`.
5. `unity-game-feel`, then `unity-performance-profiling` on the minimum spec and Steam Deck if targeted.

## Working rules for every Unity skill

- Read `ProjectSettings/ProjectVersion.txt` first. Use the APIs of that version, and say so when you assume one.
- Match what the project already uses (render pipeline, input system, UI framework, tween library) before you add a package.
- When a Unity MCP server or the Unity CLI is connected, use it to read the Console, take screenshots and inspect scenes. Otherwise edit files and ask the user to check in the Editor.
- Never hand-edit `.unity`, `.prefab` or `.meta` YAML when the Editor or a tool can make the change. If you must, keep `fileID` and `guid` values intact.
