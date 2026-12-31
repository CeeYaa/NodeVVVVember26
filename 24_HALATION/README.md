# Day 24 · Halation

**Film halation, translated into ink.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

A street at night. A vertical line divides the picture: on the left only ink, on the right film, with a halo around every light, grain and a trembling picture. A car drives through.

![Halation](images/03_scene.jpg)

## What it does

| Control | What it does |
|---|---|
| Left stick or mouse | move the dividing line |
| RT / LT | more / less effect |
| Y | film stock |
| A | headlights |
| X | new windows |
| B | reset |
| Menu | help text on / off |

After 8 seconds without input the scene plays by itself.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play24.bat`**, or open `Play24.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 24` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Patch](images/04_patch.jpg)
*The patch `Day24` in `24_HALATION.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `FilmControl` | Dividing line and film stock. |
| `Street` | Everything that never shakes. |
| `Lights` | Street lamps, moon and a car. |
| `Film` | Everything that only happens on the right. |
| `HalationInkDraw` | Paper, ink, a little gray. |

### Build it yourself

[`Manual.md`](Manual.md) shows how to put this day together, step by step, with a plan and a picture for every step.

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 24.1 Never Cross the Line | Use the distance to the line as the largest allowed radius. |
| 24.2 Change the Grain 24 Times a Second | Whole numbers of time times 24 are the seed. A new seed means new grain. |
| 24.3 Let a Lamp Flicker | Fast noise above a limit is a lamp with a bad contact. |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play24.bat`](Play24.bat) | starts vvvv with this day. Double-click it |
| [`Play24.vl`](Play24.vl) | the window. Open this one if vvvv is already running |
| [`24_HALATION.vl`](24_HALATION.vl) | the scene itself, all nodes |
| [`.vvvv/work/24_HALATION.vls`](.vvvv/work/24_HALATION.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 23 · Analogue](../23_ANALOGUE/README.md) · [All days](../README.md) · [Day 25 · Neon →](../25_NEON/README.md)
