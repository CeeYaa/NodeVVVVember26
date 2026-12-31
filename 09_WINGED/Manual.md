# Day 09 · Winged: how to build it

**Moths circle a light.**

6 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Winged, finished](images/manual/09c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`09_WINGED.vl`](09_WINGED.vl). Here you put them together piece by piece.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `09_WINGED/09_WINGED.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The light](#step-2--the-light) · [3 The moths](#step-3--the-moths) · [4 Hatching and trails](#step-4--hatching-and-trails) · [5 The controls](#step-5--the-controls) · [6 The way back](#step-6--the-way-back)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My09.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` and `HudDraw` to “09 · Winged”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The light

First the thing everything turns around.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The light"></td>
<td width="50%" valign="top"><img src="images/manual/09a.jpg" width="100%" alt="Winged after this step"></td>
</tr></table>

**Parts:** 1 × `Swarm` · 1 × `WingedInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- `WingedInkDraw.Light Position` = 0, 0
- `Swarm`: `Count` 120, `Max Speed` 0.7, `Orbit` 0.7, `Separation` 1.2, `Cohesion` 0.4
- `Swarm.Halo Radius` → `WingedInkDraw`

**Check:** A black dot with a gray halo. The moths are flying already, you just cannot see them yet.

## Step 3 · The moths

The swarm gets bodies and wings.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The moths"></td>
<td width="50%" valign="top"><img src="images/manual/09b.jpg" width="100%" alt="Winged after this step"></td>
</tr></table>

**Parts:** 1 × `MothShapes`  

**Connect:**

- `Swarm.Flock` → `MothShapes.Moths`
- `Wings` and `Bodies` → `WingedInkDraw`

**Check:** Moths circle the light and flutter.

> **Magnifying glass: Four forces, one moth**
>
> <img src="images/manual/zoom3.svg" width="480" alt="Four forces, one moth">
>
> Every moth adds up four arrows: towards the light and around it, distance to its neighbours, a little flutter, and fright at the press of a button. The sum changes its speed, the speed changes its place.

## Step 4 · Hatching and trails

Now you see the movement even in a still picture.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: Hatching and trails"></td>
<td width="50%" valign="top"><img src="images/manual/09c.jpg" width="100%" alt="Winged after this step"></td>
</tr></table>

**Parts:** new links: Hatches, Trails  

**Connect:**

- `MothShapes.Hatches` and `Trails` → `WingedInkDraw`

**Check:** Hatched wings, thin trails behind every moth.

## Step 5 · The controls

You carry the light.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/09c.jpg" width="100%" alt="Winged after this step"></td>
</tr></table>

**Parts:** 1 × `WingedPilot`  

**Connect:**

- `Mouse.Position In World` → `Mouse World`, `Left Pressed` → `Mouse Down`
- `PadInput`: Sticks, Right Trigger, A, B, Up, Down, Menu → same-named inputs
- `Light` → `Swarm.Target` and `WingedInkDraw.Light Position`
- `Pull`, `Count`, `Scatter` → `Swarm`
- `Hud` → `HudDraw.Hud`

**Check:** The light follows the mouse. Press or pull the trigger to attract the moths, the D-pad changes their number.

## Step 6 · The way back

You feel the swarm in your hand.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/09c.jpg" width="100%" alt="Winged after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble`  

**Connect:**

- `WingedPilot.Rumble` → write Slot `Rumble`
- Read Slot `Rumble` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Pull the trigger and feel it.

## Done

Compare with the finished patch: open [`Play09.vl`](Play09.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 08 · Mycelium](../08_MYCELIUM/Manual.md) · [The page of this day](README.md) · [Day 10 · Geode →](../10_GEODE/Manual.md)
