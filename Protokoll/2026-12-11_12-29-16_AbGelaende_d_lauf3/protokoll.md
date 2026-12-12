# Flugtest-Protokoll 2026-12-11_12-29-16

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Gelaende (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-11_11-22-27_ad_lauf1`)
- Commit: `abdba68` (geänderte Dateien: 529)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 4000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 4000, "RouteTimeoutSeconds": 600, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Auto-Hoehe Bad Grund (420 s ab Versatz) | 29.1 | 449.6 | 420.5 | ok |

## Gesamtergebnis: 0 Richtwerte erfüllt, 0 Abweichungen


**Es ist noch was zu verbessern.**


## Gelände-Höhe

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 420.46 | s |  |  |
| Dauer nach Simulatoruhr | 420.46 | s |  |  |
| AGL-Sollwert (Datei-Gelände + Abstand) | 1000.0 | ft |  |  |
| AGL-Abweichung Mittel | 19.16 | ft |  |  |
| AGL-Abweichung Streuung | 259.88 | ft |  |  |
| Max. Unterschreitung des Sollwerts | 825.98 | ft |  |  |
| Max. Überschreitung des Sollwerts | 566.24 | ft |  |  |
| Min. AGL | 174.02 | ft |  |  |
| Max. AGL | 1566.24 | ft |  |  |
| Zeitanteil innerhalb ±200 ft | 55.76 | % |  |  |
| Geländehöhe min | 1212.75 | ft |  |  |
| Geländehöhe max | 3447.36 | ft |  |  |
| Max. VS (Betrag) | 634.3 | ft/min |  |  |
| Min. IAS | 109.0 | kt |  |  |
| Max. IAS | 112.4 | kt |  |  |
| Max. Querneigung | 0.41 | ° |  |  |
| Max. Kursabweichung zum Beginn | 0.17 | ° |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
