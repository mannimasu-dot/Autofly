# Flugtest-Protokoll 2026-11-30_12-03-30

- Flugzeug: **Microsoft Vision Jet Executive Seating**
- Status: **ok**
- Start ab: Manoever (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-11-30_10-44-23_erstlauf`)
- Commit: `456efe7` (geänderte Dateien: 29)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Manoever 3 | 32.1 | 355.7 | 323.6 | zeitueberschreitung |
| 2 | Manoever 4 | 355.8 | 386.2 | 30.5 | ok |
| 3 | Manoever 5 | 386.3 | 530.6 | 144.3 | ok |

## Gesamtergebnis: 14 Richtwerte erfüllt, 2 Abweichungen

- **Manöver 3**: Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) = None s (Richtwert erreicht)
- **Manöver 3**: Haltephase: max. Höhenabweichung = 994.75 ft (Richtwert ≤ 30 ft)


## Manöver 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 2605.98 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 73.97 | ° |  |  |
| Höhen-Überschwingen | 0.0 | ft | ≤ 30 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | – | s | erreicht | ABWEICHUNG |
| Max. VS (Betrag) | 773.93 | ft/min |  |  |
| Min. IAS | 200.49 | kt |  |  |
| Max. IAS | 212.43 | kt |  |  |
| Max. Nicklage | 2.19 | ° |  |  |
| Min. Nicklage | -1.39 | ° |  |  |
| Max. Querneigung | 21.45 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 70.1 | s |  |  |
| Kurs-Überschwingen | 0.45 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 994.75 | ft | ≤ 30 ft | ABWEICHUNG |
| Haltephase: Höhe Streuung | 0.63 | ft |  |  |
| Haltephase: max. VS (Betrag) | 30.3 | ft/min |  |  |
| Haltephase: VS Streuung | 11.55 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.16 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.06 | kt |  |  |

## Manöver 4

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 3000.0 | ft |  |  |
| Starthöhe | 2994.76 | ft |  |  |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 9.8 | s | erreicht | OK |
| Max. VS (Betrag) | 37.63 | ft/min |  |  |
| Min. IAS | 200.69 | kt |  |  |
| Max. IAS | 201.06 | kt |  |  |
| Max. Nicklage | 1.32 | ° |  |  |
| Min. Nicklage | 0.85 | ° |  |  |
| Max. Querneigung | 0.42 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 6.78 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 0.61 | ft |  |  |
| Haltephase: max. VS (Betrag) | 27.54 | ft/min |  |  |
| Haltephase: VS Streuung | 8.63 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.13 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.09 | kt |  |  |

## Manöver 5

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 2995.11 | ft |  |  |
| Zielkurs | 0.0 | ° |  |  |
| Kurs zu Beginn | 179.94 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 71.13 | s |  |  |
| Höhen-Überschwingen | 9.0 | ft | ≤ 50 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 123.59 | s | erreicht | OK |
| Max. VS (Betrag) | 1126.74 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 240.12 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 2.0 |  |  |  |
| Min. IAS | 197.04 | kt |  |  |
| Max. IAS | 207.19 | kt |  |  |
| Max. Nicklage | 4.07 | ° |  |  |
| Min. Nicklage | -0.23 | ° |  |  |
| Max. Querneigung | 21.41 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 108.93 | s |  |  |
| Kurs-Überschwingen | 0.15 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 26.99 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 6.56 | ft |  |  |
| Haltephase: max. VS (Betrag) | 110.54 | ft/min |  |  |
| Haltephase: VS Streuung | 23.2 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.62 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.54 | kt |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
