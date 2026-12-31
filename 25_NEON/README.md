# Day 25 · Neon

**Draw a word, get a neon sign.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

A brick wall and wet pavement. You draw a line, and it becomes a glass tube with holders and a gray glow. It is mirrored in the water. One tube flickers and fails.

![Neon](images/03_scene.jpg)

## What it does

| Control | What it does |
|---|---|
| Mouse, or hold A | draw |
| Left stick | move the pen |
| Right stick | move the pen, fine |
| B | undo |
| X | clear |
| Y | write a word |
| RT | flicker |
| Menu | help text on / off |

After 8 seconds without input the scene plays by itself.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play25.bat`**, or open `Play25.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 25` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Patch](images/04_patch.jpg)
*The patch `Day25` in `25_NEON.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `PenControl` | Where the pen is and what the buttons do. |
| `Tube` | One glass tube. |
| `SignWriter` | Collects lines and writes words. |
| `Lamps` | Flicker and reflection. |
| `Alley` | Bricks and pavement. |
| `NeonInkDraw` | The glow is a wide gray line. |

### Build it yourself

[`Manual.md`](Manual.md) shows how to put this day together, step by step, with a plan and a picture for every step.

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 25.1 Move Only After a Real Step | Keep the old point until the mouse is far enough away. |
| 25.2 Make a Tube from Two Lines | Draw the same line twice: thick and white, then thinner and black. |
| 25.3 Start Like a Neon Tube | Noise plus a rising number. First it flickers, later the noise can not win. |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play25.bat`](Play25.bat) | starts vvvv with this day. Double-click it |
| [`Play25.vl`](Play25.vl) | the window. Open this one if vvvv is already running |
| [`25_NEON.vl`](25_NEON.vl) | the scene itself, all nodes |
| [`.vvvv/work/25_NEON.vls`](.vvvv/work/25_NEON.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 24 · Halation](../24_HALATION/README.md) · [All days](../README.md) · [Day 26 · Bioluminescent →](../26_BIOLUMINESCENT/README.md)
