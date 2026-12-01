# Flugtest-Protokoll 2026-11-30_18-12-25

- Flugzeug: **Cessna C152 Aerobat**
- Status: **abgebrochen: button Auto-Landung not found**
- Start ab: Start
- Commit: `456efe7` (geänderte Dateien: 30)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": true}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 1500 ft | 4.0 | 226.4 | 222.4 | ok |
| 2 | Manoever 1 | 226.5 | 310.5 | 84.0 | ok |
| 3 | Manoever 2 | 310.5 | 415.1 | 104.6 | ok |
| 4 | Manoever 3 | 415.1 | 514.0 | 98.9 | ok |
| 5 | Manoever 4 | 514.1 | 685.2 | 171.1 | ok |
| 6 | Manoever 5 | 685.2 | 798.6 | 113.4 | ok |
| 7 | Manoever 6 | 798.6 | 949.2 | 150.6 | ok |
| 8 | Fuenfeck-Route | 949.2 | 1849.2 | 900.0 | zeitueberschreitung |
| 9 | Gelaende-Hoehe 10 min | 1922.7 | 2527.7 | 605.1 | ok |
| 10 | Landung | 2527.7 | 2527.8 | 0.1 | abgebrochen |

## Gesamtergebnis: 45 Richtwerte erfüllt, 2 Abweichungen

- **Fünfeck-Route**: Wegpunkte passiert (≤ 500 m) = 4 von 5 (Richtwert 5)
- **Gelände-Höhe**: Max. Unterschreitung des Sollwerts = 232.93 ft (Richtwert ≤ 200 ft)


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 222.42 | s |  |  |
| Rollbeginn nach Klick | 11.8 | s |  |  |
| IAS beim Abheben | 51.35 | kt |  |  |
| Rollzeit bis Abheben | 12.06 | s |  |  |
| Rollstrecke bis Abheben | 256.57 | m |  |  |
| Nicklage beim Abheben | -3.37 | ° |  |  |
| Max. Abweichung von der Mittellinie | 1.0 | m | ≤ 5 m | OK |
| Max. Kursabweichung beim Rollen | 0.64 | ° | ≤ 5° | OK |
| Zeit Abheben bis 200 ft AGL | 23.19 | s |  |  |
| Größtes Absacken im Steigflug | 0.42 | ft | ≤ 50 ft | OK |
| Min. VS im Steigflug | 54.84 | ft/min |  |  |
| Max. VS im Steigflug | 669.73 | ft/min |  |  |
| Max. Nicklage | -0.95 | ° |  |  |
| Min. Nicklage | -7.07 | ° |  |  |
| Min. IAS in der Luft | 59.68 | kt |  |  |
| Max. IAS in der Luft | 87.67 | kt |  |  |
| Max. Querneigung | 0.81 | ° | ≤ 35° | OK |
| Überschwingen über 1500 ft | 10.25 | ft | ≤ 75 ft | OK |
| Zeit bis 1500 ft (±50 ft) | 198.94 | s |  |  |
| 1500 ft stabil erreicht | 1 |  | ja | OK |

## Manöver 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 1000.0 | ft |  |  |
| Starthöhe | 1510.37 | ft |  |  |
| Zielkurs | 60.0 | ° |  |  |
| Kurs zu Beginn | 74.71 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 41.57 | s |  |  |
| Höhen-Überschwingen | 14.79 | ft | ≤ 26 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 63.29 | s | erreicht | OK |
| Max. VS (Betrag) | 940.52 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 123.97 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 1.0 |  |  |  |
| Min. IAS | 87.71 | kt |  |  |
| Max. IAS | 113.34 | kt |  |  |
| Max. Nicklage | 4.91 | ° |  |  |
| Min. Nicklage | -1.44 | ° |  |  |
| Max. Querneigung | 6.74 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 13.96 | s |  |  |
| Kurs-Überschwingen | 0.39 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 14.79 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.36 | ft |  |  |
| Haltephase: max. VS (Betrag) | 106.46 | ft/min |  |  |
| Haltephase: VS Streuung | 50.42 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.31 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.84 | kt |  |  |

## Manöver 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 1500.0 | ft |  |  |
| Starthöhe | 988.61 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 57.22 | s |  |  |
| Höhen-Überschwingen | 15.07 | ft | ≤ 26 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 83.88 | s | erreicht | OK |
| Max. VS (Betrag) | 829.62 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 93.66 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 71.64 | kt |  |  |
| Max. IAS | 95.43 | kt |  |  |
| Max. Nicklage | 0.14 | ° |  |  |
| Min. Nicklage | -7.5 | ° |  |  |
| Max. Querneigung | 0.69 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 15.07 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 0.93 | ft |  |  |
| Haltephase: max. VS (Betrag) | 54.56 | ft/min |  |  |
| Haltephase: VS Streuung | 27.62 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.22 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.88 | kt |  |  |

## Manöver 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 1514.12 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 60.14 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 53.85 | s |  |  |
| Höhen-Überschwingen | 11.89 | ft | ≤ 24 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 78.21 | s | erreicht | OK |
| Max. VS (Betrag) | 792.59 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 80.91 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 72.11 | kt |  |  |
| Max. IAS | 93.61 | kt |  |  |
| Max. Nicklage | 0.19 | ° |  |  |
| Min. Nicklage | -7.42 | ° |  |  |
| Max. Querneigung | 16.44 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 62.28 | s |  |  |
| Kurs-Überschwingen | 0.27 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 11.89 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 0.95 | ft |  |  |
| Haltephase: max. VS (Betrag) | 42.79 | ft/min |  |  |
| Haltephase: VS Streuung | 18.16 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.27 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 1.52 | kt |  |  |

## Manöver 4

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 3000.0 | ft |  |  |
| Starthöhe | 2010.33 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 115.02 | s |  |  |
| Höhen-Überschwingen | 14.55 | ft | ≤ 49 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 150.42 | s | erreicht | OK |
| Max. VS (Betrag) | 839.95 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 105.21 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 70.62 | kt |  |  |
| Max. IAS | 92.35 | kt |  |  |
| Max. Nicklage | -0.0 | ° |  |  |
| Min. Nicklage | -6.87 | ° |  |  |
| Max. Querneigung | 1.19 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 14.55 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.68 | ft |  |  |
| Haltephase: max. VS (Betrag) | 71.92 | ft/min |  |  |
| Haltephase: VS Streuung | 33.77 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.33 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 1.42 | kt |  |  |

## Manöver 5

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 3013.66 | ft |  |  |
| Zielkurs | 0.0 | ° |  |  |
| Kurs zu Beginn | 180.33 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 66.33 | s |  |  |
| Höhen-Überschwingen | 12.15 | ft | ≤ 51 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 92.65 | s | erreicht | OK |
| Max. VS (Betrag) | 1047.92 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 181.43 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 89.05 | kt |  |  |
| Max. IAS | 112.73 | kt |  |  |
| Max. Nicklage | 6.2 | ° |  |  |
| Min. Nicklage | -1.56 | ° |  |  |
| Max. Querneigung | 18.66 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 76.94 | s |  |  |
| Kurs-Überschwingen | 0.2 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 12.15 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 0.88 | ft |  |  |
| Haltephase: max. VS (Betrag) | 90.54 | ft/min |  |  |
| Haltephase: VS Streuung | 32.82 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.2 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.64 | kt |  |  |

## Manöver 6

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 500.0 | ft |  |  |
| Starthöhe | 1991.11 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 0.2 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 98.9 | s |  |  |
| Höhen-Überschwingen | 13.82 | ft | ≤ 75 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 129.95 | s | erreicht | OK |
| Max. VS (Betrag) | 1115.68 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 229.54 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 92.61 | kt |  |  |
| Max. IAS | 112.96 | kt |  |  |
| Max. Nicklage | 6.19 | ° |  |  |
| Min. Nicklage | -1.37 | ° |  |  |
| Max. Querneigung | 19.21 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 72.22 | s |  |  |
| Kurs-Überschwingen | 0.37 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 13.82 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.3 | ft |  |  |
| Haltephase: max. VS (Betrag) | 81.35 | ft/min |  |  |
| Haltephase: VS Streuung | 39.89 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.37 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.37 | kt |  |  |

## Fünfeck-Route

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 900.01 | s |  |  |
| Wegpunkte passiert (≤ 500 m) | 4 | von 5 | 5 | ABWEICHUNG |
| WP1: kleinster Abstand | 213.41 | m | ≤ 500 m | OK |
| WP1: Höhenfehler beim Passieren (Soll 1500 ft) | 2.66 | ft |  |  |
| WP1: IAS beim Passieren | 94.0 | kt |  |  |
| WP2: kleinster Abstand | 247.2 | m | ≤ 500 m | OK |
| WP2: Höhenfehler beim Passieren (Soll 2000 ft) | -5.63 | ft |  |  |
| WP2: IAS beim Passieren | 93.44 | kt |  |  |
| Strecke 1→2: max. Seitenabweichung | 194.87 | m |  |  |
| WP3: kleinster Abstand | 258.9 | m | ≤ 500 m | OK |
| WP3: Höhenfehler beim Passieren (Soll 1200 ft) | -1.59 | ft |  |  |
| WP3: IAS beim Passieren | 93.95 | kt |  |  |
| Strecke 2→3: max. Seitenabweichung | 210.12 | m |  |  |
| WP4: kleinster Abstand | 267.36 | m | ≤ 500 m | OK |
| WP4: Höhenfehler beim Passieren (Soll 2500 ft) | -8.31 | ft |  |  |
| WP4: IAS beim Passieren | 92.3 | kt |  |  |
| Strecke 3→4: max. Seitenabweichung | 220.64 | m |  |  |
| Seitenabweichung RMS (alle Strecken) | 39.41 | m |  |  |
| Höhenabweichung zur Wegpunkthöhe RMS | 426.89 | ft |  |  |
| Max. Querneigung | 17.27 | ° | ≤ 35° | OK |
| Min. IAS | 71.28 | kt |  |  |
| Max. IAS | 114.18 | kt |  |  |
| Max. VS (Betrag) | 1038.93 | ft/min |  |  |

## Gelände-Höhe

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 605.07 | s |  |  |
| AGL-Sollwert (Datei-Gelände + Abstand) | 1000.0 | ft |  |  |
| AGL-Abweichung Mittel | 311.63 | ft |  |  |
| AGL-Abweichung Streuung | 247.82 | ft |  |  |
| Max. Unterschreitung des Sollwerts | 232.93 | ft | ≤ 200 ft | ABWEICHUNG |
| Max. Überschreitung des Sollwerts | 1007.01 | ft |  |  |
| Min. AGL | 767.07 | ft |  |  |
| Max. AGL | 2007.01 | ft |  |  |
| Zeitanteil innerhalb ±200 ft | 31.2 | % |  |  |
| Geländehöhe min | 319.6 | ft |  |  |
| Geländehöhe max | 1990.75 | ft |  |  |
| Max. VS (Betrag) | 834.69 | ft/min |  |  |
| Min. IAS | 69.84 | kt |  |  |
| Max. IAS | 106.56 | kt |  |  |
| Max. Querneigung | 18.44 | ° |  |  |
| Max. Kursabweichung zum Beginn | 129.03 | ° |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
