# Day 02 · Furniture: how to build it

**A pile of furniture in an empty office, with real physics.**

6 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Furniture, finished](images/manual/02c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`02_FURNITURE.vl`](02_FURNITURE.vl). Here you put them together piece by piece.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `02_FURNITURE/02_FURNITURE.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The office](#step-2--the-office) · [3 The ink](#step-3--the-ink) · [4 The title](#step-4--the-title) · [5 The controls](#step-5--the-controls) · [6 The way back](#step-6--the-way-back)

## Step 1 · The start template

This day is 3D. Only the gamepad and the title stay from the template.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My02.vl`. It has to stay there, so that it finds `Common.vl`
- Add the packages `VL.Stride`, `VL.Stride.BepuPhysics`, `VL.Markov`, `VL.Flex`, `VL.Flex.Skia`

**Check:** The square is there. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The office

A whole room in one node. It gives you the scene and the camera.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The office"></td>
<td width="50%" valign="top"><img src="images/manual/02a.jpg" width="100%" alt="Furniture after this step"></td>
</tr></table>

**Parts:** 1 × `FurnitureDay` · 1 × `SceneTexture` · 1 × `TextureWindow`  
**Take out:** `Mouse` · `OR` · `Switch` · `StartInkDraw` · `Group` · `Renderer`  

**Connect:**

- `FurnitureDay.Scene` and `Camera` → `SceneTexture`
- `SceneTexture`: `Size` 1280, 800 and `Clear Color` white
- `SceneTexture` → `TextureWindow.Input`

**Check:** An empty office in 3D. Furniture drops in by itself, piece by piece.

> **Magnifying glass: How FurnitureDay is built**
>
> <img src="images/manual/zoom2a.svg" width="480" alt="How FurnitureDay is built">
>
> Three parts: the stage stands still, the store remembers all the furniture, the camera circles. At the end everything goes into one scene.

> **Magnifying glass: How a piece of furniture is made**
>
> <img src="images/manual/zoom2b.svg" width="480" alt="How a piece of furniture is made">
>
> A counter is the chance: same counter, same furniture. The plan is a list of boards. All boards together are one body, and the body falls.

## Step 3 · The ink

Instead of drawing every line, a filter finds the edges in the finished picture.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The ink"></td>
<td width="50%" valign="top"><img src="images/manual/02b.jpg" width="100%" alt="Furniture after this step"></td>
</tr></table>

**Parts:** 1 × `InkOutline` · 1 × `Stopwatch`  

**Connect:**

- `SceneTexture` → `InkOutline.Input`
- `SceneTexture.Depth` → `InkOutline.Input 2`
- `Stopwatch.Time` × 6 → `Seed`. The line trembles anew six times a second.
- `InkOutline` → `TextureWindow`

**Check:** The 3D picture turns into an ink drawing in black, white and gray.

## Step 4 · The title

2D over 3D: the title becomes a picture itself and is laid on top.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The title"></td>
<td width="50%" valign="top"><img src="images/manual/02c.jpg" width="100%" alt="Furniture after this step"></td>
</tr></table>

**Parts:** 1 × `SkiaTexture` · 1 × `HudOver`  

**Connect:**

- `HudDraw.Layer` → `SkiaTexture`, `Clear Color` transparent (0, 0, 0, 0)
- `InkOutline` → `HudOver.Input`, `SkiaTexture` → `HudOver.Input 2`
- `HudOver` → `TextureWindow`

**Check:** The title is at the top left and the room shows through behind it.

## Step 5 · The controls

Throw, shake, build again.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/02c.jpg" width="100%" alt="Furniture after this step"></td>
</tr></table>

**Parts:** new links: PadInput · 1 × `Slot Input Source`  

**Connect:**

- `PadInput` → same-named inputs of `FurnitureDay`
- `TextureWindow.Input Source` → Slot, Slot → `FurnitureDay.Input Source`. This is how the mouse gets here.
- `FurnitureDay.Hud` → `HudDraw.Hud`

**Check:** A builds a chair, X throws it, Y shakes, B clears up, the left stick circles.

## Step 6 · The way back

You feel every throw in your hand.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/02c.jpg" width="100%" alt="Furniture after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble Back`  

**Connect:**

- `FurnitureDay.Rumble` → write Slot `Rumble Back`
- Read Slot `Rumble Back` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Press X and feel it.

## Done

Compare with the finished patch: open [`Play02.vl`](Play02.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 01 · Origami](../01_ORIGAMI/Manual.md) · [The page of this day](README.md) · [Day 03 · Stitch →](../03_STITCH/Manual.md)
