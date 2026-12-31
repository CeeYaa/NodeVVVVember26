# Day 10 · Geode: how to build it

**A gray stone. Pressure opens it.**

6 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Geode, finished](images/manual/10c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`10_GEODE.vl`](10_GEODE.vl). Here you put them together piece by piece.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `10_GEODE/10_GEODE.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The stone](#step-2--the-stone) · [3 The crack](#step-3--the-crack) · [4 Bands and crystals](#step-4--bands-and-crystals) · [5 The controls](#step-5--the-controls) · [6 The way back](#step-6--the-way-back)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My10.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` and `HudDraw` to “10 · Geode”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The stone

An uneven gray shape, nothing more.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The stone"></td>
<td width="50%" valign="top"><img src="images/manual/10a.jpg" width="100%" alt="Geode after this step"></td>
</tr></table>

**Parts:** 1 × `Geode` · 1 × `GeodeInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- `Geode`: `Crack` 0, a fixed `Seed`
- `Geode.Stone Shapes` → `GeodeInkDraw`

**Check:** A gray stone. Another `Seed` gives another shape.

## Step 3 · The crack

One single value opens it.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The crack"></td>
<td width="50%" valign="top"><img src="images/manual/10b.jpg" width="100%" alt="Geode after this step"></td>
</tr></table>

**Parts:** new link: Cavity  

**Connect:**

- `Geode.Cavity Shapes` → `GeodeInkDraw`
- Set `Geode.Crack` to 1

**Check:** Two halves with a bright cave. Drag `Crack`: the stone opens and closes.

> **Magnifying glass: One stone becomes two**
>
> <img src="images/manual/zoom3.svg" width="480" alt="One stone becomes two">
>
> The stone is calculated only once. A loop runs for left and right: cut at the middle, then push to the side. `Crack` says how far.

## Step 4 · Bands and crystals

The inside is worth the pressure.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: Bands and crystals"></td>
<td width="50%" valign="top"><img src="images/manual/10c.jpg" width="100%" alt="Geode after this step"></td>
</tr></table>

**Parts:** new links: Ring, Cut, Crystal  

**Connect:**

- `Ring Lines` and `Cut Lines` → `GeodeInkDraw`
- `Crystal Starts` and `Crystal Ends` → `GeodeInkDraw`
- `Band Count` 14, `Crystal Count` 70

**Check:** Agate bands run around the cave, crystals point inwards.

> **Magnifying glass: One band**
>
> <img src="images/manual/zoom4.svg" width="480" alt="One band">
>
> 128 points in a circle, each at a slightly different distance from the centre. 14 of these bands inside each other make the agate.

## Step 5 · The controls

Now you squeeze.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/10a.jpg" width="100%" alt="Geode after this step"><br><sub>not pressed</sub><br><img src="images/manual/10c.jpg" width="100%" alt="Geode after this step"><br><sub>pressed</sub></td>
</tr></table>

**Parts:** 1 × `StoneControl`  

**Connect:**

- `Mouse.Left Pressed` → `Mouse Down`
- `PadInput`: Right Trigger, Right Shoulder, Left Stick, A, X, Menu → same-named inputs
- `Crack`, `Seed`, `Spin` → `Geode`
- `Hud` → `HudDraw.Hud`

**Check:** Hold the trigger to crack the stone, let go to close it. A gets a new one.

## Step 6 · The way back

The stone grinds in the gamepad.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/10a.jpg" width="100%" alt="Geode after this step"></td>
</tr></table>

**Parts:** 1 × `FrameDelay`  

**Connect:**

- `StoneControl.Rumble` → `FrameDelay.Value`
- `FrameDelay.Value` → `PadInput.Rumble`. The value goes back in the next frame, so there is no loop.

**Check:** Pull the trigger slowly.

## Done

Compare with the finished patch: open [`Play10.vl`](Play10.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 09 · Winged](../09_WINGED/Manual.md) · [The page of this day](README.md) · [Day 11 · Cavernous →](../11_CAVERNOUS/Manual.md)
