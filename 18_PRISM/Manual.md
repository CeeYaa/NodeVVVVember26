# Day 18 · Prism: how to build it

**A ray of light, glass and five puzzles.**

6 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Prism, finished](images/manual/18c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`18_PRISM.vl`](18_PRISM.vl). Here you put them together piece by piece.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `18_PRISM/18_PRISM.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The glass](#step-2--the-glass) · [3 The ray](#step-3--the-ray) · [4 The targets](#step-4--the-targets) · [5 The controls](#step-5--the-controls) · [6 The way back](#step-6--the-way-back)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My18.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` to “18 · Prism” and in `HudDraw` to “Day 18 / 30 : Prism”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The glass

A lamp and a prism. The puzzle remembers how they stand.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The glass"></td>
<td width="50%" valign="top"><img src="images/manual/18a.jpg" width="100%" alt="Prism after this step"></td>
</tr></table>

**Parts:** 1 × `Clock` · 1 × `PrismPuzzle` · 1 × `PrismInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- Add `Ink.vl` as a dependency, `Clock` is in there. `Clock.Seed` → `PrismInkDraw.Seed`: this makes the ink tremble
- `Clock.Dt` → `PrismPuzzle.Dt`
- `PrismPuzzle.Glass`, `Mirrors`, `Walls`, `Mark`, `Source` → `PrismInkDraw`

**Check:** The lamp on the left, a glass in the middle. The thin frame means: selected.

## Step 3 · The ray

Light goes straight on until it meets an edge.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The ray"></td>
<td width="50%" valign="top"><img src="images/manual/18b.jpg" width="100%" alt="Prism after this step"></td>
</tr></table>

**Parts:** new links: Red, Green, Blue  

**Connect:**

- `PrismPuzzle.Red`, `Green` and `Blue` → `PrismInkDraw`

**Check:** A line goes into the glass, bends and comes out again at the top.

> **Magnifying glass: The same way three times**
>
> <img src="images/manual/zoom3.svg" width="480" alt="The same way three times">
>
> Red, green and blue run separately. Glass bends blue the most and red the least. In front of the glass all three lie on top of each other: white light.

## Step 4 · The targets

Every ring waits for its colour.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The targets"></td>
<td width="50%" valign="top"><img src="images/manual/18c.jpg" width="100%" alt="Prism after this step"></td>
</tr></table>

**Parts:** new links: Targets, Letters, Hits  

**Connect:**

- `Targets`, `Letters`, `Letter Places`, `Hits` and `Status` → `PrismInkDraw`

**Check:** A ring with a G stands at the top right. It waits for green. When it is hit, its middle turns black.

## Step 5 · The controls

Turn until every line hits its ring.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/18c.jpg" width="100%" alt="Prism after this step"></td>
</tr></table>

**Parts:** 1 × `PrismControl`  

**Connect:**

- `Mouse.Position In World` → `Mouse`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs, `Clock.Dt` → `Dt`
- `Step`, `Turn`, `Aim`, `Drag` → `PrismPuzzle`
- `Next`, `Back`, `Reset` → `PrismPuzzle`
- `Hud` → `HudDraw.Hud`

**Check:** The left stick or dragging the mouse turns. LB and RB choose the glass. A goes on when everything glows.

## Step 6 · The way back

A gives a short, strong kick.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/18c.jpg" width="100%" alt="Prism after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble`  

**Connect:**

- `PrismControl.Rumble` → write Slot `Rumble`
- Read Slot `Rumble` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Press A.

## Done

Compare with the finished patch: open [`Play18.vl`](Play18.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 17 · Caustics](../17_CAUSTICS/Manual.md) · [The page of this day](README.md) · [Day 19 · Shimmer →](../19_SHIMMER/Manual.md)
