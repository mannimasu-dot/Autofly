# Flugtest-Protokoll 2026-12-10_11-45-03

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Manoever (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-10_11-11-05_ap_neu1`)
- Commit: `abdba68` (geänderte Dateien: 508)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Manoever 1 | 142.8 | 358.2 | 215.4 | ok |
| 2 | Manoever 2 | 358.2 | 475.5 | 117.3 | ok |

## Gesamtergebnis: 11 Richtwerte erfüllt, 0 Abweichungen


**Es ist noch was zu verbessern.**


## Manöver 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 1000.0 | ft |  |  |
| Starthöhe | 2999.24 | ft |  |  |
| Zielkurs | 60.0 | ° |  |  |
| Kurs zu Beginn | 264.1 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 143.19 | s |  |  |
| Höhen-Überschwingen | 7.81 | ft | ≤ 100 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 194.67 | s | erreicht | OK |
| Max. VS (Betrag) | 997.81 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 268.81 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 68.79 | kt |  |  |
| Max. IAS | 81.7 | kt |  |  |
| Max. Nicklage | 2.97 | ° |  |  |
| Min. Nicklage | -8.22 | ° |  |  |
| Max. Querneigung | 28.7 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 27.3 | s |  |  |
| Kurs-Überschwingen | 0.75 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 7.81 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.85 | ft |  |  |
| Haltephase: max. VS (Betrag) | 88.4 | ft/min |  |  |
| Haltephase: VS Streuung | 39.51 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.25 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 1.51 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.06 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 1.35 | ° |  |  |

## Manöver 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 1500.0 | ft |  |  |
| Starthöhe | 995.51 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 74.93 | s |  |  |
| Höhen-Überschwingen | 10.13 | ft | ≤ 25 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 96.59 | s | erreicht | OK |
| Max. VS (Betrag) | 1033.9 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 162.69 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 1.0 |  |  |  |
| Min. IAS | 68.41 | kt |  |  |
| Max. IAS | 86.04 | kt |  |  |
| Max. Nicklage | -0.41 | ° |  |  |
| Min. Nicklage | -11.83 | ° |  |  |
| Max. Querneigung | 0.39 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 16.68 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 7.08 | ft |  |  |
| Haltephase: max. VS (Betrag) | 289.82 | ft/min |  |  |
| Haltephase: VS Streuung | 124.32 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.25 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 1.69 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.48 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 1.5 | ° |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
