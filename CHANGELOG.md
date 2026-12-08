# Changelog

## 1.0.1 - 07-Dec-26

- Added a fine rotation modifier. Hold SHIFT or ALT (pick which under FINE ROTATION MODIFIER) while scrolling a nudged item to turn it by the FINE ROTATION ANGLE, 1 degree by default, instead of the normal step.

## 1.0.0 - 05-Dec-26

- First version of Placement Nudge: fine-tune an item or piece of furniture while you're placing it.
- Arrow keys move it forward, back, left and right relative to where you're looking. PAGE UP and PAGE DOWN raise and lower it. HOME resets. The numpad (8, 2, 4, 6, 9, 3, 5) works as well.
- Step size of 1 mm, 5 mm or 1 cm (default 1 cm). Hold SHIFT for 5 times the step. Hold a key to keep moving.
- The first nudge freezes the item at the spot the game picked so nudges add up. The mouse wheel still turns it, using PerfectPlacement's 90 degree turns when that's on.
- Pushing an item into a wall or another object turns it red and blocks placing it. `CheckOverlap` turns this off.
- Cooking spots and ice fishing holes are skipped. Nudges are limited to 1 m from the spot the game picked.
- Works with the game's normal placement. With PerfectPlacement installed (optional), carried groups and items on a moved piece of furniture follow along.
- Settings live in OPTIONS > MOD SETTINGS > PLACEMENT NUDGE and are saved to `Mods/PlacementNudge/PlacementNudge.json` (requires ModSettings).
