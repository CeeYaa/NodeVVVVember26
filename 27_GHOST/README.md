# Day 27 · Ghost

**A ghost haunting my cabinet of curiosities.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

A dark hall with six showcases from earlier days. A sheet ghost drifts around, hides behind a showcase and peeks out. Your lantern finds it, it is startled and flits away. A counter remembers how often you found it.

![Ghost](images/03_scene.jpg)

## What it does

| Control | What it does |
|---|---|
| Left stick | walk |
| Right stick | aim the lantern |
| A or RT | hold for a wide beam |
| X | other seed |
| B | back to the centre |
| Mouse | aims, hold for a wide beam |
| Menu | help text on / off |

After 8 seconds without input the scene plays by itself.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play27.bat`**, or open `Play27.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 27` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Patch](images/04_patch.jpg)
*The patch `Day27` in `27_GHOST.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `LanternControl` | The player with the lantern. |
| `Haunting` | The state machine of the ghost. |
| `Sheet` | The sheet: a half circle as head, a zigzag hem. |
| `Cabinet` | The hall. |
| `GhostInkDraw` | Only the order of the layers decides what is in front. |

### Build it yourself

[`Manual.md`](Manual.md) shows how to put this day together, step by step, with a plan and a picture for every step.

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 27.1 Reveal After a Long Look | A stopwatch runs only while you are near. Leaving sets it back to zero. |
| 27.2 Jump to a New Place per Click | Count the clicks and use the number as the seed. |
| 27.3 Tremble When You Come Near | Map the distance to an amplitude. Near is strong, far is calm. |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play27.bat`](Play27.bat) | starts vvvv with this day. Double-click it |
| [`Play27.vl`](Play27.vl) | the window. Open this one if vvvv is already running |
| [`27_GHOST.vl`](27_GHOST.vl) | the scene itself, all nodes |
| [`.vvvv/work/27_GHOST.vls`](.vvvv/work/27_GHOST.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 26 · Bioluminescent](../26_BIOLUMINESCENT/README.md) · [All days](../README.md) · [Day 28 · X-ray →](../28_XRAY/README.md)
