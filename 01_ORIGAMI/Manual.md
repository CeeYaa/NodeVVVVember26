# Day 01 · Origami: how to build it

**Paper folds itself.**

8 steps, like a brick set: picture first, then the style, then the input, then the logic. You see something after every step.

![Origami, folded](images/manual/folded.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- Make a new, empty patch and save it in `00_Common`, for example as `My01.vl`. There it finds its neighbours.
- You only build steps 1 to 4 once. All other days start with the finished template [`00_Common/00_START.vl`](../00_Common/Manual.md). You can do that here too and begin with step 5.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 A square](#step-1--a-square) · [2 The style](#step-2--the-style) · [3 The mouse](#step-3--the-mouse) · [4 The gamepad](#step-4--the-gamepad) · [5 The sheet](#step-5--the-sheet) · [6 The folding](#step-6--the-folding) · [7 The pilot](#step-7--the-pilot) · [8 The way back](#step-8--the-way-back)

## Step 1 · A square

See something at once: a shape, a group, a window.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: A square"></td>
<td width="50%" valign="top"><img src="images/manual/square.jpg" width="100%" alt="Origami after this step"></td>
</tr></table>

**Parts:** 1 × `Renderer` · 1 × `Group` · 1 × `Rectangle` · 1 × `Fill`  

**Connect:**

- `Fill.Output` → `Rectangle.Paint`. Colour 0.87 gray, size 1, 1
- `Rectangle` → `Group` → `Renderer.Input`
- At the Renderer: `Color` white, `Space` Normalized

**Check:** A gray square in the middle. Drag `Size` and it changes at once.

## Step 2 · The style

Square out, style in. From now on everything looks like the series.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The style"></td>
<td width="50%" valign="top"><img src="images/manual/style.jpg" width="100%" alt="Origami after this step"></td>
</tr></table>

**Parts:** 1 × `StartInkDraw` · 1 × `HudDraw`  
**Take out:** `Rectangle` · `Fill`  

**Connect:**

- Add `00_Common/Common.vl` as a dependency. The pen `InkPen` and the title `HudDraw` are in there. `StartInkDraw` is in `00_Common/00_START.vl`: copy it from there
- `StartInkDraw.Layer` → `Group.Input`
- `HudDraw.Layer` → `Group.Input 2`. What hangs further to the right lies further in front.

**Check:** The edge trembles, a shadow lies under the paper, the title is at the top left.

> **Magnifying glass: How StartInkDraw is built**
>
> <img src="images/manual/zoom2.svg" width="480" alt="How StartInkDraw is built">
>
> The same square three times: shadow, paper, edge. Only the colour differs, and the shadow sits 0.04 to the side. You build this **once**. After that you just take it along.

## Step 3 · The mouse

Now you take part: pressing makes the square smaller.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The mouse"></td>
<td width="50%" valign="top"><img src="images/manual/style.jpg" width="100%" alt="Origami after this step"><br><sub>not pressed</sub></td>
</tr></table>

**Parts:** 1 × `Mouse` · 1 × `Switch`  

**Connect:**

- `Mouse.Context` → `Group.Input`, furthest left. Without this link the mouse hears nothing from the window.
- `Mouse.Left Pressed` → `Switch.Condition`
- `Switch`: not pressed 1, 1 and pressed 0.6, 0.6
- `Switch` → `StartInkDraw.Size`

**Check:** Press and hold in the window: small. Let go: big.

## Step 4 · The gamepad

A second way, the same effect. The rest of the patch does not notice.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The gamepad"></td>
<td width="50%" valign="top"><img src="images/manual/style.jpg" width="100%" alt="Origami after this step"><br><sub>not pressed</sub></td>
</tr></table>

**Parts:** 1 × `PadInput` · 1 × `OR`  

**Connect:**

- `Mouse.Left Pressed` → `OR.Input`
- `PadInput.A` → `OR.Input 2`
- `OR` → `Switch.Condition`

**Check:** Holding A does the same as the mouse. **This is exactly what `00_START.vl` contains, ready-made.**

## Step 5 · The sheet

The logic begins. One number becomes points, and you see them in the square right away.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The sheet"></td>
<td width="50%" valign="top"><img src="images/manual/points.jpg" width="100%" alt="Origami after this step"></td>
</tr></table>

**Parts:** 1 × `Sheet` · 1 × `Points`  

**Connect:**

- `Sheet` and later `Fold`, `OrigamiInkDraw` and `OrigamiPilot` are ready-made in `01_ORIGAMI.vl`. Press `Ctrl+Shift+E` (Add Existing Dependency) and choose that file. The magnifying glass shows what is inside.
- `Sheet`: Seed 7, Point Count 40
- `Sheet.Vertices` → `Points.Points`, size 0.03
- `Points` → `Group`, to the right of the square, so that it lies in front

**Check:** Points in the square. Set the seed to 8: other points. The sheet is exactly 1 × 1, that is why it fits.

> **Magnifying glass: From point to triangle**
>
> <img src="images/manual/zoom5.svg" width="480" alt="From point to triangle">
>
> Border plus chance. `ScatterPoints` keeps only points with some distance. `VL.Triangle` joins them into triangles. Which three points belong together is written in `Indices`.

## Step 6 · The folding

The same button that made the square smaller now folds the paper.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step6.svg" width="100%" alt="Node plan of step 6: The folding"></td>
<td width="50%" valign="top"><img src="images/manual/net.jpg" width="100%" alt="Origami after this step"><br><sub>not pressed</sub><br><img src="images/manual/folded.jpg" width="100%" alt="Origami after this step"><br><sub>pressed</sub></td>
</tr></table>

**Parts:** 1 × `Fold` · 1 × `OrigamiInkDraw`  
**Take out:** `Switch` · `StartInkDraw` · `Points`  

**Connect:**

- `Sheet.Vertices` and `Indices` → `Fold`
- `OR` → `Fold.Folded`, `Max Angle` 0.35 (1 = a full turn)
- `Fold.Faces` and `Yaw` → `OrigamiInkDraw`, `Ink Width` 0.005
- `OrigamiInkDraw.Layer` → `Group`, where the square was

**Check:** The sheet turns. Hold to fold it, let go to open it.

> **Magnifying glass: How it folds**
>
> <img src="images/manual/zoom6a.svg" width="480" alt="How it folds">
>
> Think of a tree. The root triangle stays where it is. Every other triangle hangs on one edge of the triangle before it. When one folds, it takes along all that hang on it. `FoldAmount` says how far. There is a picture of the tree on [the page of this day](README.md#the-idea-in-one-picture-hinges-in-a-tree).

> **Magnifying glass: How it is drawn**
>
> <img src="images/manual/zoom6b.svg" width="480" alt="How it is drawn">
>
> The style of step 2, only for many triangles: white, gray and an ink edge. What is new is sorting from back to front, so that the front covers the back.

## Step 7 · The pilot

All keys in one node. Keys become values with a meaning.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step7.svg" width="100%" alt="Node plan of step 7: The pilot"></td>
<td width="50%" valign="top"><img src="images/manual/folded.jpg" width="100%" alt="Origami after this step"></td>
</tr></table>

**Parts:** 1 × `OrigamiPilot`  
**Take out:** `OR`  

**Connect:**

- `Mouse.Left Pressed` → `Mouse Down`
- `PadInput`: Left Stick, Right Trigger, A, B, X, L3, Up, Down, Menu, Connected → same-named inputs
- `Seed`, `Point Count` → `Sheet`. `Folded`, `Fold Speed`, `Spin` → `Fold`. `Pitch` → `OrigamiInkDraw`
- `Hud` → `HudDraw.Hud`

**Check:** X rolls the dice for a new sheet, D-pad up gives 8 points more. Both are written in the text at the bottom.

> **Magnifying glass: Two patterns are enough**
>
> <img src="images/manual/zoom7.svg" width="480" alt="Two patterns are enough">
>
> On the left your `OR` from step 4, now with three ways in. On the right a value with a memory: read, change, remember. Point count, tilt and spin work the same way.

## Step 8 · The way back

At the end the gamepad answers: it vibrates while folding.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step8.svg" width="100%" alt="Node plan of step 8: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/folded.jpg" width="100%" alt="Origami after this step"></td>
</tr></table>

**Parts:** 1 × `FrameDelay`  

**Connect:**

- `OrigamiPilot.Rumble` → `FrameDelay.Value`
- `FrameDelay.Value` → `PadInput.Rumble`. The value goes back in the next frame, so there is no loop.

**Check:** Pull the right trigger: the harder, the faster it folds and the stronger it vibrates.

## Done

Compare with the finished patch: open [`Play01.vl`](Play01.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. The small text in them is still in German.*

[The page of this day](README.md) · [Day 02 · Furniture →](../02_FURNITURE/Manual.md)
