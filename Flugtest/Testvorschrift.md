# AutoFly – Standard-Flugtest (verbindlich für alle Flugzeuge)

Diese Vorschrift gilt für **jedes** Flugzeug und **jede** Änderung an Start-, Höhen-, Kurs-, Routen-,
Gelände- oder Landeregelung. Es gibt genau **einen** durchgehenden Test ohne Neustart und ohne
Nutzereingriff. Teiltests (nur Start, nur Landung usw.) dienen der Fehlersuche und ersetzen den
Standard-Flugtest nicht. Vor einer Abnahme wird immer der vollständige Ablauf geflogen.

## Aufruf

```powershell
powershell -ExecutionPolicy Bypass -File Flugtest\Flugtest.ps1            # baut, startet, fliegt, protokolliert
powershell -ExecutionPolicy Bypass -File Flugtest\Flugtest.ps1 -SkipBuild  # ohne Neubau
python Flugtest\Vergleich.py                                               # letzte zwei Protokolle vergleichen
```

Voraussetzungen: MSFS 2024 läuft, das zu testende Flugzeug steht startbereit auf der Bahn
(`probe reset` setzt es zurück, `probe repair` behebt Simulatorschäden). Während des Tests darf der
Nutzer Maus und Tastatur nicht benutzen (UI-Automation und SendKeys).

## Ablauf (immer in dieser Reihenfolge, ohne Neustart)

| Nr. | Phase | Vorgabe | Ende |
|-----|-------|---------|------|
| 1 | Start | „Auto-Start“; bei Übergabe (200 ft AGL) Zielhöhe 1500 ft | 1500 ft ±50 ft, \|VS\| ≤ 150 ft/min für 10 s |
| 2.1 | Manöver | 1000 ft / Kurs 60° | Höhe ±30 ft, \|VS\| ≤ 100, Kurs ±3° für 8 s, danach 20 s Haltephase |
| 2.2 | Manöver | 1500 ft | wie oben |
| 2.3 | Manöver | 2000 ft / Kurs 180° | wie oben |
| 2.4 | Manöver | 3000 ft | wie oben |
| 2.5 | Manöver | 2000 ft / Kurs 0° | wie oben |
| 2.6 | Manöver | 500 ft / Kurs 180° | wie oben |
| 3 | Fünfeck-Route | 5 Wegpunkte, regelmäßiges Fünfeck, 10 km Kantenlänge, Höhen 1500/2000/1200/2500/1800 ft; erster Punkt 10 km voraus; Route laden und „folgen“ | fünfter Wegpunkt passiert (≤ 500 m) oder 900 s |
| 4 | Gelände-Höhe | Versetzen über den Harz (51,84° N / 9,95° E, 3000 ft), „Auto-Höhe“ einschalten, Kurs 90° (über den Brocken), 10 Minuten. Die Küste ist für die Geländeregelung ungeeignet. | 600 s Simulatorzeit |
| 5 | Landung | „Auto-Landung“, nächster Flugplatz mit Landebahn ≥ 1000 m | Stillstand (GS < 3 kt, 10 s) oder 1500 s |

Der Höhenmesser-/Kurs-Sollwert wird immer über die Eingabefelder der Anwendung gesetzt, so wie es
der Nutzer tut. Nur die Testparameter (Aufruf-Schalter) dürfen je Flugzeug angepasst werden, nicht die
Manöverfolge.

## Wiederholung ab einer Phase (Absturz, Abbruch, Regleränderung)

Wenn ein Test wiederholt werden muss (z. B. Absturz bei der Landung), startet der nächste Test **nicht
komplett von vorn**, sondern in der betroffenen Phase, bei der Landung also im Landeanflug:

```powershell
powershell -ExecutionPolicy Bypass -File Flugtest\Flugtest.ps1 -Ab Landung
powershell -ExecutionPolicy Bypass -File Flugtest\Flugtest.ps1 -Ab Landung -Referenz Protokoll\2026-11-30_10-45-12
```

`-Ab` kennt `Start` (Standard), `Manoever`, `Fuenfeck`, `Gelaende`, `Landung`. Das Skript

1. repariert den Simulator (`probe repair`) und setzt das Flugzeug zurück,
2. setzt es mit `probe air` fliegend in den Zustand zu Beginn der Phase (Position, Höhe, Kurs, IAS,
   Schub, Trimmung; Fahrwerk eingefahren, Klappen 0), der im Referenzprotokoll (`phasen.json`, `snap`)
   steht; ohne `-Referenz` ist das das neueste Protokoll mit dieser Phase,
3. schaltet bei Bedarf Autopilot (AP/ALT/HDG/LVL) und Schubregelung ein und fährt mit der Phase fort,
4. wählt bei `-Ab Landung` denselben Flugplatz wie im Referenzlauf, damit die Läufe vergleichbar sind.

Das Protokoll heißt dann `…_AbLandung` und enthält nur die geflogenen Phasen. Dieselben Kennzahlen
lassen sich mit `Vergleich.py` gegen den Vollauf vergleichen. Für die Abnahme einer Änderung wird
zusätzlich einmal der vollständige Standard-Flugtest geflogen.

## Protokoll

Jeder Lauf legt einen Ordner `Protokoll\JJJJ-MM-TT_HH-MM-SS[_Zusatz]\` an:

| Datei | Inhalt |
|-------|--------|
| `protokoll.md` | Kennzahlen je Phase mit Richtwert und Bewertung, Phasenübersicht |
| `kennzahlen.json` | alle Kennzahlen flach, Grundlage für `Vergleich.py` |
| `flugdaten.csv` | alle Telemetriedaten des gesamten Flugs (ca. 18 Zeilen/s) |
| `phasen\NN_name.csv` | Telemetrie je Phase |
| `phasen.json` | Phasen, Sollwerte, Zeitpunkte, Wegpunkte, Testparameter, Commit |
| `diagramm.svg` | Höhe, IAS und VS über der Zeit mit Phasengrenzen |
| `fuenfeck.json` | die tatsächlich geflogene Route |
| `app-debug.log` | Debug-Ausgaben von AutoFly (Profil, Autostart, AutoLand) |
| `ablauf.log` | Ablaufprotokoll des Testskripts |

Protokolle werden nicht überschrieben und nicht nachträglich verändert. Zum Vergleich zweier Läufe
dient `python Flugtest\Vergleich.py [Ordner_A Ordner_B]` (Standard: die zwei neuesten Läufe). Das
Ergebnis steht als `Vergleich_A_vs_B.md` in `Protokoll\`.

## Richtwerte (Bewertung im Protokoll)

| Kennzahl | Richtwert |
|----------|-----------|
| Höhe halten (Haltephase) | max. Abweichung ≤ 30 ft |
| Höhen-Überschwingen | ≤ 5 % der Höhenänderung, mindestens 20 ft |
| Kurs halten (Haltephase) | max. Abweichung ≤ 3° |
| Kurs-Überschwingen | ≤ 10° |
| Querneigung | ≤ 35° |
| Wegpunkte | alle 5 mit ≤ 500 m passiert |
| Gelände-Höhe | max. Abweichung der AGL vom Sollwert ≤ 200 ft |
| Aufsetzen | Sinkrate ≤ 300 ft/min, kein Prellen, Stillstand erreicht |

Die Richtwerte sind kein Abbruchkriterium der Regelung, sondern dienen dem Vergleich der Läufe.

## Regeln für Änderungen und Auswertung

- Auswertung immer zuerst anhand des vollständigen Protokolls; keine Wiederholung eines Tests ohne
  Begründung, welche Daten fehlen.
- Ein Lauf ist **ungültig**, wenn der Start nicht ausgelöst wurde (Telemetrie, Klick zu früh) oder der
  Simulator beschädigt war. Er wird wiederholt und im Protokoll als abgebrochen gekennzeichnet.
- Neue Flugzeuge: Testlauf durchführen, `aircraft-speeds.csv` (Projektordner, wird mit der EXE
  kopiert) um eine Zeile ergänzen (VNO, VNE/VMO, VFE, bei Einziehfahrwerk VLO) und das Protokoll als Referenz behalten.
- Änderungen an Reglern werden mit dem Protokoll des Vorlaufs verglichen. C172 und C152 dürfen nicht
  schlechter werden.
