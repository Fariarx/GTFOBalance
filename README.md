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
| Advanced | Regeneration speed, fall damage, walking, sprinting, crouching, ladder speed, jump velocity, air supply, suffocation damage, double jump, second jump power and four pack effects |
| Settings | Local menu language. English, Russian, German, French or Spanish |

**Pack effects** are the last four rows of Advanced. Each ranges from 0% to 300% of the normal amount per use in steps of 5 percentage points. All presets use 100%. Adjust healing, ammo for both guns, charge for tools and sentries, and infection removal separately. For example, 150% gives 1.5 times the usual amount, up to the normal capacity. At 0% a use can still consume a charge without restoring anything. The Expedition tab controls how much is placed in each zone.

**Double jump** is off in every preset. In Advanced, enable it with Left/Right or Enter/A. Press the normal jump button a second time in the air after jumping from the ground. Holding the button or walking off a ledge does not grant another jump. Second jump power sets vertical launch speed to 50–150% of the configured first jump speed (default 100%). Fall damage still follows your fall damage setting. This applies to human players using the mod. Use version 1.2.0 on every machine because earlier versions use a different lobby message format.

Profiles apply only to the current tab. **Custom** recalls the last manual combination when switching back from a preset in the same game session. Use **Original** on all three balance tabs to reset the values.

Version 1.2.0 uses keyboard and XInput gamepad controls only. Mouse interaction has been removed. The highlighted tab has focus when the menu opens.

| Action | Keyboard | XInput controller |
| --- | --- | --- |
| Open or close | F6 | Back + Start (View + Menu) |
| Move between rows | Up / Down | D-pad or left stick up / down |
| Switch tabs while on the tab strip, change an option or adjust a slider | Left / Right | D-pad or left stick left / right |
| Switch tabs from any row | Shift+Tab / Tab | LB / RB |
| Confirm a preset or editing permission | Enter or Space | A |
| Apply and close | Esc | B |

From the tab strip, move down to presets, then down again to the first slider. Hosts can move up from the strip to select **Host** or **All**. In Settings, move down and use left/right to pick your language. Settings also works before joining a lobby.

Highlight a slider to see its effect, range and original value below the divider. Players without editing rights can browse the same descriptions. Health ranges from 5% to 300%, gun damage and ammo from 0% to 300%, regeneration limit from 0% to 100%, and friendly fire from 0% to 200%. The regeneration limit is a share of maximum health. The other percentages scale the original values.

Sliders change in steps of five percentage points. Changes apply after half a second without input. Confirm on a slider to apply immediately. Balance changes lock when generation starts.

- **Host** is the default. Other players see gray controls.
- **All** lets players suggest edits. The host accepts the first change to each slider and merges independent changes. Switching back to Host keeps accepted values.
- Host edits save locally. Guest edits last for the current host session. Language stays local. The config file is BepInEx/config/Fariarx.GTFOBalance.cfg.

The regeneration cap is a percentage of maximum health. Other values scale the underlying game data. Enemy budgets and supply counts depend on the zone. Scripted alarm waves are unchanged. Weapon damage excludes sentry guns. The plugin does not change achievement settings.

## Source and feedback

[Source code and build instructions](https://github.com/Fariarx/GTFOBalance/blob/main/BUILD.md) · [Report a problem](https://github.com/Fariarx/GTFOBalance/issues)

Independent implementation inspired by the configurable difficulty of [GTFO.EZ](https://github.com/mindattic/Mods.GTFO.EZ). Built with AI assistance. Tested with local game startup and automated lobby simulations. Live multiplayer testing is still pending.
