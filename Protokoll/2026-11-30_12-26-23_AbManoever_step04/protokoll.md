# Flugtest-Protokoll 2026-11-30_12-26-23

- Flugzeug: **Microsoft Vision Jet Executive Seating**
- Status: **ok**
- Start ab: Manoever (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-11-30_12-13-59_AbManoever_vs_base2`)
- Commit: `456efe7` (geänderte Dateien: 29)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Manoever 3 | 31.0 | 354.8 | 323.8 | zeitueberschreitung |
| 2 | Manoever 4 | 354.8 | 677.5 | 322.7 | zeitueberschreitung |
| 3 | Manoever 5 | 677.5 | 1001.0 | 323.5 | zeitueberschreitung |

## Gesamtergebnis: 7 Richtwerte erfüllt, 10 Abweichungen

- **Manöver 3**: Höhen-Überschwingen = 237.06 ft (Richtwert ≤ 20 ft)
- **Manöver 3**: Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) = None s (Richtwert erreicht)
- **Manöver 3**: Haltephase: max. Höhenabweichung = 237.06 ft (Richtwert ≤ 30 ft)
- **Manöver 3**: Haltephase: max. Kursabweichung = 89.78 ° (Richtwert ≤ 3°)
- **Manöver 4**: Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) = None s (Richtwert erreicht)
- **Manöver 4**: Haltephase: max. Höhenabweichung = 1767.7 ft (Richtwert ≤ 30 ft)
- **Manöver 4**: Haltephase: max. Kursabweichung = 46.26 ° (Richtwert ≤ 3°)
- **Manöver 5**: Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) = None s (Richtwert erreicht)
- **Manöver 5**: Haltephase: max. Höhenabweichung = 1171.57 ft (Richtwert ≤ 30 ft)
- **Manöver 5**: Haltephase: max. Kursabweichung = 171.24 ° (Richtwert ≤ 3°)


## Manöver 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 2381.74 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 73.91 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 206.28 | s |  |  |
| Höhen-Überschwingen | 237.06 | ft | ≤ 20 ft | ABWEICHUNG |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | – | s | erreicht | ABWEICHUNG |
| Max. VS (Betrag) | 3571.86 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 345.89 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 7.0 |  |  |  |
| Min. IAS | 190.32 | kt |  |  |
| Max. IAS | 223.94 | kt |  |  |
| Max. Nicklage | 10.07 | ° |  |  |
| Min. Nicklage | -8.38 | ° |  |  |
| Max. Querneigung | 2.23 | ° | ≤ 35° | OK |
| Kurs-Überschwingen | 0.0 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 237.06 | ft | ≤ 30 ft | ABWEICHUNG |
| Haltephase: Höhe Streuung | 23.25 | ft |  |  |
| Haltephase: max. VS (Betrag) | 557.97 | ft/min |  |  |
| Haltephase: VS Streuung | 299.02 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 89.78 | ° | ≤ 3° | ABWEICHUNG |
| Haltephase: IAS Streuung | 0.84 | kt |  |  |

## Manöver 4

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 3000.0 | ft |  |  |
| Starthöhe | 1783.77 | ft |  |  |
| Höhen-Überschwingen | 0.0 | ft | ≤ 61 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | – | s | erreicht | ABWEICHUNG |
| Max. VS (Betrag) | 495.59 | ft/min |  |  |
| Min. IAS | 206.79 | kt |  |  |
| Max. IAS | 211.17 | kt |  |  |
| Max. Nicklage | 2.56 | ° |  |  |
| Min. Nicklage | 0.45 | ° |  |  |
| Max. Querneigung | 2.61 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 1767.7 | ft | ≤ 30 ft | ABWEICHUNG |
| Haltephase: Höhe Streuung | 4.63 | ft |  |  |
| Haltephase: max. VS (Betrag) | 95.59 | ft/min |  |  |
| Haltephase: VS Streuung | 19.78 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 46.26 | ° | ≤ 3° | ABWEICHUNG |
| Haltephase: IAS Streuung | 0.14 | kt |  |  |

## Manöver 5

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 1232.3 | ft |  |  |
| Zielkurs | 0.0 | ° |  |  |
| Kurs zu Beginn | 137.56 | ° |  |  |
| Höhen-Überschwingen | 0.0 | ft | ≤ 38 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | – | s | erreicht | ABWEICHUNG |
| Max. VS (Betrag) | 128.94 | ft/min |  |  |
| Min. IAS | 208.77 | kt |  |  |
| Max. IAS | 209.86 | kt |  |  |
| Max. Nicklage | 1.61 | ° |  |  |
| Min. Nicklage | 1.14 | ° |  |  |
| Max. Querneigung | 2.84 | ° | ≤ 35° | OK |
| Kurs-Überschwingen | 0.0 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 1171.57 | ft | ≤ 30 ft | ABWEICHUNG |
| Haltephase: Höhe Streuung | 9.32 | ft |  |  |
| Haltephase: max. VS (Betrag) | 115.97 | ft/min |  |  |
| Haltephase: VS Streuung | 21.22 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 171.24 | ° | ≤ 3° | ABWEICHUNG |
| Haltephase: IAS Streuung | 0.23 | kt |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
