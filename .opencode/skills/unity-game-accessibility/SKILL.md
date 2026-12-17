---
name: unity-game-accessibility
description: "Makes Unity games accessible on mobile and desktop: text size and scaling, subtitles and captions, contrast and colour-blind safe cues, reduced motion and flashing, input remapping, hold and tap alternatives, aim sensitivity, OS font and caption settings, and screen readers. Use when adding accessibility options, reviewing a game for accessibility, or players can't read, hear or operate it. Not for touch target sizes (unity-mobile-ui)."
license: MIT
compatibility: Unity 6 (6000.0+) with uGUI or UI Toolkit; the UnityEngine.Accessibility module is Unity 6 only. Works from files alone; uses a Unity MCP server or the Unity CLI when present.
metadata:
  version: "1.0.0"
  unity: "6000.0+"
---

# Game accessibility

## Important

- **Options, not a mode.** Each barrier gets its own setting the player can change at any time, from the first screen, before the game asks for any skill. One "accessibility mode" switch that changes many things at once helps nobody fully.
- **Defaults follow the OS.** On Android and iOS, read the system font scale and caption settings and start from them. The player can still override them in-game.
- Every option is saved, applied without a restart, and previewed where it is chosen (a sample subtitle, a sample flash at the new strength).
- Accessibility settings live in one data object that the rest of the game reads. Don't scatter `PlayerPrefs` keys through UI scripts.
- In a review, report first and change code or prefabs only when the user asks.

## Full topic map

Read the file for the area you are working on, and name it in your response.

- [Text and audio](references/text-and-audio.md): text size by platform, text scaling, subtitles and captions, contrast, OS settings, screen readers.
- [Visual, motion and input](references/visual-motion-input.md): colour-blind safe cues, flashes and motion, camera, remapping, hold and tap, timing, sensitivity, touch alternatives.
- [GameAccessibilityOptions.cs](scripts/GameAccessibilityOptions.cs): a settings object with change events, OS defaults and JSON saving, ready to copy.
- Remapping UI is built with the `unity-input-rebinding` skill. Shake, flash and vibration strength already exist in `unity-game-feel`: route them through this settings object.

## Rules

| id | Rule |
|---|---|
| `text-min-size` | Default text meets the platform minimum: 18 px at 1080p and 36 px at 4K on PC and console; on phones, see `unity-mobile-ui` |
| `text-scale` | Text scales to at least 200% of the default without clipping or overlap. Icons that carry meaning scale with it |
| `subtitles` | Subtitles for all speech, with the speaker named. Captions for sounds that matter to play |
| `subtitle-style` | Subtitle size, background opacity and speaker colour are options. Default background behind the text |
| `contrast` | 4.5:1 for normal text, 3:1 for large text and UI icons, 7:1 in a high-contrast option |
| `not-colour-alone` | Every colour cue also has a shape, icon, pattern or label |
| `flash-limit` | No more than 3 flashes in any one second. A setting turns flashes off |
| `reduce-motion` | Options for camera shake, head bob, motion blur, and screen-wide moving backgrounds |
| `remap-all` | Every control can be remapped in-game, for each device the game supports |
| `hold-alternative` | Every hold, rapid press or simultaneous press has a toggle or single-press alternative |
| `sensitivity` | Each analog input has a sensitivity setting of at least ±50% around the default, and axis inversion |
| `timing` | Timed inputs and timed text can be slowed, extended or turned off where the design allows |
| `ui-navigation` | Menus work with one input at a time: keyboard alone, gamepad alone, or a single touch |

## Procedure

1. **Read the project:** `ProjectSettings/ProjectVersion.txt`, the UI framework (uGUI or UI Toolkit), the input setup (Input System actions or legacy), how text is rendered (TextMeshPro, UI Toolkit text), and any settings or options screen that exists.
2. **Settings model.** Copy [GameAccessibilityOptions.cs](scripts/GameAccessibilityOptions.cs) or extend the project's settings object with its fields. Load it at boot, before the first screen.
3. **Wire each option** to what it changes: text scale to the root font size or TMP sizes, subtitle style to the subtitle prefab, colour palette to the materials or USS variables that carry meaning, motion options to camera and post-processing, input options to the actions. Each consumer subscribes to `Changed` and unsubscribes in `OnDisable`.
4. **Options screen.** Put an Accessibility page in the settings menu, and offer the most important options (text size, subtitles) on the first launch.
5. **Review mode:** go screen by screen and check every rule in the table. Report one line per finding: `[rule-id] Screen/Element: value → fix`.

## Final step

1. Zero Console errors (through a Unity MCP server or the Unity CLI if connected, otherwise ask the user).
2. At 200% text scale, every screen at the smallest supported resolution shows no clipped or overlapping text.
3. Every option survives a restart, and changes apply without one.
4. With flashes off and motion reduced, a play-through shows no flash and no shake.

## Final report

```
Options added: text scale (100–200%), subtitles (size, background, speaker names), colour cues, reduce motion, flashes, hold-to-toggle, aim sensitivity (50–150%)
[text-scale] Inventory/ItemName: clips at 160% → enable auto-size with min 70% or wrap to two lines
[not-colour-alone] HUD/EnemyMarker: red vs green only → add a shape per faction
Fixed 2 of 2. OS font scale read on Android and iOS: yes
```
