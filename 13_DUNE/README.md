# Day 13 · Dune

**Steer the wind, move the sun, watch the dunes drift.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

Noon, almost no shadow. The sun sinks and the shadows grow long. The wind turns, the crests wander and bend, and in a storm the grains fly.

![Dune](images/03_scene.jpg)

## What it does

| Control | What it does |
|---|---|
| Left stick | wind |
| Right stick left / right, or LT / RT | time of day |
| Y | next example |
| B | back to the time of the example |
| A / X | new dunes |
| Mouse | drag for a gust |
| Menu | help text on / off |

After 8 seconds without input the scene plays by itself.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play13.bat`**, or open `Play13.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 13` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Patch](images/04_patch.jpg)
*The patch `Day13` in `13_DUNE.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `DuneControl` | Time, wind and examples. |
| `Wind` | Turns softly and pushes the dunes. |
| Shaders `DuneField`, `DuneInk` | The dunes have no memory: each height follows directly from place, wind and the way travelled. Then light, shadow and ink. |
| `DuneInkDraw` | Grains, sun and wind arrow. |

### Build it yourself

[`Manual.md`](Manual.md) shows how to put this day together, step by step, with a plan and a picture for every step.

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 13.1 Lean a Wave with the Wind | Push each point sideways by its own height. The top moves most. |
| 13.2 Cast a Long Shadow | Shadow length is cosine divided by sine of the sun angle, times the height. |
| 13.3 Shade Only One Side | Where the curve goes up and where it goes down is the sign of its slope. |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play13.bat`](Play13.bat) | starts vvvv with this day. Double-click it |
| [`Play13.vl`](Play13.vl) | the window. Open this one if vvvv is already running |
| [`13_DUNE.vl`](13_DUNE.vl) | the scene itself, all nodes |
| [`.vvvv/work/13_DUNE.vls`](.vvvv/work/13_DUNE.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`shaders/`](shaders) | the shaders (SDSL) of this day |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 12 · Erosion](../12_EROSION/README.md) · [All days](../README.md) · [Day 14 · Shell →](../14_SHELL/README.md)
