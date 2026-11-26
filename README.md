# Improved Plant Scanner

A **Probably Stolen** mod that turns the plant analyser into a toggle tool and
adds a plant-state readout to plant tooltips.

## Features

- **Toggle mode** — double-click the plant analyser to toggle it on/off. While
  on, the tool icon shows a green scanner screen and plant tooltips gain a
  `Plant analysis` section.
- **Plant analysis tooltip**:
  - optimal nutriment range, with the water's current -> after-night mineral
    percentage,
  - mineral use per growth stage,
  - water usage per day,
  - contaminant sensitivity plus the real maximum safe contaminant percentage,
  - growth score after one night, or a first-night `Growth Score Prediction`
    for a seed that is sitting in a hydroponic but has not started growing.
- **Detailed analyser window** — the growth score line is extended with the
  projected harvest score, and the sensitivity line shows the real contaminant
  threshold.
- **Old use still available** — right-click the plant analyser and choose
  **Activate** to use it on a seed or a hydroponic as before.

## Install

1. Copy the `ImprovedPlantScanner` folder from `dist/` into
   `<Probably Stolen>/Mods/`.
2. Enable and trust **Improved Plant Scanner** in the game's Mods screen.
3. Restart the game.

## Build

```powershell
.\build.ps1 -GameDir "E:\SteamLibrary\steamapps\common\Probably Stolen" -Install
```

The script builds `ImprovedPlantScanner.dll` and copies the mod, including the
icon textures, into the game's Mods folder.

## Notes

- Text is currently hard-coded in English.
- The growth and contaminant calculations mirror the vanilla hydroponic logic.
