# Day 06 · Vault

**Crack the safe by feel.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

A safe with a dial from 0 to 99. Three numbers are hidden in it. You turn the dial, and the closer you get, the bigger the gray spot at the arrow grows and the stronger the gamepad hums. Set a number; a wrong one starts you from the beginning. When everything is right, the door swings open.

![Vault](images/03_dial.jpg)
*The dial after the start. On the right: the number, the state and the three locks.*

## What it does

It is a small interactive scene. It works with a gamepad, a mouse and the keyboard.

| Control | What it does |
|---|---|
| Left stick | turn the dial |
| Right stick | turn slowly, for the last digits |
| A | set the number |
| X | new vault |
| Menu | help text on / off |
| Mouse | a click sets the number; the mouse cannot turn the dial |

The door needs **four** correct presses: when the display says `3 / 3`, press A once more on the third number.

After 12 seconds without input the scene plays by itself. Any input brings it back to you.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play06.bat`**, or open `Play06.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 06` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Flow](images/flow.svg)
*The same order as in the patch.*

![Patch](images/04_patch.jpg)
*The patch `Day06` in `06_VAULT.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `VaultControl` | The stick value is cubed (`x · x · x · 0.5`). Small moves stay small, a full push is fast. |
| `Vault` › `DialNumber` | Turns the dial and reads the number: `round(dial · 100) % 100`. |
| `Vault` › `VaultTarget` | Three hidden numbers per seed, and the distance to the current one. |
| `Vault` › `VaultFeel` | A tick at every new number, a hum near the target, a shake after a mistake. |
| `DialTicks` | 100 ticks and ten numbers, already turned. The text stays upright. |
| `OuterDots`, `LockDots` | Dots around the dial, different for every seed; three locks that fill up. |
| `VaultInkDraw` | Everything on the door is squeezed and moved together. The shadow stays and looks like the opening. |

### The idea in one picture: near means loud

The dial is a circle, so 98 is close to 2. The distance is `d = |number − target|`, and if `100 − d` is smaller, that one counts. Then `closeness = 1 − d / 12`. This one value from 0 to 1 drives the gray spot and the hum. The hum uses the square, so it rises late and clearly.

![The idea in one picture: near means loud](images/05_idea.jpg)
*Inside `VaultTarget`: from the seed to the distance.*

## How to build it, step by step

The order is always: picture first, then style, then input, then logic. So you see something after every step. This is the short version. [`Manual.md`](Manual.md) has every step with a plan and a picture.

1. **Copy the template.** Copy [`00_Common/00_START.vl`](../00_Common/00_START.vl), rename it (it has to stay in `00_Common`), change the titles.
2. **Dial.** `DialTicks` and `VaultFace` give points and radii; draw circles, lines and text.
3. **Dots and locks.** `OuterDots` around the dial, `LockDots` on the right.
4. **Door.** Scale and shift the whole door group. For the picture the door was opened by hand.
5. **Rules.** `Vault` between input and drawing.
6. **Controls and rumble.** `VaultControl` for the keys; `Rumble` goes back to `PadInput`.

| ![Step 2](images/02_step_a.jpg) | ![Step 3](images/02_step_b.jpg) | ![Step 4](images/02_step_c.jpg) |
|---|---|---|
| Step 2: Dial | Step 3: Dots and locks | Step 4: Door |

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 06.1 Count Three Hits in a Row | count up, a mistake sets back to zero |
| 06.2 Turn a Knob with Clicks | a value that snaps to numbers |
| 06.3 Let a Knock Fade Out | a push that gets weaker |

## What went wrong and how it was solved

| Problem | Cause | Solution |
|---|---|---|
| The door did not turn around its edge. | Scaling works around the centre. | Scale to `s` and shift by `pivot · (1 − s)`: the edge stays in place. |
| The numbers would have turned upside down. | Rotating the drawing also rotates the text. | The logic turns the positions, not the text. |
| The shadow of the hub was invisible. | Gray on gray. | Use a gray shadow only on white paper. |
| An opening behind the door was needed. | There is no 3D here. | The gray shadow disc stays when the door moves away. It becomes the opening. |

## Change it

| To change | Go to | Value now |
|---|---|---|
| Speed of the dial | `VaultControl`, first `*` | 0.5 left stick, 0.06 right stick |
| How near is near | `VaultTarget`, `/` | 12 numbers |
| Range of the hidden numbers | `VaultTarget`, `RandomSpread` | centre 50, width 90 |
| Speed of the door | `Vault`, `*` | 1.6 |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play06.bat`](Play06.bat) | starts vvvv with this day. Double-click it |
| [`Play06.vl`](Play06.vl) | the window. Open this one if vvvv is already running |
| [`06_VAULT.vl`](06_VAULT.vl) | the scene itself, all nodes |
| [`.vvvv/work/06_VAULT.vls`](.vvvv/work/06_VAULT.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 05 · Clockwork](../05_CLOCKWORK/README.md) · [All days](../README.md) · [Day 07 · Tree →](../07_TREE/README.md)
