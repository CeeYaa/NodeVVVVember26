# Day 03 · Stitch

**Stitch a picture, cross by cross.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

An empty cloth with small gray dots. The dots are the pattern. You move the needle and sew cross by cross until a winter picture appears: moon, pines and a hut. Dark yarn is drawn with more strands. There is also an automatic mode that sews by itself.

![Stitch](images/03_sewn.jpg)
*The finished picture: moon, hut and pines.*

## What it does

It is a small interactive scene. It works with a gamepad, a mouse and the keyboard.

| Control | What it does |
|---|---|
| Left stick | move the needle |
| A or RT | sew; RT sets the speed |
| LT | sew automatically |
| B | unpick everything |
| X | new colours |
| Y, LB / RB | needle size |
| Right stick | thread width and stitch length |
| D-pad | columns and number of yarns |
| R3 / L3 | reset thread / centre the needle |
| Menu | help text on / off |
| Mouse or touch | move the needle, press to sew |

After 12 seconds without input the scene plays by itself. Any input brings it back to you.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play03.bat`**, or open `Play03.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 03` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Flow](images/flow.svg)
*The same order as in the patch.*

![Patch](images/04_patch.jpg)
*The patch `Day03` in `03_STITCH.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `StitchBoard` | The memory. Each cell has a hand-sewn value and an automatic value; the larger one is shown. |
| `StitchChart` › `StitchImage` | Samples the picture, 5 × 5 points per stitch. The picture is a formula, not a file. |
| `StitchChart` › `StitchPalette` | Finds 2 to 12 yarn colours with k-means in 14 rounds, sorted by brightness. |
| `StitchChart` › `StitchRoute` | Order of sewing for the automatic mode: a snake line, back and forth. |
| `StitchCloth` | Cloth height is 1.4. Rows = 1.25 × columns, columns from 8 to 120. |
| `StitchInkDraw` | One bundle of lines per yarn. A darker yarn gets more lines side by side. |

### The idea in one picture: a cell is a small number

A stitch is not a drawing, it is a value from 0 to 2. From 0 to 1 the first diagonal grows, from 1 to 2 the second one. Sewing only means: increase the value under the needle. Drawing only means: turn values into lines.

![The idea in one picture: a cell is a small number](images/05_board.jpg)
*Inside `StitchBoard`, where the values are kept.*

## How to build it, step by step

The order is always: picture first, then style, then input, then logic. So you see something after every step. This is the short version. [`Manual.md`](Manual.md) has every step with a plan and a picture.

1. **Copy the template.** See [`00_Common/00_START.vl`](../00_Common/00_START.vl).
2. **Cloth.** `StitchCloth` gives the holes; draw them as points.
3. **Pattern.** `StitchChart` gives a tone per cell; draw gray dots, larger for dark yarn.
4. **Stitches.** Thread starts, ends and tones into `StitchInkDraw`. Set `Auto Speed` to watch it grow.
5. **Controls.** `StitchControl` for gamepad and mouse.
6. **Rumble.** A knock when unpicking, a rattle while sewing; back through the slot `Rumble Back`.

| ![Step 2](images/02_step_cloth.jpg) | ![Step 3](images/02_step_pattern.jpg) | ![Step 4](images/03_sewn.jpg) |
|---|---|---|
| Step 2: Cloth | Step 3: Pattern | Step 4: Stitches |

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 03.1 Sew a Snake Line | back and forth without a single if |
| 03.2 Grow Threads One After Another | a staggered animation from one progress value |
| 03.3 Cut a Pine from a Sawtooth | MOD makes the branches |

## What went wrong and how it was solved

| Problem | Cause | Solution |
|---|---|---|
| A list of limits arrived as one value. | The text `[-1; 1]` was read as a single number. | Build the list with nodes instead of typing it. |
| No node draws many separate lines at once. | It does not exist in Skia. | A `ForEach` with `Line`, collected in one `Group`. About 3000 lines work. |
| The picture was upside down. | In Skia y points down. | Turn y around once, in the control. |
| The mouse gave no events. | Its output was not connected to the picture. | Connect the mouse context to the `Group`. |
| The lines did not tremble. | The `Stopwatch` was not switched on. | Set `Enabled`. |

## Change it

| To change | Go to | Value now |
|---|---|---|
| Columns | D-pad, or `StitchControl` | 24 |
| Number of yarns | D-pad, or `StitchControl` | 6 |
| Motif | `StitchImage` (the formula) | winter picture |
| Automatic sewing | `StitchBoard`, pin `Auto Speed` | LT |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play03.bat`](Play03.bat) | starts vvvv with this day. Double-click it |
| [`Play03.vl`](Play03.vl) | the window. Open this one if vvvv is already running |
| [`03_STITCH.vl`](03_STITCH.vl) | the scene itself, all nodes |
| [`.vvvv/work/03_STITCH.vls`](.vvvv/work/03_STITCH.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 02 · Furniture](../02_FURNITURE/README.md) · [All days](../README.md) · [Day 04 · Brass →](../04_BRASS/README.md)
