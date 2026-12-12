# Flugtest-Protokoll 2026-12-05_10-33-06

- Flugzeug: **Cessna C152 Aerobat**
- Status: **abgebrochen: Kurs fuer Gelaendeflug nicht gesetzt**
- Start ab: Start
- Commit: `abdba68` (geänderte Dateien: 159)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": true, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 2000 ft | 4.1 | 264.4 | 260.3 | ok |
| 2 | Manoever 1 | 264.5 | 383.0 | 118.5 | ok |
| 3 | Manoever 2 | 383.1 | 478.7 | 95.7 | ok |
| 4 | Manoever 3 | 478.8 | 571.8 | 93.0 | ok |
| 5 | Manoever 4 | 571.8 | 727.4 | 155.6 | ok |
| 6 | Manoever 5 | 727.4 | 857.1 | 129.7 | ok |
| 7 | Manoever 6 | 857.1 | 1008.7 | 151.6 | ok |
| 8 | Fuenfeck-Route | 1008.7 | 1919.9 | 911.2 | zeitueberschreitung |

## Gesamtergebnis: 45 Richtwerte erfüllt, 1 Abweichungen

- **Fünfeck-Route**: Wegpunkte passiert (≤ 500 m) = 4 von 5 (Richtwert 5)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 260.34 | s |  |  |
| Rollbeginn nach Klick | 10.86 | s |  |  |
| IAS beim Abheben | 56.3 | kt |  |  |
| Rollzeit bis Abheben | 12.44 | s |  |  |
| Rollstrecke bis Abheben | 267.36 | m |  |  |
| Nicklage beim Abheben | -1.98 | ° |  |  |
| Max. Abweichung von der Mittellinie | 0.41 | m | ≤ 5 m | OK |
| Max. Kursabweichung beim Rollen | 1.06 | ° | ≤ 5° | OK |
| Zeit Abheben bis 200 ft AGL | 20.94 | s |  |  |
| Größtes Absacken im Steigflug | 0.34 | ft | ≤ 50 ft | OK |
| Min. VS im Steigflug | 44.29 | ft/min |  |  |
| Max. VS im Steigflug | 700.72 | ft/min |  |  |
| Max. Nicklage | 0.62 | ° |  |  |
| Min. Nicklage | -7.17 | ° |  |  |
| Min. IAS in der Luft | 63.66 | kt |  |  |
| Max. IAS in der Luft | 90.01 | kt |  |  |
| Max. Querneigung | 0.71 | ° | ≤ 35° | OK |
| Überschwingen über 2000 ft | 6.78 | ft | ≤ 75 ft | OK |
| Zeit bis 2000 ft (±50 ft) | 239.49 | s |  |  |
| 2000 ft stabil erreicht | 1 |  | ja | OK |

## Manöver 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 1000.0 | ft |  |  |
| Starthöhe | 2006.84 | ft |  |  |
| Zielkurs | 60.0 | ° |  |  |
| Kurs zu Beginn | 254.16 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 69.47 | s |  |  |
| Höhen-Überschwingen | 14.24 | ft | ≤ 50 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 97.83 | s | erreicht | OK |
| Max. VS (Betrag) | 1096.34 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 171.6 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 90.07 | kt |  |  |
| Max. IAS | 112.54 | kt |  |  |
| Max. Nicklage | 6.15 | ° |  |  |
| Min. Nicklage | -1.4 | ° |  |  |
| Max. Querneigung | 19.5 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 62.69 | s |  |  |
| Kurs-Überschwingen | 0.21 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 14.24 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 2.12 | ft |  |  |
| Haltephase: max. VS (Betrag) | 113.99 | ft/min |  |  |
| Haltephase: VS Streuung | 44.84 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.21 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.32 | kt |  |  |

## Manöver 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 1500.0 | ft |  |  |
| Starthöhe | 986.47 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 52.16 | s |  |  |
| Höhen-Überschwingen | 15.39 | ft | ≤ 26 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 74.99 | s | erreicht | OK |
| Max. VS (Betrag) | 851.61 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 97.02 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 72.63 | kt |  |  |
| Max. IAS | 95.94 | kt |  |  |
| Max. Nicklage | 0.84 | ° |  |  |
| Min. Nicklage | -7.33 | ° |  |  |
| Max. Querneigung | 0.77 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 15.39 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.27 | ft |  |  |
| Haltephase: max. VS (Betrag) | 106.62 | ft/min |  |  |
| Haltephase: VS Streuung | 29.53 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.57 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 1.32 | kt |  |  |

## Manöver 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 1515.38 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 60.04 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 48.7 | s |  |  |
| Höhen-Überschwingen | 14.66 | ft | ≤ 24 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 72.36 | s | erreicht | OK |
| Max. VS (Betrag) | 814.96 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 93.31 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 72.5 | kt |  |  |
| Max. IAS | 93.84 | kt |  |  |
| Max. Nicklage | 0.73 | ° |  |  |
| Min. Nicklage | -7.38 | ° |  |  |
| Max. Querneigung | 16.11 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 61.83 | s |  |  |
| Kurs-Überschwingen | 0.66 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 14.66 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.02 | ft |  |  |
| Haltephase: max. VS (Betrag) | 70.19 | ft/min |  |  |
| Haltephase: VS Streuung | 28.97 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.66 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 1.11 | kt |  |  |

## Manöver 4

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 3000.0 | ft |  |  |
| Starthöhe | 2014.66 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 102.09 | s |  |  |
| Höhen-Überschwingen | 14.3 | ft | ≤ 49 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 134.93 | s | erreicht | OK |
| Max. VS (Betrag) | 858.9 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 124.97 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 70.83 | kt |  |  |
| Max. IAS | 94.04 | kt |  |  |
| Max. Nicklage | 1.26 | ° |  |  |
| Min. Nicklage | -6.86 | ° |  |  |
| Max. Querneigung | 1.55 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 14.3 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.66 | ft |  |  |
| Haltephase: max. VS (Betrag) | 51.2 | ft/min |  |  |
| Haltephase: VS Streuung | 19.12 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.29 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 2.53 | kt |  |  |

## Manöver 5

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 3013.97 | ft |  |  |
| Zielkurs | 0.0 | ° |  |  |
| Kurs zu Beginn | 180.13 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 69.84 | s |  |  |
| Höhen-Überschwingen | 13.73 | ft | ≤ 51 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 109.03 | s | erreicht | OK |
| Max. VS (Betrag) | 1120.69 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 179.52 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 1.0 |  |  |  |
| Min. IAS | 92.7 | kt |  |  |
| Max. IAS | 112.82 | kt |  |  |
| Max. Nicklage | 6.67 | ° |  |  |
| Min. Nicklage | -1.66 | ° |  |  |
| Max. Querneigung | 19.67 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 75.49 | s |  |  |
| Kurs-Überschwingen | 2.04 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 12.87 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 4.13 | ft |  |  |
| Haltephase: max. VS (Betrag) | 125.8 | ft/min |  |  |
| Haltephase: VS Streuung | 55.94 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 1.7 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 1.47 | kt |  |  |

## Manöver 6

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 500.0 | ft |  |  |
| Starthöhe | 1999.69 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 359.87 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 99.72 | s |  |  |
| Höhen-Überschwingen | 15.1 | ft | ≤ 75 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 130.89 | s | erreicht | OK |
| Max. VS (Betrag) | 1113.36 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 238.07 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 1.0 |  |  |  |
| Min. IAS | 92.37 | kt |  |  |
| Max. IAS | 114.19 | kt |  |  |
| Max. Nicklage | 6.75 | ° |  |  |
| Min. Nicklage | -1.6 | ° |  |  |
| Max. Querneigung | 19.93 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 70.06 | s |  |  |
| Kurs-Überschwingen | 3.0 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 15.1 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.83 | ft |  |  |
| Haltephase: max. VS (Betrag) | 123.22 | ft/min |  |  |
| Haltephase: VS Streuung | 59.35 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.21 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.27 | kt |  |  |

## Fünfeck-Route

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 911.18 | s |  |  |
| Wegpunkte passiert (≤ 500 m) | 4 | von 5 | 5 | ABWEICHUNG |
| WP1: kleinster Abstand | 231.31 | m | ≤ 500 m | OK |
| WP1: Höhenfehler beim Passieren (Soll 1516.4041994750655 ft) | 6.05 | ft |  |  |
| WP1: IAS beim Passieren | 94.21 | kt |  |  |
| WP2: kleinster Abstand | 250.28 | m | ≤ 500 m | OK |
| WP2: Höhenfehler beim Passieren (Soll 2022.9658792650919 ft) | -14.83 | ft |  |  |
| WP2: IAS beim Passieren | 94.88 | kt |  |  |
| Strecke 1→2: max. Seitenabweichung | 210.12 | m |  |  |
| WP3: kleinster Abstand | 253.38 | m | ≤ 500 m | OK |
| WP3: Höhenfehler beim Passieren (Soll 1776.246719160105 ft) | -11.34 | ft |  |  |
| WP3: IAS beim Passieren | 94.33 | kt |  |  |
| Strecke 2→3: max. Seitenabweichung | 208.75 | m |  |  |
| WP4: kleinster Abstand | 270.98 | m | ≤ 500 m | OK |
| WP4: Höhenfehler beim Passieren (Soll 2766.4041994750655 ft) | 3.94 | ft |  |  |
| WP4: IAS beim Passieren | 94.33 | kt |  |  |
| Strecke 3→4: max. Seitenabweichung | 216.2 | m |  |  |
| Seitenabweichung RMS (alle Strecken) | 40.46 | m |  |  |
| Höhenabweichung zur Wegpunkthöhe RMS | 327.45 | ft |  |  |
| Max. Querneigung | 17.43 | ° | ≤ 35° | OK |
| Min. IAS | 71.22 | kt |  |  |
| Max. IAS | 107.81 | kt |  |  |
| Max. VS (Betrag) | 848.51 | ft/min |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
