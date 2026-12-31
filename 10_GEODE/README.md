# Day 10 · Geode

**Every seed cracks open a new geode.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

A plain gray stone. Press the trigger and a crack grows. Keep pressing and the stone breaks into two halves, with agate bands and crystals inside. Let go and it closes again. Every seed is another stone.

![Geode](images/02_step_c.jpg)
*The open stone: bands, cavity and crystals. For this picture the crack was set by hand.*

## What it does

It is a small interactive scene. It works with a gamepad, a mouse and the keyboard.

| Control | What it does |
|---|---|
| RT | press to crack; pressure sets the speed |
| RB | crack at full speed |
| A | next stone |
| X | another stone, 31 seeds further |
| Left stick | turn the stone |
| Menu | help text on / off |
| Mouse | hold to crack |

After 12 seconds without input the scene plays by itself. Any input brings it back to you.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play10.bat`**, or open `Play10.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 10` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Flow](images/flow.svg)
*The same order as in the patch.*

![Patch](images/04_patch.jpg)
*The patch `Day10` in `10_GEODE.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `StoneControl` › `CrackGrow` | Pressed: plus 0.01 per frame. Released: minus 0.0058. So it closes more slowly than it opens. |
| `StoneControl` › `CrackRumble` | Twelve knocks until it breaks, with a hum below. |
| `Geode` › `GeodeOpening` | One value, the crack, controls everything: gap, cavity, number of bands, length of the crystals. |
| `Geode` › `AgateRing` | 128 points on a circle, pushed in and out by noise. |
| `Geode` › `HalfStone` | Runs twice, for left (−1) and right (1). |
| `HalfStone` › `ClipHalf` | Cuts a shape along the line x = 0. |
| `HalfStone` › `CrystalNeedles` | Needles from the edge of the cavity to the inside. |
| `GeodeInkDraw` | The cavity is a white shape on the gray stone. No real hole is needed. |

### The idea in one picture: one value opens everything

The patch has no animation. It has one number, the crack. The gap follows it softly. The cavity appears after 4 percent. The bands come one after the other, and the crystals grow. If you go back, all of it runs backwards by itself.

![The idea in one picture: one value opens everything](images/05_idea.jpg)
*Inside `Geode`: opening and shape, the two halves, the result.*

## How to build it, step by step

The order is always: picture first, then style, then input, then logic. So you see something after every step. This is the short version. [`Manual.md`](Manual.md) has every step with a plan and a picture.

1. **Copy the template.** Copy [`00_Common/00_START.vl`](../00_Common/00_START.vl), rename it (it has to stay in `00_Common`), change the titles.
2. **Stone.** `AgateRing`: a circle with noise, filled gray.
3. **Two halves.** `ClipHalf` cuts, the gap moves them apart, the cavity is white.
4. **Bands and crystals.** `GeodeRings` and `CrystalNeedles`.
5. **Controls and rumble.** `StoneControl`; `Rumble` goes back to `PadInput` one frame later.

| ![Step 2](images/02_step_a.jpg) | ![Step 3](images/02_step_b.jpg) | ![Step 4](images/02_step_c.jpg) |
|---|---|---|
| Step 2: Stone | Step 3: Two halves | Step 4: Bands and crystals |

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 10.1 Loop Noise Without a Seam | walk through noise in a circle |
| 10.2 Grow Crystals Inward | lines towards the centre |
| 10.3 Grow and Heal a Crack | press and release |

## What went wrong and how it was solved

| Problem | Cause | Solution |
|---|---|---|
| The cut edge was drawn twice. | Each ring was a closed shape, so it also drew its own straight side. | Cut rings into open arcs. |
| Some bands ran outside the stone. | Every band has its own noise. | Never let a band go further than 96 % of the outline at the same angle. |
| Bands should fade in, but it was awkward. | One pen has one transparency for all lines. | Show them one after the other, from the outside to the inside. |
| The cut line crossed the empty cavity. | It ran from top to bottom. | Two lines: one above and one below the cavity. |

## Change it

| To change | Go to | Value now |
|---|---|---|
| First stone | `StoneControl`, `KeyCounter`, pin `Start` | 10 |
| Speed of the crack | `CrackGrow` | +0.01 and −0.0058 per frame |
| Size of stone and cavity | `GeodeRings`, `RandomSpread (2d)` | 0.67 and 0.43 on average |
| Number of knocks | `CrackRumble` | 12 |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play10.bat`](Play10.bat) | starts vvvv with this day. Double-click it |
| [`Play10.vl`](Play10.vl) | the window. Open this one if vvvv is already running |
| [`10_GEODE.vl`](10_GEODE.vl) | the scene itself, all nodes |
| [`.vvvv/work/10_GEODE.vls`](.vvvv/work/10_GEODE.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 09 · Winged](../09_WINGED/README.md) · [All days](../README.md) · [Day 11 · Cavernous →](../11_CAVERNOUS/README.md)
