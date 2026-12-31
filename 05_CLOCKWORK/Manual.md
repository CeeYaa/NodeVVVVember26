# Day 05 · Clockwork: how to build it

**An astronomical clock with sun, moon, zodiac and gears.**

6 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Clockwork, finished](images/manual/05c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`05_CLOCKWORK.vl`](05_CLOCKWORK.vl). Here you put them together piece by piece.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `05_CLOCKWORK/05_CLOCKWORK.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The clock](#step-2--the-clock) · [3 The zodiac](#step-3--the-zodiac) · [4 The gears](#step-4--the-gears) · [5 The controls](#step-5--the-controls) · [6 The way back](#step-6--the-way-back)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My05.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` and `HudDraw` to “05 · Clockwork”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The clock

Time becomes angles, angles become points, points become the picture.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The clock"></td>
<td width="50%" valign="top"><img src="images/manual/05a.jpg" width="100%" alt="Clockwork after this step"></td>
</tr></table>

**Parts:** 1 × `ClockTime` · 1 × `ClockFace` · 1 × `ClockInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- `ClockTime`: `Realtime` on
- `Time Of Day`, `Sun Angle`, `Moon Angle`, `Moon Phase`, `Zodiac Angle` → `ClockFace`
- Rings, ticks, hand, sun and moon of `ClockFace` → same-named inputs of `ClockInkDraw`

**Check:** The clock shows the real time. It has 24 hours, so the hand goes round once a day.

> **Magnifying glass: Everything sits on a circle**
>
> <img src="images/manual/zoom2.svg" width="480" alt="Everything sits on a circle">
>
> One recipe for everything on the face: centre plus direction times radius. Only angle and radius differ. In vvvv, 1 is a full turn.

## Step 3 · The zodiac

A second ring with twelve fields.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The zodiac"></td>
<td width="50%" valign="top"><img src="images/manual/05b.jpg" width="100%" alt="Clockwork after this step"></td>
</tr></table>

**Parts:** new links: Zodiac  

**Connect:**

- `Label Texts`, `Label Positions` and `Zodiac Mark` → `ClockInkDraw`
- `ClockInkDraw.Show Zodiac` on

**Check:** Twelve short names stand in the ring, a gray dot marks the field of today.

## Step 4 · The gears

A second logic next to the first. Both hang on the same time.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The gears"></td>
<td width="50%" valign="top"><img src="images/manual/05c.jpg" width="100%" alt="Clockwork after this step"></td>
</tr></table>

**Parts:** 1 × `GearTrain`  

**Connect:**

- `ClockTime.Drive Angle` → `GearTrain`
- `GearTrain.Gear Polygons` → `ClockInkDraw`

**Check:** Below the clock, gear meshes with gear.

> **Magnifying glass: How the gears mesh**
>
> <img src="images/manual/zoom4.svg" width="480" alt="How the gears mesh">
>
> The loop goes from left to right and hands each gear on to the next. The neighbour turns the other way. With twice as many teeth it turns half as fast.

## Step 5 · The controls

The stick becomes the crown of the clock.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/05c.jpg" width="100%" alt="Clockwork after this step"></td>
</tr></table>

**Parts:** 1 × `ClockControl`  

**Connect:**

- `PadInput`: Left Stick, Right Stick, A, X, Y, Menu → same-named inputs
- `Scrub Speed`, `Realtime`, `Jump Now` → `ClockTime`
- `Show Zodiac` → `ClockInkDraw`
- `Hud` → `HudDraw.Hud`

**Check:** The left stick turns the time, A jumps to now, Y pauses, X hides the zodiac.

## Step 6 · The way back

It rattles when you wind it.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/05c.jpg" width="100%" alt="Clockwork after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble Back`  

**Connect:**

- `ClockControl.Rumble` → write Slot `Rumble Back`
- Read Slot `Rumble Back` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Hold the left stick to the side.

## Done

Compare with the finished patch: open [`Play05.vl`](Play05.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 04 · Brass](../04_BRASS/Manual.md) · [The page of this day](README.md) · [Day 06 · Vault →](../06_VAULT/Manual.md)
