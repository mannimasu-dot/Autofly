# Flugtest-Protokoll 2026-11-30_12-51-40

- Flugzeug: **Microsoft Vision Jet Executive Seating**
- Status: **ok**
- Start ab: Manoever (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-11-30_12-13-59_AbManoever_vs_base2`)
- Commit: `456efe7` (geänderte Dateien: 29)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Manoever 3 | 216.0 | 450.9 | 234.8 | ok |
| 2 | Manoever 4 | 450.9 | 688.2 | 237.3 | ok |

## Gesamtergebnis: 9 Richtwerte erfüllt, 2 Abweichungen

- **Manöver 3**: Höhen-Überschwingen = 61.56 ft (Richtwert ≤ 51 ft)
- **Manöver 4**: Höhen-Überschwingen = 55.52 ft (Richtwert ≤ 51 ft)


## Manöver 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 3023.32 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 73.98 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 97.2 | s |  |  |
| Höhen-Überschwingen | 61.56 | ft | ≤ 51 ft | ABWEICHUNG |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 214.14 | s | erreicht | OK |
| Max. VS (Betrag) | 1189.79 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 139.44 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 1.0 |  |  |  |
| Min. IAS | 198.6 | kt |  |  |
| Max. IAS | 218.84 | kt |  |  |
| Max. Nicklage | 4.05 | ° |  |  |
| Min. Nicklage | 0.66 | ° |  |  |
| Max. Querneigung | 21.61 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 70.16 | s |  |  |
| Kurs-Überschwingen | 0.33 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 21.42 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.35 | ft |  |  |
| Haltephase: max. VS (Betrag) | 47.68 | ft/min |  |  |
| Haltephase: VS Streuung | 25.18 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.17 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.14 | kt |  |  |

## Manöver 4

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 3000.0 | ft |  |  |
| Starthöhe | 1984.26 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 92.24 | s |  |  |
| Höhen-Überschwingen | 55.52 | ft | ≤ 51 ft | ABWEICHUNG |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 216.68 | s | erreicht | OK |
| Max. VS (Betrag) | 756.04 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 121.86 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 180.52 | kt |  |  |
| Max. IAS | 203.56 | kt |  |  |
| Max. Nicklage | 1.31 | ° |  |  |
| Min. Nicklage | -1.7 | ° |  |  |
| Max. Querneigung | 0.55 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 22.41 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.91 | ft |  |  |
| Haltephase: max. VS (Betrag) | 34.15 | ft/min |  |  |
| Haltephase: VS Streuung | 17.28 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.09 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.18 | kt |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
