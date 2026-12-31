# Day 27 · Ghost: how to build it

**A ghost hides in the cabinet. You have the lantern.**

5 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Ghost, finished](images/manual/27b.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`27_GHOST.vl`](27_GHOST.vl). Here you put them together piece by piece. This day has no way back: its rumble is fixed at zero.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `27_GHOST/27_GHOST.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The hall](#step-2--the-hall) · [3 The ghost](#step-3--the-ghost) · [4 Light and hiding place](#step-4--light-and-hiding-place) · [5 The controls](#step-5--the-controls)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My27.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` to “27 · Ghost” and in `HudDraw` to “Day 27 / 30 : Ghost”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The hall

Six showcases of earlier days and a cone of light.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The hall"></td>
<td width="50%" valign="top"><img src="images/manual/27a.jpg" width="100%" alt="Ghost after this step"></td>
</tr></table>

**Parts:** 1 × `Clock` · 1 × `Cabinet` · 1 × `GhostInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- Add `Ink.vl` as a dependency, `Clock` is in there. `Clock.Seed` → `GhostInkDraw.Seed`: this makes the ink tremble
- `Cabinet`: `Apex` 0, 0.65 · `Aim` 0, -1
- All outputs of `Cabinet` → same-named inputs of `GhostInkDraw`

**Check:** A gray hall. The lantern leaves a white cone open.

## Step 3 · The ghost

One node decides what it does. The other draws the sheet.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The ghost"></td>
<td width="50%" valign="top"><img src="images/manual/27b.jpg" width="100%" alt="Ghost after this step"></td>
</tr></table>

**Parts:** 1 × `Haunting` · 1 × `Sheet`  

**Connect:**

- `Haunting`: `Apex`, `Aim` as at `Cabinet`, `Seed` 27, plus `Clock.Time` and `Dt`
- `Haunting.Place`, `Base`, `Startled`, `Behind` → `Sheet`
- `Sheet.Lit` on for testing: you see it everywhere. `Clock.Time` → `Sheet.Time`
- `Sheet.Body`, `Faint`, `Eyes`, `Eye Radius` and `Haunting.Behind` → `GhostInkDraw`

**Check:** A sheet with two eyes floats through the hall.

> **Magnifying glass: Five states**
>
> <img src="images/manual/zoom3.svg" width="480" alt="Five states">
>
> The ghost is always in exactly one state. Every state knows the next one. If the light hits it for longer than 0.18 seconds, it gets a fright and dashes to the next showcase.

## Step 4 · Light and hiding place

Now it counts: without light it is almost invisible.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: Light and hiding place"></td>
<td width="50%" valign="top"><img src="images/manual/27c.jpg" width="100%" alt="Ghost after this step"></td>
</tr></table>

**Parts:** new links: Lit, Status  

**Connect:**

- `Haunting.Lit` → `Sheet.Lit`
- `Haunting.Status` → `GhostInkDraw`

**Check:** Only a few strokes remain in the dark. It peeks out from behind a showcase.

## Step 5 · The controls

Look for it.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/27c.jpg" width="100%" alt="Ghost after this step"></td>
</tr></table>

**Parts:** 1 × `LanternControl`  

**Connect:**

- `Mouse.Position In World` → `Mouse`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs, `Clock.Dt` → `Dt`
- `Clock.Time` → `Time`
- `Apex`, `Aim`, `Wide` → `Haunting` and `Cabinet`
- `Aim` → `Sheet`, `Seed` → `Haunting` and `Sheet`
- `Hud` → `HudDraw.Hud`

**Check:** The mouse shows where the lantern shines. Press to widen the cone. Your finds are counted at the top.

## Done

Compare with the finished patch: open [`Play27.vl`](Play27.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 26 · Bioluminescent](../26_BIOLUMINESCENT/Manual.md) · [The page of this day](README.md) · [Day 28 · X-ray →](../28_XRAY/Manual.md)
