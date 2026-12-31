# Day 14 · Shell: how to build it

**Four numbers, nine shells and everything in between.**

5 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Shell, finished](images/manual/14c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`14_SHELL.vl`](14_SHELL.vl). Here you put them together piece by piece.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `14_SHELL/14_SHELL.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The shell](#step-2--the-shell) · [3 Opening and map](#step-3--opening-and-map) · [4 The controls](#step-4--the-controls) · [5 The way back](#step-5--the-way-back)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My14.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` to “14 · Shell” and in `HudDraw` to “Day 14 / 30 : Shell”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The shell

150 rings, each a little bigger and turned a bit further.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The shell"></td>
<td width="50%" valign="top"><img src="images/manual/14a.jpg" width="100%" alt="Shell after this step"></td>
</tr></table>

**Parts:** 1 × `Clock` · 1 × `ShellForm` · 1 × `ShellInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- Add `Ink.vl` as a dependency, `Clock` is in there. `Clock.Seed` → `ShellInkDraw.Seed`: this makes the ink tremble
- `ShellForm`: `Morph` 0, 0 · `Yaw Speed` 0.05 · `Pitch` 0 · `Clock.Dt` → `Dt`
- `ShellForm.Rings` and `Tones` → `ShellInkDraw`

**Check:** A garden snail turns slowly.

> **Magnifying glass: Raup's four numbers**
>
> <img src="images/manual/zoom2.svg" width="480" alt="Raup&#x27;s four numbers">
>
> In 1966 David Raup showed that almost any shell can be described with four numbers. Every ring uses the same four.

## Step 3 · Opening and map

A second drawing node shows where you are.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: Opening and map"></td>
<td width="50%" valign="top"><img src="images/manual/14b.jpg" width="100%" alt="Shell after this step"></td>
</tr></table>

**Parts:** 1 × `ShellMap` · new link: Lip  

**Connect:**

- `ShellForm.Lip` → `ShellInkDraw`
- `ShellForm.Species` and `Values` → `ShellMap`, `Morph` 0, 0, `Clock.Seed` → `Seed`
- `ShellMap.Layer` → next input of the `Group`

**Check:** The opening has a thick edge. The map with nine species is at the bottom right.

> **Magnifying glass: Between the species**
>
> <img src="images/manual/zoom3.svg" width="480" alt="Between the species">
>
> The place on the map does the mixing. The closer a species is, the more its four numbers count.

## Step 4 · The controls

The stick walks over the map.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/14c.jpg" width="100%" alt="Shell after this step"></td>
</tr></table>

**Parts:** 1 × `ShellControl`  

**Connect:**

- `Mouse.Position In World` → `Mouse`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs, `Clock.Dt` → `Dt`
- `Morph` → `ShellForm` and `ShellMap`
- `Yaw Speed` and `Pitch` → `ShellForm`
- `Hud` → `HudDraw.Hud`

**Check:** The left stick picks the species, the right one turns and tilts. A rolls the dice for a species that never existed. B goes to the garden snail.

## Step 5 · The way back

Rolling the dice gives a kick.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/14c.jpg" width="100%" alt="Shell after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble`  

**Connect:**

- `ShellControl.Rumble` → write Slot `Rumble`
- Read Slot `Rumble` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Press A.

## Done

Compare with the finished patch: open [`Play14.vl`](Play14.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 13 · Dune](../13_DUNE/Manual.md) · [The page of this day](README.md) · [Day 15 · Pearl →](../15_PEARL/Manual.md)
