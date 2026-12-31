# Day 26 · Bioluminescent: how to build it

**1500 dots of light look for a common beat.**

5 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Bioluminescent, finished](images/manual/26c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`26_BIOLUMINESCENT.vl`](26_BIOLUMINESCENT.vl). Here you put them together piece by piece.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `26_BIOLUMINESCENT/26_BIOLUMINESCENT.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The sea](#step-2--the-sea) · [3 Swimmer and sea floor](#step-3--swimmer-and-sea-floor) · [4 The controls](#step-4--the-controls) · [5 The way back](#step-5--the-way-back)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My26.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` to “26 · Bioluminescent” and in `HudDraw` to “Day 26 / 30 : Bioluminescent”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The sea

Every dot flashes to its own beat.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The sea"></td>
<td width="50%" valign="top"><img src="images/manual/26a.jpg" width="100%" alt="Bioluminescent after this step"></td>
</tr></table>

**Parts:** 1 × `Clock` · 1 × `Sea` · 1 × `BiolumInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- Add `Ink.vl` as a dependency, `Clock` is in there. `Clock.Seed` → `BiolumInkDraw.Seed`: this makes the ink tremble
- `Sea`: `Swimmer` -0.8, 0.1 · `Coupling` 0.4 · `Seed` 26
- `Clock.Time` and `Dt` → `Sea`
- `Sea.Dark` and `Lit` → `BiolumInkDraw`

**Check:** Black dots flash. The rest of the plankton rests between them, pale.

> **Magnifying glass: How a beat is found**
>
> <img src="images/manual/zoom2.svg" width="480" alt="How a beat is found">
>
> Every dot has a clock inside. It looks at its neighbours and runs a little faster or slower until it fits. When the clock reaches zero, it flashes.

## Step 3 · Swimmer and sea floor

Two small nodes turn dots into a place.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: Swimmer and sea floor"></td>
<td width="50%" valign="top"><img src="images/manual/26b.jpg" width="100%" alt="Bioluminescent after this step"></td>
</tr></table>

**Parts:** 1 × `Diver` · 1 × `SeaFloor`  

**Connect:**

- `Diver`: `Place` -0.8, 0.1 · `Velocity` 0.3, 0 · `Clock.Dt` → `Dt`
- `SeaFloor.Seed` = 26, `Clock.Time` → `Time`
- `Diver.Lines` → `BiolumInkDraw.Diver`, `Wake` → `Wake`
- `SeaFloor.Lines` → `BiolumInkDraw.Floor`

**Check:** A fish swims on the spot at the left, seaweed sways below.

## Step 4 · The controls

You move through the glow.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/26c.jpg" width="100%" alt="Bioluminescent after this step"></td>
</tr></table>

**Parts:** 1 × `DiverControl`  

**Connect:**

- `Mouse.Position In World` → `Mouse`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs, `Clock.Dt` → `Dt`
- `Place` → `Sea.Swimmer` and `Diver.Place`
- `Velocity` → `Diver`, `Coupling` and `Pulse` → `Sea`
- `Seed` → `Sea` and `SeaFloor`, `Sea.Status` → `BiolumInkDraw`
- `Hud` → `HudDraw.Hud`

**Check:** The fish follows the mouse or the left stick. It resets every clock it touches. The trigger makes them agree faster, A gives a pulse.

## Step 5 · The way back

The pulse goes through your hand too.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/26c.jpg" width="100%" alt="Bioluminescent after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble`  

**Connect:**

- `DiverControl.Rumble` → write Slot `Rumble`
- Read Slot `Rumble` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Press A.

## Done

Compare with the finished patch: open [`Play26.vl`](Play26.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 25 · Neon](../25_NEON/Manual.md) · [The page of this day](README.md) · [Day 27 · Ghost →](../27_GHOST/Manual.md)
