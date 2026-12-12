# Flugtest-Protokoll 2026-12-06_14-32-02

- Flugzeug: **Optica: Passengers**
- Status: **abgebrochen: Flug fuer die Landevorbereitung nicht stabil**
- Start ab: Start
- Commit: `abdba68` (geänderte Dateien: 217)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": true, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": true, "OhneFuenfeck": true, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 2000 ft | 4.1 | 180.9 | 176.8 | ok |
| 2 | Manoever 1 | 181.0 | 295.7 | 114.7 | ok |
| 3 | Manoever 2 | 295.7 | 384.0 | 88.3 | ok |
| 4 | Manoever 3 | 384.0 | 473.9 | 89.9 | ok |
| 5 | Manoever 4 | 473.9 | 591.0 | 117.1 | ok |
| 6 | Manoever 5 | 591.0 | 718.0 | 127.0 | ok |
| 7 | Manoever 6 | 718.0 | 863.4 | 145.4 | ok |
| 8 | Landevorbereitung AP/ATT/LVL | 863.4 | 1317.1 | 453.7 | abgebrochen |

## Gesamtergebnis: 40 Richtwerte erfüllt, 0 Abweichungen


**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 176.78 | s |  |  |
| Rollbeginn nach Klick | 10.36 | s |  |  |
| IAS beim Abheben | 61.83 | kt |  |  |
| Rollzeit bis Abheben | 12.44 | s |  |  |
| Rollstrecke bis Abheben | 286.48 | m |  |  |
| Nicklage beim Abheben | -2.04 | ° |  |  |
| Max. Abweichung von der Mittellinie | 1.08 | m | ≤ 5 m | OK |
| Max. Kursabweichung beim Rollen | 0.61 | ° | ≤ 5° | OK |
| Zeit Abheben bis 200 ft AGL | 10.42 | s |  |  |
| Größtes Absacken im Steigflug | 1.25 | ft | ≤ 50 ft | OK |
| Min. VS im Steigflug | -24.34 | ft/min |  |  |
| Max. VS im Steigflug | 1772.75 | ft/min |  |  |
| Max. Nicklage | -0.13 | ° |  |  |
| Min. Nicklage | -18.59 | ° |  |  |
| Min. IAS in der Luft | 51.87 | kt |  |  |
| Max. IAS in der Luft | 97.73 | kt |  |  |
| Max. Querneigung | 1.62 | ° | ≤ 35° | OK |
| Überschwingen über 2000 ft | 0.4 | ft | ≤ 75 ft | OK |
| Zeit bis 2000 ft (±50 ft) | 159.27 | s |  |  |
| 2000 ft stabil erreicht | 1 |  | ja | OK |

## Manöver 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 1000.0 | ft |  |  |
| Starthöhe | 2000.49 | ft |  |  |
| Zielkurs | 60.0 | ° |  |  |
| Kurs zu Beginn | 254.09 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 65.52 | s |  |  |
| Höhen-Überschwingen | 8.71 | ft | ≤ 50 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 94.02 | s | erreicht | OK |
| Max. VS (Betrag) | 1013.35 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 192.6 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 1.0 |  |  |  |
| Min. IAS | 94.22 | kt |  |  |
| Max. IAS | 109.69 | kt |  |  |
| Max. Nicklage | 4.49 | ° |  |  |
| Min. Nicklage | -2.03 | ° |  |  |
| Max. Querneigung | 20.11 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 65.83 | s |  |  |
| Kurs-Überschwingen | 0.84 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 8.71 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 4.31 | ft |  |  |
| Haltephase: max. VS (Betrag) | 119.12 | ft/min |  |  |
| Haltephase: VS Streuung | 46.63 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.89 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.4 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.27 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.43 | ° |  |  |

## Manöver 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 1500.0 | ft |  |  |
| Starthöhe | 1006.14 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 38.11 | s |  |  |
| Höhen-Überschwingen | 12.42 | ft | ≤ 25 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 67.7 | s | erreicht | OK |
| Max. VS (Betrag) | 958.73 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 137.95 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 3.0 |  |  |  |
| Min. IAS | 82.29 | kt |  |  |
| Max. IAS | 102.25 | kt |  |  |
| Max. Nicklage | 0.85 | ° |  |  |
| Min. Nicklage | -7.96 | ° |  |  |
| Max. Querneigung | 1.06 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 3.78 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.21 | ft |  |  |
| Haltephase: max. VS (Betrag) | 130.57 | ft/min |  |  |
| Haltephase: VS Streuung | 53.71 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.75 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.43 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.27 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.59 | ° |  |  |

## Manöver 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 1500.25 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 60.32 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 39.63 | s |  |  |
| Höhen-Überschwingen | 12.29 | ft | ≤ 25 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 69.17 | s | erreicht | OK |
| Max. VS (Betrag) | 997.36 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 132.71 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 84.48 | kt |  |  |
| Max. IAS | 102.29 | kt |  |  |
| Max. Nicklage | 0.1 | ° |  |  |
| Min. Nicklage | -7.85 | ° |  |  |
| Max. Querneigung | 18.99 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 60.55 | s |  |  |
| Kurs-Überschwingen | 0.15 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 10.47 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.69 | ft |  |  |
| Haltephase: max. VS (Betrag) | 64.94 | ft/min |  |  |
| Haltephase: VS Streuung | 23.35 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.61 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.12 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.19 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.2 | ° |  |  |

## Manöver 4

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 3000.0 | ft |  |  |
| Starthöhe | 2005.13 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 68.45 | s |  |  |
| Höhen-Überschwingen | 13.86 | ft | ≤ 50 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 96.48 | s | erreicht | OK |
| Max. VS (Betrag) | 1019.08 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 186.8 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 1.0 |  |  |  |
| Min. IAS | 76.13 | kt |  |  |
| Max. IAS | 101.14 | kt |  |  |
| Max. Nicklage | 0.74 | ° |  |  |
| Min. Nicklage | -8.73 | ° |  |  |
| Max. Querneigung | 0.98 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 13.86 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 5.33 | ft |  |  |
| Haltephase: max. VS (Betrag) | 192.2 | ft/min |  |  |
| Haltephase: VS Streuung | 74.45 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.59 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 1.05 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.33 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.58 | ° |  |  |

## Manöver 5

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 2999.11 | ft |  |  |
| Zielkurs | 0.0 | ° |  |  |
| Kurs zu Beginn | 180.6 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 64.45 | s |  |  |
| Höhen-Überschwingen | 12.25 | ft | ≤ 50 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 106.39 | s | erreicht | OK |
| Max. VS (Betrag) | 1398.46 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 171.15 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 3.0 |  |  |  |
| Min. IAS | 94.19 | kt |  |  |
| Max. IAS | 109.36 | kt |  |  |
| Max. Nicklage | 7.05 | ° |  |  |
| Min. Nicklage | -2.13 | ° |  |  |
| Max. Querneigung | 20.18 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 83.09 | s |  |  |
| Kurs-Überschwingen | 1.25 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 8.56 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 3.96 | ft |  |  |
| Haltephase: max. VS (Betrag) | 94.72 | ft/min |  |  |
| Haltephase: VS Streuung | 31.09 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 1.25 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.61 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.21 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.27 | ° |  |  |

## Manöver 6

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 500.0 | ft |  |  |
| Starthöhe | 2008.37 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 1.25 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 95.69 | s |  |  |
| Höhen-Überschwingen | 6.42 | ft | ≤ 75 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 124.69 | s | erreicht | OK |
| Max. VS (Betrag) | 1100.9 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 244.24 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 92.97 | kt |  |  |
| Max. IAS | 110.3 | kt |  |  |
| Max. Nicklage | 5.48 | ° |  |  |
| Min. Nicklage | -1.75 | ° |  |  |
| Max. Querneigung | 19.86 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 80.63 | s |  |  |
| Kurs-Überschwingen | 0.61 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 6.42 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 0.98 | ft |  |  |
| Haltephase: max. VS (Betrag) | 68.54 | ft/min |  |  |
| Haltephase: VS Streuung | 18.58 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.45 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.63 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.12 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.12 | ° |  |  |

## Landevorbereitung AP/ATT/LVL

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Beobachtungsdauer | 453.72 | s |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
