# Day 15 · Pearl

**A bowl of pearls. Tilt it, shake it, pour in more.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

A necklace breaks and the pearls rattle into a bowl. Tilt it and they all roll to the rim and circle. One jolt, and some jump out onto the table.

![Pearl](images/03_scene.jpg)

## What it does

| Control | What it does |
|---|---|
| Left stick | tilt |
| Right stick | slide the bowl |
| RT | shake |
| A / X | drop one / a handful |
| Y | next example |
| B | empty the bowl |
| D-pad left / right | size of the pearls |
| Mouse | drag the bowl, click to drop |
| Menu | help text on / off |

After 8 seconds without input the scene plays by itself.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play15.bat`**, or open `Play15.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 15` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Patch](images/04_patch.jpg)
*The patch `Day15` in `15_PEARL.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `Pearl` | One pearl is a record: place, speed, radius, height, fall. |
| `PearlControl`, `BowlHand` | The hand that moves the bowl. |
| `PearlBox` | Fall, roll, collide and jump over the rim. |
| `BowlLayer`, `PearlLayer` | The bowl from four circles; one stencil for many pearls. |

### Build it yourself

[`Manual.md`](Manual.md) shows how to put this day together, step by step, with a plan and a picture for every step.

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 15.1 Keep a Ball in a Bowl | Shorten the way from the middle, but keep the direction. |
| 15.2 Push Two Pearls Apart | If the distance is too small, use the smallest allowed distance instead. |
| 15.3 Turn the Shine to the Light | The bright spot sits on the side of the light, always at the same distance. |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play15.bat`](Play15.bat) | starts vvvv with this day. Double-click it |
| [`Play15.vl`](Play15.vl) | the window. Open this one if vvvv is already running |
| [`15_PEARL.vl`](15_PEARL.vl) | the scene itself, all nodes |
| [`.vvvv/work/15_PEARL.vls`](.vvvv/work/15_PEARL.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 14 · Shell](../14_SHELL/README.md) · [All days](../README.md) · [Day 16 · Wave →](../16_WAVE/README.md)
