# Day 15 · Pearl: how to build it

**Up to 120 pearls roll in a bowl.**

5 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Pearl, finished](images/manual/15c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`15_PEARL.vl`](15_PEARL.vl). Here you put them together piece by piece.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `15_PEARL/15_PEARL.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The bowl](#step-2--the-bowl) · [3 The pearls](#step-3--the-pearls) · [4 The controls](#step-4--the-controls) · [5 The way back](#step-5--the-way-back)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My15.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` to “15 · Pearl” and in `HudDraw` to “Day 15 / 30 : Pearl”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The bowl

Four circles and a crescent, that is all.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The bowl"></td>
<td width="50%" valign="top"><img src="images/manual/15a.jpg" width="100%" alt="Pearl after this step"></td>
</tr></table>

**Parts:** 1 × `Clock` · 1 × `BowlLayer`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- Add `Ink.vl` as a dependency, `Clock` is in there. `Clock.Seed` → `BowlLayer.Seed`: this makes the ink tremble
- `BowlLayer`: `Tilt` 0, 0 · `Bowl` 0, 0.06
- `Shadow` and `Layer` → `Group`

**Check:** An empty bowl from above, with a shadow inside.

## Step 3 · The pearls

Physics calculates, and the same small drawing paints every pearl.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The pearls"></td>
<td width="50%" valign="top"><img src="images/manual/15b.jpg" width="100%" alt="Pearl after this step"></td>
</tr></table>

**Parts:** 1 × `PearlBox` · 2 × `PearlLayer`  

**Connect:**

- `PearlBox`: `Bowl` and `Center` 0, 0.06 · `Size` 1 · `Clock.Dt` → `Dt`
- `PearlBox.Recipe` = 1: one pearl per frame, 120 at most
- `Pearls` → both `PearlLayer`. One with `Table` on, one with it off, `Clock.Seed` → `Seed`.
- Order in the `Group`: `Shadow`, pearls on the table, bowl, pearls inside, `PearlBox.Status`

**Check:** They patter down until 120 pearls lie in the bowl.

> **Magnifying glass: One pearl in one frame**
>
> <img src="images/manual/zoom3.svg" width="480" alt="One pearl in one frame">
>
> Every pearl is a record: place, speed, radius, height, fall, slot. Twice per frame it rolls a bit and pushes its neighbours away.

## Step 4 · The controls

Now you tilt the bowl.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/15c.jpg" width="100%" alt="Pearl after this step"></td>
</tr></table>

**Parts:** 1 × `PearlControl`  

**Connect:**

- `Mouse.Position In World` → `Mouse`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs, `Clock.Dt` → `Dt`
- `Tilt` and `Bowl` → `BowlLayer`, `PearlBox` and both `PearlLayer`
- `Recipe`, `Center`, `Size`, `Clear` → `PearlBox`
- `Hud` → `HudDraw.Hud`

**Check:** The left stick tilts, the right one moves, the trigger shakes. A drops one pearl, X a handful, B empties. With the mouse you drag the bowl, a click drops a pearl.

## Step 5 · The way back

You feel the falling and the shaking in your hand.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/15c.jpg" width="100%" alt="Pearl after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble`  

**Connect:**

- `PearlControl.Rumble` → write Slot `Rumble`
- Read Slot `Rumble` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Press A, then hold the trigger.

## Done

Compare with the finished patch: open [`Play15.vl`](Play15.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 14 · Shell](../14_SHELL/Manual.md) · [The page of this day](README.md) · [Day 16 · Wave →](../16_WAVE/Manual.md)
