# Day 04 · Brass

**Brass instruments that never existed. Play them.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

One line bends into loops and ends in a bell. Three valves sit on it. The trigger is your breath: air pushes rings out of the bell, and the valves move. Every seed is another instrument. It is a silent instrument: you see the sound, you do not hear it.

![Brass](images/03_rings.jpg)
*Air on: rings leave the bell.*

## What it does

It is a small interactive scene. It works with a gamepad, a mouse and the keyboard.

| Control | What it does |
|---|---|
| RT | air; harder means a higher partial |
| X, Y, B | the three valves |
| A | new instrument |
| LB | previous instrument |
| Right stick | size of the bell |
| Menu | help text on / off |
| Mouse | hold to blow at half strength |

After 12 seconds without input the scene plays by itself. Any input brings it back to you.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play04.bat`**, or open `Play04.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 04` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing.

![Flow](images/flow.svg)
*The same order as in the patch.*

![Patch](images/04_patch.jpg)
*The patch `Day04` in `04_BRASS.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `BrassInstrument` › `BrassControlPoints` | The seed gives 1 to 3 loops with 9 points each. |
| `BrassInstrument` › `BrassSpline` | CatmullRom makes a soft curve, 8 points per piece. |
| `BrassInstrument` › `BrassProfile`, `BrassEdges` | Thickness along the tube, then the left and the right edge. |
| `BrassInstrument` › `FitHorn`, `CutHorn` | Scales everything into 2.6 × 1.1. After 82 % of the length the tube becomes the bell. |
| `BrassInstrument` › `BrassValveSpots` | Puts three valves on the flattest free places, at least 12 % apart. |
| `BrassTube` | Valves follow softly: each frame 45 % of the remaining way. Three rings repeat without an end. |

### The idea in one picture: one line, two edges

The tube is a line with a thickness. Where the thickness is small it is drawn as one thick stroke. At the end the thickness grows, and the left and right edge together form the outline of the bell.

![The idea in one picture: one line, two edges](images/05_instrument.jpg)
*Inside `BrassInstrument`: shape, fit, valves, tube and bell.*

## How to build it, step by step

The order is always: picture first, then style, then input, then logic. So you see something after every step.

1. **Copy the template.** See [`00_Common/00_START.vl`](../00_Common/00_START.vl).
2. **Tube.** Control points and spline; draw the line thick, with a gray shadow.
3. **Bell and valves.** Edges, cut at 82 %, then valve places.
4. **Air.** Three rings that leave the bell.
5. **Controls.** `BrassControl` for gamepad and mouse.
6. **Rumble.** Back through the slot `Rumble Back`.

| ![Step 2](images/02_step_tube.jpg) | ![Step 3](images/02_step_valves.jpg) | ![Step 4](images/03_rings.jpg) |
|---|---|---|
| Step 2: Tube | Step 3: Bell and valves | Step 4: Air |

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 04.1 Bend a Tube Through Four Points | CatmullRom |
| 04.2 Make Endless Sound Rings | Frac wraps values around |
| 04.3 Unroll a Path into a Ruler | walked length along a path |

## What went wrong and how it was solved

| Problem | Cause | Solution |
|---|---|---|
| In some seeds the bell crossed the last loop. | The end point was too close to the loop. | Keep a minimum distance: `x = max(x + 0.6, 1.0)`. |
| The same seed gives another instrument in this version than in the first one with C#. | Another random generator. | Accepted. The rules are the same, the pictures differ. |
| A script could not find the window. | The title contains the character “·”. | Search for a part of the title only. |

## Change it

| To change | Go to | Value now |
|---|---|---|
| Instrument | `BrassTube`, pin `Seed` | 4 |
| Bell size | Right stick, or pin `Flare` | 0.5 |
| Size in the window | `BrassInstrument`, pin `Size` | 2.6 × 1.1 |
| Number of rings | `SoundRings` | 3 |

## Tested and open

**Tested:** runs in the vvvv editor on Windows 11 without errors (27 December 2026).

**Open:**

- Not tried with a real gamepad yet.
- Not tried on a Steam Deck in this version. An older version of this day (with C#) ran there.
- Sound was planned (audio per valve and partial) but is not built.
- The text inside the patch still says “X rolls a new instrument”. The wiring and the help line say A.

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play04.bat`](Play04.bat) | starts vvvv with this day. Double-click it |
| [`Play04.vl`](Play04.vl) | the window. Open this one if vvvv is already running |
| [`04_BRASS.vl`](04_BRASS.vl) | the scene itself, all nodes |
| [`.vvvv/work/04_BRASS.vls`](.vvvv/work/04_BRASS.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |
