# Day 02 · Furniture

**Every seed builds a chair. Throw them into an endless room.**

Nodevember 2026 · made with vvvv gamma · [danielhuber.studio](https://danielhuber.studio)

An empty office maze. Chairs, sofas, cabinets, tables and lamps fall from above and pile up. You walk around the pile, throw new chairs into it and shake it. Every piece is built from boxes by a random seed, and real physics does the rest.

![Furniture](images/03_room.jpg)
*The scene in ink look.*

## What it does

It is a small interactive scene. It works with a gamepad, a mouse and the keyboard.

| Control | What it does |
|---|---|
| A | new chair |
| X or RT | throw |
| Y | shake |
| B | new pile |
| Left stick | orbit |
| Right stick | distance |
| D-pad | wildness, 0.0 to 1.0 (start 0.4) |
| L3 | reset camera |
| Menu | help text on / off |
| Mouse | left throw, right drag orbit, wheel distance, middle new chair |

After 12 seconds without input the scene plays by itself. Any input brings it back to you.

## Start it

1. Install [vvvv gamma](https://visualprogramming.net) 8.1 or newer (free for non-commercial use).
2. Download the **whole repository**. This folder needs its neighbour `00_Common`.
3. Double-click **`Play02.bat`**, or open `Play02.vl` in vvvv. The window opens by itself, the first start takes about a minute.

`VL.Markov` 0.0.1, `VL.Flex` and `VL.Flex.Skia` 0.5.3 and `BepuPhysics` 2.5.0-beta.25. vvvv installs them by itself when you open the patch. `VL.Stride.BepuPhysics` is already in [`00_Common/vl-libs`](../00_Common/vl-libs).

Make a program of it: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 02` in the main folder. More in [EXPORT.md](../EXPORT.md) and, for the Steam Deck, in [STEAMOS.md](../STEAMOS.md).

No gamepad? Arrow keys = left stick and D-pad, Space or Enter = A, Backspace = B, M or Esc = Menu.

## How the patch works

Read it from top to bottom: input, logic, drawing. New to vvvv? The most important words are explained in [`00_Common/Manual.md`](../00_Common/Manual.md#words-you-will-meet).

![Flow](images/flow.svg)
*The same order as in the patch.*

![Patch](images/04_patch.jpg)
*The patch `Day02` in `02_FURNITURE.vl`. The notes in it are in German.*

| Where | What happens |
|---|---|
| `FurnitureDay` | The whole 3D scene. Everything below in this table is inside. |
| `FurnitureSet` | The room, built once: 24.4 × 24.4 m, 4 outer walls and up to 9 inner walls. |
| `FurnitureStore` | The pile. Starts with 1 chair and 24 pieces, one every 0.09 s, 40 at most. Pieces that fall below −5 m come back. |
| `SpawnOne` | Builds one piece from a seed: chair, armchair or sofa, cabinet, table, stool, crate, floor lamp, TV. Tries 32 places to find a free one. |
| `InkOutline` | TextureFX shader in `shaders/`. Reads colour and depth, draws lines at bends and outlines. The seed is time × 6, so the lines tremble. |
| `SkiaTexture` → `HudOver` | The 2D title is drawn as a texture and laid over the 3D picture. |

### The idea in one picture: 3D first, ink second

The scene itself is a normal coloured 3D scene. Only the last step turns it into a drawing. This means the shader works for any 3D scene, and you can switch it off to see what is going on.

![The idea in one picture: 3D first, ink second](images/02_step_colour.jpg)
*The same scene without the ink shader.*

## How to build it, step by step

The order is always: picture first, then style, then input, then logic. So you see something after every step. This is the short version. [`Manual.md`](Manual.md) has every step with a plan and a picture.

1. **Copy the template and add the packages.** `VL.Stride` and the physics package. `Play02.bat` already tells vvvv where the included physics package is.
2. **Room.** `FurnitureDay`, `SceneTexture`, `TextureWindow`. Now you see the coloured scene.
3. **Ink.** `InkOutline` between `SceneTexture` and window; a `Stopwatch` drives the tremble.
4. **Title.** `HudDraw` → `SkiaTexture` → `HudOver`.
5. **Controls.** Gamepad directly into `FurnitureDay`. The mouse comes from the window through a slot.
6. **Rumble.** Back to `PadInput` through the slot `Rumble Back`.

| ![Step 2](images/02_step_colour.jpg) | ![Step 3](images/02_step_ink.jpg) | ![Step 4](images/03_room.jpg) |
|---|---|---|
| Step 2: Room | Step 3: Ink | Step 4: Title |

### Small help patches

Each one shows a single trick from this day, small enough to copy. They are in [`help/`](help) and open on their own.

| Patch | What you learn |
|---|---|
| 02.1 Roll a Weighted Dice | pick a kind of furniture with rising limits |
| 02 Drop a Chair with Simple Physics | visible boxes and physics boxes are separate |
| 02.3 Scatter Evenly in a Circle | the square root keeps the centre from crowding |

## What went wrong and how it was solved

| Problem | Cause | Solution |
|---|---|---|
| The exported app crashed on the Steam Deck before the first picture. | Stride asks Windows for its input devices through WMI. Proton does not have that part of Windows. | A small replacement DLL ([`tools/steamos/mmi_stub`](../tools/steamos/mmi_stub)) that answers “nothing there”. Only used in the Deck build. |
| The mouse did nothing. | `SceneTexture` has no window, so it has no mouse. | Read `Input Source` from `TextureWindow` and pass it back through a slot. |
| Gray smear on the floor. | The outline used the wrong measure for depth. | Use the second derivative of the inverse depth: flat floors give zero. |
| Walls threw the furniture out of the room. | Walls were in the scene for one moment at the origin, before they were placed. | Place fixed bodies first, then add them to the scene. |
| The camera went into the walls and the window turned white. | The camera circles at 7 m, but some inner walls stand only 4 m from the middle. | `FreeWay` measures once how far it is to the next wall in 200 directions. `CameraLimit` then keeps the camera in front of it. |
| The title font was different on the Deck. | “Ink Free” is a Windows font and is missing under Proton. | Not solved yet: a free handwriting font should be shipped with the app. |

## Change it

| To change | Go to | Value now |
|---|---|---|
| Wildness at the start | D-pad, or the control in `FurnitureDay` | 0.4 |
| Number of pieces | `FurnitureStore` | 25 at start, 40 at most |
| Weight | `SpawnOne` | density 120 fabric and light parts, 500 wood |
| Camera distance | `OrbitDistance` | 7 m, range 2.5 to 14 m, shorter in front of a wall |
| Space between camera and wall | `AxisRange` | 0.35 m |

## Files in this folder

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to build this day, step by step, like a brick set |
| [`Play02.bat`](Play02.bat) | starts vvvv with this day. Double-click it |
| [`Play02.vl`](Play02.vl) | the window. Open this one if vvvv is already running |
| [`02_FURNITURE.vl`](02_FURNITURE.vl) | the scene itself, all nodes |
| [`.vvvv/work/02_FURNITURE.vls`](.vvvv/work/02_FURNITURE.vls) | the same patch as text, only for reading (see [the main README](../README.md#vl-and-vls)) |
| [`shaders/`](shaders) | the shaders (SDSL) of this day |
| [`help/`](help) | three small patches, each one shows a single trick |
| [`images/`](images) | the pictures of this page |

[← Day 01 · Origami](../01_ORIGAMI/README.md) · [All days](../README.md) · [Day 03 · Stitch →](../03_STITCH/README.md)
