# Flugtest-Protokoll 2026-12-10_11-53-23

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Manoever (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-10_11-11-05_ap_neu1`)
- Commit: `abdba68` (geänderte Dateien: 509)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Manoever 1 | 146.2 | 354.9 | 208.8 | ok |
| 2 | Manoever 2 | 354.9 | 494.2 | 139.2 | ok |

## Gesamtergebnis: 11 Richtwerte erfüllt, 0 Abweichungen


**Es ist noch was zu verbessern.**


## Manöver 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 1000.0 | ft |  |  |
| Starthöhe | 2996.27 | ft |  |  |
| Zielkurs | 60.0 | ° |  |  |
| Kurs zu Beginn | 264.11 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 146.08 | s |  |  |
| Höhen-Überschwingen | 13.07 | ft | ≤ 100 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 188.1 | s | erreicht | OK |
| Max. VS (Betrag) | 989.29 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 276.86 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 69.78 | kt |  |  |
| Max. IAS | 82.9 | kt |  |  |
| Max. Nicklage | 0.95 | ° |  |  |
| Min. Nicklage | -6.09 | ° |  |  |
| Max. Querneigung | 28.69 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 27.77 | s |  |  |
| Kurs-Überschwingen | 0.6 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 13.07 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 8.38 | ft |  |  |
| Haltephase: max. VS (Betrag) | 219.36 | ft/min |  |  |
| Haltephase: VS Streuung | 93.65 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.24 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 2.54 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.16 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 1.3 | ° |  |  |

## Manöver 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 1500.0 | ft |  |  |
| Starthöhe | 990.71 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 43.98 | s |  |  |
| Höhen-Überschwingen | 22.28 | ft | ≤ 25 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 118.56 | s | erreicht | OK |
| Max. VS (Betrag) | 959.59 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 114.8 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 3.0 |  |  |  |
| Min. IAS | 70.74 | kt |  |  |
| Max. IAS | 87.08 | kt |  |  |
| Max. Nicklage | -1.13 | ° |  |  |
| Min. Nicklage | -9.52 | ° |  |  |
| Max. Querneigung | 0.75 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 18.19 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 3.47 | ft |  |  |
| Haltephase: max. VS (Betrag) | 108.94 | ft/min |  |  |
| Haltephase: VS Streuung | 57.05 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.21 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 2.14 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.14 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 1.24 | ° |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
