# Start a day on SteamOS

SteamOS runs on the Steam Deck. It is a Linux. A layer called **Proton** runs Windows programs on it, and Proton comes with Steam. You do not need a Steam developer account.

## What has been tested

| What | State |
|---|---|
| Programs exported from this repository, on Windows | tested |
| The app with all 30 days, on a Steam Deck with Proton 10 | tested on 27 December 2026: it starts, and menu, settings, screensaver and all 30 days run. Tested with the keyboard for some seconds per day |
| Real gamepad, rumble, touch and the menus made with Rive, on a Steam Deck | not tested yet |
| Single days exported from this repository, on a Steam Deck | not tested yet, the same way should work |
| The first versions of days 01 to 10 (vvvv 7.4, with C#), on a Steam Deck with Proton 10 | tested, all ten ran |
| Linux PC, Steam Machine | not tested, the same way should work |
| Steam Frame | not tested; it has an ARM processor and these programs are made for x64 |

You do not have to install .NET on the Deck, it is part of the program.

**Speed of the app on the Deck:** 18 of 29 measured days run at about 60 frames per second. Slower are day 09 (40), 14 (34), 08 (30) and 03 (27). Day 30 had 16 and day 28 had 6. Both have been made faster since then (31 December 2026) and hold 60 on a PC, but they have not been measured on the Deck again. Day 07 was not measured.

If you try it, please tell us in an issue how it went.

## 1. Export on the PC

What you need for that is in [EXPORT.md](EXPORT.md).

```powershell
powershell -ExecutionPolicy Bypass -File tools\export.ps1 01 -SteamOS
```

For all 30 days in one app write `All` instead of `01`.

`-SteamOS` replaces one file, `microsoft.management.infrastructure.dll`. The original asks Windows for input devices in a way that Proton does not know, and the program would stop before the first picture. The replacement ([source](tools/steamos/mmi_stub)) answers “nothing there”. Mouse and gamepad do not need it. The program still runs on Windows.

## 2. Copy it to the Deck

Copy the **whole folder** `export/SteamDeck/Play01`, for example with a USB stick, a network share or an SD card.

1. On the Deck: hold the power button, choose *Switch to Desktop*.
2. Put the folder into your home folder, for example `/home/deck/NodeVVVVember26/Play01`.

## 3. Add it to Steam

1. Open Steam on the desktop.
2. *Games* › *Add a Non-Steam Game to My Library…* › *Browse* › choose `Play01.exe`. If you do not see it, show all files.
3. Right click the new entry in the library › *Properties* › *Compatibility* › *Force the use of a specific Steam Play compatibility tool* › **Proton 10**.
4. *Return to Gaming Mode*. The entry is in the library under *Non-Steam*. Press *Play*. The first start takes longer.

## 4. Controls

- The program sees an Xbox pad, whatever controller Steam knows. The names in the pages of the days (A, B, X, Y, LT, RT) are those of the Xbox pad and of the Deck.
- The touchscreen works like a mouse.
- Gyro: in the controller settings of Steam you can put it on the right stick.

## If something goes wrong

| Problem | Solution |
|---|---|
| It stops at once and the log names `Microsoft.Management.Infrastructure` | Export again with `-SteamOS`. |
| Nothing happens | Is Proton chosen in *Compatibility*? Is the whole folder there, not only the `.exe`? |
| The second program does not start | Steam runs one game at a time. Close the first one and wait 20 seconds. |
| The title has another letter shape | The font “Ink Free” belongs to Windows and is missing on SteamOS. Everything else looks the same. |
| Jerky picture | Some days are heavy for the Deck. Press RB for the simpler quality, where the page of the day names it. |

To see a log: add `PROTON_LOG=1 %command%` to the launch options of the entry. The log is then in your home folder, `steam-<number>.log`.

## For many days: the library entry by script

[`tools/steamos/deck_shortcut.py`](tools/steamos/deck_shortcut.py) makes the library entry without clicking. It runs **on the Deck**, while Steam is closed. It writes into two files of Steam and saves a copy of both first.

```text
python3 deck_shortcut.py add --name "Nodevember 01 Origami" --exe /home/deck/NodeVVVVember26/Play01/Play01.exe --proton proton_10
```

`python3 deck_shortcut.py dump` lists the entries that are there. If Steam keeps coming back after you closed it, stop its service first: `systemctl --user stop steam-launcher.service`, and afterwards `start` it again.
