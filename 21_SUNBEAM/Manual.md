# Day 21 · Sunbeam: how to build it

**A room, a window and the sun over Berlin.**

6 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Sunbeam, finished](images/manual/21c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`21_SUNBEAM.vl`](21_SUNBEAM.vl). Here you put them together piece by piece.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `21_SUNBEAM/21_SUNBEAM.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The room](#step-2--the-room) · [3 The light](#step-3--the-light) · [4 The dust](#step-4--the-dust) · [5 The controls](#step-5--the-controls) · [6 The way back](#step-6--the-way-back)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My21.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` to “21 · Sunbeam” and in `HudDraw` to “Day 21 / 30 : Sunbeam”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The room

Everything lies in shadow: gray with ink lines.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The room"></td>
<td width="50%" valign="top"><img src="images/manual/21a.jpg" width="100%" alt="Sunbeam after this step"></td>
</tr></table>

**Parts:** 1 × `Clock` · 1 × `SunbeamInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- Add `Ink.vl` as a dependency, `Clock` is in there. `Clock.Seed` → `SunbeamInkDraw.Seed`: this makes the ink tremble
- `SunbeamInkDraw.Hour` = 11, `When` and `Status` empty

**Check:** A gray room with table, chair and window. An arc at the top right shows where the sun is.

## Step 3 · The light

Light is not a ray here, but a gap in the gray.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The light"></td>
<td width="50%" valign="top"><img src="images/manual/21b.jpg" width="100%" alt="Sunbeam after this step"></td>
</tr></table>

**Parts:** 1 × `SunWay` · 1 × `WindowLight`  

**Connect:**

- `SunWay`: `Day` 172 (21 June), `Hour` 11
- `SunWay.Way`, `Enters`, `Up` → `WindowLight`
- `WindowLight.Beams` and `Patches` → `SunbeamInkDraw`

**Check:** White light falls through four panes. The cross of the window lies on the floor.

> **Magnifying glass: From the clock to the patch of light**
>
> <img src="images/manual/zoom3.svg" width="480" alt="From the clock to the patch of light">
>
> Day and hour give the direction of the sun. Every pane has four corners. Every corner travels in that direction until it meets the floor or a wall.

## Step 4 · The dust

1600 grains float. You only see those in the light.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The dust"></td>
<td width="50%" valign="top"><img src="images/manual/21c.jpg" width="100%" alt="Sunbeam after this step"></td>
</tr></table>

**Parts:** 1 × `Dust`  

**Connect:**

- `SunWay.Way` and `Enters` → `Dust`, `Amount` 0.45, `Seed` 21
- `Clock.Time` and `Dt` → `Dust`
- `Dust.Points` → `SunbeamInkDraw.Dust`, `SunWay.Status` → `Status`

**Check:** Small dots float in the beam of light.

## Step 5 · The controls

You turn the clock.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/21c.jpg" width="100%" alt="Sunbeam after this step"></td>
</tr></table>

**Parts:** 1 × `SunControl`  

**Connect:**

- `Mouse.Position In World` → `Mouse`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs, `Clock.Dt` → `Dt`
- `Hour` and `Day` → `SunWay`, `Hour` and `When` → `SunbeamInkDraw`
- `Dust` → `Dust.Amount`, `Open` and `Seed` → `Dust`
- `Hud` → `HudDraw.Hud`

**Check:** The left stick, or the mouse in the lower third, sets the clock. Y changes the date, A opens the window and stirs up the dust.

## Step 6 · The way back

You feel a kick when the window opens.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/21c.jpg" width="100%" alt="Sunbeam after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble`  

**Connect:**

- `SunControl.Rumble` → write Slot `Rumble`
- Read Slot `Rumble` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Press A.

## Done

Compare with the finished patch: open [`Play21.vl`](Play21.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 20 · Smoke](../20_SMOKE/Manual.md) · [The page of this day](README.md) · [Day 22 · Lens →](../22_LENS/Manual.md)
