# Day 16 · Wave: how to build it

**Stones fall into a pond. Rings run through each other.**

6 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Wave, finished](images/manual/16b.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`16_WAVE.vl`](16_WAVE.vl). Here you put them together piece by piece. The shaders of this day are in `shaders/`.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `16_WAVE/16_WAVE.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The still pond](#step-2--the-still-pond) · [3 The waves](#step-3--the-waves) · [4 The stones](#step-4--the-stones) · [5 The controls](#step-5--the-controls) · [6 The way back](#step-6--the-way-back)

## Step 1 · The start template

This day calculates on the graphics card. Only the gamepad and the title stay from the template.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My16.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` to “16 · Wave” and in `HudDraw` to “Day 16 / 30 : Wave”
- Add the packages `VL.Stride` and `VL.Stride.Runtime`, plus the files `Ink.vl` and `Shade.vl`

**Check:** The square is there. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The still pond

Everything is wired, but no stone falls yet.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The still pond"></td>
<td width="50%" valign="top"><img src="images/manual/16a.jpg" width="100%" alt="Wave after this step"></td>
</tr></table>

**Parts:** 1 × `Clock` · 1 × `Rhythm` · 1 × `StoneBox` · 1 × `Pond` · 1 × `PondInk` · 1 × `TextureWindow`  
**Take out:** `Mouse` · `OR` · `Switch` · `StartInkDraw` · `Group` · `Renderer`  

**Connect:**

- `Rhythm`: `On` off, `Tempo` 112, `Clock.Dt` → `Dt`
- `Rhythm.Hit`, `Place`, `Size` → `StoneBox.Beat`, `Beat Place`, `Beat Size`, `Clock.Dt` → `Dt`
- `StoneBox.Stones` → `Pond`
- `Pond.State` → `PondInk.Input`. `Pond` 16 on `StoneBox`, `Pond` and `PondInk`
- `PondInk`: `Output Size` 1280, 800 and `Output Format` R8G8B8A8_UNorm, `Clock.Time` → `Time`
- `PondInk` → `TextureWindow.Input`

**Check:** A shore of thick ink, the water is smooth.

## Step 3 · The waves

A rhythm throws stones, the water does the rest.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The waves"></td>
<td width="50%" valign="top"><img src="images/manual/16b.jpg" width="100%" alt="Wave after this step"></td>
</tr></table>

**Parts:** new value at `Rhythm`  

**Connect:**

- `Rhythm.On` on

**Check:** Rings start, meet, cancel each other out and add up.

> **Magnifying glass: Water is simple**
>
> <img src="images/manual/zoom3.svg" width="480" alt="Water is simple">
>
> Every point looks at its four neighbours. If they are higher, it is pulled up and swings past the goal. A wave needs nothing more.

## Step 4 · The stones

You should see where the rings come from.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The stones"></td>
<td width="50%" valign="top"><img src="images/manual/16d.jpg" width="100%" alt="Wave after this step"></td>
</tr></table>

**Parts:** 1 × `StoneInkDraw` · 1 × `Group` · 1 × `InkOver`  

**Connect:**

- `StoneBox.Stones` → `StoneInkDraw`
- `StoneInkDraw.Aim` = 0, 0.03, `Rhythm.Words` → `Words`
- `Clock.Seed` → `StoneInkDraw.Seed`
- `StoneInkDraw.Layer` and `HudDraw.Layer` → `Group`
- `PondInk` → `InkOver.Picture`, `Group` → `InkOver.Drawing`
- `InkOver` → `TextureWindow.Input`

**Check:** Black dots fall into the water, the thin circle shows the target.

## Step 5 · The controls

Now you throw.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/16c.jpg" width="100%" alt="Wave after this step"></td>
</tr></table>

**Parts:** 1 × `WindowMouse` · 1 × `WaveControl` · 1 × `Slot Source`  

**Connect:**

- `TextureWindow.Input Source` → Slot `Source`, Slot → `WindowMouse.Source`. This is how the mouse gets here.
- `WindowMouse.Position In World` → `Mouse`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs, `Clock.Dt` → `Dt`
- `Throw`, `Place`, `Size` → `StoneBox`
- `Rhythm` → `Rhythm.On`, `Tempo` → `Rhythm`
- `Pond` → `StoneBox`, `Pond` and `PondInk`, `Aim` → `StoneInkDraw`
- `Hud` → `HudDraw.Hud`

**Check:** A click or A throws a stone, the trigger makes it rain, Y starts the rhythm, X takes a new pond.

## Step 6 · The way back

You feel the impact when the stone hits the water.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/16c.jpg" width="100%" alt="Wave after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble`  

**Connect:**

- `WaveControl.Rumble` → write Slot `Rumble`
- Read Slot `Rumble` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Press A and wait a moment.

## Done

Compare with the finished patch: open [`Play16.vl`](Play16.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 15 · Pearl](../15_PEARL/Manual.md) · [The page of this day](README.md) · [Day 17 · Caustics →](../17_CAUSTICS/Manual.md)
