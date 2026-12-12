# Flugtest-Protokoll 2026-12-06_09-41-30

- Flugzeug: **ATR 72-600 Highline 01**
- Status: **abgebrochen: Der Prozess kann nicht auf die Datei "C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-06_09-41-30_atr72_600_highline_kalibriert\phasen.json" zugreifen, da sie von einem anderen Prozess verwendet wird.**
- Start ab: Start
- Commit: `abdba68` (geänderte Dateien: 203)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 2000, "SideMeters": 25000, "ClickAutoThrottle": true, "StartAltitudeFeet": 5000, "Grossflugzeug": true, "OhneGelaende": true, "OhneFuenfeck": true, "TerrainStartAltFeet": 3000, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 25000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 5000 ft | 4.0 | 356.7 | 352.6 | ok |
| 2 | Manoever 1 | 356.8 | 528.4 | 171.6 | ok |
| 3 | Manoever 2 | 528.4 | 986.9 | 458.5 | ok |
| 4 | Manoever 3 | 986.9 | 1322.8 | 335.9 | ok |
| 5 | Manoever 4 | 1322.8 | 1681.9 | 359.1 | ok |
| 6 | Manoever 5 | 1681.9 | 1920.8 | 238.9 | ok |
| 7 | Manoever 6 | 1920.8 | 1920.8 | 0.0 | abgebrochen |

## Gesamtergebnis: 34 Richtwerte erfüllt, 0 Abweichungen


**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 352.62 | s |  |  |
| Rollbeginn nach Klick | 5.88 | s |  |  |
| IAS beim Abheben | 116.21 | kt |  |  |
| Rollzeit bis Abheben | 20.14 | s |  |  |
| Rollstrecke bis Abheben | 681.4 | m |  |  |
| Nicklage beim Abheben | -6.44 | ° |  |  |
| Max. Abweichung von der Mittellinie | 1.14 | m | ≤ 5 m | OK |
| Max. Kursabweichung beim Rollen | 0.14 | ° | ≤ 5° | OK |
| Zeit Abheben bis 200 ft AGL | 8.62 | s |  |  |
| Größtes Absacken im Steigflug | 6.52 | ft | ≤ 50 ft | OK |
| Min. VS im Steigflug | -57.94 | ft/min |  |  |
| Max. VS im Steigflug | 2690.03 | ft/min |  |  |
| Max. Nicklage | -0.37 | ° |  |  |
| Min. Nicklage | -17.12 | ° |  |  |
| Min. IAS in der Luft | 128.74 | kt |  |  |
| Max. IAS in der Luft | 245.39 | kt |  |  |
| Max. Querneigung | 2.01 | ° | ≤ 35° | OK |
| Überschwingen über 5000 ft | 0.0 | ft | ≤ 75 ft | OK |
| Zeit bis 5000 ft (±50 ft) | 332.09 | s |  |  |
| 5000 ft stabil erreicht | 1 |  | ja | OK |

## Manöver 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 3000.0 | ft |  |  |
| Starthöhe | 4987.33 | ft |  |  |
| Zielkurs | 60.0 | ° |  |  |
| Kurs zu Beginn | 74.02 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 121.52 | s |  |  |
| Höhen-Überschwingen | 4.98 | ft | ≤ 99 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 150.93 | s | erreicht | OK |
| Max. VS (Betrag) | 1037.64 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 326.62 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 227.94 | kt |  |  |
| Max. IAS | 246.35 | kt |  |  |
| Max. Nicklage | 2.03 | ° |  |  |
| Min. Nicklage | -0.54 | ° |  |  |
| Max. Querneigung | 15.8 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 15.31 | s |  |  |
| Kurs-Überschwingen | 0.36 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 4.98 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.0 | ft |  |  |
| Haltephase: max. VS (Betrag) | 69.01 | ft/min |  |  |
| Haltephase: VS Streuung | 26.76 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.12 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.59 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.04 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.12 | ° |  |  |

## Manöver 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 9500.0 | ft |  |  |
| Starthöhe | 2999.05 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 376.28 | s |  |  |
| Höhen-Überschwingen | 6.58 | ft | ≤ 325 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 437.79 | s | erreicht | OK |
| Max. VS (Betrag) | 1022.6 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 458.33 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 1.0 |  |  |  |
| Min. IAS | 223.69 | kt |  |  |
| Max. IAS | 245.32 | kt |  |  |
| Max. Nicklage | 0.07 | ° |  |  |
| Min. Nicklage | -3.01 | ° |  |  |
| Max. Querneigung | 1.58 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 21.56 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 9.67 | ft |  |  |
| Haltephase: max. VS (Betrag) | 153.0 | ft/min |  |  |
| Haltephase: VS Streuung | 63.31 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.39 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 3.85 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.13 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.17 | ° |  |  |

## Manöver 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 5000.0 | ft |  |  |
| Starthöhe | 9478.44 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 59.76 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 263.5 | s |  |  |
| Höhen-Überschwingen | 8.92 | ft | ≤ 224 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 315.19 | s | erreicht | OK |
| Max. VS (Betrag) | 1091.56 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 392.88 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 228.49 | kt |  |  |
| Max. IAS | 245.9 | kt |  |  |
| Max. Nicklage | 2.01 | ° |  |  |
| Min. Nicklage | -0.8 | ° |  |  |
| Max. Querneigung | 23.89 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 91.41 | s |  |  |
| Kurs-Überschwingen | 0.35 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 8.92 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.44 | ft |  |  |
| Haltephase: max. VS (Betrag) | 65.41 | ft/min |  |  |
| Haltephase: VS Streuung | 25.03 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.37 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 1.79 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.03 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.09 | ° |  |  |

## Manöver 4

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 10000.0 | ft |  |  |
| Starthöhe | 4992.73 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 287.7 | s |  |  |
| Höhen-Überschwingen | 11.63 | ft | ≤ 250 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 338.4 | s | erreicht | OK |
| Max. VS (Betrag) | 1044.1 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 450.96 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 1.0 |  |  |  |
| Min. IAS | 223.82 | kt |  |  |
| Max. IAS | 245.21 | kt |  |  |
| Max. Nicklage | 0.11 | ° |  |  |
| Min. Nicklage | -3.0 | ° |  |  |
| Max. Querneigung | 1.4 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 19.43 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 9.63 | ft |  |  |
| Haltephase: max. VS (Betrag) | 144.22 | ft/min |  |  |
| Haltephase: VS Streuung | 53.39 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.42 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 5.19 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.11 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.13 | ° |  |  |

## Manöver 5

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 7000.0 | ft |  |  |
| Starthöhe | 9980.54 | ft |  |  |
| Zielkurs | 0.0 | ° |  |  |
| Kurs zu Beginn | 179.94 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 177.21 | s |  |  |
| Höhen-Überschwingen | 6.35 | ft | ≤ 149 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 218.23 | s | erreicht | OK |
| Max. VS (Betrag) | 1095.32 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 356.59 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 227.66 | kt |  |  |
| Max. IAS | 245.85 | kt |  |  |
| Max. Nicklage | 1.86 | ° |  |  |
| Min. Nicklage | -0.62 | ° |  |  |
| Max. Querneigung | 20.9 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 131.63 | s |  |  |
| Kurs-Überschwingen | 0.45 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 6.35 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 3.83 | ft |  |  |
| Haltephase: max. VS (Betrag) | 78.32 | ft/min |  |  |
| Haltephase: VS Streuung | 37.19 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.36 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 3.12 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.07 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.1 | ° |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
