<div align="center">

<img src="docs/pad.jpg" alt="Makropad mit drei Tasten, Drehknopf und Display" width="900">

# LAG|ZERØ Pad Studio

**Windows-Programm für ein günstiges Makropad mit 3 Tasten, Drehknopf und Display.**<br>
Tasten belegen, eigene Bilder aufs Display laden, LEDs zur Musik tanzen lassen.

[**Herunterladen**](../../releases/latest) · [Kürzel am Pad](#kürzel-am-pad) · [Firmware aufspielen](#firmware-aufspielen) · [Firmware-Quellcode](https://github.com/ademtasdemir-dev/lagzero-pad-firmware)

</div>

## Was es kann

- **Tasten belegen:** Tastenkombinationen und Makros, F1 bis F24, Text, Programme und Webseiten, Medien, Maus, Windows-Funktionen. Jede Taste kann kurz, doppelt und lang etwas anderes.
- **8 Profile**, umschaltbar direkt am Pad oder automatisch je nach Programm.
- **Display:** bis zu 13 eigene Bilder, Diashow, Uhr, Lautstärke und eine Live-Visualisierung der Musik.
- **LEDs:** 7 Effekte, eigene Farben, weicher Farbwechsel, Musik-Modus.
- **Lautstärke in 1-, 2-, 5- oder 10-%-Schritten**, einstellbar direkt am gezeigten Drehknopf.
- **Läuft im Pad:** Tasten, Medien, Profile, Bilder und LED-Effekte sind im Pad gespeichert und gehen an jedem PC, auch ohne das Programm.
- **Deutsch, Türkisch und Englisch.**

![Sechs Display-Anzeigen: Belegung, Profilmenü, Audio-Tasten, Live-Visualisierung, Uhr, eigene Bilder](docs/anzeigen.jpg)

## Kürzel am Pad

| | So geht’s |
| --- | --- |
| <img src="docs/tasten.jpg" width="330" alt="Pad mit markierten Tasten 1, 2, 3 und Drehknopf"> | **Tasten und Knopf**<br><br>• Taste 1, 2, 3: machen, was im Profil belegt ist<br>• Tasten doppelt drücken oder halten: eigene Belegung möglich<br>• Knopf einmal drücken: frei belegbar<br>• Knopf drehen: frei belegbar, meist Lautstärke |
| <img src="docs/profilmenue.jpg" width="330" alt="Profilmenü: Pfeil links, OK, Pfeil rechts"> | **Profil wechseln: Doppelklick auf den Knopf**<br><br>• Taste 1: ein Profil zurück<br>• Taste 3: ein Profil weiter (Drehen geht auch)<br>• Taste 2 oder Knopf: OK<br>• Nach 5 Sekunden ohne Eingabe gilt das angezeigte Profil |
| <img src="docs/audio.jpg" width="330" alt="Audio-Tasten: zurück, Play/Pause, weiter"> | **Musik steuern: Knopf gedrückt halten**<br><br>• Taste 1: voriger Titel<br>• Taste 2: Play / Pause<br>• Taste 3: nächster Titel<br>• Drehen: leiser / lauter<br>• Loslassen: zurück im eigenen Profil |
| <img src="docs/rettung.jpg" width="330" alt="Taste 1 und 3 halten und das Kabel einstecken"> | **Rettung, falls nichts mehr geht**<br><br>1. USB-Kabel abziehen<br>2. Taste 1 und 3 gedrückt halten<br>3. Kabel einstecken, noch 2 Sekunden halten<br>4. In Pad Studio unter „Pad“ die Firmware neu aufspielen |

Profilmenü und Audio-Tasten lassen sich in Pad Studio abschalten. Dann sind Doppelklick und Halten am Knopf frei belegbar.

## So sieht das Programm aus

![Belegung: links das Pad, rechts die Aktion der gewählten Taste](docs/app-belegung.png)

| LEDs | Kürzel |
| --- | --- |
| ![LED-Einstellungen](docs/app-leds.png) | ![Seite mit den Kürzeln](docs/app-kuerzel.png) |

## Loslegen

1. Unter [Releases](../../releases/latest) die Datei `LAGZERO-Pad-Studio.exe` laden und starten. Eine Installation ist nicht nötig, Windows 10 oder 11 reicht.
2. Meldet sich der Windows-Schutz (das Programm hat kein gekauftes Zertifikat): „Weitere Informationen“, dann „Trotzdem ausführen“.
3. Pad anstecken und [einmalig die Firmware aufspielen](#firmware-aufspielen).
4. Unter „Belegung“ eine Taste anklicken und auswählen, was passieren soll. „Speichern“ überträgt alles, prüft es und zeigt das Profil auf dem Pad.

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

## Wann muss das Programm laufen?

| Ohne Programm | Nur mit Programm im Hintergrund |
| --- | --- |
| Tasten und Kombinationen, F1 bis F24 | Text einfügen, Makros mit mehreren Schritten |
| Medien, Lautstärke, Maus | Programme und Webseiten öffnen, Spotify starten |
| Profile, Bilder, LED-Effekte | LEDs zur Musik, Live-Visualisierung |
| Uhr, nachdem sie einmal gestellt wurde (bis das Kabel gezogen wird) | Lautstärke einzelner Programme, automatischer Profilwechsel |

Im Hintergrund braucht Pad Studio etwa 16 bis 18 MB Arbeitsspeicher. Es nimmt keinen Ton auf und schickt nichts ins Internet.

## Selbst bauen

Mit dem [.NET SDK](https://dotnet.microsoft.com/download) unter Windows:

```powershell
dotnet build -c Release
.\test.ps1
```

`test.ps1` baut das Programm und startet den Selbsttest mit rund 490 Prüfungen. Geschrieben ist es in C# mit WPF (.NET Framework 4.8), ohne zusätzliche Pakete.

## Lizenz

MIT, siehe [LICENSE](LICENSE). Fremde Bestandteile stehen in [THIRD-PARTY.md](THIRD-PARTY.md). Das Projekt gehört nicht zum Hersteller des Pads.
