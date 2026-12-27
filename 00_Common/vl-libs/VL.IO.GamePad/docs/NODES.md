# VL.IO.GamePad – Struktur und Nodes

Stand 10.12.2026, Version 0.1.0-alpha. Kategorie im Nodebrowser: `IO.GamePad`.

## 1. Grundidee

Eine Kette, ein Typ dazwischen:

```
Quelle (XInput · SteamController · HID · Dummy)
        │  GamePadConnection
        ▼
GamePadDevice  ──(oder eine Quelle direkt)──▶  GamePad  ──▶  Sticks, Trigger, Buttons, Pressed
        │                                                          ▲
        └──────────────▶ Rumble                     Calibrator ────┘ (Kalibrierung als Daten, JSON)
```

Die Quellen liefern nur Rohdaten (`GamePadConnection` mit `GamePadRaw`). `GamePad` macht daraus nutzbare Signale. Wer nur „einen Controller“ will, nimmt `GamePadDevice → GamePad`.

## 2. Pakete

| Paket | Inhalt | Status |
|---|---|---|
| `VL.IO.GamePad` | Kern: alle Quellen, `GamePadDevice`, `GamePad`, `Calibrator`, `Rumble`, Typen | gebaut, Ladetest 8.0 ✔, 7.4 Laden ✔ |
| `VL.IO.GamePad.Skia` | `DummyPad` (Maus-Overlay), `GamePadView` (Anzeige, geplant) | gebaut, nicht eingebunden |
| `VL.IO.GamePad.SDL` | optional, DualSense/Gyro/Touchpad, nur mit nativen DLLs | nicht begonnen |

## 3. Nodes (öffentlich, Kategorie `IO.GamePad`)

### Einstieg
| Node | Zweck | Wichtigste Pins |
|---|---|---|
| **GamePadDevice** | wählt die Quelle, Standard für Patches | Ausgang `Connection`, `Connected`, `Source`, `DeviceName`, `OnConnect`, `OnDisconnect`, `Status`. Eingänge `Mode` (Auto/XInput/SteamController/HID/Dummy), `UseSteamController`, `Dummy`, `DummyActive` |
| **GamePad** | Kalibrierung anwenden, Signale liefern | Eingang `Connection`, `Calibration`. Ausgänge `State`, `Connected`, `LeftStick`, `RightStick`, `LeftTrigger`, `RightTrigger`, `Buttons`, `Pressed`, `Released`, `DPad`, `ButtonStates` |
| **Rumble** | Vibration | Eingang `Connection`, `Left`, `Right` (0..1) |
| **Calibrator** | Stick-Mitte, Bereich, Totzone messen und speichern | Eingänge `Connection`, `Measure`, `Save`/`Load` |

### Quellen einzeln (für Diagnose und feste Zuordnung)
| Node | Quelle | Hinweis |
|---|---|---|
| **XInput** | XInput (Xbox, Steam-Input-Pad, Deck) | Slot 0..3, −1 = zuletzt benutzt |
| **HID** | Switch Pro, Joy-Con, generische HID-Pads (winmm) | Layout Auto/SwitchPro/Generic, Rohdaten-Ausgänge zum Einrichten |
| **SteamController** | Steam Controller (2026) direkt | Lizard Mode aus, solange aktiv. Puck braucht Kopplung |
| **SourceSelector** | Auswahl aus festen Verbindungen (XInput/HID/Dummy) | bleibt für Fälle, in denen der Patch die Quelle selbst entscheidet |

### Hilfsnodes
| Node | Zweck |
|---|---|
| `Buttons` / `GamePadButtons` (Typ) | Bitmaske, `IsDown`, `WasPressed`, `WasReleased` als Operationen |
| `GamePadState` (Record) | alles eines Frames, Getter werden Nodes |
| `ButtonMapping` (Record) | Tastenbelegung ändern (z. B. A und B tauschen) |
| `PlatformInfo`, `SteamOsDetect` | Kategorie `IO.GamePad.Advanced` |

### Noch nicht gebaut
| Node | Zweck | Geplant in |
|---|---|---|
| **GamePads** | Liste aller angeschlossenen Pads (Name, Quelle, Slot), für Mehrspieler | Schritt 6, Rest |
| **GamePadView** (Skia) | zeichnet einen `GamePadState` für Hilfe und Debug | Skia-Paket |
| **DummyPad** (Skia) | Maus-Overlay eines Switch-Pro-Paars | Skia-Paket, fertig, noch nicht eingebunden |

## 4. Benennung

- Nodes CamelCase, Substantive für Prozesse, Verben für Operationen (Gray Book).
- Typen mit Präfix `Controller…`, damit `GamePadConnection` nicht mit anderen „Connection“-Typen kollidiert.
- Kein `Pad`-Präfix mehr im öffentlichen Namen (intern nur Dateinamen-Altlast).

## 5. Offene Punkte

1. **Auto wählt nicht immer den Live-Controller.** Im Test (10.12.) war Steam Controller `live`, Auto nahm den Pro Controller über HID. Vermutlich wird beim ersten Frame jeder Quelle eine Bewegung erkannt. Prüfen mit beiden Controllern in der Hand, und ggf. „benutzt“ strenger definieren (Knopfdruck statt Stick-Ruck).
2. Umschalten zwischen Pads am Gerät noch nicht geprüft.
3. `GamePads`-Liste (Mehrspieler) fehlt.
4. Hilfe-Patches (Gray Book: `help/`, HelpFlags) fehlen.
5. 7.4: Nodes im Nodebrowser noch nicht bestätigt.

## 6. Reihenfolge bis zur Veröffentlichung

1. Auto-Umschaltung testen und ggf. verschärfen (Punkt 5.1).
2. `Skia` einbinden (`DummyPad` als eigener Node im Nodebrowser).
3. Hilfe-Patches (Explanation + je ein HowTo pro Node-Gruppe).
4. GamePads-Liste.
5. nuspec, README, Lizenz-Hinweise (SDL-zlib, falls SDL kommt).
6. Veröffentlichung: `vvvv/PublishVLNuget`, Eintrag in `PublicContent/Libraries.xml` (IO → Others).
