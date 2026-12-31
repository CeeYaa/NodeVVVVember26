# Day 19 · Shimmer

**A sequin wall that shimmers when the light tilts.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

1144 sequins on a wall. The light tilts and the shine wanders over them. Wipe down and they flip to black, wipe up and they are white again.

![Shimmer](images/03_scene.jpg)

## What it does

| Control | What it does |
|---|---|
| Right stick | tilt the light |
| Left stick | move the brush |
| A | hold and move to sweep: down is black, up is white |
| X | next pattern |
| Y | blank |
| Mouse | drag to sweep |
| Menu | help text on / off |

After 8 seconds without input the scene plays by itself.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play19.bat`**, or open `Play19.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 19` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Patch](images/04_patch.jpg)
*The patch `Day19` in `19_SHIMMER.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `ShimmerControl`, `BrushHand` | A lamp and a hand. |
| `Lamp` | The light follows the stick or wanders alone. |
| `SequinWall` | Each sequin remembers only one number: 0 is white, 1 is black. |
| `FlipShapes`, `ShimmerInkDraw` | Turning sequins are narrow ellipses, drawn as ink dots. |

### Build it yourself

[`Manual.md`](Manual.md) shows how to put this day together, step by step, with a plan and a picture for every step.

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 19.1 Turn a Coin Without 3D | A flat circle whose width follows a cosine looks like a turning coin. |
| 19.2 Sparkle Only for a Moment | A high power keeps the top of a wave and presses the rest to zero. |
| 19.3 Lay Bricks | DIV gives the row, MOD the column. Every second row moves by half. |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play19.bat`](Play19.bat) | starts vvvv with this day. Double-click it |
| [`Play19.vl`](Play19.vl) | the window. Open this one if vvvv is already running |
| [`19_SHIMMER.vl`](19_SHIMMER.vl) | the scene itself, all nodes |
| [`.vvvv/work/19_SHIMMER.vls`](.vvvv/work/19_SHIMMER.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 18 · Prism](../18_PRISM/README.md) · [All days](../README.md) · [Day 20 · Smoke →](../20_SMOKE/README.md)
