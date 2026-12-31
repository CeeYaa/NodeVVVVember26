# Day 08 · Mycelium

**Slime mould grows a railway for Berlin.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

A real slime mould looks for food and leaves trails. Good trails get stronger, bad ones fade. Here 18 Berlin stations are the food and thousands of small agents are the mould. After a while their trails connect the stations. You can drop more food and watch the network change.

![Mycelium](images/03_net.jpg)
*Stations with rings, gray trails and the network in ink.*

## What it does

It is a small interactive scene. It works with a gamepad, a mouse and the keyboard.

| Control | What it does |
|---|---|
| Left stick | move the cursor |
| A | drop food |
| B | remove your food |
| X | restart |
| Y | next speed: 0.25, 0.5, 1, 0.1 |
| Right stick | how fast trails fade |
| RB | quality High / Low |
| LB | names on / off |
| Menu | help text on / off |
| Mouse or touch | move the cursor, press to drop food |

The gamepad does not vibrate on this day.

After 12 seconds without input the scene plays by itself. Any input brings it back to you.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play08.bat`**, or open `Play08.vl` in vvvv. The window opens by itself, the first start takes about a minute.

No extra packages. The gamepad package is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 08` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Flow](images/flow.svg)
*The same order as in the patch.*

![Patch](images/04_patch.jpg)
*The patch `Day08` in `08_MYCELIUM.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `BerlinStations` | Two lists: names, and latitude with longitude. Add a station at the end of both. |
| `Colony` | The simulation. Low: 160 × 160 cells and 4,000 agents. High: 256 × 256 and 12,000. |
| `Colony` › `SlimeAgent` | One agent: sense, turn, step, sometimes start again at a food place. |
| `Colony` › `SlimeDeposit`, `SlimeDiffuse` | Each agent leaves a trail. Then the whole field blurs and fades a little. |
| `SlimeNet` | Finds the ridges of the trail field and joins neighbours with lines. |
| `SlimeRings` | 3 to 7 rings per station: more trail, more rings. |
| `MyceliumInkDraw` | Gray dots as shadow, ink lines on top, then stations and names. |

### The idea in one picture: three noses

An agent knows nothing about Berlin. It smells at three places: ahead, left and right, 9 cells away. It turns to the strongest smell and takes a step of 0.9 cells. If both sides are stronger than ahead, chance decides. Nobody plans the network. It appears because many agents follow each other.

![The idea in one picture: three noses](images/05_idea.jpg)
*Inside `SlimeAgent`: sense and steer, start again, result.*

## How to build it, step by step

The order is always: picture first, then style, then input, then logic. So you see something after every step. This is the short version. [`Manual.md`](Manual.md) has every step with a plan and a picture.

1. **Copy the template.** Copy [`00_Common/00_START.vl`](../00_Common/00_START.vl), rename it (it has to stay in `00_Common`), change the titles.
2. **Stations.** `BerlinStations` and `MapPoint`: from latitude and longitude to the picture.
3. **Trails.** `Colony`; draw the field as gray dots, and the rings.
4. **Network.** `SlimeNet` draws lines along the ridges.
5. **Controls.** `SlimeControl` for cursor, food and speed.

| ![Step 2](images/02_step_a.jpg) | ![Step 3](images/02_step_b.jpg) | ![Step 4](images/02_step_c.jpg) |
|---|---|---|
| Step 2: Stations | Step 3: Trails | Step 4: Network |

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 08.1 Steer Left or Right | turn towards the stronger side |
| 08.2 Leave a Trace That Forgets | a trail that fades |
| 08.3 Walk in Quarter Steps | slower than one step per frame |

## What went wrong and how it was solved

| Problem | Cause | Solution |
|---|---|---|
| The simulation is slow. | Every agent and every cell is calculated on the CPU, many times per second. | Only partly solved. 18 frames per second were measured on the PC. `SlimeDiffuse` works without sub-processes, Low quality is the default, and a slow speed is chosen at the start. |
| The network had small spikes. | Diagonal neighbours were joined although a straight way existed. | Join diagonally only when there is no straight way. |
| Drawing every cell was too much. | The field has up to 65,536 cells. | Combine 2 × 2 cells into one dot. Bigger dots melt into one gray area. |
| The rings looked either nervous or too clean. | The ink tremble has one step size for all. | Choose the step size of `Jitter` for this drawing. |

## Change it

| To change | Go to | Value now |
|---|---|---|
| Stations | `BerlinStations` | 18 |
| Agents and field size | `Colony` | 4,000 and 160 (Low), 12,000 and 256 (High) |
| How far an agent smells | `AgentSteer`, `Sense`, pin `Distance` | 9 cells |
| How fast trails fade | right stick, or `SlimeControl` | 0.9, range 0.8 to 0.99 |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play08.bat`](Play08.bat) | starts vvvv with this day. Double-click it |
| [`Play08.vl`](Play08.vl) | the window. Open this one if vvvv is already running |
| [`08_MYCELIUM.vl`](08_MYCELIUM.vl) | the scene itself, all nodes |
| [`.vvvv/work/08_MYCELIUM.vls`](.vvvv/work/08_MYCELIUM.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 07 · Tree](../07_TREE/README.md) · [All days](../README.md) · [Day 09 · Winged →](../09_WINGED/README.md)
