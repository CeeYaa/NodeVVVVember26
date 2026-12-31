# Day 14 · Shell

**Every possible seashell, in one parameter space.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

A garden snail turns slowly. The left stick wanders over a map, and the shell changes into a nautilus, a turret snail, a clam. A rolls a species that never existed. The idea is from David Raup, 1966: a few numbers are enough for almost every shell.

![Shell](images/03_scene.jpg)

## What it does

| Control | What it does |
|---|---|
| Left stick | wander between the species |
| Right stick | spin and tilt |
| A | random species |
| B | back to the garden snail |
| Mouse | hold to pick a place on the map |
| Menu | help text on / off |

After 8 seconds without input the scene plays by itself.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play14.bat`**, or open `Play14.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 14` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Patch](images/04_patch.jpg)
*The patch `Day14` in `14_SHELL.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `ShellControl` | Where on the map are we? |
| `SpeciesBlend` | Mixes nine species into a new one. |
| `ShellForm` | The numbers become a shell. |
| `ShellInkDraw` | Paper, gray and ink. |
| `ShellMap` | The small map of the species. |

### Build it yourself

[`Manual.md`](Manual.md) shows how to put this day together, step by step, with a plan and a picture for every step.

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 14.1 Grow a Shell Spiral | Each turn multiplies the radius by the same number. That is a shell. |
| 14.2 Morph Between Two Shapes | Give both shapes the same number of points. Then Lerp blends them. |
| 14.3 Add Ribs to a Circle | A small fast wave on top of the radius makes ribs. |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play14.bat`](Play14.bat) | starts vvvv with this day. Double-click it |
| [`Play14.vl`](Play14.vl) | the window. Open this one if vvvv is already running |
| [`14_SHELL.vl`](14_SHELL.vl) | the scene itself, all nodes |
| [`.vvvv/work/14_SHELL.vls`](.vvvv/work/14_SHELL.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 13 · Dune](../13_DUNE/README.md) · [All days](../README.md) · [Day 15 · Pearl →](../15_PEARL/README.md)
