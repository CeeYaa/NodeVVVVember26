# Day 30 · Fractal: how to build it

**The finale: a zoom without end, past all 30 days.**

6 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Fractal, finished](images/manual/30b.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`30_FRACTAL.vl`](30_FRACTAL.vl). Here you put them together piece by piece.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `30_FRACTAL/30_FRACTAL.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The spiral](#step-2--the-spiral) · [3 The folds](#step-3--the-folds) · [4 The showcases](#step-4--the-showcases) · [5 The controls](#step-5--the-controls) · [6 The way back](#step-6--the-way-back)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My30.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` to “30 · Fractal” and in `HudDraw` to “Day 30 / 30 : Fractal”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The spiral

A square carries a smaller, turned one, and that one carries another.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The spiral"></td>
<td width="50%" valign="top"><img src="images/manual/30a.jpg" width="100%" alt="Fractal after this step"></td>
</tr></table>

**Parts:** 1 × `Clock` · 1 × `Dive` · 1 × `Folding` · 1 × `FractalInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- Add `Ink.vl` as a dependency, `Clock` is in there. `Clock.Seed` → `FractalInkDraw.Seed`: this makes the ink tremble
- `Dive.Speed` = 0.4, `Clock.Dt` → `Dt`
- `Dive.U` → `Folding.U`, `Fold` 38, `Seed` 30
- `Folding.Gray` → `FractalInkDraw`

**Check:** Gray triangles turn towards the middle and slowly come closer.

## Step 3 · The folds

Lines turn gray areas into folded paper.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The folds"></td>
<td width="50%" valign="top"><img src="images/manual/30b.jpg" width="100%" alt="Fractal after this step"></td>
</tr></table>

**Parts:** new links: Valley, Mountain  

**Connect:**

- `Folding.Valley` and `Mountain` → `FractalInkDraw`

**Check:** Mountain folds are solid, valley folds are dashed, as in origami.

> **Magnifying glass: Why the zoom never ends**
>
> <img src="images/manual/zoom3.svg" width="480" alt="Why the zoom never ends">
>
> Every level is the same shape, only turned and smaller. Only what is big enough right now is drawn. After 90 levels everything looks like the beginning, and `U` jumps back unnoticed.

## Step 4 · The showcases

Every three levels a piece from this month is waiting.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The showcases"></td>
<td width="50%" valign="top"><img src="images/manual/30c.jpg" width="100%" alt="Fractal after this step"></td>
</tr></table>

**Parts:** 1 × `StopLabel`  

**Connect:**

- `Folding.Cases` and `Emblems` → `FractalInkDraw`
- `Dive.U` and `Total` → `StopLabel`, `Fold` 38
- `StopLabel.Name`, `At`, `Status` → `FractalInkDraw`

**Check:** A showcase with an emblem and a name stands in the corner.

## Step 5 · The controls

You dive yourself.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/30c.jpg" width="100%" alt="Fractal after this step"></td>
</tr></table>

**Parts:** 1 × `DiveControl`  

**Connect:**

- `Mouse.Position In World` → `Mouse`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs, `Clock.Dt` → `Dt`
- `Speed`, `Next`, `Auto` → `Dive`
- `Fold` → `Folding` and `StopLabel`, `Seed` → `Folding`
- `Hud` → `HudDraw.Hud`

**Check:** The left stick, the trigger or dragging the mouse up zooms. A flies to the next showcase, the right stick changes the folding, Y starts the tour.

## Step 6 · The way back

You can feel the jump to the next showcase.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/30c.jpg" width="100%" alt="Fractal after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble`  

**Connect:**

- `DiveControl.Rumble` → write Slot `Rumble`
- Read Slot `Rumble` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Press A.

## Done

Compare with the finished patch: open [`Play30.vl`](Play30.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 29 · Chromatic](../29_CHROMATIC/Manual.md) · [The page of this day](README.md)
