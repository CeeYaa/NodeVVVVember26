# All in One: how the app is put together

**30 days, one window. This page shows how the parts fit, step by step.**

Here you do not start from nothing: open [`NODEVVVVEMBER26.vl`](NODEVVVVEMBER26.vl) and follow the plans from top to bottom. How a single day becomes a process with a `Hand` is shown in [`00_Common/Manual.md`](../00_Common/Manual.md).

![Menu](images/menu.jpg)

**How to read the plans.** **Yellow** is what you add in this step. **Black lines** are new links, gray lines are already there. The strip on top shows where you are in the patch: input, logic, drawing or window.

## Step 1 · A room for the days

Every day sits in its own room. Only the room of the chosen day exists.

<img src="images/manual/step1.svg" width="560" alt="Node plan of step 1: A room for the days">

**Parts:** 1 × `AppPad` · 1 × `RoomMatter` · 1 × `RoomWater` · 1 × `RoomLight` · 1 × `TextureWindow`  

**Connect:**

- In a room, each day sits in a `ManageProcess` region: `Enabled` is true when `Day` is its number. Day 01 has number 0
- `AppPad.Hand` → every day. It bundles gamepad, mouse, finger and keyboard
- Lifespan is `Short`: the day is taken down when it is over. Only day 02 has `Long`, because its physics scene does not come down cleanly

**Check:** Change the number `Day` and another day appears.

## Step 2 · One shape for all

Some days give a drawing, some a picture. They leave the room in the same parcel.

<img src="images/manual/step2.svg" width="560" alt="Node plan of step 2: One shape for all">

**Parts:** 1 × `Exhibit` · 1 × `Finish` · 1 × `Mount`  

**Connect:**

- In the room: `Show.Create` packs `Layer` or `Picture` together with `Rumble`
- `Exhibit` takes the parcel of the room that is on. `Finish` makes one picture of it, `Mount` fits it into the window

**Check:** Day 11 (drawing) and day 12 (picture) look the same size in the window.

## Step 3 · The director

One node decides what happens: screensaver, play, menu or settings.

<img src="images/manual/step3.svg" width="560" alt="Node plan of step 3: The director">

**Parts:** 1 × `MenuPick` · 1 × `Settings` · 1 × `Stage` · 1 × `Player`  

**Connect:**

- `Stage` gets hand, choice and settings and gives `Scene`. Mode 0 is the screensaver, 1 play, 2 menu, 3 settings
- `Player` passes on your hand while you play, and the hand of the ghost in the screensaver
- Mode and day go through pads and are back at the top in the next frame

**Check:** Do nothing: the ghost plays. Touch something: the menu comes.

> **Magnifying glass: How the mode changes**
>
> <img src="images/manual/zoom3.svg" width="480" alt="How the mode changes">
>
> No complicated state machine, just questions in a row. Each one may change the mode, the last one wins.

## Step 4 · Menu and title on top

The menu does not know the days, and the days do not know the menu.

<img src="images/manual/step4.svg" width="560" alt="Node plan of step 4: Menu and title on top">

**Parts:** 1 × `Front` · 1 × `MenuRive`  

**Connect:**

- `Front` draws menu, title card and settings as ink. `MenuRive` shows the menus made with Rive
- Both go into `Finish`, on top of the day. Chance decides which of the five menus you get

**Check:** Press Menu while playing: the menu lies on top.

## Step 5 · The way back

Vibration, window size and settings close the circle.

<img src="images/manual/step5.svg" width="560" alt="Node plan of step 5: The way back">

**Connect:**

- `Shake` passes on the `Rumble` of the day, but only while you play and only if it is switched on
- The size of the window goes back to `AppPad` and `Mount`. So the mouse hits the right spot at any size
- `Settings.Fullscreen` → `SetFullscreen`

**Check:** Resize the window: the picture fits, the mouse still hits.

## All manuals

[Start template](../00_Common/Manual.md) · [01 Origami](../01_ORIGAMI/Manual.md) · [02 Furniture](../02_FURNITURE/Manual.md) · [03 Stitch](../03_STITCH/Manual.md) · [04 Brass](../04_BRASS/Manual.md) · [05 Clockwork](../05_CLOCKWORK/Manual.md) · [06 Vault](../06_VAULT/Manual.md) · [07 Tree](../07_TREE/Manual.md) · [08 Mycelium](../08_MYCELIUM/Manual.md) · [09 Winged](../09_WINGED/Manual.md) · [10 Geode](../10_GEODE/Manual.md) · [11 Cavernous](../11_CAVERNOUS/Manual.md) · [12 Erosion](../12_EROSION/Manual.md) · [13 Dune](../13_DUNE/Manual.md) · [14 Shell](../14_SHELL/Manual.md) · [15 Pearl](../15_PEARL/Manual.md) · [16 Wave](../16_WAVE/Manual.md) · [17 Caustics](../17_CAUSTICS/Manual.md) · [18 Prism](../18_PRISM/Manual.md) · [19 Shimmer](../19_SHIMMER/Manual.md) · [20 Smoke](../20_SMOKE/Manual.md) · [21 Sunbeam](../21_SUNBEAM/Manual.md) · [22 Lens](../22_LENS/Manual.md) · [23 Analogue](../23_ANALOGUE/Manual.md) · [24 Halation](../24_HALATION/Manual.md) · [25 Neon](../25_NEON/Manual.md) · [26 Bioluminescent](../26_BIOLUMINESCENT/Manual.md) · [27 Ghost](../27_GHOST/Manual.md) · [28 X-ray](../28_XRAY/Manual.md) · [29 Chromatic](../29_CHROMATIC/Manual.md) · [30 Fractal](../30_FRACTAL/Manual.md)

[How to play the app](README.md)
