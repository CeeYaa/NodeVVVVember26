# Day 17 · Caustics

**Light dancing on the pool floor.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

A pool from above. Wind drives waves, and the light gathers into a net on the tiles. The sun moves, and the shadow of the wall moves with it. A drop pulls a ring through the net.

![Caustics](images/03_scene.jpg)

## What it does

| Control | What it does |
|---|---|
| Left stick | move the sun |
| A | drop |
| Right stick up / down | depth of the water |
| Y | wind |
| Mouse | drag the sun, click for a drop |
| Menu | help text on / off |

After 8 seconds without input the scene plays by itself.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play17.bat`**, or open `Play17.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 17` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Patch](images/04_patch.jpg)
*The patch `Day17` in `17_CAUSTICS.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `PoolControl` | Sun, drops, depth, wind. |
| `Pool` | The same water as on day 16, in a rectangle and with wind. |
| Shader `PoolInk` | Refraction: where does the light land on the floor? |
| `SunInkDraw` | The sun at the edge of the picture. |

### Build it yourself

[`Manual.md`](Manual.md) shows how to put this day together, step by step, with a plan and a picture for every step.

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 17.1 Bend Light Through Water | Every ray is pushed by the slope of the wave. Where rays meet it gets bright. |
| 17.2 Wobble the Tiles | Move x with a wave of y. Straight lines start to swim. |
| 17.3 Slide Along a Square Frame | Divide a direction by its longer side. The circle becomes a square. |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play17.bat`](Play17.bat) | starts vvvv with this day. Double-click it |
| [`Play17.vl`](Play17.vl) | the window. Open this one if vvvv is already running |
| [`17_CAUSTICS.vl`](17_CAUSTICS.vl) | the scene itself, all nodes |
| [`.vvvv/work/17_CAUSTICS.vls`](.vvvv/work/17_CAUSTICS.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`shaders/`](shaders) | the shaders (SDSL) of this day |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 16 · Wave](../16_WAVE/README.md) · [All days](../README.md) · [Day 18 · Prism →](../18_PRISM/README.md)
