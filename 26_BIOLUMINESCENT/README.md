# Day 26 · Bioluminescent

**Plankton that lights up in sync when you swim through it.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

1500 pale dots drift, and each one flashes in its own rhythm. A swimmer passes and resets the ones it touches. Neighbours adapt to each other, until waves of black dots run through the sea.

![Bioluminescent](images/03_scene.jpg)

## What it does

| Control | What it does |
|---|---|
| Left stick | swim |
| RT | how strongly neighbours pull each other |
| A or click | burst |
| X | new sea |
| Mouse | the swimmer follows |
| Menu | help text on / off |

After 8 seconds without input the scene plays by itself.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play26.bat`**, or open `Play26.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 26` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Patch](images/04_patch.jpg)
*The patch `Day26` in `26_BIOLUMINESCENT.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `DiverControl` | The swimmer has inertia. |
| `Sea` | 1500 oscillators after Kuramoto: every phase pulls towards its neighbours. |
| `Diver`, `SeaFloor` | Body, wake, sand and seagrass. |
| `BiolumInkDraw` | Here, to glow means to be black. |

### Build it yourself

[`Manual.md`](Manual.md) shows how to put this day together, step by step, with a plan and a picture for every step.

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 26.1 Let a Clock Catch Up | Pull the second clock by the sine of the difference. It always takes the short way. |
| 26.2 Flash Once per Round | Give every point its own start. Frac makes a round, and only the first tenth is light. |
| 26.3 Light a Ring That Runs Out | A point is on the ring if its distance is almost the radius. |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play26.bat`](Play26.bat) | starts vvvv with this day. Double-click it |
| [`Play26.vl`](Play26.vl) | the window. Open this one if vvvv is already running |
| [`26_BIOLUMINESCENT.vl`](26_BIOLUMINESCENT.vl) | the scene itself, all nodes |
| [`.vvvv/work/26_BIOLUMINESCENT.vls`](.vvvv/work/26_BIOLUMINESCENT.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 25 · Neon](../25_NEON/README.md) · [All days](../README.md) · [Day 27 · Ghost →](../27_GHOST/README.md)
