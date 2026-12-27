# Day 01 · Origami

**Paper folds itself.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

A flat sheet is covered with random points. The points become a net of triangles, and every triangle folds around the edge it shares with its neighbour until the sheet is a crumpled figure. Press again and it unfolds. Every seed gives another sheet.

![Origami](images/03_folded.jpg)
*The same sheet, folded. White is the front of the paper, gray the back.*

## What it does

It is a small interactive scene. It works with a gamepad, a mouse and the keyboard.

| Control | What it does |
|---|---|
| RT or A | fold / unfold; RT also sets the speed |
| Left stick | spin and tilt |
| X / B | new sheet / previous sheet |
| D-pad up / down | 8 points more / fewer |
| L3 | reset spin and tilt |
| Menu | help text on / off |
| Mouse | hold to fold |

After 12 seconds without input the scene plays by itself. Any input brings it back to you.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play01.bat`**, or open `Play01.vl` in vvvv. The window opens by itself, the first start takes about a minute.

`VL.Triangle` 1.0.8-alpha. vvvv installs it by itself when you open the patch.

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 01` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing.

![Flow](images/flow.svg)
*The same order as in the patch.*

![Patch](images/04_patch.jpg)
*The patch `Day01` in `01_ORIGAMI.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `OrigamiPilot` | Turns key presses into values. Spin is limited to ±0.004, so the sheet never races. |
| `Sheet` | 16 border points (4 per side) plus the random points. `VL.Triangle` makes the Delaunay net. A `Cache` region recalculates only when seed or point count change. |
| `Fold` › `HingeTree` | Starts at the triangle nearest to the centre and walks outwards over the neighbours. The sign alternates: mountain, valley, mountain. |
| `Fold` › `FoldMatrices` | Each triangle turns around its hinge and inherits the rotation of the one before: `M[i] = Hinge(sign · amount · maxAngle) · M[parent]`. |
| `Fold` › `FoldAmount` | Soft start and stop: `amount = p² · (3 − 2p)`. |
| `OrigamiInkDraw` | Camera at distance 4, back to front. The cross product says front (white) or back (gray). `Jitter` makes the line tremble. |

### The idea in one picture: hinges in a tree

Folding looks complicated, but each triangle only knows one thing: which edge connects it to its parent. Move that edge to zero, rotate, move it back. Because the parent has already been rotated, the child starts from the right place. That is the whole trick.

![The idea in one picture: hinges in a tree](images/05_fold.jpg)
*Inside `Fold`: the tree (blue), the folding (red), the slow spin (violet).*

## How to build it, step by step

The order is always: picture first, then style, then input, then logic. So you see something after every step.

1. **Copy the template.** Copy [`00_Common/00_START.vl`](../00_Common/00_START.vl), rename it, change the two titles. You have a square in ink style, a title, mouse and gamepad.
2. **Points.** Random points inside the square, 16 fixed points on the border.
3. **Triangles.** `Points.Positions` → `Triangulate` → `GetData` gives corners and indices.
4. **Fold and draw.** Add `Fold` (tree, amount, matrices), then `OrigamiInkDraw` instead of the square.
5. **Controls.** `OrigamiPilot` between input and logic.
6. **Rumble.** Pilot rumble goes back to `PadInput` through a `FrameDelay`, because a loop needs one frame of delay.

| ![Step 1](images/02_step_sheet.jpg) | ![Step 2](images/02_step_points.jpg) | ![Step 3](images/02_step_net.jpg) | ![Step 4](images/03_folded.jpg) |
|---|---|---|---|
| Step 1: Copy the template | Step 2: Points | Step 3: Triangles | Step 4: Fold and draw |

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 01.1 Rotate Around an Edge | move the pivot to zero, rotate, move it back |
| 01.2 Fold an Accordion | MOD 2 makes a zigzag |
| 01.3 Roll Up a Strip | add up segments with Integral |

## What went wrong and how it was solved

| Problem | Cause | Solution |
|---|---|---|
| The first version was a red sheet on black and did not fit the series. | The look was decided after the first day. | Rebuilt in white, black and gray. This patch became the master for the look of all days. |
| A link looked fine but did nothing. | The pin was called `Result`, not `Output`. The wrong name silently creates a dummy pin. | Compare nodes give `Result`, maths nodes give `Output`. Check the pin name. |
| Values did not arrive in a self-made process. | The input had no type. | Write the type on every input of a definition. |
| Triangles rotated around the wrong point. | Transform chains apply from bottom to top. | Order is translate, rotate, translate back; see help patch 01.1. |

## Change it

| To change | Go to | Value now |
|---|---|---|
| Number of points | `OrigamiPilot`, pin `Points` | 40 |
| Line thickness | `OrigamiInkDraw`, pad `InkWidth` | 0.005 |
| Colour of the back | `OrigamiInkDraw`, pad `BackColor` | light gray |
| How far it folds | `Fold`, pin `Max Angle` | 0.35 |

## Tested and open

**Tested:** runs in the vvvv editor on Windows 11 without errors (27 December 2026). The exported program starts on Windows.

**Open:**

- Not tried with a real gamepad yet.
- Not tried on a Steam Deck in this version. An older version of this day (with C#) ran there.
- A plotter output (fold lines for an AxiDraw) was planned but not finished.

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play01.bat`](Play01.bat) | starts vvvv with this day. Double-click it |
| [`Play01.vl`](Play01.vl) | the window. Open this one if vvvv is already running |
| [`01_ORIGAMI.vl`](01_ORIGAMI.vl) | the scene itself, all nodes |
| [`.vvvv/work/01_ORIGAMI.vls`](.vvvv/work/01_ORIGAMI.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |
