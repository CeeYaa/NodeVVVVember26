# Day 25 · Neon: how to build it

**Your handwriting becomes a neon sign.**

6 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Neon, finished](images/manual/25c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`25_NEON.vl`](25_NEON.vl). Here you put them together piece by piece.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `25_NEON/25_NEON.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The wall](#step-2--the-wall) · [3 The tubes](#step-3--the-tubes) · [4 The glow](#step-4--the-glow) · [5 The controls](#step-5--the-controls) · [6 The way back](#step-6--the-way-back)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My25.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` to “25 · Neon” and in `HudDraw` to “Day 25 / 30 : Neon”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The wall

Bricks and paving stones. The sign will hang here soon.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The wall"></td>
<td width="50%" valign="top"><img src="images/manual/25a.jpg" width="100%" alt="Neon after this step"></td>
</tr></table>

**Parts:** 1 × `Clock` · 1 × `Alley` · 1 × `NeonInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- Add `Ink.vl` as a dependency, `Clock` is in there. `Clock.Seed` → `NeonInkDraw.Seed`: this makes the ink tremble
- `Alley.Seed` = 25
- `Alley.Wall` and `Ground` → `NeonInkDraw`, `Radius` = 0

**Check:** An empty wall at the pavement.

## Step 3 · The tubes

Strokes become glass tubes with holders.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The tubes"></td>
<td width="50%" valign="top"><img src="images/manual/25b.jpg" width="100%" alt="Neon after this step"></td>
</tr></table>

**Parts:** 1 × `SignWriter` · 1 × `Lamps`  

**Connect:**

- `SignWriter.Preset` = 0 writes OPEN, `Clock.Dt` → `SignWriter.Dt`
- `SignWriter.Tubes` → `Lamps`, `Flicker` 0.15, `Seed` 25, `Clock.Time` → `Time`
- `Lamps.Outlines`, `Cores`, `Mounts` → `NeonInkDraw`
- `SignWriter.Trail`, `Tip`, `Radius` → `NeonInkDraw`

**Check:** Stroke by stroke, OPEN appears.

> **Magnifying glass: From stroke to tube**
>
> <img src="images/manual/zoom3.svg" width="480" alt="From stroke to tube">
>
> While you draw, points are collected. When you let go, the corners are cut round. Then an outline runs along the left and right of the line.

## Step 4 · The glow

The glow is a wide gray stroke behind the glass.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The glow"></td>
<td width="50%" valign="top"><img src="images/manual/25c.jpg" width="100%" alt="Neon after this step"></td>
</tr></table>

**Parts:** new links: Glows, Reflections  

**Connect:**

- `Lamps.Glows` and `Reflections` → `NeonInkDraw`
- `SignWriter.Status` → `NeonInkDraw`

**Check:** The tubes have a glow and are mirrored on the paving. Sometimes one flickers and goes out.

## Step 5 · The controls

Write it yourself.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/25c.jpg" width="100%" alt="Neon after this step"></td>
</tr></table>

**Parts:** 1 × `PenControl`  

**Connect:**

- `Mouse.Position In World` → `Mouse`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs, `Clock.Dt` → `Dt`
- `Pen`, `Pen Down`, `Clear`, `Undo`, `Preset` → `SignWriter`
- `Flicker` and `Seed` → `Lamps`, `Seed` → `Alley`
- `Hud` → `HudDraw.Hud`

**Check:** Hold the mouse down and write. With the gamepad: hold A, the left stick leads. B takes a tube away, X wipes everything, Y writes a word.

## Step 6 · The way back

Wiping sends a short kick through your hand.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/25c.jpg" width="100%" alt="Neon after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble`  

**Connect:**

- `PenControl.Rumble` → write Slot `Rumble`
- Read Slot `Rumble` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Press X.

## Done

Compare with the finished patch: open [`Play25.vl`](Play25.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 24 · Halation](../24_HALATION/Manual.md) · [The page of this day](README.md) · [Day 26 · Bioluminescent →](../26_BIOLUMINESCENT/Manual.md)
