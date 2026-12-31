# Day 12 · Erosion

**Make it rain: wear down a mountain range.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

An island made of contour lines. A cloud moves over it, rain falls, streams join and dig valleys. After a while it is a different island.

![Erosion](images/03_scene.jpg)

## What it does

| Control | What it does |
|---|---|
| Left stick | move the cloud |
| RT | rain |
| A | cloudburst |
| Y | next example of rain |
| X / B | other mountain |
| Right stick | size of the cloud |
| D-pad | number of contour lines |
| Mouse or touch | the cloud follows, hold for a downpour |
| Menu | help text on / off |

After 8 seconds without input the scene plays by itself.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play12.bat`**, or open `Play12.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 12` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Patch](images/04_patch.jpg)
*The patch `Day12` in `12_EROSION.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `ErosionControl` | Leads the cloud and measures out the rain. |
| `Terrain` | The memory is a picture on the graphics card: every pixel stores height, water, trace and flow. The shaders are in `shaders/`. |
| `CloudInkDraw` | Cloud and rain in ink. |

### Build it yourself

[`Manual.md`](Manual.md) shows how to put this day together, step by step, with a plan and a picture for every step.

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 12.1 Draw Contour Lines | Count the height in steps and light only the start of every step. The 10 keeps it above zero. |
| 12.2 Roll Downhill | Go a small step against the slope in every frame. You end in the valley. |
| 12.3 Wear Down the Peaks | Min keeps the smaller value. A sinking limit cuts the peaks first. |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play12.bat`](Play12.bat) | starts vvvv with this day. Double-click it |
| [`Play12.vl`](Play12.vl) | the window. Open this one if vvvv is already running |
| [`12_EROSION.vl`](12_EROSION.vl) | the scene itself, all nodes |
| [`.vvvv/work/12_EROSION.vls`](.vvvv/work/12_EROSION.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`shaders/`](shaders) | the shaders (SDSL) of this day |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 11 · Cavernous](../11_CAVERNOUS/README.md) · [All days](../README.md) · [Day 13 · Dune →](../13_DUNE/README.md)
