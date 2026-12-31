# Day 17 · Caustics: how to build it

**The net of light on the floor of a swimming pool.**

6 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Caustics, finished](images/manual/17c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`17_CAUSTICS.vl`](17_CAUSTICS.vl). Here you put them together piece by piece. The shaders of this day are in `shaders/`.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `17_CAUSTICS/17_CAUSTICS.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The pool](#step-2--the-pool) · [3 The net of light](#step-3--the-net-of-light) · [4 The sun](#step-4--the-sun) · [5 The controls](#step-5--the-controls) · [6 The way back](#step-6--the-way-back)

## Step 1 · The start template

This day calculates on the graphics card. Only the gamepad and the title stay from the template.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My17.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` to “17 · Caustics” and in `HudDraw` to “Day 17 / 30 : Caustics”
- Add the packages `VL.Stride` and `VL.Stride.Runtime`, plus the files `Ink.vl` and `Shade.vl`

**Check:** The square is there. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The pool

Tiles from above, with almost calm water over them.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The pool"></td>
<td width="50%" valign="top"><img src="images/manual/17a.jpg" width="100%" alt="Caustics after this step"></td>
</tr></table>

**Parts:** 1 × `Clock` · 1 × `Pool` · 1 × `PoolInk` · 1 × `TextureWindow`  
**Take out:** `Mouse` · `OR` · `Switch` · `StartInkDraw` · `Group` · `Renderer`  

**Connect:**

- `Pool`: `Wind` off, `Clock.Time` → `Time`
- `Pool.State` → `PoolInk.Input`
- `PoolInk`: `Sun` -0.55, -0.45 · `Deep` 8
- `PoolInk`: `Output Size` 1280, 800 and `Output Format` R8G8B8A8_UNorm, `Clock.Time` → `Time`
- `PoolInk` → `TextureWindow.Input`

**Check:** A grid of tiles. Now and then a drop falls and draws a ring of light.

## Step 3 · The net of light

The wind makes waves, and every wave is a small lens.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The net of light"></td>
<td width="50%" valign="top"><img src="images/manual/17b.jpg" width="100%" alt="Caustics after this step"></td>
</tr></table>

**Parts:** new value at `Pool`  

**Connect:**

- `Pool.Wind` on

**Check:** The tiles wobble, light gathers in black lines everywhere.

> **Magnifying glass: Where the net comes from**
>
> <img src="images/manual/zoom3.svg" width="480" alt="Where the net comes from">
>
> A wave bends the light. Rays run together under a crest. Where many land it would be bright. Here that is where the ink goes.

## Step 4 · The sun

It stands at the edge of the picture, that is where the light comes from.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The sun"></td>
<td width="50%" valign="top"><img src="images/manual/17d.jpg" width="100%" alt="Caustics after this step"></td>
</tr></table>

**Parts:** 1 × `SunInkDraw` · 1 × `Group` · 1 × `InkOver`  

**Connect:**

- `SunInkDraw.Sun` = -0.55, -0.45, the same value as at `PoolInk`
- Leave `SunInkDraw.Words` empty
- `SunInkDraw.Layer` and `HudDraw.Layer` → `Group`
- `PoolInk` → `InkOver.Picture`, `Group` → `InkOver.Drawing`
- `InkOver` → `TextureWindow.Input`

**Check:** A black dot with a halo stands next to the pool. The title is at the top left.

## Step 5 · The controls

You move the sun and let it drip.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/17c.jpg" width="100%" alt="Caustics after this step"></td>
</tr></table>

**Parts:** 1 × `WindowMouse` · 1 × `PoolControl` · 1 × `Slot Source`  

**Connect:**

- `TextureWindow.Input Source` → Slot `Source`, Slot → `WindowMouse.Source`. This is how the mouse gets here.
- `WindowMouse.Position In World` → `Mouse`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs, `Clock.Dt` → `Dt`
- `Clock.Time` → `Time`
- `Drop`, `Place`, `Wind` → `Pool`
- `Sun` → `PoolInk` and `SunInkDraw`, `Depth` → `PoolInk.Deep`, `Words` → `SunInkDraw`
- `Hud` → `HudDraw.Hud`

**Check:** Drag the mouse or use the left stick to lead the sun, a click or A lets a drop fall, the right stick changes the depth, Y switches the wind.

## Step 6 · The way back

Every drop taps your hand.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/17c.jpg" width="100%" alt="Caustics after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble`  

**Connect:**

- `PoolControl.Rumble` → write Slot `Rumble`
- Read Slot `Rumble` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Press A.

## Done

Compare with the finished patch: open [`Play17.vl`](Play17.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 16 · Wave](../16_WAVE/Manual.md) · [The page of this day](README.md) · [Day 18 · Prism →](../18_PRISM/Manual.md)
