# Day 11 · Cavernous

**A cave you only see by torchlight.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

A dot with a circle of light stands in white nothing. When you walk, walls appear and sink away again. Where you have been, a gray stain of memory stays. Five finds are hidden in every cave.

![Cavernous](images/03_scene.jpg)

## What it does

| Control | What it does |
|---|---|
| Left stick | walk |
| Right stick up / down, or LT / RT | size of the torch |
| A / B | new cave / previous cave |
| Mouse | hold to walk to the pointer |
| Menu | help text on / off |

After 8 seconds without input the scene plays by itself.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play11.bat`**, or open `Play11.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 11` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Patch](images/04_patch.jpg)
*The patch `Day11` in `11_CAVERNOUS.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `CaveMap` | Noise becomes a cave on 52 × 32 cells: random start, smoothed four times, then flooded from the centre so that every open cell can be reached. |
| `Walker` | Walks, slides along walls and collects the finds. |
| `Torch` | Casts rays to see what the torch shows, and remembers what was seen. |
| `CaveInkDraw` | White is light, gray is memory. |

### Build it yourself

[`Manual.md`](Manual.md) shows how to put this day together, step by step, with a plan and a picture for every step.

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 11.1 Light Only What Is Near | Compare the distance to the mouse with a radius. Every point decides for itself. |
| 11.2 Remember What You Saw | A FlipFlop inside a region gives each point its own memory. |
| 11.3 Cut a Cave Out of Noise | Noise above a limit is wall, below it is open. One comparison makes rock. |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play11.bat`](Play11.bat) | starts vvvv with this day. Double-click it |
| [`Play11.vl`](Play11.vl) | the window. Open this one if vvvv is already running |
| [`11_CAVERNOUS.vl`](11_CAVERNOUS.vl) | the scene itself, all nodes |
| [`.vvvv/work/11_CAVERNOUS.vls`](.vvvv/work/11_CAVERNOUS.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 10 · Geode](../10_GEODE/README.md) · [All days](../README.md) · [Day 12 · Erosion →](../12_EROSION/README.md)
