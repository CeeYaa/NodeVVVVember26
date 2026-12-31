# Day 29 · Chromatic: how to build it

**The colours of the month as a cloud of dots, without any colour.**

5 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Chromatic, finished](images/manual/29c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`29_CHROMATIC.vl`](29_CHROMATIC.vl). Here you put them together piece by piece. This day has no way back: its rumble is fixed at zero.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `29_CHROMATIC/29_CHROMATIC.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The cloud](#step-2--the-cloud) · [3 The axis](#step-3--the-axis) · [4 The chosen day](#step-4--the-chosen-day) · [5 The controls](#step-5--the-controls)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My29.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` to “29 · Chromatic” and in `HudDraw` to “Day 29 / 30 : Chromatic”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The cloud

1800 dots: 30 days with five colours each.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The cloud"></td>
<td width="50%" valign="top"><img src="images/manual/29a.jpg" width="100%" alt="Chromatic after this step"></td>
</tr></table>

**Parts:** 1 × `Clock` · 1 × `ColorCloud` · 1 × `ChromaInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- Add `Ink.vl` as a dependency, `Clock` is in there. `Clock.Seed` → `ChromaInkDraw.Seed`: this makes the ink tremble
- `ColorCloud`: `Yaw` 0.0955, `Pitch` 0.0716, `Zoom` 1, `Seed` 29
- `ColorCloud.Near`, `Mid`, `Far` → `ChromaInkDraw`
- `ChromaInkDraw`: `Zoom` 1, `Radius` 0

**Check:** A cloud of dots. What is near is big and black.

> **Magnifying glass: A colour becomes a place**
>
> <img src="images/manual/zoom2.svg" width="480" alt="A colour becomes a place">
>
> Lightness becomes height, colourfulness becomes distance from the axis, hue becomes the angle. So every colour has exactly one place.

## Step 3 · The axis

Three rings turn the heap into a space.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The axis"></td>
<td width="50%" valign="top"><img src="images/manual/29b.jpg" width="100%" alt="Chromatic after this step"></td>
</tr></table>

**Parts:** new link: Axis  

**Connect:**

- `ColorCloud.Axis` → `ChromaInkDraw`

**Check:** An axis and three rings. Now you see at what angle you are looking.

## Step 4 · The chosen day

A ring around one day, and next to it its five colours as hatching.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The chosen day"></td>
<td width="50%" valign="top"><img src="images/manual/29c.jpg" width="100%" alt="Chromatic after this step"></td>
</tr></table>

**Parts:** 1 × `DayPick`  

**Connect:**

- `ColorCloud.Centres` and `Depths` → `DayPick`, `Zoom` 1
- `DayPick.At`, `Radius`, `Day` → `ChromaInkDraw`

**Check:** The ring sits on the day, its name is on the right. Angle of the hatching = hue, density = colourfulness.

## Step 5 · The controls

Turn the cloud.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/29c.jpg" width="100%" alt="Chromatic after this step"></td>
</tr></table>

**Parts:** 1 × `OrbitControl`  

**Connect:**

- `Mouse.Position In World` → `Mouse`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs, `Clock.Dt` → `Dt`
- `Yaw`, `Pitch`, `Zoom`, `Block`, `Seed` → `ColorCloud`
- `Zoom`, `Block`, `Next`, `Pick` → `DayPick`, plus `Mouse.Position In World` → `Mouse`
- `Zoom` and `Block` → `ChromaInkDraw`
- `Hud` → `HudDraw.Hud`

**Check:** Drag the mouse or use the left stick to turn, a click picks the nearest day at the pointer. A goes on to the next day.

## Done

Compare with the finished patch: open [`Play29.vl`](Play29.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 28 · X-ray](../28_XRAY/Manual.md) · [The page of this day](README.md) · [Day 30 · Fractal →](../30_FRACTAL/Manual.md)
