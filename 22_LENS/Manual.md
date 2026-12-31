# Day 22 · Lens: how to build it

**A magnifying glass wanders over a shelf of the cabinet of curiosities.**

6 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Lens, finished](images/manual/22c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`22_LENS.vl`](22_LENS.vl). Here you put them together piece by piece.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `22_LENS/22_LENS.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The shelf](#step-2--the-shelf) · [3 The magnifying glass](#step-3--the-magnifying-glass) · [4 The blur](#step-4--the-blur) · [5 The controls](#step-5--the-controls) · [6 The way back](#step-6--the-way-back)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My22.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` to “22 · Lens” and in `HudDraw` to “Day 22 / 30 : Lens”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The shelf

Lines only: a sign and five things.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The shelf"></td>
<td width="50%" valign="top"><img src="images/manual/22a.jpg" width="100%" alt="Lens after this step"></td>
</tr></table>

**Parts:** 1 × `Clock` · 1 × `LensScene` · 1 × `LensInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- Add `Ink.vl` as a dependency, `Clock` is in there. `Clock.Seed` → `LensInkDraw.Seed`: this makes the ink tremble
- `LensScene.Raw` → `LensInkDraw.Outside`
- `LensInkDraw.Radius` = 0: no magnifying glass yet

**Check:** Shell, crystal, clock, feather and vase stand on the shelf.

## Step 3 · The magnifying glass

The new node sits right between shelf and drawing.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The magnifying glass"></td>
<td width="50%" valign="top"><img src="images/manual/22b.jpg" width="100%" alt="Lens after this step"></td>
</tr></table>

**Parts:** 1 × `LensOptics`  

**Connect:**

- Remove the link `Raw` → `Outside`
- `LensScene.Raw` and `Fine` → `LensOptics`
- `LensOptics`: `Place` 0, 0.25 · `Radius` 0.26 · `Zoom` 2 · `Bend` 0.1 · `Focus` 0.5
- `Outside`, `Inside`, `Rim` → `LensInkDraw`, with the same `Place` and `Radius` there

**Check:** The clock is big in the glass, the shelf around it stays small.

> **Magnifying glass: The lens only moves points**
>
> <img src="images/manual/zoom3.svg" width="480" alt="The lens only moves points">
>
> A point in the glass moves away from the middle: that magnifies. Further out it moves a bit differently than inside: that bends straight lines.

## Step 4 · The blur

Real glass is never perfect.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The blur"></td>
<td width="50%" valign="top"><img src="images/manual/22c.jpg" width="100%" alt="Lens after this step"></td>
</tr></table>

**Parts:** new links: Fringe, Blurred  

**Connect:**

- `LensOptics.Fringe`, `Blurred` and `Status` → `LensInkDraw`

**Check:** Change `Focus` slowly: the lines double until the picture blurs.

## Step 5 · The controls

The magnifying glass is in your hand.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/22c.jpg" width="100%" alt="Lens after this step"></td>
</tr></table>

**Parts:** 1 × `LensControl`  

**Connect:**

- `Mouse.Position In World` → `Mouse`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs, `Clock.Dt` → `Dt`
- `Place` and `Radius` → `LensOptics` and `LensInkDraw`
- `Zoom`, `Bend`, `Focus` → `LensOptics`
- `Hud` → `HudDraw.Hud`

**Check:** The mouse or the left stick leads the glass, the trigger focuses, Y switches to fisheye and pincushion.

## Step 6 · The way back

A short rumble when the glass changes.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/22c.jpg" width="100%" alt="Lens after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble`  

**Connect:**

- `LensControl.Rumble` → write Slot `Rumble`
- Read Slot `Rumble` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Press Y.

## Done

Compare with the finished patch: open [`Play22.vl`](Play22.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 21 · Sunbeam](../21_SUNBEAM/Manual.md) · [The page of this day](README.md) · [Day 23 · Analogue →](../23_ANALOGUE/Manual.md)
