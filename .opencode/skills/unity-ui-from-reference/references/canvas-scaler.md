# Canvas Scaler

## Scale With Screen Size

- `uiScaleMode = ScaleWithScreenSize`: the canvas is laid out at `referenceResolution` and scaled to the screen.
- `screenMatchMode`:
  - `MatchWidthOrHeight`: blends width and height with `matchWidthOrHeight`. 0 matches width, 1 matches height, and values in between interpolate.
  - `Expand`: the canvas is never smaller than the reference, so content is never cropped and extra space appears.
  - `Shrink`: the canvas is never larger than the reference.
- `referencePixelsPerUnit` (default 100): a sprite whose Pixels Per Unit equals this maps 1 sprite pixel to 1 canvas unit.
- Constant Pixel Size and Constant Physical Size don't keep a mockup's proportions across devices. Use them only for tools or desktop-only UI.

## Choosing the match

The canvas keeps the matched axis at the reference size, and the other axis grows or shrinks with the aspect ratio.

| Game | Match | Why |
|---|---|---|
| Portrait only | `0` (width) | Width is the tight axis. Taller phones gain vertical space instead of shrinking the UI. |
| Landscape only | `1` (height) | Height is the tight axis. Wider phones gain horizontal space. |
| Rotates | `0.5`, or `Expand` | Unity's own example (reference 640×960) shows match 0 making landscape UI 1.5× too big, while 0.5 balances the two. |

These choices follow from the scaling maths. Unity doesn't name a rule for them. After you pick one, check the aspect matrix in [verification.md](verification.md). Tablets at 4:3 are the usual failure. With match 0 in portrait, a 4:3 tablet shows the same width but much less spare height, so give any vertically stacked content a scroll view or flexible spacing.

## Reference resolution

Use the mockup frame's pixel size, for example 1080×1920 (portrait) or 1920×1080 (landscape). If the designer works in points (a 390×844 frame) and exports @3x (1170×2532), use 1170×2532 and import the @3x art at PPU 100. Don't mix scales inside one canvas.

## Nested canvases

A child Canvas inherits the root scaler. Add a `CanvasScaler` only on root canvases. Split UI that changes often into child canvases for performance (see the `unity-mobile-ui` skill).

## UI Toolkit

`PanelSettings.scaleMode = ScaleWithScreenSize` with `referenceResolution`, `screenMatchMode` (`MatchWidthOrHeight`, `Shrink`, `Expand`) and `match`, using the same rules as above. `referenceSpritePixelsPerUnit` plays the role of `referencePixelsPerUnit`. Positions go in USS (`position: absolute; left/top/width/height` in px at the reference resolution), and anchoring is done with flex alignment instead of RectTransform anchors.

## Sources

- [Canvas Scaler (uGUI 2.0)](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-CanvasScaler.html)
- [Designing UI for multiple resolutions](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/HOWTO-UIMultiResolution.html)
- [PanelSettings](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/uielements/panelsettings.md)
- [Comparison of UI systems](https://docs.unity.com/en-us/engine/6000.3/manual/uitoolkits/ui-system-compare.md): the recommendation differs between Unity 6 versions (see `unity-mobile-ui`, ui-toolkit-runtime.md). uGUI for world-space UI on older versions, custom shaders, and Animation or Timeline integration
