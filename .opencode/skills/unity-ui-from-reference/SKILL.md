---
name: unity-ui-from-reference
description: "Builds a Unity uGUI screen that matches a reference mockup or screenshot pixel for pixel: Canvas Scaler reference resolution and match, anchors and pivots from measured positions, 9-slice sprites, TextMeshPro sizes, then screenshot comparison. Use when given a mockup, Figma export or screenshot to recreate, when UI is misaligned, stretched or the wrong size, or when adapting it for desktop mouse and gamepad. Not for notches (unity-safe-area)."
license: MIT
compatibility: Unity 6 (6000.0+) with uGUI and TextMeshPro; notes for 2022.3. UI Toolkit equivalents noted. Works from files alone; uses a Unity MCP server or the Unity CLI for screenshots when present.
metadata:
  version: "1.1.0"
  unity: "6000.0+"
---

# Build uGUI from a reference mockup

## Important

- **Reference resolution** is the pixel size of the mockup frame the design was drawn at. Every number you place comes from it. Choose it once and keep it.
- Use measured numbers. Read positions and sizes from the designer's spec (Figma Inspect, Zeplin, a redline) when one exists. Measure the image only when nothing else exists, and say so in the report.
- Anchor each element to the edge or corner it belongs to. Centre anchors only for centred elements.
- Match the project's UI framework. If it already uses UI Toolkit, follow the UI Toolkit notes in [canvas-scaler.md](references/canvas-scaler.md#ui-toolkit).
- Do only what's asked. Keep existing prefabs, names and serialized references.

## Full topic map

Read the reference file for the step you are on, and name it in your response.

- [Canvas Scaler](references/canvas-scaler.md): scale modes, reference resolution, the match value for portrait, landscape and rotating games, UI Toolkit `PanelSettings`.
- [Layout math](references/layout-math.md): turning mockup coordinates into anchors, pivots, `anchoredPosition` and `sizeDelta`, plus the element table format.
- [Sprites and text](references/sprites-and-text.md): Pixels Per Unit, Set Native Size, 9-slice, `pixelsPerUnitMultiplier`, atlases, TextMeshPro sizes.
- [Verification](references/verification.md): screenshot at the reference resolution, the overlay check, the aspect-ratio matrix.
- [Desktop UI](references/desktop-ui.md): 1080p references, a UI scale option, 16:10 to 32:9, hover and tooltips, scrolling, keyboard and gamepad navigation.

Unity docs for the version: [Designing UI for multiple resolutions](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/HOWTO-UIMultiResolution.html), [Canvas Scaler](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-CanvasScaler.html).

## Procedure

1. **Inputs.** Get the mockup image(s), the target orientation (portrait, landscape or both) and platforms. Read the image size: `python3 -c "import struct,sys;d=open(sys.argv[1],'rb').read(24);print(*struct.unpack('>II',d[16:24]))" mock.png`. If the mockup is an @2x or @3x export of a point-based frame, the reference resolution is the export's pixel size.
2. **Project.** Read `ProjectSettings/ProjectVersion.txt` and `Packages/manifest.json` (the `com.unity.ugui` version, TextMeshPro). Find the existing Canvas and its `CanvasScaler`.
3. **Canvas.** Set `CanvasScaler.uiScaleMode = ScaleWithScreenSize`, `referenceResolution` = the reference resolution, `screenMatchMode = MatchWidthOrHeight`, and the match from [canvas-scaler.md](references/canvas-scaler.md). Keep `referencePixelsPerUnit = 100`.
4. **Element table.** List every element top to bottom: name, type, parent, x, y, w, h in mockup pixels (top-left origin), the anchor region, and its text or sprite. Group children under their panel. Write the table in your response before you build anything.
5. **Build.** For each row, create the GameObject, set anchors and pivot, then `anchoredPosition` and `sizeDelta` with the formulas in [layout-math.md](references/layout-math.md). Panels and buttons use 9-sliced sprites, text uses TextMeshPro. Turn off `raycastTarget` on everything that isn't interactive.
6. **Verify.** Run the checks in [verification.md](references/verification.md): positions within ±2 px at the reference resolution, then layout holds at the aspect matrix. For a mobile target, continue with the `unity-safe-area` skill.

## Final step

1. The project compiles with zero Console errors. Check through a Unity MCP server or the Unity CLI if one is connected, otherwise ask the user.
2. A screenshot at the reference resolution matches the mockup within ±2 px, or every larger difference is listed in the report with its cause.
3. The aspect-ratio matrix shows no clipped or overlapping elements.

## Final report

```
Reference: 1080x1920 portrait, CanvasScaler match 0 (width)
Built: 14 elements under Canvas/MainMenu (table above)
[✓] Matches mockup within 2 px at 1080x1920
[✓] 4:3, 16:9, 19.5:9 and 21:9 checked: no clipping
[!] Title font: mockup uses "Poppins Bold", not in project, so LiberationSans SDF is used. Import the font to finish the match.
Next: apply unity-safe-area for the notch.
```
