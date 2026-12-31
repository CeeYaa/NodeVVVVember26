# Day 22 · Lens

**Making the lens itself visible.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

A shelf with a shell, a crystal, a clock, a feather and a vase. A magnifying glass moves over it, and the things grow and bend. The focus pumps and the lines double.

![Lens](images/03_scene.jpg)

## What it does

| Control | What it does |
|---|---|
| Left stick or mouse | move the lens |
| LT / RT | focus |
| Right stick | magnify and distort |
| D-pad left / right | size |
| Y | other glass, for example fisheye |
| B | reset |
| Menu | help text on / off |

After 8 seconds without input the scene plays by itself.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play22.bat`**, or open `Play22.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 22` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Patch](images/04_patch.jpg)
*The patch `Day22` in `22_LENS.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `LensControl` | The hand on the lens. |
| `LensScene` | The shelf, made of lines. |
| `LensOptics` | The lens only moves the points of the lines. |
| `LensInkDraw` | Ink, glass and handle. |

### Build it yourself

[`Manual.md`](Manual.md) shows how to put this day together, step by step, with a plan and a picture for every step.

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 22.1 Magnify Around a Point | Subtract the centre, scale, add the centre again. |
| 22.2 Build a Fish-Eye | Zoom strongly in the middle and not at all at the edge. |
| 22.3 Make a Lens Fringe | Draw the same picture three times, each a little bigger. Only the edge splits. |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play22.bat`](Play22.bat) | starts vvvv with this day. Double-click it |
| [`Play22.vl`](Play22.vl) | the window. Open this one if vvvv is already running |
| [`22_LENS.vl`](22_LENS.vl) | the scene itself, all nodes |
| [`.vvvv/work/22_LENS.vls`](.vvvv/work/22_LENS.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 21 · Sunbeam](../21_SUNBEAM/README.md) · [All days](../README.md) · [Day 23 · Analogue →](../23_ANALOGUE/README.md)
