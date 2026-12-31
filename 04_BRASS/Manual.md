# Day 04 · Brass: how to build it

**A tube, a bell, three valves and air.**

6 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Brass, finished](images/manual/04c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`04_BRASS.vl`](04_BRASS.vl). Here you put them together piece by piece.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `04_BRASS/04_BRASS.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The tube](#step-2--the-tube) · [3 Bell and valves](#step-3--bell-and-valves) · [4 The sound](#step-4--the-sound) · [5 The controls](#step-5--the-controls) · [6 The way back](#step-6--the-way-back)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My04.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` and `HudDraw` to “04 · Brass”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The tube

A line with loops, drawn thick in ink.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The tube"></td>
<td width="50%" valign="top"><img src="images/manual/04a.jpg" width="100%" alt="Brass after this step"></td>
</tr></table>

**Parts:** 1 × `BrassTube` · 1 × `BrassInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- Set `BrassTube.Seed` by hand first
- `BrassTube.Tube Line` → `BrassInkDraw.Tube Line`

**Check:** A tube with three loops and a gray shadow. Another `Seed` bends it differently.

## Step 3 · Bell and valves

Now you can tell it is an instrument.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: Bell and valves"></td>
<td width="50%" valign="top"><img src="images/manual/04b.jpg" width="100%" alt="Brass after this step"></td>
</tr></table>

**Parts:** new links: Bell, Valves  

**Connect:**

- `Bell Outline` → `BrassInkDraw.Bell Outline`
- `Valve Bases` and `Valve Tops` → `BrassInkDraw`

**Check:** The bell sits at the end of the tube, a valve in every loop.

> **Magnifying glass: How BrassTube is built**
>
> <img src="images/manual/zoom3.svg" width="480" alt="How BrassTube is built">
>
> The plan comes from the `Seed`. It knows where the valves sit and where the opening is. Valves and sound rings just hang on to it.

## Step 4 · The sound

You can draw sound: rings that grow out of the bell.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The sound"></td>
<td width="50%" valign="top"><img src="images/manual/04c.jpg" width="100%" alt="Brass after this step"></td>
</tr></table>

**Parts:** new links: Ring  

**Connect:**

- `Ring Centers` and `Ring Radii` → `BrassInkDraw`
- For testing, set `BrassTube.Air` to 0.9

**Check:** Gray rings grow in front of the bell. With `Air` 0 they vanish.

## Step 5 · The controls

Now you blow.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/04b.jpg" width="100%" alt="Brass after this step"><br><sub>not pressed</sub><br><img src="images/manual/04c.jpg" width="100%" alt="Brass after this step"><br><sub>pressed</sub></td>
</tr></table>

**Parts:** 1 × `BrassControl`  

**Connect:**

- `Mouse.Left Pressed` → `Mouse Down`
- `PadInput`: Right Trigger, Right Stick, A, Y, X Down, B Down, Left Shoulder, Menu → same-named inputs
- `Air`, `Valve 1` to `Valve 3`, `Seed`, `Flare` → `BrassTube`
- `Hud` → `HudDraw.Hud`

**Check:** The right trigger blows, X, Y and B press the valves, A builds a new instrument.

## Step 6 · The way back

The air vibrates in the gamepad.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/04b.jpg" width="100%" alt="Brass after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble Back`  

**Connect:**

- `BrassControl.Rumble` → write Slot `Rumble Back`
- Read Slot `Rumble Back` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Pull the trigger: the more air, the stronger it gets.

## Done

Compare with the finished patch: open [`Play04.vl`](Play04.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 03 · Stitch](../03_STITCH/Manual.md) · [The page of this day](README.md) · [Day 05 · Clockwork →](../05_CLOCKWORK/Manual.md)
