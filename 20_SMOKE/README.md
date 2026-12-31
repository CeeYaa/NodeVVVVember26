# Day 20 · Smoke

**Incense smoke you can steer.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

A thin, smooth thread of smoke rises from an incense stick and falls apart into swirls. A draft comes from the left, then from the right. A puff sends up a thick cloud.

![Smoke](images/03_scene.jpg)

## What it does

| Control | What it does |
|---|---|
| Left stick | draft |
| Right stick | adds half a draft |
| A or RT | puff |
| B | clear the air |
| X | new air |
| Mouse | hold to stir |
| Menu | help text on / off |

After 8 seconds without input the scene plays by itself.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play20.bat`**, or open `Play20.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 20` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Patch](images/04_patch.jpg)
*The patch `Day20` in `20_SMOKE.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `SmokeControl` | Draft, puff, stirring. |
| `Smoke` | Air that cannot be compressed (Stable Fluids, Jos Stam 1999), in three shaders one after the other. |
| `StickInkDraw` | Holder, stick, glow and ash. |

### Build it yourself

[`Manual.md`](Manual.md) shows how to put this day together, step by step, with a plan and a picture for every step.

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 20.1 Let Smoke Rise | Read noise at height plus time, and multiply it with the height. Calm below, wild above. |
| 20.2 Turn Noise into Wind | Use noise as an angle. Neighbours then point in almost the same direction. |
| 20.3 Push Points Out of the Way | Divide by the distance twice. Near points move far, far points stay. |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play20.bat`](Play20.bat) | starts vvvv with this day. Double-click it |
| [`Play20.vl`](Play20.vl) | the window. Open this one if vvvv is already running |
| [`20_SMOKE.vl`](20_SMOKE.vl) | the scene itself, all nodes |
| [`.vvvv/work/20_SMOKE.vls`](.vvvv/work/20_SMOKE.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`shaders/`](shaders) | the shaders (SDSL) of this day |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 19 · Shimmer](../19_SHIMMER/README.md) · [All days](../README.md) · [Day 21 · Sunbeam →](../21_SUNBEAM/README.md)
