# Flugtest-Protokoll 2026-12-12_14-35-18

- Flugzeug: **ATR 72-600 Highline 01**
- Status: **ok**
- Start ab: Gelaende (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-12_14-13-52_AbFuenfeck_atr72_cd1`)
- Commit: `bd22d19` (geänderte Dateien: 219)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 2000, "SideMeters": 8000, "ClickAutoThrottle": false, "StartAltitudeFeet": 3000, "Grossflugzeug": true, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2234, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 8000, "RouteTimeoutSeconds": 1200, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Auto-Hoehe Bad Grund (600 s ab Versatz) | 5.8 | 606.1 | 600.4 | ok |

## Gesamtergebnis: 0 Richtwerte erfüllt, 0 Abweichungen


**Es ist noch was zu verbessern.**


## Gelände-Höhe

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 600.38 | s |  |  |
| Dauer nach Simulatoruhr | 600.39 | s |  |  |
| AGL-Sollwert (Boden unter dem Flugzeug + Abstand) | 1000.0 | ft |  |  |
| AGL-Abweichung Mittel | 618.73 | ft |  |  |
| AGL-Abweichung Streuung | 473.81 | ft |  |  |
| Max. Unterschreitung des Sollwerts | 457.2 | ft |  |  |
| Max. Überschreitung des Sollwerts | 1521.88 | ft |  |  |
| Min. AGL | 542.8 | ft |  |  |
| Max. AGL | 2521.88 | ft |  |  |
| Zeitanteil innerhalb ±200 ft | 21.62 | % |  |  |
| Geländehöhe min | 419.78 | ft |  |  |
| Geländehöhe max | 3425.49 | ft |  |  |
| Max. VS (Betrag) | 1816.68 | ft/min |  |  |
| Min. IAS | 178.45 | kt |  |  |
| Max. IAS | 222.52 | kt |  |  |
| Max. Querneigung | 0.33 | ° |  |  |
| Max. Kursabweichung zum Beginn | 0.16 | ° |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
