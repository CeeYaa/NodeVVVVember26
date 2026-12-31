# Day 30 · Fractal

**The finale: a folding fractal with the pieces of the month folded inside.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

A folded square carries a smaller, turned one, and so on without end. On every third level a showcase sits in the corner: the 30 pieces of the month. A flies to the next one.

![Fractal](images/03_scene.jpg)

## What it does

| Control | What it does |
|---|---|
| Left stick, or LT / RT | zoom |
| Right stick | fold angle |
| A | next stop |
| Y | automatic tour |
| X | other seed |
| B | reset the fold |
| Mouse | drag up or down to zoom |
| Menu | help text on / off |

After 8 seconds without input the scene plays by itself.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play30.bat`**, or open `Play30.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 30` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Patch](images/04_patch.jpg)
*The patch `Day30` in `30_FRACTAL.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `DiveControl` | Stick, triggers and mouse become speed and fold angle. |
| `Dive` | Where are we in the fractal? |
| `Folding` | The fractal is a list of levels. The zoom runs in a circle without a seam. |
| `StopLabel` | The name of the next showcase. |
| `FractalInkDraw` | White is paper: only gray triangles, folds and showcases are drawn. |

### Build it yourself

[`Manual.md`](Manual.md) shows how to put this day together, step by step, with a plan and a picture for every step.

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 30.1 Zoom Forever | Every ring doubles in one round. Then it stands where the next one was. |
| 30.2 Fold a Square into Itself | Scale by 0.7071 and turn by an eighth. The corners touch the outer square. |
| 30.3 Travel with Stops | Split time into whole and rest. Bend only the rest, then add both again. |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play30.bat`](Play30.bat) | starts vvvv with this day. Double-click it |
| [`Play30.vl`](Play30.vl) | the window. Open this one if vvvv is already running |
| [`30_FRACTAL.vl`](30_FRACTAL.vl) | the scene itself, all nodes |
| [`.vvvv/work/30_FRACTAL.vls`](.vvvv/work/30_FRACTAL.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 29 · Chromatic](../29_CHROMATIC/README.md) · [All days](../README.md)
