# Day 06 · Vault: how to build it

**A safe. Three numbers open it.**

5 steps, like a brick set: copy the template, build the picture, then add the controls. You see something after every step.

![Vault, finished](images/manual/06c.jpg)

## Before you start

- Install vvvv gamma 8.1 or newer and download the **whole repository** ([how](../README.md#start-in-three-steps)).
- The big nodes of this day are ready-made in [`06_VAULT.vl`](06_VAULT.vl). Here you put them together piece by piece.
- Your own patch is a copy of the template. Bring in the nodes of this day: in your copy press `Ctrl+Shift+E` (*Add Existing Dependency*) and choose `06_VAULT/06_VAULT.vl`.
- New to vvvv? The words used here (node, pin, link, slot, seed …), how the template works and four common traps are in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

**Steps:** [1 The start template](#step-1--the-start-template) · [2 The dial](#step-2--the-dial) · [3 Dots and locks](#step-3--dots-and-locks) · [4 The controls](#step-4--the-controls) · [5 The way back](#step-5--the-way-back)

## Step 1 · The start template

Copy instead of build: window, style, title, mouse and gamepad already work.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: The start template"></td>
<td width="50%" valign="top"><img src="../00_Common/images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Copy `00_Common/00_START.vl` inside `00_Common` and call the copy `My06.vl`. It has to stay there, so that it finds `Common.vl`
- Change the title in `Renderer` and `HudDraw` to “06 · Vault”

**Check:** The square is there. Press and it gets small. Steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md) show how the template is made.

## Step 2 · The dial

A wheel with the numbers 0 to 99.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step2.svg" width="100%" alt="Node plan of step 2: The dial"></td>
<td width="50%" valign="top"><img src="images/manual/06a.jpg" width="100%" alt="Vault after this step"></td>
</tr></table>

**Parts:** 1 × `Vault` · 1 × `VaultFace` · 1 × `DialTicks` · 1 × `VaultInkDraw`  
**Take out:** `StartInkDraw` · `Switch` · `OR`  

**Connect:**

- `Vault.Number`, `Closeness`, `Door Open`, `Shake` → `VaultFace`
- `Vault.Dial Angle` → `DialTicks`
- All outputs of `VaultFace` and `DialTicks` → same-named inputs of `VaultInkDraw`
- `Vault.State Name` → `VaultInkDraw`

**Check:** Wheel, scale and pointer are there. Set `Vault.Dial Speed` to anything but 0 and the wheel turns.

> **Magnifying glass: The rules of the safe**
>
> <img src="images/manual/zoom2.svg" width="480" alt="The rules of the safe">
>
> `Stage` counts the hits. Confirmed right: one further. Wrong: back to zero. After three hits, one more press opens the door. How close you are goes to the picture and the rumble as `Closeness`.

## Step 3 · Dots and locks

The frame tells how far you are.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step3.svg" width="100%" alt="Node plan of step 3: Dots and locks"></td>
<td width="50%" valign="top"><img src="images/manual/06b.jpg" width="100%" alt="Vault after this step"></td>
</tr></table>

**Parts:** 1 × `OuterDots` · 1 × `LockDots`  

**Connect:**

- `OuterDots.Seed`: the same number as at `Vault`
- `OuterDots` → `Outer Dots` and `Outer Dots Gray`
- `Vault.Stage` → `LockDots`
- `LockDots` → `Lock Positions` and `Lock Filled`

**Check:** Dots sit around the wheel, three empty circles on the right. Each hit fills one.

## Step 4 · The controls

Turn, listen, confirm.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step4.svg" width="100%" alt="Node plan of step 4: The controls"></td>
<td width="50%" valign="top"><img src="images/manual/06b.jpg" width="100%" alt="Vault after this step"><br><sub>not pressed</sub><br><img src="images/manual/06c.jpg" width="100%" alt="Vault after this step"><br><sub>pressed</sub></td>
</tr></table>

**Parts:** 1 × `VaultControl`  

**Connect:**

- `Mouse.Left Pressed` → `Mouse Down`
- `PadInput`: Left Stick, Right Stick, A, X, Menu → same-named inputs
- `Dial Speed`, `Confirm`, `Seed`, `New Vault` → `Vault`
- `Seed` → `OuterDots`
- `Hud` → `HudDraw.Hud`

**Check:** The left stick turns, the right stick turns finely, A confirms, X gets a new safe.

## Step 5 · The way back

Here the gamepad helps you solve it: the closer you get, the stronger it hums.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step5.svg" width="100%" alt="Node plan of step 5: The way back"></td>
<td width="50%" valign="top"><img src="images/manual/06b.jpg" width="100%" alt="Vault after this step"></td>
</tr></table>

**Parts:** 1 × `Slot Rumble Back`  

**Connect:**

- `Vault.Rumble` → write Slot `Rumble Back`
- Read Slot `Rumble Back` → `PadInput.Rumble`. The Slot keeps the value until the next frame, so there is no loop.

**Check:** Turn slowly until it hums the most. Then press A.

## Done

Compare with the finished patch: open [`Play06.vl`](Play06.vl). It has the same nodes, with one difference: one shared node, `Hand`, stands in for the mouse and `PadInput`. That way the day also runs inside [All in One](../All_in_One).

*The pictures are screenshots from vvvv. For the steps in between, the values are fixed at the pins as described in the text, or the drawing node still lacks inputs.*

[← Day 05 · Clockwork](../05_CLOCKWORK/Manual.md) · [The page of this day](README.md) · [Day 07 · Tree →](../07_TREE/Manual.md)
