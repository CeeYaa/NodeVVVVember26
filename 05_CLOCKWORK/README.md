# Day 05 · Clockwork

**An astronomical clock for Berlin.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

A clock inspired by old astronomical clocks. One hand goes around once in 24 hours and carries the sun. The moon runs behind it and shows its phase. The outer ring shows the zodiac, and a row of gears runs underneath. With the stick you wind time forwards and backwards.

![Clockwork](images/03_gears.jpg)
*The complete clock with date, sun, moon, zodiac and gears.*

## What it does

It is a small interactive scene. It works with a gamepad, a mouse and the keyboard.

| Control | What it does |
|---|---|
| Left stick | wind time |
| Right stick | wind slowly |
| A | jump to now |
| Y | stop / run |
| X | zodiac on / off |
| Menu | help text on / off |

After 12 seconds without input the scene plays by itself. Any input brings it back to you.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play05.bat`**, or open `Play05.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 05` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing.

![Flow](images/flow.svg)
*The same order as in the patch.*

![Patch](images/04_patch.jpg)
*The patch `Day05` in `05_CLOCKWORK.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `ClockTime` | Keeps only an offset to the real time, in hours. `A` sets it to zero. |
| `ClockTime` › `SunAngle` | Sun for Berlin (13.4° east), with the equation of time. |
| `ClockTime` › `MoonAngle` | Phase = part of the 29.530589 days since a known new moon. |
| `ClockFace` | 24-hour dial, 24 ticks, 12 zodiac fields. The centre is (0, −0.2). |
| `GearTrain` › `GearMesh` | The next gear turns the other way, with ratio z1 / z2 and half a tooth of offset. |
| `GearOutline` | Six points per tooth. |

### The idea in one picture: one gear drives the next

Two gears that touch have the same speed at the rim. So the small one turns faster, and the direction flips every time. Shift the next gear by half a tooth, and tooth meets gap.

![The idea in one picture: one gear drives the next](images/05_gears.jpg)
*Inside `GearTrain`: each gear is made from the one before.*

## How to build it, step by step

The order is always: picture first, then style, then input, then logic. So you see something after every step.

1. **Copy the template.** See [`00_Common/00_START.vl`](../00_Common/00_START.vl).
2. **Clock.** `ClockTime` and `ClockFace`: rings, ticks, hand, sun and moon.
3. **Zodiac.** 12 fields with names; a gray disc marks the sign of today.
4. **Gears.** `GearTrain` in a row under the dial.
5. **Controls.** `ClockControl`: stick into winding speed.
6. **Rumble.** Back through the slot `Rumble Back`.

| ![Step 2](images/02_step_clock.jpg) | ![Step 3](images/02_step_zodiac.jpg) | ![Step 4](images/03_gears.jpg) |
|---|---|---|
| Step 2: Clock | Step 3: Zodiac | Step 4: Gears |

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 05.1 Mesh Two Gears | opposite direction, ratio, half a tooth |
| 05.2 Drive the Big Hand from the Small One | multiply a phase |
| 05.3 Show a Moon Phase | one dark disc is enough |

## What went wrong and how it was solved

| Problem | Cause | Solution |
|---|---|---|
| Small circles became hexagons, teeth disappeared. | The ink tremble was too coarse for small shapes. | A finer `Jitter` step for small parts: 0.008 instead of 0.03. |
| The moon phase needed a shape that Skia does not offer directly. | A crescent is the difference of two circles. | Slide a white disc over the black moon. |
| Angles were wrong by a factor of 6.28. | `SineWave` counts in cycles, not in radians. | Use 0 to 1 for a full turn everywhere. |
| An extra package for the sun was planned. | `VL.SunCalc` would have been one more dependency. | Two short formulas do the job. |

## Change it

| To change | Go to | Value now |
|---|---|---|
| City | `SunAngle`, longitude | 13.4 (Berlin) |
| Teeth per gear | `GearTrain` | 12, 48, 16, 60, 20, 40, 24 |
| Zodiac names | `ClockFace` | PIS, ARI, TAU … |
| Winding speed | `ClockControl` | 24 hours per second at full stick, 0.5 for the right stick |

## Tested and open

**Tested:** runs in the vvvv editor on Windows 11 without errors (27 December 2026).

**Open:**

- Not tried with a real gamepad yet.
- Not tried on a Steam Deck in this version. An older version of this day (with C#) ran there.
- A comment inside the patch says Y = zodiac and X = real time; that is out of date. The wiring and the help line say X = zodiac and Y = stop / run.
- The mouse has no function on this day.

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play05.bat`](Play05.bat) | starts vvvv with this day. Double-click it |
| [`Play05.vl`](Play05.vl) | the window. Open this one if vvvv is already running |
| [`05_CLOCKWORK.vl`](05_CLOCKWORK.vl) | the scene itself, all nodes |
| [`.vvvv/work/05_CLOCKWORK.vls`](.vvvv/work/05_CLOCKWORK.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |
