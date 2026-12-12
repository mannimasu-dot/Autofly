# Flugtest-Protokoll 2026-12-11_12-02-16

- Flugzeug: **C172SP G1000 Passengers**
- Status: **abgebrochen: Bodenkontakt in Phase Auto-Hoehe Bad Grund (420 s ab Versatz) (Absturz?)**
- Start ab: Gelaende (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-11_11-22-27_ad_lauf1`)
- Commit: `abdba68` (geänderte Dateien: 528)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 4000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 4000, "RouteTimeoutSeconds": 600, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Auto-Hoehe Bad Grund (420 s ab Versatz) | 26.5 | 328.6 | 302.1 | abgebrochen |

## Gesamtergebnis: 0 Richtwerte erfüllt, 0 Abweichungen


**Es ist noch was zu verbessern.**


## Gelände-Höhe

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 302.05 | s |  |  |
| AGL-Sollwert (Datei-Gelände + Abstand) | 1000.0 | ft |  |  |
| AGL-Abweichung Mittel | -495.11 | ft |  |  |
| AGL-Abweichung Streuung | 214.88 | ft |  |  |
| Max. Unterschreitung des Sollwerts | 996.37 | ft |  |  |
| Max. Überschreitung des Sollwerts | 133.83 | ft |  |  |
| Min. AGL | 3.63 | ft |  |  |
| Max. AGL | 1133.83 | ft |  |  |
| Zeitanteil innerhalb ±200 ft | 6.41 | % |  |  |
| Geländehöhe min | 1229.89 | ft |  |  |
| Geländehöhe max | 2538.71 | ft |  |  |
| Max. VS (Betrag) | 1183.51 | ft/min |  |  |
| Min. IAS | 18.62 | kt |  |  |
| Max. IAS | 128.41 | kt |  |  |
| Max. Querneigung | 33.26 | ° |  |  |
| Max. Kursabweichung zum Beginn | 32.27 | ° |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
