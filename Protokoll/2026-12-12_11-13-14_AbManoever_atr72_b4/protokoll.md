# Flugtest-Protokoll 2026-12-12_11-13-14

- Flugzeug: **ATR 72-600 Highline 01**
- Status: **ok**
- Start ab: Manoever (Referenz: `C:\Users\manfr\AppData\Local\Temp\ref_atr72`)
- Commit: `bd22d19` (geänderte Dateien: 211)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 2000, "SideMeters": 8000, "ClickAutoThrottle": false, "StartAltitudeFeet": 3000, "Grossflugzeug": true, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2234, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 8000, "RouteTimeoutSeconds": 1200, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Manoever 1 | 254.8 | 347.4 | 92.7 | ok |
| 2 | Manoever 2 | 347.4 | 434.8 | 87.3 | ok |

## Gesamtergebnis: 10 Richtwerte erfüllt, 0 Abweichungen


**Es ist noch was zu verbessern.**


## Manöver 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 3300.0 | ft |  |  |
| Starthöhe | 2999.58 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 63.57 | s |  |  |
| Höhen-Überschwingen | 9.13 | ft | ≤ 20 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 71.99 | s | erreicht | OK |
| Max. VS (Betrag) | 1422.64 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 49.26 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 173.31 | kt |  |  |
| Max. IAS | 189.46 | kt |  |  |
| Max. Nicklage | -1.72 | ° |  |  |
| Min. Nicklage | -6.66 | ° |  |  |
| Max. Querneigung | 0.28 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 15.54 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 8.63 | ft |  |  |
| Haltephase: max. VS (Betrag) | 150.36 | ft/min |  |  |
| Haltephase: VS Streuung | 58.26 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.1 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.46 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.03 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.25 | ° |  |  |

## Manöver 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 3000.0 | ft |  |  |
| Starthöhe | 3307.64 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 48.67 | s |  |  |
| Höhen-Überschwingen | 7.2 | ft | ≤ 20 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 66.75 | s | erreicht | OK |
| Max. VS (Betrag) | 1248.49 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 142.05 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 1.0 |  |  |  |
| Min. IAS | 175.08 | kt |  |  |
| Max. IAS | 187.33 | kt |  |  |
| Max. Nicklage | 1.76 | ° |  |  |
| Min. Nicklage | -3.17 | ° |  |  |
| Max. Querneigung | 0.46 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 25.96 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 9.19 | ft |  |  |
| Haltephase: max. VS (Betrag) | 211.01 | ft/min |  |  |
| Haltephase: VS Streuung | 69.76 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.21 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 1.63 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.04 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.09 | ° |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
