# Day 09 · Winged

**Moths swarm the light.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

A light hangs in the dark, drawn as a gray circle on white paper. 120 moths fly around it, flap their wings and leave thin trails. You lead the light with the stick, the mouse or a finger. Pull them in, or scatter them.

![Winged](images/03_swarm.jpg)
*120 moths around the light.*

## What it does

It is a small interactive scene. It works with a gamepad, a mouse and the keyboard.

| Control | What it does |
|---|---|
| Left or right stick | lead the light |
| A or RT | pull the moths in |
| B | scatter |
| D-pad up / down | 20 moths more / fewer (20 to 300) |
| Menu | help text on / off |
| Mouse or touch | the light follows, press to pull |

After 12 seconds without input the scene plays by itself. Any input brings it back to you.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play09.bat`**, or open `Play09.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 09` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing.

![Flow](images/flow.svg)
*The same order as in the patch.*

![Patch](images/04_patch.jpg)
*The patch `Day09` in `09_WINGED.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `WingedPilot` | The stick makes the light glide, the mouse moves it directly. The one that moves last leads. |
| `Moth` | A record: position, speed, wing phase, depth and trail. Its operation `Step` returns the moth one moment later. |
| `Swarm` | Keeps the list of moths. If the number changes, the swarm starts new. |
| `LightForce`, `FlockForce`, `Drift` | Three small formulas: to the light, with the others, and a little wandering. |
| `MothShapes` | Near moths are big, far ones small. The wing beat opens the wings between 0.1 and 1. |
| `WingedInkDraw` | Thin pen for trails and hatching, thicker pen for the body. |

### The idea in one picture: add up the forces

Each moth feels a few pushes: towards the light, away from close neighbours, towards the group, and a bit of drift. Add them, change the speed, limit it, move. For the group a moth does not ask all the others. It asks a few samples, and these change three times per second. So 300 moths stay possible.

![The idea in one picture: add up the forces](images/05_idea.jpg)
*Inside `Swarm`: number, time, forces and step, light.*

## How to build it, step by step

The order is always: picture first, then style, then input, then logic. So you see something after every step.

1. **Copy the template.** Copy [`00_Common/00_START.vl`](../00_Common/00_START.vl), rename it (it has to stay in `00_Common`), change the titles.
2. **Light.** A gray circle and a black dot.
3. **Moths.** `Swarm` and `MothShapes`, first only wings and body.
4. **Hatching and trails.** More lines from `MothShapes`, drawn with a thin pen.
5. **Controls and rumble.** `WingedPilot`; `Rumble` goes back to `PadInput`.

| ![Step 2](images/02_step_a.jpg) | ![Step 3](images/02_step_b.jpg) | ![Step 4](images/02_step_c.jpg) |
|---|---|---|
| Step 2: Light | Step 3: Moths | Step 4: Hatching and trails |

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 09.1 Flap Two Wings | one wing, mirrored |
| 09.2 Ask Only Five Neighbours | samples instead of everybody |
| 09.3 Follow with a Speed Limit | a force and a maximum speed |

## What went wrong and how it was solved

| Problem | Cause | Solution |
|---|---|---|
| Moths left the window. | A soft force at the edge lost against the pull of the light. | A hard bounce: stop at the edge and turn the speed around. |
| Drawing cost too much. | Every wing and line was a node of its own. | Collect all lines of one kind in one path (`InkPath`). The extra load fell from 0.56 to 0.35 CPU cores with 120 moths. The frame rate stayed at about 47. |
| Small moths looked like scribbles. | The ink tremble was too coarse for small shapes. | A finer `Jitter` step for everything small. |

## Change it

| To change | Go to | Value now |
|---|---|---|
| Number of moths | D-pad | 120 |
| Fastest speed | `Swarm`, pad `MaxSpeed` | 0.7 |
| Distance between moths | pad `Separation` | 1.2 |
| How much they stay together | pad `Cohesion` | 0.4 |
| Circling around the light | pad `Orbit` | 0.7 |

## Tested and open

**Tested:** runs in the vvvv editor on Windows 11 without errors (27 December 2026). The exported program starts on Windows.

**Open:**

- Not tried with a real gamepad yet.
- Not tried on a Steam Deck in this version. An older version of this day (with C#) ran there.
- The help text mentions gyro through Steam Input. That needs a setting in Steam and has not been tested.
- A version on the graphics card was planned but not built.

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play09.bat`](Play09.bat) | starts vvvv with this day. Double-click it |
| [`Play09.vl`](Play09.vl) | the window. Open this one if vvvv is already running |
| [`09_WINGED.vl`](09_WINGED.vl) | the scene itself, all nodes |
| [`.vvvv/work/09_WINGED.vls`](.vvvv/work/09_WINGED.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |
