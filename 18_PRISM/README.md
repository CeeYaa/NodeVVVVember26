# Day 18 · Prism

**Split the light, hit the targets: a tiny prism puzzle.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

A white beam hits glass and breaks into three lines: thick is red, medium is green, thin is blue. Turn the glass until every line hits its ring, then comes the next level.

![Prism](images/03_scene.jpg)

## What it does

| Control | What it does |
|---|---|
| LB / RB | select a glass |
| Left stick, or LT / RT | turn it |
| A | next level, when solved |
| X | previous level |
| B | reset |
| Mouse | drag turns the nearest glass |
| Menu | help text on / off |

After 8 seconds without input the scene plays by itself.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play18.bat`**, or open `Play18.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 18` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Patch](images/04_patch.jpg)
*The patch `Day18` in `18_PRISM.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `PrismControl` | Buttons become turns. |
| `PrismPuzzle` | Remembers level and angles, follows the light and checks the targets. |
| `TurnGlass` | Selects one glass and turns it. |
| `PrismInkDraw` | Colour becomes line thickness. |

### Build it yourself

[`Manual.md`](Manual.md) shows how to put this day together, step by step, with a plan and a picture for every step.

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 18.1 Bounce a Ray Off a Mirror | The new angle is two times the mirror angle minus the old angle. |
| 18.2 Split Light into a Fan | One angle plus a small step per index makes a fan. |
| 18.3 Test If a Ray Hits | Cross of a direction and a point is the distance from the point to the line. |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play18.bat`](Play18.bat) | starts vvvv with this day. Double-click it |
| [`Play18.vl`](Play18.vl) | the window. Open this one if vvvv is already running |
| [`18_PRISM.vl`](18_PRISM.vl) | the scene itself, all nodes |
| [`.vvvv/work/18_PRISM.vls`](.vvvv/work/18_PRISM.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 17 · Caustics](../17_CAUSTICS/README.md) · [All days](../README.md) · [Day 19 · Shimmer →](../19_SHIMMER/README.md)
