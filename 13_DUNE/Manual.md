# Day 13 · Dune: how to build it

**A day in a field of dunes. The wind moves everything.**

6 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Dune, finished](images/manual/13c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`13_DUNE.vl`](13_DUNE.vl). Here you put them together piece by piece. The shaders of this day are in `shaders/`.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `13_DUNE/13_DUNE.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The dunes](#step-2--the-dunes) · [3 The evening](#step-3--the-evening) · [4 Sand and sun](#step-4--sand-and-sun) · [5 The controls](#step-5--the-controls) · [6 The way back](#step-6--the-way-back)

## Step 1 · The start template

This day calculates on the graphics card. Only the gamepad and the title stay from the template.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My13.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` to “13 · Dune” and in `HudDraw` to “Day 13 / 30 : Dune”
- Add the packages `VL.Stride` and `VL.Stride.Runtime`, plus the files `Ink.vl` and `Shade.vl`

**Check:** The square is there. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The dunes

The wind makes the shape, the sun makes the shadow.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The dunes"></td>
<td width="50%" valign="top"><img src="images/manual/13a.jpg" width="100%" alt="Dune after this step"></td>
</tr></table>

**Parts:** 1 × `Clock` · 1 × `Wind` · 1 × `SunPath` · 1 × `DuneField` · 1 × `DuneInk` · 1 × `TextureWindow`  
**Take out:** `Mouse` · `OR` · `Switch` · `StartInkDraw` · `Group` · `Renderer`  

**Connect:**

- `Wind.Goal` = 0.2, 0.05, `Clock.Dt` → `Dt`
- `Wind.Way` and `Drift` → `DuneField`, `Field` 13
- `SunPath.Hour` = 12
- `DuneField` → `DuneInk.Input`, `SunPath.Way` → `Sun`, `Rise` → `Rise`
- `DuneInk`: `Output Size` 1280, 800 and `Output Format` R8G8B8A8_UNorm, `Clock.Time` → `Time`
- `DuneInk` → `TextureWindow.Input`

**Check:** Black crests wander slowly. At noon the shadows are narrow.

> **Magnifying glass: Dunes without a memory**
>
> <img src="images/manual/zoom2.svg" width="480" alt="Dunes without a memory">
>
> No picture remembers the last one here. Place, wind and distance travelled give every height directly. That is why you can also turn the clock backwards.

## Step 3 · The evening

The same dunes at another hour.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The evening"></td>
<td width="50%" valign="top"><img src="images/manual/13b.jpg" width="100%" alt="Dune after this step"></td>
</tr></table>

**Parts:** new value at `SunPath`  

**Connect:**

- Drag `SunPath.Hour` to 17

**Check:** The sun is low and the shadows get wide.

> **Magnifying glass: How the shadow is made**
>
> <img src="images/manual/zoom3.svg" width="480" alt="How the shadow is made">
>
> Every point looks towards the sun. If something there is higher than the ray of light, the point is in the shadow.

## Step 4 · Sand and sun

Grains, sun and wind arrow go on top as ink.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: Sand and sun"></td>
<td width="50%" valign="top"><img src="images/manual/13d.jpg" width="100%" alt="Dune after this step"></td>
</tr></table>

**Parts:** 1 × `DuneInkDraw` · 1 × `Group` · 1 × `InkOver`  

**Connect:**

- `DuneInkDraw`: `Hour` 15, and `SunPath.Hour` to 15 too
- `SunPath.Way` and `Height` → `DuneInkDraw.Sun` and `Height`
- `Wind.Way` and `Speed` → `DuneInkDraw.Wind` and `Speed`
- `Clock.Time` → `DuneInkDraw.Time`, `Clock.Seed` → `Seed`
- `DuneInkDraw.Layer` and `HudDraw.Layer` → `Group`
- `DuneInk` → `InkOver.Picture`, `Group` → `InkOver.Drawing`
- `InkOver` → `TextureWindow.Input`

**Check:** Small grains fly with the wind. The sun stands at the edge, the arrow at the top right.

## Step 5 · The controls

Clock and wind are yours.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/13c.jpg" width="100%" alt="Dune after this step"></td>
</tr></table>

**Parts:** 1 × `WindowMouse` · 1 × `DuneControl` · 1 × `Slot Source`  

**Connect:**

- `TextureWindow.Input Source` → Slot `Source`, Slot → `WindowMouse.Source`. This is how the mouse gets here.
- `WindowMouse.Position In World` → `Mouse`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs, `Clock.Dt` → `Dt`
- `Hour` → `SunPath` and `DuneInkDraw`
- `Wind` → `Wind.Goal`, `Field` → `DuneField`, `Words` → `DuneInkDraw`
- `Hud` → `HudDraw.Hud`

**Check:** The left stick blows, the right stick or the trigger turn the clock. Drag the mouse for a gust. Y shows examples, A makes new dunes.

## Step 6 · The way back

New dunes come with a kick.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/13c.jpg" width="100%" alt="Dune after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble`  

**Connect:**

- `DuneControl.Rumble` → write Slot `Rumble`
- Read Slot `Rumble` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Press A.

## Done

Compare with the finished patch: open [`Play13.vl`](Play13.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 12 · Erosion](../12_EROSION/Manual.md) · [The page of this day](README.md) · [Day 14 · Shell →](../14_SHELL/Manual.md)
