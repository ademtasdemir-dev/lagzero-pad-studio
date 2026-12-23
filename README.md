<div align="center">

<img src="docs/pad.jpg" alt="Makropad mit drei Tasten, Drehknopf und Display" width="900">

# LAG|ZERØ Pad Studio

**Windows-Programm für ein günstiges Makropad mit 3 Tasten, Drehknopf und Display.**<br>
Tasten belegen, eigene Bilder aufs Display laden, LEDs zur Musik tanzen lassen.

[**Herunterladen**](../../releases/latest) · [Kürzel am Pad](#kürzel-am-pad) · [Firmware aufspielen](#firmware-aufspielen) · [Firmware-Quellcode](https://github.com/ademtasdemir-dev/lagzero-pad-firmware)

</div>

## Was es kann

- **Belegen per Ziehen:** Aktion rechts aus der Liste auf eine Taste ziehen. Zwei Tasten tauschen, kopieren und leeren geht direkt am Bild des Pads.
- **Aktionen:** Tastenkombinationen und Makros, F1 bis F24, Text, Programme und Webseiten, Medien, Maus, Windows-Funktionen. Jede Taste kann kurz, doppelt und lang etwas anderes.
- **8 Profile**, umschaltbar direkt am Pad oder automatisch je nach Programm.
- **Display:** eigene Bilder und animierte GIFs, Diashow, Lautstärke und eine Live-Anzeige zur Musik in drei Stilen.
- **Uhr und Sensoren** in drei Designs: Uhrzeit, Temperatur, Takt und Last von CPU und Grafikkarte, RAM, FPS und 1 % Low.
- **Animationen erstellen:** Symbol eines installierten Programms mit getipptem Schriftzug oder eine Filmklappe.
- **LEDs:** 7 Effekte, eigene Farben, weicher Farbwechsel, Musik-Modus.
- **Lautstärke in 1-, 2-, 5- oder 10-%-Schritten**, einstellbar direkt am gezeigten Drehknopf.
- **Läuft im Pad:** Tasten, Medien, Profile, Bilder und LED-Effekte sind im Pad gespeichert und gehen an jedem PC, auch ohne das Programm.
- **Deutsch, Türkisch und Englisch.**

![Neun Display-Anzeigen: Belegung, Profilmenü, Audio-Tasten, drei Musik-Stile, Klappuhr, Sensoren, Animation](docs/anzeigen.jpg)

**Uhr und Sensoren:** Klappuhr, Aurora und Neon

![Uhr, CPU, GPU, RAM und FPS in drei Designs](docs/uhr.jpg)

## Kürzel am Pad

| | So geht’s |
| --- | --- |
| <img src="docs/tasten.jpg" width="330" alt="Pad mit markierten Tasten 1, 2, 3 und Drehknopf"> | **Tasten und Knopf**<br><br>• Taste 1, 2, 3: machen, was im Profil belegt ist<br>• Tasten doppelt drücken oder halten: eigene Belegung möglich<br>• Knopf einmal drücken: frei belegbar<br>• Knopf drehen: frei belegbar, meist Lautstärke |
| <img src="docs/profilmenue.jpg" width="330" alt="Profilmenü: Pfeil links, OK, Pfeil rechts"> | **Profil wechseln: Doppelklick auf den Knopf**<br><br>• Taste 1: ein Profil zurück<br>• Taste 3: ein Profil weiter (Drehen geht auch)<br>• Taste 2 oder Knopf: OK<br>• Nach 5 Sekunden ohne Eingabe gilt das angezeigte Profil |
| <img src="docs/audio.jpg" width="330" alt="Audio-Tasten: zurück, Play/Pause, weiter"> | **Musik steuern: Knopf gedrückt halten**<br><br>• Taste 1: voriger Titel<br>• Taste 2: Play / Pause<br>• Taste 3: nächster Titel<br>• Drehen: leiser / lauter<br>• Loslassen: zurück im eigenen Profil |
| <img src="docs/rettung.jpg" width="330" alt="Taste 1 und 3 halten und das Kabel einstecken"> | **Rettung, falls nichts mehr geht**<br><br>1. USB-Kabel abziehen<br>2. Taste 1 und 3 gedrückt halten<br>3. Kabel einstecken, noch 2 Sekunden halten<br>4. In Pad Studio unter „Pad“ die Firmware neu aufspielen |

Profilmenü und Audio-Tasten lassen sich in Pad Studio abschalten. Dann sind Doppelklick und Halten am Knopf frei belegbar.

## So sieht das Programm aus

![Belegung: Pad in der Mitte, Aktionsliste rechts, Einstellungen der gewählten Taste unten](docs/app-belegung.png)

| Display | GIF zuschneiden |
| --- | --- |
| ![Display-Einstellungen mit Uhr und Sensoren](docs/app-display.png) | ![GIF-Dialog mit Vorschau](docs/app-gif.png) |

| LEDs | Kürzel |
| --- | --- |
| ![LED-Einstellungen](docs/app-leds.png) | ![Seite mit den Kürzeln](docs/app-kuerzel.png) |

| Günstige Pads mit Preisen | Stream-Deck-Ratgeber |
| --- | --- |
| ![Hardware-Seite mit günstigen Pads](docs/app-hardware.png) | ![Ratgeber zum Stream Deck](docs/app-streamdeck.png) |

## Loslegen

1. Unter [Releases](../../releases/latest) die Datei `LAGZERO-Pad-Studio.exe` laden und starten. Eine Installation ist nicht nötig, Windows 10 oder 11 reicht.
2. Meldet sich der Windows-Schutz (das Programm hat kein gekauftes Zertifikat): „Weitere Informationen“, dann „Trotzdem ausführen“.
3. Pad anstecken und [einmalig die Firmware aufspielen](#firmware-aufspielen).
4. Unter „Belegung“ eine Aktion auf eine Taste ziehen oder die Taste anklicken und auswählen, was passieren soll. „Speichern“ überträgt alles, prüft es und zeigt das Profil auf dem Pad.

## Firmware aufspielen

> [!WARNING]
> Nur für die Platine **SmartKeyBoard_X3_LCD** mit dem Chip **CH582M** (USB 1189:8890). Der Name steht auf der Rückseite der Platine. Die Original-Firmware ist lesegeschützt und lässt sich danach **nicht wiederherstellen**. Auf eigene Gefahr.

Beim ersten Mal muss das Pad geöffnet werden. Du brauchst einen Schraubendreher und eine Pinzette.

1. USB-Kabel abziehen, vier Schrauben lösen, Platine herausnehmen, linken Taster abziehen.
2. In Pad Studio unter „Pad“ auf „LAGZERO-Firmware aufspielen“ und dann auf „Starten“ klicken.
3. Die zwei Löcher **„P1 Down“** mit der Pinzette verbinden und dabei das Kabel einstecken.
4. Sobald „Chip gefunden“ erscheint: Pinzette weg, Kabel stecken lassen, bis „Fertig“ dasteht.

![Die zwei Löcher P1 Down liegen links unter der ersten Taste](docs/pins.jpg)

Fehlt der Treiber für den Lade-Modus, zeigt Pad Studio den Link zum Chip-Hersteller. Spätere Updates gehen mit einem Klick, ohne Öffnen und ohne Pinzette.

## GIFs

Unter „Display“ auf „Bild vom PC“ klicken und ein GIF wählen. Pad Studio schneidet es zu, reduziert die Farben und zeigt vorher, wie es auf dem Pad aussieht. Alle Bilder und GIFs teilen sich 13 Speicherplätze. Wie viele ein GIF braucht, steht im Dialog. Einfache Animationen kommen mit 1 bis 2 Plätzen aus, Filmszenen brauchen mehr.

## Messwerte

Takt, Last und RAM kommen von Windows, die Werte der Grafikkarte vom NVIDIA-Treiber. Für CPU-Temperatur, FPS und 1 % Low muss [HWiNFO](https://www.hwinfo.com) laufen, mit eingeschaltetem „Shared Memory Support“. In der kostenlosen Version schaltet sich das nach 12 Stunden ab.

## Hardware-Seite

Unter „Hardware“ steht, was am PC steckt und was es sonst gibt:

- **Günstige Pads** in 15 Bauformen, mit Preisen vom 23.12.2026 und Links zu den Shops
- **Welches Pad habe ich?** erkennt bekannte Pad-Familien an der USB-Nummer und nennt freie Programme dafür
- **Stream Deck:** was damit geht, acht Schritte zur Einrichtung, drei fertige Beispiel-Belegungen
- **Tastaturen mit Drehregler** und eine durchsuchbare Liste mit über 100 Geräten

Die Preise ändern sich, sie sind im Programm fest eingetragen. Es fragt nichts im Internet ab.

## Welche Geräte?

| Gerät | Stand |
| --- | --- |
| SmartKeyBoard_X3_LCD (3 Tasten, Knopf, Display) | läuft, mit eigener Firmware |
| CH57x-Pads mit 3 bis 16 Tasten | nur Modell 1189:8890, weitere brauchen eine Anpassung |
| Elgato Stream Deck, Ajazz / Mirabox, QMK / VIA | geplant |

Dein Gerät fehlt? Schreib ein [Issue](../../issues) mit Name, Foto und USB-Nummer (VID und PID).

## Wann muss das Programm laufen?

| Ohne Programm | Nur mit Programm im Hintergrund |
| --- | --- |
| Tasten und Kombinationen, F1 bis F24 | Text einfügen, Makros mit mehreren Schritten |
| Medien, Lautstärke, Maus | Programme und Webseiten öffnen, Spotify starten |
| Profile, Bilder, GIFs, LED-Effekte | LEDs zur Musik, Musik-Anzeige |
| einfache Uhr, nachdem sie einmal gestellt wurde (bis das Kabel gezogen wird) | schöne Uhr mit Sensoren |
| | Lautstärke einzelner Programme, automatischer Profilwechsel |

Im Hintergrund braucht Pad Studio etwa 16 bis 18 MB Arbeitsspeicher. Es nimmt keinen Ton auf und schickt nichts ins Internet.

## Selbst bauen

Mit dem [.NET SDK](https://dotnet.microsoft.com/download) unter Windows:

```powershell
dotnet build -c Release
.\test.ps1
```

`test.ps1` baut das Programm und startet den Selbsttest mit rund 1170 Prüfungen. Geschrieben ist es in C# mit WPF (.NET Framework 4.8), ohne zusätzliche Pakete.

## Lizenz

MIT, siehe [LICENSE](LICENSE). Fremde Bestandteile stehen in [THIRD-PARTY.md](THIRD-PARTY.md). Das Projekt gehört nicht zum Hersteller des Pads.
