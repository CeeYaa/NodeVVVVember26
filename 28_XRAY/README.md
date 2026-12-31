# Day 28 · X-ray

**X-raying the clockwork from day 5.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

Only the case is visible. A bar passes over it, and inside it the gears appear: one layer is light gray, two layers are hatched, three are cross-hatched.

![X-ray](images/03_scene.jpg)

## What it does

| Control | What it does |
|---|---|
| Left stick or mouse | move the bar |
| Right stick | width of the bar |
| RT / LT | faster / reverse |
| D-pad | layer |
| Y | next view |
| A | hold |
| X | phase |
| B | reset |
| Menu | help text on / off |

After 8 seconds without input the scene plays by itself.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play28.bat`**, or open `Play28.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 28` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Patch](images/04_patch.jpg)
*The patch `Day28` in `28_XRAY.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `ScanControl` | The scanner. |
| `Movement` | The gears from day 05. |
| `WatchCase` | The case, always visible. |
| `XrayInkDraw` | The hatching is already there. `ClipPath` shows it only on the gears. |

### Build it yourself

[`Manual.md`](Manual.md) shows how to put this day together, step by step, with a plan and a picture for every step.

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 28.1 Find Where Two Shapes Overlap | Ask both circles. Only where both say yes there is metal behind metal. |
| 28.2 Cross Two Hatchings | Draw the lines once. The same layer turned by a quarter makes it darker. |
| 28.3 Stop a Motion with One Click | Count the clicks. Odd means stop, even means go. |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play28.bat`](Play28.bat) | starts vvvv with this day. Double-click it |
| [`Play28.vl`](Play28.vl) | the window. Open this one if vvvv is already running |
| [`28_XRAY.vl`](28_XRAY.vl) | the scene itself, all nodes |
| [`.vvvv/work/28_XRAY.vls`](.vvvv/work/28_XRAY.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 27 · Ghost](../27_GHOST/README.md) · [All days](../README.md) · [Day 29 · Chromatic →](../29_CHROMATIC/README.md)
