# GTFO Balance

Press **F6** in a private GTFO lobby to tune the next expedition with your team. Start with **Medium** or **Easy**, then adjust individual sliders. The first launch uses **Original** on every tab.

**Everyone in the lobby needs the same version.** Compare the six-character codes before starting the drop. If someone sees Waiting or a different code, stay in the lobby and check that everyone launched the same modded profile.

## Install

**Mod manager** — Install GTFO Balance and accept its dependencies. Launch the modded profile.

**Manual download** — Close the game. Install [BepInExPack GTFO 3.2.4](https://thunderstore.io/c/gtfo/p/BepInEx/BepInExPack_GTFO/) beside GTFO.exe using the pack instructions. Place [GTFO API 0.6.1](https://thunderstore.io/c/gtfo/p/GTFOModding/GTFO_API/) and GTFOBalance.dll in BepInEx/plugins. Start the game through Steam.

Remove earlier development builds of Balance F6 before installing. Avoid other mods that change the same player, weapon or expedition data. GTFO.EZ and MTFO are not required.

## F6 controls

| Tab | What you can change |
| --- | --- |
| Player | Health, weapon damage, starting ammo and capacity, regeneration cap, friendly fire |
| Expedition | Enemy budget, patrols, medical supplies, ammo, tool refills, disinfection, consumables, weak doors and foam |
| Advanced | Regeneration speed, fall damage, walking, sprinting, crouching, ladder speed, jump velocity, air supply and suffocation damage |
| Settings | Local menu language. English, Russian, German, French or Spanish |

Profiles apply only to the current tab. **Custom** recalls the last manual combination when switching back from a preset in the same game session. Use **Original** on all three balance tabs to reset the values.

Drag a slider or use the plus and minus buttons. Tab switches pages. Changes apply after a half-second pause once the slider is released. Enter applies immediately. F6 or Escape applies and closes. Balance changes lock when generation starts. Settings is available before entering a lobby.

- **Host** is the default. Other players see gray controls.
- **All** lets players suggest edits. The host accepts the first change to each slider and merges independent changes. Switching back to Host keeps accepted values.
- Host edits save locally. Guest edits last for the current host session. Language stays local. The config file is BepInEx/config/Fariarx.GTFOBalance.cfg.

The regeneration cap is a percentage of maximum health. Other values scale the underlying game data. Enemy budgets and supply counts depend on the zone. Scripted alarm waves are unchanged. Weapon damage excludes sentry guns. The plugin does not change achievement settings.

## Source and feedback

[Source code and build instructions](https://github.com/Fariarx/GTFOBalance/blob/main/BUILD.md) · [Report a problem](https://github.com/Fariarx/GTFOBalance/issues)

Independent implementation inspired by the configurable difficulty of [GTFO.EZ](https://github.com/mindattic/Mods.GTFO.EZ). Built with AI assistance. Tested with local game startup and automated lobby simulations. Live multiplayer testing is still pending.
