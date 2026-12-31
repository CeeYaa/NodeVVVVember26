# Day 11 · Cavernous: how to build it

**A cave you only see where the torch shines.**

6 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Cavernous, finished](images/manual/11c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`11_CAVERNOUS.vl`](11_CAVERNOUS.vl). Here you put them together piece by piece.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `11_CAVERNOUS/11_CAVERNOUS.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The torch](#step-2--the-torch) · [3 The walls](#step-3--the-walls) · [4 The memory](#step-4--the-memory) · [5 The controls](#step-5--the-controls) · [6 The way back](#step-6--the-way-back)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My11.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` to “11 · Cavernous” and in `HudDraw` to “Day 11 / 30 : Cavernous”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The torch

A dot with a halo. It already walks through a cave you cannot see yet.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The torch"></td>
<td width="50%" valign="top"><img src="images/manual/11a.jpg" width="100%" alt="Cavernous after this step"></td>
</tr></table>

**Parts:** 1 × `Clock` · 1 × `CaveMap` · 1 × `Walker` · 1 × `CaveInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- Add `Ink.vl` as a dependency, `Clock` is in there. `Clock.Seed` → `CaveInkDraw.Seed`: this makes the ink tremble
- `CaveMap.Seed` = 11, `Walls` and `Items` → `Walker.Walls` and `Hidden`
- `Walker.Alone` on, `Clock.Dt` → `Walker.Dt`: the figure walks by itself
- `Walker.Place` → `CaveInkDraw.Place`, `Halo` = 0.075

**Check:** The dot walks and turns at invisible walls.

> **Magnifying glass: Noise becomes a cave**
>
> <img src="images/manual/zoom2.svg" width="480" alt="Noise becomes a cave">
>
> First chance: every cell is rock or floor. Then smooth four times: a cell does what most of its neighbours do. At the end water runs from the middle. What stays dry becomes rock.

## Step 3 · The walls

The torch sends out 160 rays. Where they end there is rock.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The walls"></td>
<td width="50%" valign="top"><img src="images/manual/11b.jpg" width="100%" alt="Cavernous after this step"></td>
</tr></table>

**Parts:** 1 × `Torch`  

**Connect:**

- `CaveMap.Walls` and `Walker.Place` → `Torch`, `Radius` = 8, `Seed` = 11
- `Torch.Near`, `Far` and `Hatch` → `CaveInkDraw`

**Check:** Pieces of wall with scribbled hatching appear around the dot and sink away again.

> **Magnifying glass: Lit or dark?**
>
> <img src="images/manual/zoom3.svg" width="480" alt="Lit or dark?">
>
> A cell is lit if it is closer than the end of its ray. What was lit once stays in the memory.

## Step 4 · The memory

Where you have been, gray stays behind.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The memory"></td>
<td width="50%" valign="top"><img src="images/manual/11c.jpg" width="100%" alt="Cavernous after this step"></td>
</tr></table>

**Parts:** new links: Memory, Items  

**Connect:**

- `Torch.Memory`, `Lit` and `Seen` → `CaveInkDraw`
- `Walker.Items` and `Status` → `CaveInkDraw`

**Check:** A gray patch grows behind the light. Five finds are waiting in it.

## Step 5 · The controls

Now you carry the torch.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/11c.jpg" width="100%" alt="Cavernous after this step"></td>
</tr></table>

**Parts:** 1 × `CaveControl`  

**Connect:**

- `Mouse.Position In World` → `Mouse`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs, `Clock.Dt` → `Dt`
- `Move`, `Aim`, `Follow`, `Alone` → `Walker`
- `Seed` → `CaveMap`, `Walker`, `Torch`
- `Radius` → `Torch`, `Halo` → `CaveInkDraw`
- `Hud` → `HudDraw.Hud`

**Check:** The left stick walks, the trigger changes the light, A opens a new cave. With the mouse: hold it down and the figure comes.

## Step 6 · The way back

You feel a new cave in your hand.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/11c.jpg" width="100%" alt="Cavernous after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble`  

**Connect:**

- `CaveControl.Rumble` → write Slot `Rumble`
- Read Slot `Rumble` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Press A.

## Done

Compare with the finished patch: open [`Play11.vl`](Play11.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 10 · Geode](../10_GEODE/Manual.md) · [The page of this day](README.md) · [Day 12 · Erosion →](../12_EROSION/Manual.md)
