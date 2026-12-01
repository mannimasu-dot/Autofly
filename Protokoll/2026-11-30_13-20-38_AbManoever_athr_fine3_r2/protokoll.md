# Flugtest-Protokoll 2026-11-30_13-20-38

- Flugzeug: **Microsoft Vision Jet Executive Seating**
- Status: **ok**
- Start ab: Manoever (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-11-30_12-13-59_AbManoever_vs_base2`)
- Commit: `456efe7` (geänderte Dateien: 29)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": true}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Manoever 3 | 227.2 | 421.2 | 194.0 | ok |
| 2 | Manoever 4 | 421.2 | 611.0 | 189.8 | ok |
| 3 | Manoever 5 | 611.0 | 838.5 | 227.5 | ok |

## Gesamtergebnis: 16 Richtwerte erfüllt, 1 Abweichungen

- **Manöver 5**: Höhen-Überschwingen = 51.12 ft (Richtwert ≤ 50 ft)


## Manöver 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 2999.3 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 73.91 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 75.32 | s |  |  |
| Höhen-Überschwingen | 25.06 | ft | ≤ 50 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 173.33 | s | erreicht | OK |
| Max. VS (Betrag) | 1070.16 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 146.35 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 2.0 |  |  |  |
| Min. IAS | 197.58 | kt |  |  |
| Max. IAS | 208.26 | kt |  |  |
| Max. Nicklage | 3.97 | ° |  |  |
| Min. Nicklage | 0.12 | ° |  |  |
| Max. Querneigung | 21.59 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 70.67 | s |  |  |
| Kurs-Überschwingen | 0.37 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 25.06 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 4.67 | ft |  |  |
| Haltephase: max. VS (Betrag) | 160.05 | ft/min |  |  |
| Haltephase: VS Streuung | 38.14 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.27 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.71 | kt |  |  |

## Manöver 4

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 3000.0 | ft |  |  |
| Starthöhe | 1974.94 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 77.7 | s |  |  |
| Höhen-Überschwingen | 3.72 | ft | ≤ 51 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 169.12 | s | erreicht | OK |
| Max. VS (Betrag) | 2082.58 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 201.22 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 6.0 |  |  |  |
| Min. IAS | 197.84 | kt |  |  |
| Max. IAS | 217.7 | kt |  |  |
| Max. Nicklage | 2.45 | ° |  |  |
| Min. Nicklage | -4.68 | ° |  |  |
| Max. Querneigung | 0.39 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 8.59 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 3.4 | ft |  |  |
| Haltephase: max. VS (Betrag) | 99.11 | ft/min |  |  |
| Haltephase: VS Streuung | 23.46 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.12 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.13 | kt |  |  |

## Manöver 5

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 3003.72 | ft |  |  |
| Zielkurs | 0.0 | ° |  |  |
| Kurs zu Beginn | 179.9 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 72.87 | s |  |  |
| Höhen-Überschwingen | 51.12 | ft | ≤ 50 ft | ABWEICHUNG |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 206.8 | s | erreicht | OK |
| Max. VS (Betrag) | 1125.15 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 301.84 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 7.0 |  |  |  |
| Min. IAS | 197.24 | kt |  |  |
| Max. IAS | 209.84 | kt |  |  |
| Max. Nicklage | 3.86 | ° |  |  |
| Min. Nicklage | -1.08 | ° |  |  |
| Max. Querneigung | 21.73 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 108.86 | s |  |  |
| Kurs-Überschwingen | 0.47 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 20.16 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 4.95 | ft |  |  |
| Haltephase: max. VS (Betrag) | 86.38 | ft/min |  |  |
| Haltephase: VS Streuung | 16.7 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.25 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.17 | kt |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
