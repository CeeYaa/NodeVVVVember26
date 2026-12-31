# Day 19 · Shimmer: how to build it

**1144 flip sequins. Each remembers just one number.**

6 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Shimmer, finished](images/manual/19c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`19_SHIMMER.vl`](19_SHIMMER.vl). Here you put them together piece by piece.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `19_SHIMMER/19_SHIMMER.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The wall](#step-2--the-wall) · [3 The pattern](#step-3--the-pattern) · [4 The shine](#step-4--the-shine) · [5 The controls](#step-5--the-controls) · [6 The way back](#step-6--the-way-back)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My19.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` to “19 · Shimmer” and in `HudDraw` to “Day 19 / 30 : Shimmer”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The wall

A grid of white circles.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The wall"></td>
<td width="50%" valign="top"><img src="images/manual/19a.jpg" width="100%" alt="Shimmer after this step"></td>
</tr></table>

**Parts:** 1 × `Clock` · 1 × `SequinWall` · 1 × `ShimmerInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- Add `Ink.vl` as a dependency, `Clock` is in there. `Clock.Seed` → `ShimmerInkDraw.Seed`: this makes the ink tremble
- `SequinWall`: `Pattern` 0, `Tilt` 0, 0
- `Clock.Dt` → `SequinWall.Dt`
- `SequinWall.White` → `ShimmerInkDraw`
- Set `Brush` at both nodes to 9, 9: the brush waits outside

**Check:** White circles with a few gaps. The shine will sit in the gaps later.

## Step 3 · The pattern

A new pattern runs over the wall as a wave.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The pattern"></td>
<td width="50%" valign="top"><img src="images/manual/19b.jpg" width="100%" alt="Shimmer after this step"></td>
</tr></table>

**Parts:** new links: Black, Flips  

**Connect:**

- `SequinWall.Black`, `Flips White` and `Flips Black` → `ShimmerInkDraw`
- Set `SequinWall.Pattern` to 1

**Check:** From the middle outwards sequins flip to black. A wave shape remains.

> **Magnifying glass: 0 is white, 1 is black**
>
> <img src="images/manual/zoom3.svg" width="480" alt="0 is white, 1 is black">
>
> Every sequin has a wish and a turn. The turn runs after the wish. While it is in between, the sequin is drawn as a narrow ellipse.

## Step 4 · The shine

When the tilt fits the light, it flashes.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The shine"></td>
<td width="50%" valign="top"><img src="images/manual/19c.jpg" width="100%" alt="Shimmer after this step"></td>
</tr></table>

**Parts:** new links: Glint, Sparkle  

**Connect:**

- `SequinWall.Glint`, `Sparkle` and `Status` → `ShimmerInkDraw`

**Check:** The gaps are filled, with small sparks inside. Change `Tilt`: the shine wanders.

## Step 5 · The controls

One hand wipes, the other holds the lamp.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/19c.jpg" width="100%" alt="Shimmer after this step"></td>
</tr></table>

**Parts:** 1 × `ShimmerControl`  

**Connect:**

- `Mouse.Position In World` → `Mouse`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs, `Clock.Dt` → `Dt`
- `Clock.Time` → `Time`
- `Tilt`, `Sweep`, `Pattern` → `SequinWall`
- `Brush` → `SequinWall` and `ShimmerInkDraw`
- `Hud` → `HudDraw.Hud`

**Check:** Drag the mouse, or hold A and move the left stick: down makes it black, up makes it white. X changes the pattern, Y clears the wall.

## Step 6 · The way back

You feel the wiping in your hand.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/19c.jpg" width="100%" alt="Shimmer after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble`  

**Connect:**

- `ShimmerControl.Rumble` → write Slot `Rumble`
- Read Slot `Rumble` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Hold A and wipe.

## Done

Compare with the finished patch: open [`Play19.vl`](Play19.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 18 · Prism](../18_PRISM/Manual.md) · [The page of this day](README.md) · [Day 20 · Smoke →](../20_SMOKE/Manual.md)
