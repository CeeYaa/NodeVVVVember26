# Day 16 · Wave

**Throw stones into a pond and watch the rings cross.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

A still pond. A stone falls and rings run out. A rhythm starts to throw stones too. The rings cross, cancel each other or grow.

![Wave](images/03_scene.jpg)

## What it does

| Control | What it does |
|---|---|
| A or click | throw a stone |
| RT | rain |
| Left stick or mouse | aim |
| Right stick | size of the stone |
| Y | rhythm |
| D-pad up / down | tempo |
| X / B | other pond |
| Menu | help text on / off |

After 8 seconds without input the scene plays by itself.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play16.bat`**, or open `Play16.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 16` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Patch](images/04_patch.jpg)
*The patch `Day16` in `16_WAVE.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `WaveControl` | Aim, throw, rain. |
| `Rhythm` | A beat of 16 steps throws stones too. |
| `StoneBox` | The last eight stones. |
| `Pond` | The wave equation. The memory is a picture: each pixel stores its height now and the height before. |
| `StoneInkDraw` | Stones and target in ink. |

### Build it yourself

[`Manual.md`](Manual.md) shows how to put this day together, step by step, with a plan and a picture for every step.

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 16.1 Send a Wave Outward | Take the time and subtract the distance. Far points move later. |
| 16.2 Let a Wave Get Smaller | Multiply the wave by a number below one, again and again per distance. |
| 16.3 Make Two Waves Beat | Mix two waves that are almost equally fast, half and half. They help each other, then cancel. |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play16.bat`](Play16.bat) | starts vvvv with this day. Double-click it |
| [`Play16.vl`](Play16.vl) | the window. Open this one if vvvv is already running |
| [`16_WAVE.vl`](16_WAVE.vl) | the scene itself, all nodes |
| [`.vvvv/work/16_WAVE.vls`](.vvvv/work/16_WAVE.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`shaders/`](shaders) | the shaders (SDSL) of this day |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 15 · Pearl](../15_PEARL/README.md) · [All days](../README.md) · [Day 17 · Caustics →](../17_CAUSTICS/README.md)
