# Desktop UI

## Contents

- [Canvas Scaler for desktop](#canvas-scaler-for-desktop)
- [UI scale option](#ui-scale-option)
- [Wide and tall screens](#wide-and-tall-screens)
- [Mouse: hover, tooltips, scrolling](#mouse-hover-tooltips-scrolling)
- [Keyboard and gamepad navigation](#keyboard-and-gamepad-navigation)
- [Sources](#sources)

## Canvas Scaler for desktop

- A 1920×1080 mockup: Scale With Screen Size, reference 1920×1080, match 1 (height). A 1440p or 4K screen scales the whole UI up evenly; a 16:10 or 21:9 screen gets extra width, not smaller text.
- Desktop windows can be any size, including tall windows. Check a 1280×1024 window, not only full screen.
- Constant Pixel Size is for tools and debug overlays only.

## UI scale option

Players on large monitors or at a distance want bigger UI, and players on 32:9 or small laptops may want smaller. Offer "UI scale" (75–150%):

- uGUI with Scale With Screen Size: divide the reference resolution by the scale, `scaler.referenceResolution = baseReference / uiScale`. Everything scales together and anchors keep working.
- UI Toolkit: set `PanelSettings.scale` (or the reference resolution the same way).
- Text size for accessibility is a separate option (see `unity-game-accessibility`). UI scale changes everything; text scale changes only text.

## Wide and tall screens

| Aspect | Example | Check |
|---|---|---|
| 16:9 | 1920×1080 | The mockup |
| 16:10 | 1280×800 (Steam Deck), 2560×1600 laptops | Extra height: vertical lists show more, nothing stretches |
| 21:9 | 3440×1440 | HUD corners move outward; centre content stays readable |
| 32:9 | 5120×1440 | Eyes can't reach the corners: keep the HUD within a 16:9 or 21:9 column, or make that an option |

To keep a HUD within a column: put it under a container anchored to the centre with a fixed width equal to the column, and anchor HUD elements to that container's edges instead of the canvas's.

## Mouse: hover, tooltips, scrolling

- Every Selectable has distinct Normal, Highlighted (hover), Pressed, Selected and Disabled states. Hover feedback is expected on desktop.
- Tooltips: show after a short delay (about 0.4–0.6 s) on hover, near the cursor but clamped inside the screen, and on the selected element for gamepad players. Use `IPointerEnterHandler` / `IPointerExitHandler` and `ISelectHandler` / `IDeselectHandler` so both inputs work.
- `ScrollRect.scrollSensitivity` is in canvas units per wheel step; the default is small for long lists on desktop. Set it so one wheel step moves about one row.
- Right-click and middle-click actions need a visible alternative.
- Custom cursors: `Cursor.SetCursor` with a texture for each state, and a hardware cursor (`CursorMode.Auto`) so it doesn't lag behind the frame rate.

## Keyboard and gamepad navigation

- `InputSystemUIInputModule` drives navigation from the UI action map (arrows, WASD, D-pad, left stick; Submit, Cancel).
- Automatic navigation picks neighbours by position. Set Explicit navigation where it jumps oddly (grids, side panels), and make sure every screen has no dead ends.
- When a screen opens, select its first element with `EventSystem.current.SetSelectedGameObject(first)`. When the player moves the mouse, clear the selection or keep it, but keep the visual state consistent.
- Cancel (Escape, B / Circle) goes back one screen everywhere.
- Tab order for text fields: handle Tab to move to the next field; uGUI doesn't do it by default.

## Sources

- Unity: [Canvas Scaler](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-CanvasScaler.html), [Navigation options](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-SelectableNavigation.html), [Selectable transitions](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-SelectableTransition.html), [ScrollRect](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-ScrollRect.html), [Cursor.SetCursor](https://docs.unity3d.com/ScriptReference/Cursor.SetCursor.html), [Input System UI support](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.11/manual/UISupport.html), [PanelSettings](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/uielements/panelsettings.md)
- The UI scale formula follows from Canvas Scaler maths. The tooltip delay, the 32:9 column and the wheel step are common practice.
