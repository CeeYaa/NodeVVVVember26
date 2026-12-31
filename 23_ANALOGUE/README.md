# Day 23 · Analogue

**Oscilloscope music, without the sound.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

A round screen, and a dot draws the ratio 3 : 2. The figure turns slowly. The sequencer jumps through eight ratios while the old trace fades.

![Analogue](images/03_scene.jpg)

## What it does

| Control | What it does |
|---|---|
| Left stick | ratio of x and y |
| Right stick | drift of the phase |
| RT | from waves to zigzag |
| A | sequencer |
| Y | next example |
| X | other seed |
| B | reset |
| Mouse | a place on the screen is a ratio |
| Menu | help text on / off |

After 8 seconds without input the scene plays by itself.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play23.bat`**, or open `Play23.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 23` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Patch](images/04_patch.jpg)
*The patch `Day23` in `23_ANALOGUE.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `ScopeControl` | The knobs of the device. |
| `Beam` | x and y are two sine waves. Their ratio makes the figure. |
| `AnalogueInkDraw` | A screen made of paper. |

### Build it yourself

[`Manual.md`](Manual.md) shows how to put this day together, step by step, with a plan and a picture for every step.

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 23.1 Draw a Figure with Two Waves | One wave moves x, the other moves y. The ratio 3 to 2 draws the figure. |
| 23.2 Draw a Tail That Fades | Ask where the point was a moment ago, once per slice. No memory needed. |
| 23.3 Overdrive a Wave | Make the wave too loud, then clamp it. A sine becomes a square. |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play23.bat`](Play23.bat) | starts vvvv with this day. Double-click it |
| [`Play23.vl`](Play23.vl) | the window. Open this one if vvvv is already running |
| [`23_ANALOGUE.vl`](23_ANALOGUE.vl) | the scene itself, all nodes |
| [`.vvvv/work/23_ANALOGUE.vls`](.vvvv/work/23_ANALOGUE.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 22 · Lens](../22_LENS/README.md) · [All days](../README.md) · [Day 24 · Halation →](../24_HALATION/README.md)
