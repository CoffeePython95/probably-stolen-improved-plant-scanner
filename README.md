# Improved Plant Scanner

A **Probably Stolen** mod that turns the plant analyser into a toggle tool and
adds a plant-state readout to plant tooltips.

## Features

- **Toggle mode** — double-click the plant analyser to toggle it on/off. While
  on, the tool icon shows a green scanner screen and plant tooltips gain a
  `Plant analysis` section.
- **Plant analysis tooltip**:
  - optimal nutriment range, with the water's current -> after-day mineral
    percentage,
  - mineral use per growth stage,
  - water usage per day,
  - contaminant sensitivity plus the maximum safe percentage per contaminant,
  - growth score after one day and at harvest, or a `Growth Score Prediction`
    for a seed that is sitting in a hydroponic but has not started growing.
- **Detailed analyser window** — the growth score line is extended with the
  after-day and harvest scores, and the sensitivity line shows the real
  contaminant threshold.
- **Old use still available** — right-click the plant analyser and choose
  **Activate** to use it on a seed or a hydroponic as before.

## Install (players)

No build tools are needed.

1. Go to the [latest release](../../releases/latest).
2. Download `ImprovedPlantScanner-v<version>.zip`.
3. Extract the `ImprovedPlantScanner` folder from the zip into:

   ```text
   <Steam library>\steamapps\common\Probably Stolen\Mods\
   ```

   The result should look like:

   ```text
   Probably Stolen\Mods\ImprovedPlantScanner\manifest.xml
   Probably Stolen\Mods\ImprovedPlantScanner\ImprovedPlantScanner.dll
   ```

4. Start the game, open **Mods**, trust/enable **Improved Plant Scanner**, and
   restart.

The mod targets **Probably Stolen 1.0.1.5**.

## Usage

Double-click the plant analyser in your inventory to turn the readout on or
off. With it on, hover a plant, seed, or hydroponic to see the `Plant analysis`
section. The same data appears in the detailed analyser window when the
analyser is used on a target.

Right-click the analyser and choose **Activate** to keep the original
target-selection behaviour.

## Settings

The game's **Mods** screen shows:

- **Improved plant scanner** — turn the tooltip readout and the toggle
  behaviour on or off.

## Build from source

Requirements:

- Probably Stolen installed locally.
- .NET 8 SDK.

From this folder:

```powershell
.\build.ps1 -GameDir "E:\SteamLibrary\steamapps\common\Probably Stolen"
```

This produces:

```text
dist\ImprovedPlantScanner\                  unpacked mod folder
dist\ImprovedPlantScanner-v1.0.0.zip       release archive
```

To build, package and install directly into the local game:

```powershell
.\build.ps1 -GameDir "E:\SteamLibrary\steamapps\common\Probably Stolen" -Install
```

Then enable/trust the mod in the game's **Mods** screen and restart. Pass
`-GameDir` if the game is installed elsewhere.

The build uses the game's own `Assembly-CSharp.dll`, so it cannot be compiled
on a machine without the game installed.

## License

[MIT](LICENSE)
