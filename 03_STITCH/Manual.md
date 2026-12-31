# Day 03 · Stitch: how to build it

**A winter picture grows stitch by stitch.**

6 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Stitch, finished](images/manual/03c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`03_STITCH.vl`](03_STITCH.vl). Here you put them together piece by piece.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `03_STITCH/03_STITCH.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The cloth](#step-2--the-cloth) · [3 The pattern](#step-3--the-pattern) · [4 The stitches](#step-4--the-stitches) · [5 The controls](#step-5--the-controls) · [6 The way back](#step-6--the-way-back)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My03.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` and `HudDraw` to “03 · Stitch”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The cloth

Instead of the square there is cloth now: a grid of holes.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The cloth"></td>
<td width="50%" valign="top"><img src="images/manual/03a.jpg" width="100%" alt="Stitch after this step"></td>
</tr></table>

**Parts:** 1 × `StitchBoard` · 1 × `StitchCloth` · 1 × `StitchInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- `StitchBoard`: set `Columns`, `Yarn Count` and `Seed` by hand at the pin first
- `StitchBoard`: `Rows`, `Cells`, `Shown`, `Columns Out` → `StitchCloth`
- `StitchCloth.Holes`, `Cell Size`, `Cloth Size` → `StitchInkDraw`

**Check:** An empty cloth with a grid of holes. Change `Columns` to make the grid finer.

## Step 3 · The pattern

Which cell gets which yarn? That is decided before the first stitch.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The pattern"></td>
<td width="50%" valign="top"><img src="images/manual/03b.jpg" width="100%" alt="Stitch after this step"></td>
</tr></table>

**Parts:** new link: Chart  

**Connect:**

- `StitchCloth.Chart` → `StitchInkDraw.Chart`

**Check:** The motif shows up pale on the cloth, as a guide.

> **Magnifying glass: How the cloth remembers the stitches**
>
> <img src="images/manual/zoom3.svg" width="480" alt="How the cloth remembers the stitches">
>
> Every cell has a number from 0 to 2: no thread, one thread, a cross. The needle counts it up while it is above. The automatic counts along. The larger value wins.

## Step 4 · The stitches

Numbers become threads.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The stitches"></td>
<td width="50%" valign="top"><img src="images/manual/03c.jpg" width="100%" alt="Stitch after this step"></td>
</tr></table>

**Parts:** new links: Thread  

**Connect:**

- `StitchCloth.Thread Starts` and `Thread Ends` → `StitchInkDraw`
- `StitchBoard.Tones` → `Yarn Tones`
- For testing, set `StitchBoard.Auto Speed` above 0

**Check:** Cross by cross the picture fills up by itself.

## Step 5 · The controls

Now you sew. One node translates all the keys.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/03c.jpg" width="100%" alt="Stitch after this step"></td>
</tr></table>

**Parts:** 1 × `StitchControl`  

**Connect:**

- `Mouse.Position In World` → `Mouse World`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs
- `Needle`, `Stitch`, `Columns`, `Seed` … → `StitchBoard`
- `Needle`, `Needle Radius`, `Show Needle` → `StitchInkDraw`
- `Hud` → `HudDraw.Hud`

**Check:** The left stick leads the needle, A sews, B unpicks, X mixes the colours, LT sews by itself.

## Step 6 · The way back

You feel every stitch while sewing.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/03c.jpg" width="100%" alt="Stitch after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble Back`  

**Connect:**

- `StitchControl.Rumble` → write Slot `Rumble Back`
- Read Slot `Rumble Back` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Move the needle over the cloth and hold A.

## Done

Compare with the finished patch: open [`Play03.vl`](Play03.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 02 · Furniture](../02_FURNITURE/Manual.md) · [The page of this day](README.md) · [Day 04 · Brass →](../04_BRASS/Manual.md)
