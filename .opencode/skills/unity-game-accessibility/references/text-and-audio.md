# Text and audio

## Contents

- [Text size by platform](#text-size-by-platform)
- [Text scaling](#text-scaling)
- [Subtitles and captions](#subtitles-and-captions)
- [Contrast](#contrast)
- [OS settings](#os-settings)
- [Screen readers](#screen-readers)
- [Sources](#sources)

## Text size by platform

| Platform | Minimum default size | In canvas units |
|---|---|---|
| PC and console at 1080p | 18 px (XAG 101) | 18 at a 1920×1080 reference |
| PC and console at 4K | 36 px (XAG 101) | Same canvas units: the Canvas Scaler doubles them |
| Phone | Apple body text 17 pt, minimum 11 pt | 40–48 body at a 1080-wide portrait reference (see `unity-mobile-ui`) |

- These are minimums for the **default** setting. Subtitles benefit from a larger default because they are on screen only briefly (XAG 104 note).
- TextMeshPro: use SDF font assets so text stays sharp when scaled. Don't use bitmap fonts below 200% of their native size unless the game is pixel art (see `unity-pixel-art`).

## Text scaling

- Offer at least 100–200% in steps of 10–25%. Show a sample line next to the slider.
- **uGUI:** keep a base size per `TMP_Text` and set `fontSize = baseSize * scale` from one component that listens to the settings. Don't use `transform.localScale`, which breaks layout and hit areas. Let containers grow: `ContentSizeFitter` on the text, a `VerticalLayoutGroup` on the parent, or `enableAutoSizing` with a sensible `fontSizeMin` for single-line labels.
- **UI Toolkit:** set the scaled size on the root (`root.style.fontSize`) and size text in `em` or `%` in USS, so one change cascades.
- Icons that carry meaning (an objective marker, a button glyph) scale with text up to 200% (XAG 101).
- Test the longest localized string at 200% on the smallest supported resolution.

## Subtitles and captions

- **Subtitles** are text for speech. **Captions** also cover sounds that matter: a door behind the player, an enemy reloading, music that signals danger (XAG 104).
- Name the speaker, for example `KAI: Get down!`, or use a consistent colour per speaker as well as the name (never colour alone).
- Default to a semi-opaque dark background behind the text. Offer: size (at least 3 steps), background opacity (0–100%), speaker names on or off.
- Show no more than two lines at a time, and keep each line up long enough to read. Split long lines at phrase boundaries rather than at a character count.
- Captions for directional sound can show an arrow or "(behind)" next to the text.
- Store lines as data (ScriptableObject, Localization string tables, or timed cues in the dialogue system), not as text baked into the audio clip or the video.

## Contrast

| Text or element | Minimum ratio |
|---|---|
| Normal text | 4.5:1 (WCAG 1.4.3) |
| Large text (24 px or 19 px bold at 1080p) and UI icons that carry meaning | 3:1 (WCAG 1.4.3, 1.4.11) |
| High-contrast option | 7:1 (WCAG 1.4.6) |

Measure against the actual background behind the text, including the brightest frame of an animated or 3D background. Text over gameplay needs a shadow, outline or backing panel.

## OS settings

Unity 6's `UnityEngine.Accessibility` module exposes the player's system settings on Android and iOS: font scale, bold text and closed captions. Read them at startup as the defaults for your own options, and listen for changes while the game runs. Check the exact member names (`AccessibilitySettings.fontScale`, `isBoldTextEnabled`, `isClosedCaptioningEnabled` and their change events) in the Script Reference for the project's version (unverified for versions after 6000.0). On desktop, there is no Unity API for OS text size: start at 100% and offer the in-game option.

## Screen readers

- Unity 6 supports TalkBack (Android 8.0+) and VoiceOver (iOS) through the Accessibility module. It doesn't read uGUI or UI Toolkit automatically: build an `AccessibilityHierarchy` of `AccessibilityNode`s (label, role, value, state) that mirrors the menu.
- Assign it to `AssistiveSupport.activeHierarchy` each time the screen reader turns on; Unity sets it to `null` when it turns off.
- After changing the active hierarchy, call `SendLayoutChanged` for a small change or `SendScreenChanged` for a new screen.
- Handle activation with the node's `invoked` event (named `selected` before Unity 6.3).
- Inspect it in Play mode with Window → Accessibility → Hierarchy Viewer, and test on a device with the screen reader on.
- Scope: menus, settings and text-based play. Real-time action games usually can't be fully screen-read; say what is covered.

## Sources

- [Xbox Accessibility Guidelines](https://learn.microsoft.com/en-us/gaming/accessibility/guidelines): [XAG 101 text display](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/101), [XAG 104 subtitles and captions](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/104)
- WCAG 2.2: [contrast minimum](https://www.w3.org/WAI/WCAG22/Understanding/contrast-minimum.html), [contrast enhanced](https://www.w3.org/WAI/WCAG22/Understanding/contrast-enhanced.html), [non-text contrast](https://www.w3.org/WAI/WCAG22/Understanding/non-text-contrast.html)
- [Apple HIG: Accessibility](https://developer.apple.com/design/human-interface-guidelines/accessibility)
- Unity: [Accessibility module](https://docs.unity3d.com/Manual/accessibility/module-intro.html), [screen reader support](https://docs.unity3d.com/Manual/accessibility/screen-readers-get-started.html), [AccessibilityHierarchy](https://docs.unity3d.com/ScriptReference/Accessibility.AccessibilityHierarchy.html)
- The text-scaling steps, two-line limit and component patterns are common practice.
