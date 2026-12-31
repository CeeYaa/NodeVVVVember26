# Day 20 · Smoke: how to build it

**Smoke that you can steer.**

5 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Smoke, finished](images/manual/20c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`20_SMOKE.vl`](20_SMOKE.vl). Here you put them together piece by piece. The shaders of this day are in `shaders/`.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `20_SMOKE/20_SMOKE.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The smoke](#step-2--the-smoke) · [3 The incense stick](#step-3--the-incense-stick) · [4 The controls](#step-4--the-controls) · [5 The way back](#step-5--the-way-back)

## Step 1 · The start template

This day calculates on the graphics card. Only the gamepad and the title stay from the template.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My20.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` to “20 · Smoke” and in `HudDraw` to “Day 20 / 30 : Smoke”
- Add the packages `VL.Stride` and `VL.Stride.Runtime`, plus the files `Ink.vl` and `Shade.vl`

**Check:** The square is there. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The smoke

A thread rises and breaks up into swirls.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The smoke"></td>
<td width="50%" valign="top"><img src="images/manual/20a.jpg" width="100%" alt="Smoke after this step"></td>
</tr></table>

**Parts:** 1 × `Clock` · 1 × `Smoke` · 1 × `SmokeInk` · 1 × `TextureWindow`  
**Take out:** `Mouse` · `OR` · `Switch` · `StartInkDraw` · `Group` · `Renderer`  

**Connect:**

- `Smoke`: `Air` 20, everything else 0 or off
- `Clock.Time` and `Dt` → `Smoke`
- `Smoke.State` → `SmokeInk.Input`
- `SmokeInk`: `Output Size` 1280, 800 and `Output Format` R8G8B8A8_UNorm, `Clock.Time` → `Time`
- `SmokeInk` → `TextureWindow.Input`

**Check:** After a few seconds smoke rises, drawn with three contour lines.

> **Magnifying glass: Three shaders, new in every frame**
>
> <img src="images/manual/zoom2.svg" width="480" alt="Three shaders, new in every frame">
>
> First the smoke travels with the air. Then air moves away from where it piles up. Only swirls are left.

## Step 3 · The incense stick

Now you know where the smoke comes from.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The incense stick"></td>
<td width="50%" valign="top"><img src="images/manual/20b.jpg" width="100%" alt="Smoke after this step"></td>
</tr></table>

**Parts:** 1 × `StickInkDraw` · 1 × `Group` · 1 × `InkOver`  

**Connect:**

- `StickInkDraw.Draft` = 0, 0, `Words` empty
- `Clock.Time` → `StickInkDraw.Time`, `Clock.Seed` → `Seed`
- `StickInkDraw.Layer` and `HudDraw.Layer` → `Group`
- `SmokeInk` → `InkOver.Picture`, `Group` → `InkOver.Drawing`
- `InkOver` → `TextureWindow.Input`

**Check:** Holder, stick and ember stand right below the thread. A little ash falls.

## Step 4 · The controls

You are the draft.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/20c.jpg" width="100%" alt="Smoke after this step"></td>
</tr></table>

**Parts:** 1 × `WindowMouse` · 1 × `SmokeControl` · 1 × `Slot Source`  

**Connect:**

- `TextureWindow.Input Source` → Slot `Source`, Slot → `WindowMouse.Source`. This is how the mouse gets here.
- `WindowMouse.Position In World` → `Mouse`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs, `Clock.Dt` → `Dt`
- `Draft`, `Stir`, `Speed`, `Puff`, `Clear`, `Air` → `Smoke`
- `Draft`, `Puff`, `Words` → `StickInkDraw`
- `Hud` → `HudDraw.Hud`

**Check:** The left stick blows, A or the trigger sends up a thick cloud. Hold the mouse to stir, B clears the air.

## Step 5 · The way back

You can feel the puff.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/20c.jpg" width="100%" alt="Smoke after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble`  

**Connect:**

- `SmokeControl.Rumble` → write Slot `Rumble`
- Read Slot `Rumble` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Press A.

## Done

Compare with the finished patch: open [`Play20.vl`](Play20.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 19 · Shimmer](../19_SHIMMER/Manual.md) · [The page of this day](README.md) · [Day 21 · Sunbeam →](../21_SUNBEAM/Manual.md)
