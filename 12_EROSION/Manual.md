# Day 12 · Erosion: how to build it

**A rain cloud digs valleys into an island.**

6 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Erosion, finished](images/manual/12c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`12_EROSION.vl`](12_EROSION.vl). Here you put them together piece by piece. The shaders of this day are in `shaders/`.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `12_EROSION/12_EROSION.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The island](#step-2--the-island) · [3 The rain](#step-3--the-rain) · [4 The cloud](#step-4--the-cloud) · [5 The controls](#step-5--the-controls) · [6 The way back](#step-6--the-way-back)

## Step 1 · The start template

This day calculates on the graphics card. Only the gamepad and the title stay from the template.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My12.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` to “12 · Erosion” and in `HudDraw` to “Day 12 / 30 : Erosion”
- Add the packages `VL.Stride` and `VL.Stride.Runtime`, plus the files `Ink.vl` and `Shade.vl`

**Check:** The square is there. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The island

A map made of contour lines, calculated as a picture.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The island"></td>
<td width="50%" valign="top"><img src="images/manual/12a.jpg" width="100%" alt="Erosion after this step"></td>
</tr></table>

**Parts:** 1 × `Clock` · 1 × `Terrain` · 1 × `ErosionInk` · 1 × `TextureWindow`  
**Take out:** `Mouse` · `OR` · `Switch` · `StartInkDraw` · `Group` · `Renderer`  

**Connect:**

- `Terrain`: `Seed` 12, `Rain` 0
- `Terrain.State` → `ErosionInk.Input`, `Map Scale` 0.88, `Levels` 8
- `ErosionInk`: `Output Size` 1280, 800 and `Output Format` R8G8B8A8_UNorm, `Clock.Time` → `Time`
- `ErosionInk` → `TextureWindow.Input`

**Check:** A dry island. Change `Levels` for more or fewer lines.

> **Magnifying glass: A picture as memory**
>
> <img src="images/manual/zoom2.svg" width="480" alt="A picture as memory">
>
> Every pixel remembers four numbers: height, water, trace and flow. The new picture is made from the old one, four times per frame.

## Step 3 · The rain

Water looks for the lower neighbour and takes soil along.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The rain"></td>
<td width="50%" valign="top"><img src="images/manual/12b.jpg" width="100%" alt="Erosion after this step"></td>
</tr></table>

**Parts:** new values at `Terrain`  

**Connect:**

- `Terrain`: `Cloud` -0.3, -0.1 · `Radius` 0.22
- `Terrain.Rain` to 0.4

**Check:** Water collects in the island, black and gray. The lines change.

> **Magnifying glass: One calculation step**
>
> <img src="images/manual/zoom3.svg" width="480" alt="One calculation step">
>
> A lot of water on a steep spot digs the most.

## Step 4 · The cloud

Ink lies on top of the picture from the graphics card.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The cloud"></td>
<td width="50%" valign="top"><img src="images/manual/12d.jpg" width="100%" alt="Erosion after this step"></td>
</tr></table>

**Parts:** 1 × `CloudInkDraw` · 1 × `Group` · 1 × `InkOver`  

**Connect:**

- `CloudInkDraw`: `Cloud`, `Radius`, `Rain` with the same values as `Terrain`
- `Clock.Time` → `CloudInkDraw.Time`, `Clock.Seed` → `Seed`
- `CloudInkDraw.Layer` and `HudDraw.Layer` → `Group`
- `ErosionInk` → `InkOver.Picture`, `Group` → `InkOver.Drawing`
- `InkOver` → `TextureWindow.Input`

**Check:** The cloud with slanted lines of rain stands above the wet patch. The title is at the top left.

## Step 5 · The controls

You carry the cloud.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/12c.jpg" width="100%" alt="Erosion after this step"></td>
</tr></table>

**Parts:** 1 × `WindowMouse` · 1 × `ErosionControl` · 1 × `Slot Source`  

**Connect:**

- `TextureWindow.Input Source` → Slot `Source`, Slot → `WindowMouse.Source`. This is how the mouse gets here.
- `WindowMouse.Position In World` → `Mouse`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs, `Clock.Dt` → `Dt`
- `Clock.Time` → `Time`
- `Cloud`, `Radius`, `Rain`, `Burst` → `Terrain` and `CloudInkDraw`
- `Seed` → `Terrain`, `Levels` → `ErosionInk`
- `Hud` → `HudDraw.Hud`

**Check:** The cloud follows the mouse or the left stick. Hold, or pull the trigger, for heavy rain. A makes a cloudburst, X a new island.

## Step 6 · The way back

Rain hums softly, the cloudburst kicks.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/12c.jpg" width="100%" alt="Erosion after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble`  

**Connect:**

- `ErosionControl.Rumble` → write Slot `Rumble`
- Read Slot `Rumble` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Press A.

## Done

Compare with the finished patch: open [`Play12.vl`](Play12.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 11 · Cavernous](../11_CAVERNOUS/Manual.md) · [The page of this day](README.md) · [Day 13 · Dune →](../13_DUNE/Manual.md)
