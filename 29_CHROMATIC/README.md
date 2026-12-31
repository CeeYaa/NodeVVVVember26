# Day 29 · Chromatic

**Every piece of this month, as one cloud of colour, drawn without colour.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

A cloud of dots turns around an axis. A ring wanders from day to day. On the right, five hatched fields explain the colours of that day: the angle is the hue, the density is the saturation.

![Chromatic](images/03_scene.jpg)

## What it does

| Control | What it does |
|---|---|
| Left stick | turn |
| Right stick | zoom |
| A | next day |
| D-pad | block of ten days |
| X | new scatter |
| B | reset |
| Mouse | drag to turn, click to pick |
| Menu | help text on / off |

After 8 seconds without input the scene plays by itself.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play29.bat`**, or open `Play29.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 29` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Patch](images/04_patch.jpg)
*The patch `Day29` in `29_CHROMATIC.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `OrbitControl` | The cloud in your hand. |
| `ColorCloud` | A colour space as a cloud of dots. |
| `DayPick` | The chosen day. |
| `ChromaInkDraw` | Colour as hatching. |

### Build it yourself

[`Manual.md`](Manual.md) shows how to put this day together, step by step, with a plan and a picture for every step.

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 29.1 Show a Colour as an Angle | Any value from 0 to 1 can be a direction. Then you need no colour. |
| 29.2 Make a Cloud Dense in the Middle | Multiply each point by its own length. Short ones get shorter. |
| 29.3 Fake a Carousel | Cosine moves x, sine changes the size. The eye sees depth. |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play29.bat`](Play29.bat) | starts vvvv with this day. Double-click it |
| [`Play29.vl`](Play29.vl) | the window. Open this one if vvvv is already running |
| [`29_CHROMATIC.vl`](29_CHROMATIC.vl) | the scene itself, all nodes |
| [`.vvvv/work/29_CHROMATIC.vls`](.vvvv/work/29_CHROMATIC.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 28 · X-ray](../28_XRAY/README.md) · [All days](../README.md) · [Day 30 · Fractal →](../30_FRACTAL/README.md)
