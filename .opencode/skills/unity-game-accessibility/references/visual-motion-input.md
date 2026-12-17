# Visual, motion and input

## Contents

- [Colour](#colour)
- [Flashes](#flashes)
- [Motion and camera](#motion-and-camera)
- [Remapping and alternatives](#remapping-and-alternatives)
- [Timing and difficulty](#timing-and-difficulty)
- [Touch](#touch)
- [Sources](#sources)

## Colour

- **Not colour alone** (WCAG 1.4.1): teams, rarity, health states, puzzle pieces and map markers each get a second cue: shape, icon, pattern, outline, label or position.
- Offer colour-blind palettes (protanopia, deuteranopia, tritanopia) as **palette swaps** of the colours that carry meaning: store them as one ScriptableObject or USS variable set per palette. A full-screen colour filter changes the whole image and is not a substitute.
- Check the palette with a colour-blindness simulator before shipping, and check red-green pairs first.

## Flashes

- No more than 3 flashes in any one second (WCAG 2.3.1). A flash is a pair of opposing changes in brightness, and a saturated red flash counts on its own.
- One setting turns flashes off: replace a flash with a short tint or an outline pulse. Route it through the same flag `unity-game-feel` uses.
- Never describe the game as "epilepsy safe".

## Motion and camera

Separate options, each saved:

- Camera shake strength (0–100%), feeding the Cinemachine Impulse Listener gain or your shake code.
- Head bob, weapon sway and motion blur: on or off.
- Field of view (first person, desktop): a slider, commonly 60–110°.
- Camera auto-rotate and lock-on assist: on or off.
- Large moving backgrounds and parallax in menus: reduce or stop.

On iOS and Android, a system reduce-motion setting exists, but Unity has no cross-platform API for it (unverified): offer the in-game option.

## Remapping and alternatives

- In-game remapping for every control, on every supported device, independent of platform remapping. Include axes and per-stick inversion (XAG 107). Build it with the `unity-input-rebinding` skill.
- **Hold → toggle.** Every "hold to aim", "hold to sprint" or "hold to charge" action gets a toggle option. With the Input System, read the action's press and release and flip a bool when the toggle option is on.
- **Rapid press → hold or single press.** Button mashing gets an alternative: hold to repeat or an auto-complete option.
- **Simultaneous presses → sequence.** Chords such as L1+R1 get a single-button or sequential alternative.
- **Sensitivity:** each analog input (look, aim, cursor speed) has a slider covering at least ±50% of the default (XAG 107). Apply it with a processor (`ScaleVector2`) or multiply the read value.
- **Menus with one input:** keyboard alone, gamepad alone and mouse alone each reach every control. In uGUI, set explicit `Navigation` on Selectables where the automatic one jumps oddly, and set the first selected object when a screen opens.

## Timing and difficulty

- Quick-time events: an option to extend the window, hold instead of mash, or auto-complete.
- Timed text and dialogue: an option to wait for a button press instead of auto-advancing.
- Game speed (0.5–1×) or assist options are design decisions: propose them, don't add them without the user.

## Touch

- Gestures (swipe, pinch, long-press, multi-finger) need a single-tap alternative, such as a button (XAG 107 touch guidance).
- No action depends on precise timing of a tap unless the game is about timing.
- Target sizes and spacing are in the `unity-mobile-ui` skill.

## Sources

- [XAG 107 input](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/107), [Xbox Accessibility Guidelines](https://learn.microsoft.com/en-us/gaming/accessibility/guidelines)
- WCAG 2.2: [use of colour](https://www.w3.org/WAI/WCAG22/Understanding/use-of-color.html), [three flashes or below threshold](https://www.w3.org/WAI/WCAG22/Understanding/three-flashes-or-below-threshold.html)
- [Unity: Navigation in uGUI](https://docs.unity3d.com/Packages/com.unity.ugui@2.0/manual/script-SelectableNavigation.html), [Input System processors](https://docs.unity3d.com/Packages/com.unity.inputsystem@1.11/manual/Processors.html)
- [Unity blog: accessibility basics](https://unity.com/blog/video-game-accessibility-basics)
- The FOV range and the menu-motion options are common practice.
