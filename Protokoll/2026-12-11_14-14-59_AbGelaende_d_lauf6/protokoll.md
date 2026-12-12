# Flugtest-Protokoll 2026-12-11_14-14-59

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Gelaende (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-11_11-22-27_ad_lauf1`)
- Commit: `abdba68` (geänderte Dateien: 532)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 4000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2234, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 4000, "RouteTimeoutSeconds": 600, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Auto-Hoehe Bad Grund (420 s ab Versatz) | 5.5 | 425.9 | 420.4 | ok |

## Gesamtergebnis: 0 Richtwerte erfüllt, 0 Abweichungen


**Es ist noch was zu verbessern.**


## Gelände-Höhe

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 420.36 | s |  |  |
| Dauer nach Simulatoruhr | 420.36 | s |  |  |
| AGL-Sollwert (Datei-Gelände + Abstand) | 1000.0 | ft |  |  |
| AGL-Abweichung Mittel | 742.8 | ft |  |  |
| AGL-Abweichung Streuung | 458.97 | ft |  |  |
| Max. Unterschreitung des Sollwerts | 318.82 | ft |  |  |
| Max. Überschreitung des Sollwerts | 1467.89 | ft |  |  |
| Min. AGL | 681.18 | ft |  |  |
| Max. AGL | 2467.89 | ft |  |  |
| Zeitanteil innerhalb ±200 ft | 15.65 | % |  |  |
| Geländehöhe min | 1144.19 | ft |  |  |
| Geländehöhe max | 2627.51 | ft |  |  |
| Max. VS (Betrag) | 916.1 | ft/min |  |  |
| Min. IAS | 76.56 | kt |  |  |
| Max. IAS | 88.11 | kt |  |  |
| Max. Querneigung | 0.42 | ° |  |  |
| Max. Kursabweichung zum Beginn | 0.25 | ° |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
