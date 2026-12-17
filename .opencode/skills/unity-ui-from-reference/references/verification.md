# Verification

## 1. Screenshot at the reference resolution

- Game view: add a Fixed Resolution entry equal to the reference resolution and select it.
- Capture with one of:
  - a Unity MCP screenshot tool, or the Unity CLI if connected;
  - `ScreenCapture.CaptureScreenshot("ui_check.png")` in Play mode. In the Editor and on desktop the path is relative to the project folder, and an existing file is overwritten. On Android the file appears a few seconds after the call returns;
  - asking the user for a Game view screenshot.

## 2. Compare with the mockup

Use the first method that's available:

1. **Overlay in Unity.** Add a temporary full-screen `Image` named `__ReferenceOverlay` as the last child of the Canvas. Give it the mockup sprite, stretch anchors, `raycastTarget = false`, alpha 0.5 and the tag `EditorOnly`, so it's stripped from builds. Misplaced edges show as double lines. Remove it when you are done.
2. **Image diff.** If ImageMagick is installed, `magick compare -metric AE -fuzz 3% mock.png ui_check.png diff.png` marks the pixels that differ. Resize first if the sizes differ.
3. **Visual.** Read both images and compare them element by element using your element table.

Accept ±2 px per edge. For larger offsets, check in order: the wrong anchor or pivot, a parent measured in the wrong space, a sprite PPU different from 100, a missing 9-slice border, and the TMP font size or alignment.

## 3. Aspect-ratio matrix

Check these Game view sizes, or Device Simulator devices, for the target orientation:

| Ratio | Portrait | Landscape | Example device |
|---|---|---|---|
| 4:3 | 1536×2048 | 2048×1536 | iPad |
| 16:9 | 1080×1920 | 1920×1080 | older phones, PC |
| 19.5:9 | 1170×2532 | 2532×1170 | modern iPhone |
| 20–21:9 | 1080×2400 | 2400×1080 | tall Android phones |

Pass when nothing clips, nothing overlaps, edge-anchored elements stay on their edges, and the main call to action stays reachable. Then hand off to `unity-safe-area`.

## Sources

- [ScreenCapture.CaptureScreenshot](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/screencapture/capturescreenshot.md)
- [Device Simulator](https://docs.unity.com/en-us/engine/6000.0/manual/platform-specific/cross-platform-features/device-simulator/introduction.md)
- The ±2 px tolerance, the overlay method and the device ratios are working conventions, not Unity rules.
