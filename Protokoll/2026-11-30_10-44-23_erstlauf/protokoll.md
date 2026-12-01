# Flugtest-Protokoll 2026-11-30_10-44-23

- Flugzeug: **Microsoft Vision Jet Executive Seating**
- Status: **laeuft**
- Start ab: Start
- Commit: `456efe7` (geänderte Dateien: 28)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 180, "MinRunwayMeters": 1000, "SideMeters": 3000, "ClickAutoThrottle": false}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 1500 ft | 4.0 | 267.4 | 263.4 | ok |
| 2 | Manoever 1 | 267.5 | 496.7 | 229.2 | ok |
| 3 | Manoever 2 | 496.7 | 658.7 | 162.0 | ok |
| 4 | Manoever 3 | 658.7 | 826.3 | 167.6 | ok |
| 5 | Manoever 4 | 826.3 | 1010.5 | 184.2 | ok |
| 6 | Manoever 5 | 1010.5 | 1333.9 | 323.4 | zeitueberschreitung |
| 7 | Manoever 6 | 1333.9 | 1506.1 | 172.2 | ok |
| 8 | Fuenfeck-Route | 1506.1 | 1790.8 | 284.7 | laeuft |

## Gesamtergebnis: 34 Richtwerte erfüllt, 6 Abweichungen

- **Start**: Größtes Absacken im Steigflug = 429.99 ft (Richtwert ≤ 50 ft)
- **Start**: Überschwingen über 1500 ft = 269.17 ft (Richtwert ≤ 75 ft)
- **Manöver 1**: Höhen-Überschwingen = 40.71 ft (Richtwert ≤ 24 ft)
- **Manöver 2**: Höhen-Überschwingen = 38.64 ft (Richtwert ≤ 25 ft)
- **Manöver 3**: Höhen-Überschwingen = 93.62 ft (Richtwert ≤ 25 ft)
- **Manöver 5**: Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) = None s (Richtwert erreicht)


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 263.4 | s |  |  |
| Rollbeginn nach Klick | 9.24 | s |  |  |
| IAS beim Abheben | 100.29 | kt |  |  |
| Rollzeit bis Abheben | 24.39 | s |  |  |
| Rollstrecke bis Abheben | 722.84 | m |  |  |
| Nicklage beim Abheben | -2.09 | ° |  |  |
| Max. Abweichung von der Mittellinie | 0.36 | m | ≤ 5 m | OK |
| Max. Kursabweichung beim Rollen | 0.06 | ° | ≤ 5° | OK |
| Zeit Abheben bis 200 ft AGL | 12.95 | s |  |  |
| Größtes Absacken im Steigflug | 429.99 | ft | ≤ 50 ft | ABWEICHUNG |
| Min. VS im Steigflug | -2518.15 | ft/min |  |  |
| Max. VS im Steigflug | 2577.22 | ft/min |  |  |
| Max. Nicklage | 8.16 | ° |  |  |
| Min. Nicklage | -9.84 | ° |  |  |
| Min. IAS in der Luft | 117.7 | kt |  |  |
| Max. IAS in der Luft | 245.41 | kt |  |  |
| Max. Querneigung | 0.68 | ° | ≤ 35° | OK |
| Überschwingen über 1500 ft | 269.17 | ft | ≤ 75 ft | ABWEICHUNG |
| Zeit bis 1500 ft (±50 ft) | 106.41 | s |  |  |
| 1500 ft stabil erreicht | 1 |  | ja | OK |

## Manöver 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 1000.0 | ft |  |  |
| Starthöhe | 1474.03 | ft |  |  |
| Zielkurs | 60.0 | ° |  |  |
| Kurs zu Beginn | 74.02 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 47.86 | s |  |  |
| Höhen-Überschwingen | 40.71 | ft | ≤ 24 ft | ABWEICHUNG |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 208.48 | s | erreicht | OK |
| Max. VS (Betrag) | 909.52 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 207.95 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 16.0 |  |  |  |
| Min. IAS | 197.26 | kt |  |  |
| Max. IAS | 209.34 | kt |  |  |
| Max. Nicklage | 3.7 | ° |  |  |
| Min. Nicklage | -0.71 | ° |  |  |
| Max. Querneigung | 13.49 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 15.35 | s |  |  |
| Kurs-Überschwingen | 0.37 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 17.99 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 2.89 | ft |  |  |
| Haltephase: max. VS (Betrag) | 54.02 | ft/min |  |  |
| Haltephase: VS Streuung | 20.92 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.08 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.34 | kt |  |  |

## Manöver 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 1500.0 | ft |  |  |
| Starthöhe | 990.82 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 46.21 | s |  |  |
| Höhen-Überschwingen | 38.64 | ft | ≤ 25 ft | ABWEICHUNG |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 141.3 | s | erreicht | OK |
| Max. VS (Betrag) | 2041.82 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 240.99 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 2.0 |  |  |  |
| Min. IAS | 196.68 | kt |  |  |
| Max. IAS | 218.18 | kt |  |  |
| Max. Nicklage | 2.53 | ° |  |  |
| Min. Nicklage | -4.58 | ° |  |  |
| Max. Querneigung | 0.78 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 4.3 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.68 | ft |  |  |
| Haltephase: max. VS (Betrag) | 74.37 | ft/min |  |  |
| Haltephase: VS Streuung | 33.37 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.22 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.2 | kt |  |  |

## Manöver 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 1504.3 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 60.13 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 50.95 | s |  |  |
| Höhen-Überschwingen | 93.62 | ft | ≤ 25 ft | ABWEICHUNG |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 146.96 | s | erreicht | OK |
| Max. VS (Betrag) | 1805.56 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 330.47 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 8.0 |  |  |  |
| Min. IAS | 197.06 | kt |  |  |
| Max. IAS | 217.21 | kt |  |  |
| Max. Nicklage | 2.62 | ° |  |  |
| Min. Nicklage | -4.0 | ° |  |  |
| Max. Querneigung | 22.28 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 76.14 | s |  |  |
| Kurs-Überschwingen | 0.47 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 17.16 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.95 | ft |  |  |
| Haltephase: max. VS (Betrag) | 38.73 | ft/min |  |  |
| Haltephase: VS Streuung | 12.7 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.47 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.11 | kt |  |  |

## Manöver 4

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 3000.0 | ft |  |  |
| Starthöhe | 1988.99 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 77.56 | s |  |  |
| Höhen-Überschwingen | 1.77 | ft | ≤ 51 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 163.42 | s | erreicht | OK |
| Max. VS (Betrag) | 2388.93 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 193.17 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 11.0 |  |  |  |
| Min. IAS | 196.56 | kt |  |  |
| Max. IAS | 216.76 | kt |  |  |
| Max. Nicklage | 2.17 | ° |  |  |
| Min. Nicklage | -5.4 | ° |  |  |
| Max. Querneigung | 0.97 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 17.97 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 2.99 | ft |  |  |
| Haltephase: max. VS (Betrag) | 97.82 | ft/min |  |  |
| Haltephase: VS Streuung | 38.55 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.18 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 1.07 | kt |  |  |

## Manöver 5

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 2982.03 | ft |  |  |
| Zielkurs | 0.0 | ° |  |  |
| Kurs zu Beginn | 180.13 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 78.64 | s |  |  |
| Höhen-Überschwingen | 26.73 | ft | ≤ 49 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | – | s | erreicht | ABWEICHUNG |
| Max. VS (Betrag) | 1338.47 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 206.14 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 26.0 |  |  |  |
| Min. IAS | 196.49 | kt |  |  |
| Max. IAS | 208.94 | kt |  |  |
| Max. Nicklage | 4.83 | ° |  |  |
| Min. Nicklage | -0.72 | ° |  |  |
| Max. Querneigung | 22.07 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 110.08 | s |  |  |
| Kurs-Überschwingen | 0.38 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 12.01 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 5.02 | ft |  |  |
| Haltephase: max. VS (Betrag) | 209.86 | ft/min |  |  |
| Haltephase: VS Streuung | 136.11 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.17 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.55 | kt |  |  |

## Manöver 6

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 500.0 | ft |  |  |
| Starthöhe | 1999.94 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 0.01 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 102.45 | s |  |  |
| Höhen-Überschwingen | 24.95 | ft | ≤ 75 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 151.53 | s | erreicht | OK |
| Max. VS (Betrag) | 1312.3 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 140.83 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 197.38 | kt |  |  |
| Max. IAS | 211.48 | kt |  |  |
| Max. Nicklage | 4.42 | ° |  |  |
| Min. Nicklage | 0.16 | ° |  |  |
| Max. Querneigung | 21.39 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 108.79 | s |  |  |
| Kurs-Überschwingen | 0.29 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 24.95 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 5.75 | ft |  |  |
| Haltephase: max. VS (Betrag) | 151.73 | ft/min |  |  |
| Haltephase: VS Streuung | 45.22 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.29 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.81 | kt |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
