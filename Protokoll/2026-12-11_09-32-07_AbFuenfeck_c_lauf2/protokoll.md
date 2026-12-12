# Flugtest-Protokoll 2026-12-11_09-32-07

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Fuenfeck (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-11_08-41-22_ac_lauf1`)
- Commit: `abdba68` (geänderte Dateien: 526)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 4000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 4000, "RouteTimeoutSeconds": 600, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Wegpunktfolge | 333.5 | 649.6 | 316.1 | ok |

## Gesamtergebnis: 0 Richtwerte erfüllt, 0 Abweichungen


**Es ist noch was zu verbessern.**


## Wegpunktfolge

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 316.09 | s |  |  |
| Wegpunkte passiert | 5 | von 5 |  |  |
| WP1: kleinster Abstand | 380.57 | m |  |  |
| WP1: Höhenfehler beim Passieren (Soll 2296.7191601049867 ft) | -16.1 | ft |  |  |
| WP2: kleinster Abstand | 470.4 | m |  |  |
| WP2: Höhenfehler beim Passieren (Soll 2000 ft) | 10.53 | ft |  |  |
| WP3: kleinster Abstand | 566.09 | m |  |  |
| WP3: Höhenfehler beim Passieren (Soll 2296.7191601049867 ft) | -12.59 | ft |  |  |
| WP4: kleinster Abstand | 261.77 | m |  |  |
| WP4: Höhenfehler beim Passieren (Soll 2650 ft) | -111.44 | ft |  |  |
| WP5: kleinster Abstand | 3.26 | m |  |  |
| WP5: Höhenfehler beim Passieren (Soll 3003.2808398950133 ft) | -127.84 | ft |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
