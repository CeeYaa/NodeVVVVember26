# Day 08 · Mycelium: how to build it

**A slime mould rebuilds the Berlin S-Bahn network.**

5 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Mycelium, finished](images/manual/08c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`08_MYCELIUM.vl`](08_MYCELIUM.vl). Here you put them together piece by piece. This day has no way back: its rumble is not connected.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `08_MYCELIUM/08_MYCELIUM.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The stations](#step-2--the-stations) · [3 The colony](#step-3--the-colony) · [4 The network](#step-4--the-network) · [5 The controls](#step-5--the-controls)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My08.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` and `HudDraw` to “08 · Mycelium”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The stations

Berlin as dots: every station will be food later.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The stations"></td>
<td width="50%" valign="top"><img src="images/manual/08a.jpg" width="100%" alt="Mycelium after this step"></td>
</tr></table>

**Parts:** 1 × `BerlinStations` · 1 × `MyceliumInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- `BerlinStations.Positions` → `MyceliumInkDraw.Core Centers`
- `BerlinStations.Names` and `Label Positions` → `MyceliumInkDraw`
- `MyceliumInkDraw.Show Labels` on

**Check:** Black dots with names lie as they do on the map.

## Step 3 · The colony

Thousands of agents look for food and leave trails.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The colony"></td>
<td width="50%" valign="top"><img src="images/manual/08b.jpg" width="100%" alt="Mycelium after this step"></td>
</tr></table>

**Parts:** 1 × `FoodList` · 1 × `Colony` · 1 × `SlimeRings` · 1 × `SlimeNet`  

**Connect:**

- `BerlinStations.Positions` → `FoodList.Station Positions`
- `FoodList.Food Points` → `Colony` and `SlimeRings`
- `Colony.Field` and `Size` → `SlimeNet` and `SlimeRings`, plus `Food Cells` → `SlimeRings`
- `Net Points`, `Net Dot Size`, `Ring Centers`, `Ring Radii` → `MyceliumInkDraw`
- `SlimeRings.Core Centers` replaces the link from `BerlinStations.Positions`
- `Colony.Speed` = 1

**Check:** Rings and gray patches grow around the stations and find each other after a few seconds.

> **Magnifying glass: What an agent does**
>
> <img src="images/manual/zoom3.svg" width="480" alt="What an agent does">
>
> Four simple moves, again in every frame. No agent knows the network. It appears because all follow the strongest trail and unused trails fade.

## Step 4 · The network

Dots become lines.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The network"></td>
<td width="50%" valign="top"><img src="images/manual/08c.jpg" width="100%" alt="Mycelium after this step"></td>
</tr></table>

**Parts:** new links: Ridge  

**Connect:**

- `SlimeNet.Ridge Starts` and `Ridge Ends` → `MyceliumInkDraw`

**Check:** A network of lines appears along the strongest trails.

> **Magnifying glass: From field to line**
>
> <img src="images/manual/zoom4.svg" width="480" alt="From field to line">
>
> Like a ridge on a map: a point belongs to the network if it is higher than its neighbours on the left and right. Ridge points next to each other get a line.

## Step 5 · The controls

You place food, the mould answers.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/08c.jpg" width="100%" alt="Mycelium after this step"></td>
</tr></table>

**Parts:** 1 × `SlimeControl`  

**Connect:**

- `Mouse.Position In World` → `Mouse World`, `Left Pressed` → `Mouse Down`
- `PadInput` → same-named inputs
- `Cursor`, `Place Food`, `Clear Food` → `FoodList`
- `Decay`, `Speed`, `Reseed`, `High Quality` → `Colony`, plus `Place Food` → `Burst`
- `Cursor` and `Show Stations` → `MyceliumInkDraw`, `Hud` → `HudDraw`

**Check:** A or a click places food, B takes it away, X starts again, Y changes the tempo.

## Done

Compare with the finished patch: open [`Play08.vl`](Play08.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 07 · Tree](../07_TREE/Manual.md) · [The page of this day](README.md) · [Day 09 · Winged →](../09_WINGED/Manual.md)
