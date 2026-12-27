# All in One

**All 30 days in one app.** Double-click [`NODEVVVVEMBER26.bat`](NODEVVVVEMBER26.bat), or open [`NODEVVVVEMBER26.vl`](NODEVVVVEMBER26.vl) in vvvv. It needs the folders of all days.

![Menu](images/menu.jpg)

## What happens

1. The app starts with the screensaver: day after day, each one plays by itself.
2. Touch the gamepad, the mouse or a key, and the menu comes. There are five menus. Chance decides which one you get.
3. Choose a day and play.
4. Nobody there for 30 seconds? The screensaver comes back.

| Gamepad | Keyboard | What it does |
|---|---|---|
| Left stick, D-pad | arrows | choose |
| A | Enter, Space | play this day |
| B | Backspace | back |
| Menu | Esc, M | settings |

The mouse works too. How each day is played is on the page of that day.

The settings are saved in your user folder, in `NodeVVVVember26_settings.txt`. Delete the file to start fresh.

## Files

| File | What it is |
|---|---|
| [`Manual.md`](Manual.md) | how the app is put together, step by step |
| `NODEVVVVEMBER26.bat` | starts vvvv with the app. Double-click it |
| `NODEVVVVEMBER26.vl` | the app: which picture is on, and when |
| `Rooms.vl` | one room per day. Only the day on screen is calculated |
| `Menu.vl` | the menus made of nodes |
| `MenuRive.vl` | the menus made with [Rive](https://rive.app), `rive/nodevvvvember-menu.riv` |
| `Records.vl` | small data types that all parts share |
| `rive/source` | the source of the Rive file |
| `.vvvv/work/*.vls` | the same patches as text, only for reading |

## What you need

vvvv gamma 8.1 or newer. The package `VL.Rive` 1.0.0 and those of days 01 and 02 are installed by vvvv when you open the app.. Day 02 needs about 8 seconds the first time you open it.

As a program: `powershell -ExecutionPolicy Bypass -File tools\export.ps1 All` in the main folder, see [EXPORT.md](../EXPORT.md).

## Tested and open

**Tested:** runs in the vvvv editor on Windows 11; keyboard. The export with vvvv 8.1.

**Open:** real gamepad and rumble, dragging with the mouse, hours of running, Steam Deck.
