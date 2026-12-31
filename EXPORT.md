# Make a program out of a day

A program (`.exe`) starts without vvvv. You can give it to somebody, put it on a second computer, or bring it to a Steam Deck.

## What you need

| What | Where to get it | Why |
|---|---|---|
| vvvv gamma 8.1 or newer | [visualprogramming.net](https://visualprogramming.net) | it contains the exporter `vvvvc.exe` |
| .NET 10 SDK, x64 | [dotnet.microsoft.com/download](https://dotnet.microsoft.com/download) | the exporter builds the program with it |
| 1 GB of free disk space per program | | the result has about 320 MB, the rest is for building |
| Internet, the first time | | the packages are downloaded |

The computer where the program **runs** needs nothing: no vvvv and no .NET. Both are inside.

## The short way

Open PowerShell in the main folder of this repository:

```powershell
powershell -ExecutionPolicy Bypass -File tools\export.ps1 01
```

One day takes about a minute. The result is `export\Play01\Play01.exe`.

| Command ends with | What you get |
|---|---|
| `01` | day 01 |
| `01,07,12` | three days, one after the other |
| `All` | the app with all 30 days: `export\NODEVVVVEMBER26\NODEVVVVEMBER26.exe` |
| `01 -SteamOS` | day 01, prepared for the Steam Deck, in `export\SteamDeck\`, see [STEAMOS.md](STEAMOS.md) |
| `All -SteamClient` | the app for Steam on Windows, in `export\SteamClientWindows\` |
| `01 -Vvvv "D:\vvvv_gamma_8.1-win-x64"` | uses the vvvv in this folder |

Always pass on the **whole folder**, not only the `.exe`. The folder `export/` is in `.gitignore`: it is too big for GitHub. To offer a program for download, zip its folder and attach it to a GitHub release.

## By hand, inside vvvv

1. Open `NN_NAME/PlayNN.vl`.
2. Choose *Export…* in the main menu, or press F10. Choose *Windows*, *x64*.
3. If there is a setting for the paths of assets, choose *relative to output*.
4. Copy the data files next to the `.exe`. vvvv does not do that by itself:

| Program | Copy | to |
|---|---|---|
| Day 07 | `07_TREE/data` | `data` next to the `.exe` |
| All 30 days | `07_TREE/data` | `data` next to the `.exe` |
| All 30 days | `All_in_One/rive/*.riv` | `rive` next to the `.exe` |

All other days have no data files.

## By hand, on the command line

This is what the script does. Both paths must be absolute.

```powershell
& "C:\Program Files\vvvv\vvvv_gamma_8.1-win-x64\vvvvc.exe" "D:\NodeVVVVember26\01_ORIGAMI\Play01.vl" --output-directory "D:\NodeVVVVember26\export" --rid win-x64 --platform x64 --output-type WinExe --asset-behavior RelativeToOutput
```

Add `--self-contained false` for a smaller program. Then the other computer needs the .NET Desktop Runtime.

## If something goes wrong

| Problem | Solution |
|---|---|
| “No vvvv gamma 8.1 or newer found” | vvvv is in another folder. Add `-Vvvv "<folder of vvvv>"`. |
| The export fails | Read `export\PlayNN.log`. Often the .NET SDK is missing: `dotnet --list-sdks` must show a line. |
| “Access denied” or “file is locked” | Close the exported program, then export again. |
| Day 07 shows 23 leaves instead of 249 | The folder `data` is missing next to the `.exe`. |
| The Rive menu in the app stays empty | The folder `rive` is missing next to the `.exe`. |
| Windows warns about an unknown publisher | The program is not signed. Choose *More info*, then *Run anyway*, if you built it yourself. |

## Licence of vvvv

vvvv gamma is free for non-commercial use. For paid work you need a [commercial licence](https://visualprogramming.net).
