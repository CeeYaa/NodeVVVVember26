# Day 23 · Analogue: how to build it

**Music to look at: two waves draw a figure.**

6 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Analogue, finished](images/manual/23c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`23_ANALOGUE.vl`](23_ANALOGUE.vl). Here you put them together piece by piece.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `23_ANALOGUE/23_ANALOGUE.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The glowing dot](#step-2--the-glowing-dot) · [3 The afterglow](#step-3--the-afterglow) · [4 The beat](#step-4--the-beat) · [5 The controls](#step-5--the-controls) · [6 The way back](#step-6--the-way-back)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My23.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` to “23 · Analogue” and in `HudDraw` to “Day 23 / 30 : Analogue”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The glowing dot

A round screen and a dot that runs very fast.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The glowing dot"></td>
<td width="50%" valign="top"><img src="images/manual/23a.jpg" width="100%" alt="Analogue after this step"></td>
</tr></table>

**Parts:** 1 × `Clock` · 1 × `Beam` · 1 × `AnalogueInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- Add `Ink.vl` as a dependency, `Clock` is in there. `Clock.Seed` → `AnalogueInkDraw.Seed`: this makes the ink tremble
- `Beam`: `Freq X` 3, `Freq Y` 2, `Drift` 0.12, `Seed` 23, plus `Clock.Dt` → `Dt`
- `Beam.New`, `Head` and `Active` → `AnalogueInkDraw`

**Check:** A dot with a short, thick tail races over the grid.

> **Magnifying glass: Two waves, one dot**
>
> <img src="images/manual/zoom2.svg" width="480" alt="Two waves, one dot">
>
> One wave pushes right and left, the other up and down. When x swings three times while y swings twice, you get the figure 3 : 2.

## Step 3 · The afterglow

Old points get thinner. That way you see the whole figure.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The afterglow"></td>
<td width="50%" valign="top"><img src="images/manual/23b.jpg" width="100%" alt="Analogue after this step"></td>
</tr></table>

**Parts:** new links: Mid, Old  

**Connect:**

- `Beam.Mid` and `Old` → `AnalogueInkDraw`

**Check:** Behind the dot stands a loop in three line widths. It turns slowly.

## Step 4 · The beat

Eight ratios, played one after the other.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The beat"></td>
<td width="50%" valign="top"><img src="images/manual/23c.jpg" width="100%" alt="Analogue after this step"></td>
</tr></table>

**Parts:** new link: Status  

**Connect:**

- `Beam.Status` → `AnalogueInkDraw`
- `Beam.Running` on

**Check:** A new figure every 3.5 seconds. The black dot on the right moves along.

## Step 5 · The controls

You turn the knobs of the device.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/23c.jpg" width="100%" alt="Analogue after this step"></td>
</tr></table>

**Parts:** 1 × `ScopeControl`  

**Connect:**

- `Mouse.Position In World` → `Mouse`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs, `Clock.Dt` → `Dt`
- `Freq X`, `Freq Y`, `Drift`, `Shape`, `Running`, `Seed` → `Beam`
- `Hud` → `HudDraw.Hud`

**Check:** The left stick, or the mouse on the screen, picks the ratio. The trigger turns the waves into zigzags, A starts the beat.

## Step 6 · The way back

Every whole number clicks in the gamepad.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/23c.jpg" width="100%" alt="Analogue after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble`  

**Connect:**

- `ScopeControl.Rumble` → write Slot `Rumble`
- Read Slot `Rumble` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Push the left stick slowly to the side.

## Done

Compare with the finished patch: open [`Play23.vl`](Play23.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 22 · Lens](../22_LENS/Manual.md) · [The page of this day](README.md) · [Day 24 · Halation →](../24_HALATION/Manual.md)
