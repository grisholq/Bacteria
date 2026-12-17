# Layout math

## Contents

- [Element table](#element-table)
- [Choosing anchors](#choosing-anchors)
- [Formulas](#formulas)
- [Nested elements](#nested-elements)
- [Layout Groups](#layout-groups)
- [Sources](#sources)

## Element table

Mockup coordinates use a top-left origin, in pixels at the reference resolution. `R = (RW, RH)` is the reference resolution, or the parent's size for a nested element.

```
| name        | type   | parent | x   | y    | w   | h   | anchor     | content              |
|-------------|--------|--------|-----|------|-----|-----|------------|----------------------|
| TopBar      | Image  | Canvas | 0   | 0    | 1080| 180 | top-stretch| bar_bg (9-slice)     |
| CoinLabel   | TMP    | TopBar | 760 | 50   | 260 | 80  | right      | "12,450" 56px Bold   |
| PlayButton  | Button | Canvas | 290 | 1500 | 500 | 160 | bottom     | btn_green (9-slice)  |
```

## Choosing anchors

Pick the anchor from where the element sits and how it should move on other aspect ratios:

| Element | anchorMin | anchorMax | pivot |
|---|---|---|---|
| Top-left corner (back button) | (0,1) | (0,1) | (0,1) |
| Top-right corner (coins, settings) | (1,1) | (1,1) | (1,1) |
| Bottom-centre (main CTA) | (0.5,0) | (0.5,0) | (0.5,0) |
| Centre (popup) | (0.5,0.5) | (0.5,0.5) | (0.5,0.5) |
| Full-width bar at top | (0,1) | (1,1) | (0.5,1) |
| Full-screen background | (0,0) | (1,1) | (0.5,0.5) |

An element whose centre lies in the middle third of an axis anchors to the centre on that axis. Otherwise it anchors to the nearer edge.

## Formulas

For a point anchor (anchorMin == anchorMax == `a`) and pivot `p`, an element at mockup `(x, y, w, h)` in a parent of size `(RW, RH)`:

```
sizeDelta        = (w, h)
pivotPos.x       = x + p.x * w                       // in mockup space
pivotPos.y       = RH - (y + h) + p.y * h            // flip to bottom-left origin
anchoredPosition = pivotPos - (a.x * RW, a.y * RH)
```

Example: CoinLabel above with anchor (1,1) and pivot (1,1), in TopBar (1080×180): pivotPos = (760+260, 180-(50+80)+80) = (1020, 130), so anchoredPosition = (1020-1080, 130-180) = **(-60, -50)**, and sizeDelta = (260, 80).

For a stretch axis (anchorMin.x = 0, anchorMax.x = 1), set the margins instead: `offsetMin.x = x` (left margin) and `offsetMax.x = -(RW - x - w)` (right margin). Use the same pattern on y, with the top margin being `y` and the bottom margin `RH - y - h`.

## Nested elements

Measure children relative to their parent's top-left corner (child x − parent x, child y − parent y), then use the parent's `w, h` as `RW, RH`. Build parents first.

## Layout Groups

Use `HorizontalLayoutGroup`, `VerticalLayoutGroup` or `GridLayoutGroup` only where the item count changes, such as lists, inventories and tabs. Set `spacing` and `padding` from the mockup gaps. For fixed screens, plain anchors are faster and match the mockup exactly, because Layout Groups rebuild and call `GetComponent` on every child whenever something changes.

## Sources

- [Designing UI for multiple resolutions](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/HOWTO-UIMultiResolution.html): anchors to corners and edges
- [RectTransform](https://docs.unity.com/en-us/engine/6000.0/script-reference/unityengine/recttransform.md): `anchorMin`, `anchorMax`, `pivot`, `anchoredPosition`, `sizeDelta`, `offsetMin`, `offsetMax`
- [Unity UI optimization tips](https://unity.com/how-to/unity-ui-optimization-tips): Layout Group cost
- The formulas are derived from the RectTransform definitions. The worked example checks them.
