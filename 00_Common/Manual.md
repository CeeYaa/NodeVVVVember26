# 00_Common: how to start your own day

**A square in ink, a title, mouse and gamepad. Everything else is your idea.**

4 steps from the template to a day of the series. How the template itself is made, node by node, is shown in steps 1 to 4 of [Day 01](../01_ORIGAMI/Manual.md).

![The start template](images/manual/start.jpg)

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

## Step 1 · Open the template

Everything that every day needs is already there and running.

<table><tr>
<td width="50%" valign="top"><img src="images/manual/step1.svg" width="100%" alt="Node plan of step 1: Open the template"></td>
<td width="50%" valign="top"><img src="images/manual/start.jpg" width="100%" alt="The start template: a square in ink"></td>
</tr></table>

**Parts:** 1 × `00_START.vl`  

**Connect:**

- Nothing to do. Read the patch from top to bottom: input, logic, drawing, window.

**Check:** Open `00_START.vl`. Hold the mouse or A: the square gets small. Let go: big.

## Step 2 · Make it yours

Copy, rename, change two titles.

<img src="images/manual/step2.svg" width="560" alt="Node plan of step 2: Make it yours">

**Connect:**

- Copy `00_START.vl` **inside this folder** and give the copy a name, for example `MyDay.vl`. It looks for `Common.vl` right next to it.
- Change the title in `Renderer` and in `HudDraw`
- If you need them, add dependencies with `Ctrl+Shift+E` (Add Existing Dependency): `Ink.vl` for `Clock` and more ink, `Shade.vl` for shaders, `NN_NAME/NN_NAME.vl` for the nodes of a day

**Check:** Your title is in the window and at the top left of the picture.

## Step 3 · Swap the square

Picture first, then the logic. Always one node at a time, so that you keep seeing something.

<img src="images/manual/step3.svg" width="560" alt="Node plan of step 3: Swap the square">

**Parts:** 1 × `YourInkDraw` · 1 × `YourLogic`  
**Take out:** `OR` · `Switch` · `StartInkDraw`  

**Connect:**

- `YourInkDraw` takes the place of `StartInkDraw`. Paper is white, the ink comes from `InkPen`, shadows are flat gray
- Set its inputs by hand first. When the picture is right, build `YourLogic` and connect it
- At the end collect the remaining keys in one pilot node. Its text goes to `HudDraw.Hud`

**Check:** Your picture moves when you press.

## Step 4 · Make a day of it

The finished days have no window of their own. They are one process with a hand on top. So the same patch runs alone and in the app with all days.

<img src="images/manual/step4.svg" width="560" alt="Node plan of step 4: Make a day of it">

**Parts:** 1 × `SoloHand` · 1 × `YourDay` · 1 × `SoloWindow`  
**Take out:** `Mouse` · `PadInput` · `Group` · `Renderer`  

**Connect:**

- Put your nodes into a process with one input `Hand`. Outputs: `Layer` (or `Picture` for shader days) and `Rumble`
- Instead of `Mouse` use `Hand.Pointer`, instead of `PadInput` use `Hand.Split`. Both are in `Hand.vl`
- In a second document add `Solo.vl` and `Hand.vl`: `SoloHand.Hand` → `YourDay.Hand`, `YourDay.Layer` → `SoloWindow.Layer`. For a picture use `Picture` and switch on `Is Picture`
- Three values go back through pads and arrive in the next frame: `Source` and `Client` of `SoloWindow`, `Rumble` of your day → `SoloHand`

**Check:** Open `12_EROSION/Play12.vl` and compare: it is exactly this. Wait a moment without touching anything and the ghost plays.

## Words you will meet

| Word | What it means |
|---|---|
| Node | a box that does one job. Many nodes connected are a patch |
| Pin | the small connectors of a node: inputs on top, outputs at the bottom. `Sheet.Seed` means the pin `Seed` of the node `Sheet` |
| Link | the line from an output to an input. `A` → `B` in the text means: draw a link from A to B |
| Dependency | another file or package whose nodes you may use. `Ctrl+Shift+E` adds a file |
| Pad, slot | a place that keeps a value until the next frame. One part of the patch writes it, another reads it |
| Region | a frame around nodes. `ForEach` runs them once per item of a list, `Cache` only when an input changes |
| Frame | one picture. The whole patch is calculated new for every frame, about 60 times per second |
| `Dt` | the time since the last frame, in seconds. With it things move equally fast on every computer |
| Seed | the start number for chance. The same seed always gives the same result |
| Layer | something drawn. A `Group` stacks layers: further right means further in front |
| Place | the middle of the window is 0, 0. The top is −1, the bottom is 1, so y points down |
| Angle | 1 is a full turn, not 360 |
| Rumble | the vibration of the gamepad |

## Four traps

| Trap | What helps |
|---|---|
| Held or pressed? | In `PadInput`, A and Y are true as long as the button is down. B, X, Menu, L3 and the D-pad are true for one frame only. If A should switch something on and off, put `KeyToggle` behind it. |
| A loop in the patch? | When a value goes back up, put a `FrameDelay` or a pad in between. |
| A value does not arrive? | Comparisons like `>` give `Result`, maths nodes give `Output`. |
| An expensive calculation? | Put it into a `Cache` region. It only calculates when an input changes. |

## All manuals

[01 Origami](../01_ORIGAMI/Manual.md) · [02 Furniture](../02_FURNITURE/Manual.md) · [03 Stitch](../03_STITCH/Manual.md) · [04 Brass](../04_BRASS/Manual.md) · [05 Clockwork](../05_CLOCKWORK/Manual.md) · [06 Vault](../06_VAULT/Manual.md) · [07 Tree](../07_TREE/Manual.md) · [08 Mycelium](../08_MYCELIUM/Manual.md) · [09 Winged](../09_WINGED/Manual.md) · [10 Geode](../10_GEODE/Manual.md) · [11 Cavernous](../11_CAVERNOUS/Manual.md) · [12 Erosion](../12_EROSION/Manual.md) · [13 Dune](../13_DUNE/Manual.md) · [14 Shell](../14_SHELL/Manual.md) · [15 Pearl](../15_PEARL/Manual.md) · [16 Wave](../16_WAVE/Manual.md) · [17 Caustics](../17_CAUSTICS/Manual.md) · [18 Prism](../18_PRISM/Manual.md) · [19 Shimmer](../19_SHIMMER/Manual.md) · [20 Smoke](../20_SMOKE/Manual.md) · [21 Sunbeam](../21_SUNBEAM/Manual.md) · [22 Lens](../22_LENS/Manual.md) · [23 Analogue](../23_ANALOGUE/Manual.md) · [24 Halation](../24_HALATION/Manual.md) · [25 Neon](../25_NEON/Manual.md) · [26 Bioluminescent](../26_BIOLUMINESCENT/Manual.md) · [27 Ghost](../27_GHOST/Manual.md) · [28 X-ray](../28_XRAY/Manual.md) · [29 Chromatic](../29_CHROMATIC/Manual.md) · [30 Fractal](../30_FRACTAL/Manual.md) · [All in One](../All_in_One/Manual.md)

[What is in this folder](README.md)
