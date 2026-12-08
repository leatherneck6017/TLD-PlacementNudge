# Placement Nudge

[![Total Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-PlacementNudge/total.svg?label=total%20downloads)](https://github.com/leatherneck6017/TLD-PlacementNudge/releases)
[![Latest Downloads](https://img.shields.io/github/downloads/leatherneck6017/TLD-PlacementNudge/latest/total.svg?label=latest%20downloads)](https://github.com/leatherneck6017/TLD-PlacementNudge/releases/latest)

<img width="960" height="540" alt="Placement Nudge" src="imgs/PlacementNudge-thumbnail.png" />

Placement Nudge lets you fine-tune where an item or piece of furniture sits while you're placing it. Line it up with the arrow keys in 1 cm steps (or 5 mm, or 1 mm), raise and lower it with PAGE UP and PAGE DOWN, then put it down where you want it. Hold a key and it keeps moving, hold SHIFT and it moves 5 times as far.

The first nudge freezes the item where the game had it, so it stops following wherever you look and your steps add up. The mouse wheel still turns it while it's frozen. RESET (HOME by default) drops the nudge and lets it follow your view again.

Placement Nudge works with the game's normal placement, and it's built to sit on top of [PerfectPlacement](https://www.nexusmods.com/thelongdark/mods/125) too. With PerfectPlacement installed, a carried group of items or the items sitting on a piece of furniture you're moving come along with your nudges. PerfectPlacement is optional. It isn't changed or included in any way.

It works fine alongside [Safehouse Customization Plus](https://github.com/HAHAYOUDEAD/SafehouseCustomizationPlus): holding SPRINT to lift placing restrictions still works as usual.

![Nudging a Meat Curing Box into place](imgs/PlacementNudge-demo.gif)

## Features

- Arrow keys move the item forward, back, left and right, relative to where you're looking.
- PAGE UP and PAGE DOWN raise and lower it.
- Step size of 1 mm, 5 mm or 1 cm (default 1 cm). Hold SHIFT for 5 times the step.
- Hold a key to keep moving.
- HOME resets the nudge. The numpad works too: 8, 2, 4 and 6 to move, 9 and 3 for up and down, 5 to reset.
- Only active while you're placing something.
- The mouse wheel still turns the item after you've nudged it, in the same steps as the game (or Perfect Placement's 90 degree turns when it's on).
- Hold SHIFT (or CTRL or ALT, if you pick one) while scrolling a nudged item to turn it by a smaller angle, 1 degree by default.
- Nudges keep you honest: if you push an item into a wall or another object it turns red and the game won't let you put it down there. You can turn this check off.
- Cooking spots on stoves and fires are left alone, since the game puts items exactly on them.
- Items can't be pushed more than 1 m from the spot the game picked.

## Architect

You can install this alongside [Architect](https://github.com/HAHAYOUDEAD/Architect). Architect's nudge is for its own building pieces, and Placement Nudge is for regular items and furniture. Architect's nudge keys start unbound, so they won't overlap unless you set them to the same keys. Placement Nudge leaves Architect's pieces alone while you're placing them, so the two don't fight over a wall or a floor.

## Requirements

- The Long Dark v2.60
- MelonLoader 0.7.2
- [ModSettings](https://github.com/DigitalzombieTLD/ModSettings)
- Optional but recommended: [PerfectPlacement](https://www.nexusmods.com/thelongdark/mods/125) 0.39.2 or newer
- Compatible with, but not required: [Safehouse Customization Plus](https://github.com/HAHAYOUDEAD/SafehouseCustomizationPlus) and [Architect](https://github.com/HAHAYOUDEAD/Architect)

## Installation

1. Download the latest release and extract it.
2. Copy the `PlacementNudge` folder into your game's `Mods` folder (for example, `E:\SteamLibrary\steamapps\common\TheLongDark\Mods`), so it looks like this:

   ```
   TheLongDark
   └── Mods
       └── PlacementNudge
           ├── PlacementNudge.dll
           └── manifest.json
   ```

   MelonLoader only loads a mod in a subfolder when `manifest.json` is next to the DLL, so keep both files together.
3. Make sure ModSettings is installed too.
4. Launch the game and set your options under OPTIONS > MOD SETTINGS > PLACEMENT NUDGE.

## Settings

Open OPTIONS > MOD SETTINGS > PLACEMENT NUDGE. Settings are saved in `Mods/PlacementNudge/PlacementNudge.json`.

- ENABLED (default on): turns nudging on or off without uninstalling the mod.
- STEP SIZE (default 1 CM): how far one key press moves the item. Choose 1 MM, 5 MM or 1 CM.
- NUMPAD KEYS (default on): also use the numpad keys listed above.
- CHECK FOR OVERLAPS (default on): turns the item red and blocks placing it when a nudge pushes it into something solid. Turn it off to nudge anywhere the game allowed the first spot.
- FINE ROTATION MODIFIER (default SHIFT): choose SHIFT, CTRL or ALT. Hold it while scrolling to turn a nudged item by the fine rotation angle instead of the normal step, even with Perfect Placement's 90 degree turns on. SHIFT still makes nudge moves 5 times bigger.
- FINE ROTATION ANGLE (default 1.0): how many degrees each scroll notch turns a nudged item while the fine rotation modifier is held. From 0.1 to 15.
- DEBUG LOG (default off): writes nudge diagnostics to the MelonLoader log. Turn this on if something doesn't work, and include `MelonLoader/Latest.log` when you report it.
- FORWARD, BACK, LEFT, RIGHT (defaults UP ARROW, DOWN ARROW, LEFT ARROW, RIGHT ARROW): move the item.
- UP, DOWN (defaults PAGE UP, PAGE DOWN): raise and lower the item.
- RESET (default HOME): drops the nudge.

## Good to know

- The first nudge freezes the item. Turn it with the mouse wheel before or after, or press RESET to go back to normal placement. To move an item to a new spot, reset first.
- The overlap check uses a box around the item, so it's a close guess, not an exact fit. For a carried group, only the item in your hands is checked.
- It doesn't re-check furniture-only rules, like a piece hanging in the air or standing in a doorway.
- Ice fishing holes can't be nudged, since where they can go depends on the ice.
- A key can only do one thing. If an arrow key or PAGE UP does something else in another mod, change it under KEYS.

## Credits

- Hinterland Studio for creating this amazing game
- Other TLD modders for inspiration and reference materials
- Waltz (HAHAYOUDEAD) for [Architect](https://github.com/HAHAYOUDEAD/Architect), whose nudge for building pieces gave me the idea of a nudge for regular placement mode
- Digitalzombie for [Placing Anywhere](https://github.com/DigitalzombieTLD/tld-placing-anywhere), for the idea of fine height adjustment while placing
- The TLD Modding Discord server for guidance, testing, and feedback
- Modding Framework and Libraries: MelonLoader, Harmony (HarmonyLib), Il2CppInterop, and ModSettings

## Building from Source

1. Clone or open the project in Visual Studio / .NET SDK targeting `net6.0`.
2. Update `TLDPath` in `src/PlacementNudge/PlacementNudge.csproj` to point to your The Long Dark installation directory (currently set to `E:\SteamLibrary\steamapps\common\TheLongDark`).
3. Build the project so references from `$(TLDPath)\MelonLoader\net6\*.dll`, `$(TLDPath)\MelonLoader\Il2CppAssemblies\*.dll` and `$(TLDPath)\Mods\ModSettings.dll` resolve.
4. On a successful build, `BuildActions.targets` copies `PlacementNudge.dll` and `manifest.json` into `Mods\PlacementNudge\` automatically.

PerfectPlacement is not needed to build. Placement Nudge finds it by name at runtime.

## Issues

If you encounter any, please report them on the [GitHub Issues](https://github.com/leatherneck6017/TLD-PlacementNudge/issues) page or contact me directly on the [TLD Modding Discord](https://discord.gg/tldmodding) (@leatherneck6017).

## AI Disclaimer

AI tools were consulted during the development of this mod as part of my learning process for exploring The Long Dark's IL2CPP APIs and troubleshooting. All code was tested and verified in-game.

## License

This project is open source and available under the [MIT License](LICENSE.txt).
