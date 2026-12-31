# Day 21 · Sunbeam

**A sunbeam in a Berlin room. You choose the hour.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

The room lies in gray. At eleven, light falls through four panes, and the patch wanders over the floor. Open the window and the dust whirls up. Jump to December and the beam reaches the wall.

![Sunbeam](images/03_scene.jpg)

## What it does

| Control | What it does |
|---|---|
| Left stick | time |
| Right stick | time, fine |
| Y | next date |
| RT | more dust |
| A | open the window |
| X | other seed |
| B | reset |
| Mouse | lower third of the picture sets the time |
| Menu | help text on / off |

After 8 seconds without input the scene plays by itself.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play21.bat`**, or open `Play21.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 21` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Patch](images/04_patch.jpg)
*The patch `Day21` in `21_SUNBEAM.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `SunControl` | The hand on the clock. The position of the sun is calculated, nothing comes from the internet. |
| `WindowLight` | Four panes, each one beam. |
| `Dust` | 1600 grains, visible only in the light. |
| `SunbeamInkDraw` | The light is a gap in the gray. |

### Build it yourself

[`Manual.md`](Manual.md) shows how to put this day together, step by step, with a plan and a picture for every step.

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 21.1 Switch Between Day and Night | The sun is a sine. Above zero it is day, below zero it is night. |
| 21.2 Show Dust Only in the Sunbeam | A beam is a band. Take the slanted line away from x and test if the rest is small. |
| 21.3 Drift Like Dust | Give each point its own place in the noise. All drift, none together. |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play21.bat`](Play21.bat) | starts vvvv with this day. Double-click it |
| [`Play21.vl`](Play21.vl) | the window. Open this one if vvvv is already running |
| [`21_SUNBEAM.vl`](21_SUNBEAM.vl) | the scene itself, all nodes |
| [`.vvvv/work/21_SUNBEAM.vls`](.vvvv/work/21_SUNBEAM.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 20 · Smoke](../20_SMOKE/README.md) · [All days](../README.md) · [Day 22 · Lens →](../22_LENS/README.md)
