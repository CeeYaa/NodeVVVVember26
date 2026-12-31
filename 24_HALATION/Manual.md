# Day 24 · Halation: how to build it

**A street at night: drawing on the left, film on the right.**

6 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Halation, finished](images/manual/24c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`24_HALATION.vl`](24_HALATION.vl). Here you put them together piece by piece.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `24_HALATION/24_HALATION.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The street](#step-2--the-street) · [3 Light and film frame](#step-3--light-and-film-frame) · [4 The grain](#step-4--the-grain) · [5 The controls](#step-5--the-controls) · [6 The way back](#step-6--the-way-back)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My24.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` to “24 · Halation” and in `HudDraw` to “Day 24 / 30 : Halation”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The street

Eight houses made of gray areas and lines.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The street"></td>
<td width="50%" valign="top"><img src="images/manual/24a.jpg" width="100%" alt="Halation after this step"></td>
</tr></table>

**Parts:** 1 × `Clock` · 1 × `Street` · 1 × `HalationInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- Add `Ink.vl` as a dependency, `Clock` is in there. `Clock.Seed` → `HalationInkDraw.Seed`: this makes the ink tremble
- `Street.Seed` = 24
- `Street.Fills` and `Lines` → `HalationInkDraw`

**Check:** A row of houses with street lamps. Nothing moves.

## Step 3 · Light and film frame

Lights move, the film only covers the right side.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: Light and film frame"></td>
<td width="50%" valign="top"><img src="images/manual/24b.jpg" width="100%" alt="Halation after this step"></td>
</tr></table>

**Parts:** 1 × `Lights` · 1 × `Film`  

**Connect:**

- Remove the link `Street.Lines` → `HalationInkDraw`
- `Street.Lines` and `Lit`, `Lights.Centres`, `Radii`, `Bright`, `Car` → `Film`
- `Clock.Time` and `Dt` → `Lights`, `Clock.Time` → `Film`
- `Film`: `Split` 0.15, `Strength` 1, `Seed` 24
- `Film.Shaken` → `HalationInkDraw.Lines`, `Spots`, `Halo Radii`, `Gate`, `Split Line` → same-named inputs, plus `Lights.Radii`

**Check:** Right of the line, moon, lamps and car have a gray halo. Not on the left.

> **Magnifying glass: Why only on the right?**
>
> <img src="images/manual/zoom3.svg" width="480" alt="Why only on the right?">
>
> Halation is the halo that bright light leaves in film. The node asks for every light: is it right of the line? Only then does it get a halo.

## Step 4 · The grain

Now it is film.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The grain"></td>
<td width="50%" valign="top"><img src="images/manual/24c.jpg" width="100%" alt="Halation after this step"></td>
</tr></table>

**Parts:** new links: Grain, Bleeds  

**Connect:**

- `Film.Grain`, `Grain Size`, `Bleeds` and `Status` → `HalationInkDraw`

**Check:** Small dots dance on the right, bright windows get a gray glow.

## Step 5 · The controls

You push the line.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/24c.jpg" width="100%" alt="Halation after this step"></td>
</tr></table>

**Parts:** 1 × `FilmControl`  

**Connect:**

- `Mouse.Position In World` → `Mouse`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs, `Clock.Dt` → `Dt`
- `Split`, `Stock`, `Strength` → `Film`
- `Seed` → `Street` and `Film`, `Car` → `Lights.Car Start`
- `Hud` → `HudDraw.Hud`

**Check:** The mouse or the left stick pushes the line, Y changes the film, the trigger changes the strength, A sends off a car.

## Step 6 · The way back

You feel the car drive off.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/24c.jpg" width="100%" alt="Halation after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble`  

**Connect:**

- `FilmControl.Rumble` → write Slot `Rumble`
- Read Slot `Rumble` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Press A.

## Done

Compare with the finished patch: open [`Play24.vl`](Play24.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 23 · Analogue](../23_ANALOGUE/Manual.md) · [The page of this day](README.md) · [Day 25 · Neon →](../25_NEON/Manual.md)
