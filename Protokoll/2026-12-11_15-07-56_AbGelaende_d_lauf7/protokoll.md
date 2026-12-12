# Flugtest-Protokoll 2026-12-11_15-07-56

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Gelaende (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-11_11-22-27_ad_lauf1`)
- Commit: `abdba68` (geänderte Dateien: 534)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 4000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2234, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 4000, "RouteTimeoutSeconds": 600, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Auto-Hoehe Bad Grund (420 s ab Versatz) | 5.7 | 425.8 | 420.1 | ok |

## Gesamtergebnis: 0 Richtwerte erfüllt, 0 Abweichungen


**Es ist noch was zu verbessern.**


## Gelände-Höhe

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 420.08 | s |  |  |
| Dauer nach Simulatoruhr | 420.08 | s |  |  |
| AGL-Sollwert (Boden unter dem Flugzeug + Abstand) | 1000.0 | ft |  |  |
| AGL-Abweichung Mittel | 262.23 | ft |  |  |
| AGL-Abweichung Streuung | 239.56 | ft |  |  |
| Max. Unterschreitung des Sollwerts | 290.65 | ft |  |  |
| Max. Überschreitung des Sollwerts | 645.14 | ft |  |  |
| Min. AGL | 709.35 | ft |  |  |
| Max. AGL | 1645.14 | ft |  |  |
| Zeitanteil innerhalb ±200 ft | 39.19 | % |  |  |
| Geländehöhe min | 1128.13 | ft |  |  |
| Geländehöhe max | 2556.04 | ft |  |  |
| Max. VS (Betrag) | 990.45 | ft/min |  |  |
| Min. IAS | 71.98 | kt |  |  |
| Max. IAS | 90.34 | kt |  |  |
| Max. Querneigung | 0.39 | ° |  |  |
| Max. Kursabweichung zum Beginn | 0.23 | ° |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
