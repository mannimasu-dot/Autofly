# Flugtest-Protokoll 2026-12-11_15-16-39

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Gelaende (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-11_11-22-27_ad_lauf1`)
- Commit: `abdba68` (geänderte Dateien: 535)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 4000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2234, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 4000, "RouteTimeoutSeconds": 600, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Auto-Hoehe Bad Grund (420 s ab Versatz) | 5.1 | 425.3 | 420.2 | ok |

## Gesamtergebnis: 0 Richtwerte erfüllt, 0 Abweichungen


**Es ist noch was zu verbessern.**


## Gelände-Höhe

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 420.19 | s |  |  |
| Dauer nach Simulatoruhr | 420.19 | s |  |  |
| AGL-Sollwert (Boden unter dem Flugzeug + Abstand) | 1000.0 | ft |  |  |
| AGL-Abweichung Mittel | 259.13 | ft |  |  |
| AGL-Abweichung Streuung | 243.9 | ft |  |  |
| Max. Unterschreitung des Sollwerts | 280.73 | ft |  |  |
| Max. Überschreitung des Sollwerts | 622.31 | ft |  |  |
| Min. AGL | 719.27 | ft |  |  |
| Max. AGL | 1622.31 | ft |  |  |
| Zeitanteil innerhalb ±200 ft | 39.61 | % |  |  |
| Geländehöhe min | 1147.3 | ft |  |  |
| Geländehöhe max | 2577.86 | ft |  |  |
| Max. VS (Betrag) | 868.02 | ft/min |  |  |
| Min. IAS | 72.22 | kt |  |  |
| Max. IAS | 88.98 | kt |  |  |
| Max. Querneigung | 0.39 | ° |  |  |
| Max. Kursabweichung zum Beginn | 0.31 | ° |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
