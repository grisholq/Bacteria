# Sprites and text

## Contents

- [Import settings](#import-settings)
- [Set Native Size](#set-native-size)
- [9-slice](#9-slice)
- [Atlases and batching](#atlases-and-batching)
- [TextMeshPro](#textmeshpro)
- [Sources](#sources)

## Import settings

For every UI sprite:

- Texture Type: `Sprite (2D and UI)`. Sprite Mode: `Single`, or `Multiple` for a sheet.
- Pixels Per Unit: **100**, the same as the Canvas Scaler's `referencePixelsPerUnit`, so 1 sprite pixel equals 1 canvas unit.
- Mesh Type: `Full Rect` for sliced or tiled sprites.
- Mip Maps off for screen-space UI. Compression per platform, checked for banding on gradients.
- Export art at the reference-resolution scale (the @3x art for a @3x reference).

## Set Native Size

`Image.SetNativeSize()` sets `sizeDelta` to the sprite's size, scaled by `sprite.pixelsPerUnit / canvas.referencePixelsPerUnit`. With both at 100 and the art exported at the reference scale, Set Native Size gives the mockup size. It only applies to `Simple` and `Filled` images.

## 9-slice

- Set the borders in the Sprite Editor around the rounded corners, so corners keep their size and the middle stretches.
- `Image.type = Image.Type.Sliced` (or `Tiled` to repeat the centre). `fillCenter = false` gives frames.
- `pixelsPerUnitMultiplier` scales the corner size. A value of 2 halves the corner radius on screen, so one @3x sprite can serve smaller buttons.
- One neutral (white or grey) 9-slice sprite tinted with `Image.color` can replace a set of coloured copies.

## Atlases and batching

Put the sprites of a screen in one Sprite Atlas so its elements draw in fewer batches. Elements batch when they share material and texture and nothing from another texture sits between them in draw order. Check in the Frame Debugger.

## TextMeshPro

- Font size is in canvas units, so a 48 px heading in the mockup is `fontSize = 48` at the reference resolution. If the design is in points @1x and the reference is @3x, multiply by 3.
- Set the text box `sizeDelta` from the mockup's text frame, alignment from the design, and `enableWordWrapping` and overflow on purpose. Leave about 30% spare width for localized strings.
- Use Auto Size only to find a size, then fix it. Auto Size re-lays out the text many times per change, which is costly, especially inside Layout Groups.
- Make one font asset per font family, with weights as material presets or separate SDF assets. Add fallback font assets for the languages you ship.
- Letter spacing and line height from design tools don't map one-to-one to TMP's `characterSpacing` and `lineSpacing`. Adjust them by eye against the overlay.

## Sources

- [Visual components and Image (uGUI 2.0)](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/UIVisualComponents.html), [Image API](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/api/UnityEngine.UI.Image.html)
- [Unity UI optimization tips](https://unity.com/how-to/unity-ui-optimization-tips)
- Auto Size cost: Unity staff forum posts, not in the manual.
