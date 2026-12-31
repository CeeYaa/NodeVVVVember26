# Day 28 · X-ray: how to build it

**The clockwork of day 05, seen by X-ray.**

6 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![X-ray, finished](images/manual/28c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`28_XRAY.vl`](28_XRAY.vl). Here you put them together piece by piece.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `28_XRAY/28_XRAY.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The case](#step-2--the-case) · [3 The gears](#step-3--the-gears) · [4 The hatching](#step-4--the-hatching) · [5 The controls](#step-5--the-controls) · [6 The way back](#step-6--the-way-back)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My28.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` to “28 · X-ray” and in `HudDraw` to “Day 28 / 30 : X-ray”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The case

From outside you only see the closed watch.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The case"></td>
<td width="50%" valign="top"><img src="images/manual/28a.jpg" width="100%" alt="X-ray after this step"></td>
</tr></table>

**Parts:** 1 × `Clock` · 1 × `Movement` · 1 × `WatchCase` · 1 × `XrayInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- Add `Ink.vl` as a dependency, `Clock` is in there. `Clock.Seed` → `XrayInkDraw.Seed`: this makes the ink tremble
- `Movement`: `Speed` 1, `Seed` 28, `Clock.Dt` → `Dt`
- `Movement.Zoom` and `Focus` → `WatchCase`
- `WatchCase.Lines` → `XrayInkDraw.Case`

**Check:** A pocket watch with a chain. Scale and bar are there already, nothing is behind them yet.

## Step 3 · The gears

What lies in the bar becomes visible.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The gears"></td>
<td width="50%" valign="top"><img src="images/manual/28b.jpg" width="100%" alt="X-ray after this step"></td>
</tr></table>

**Parts:** new link: Gear Lines  

**Connect:**

- `XrayInkDraw`: `Beam` 0, `Width` 0.5
- `Movement.Gear Lines` → `XrayInkDraw`

**Check:** Gears turn only inside the bar. They are cut off at its edge.

> **Magnifying glass: Cut instead of calculate**
>
> <img src="images/manual/zoom3.svg" width="480" alt="Cut instead of calculate">
>
> The gears are always drawn whole. A clip lets only the strip inside the bar through. Skia does the work.

## Step 4 · The hatching

The more metal lies behind each other, the denser it gets.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The hatching"></td>
<td width="50%" valign="top"><img src="images/manual/28c.jpg" width="100%" alt="X-ray after this step"></td>
</tr></table>

**Parts:** new links: Plate, Outlines  

**Connect:**

- `Movement.Plate` and `Outlines` → `XrayInkDraw`

**Check:** One layer is light gray, two layers are hatched, three are cross-hatched.

## Step 5 · The controls

You move the scanner over it.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/28c.jpg" width="100%" alt="X-ray after this step"></td>
</tr></table>

**Parts:** 1 × `ScanControl`  

**Connect:**

- `Mouse.Position In World` → `Mouse`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs, `Clock.Dt` → `Dt`
- `Beam`, `Width`, `Depth`, `Status` → `XrayInkDraw`
- `Speed`, `Depth`, `View`, `Seed` → `Movement`
- `Hud` → `HudDraw.Hud`

**Check:** The mouse or the left stick moves the bar, the right stick changes its width. The trigger drives the clockwork, Y zooms in.

## Step 6 · The way back

You can feel the scanner in your hand.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/28c.jpg" width="100%" alt="X-ray after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble`  

**Connect:**

- `ScanControl.Rumble` → write Slot `Rumble`
- Read Slot `Rumble` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Press Y.

## Done

Compare with the finished patch: open [`Play28.vl`](Play28.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 27 · Ghost](../27_GHOST/Manual.md) · [The page of this day](README.md) · [Day 29 · Chromatic →](../29_CHROMATIC/Manual.md)
