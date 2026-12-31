# Day 07 · Tree

**Every vvvv package, grown into a tree.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

vvvv has many extra libraries, called packages. This patch reads a saved list of 249 of them and grows a tree: one branch per category, one leaf per package. Below stands one bar per package for its downloads. Count up the days and the packages used in Nodevember light up.

![Tree](images/03_tree.jpg)
*The whole tree. Big dots are packages that are already in use.*

## What it does

It is a small interactive scene. It works with a gamepad, a mouse and the keyboard.

| Control | What it does |
|---|---|
| Left stick | move the view |
| RT / LT | zoom in / out; the right stick also zooms |
| A / B | one day more / fewer |
| Y | names on / off |
| L3 | reset the view |
| Menu | help text on / off |
| Mouse | no function |

The gamepad does not vibrate on this day.

After 12 seconds without input the scene plays by itself. Any input brings it back to you.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play07.bat`**, or open `Play07.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs). The list of packages is in [`data/vl_packages.json`](data/vl_packages.json).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 07` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Flow](images/flow.svg)
*The same order as in the patch.*

![Patch](images/04_patch.jpg)
*The patch `Day07` in `07_TREE.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `PackageList` | JSON to name, category and downloads. The file is in the project, so no internet is needed. |
| `TreeLayout` › `CategoryRanks` | Biggest category first. Inside a category the most downloads come first. |
| `TreeLayout` › `LeafPoint` | Places a leaf beside its branch. |
| `TreeLayout` › `BarLayout` | Bar height from the logarithm of the downloads. Otherwise a few giants would hide all others. |
| `TreeView` | `(point − pan) · zoom`. Sorts the leaves into black, gray and used. |
| `TreeView` › `TreePick` | The leaf nearest to the centre of the picture shows its name. |
| `TreeInkDraw` | Bars first, then branches, leaves, names. |

### The idea in one picture: the golden angle

Real plants avoid putting leaves on top of each other. The trick is to turn by the same odd fraction each time, 0.381966 of a circle. `LeafPoint` uses this number twice: along the branch and beside it. The leaves look random but spread evenly, and the tree is the same at every start.

![The idea in one picture: the golden angle](images/05_idea.jpg)
*Inside `LeafPoint`: along the branch, beside it, then turned into place.*

## How to build it, step by step

The order is always: picture first, then style, then input, then logic. So you see something after every step. This is the short version. [`Manual.md`](Manual.md) has every step with a plan and a picture.

1. **Copy the template.** Copy [`00_Common/00_START.vl`](../00_Common/00_START.vl), rename it (it has to stay in `00_Common`), change the titles.
2. **Trunk and branches.** A curve through three points per category.
3. **Leaves.** `PackageList` and `LeafPoint`; three groups of dots.
4. **Bars and names.** `BarLayout`, `TreePick`, `TreeCounter`.
5. **Controls.** `TreeControl` for view, zoom and day.

| ![Step 2](images/02_step_a.jpg) | ![Step 3](images/02_step_b.jpg) | ![Step 4](images/02_step_c.jpg) |
|---|---|---|
| Step 2: Trunk and branches | Step 3: Leaves | Step 4: Bars and names |

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 07.1 Place Leaves Golden | the golden angle |
| 07.2 Show Big and Small Together | the logarithm |
| 07.3 Know Your Rank | count how many are bigger |

## What went wrong and how it was solved

| Problem | Cause | Solution |
|---|---|---|
| All dots had the same size. | `Points` has one size for the whole group. | Sort the leaves into groups: black, gray, used. One node per group. |
| Text stayed on screen with nothing selected. | The node always draws something. | Move it out of the picture, to (9, 9), and use an empty text. |
| On the Steam Deck the tree had 23 leaves, not 249. | The export did not contain the JSON file. The app then used a short built-in list with made-up download numbers. | Data files are not part of the export. [`tools/export.ps1`](../tools/export.ps1) copies `data/` next to the program. |

## Change it

| To change | Go to | Value now |
|---|---|---|
| Day at the start | `TreeControl`, `KeyCounter`, pin `Start` | 7 |
| Zoom range | `TreeControl`, `Clamp` | 0.5 to 6 |
| Which package is used on which day | text field in the patch, one `Package=Day` per line | starts with `VL.Skia=1` |
| The list of packages | `data/vl_packages.json` | 249 entries |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play07.bat`](Play07.bat) | starts vvvv with this day. Double-click it |
| [`Play07.vl`](Play07.vl) | the window. Open this one if vvvv is already running |
| [`07_TREE.vl`](07_TREE.vl) | the scene itself, all nodes |
| [`.vvvv/work/07_TREE.vls`](.vvvv/work/07_TREE.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`data/`](data) | the data the patch reads |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 06 · Vault](../06_VAULT/README.md) · [All days](../README.md) · [Day 08 · Mycelium →](../08_MYCELIUM/README.md)
