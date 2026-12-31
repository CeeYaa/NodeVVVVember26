# Day 07 · Tree: how to build it

**Every leaf is a vvvv package, every branch a category.**

5 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Tree, finished](images/manual/07c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`07_TREE.vl`](07_TREE.vl). Here you put them together piece by piece. The list of packages is part of the project. This day needs no internet.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `07_TREE/07_TREE.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The trunk](#step-2--the-trunk) · [3 The leaves](#step-3--the-leaves) · [4 Bars and names](#step-4--bars-and-names) · [5 The controls](#step-5--the-controls)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My07.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` and `HudDraw` to “07 · Tree”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The trunk

This day starts with a file instead of chance.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The trunk"></td>
<td width="50%" valign="top"><img src="images/manual/07a.jpg" width="100%" alt="Tree after this step"></td>
</tr></table>

**Parts:** 1 × `PackageList` · 1 × `TreeLayout` · 1 × `TreeView` · 1 × `TreeInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- Path to `07_TREE/data/vl_packages.json` → `PackageList.File`
- `Ids`, `Categories`, `Downloads` → `TreeLayout`
- All outputs of `TreeLayout` → `TreeView`
- `Trunk Line` and `Branch Lines` → `TreeInkDraw`

**Check:** A trunk with one branch per category. Set `TreeView.Zoom` to 1.

> **Magnifying glass: Three nodes, three jobs**
>
> <img src="images/manual/zoom2.svg" width="480" alt="Three nodes, three jobs">
>
> Read, sort, cut out. `TreeLayout` calculates the whole tree. `TreeView` only moves it into the picture. That keeps zooming cheap.

## Step 3 · The leaves

One dot per package. Many downloads, big dot.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: The leaves"></td>
<td width="50%" valign="top"><img src="images/manual/07b.jpg" width="100%" alt="Tree after this step"></td>
</tr></table>

**Parts:** new links: Leaves  

**Connect:**

- `Leaves Black`, `Leaves Gray`, `Leaves Used` → `TreeInkDraw`
- `TreeView.Used Table`: text with one line per package, for example VL.Skia=1. The number is the day from which it is used.
- `TreeView.Days` = 3

**Check:** Dots along the branches. Packages in use have a gray halo.

## Step 4 · Bars and names

The same data, shown a second way.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: Bars and names"></td>
<td width="50%" valign="top"><img src="images/manual/07c.jpg" width="100%" alt="Tree after this step"></td>
</tr></table>

**Parts:** new links: Bar, texts  

**Connect:**

- `Bar Centers Out`, `Bar Sizes Out`, `Used Bar Centers`, `Used Bar Sizes` → `TreeInkDraw`
- `Selected Name`, `Note Text`, `Counter Text` and their positions → `TreeInkDraw`

**Check:** Bars at the bottom, the counter at the top right. The leaf in the middle shows its name.

## Step 5 · The controls

The tree becomes a map.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/07c.jpg" width="100%" alt="Tree after this step"></td>
</tr></table>

**Parts:** 1 × `TreeControl`  

**Connect:**

- `PadInput`: Left Stick, Right Stick, both triggers, A, B, Y, L3, Menu → same-named inputs
- `Pan`, `Zoom`, `Days` → `TreeView`
- `Show Labels` → `TreeInkDraw`
- `Hud` → `HudDraw.Hud`

**Check:** The left stick moves, the triggers zoom, A and B count the days, Y hides the names.

## Done

Compare with the finished patch: open [`Play07.vl`](Play07.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 06 · Vault](../06_VAULT/Manual.md) · [The page of this day](README.md) · [Day 08 · Mycelium →](../08_MYCELIUM/Manual.md)
