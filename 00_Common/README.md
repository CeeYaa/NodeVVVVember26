# 00_Common

What all days share. Every day needs this folder next to its own.

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how to start your own day with the template, step by step |
| `Hand.vl` | one “hand” for everything: gamepad, mouse, finger and keyboard. Also the ghost that plays when nobody is there |
| `Common.vl` | title and help text, camera and small helpers |
| `Ink.vl` | the pen: black lines that tremble a little, white and gray areas |
| `Shade.vl` | helpers for the days with shaders |
| `Solo.vl` | the window of a single day. Every `PlayNN.vl` is made of it |
| `00_START.vl` | a template for your own day: a square in ink, title, mouse and gamepad |
| `shaders/` | shaders that several days use |
| `vl-libs/` | packages that are not on nuget.org in this form |
| `.vvvv/work/*.vls` | the same patches as text, only for reading |

## The look

White paper `#FFFFFF`, ink `#121212`, one flat gray `#DDDDDD` without an outline. No colour, no gradients.

## Packages in `vl-libs`

| Package | Version | What for | By | Licence |
|---|---|---|---|---|
| `VL.IO.GamePad` | 0.1.0-alpha | gamepads over XInput and HID, all days | Daniel Huber | MIT |
| `VL.Stride.BepuPhysics` | 0.20.0 | falling furniture, day 02 | bj-rn | MIT |
| `Stride.BepuPhysics` | 4.3.0.2507 | needed by the one above | Stride contributors | MIT |

vvvv finds them through the file [`project.vl.json`](../project.vl.json) in the main folder. Do not move it.
