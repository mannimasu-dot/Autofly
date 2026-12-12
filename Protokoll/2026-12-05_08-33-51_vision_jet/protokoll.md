# Flugtest-Protokoll 2026-12-05_08-33-51

- Flugzeug: **Microsoft Vision Jet Executive Seating**
- Status: **abgebrochen: Landeversatz nicht per Telemetrie bestaetigt**
- Start ab: Start
- Commit: `abdba68` (geänderte Dateien: 156)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "FirstPointMeters": 10000}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 2000 ft | 4.1 | 238.3 | 234.3 | ok |
| 2 | Manoever 1 | 238.4 | 454.3 | 215.9 | ok |
| 3 | Manoever 2 | 454.3 | 554.2 | 99.9 | ok |
| 4 | Manoever 3 | 554.2 | 659.3 | 105.0 | ok |
| 5 | Manoever 4 | 659.3 | 767.9 | 108.6 | ok |
| 6 | Manoever 5 | 767.9 | 994.8 | 226.8 | ok |
| 7 | Manoever 6 | 994.8 | 1217.2 | 222.4 | ok |
| 8 | Fuenfeck-Route | 1217.2 | 1659.1 | 442.0 | ok |
| 9 | Auto-Hoehe Harz (600 s) | 1721.7 | 2321.8 | 600.2 | ok |

## Gesamtergebnis: 39 Richtwerte erfüllt, 9 Abweichungen

- **Start**: Größtes Absacken im Steigflug = 520.05 ft (Richtwert ≤ 50 ft)
- **Start**: Überschwingen über 2000 ft = 323.88 ft (Richtwert ≤ 75 ft)
- **Manöver 3**: Höhen-Überschwingen = 34.51 ft (Richtwert ≤ 24 ft)
- **Fünfeck-Route**: Wegpunkte passiert (≤ 500 m) = 1 von 5 (Richtwert 5)
- **Fünfeck-Route**: WP1: kleinster Abstand = 509.29 m (Richtwert ≤ 500 m)
- **Fünfeck-Route**: WP2: kleinster Abstand = 580.54 m (Richtwert ≤ 500 m)
- **Fünfeck-Route**: WP3: kleinster Abstand = 621.6 m (Richtwert ≤ 500 m)
- **Fünfeck-Route**: WP4: kleinster Abstand = 899.17 m (Richtwert ≤ 500 m)
- **Gelände-Höhe**: Max. Unterschreitung des Sollwerts = 456.35 ft (Richtwert ≤ 200 ft)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 234.26 | s |  |  |
| Rollbeginn nach Klick | 7.79 | s |  |  |
| IAS beim Abheben | 91.61 | kt |  |  |
| Rollzeit bis Abheben | 17.74 | s |  |  |
| Rollstrecke bis Abheben | 443.87 | m |  |  |
| Nicklage beim Abheben | -2.66 | ° |  |  |
| Max. Abweichung von der Mittellinie | 0.11 | m | ≤ 5 m | OK |
| Max. Kursabweichung beim Rollen | 0.1 | ° | ≤ 5° | OK |
| Zeit Abheben bis 200 ft AGL | 10.1 | s |  |  |
| Größtes Absacken im Steigflug | 520.05 | ft | ≤ 50 ft | ABWEICHUNG |
| Min. VS im Steigflug | -990.25 | ft/min |  |  |
| Max. VS im Steigflug | 2203.75 | ft/min |  |  |
| Max. Nicklage | 4.16 | ° |  |  |
| Min. Nicklage | -13.41 | ° |  |  |
| Min. IAS in der Luft | 105.92 | kt |  |  |
| Max. IAS in der Luft | 226.16 | kt |  |  |
| Max. Querneigung | 0.57 | ° | ≤ 35° | OK |
| Überschwingen über 2000 ft | 323.88 | ft | ≤ 75 ft | ABWEICHUNG |
| Zeit bis 2000 ft (±50 ft) | 98.39 | s |  |  |
| 2000 ft stabil erreicht | 1 |  | ja | OK |

## Manöver 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 1000.0 | ft |  |  |
| Starthöhe | 2009.86 | ft |  |  |
| Zielkurs | 60.0 | ° |  |  |
| Kurs zu Beginn | 253.85 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 50.49 | s |  |  |
| Höhen-Überschwingen | 41.92 | ft | ≤ 50 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 195.18 | s | erreicht | OK |
| Max. VS (Betrag) | 1701.45 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 190.18 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 2.0 |  |  |  |
| Min. IAS | 171.91 | kt |  |  |
| Max. IAS | 210.19 | kt |  |  |
| Max. Nicklage | 6.03 | ° |  |  |
| Min. Nicklage | 0.03 | ° |  |  |
| Max. Querneigung | 21.38 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 94.9 | s |  |  |
| Kurs-Überschwingen | 0.46 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 17.35 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 2.51 | ft |  |  |
| Haltephase: max. VS (Betrag) | 112.0 | ft/min |  |  |
| Haltephase: VS Streuung | 38.12 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.22 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.5 | kt |  |  |

## Manöver 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 1500.0 | ft |  |  |
| Starthöhe | 983.09 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 50.09 | s |  |  |
| Höhen-Überschwingen | 15.41 | ft | ≤ 26 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 79.19 | s | erreicht | OK |
| Max. VS (Betrag) | 835.5 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 100.76 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 200.17 | kt |  |  |
| Max. IAS | 206.03 | kt |  |  |
| Max. Nicklage | 1.85 | ° |  |  |
| Min. Nicklage | -1.0 | ° |  |  |
| Max. Querneigung | 0.6 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 15.41 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 0.89 | ft |  |  |
| Haltephase: max. VS (Betrag) | 56.1 | ft/min |  |  |
| Haltephase: VS Streuung | 21.85 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.25 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.31 | kt |  |  |

## Manöver 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 1513.95 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 60.16 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 49.1 | s |  |  |
| Höhen-Überschwingen | 34.51 | ft | ≤ 24 ft | ABWEICHUNG |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 84.37 | s | erreicht | OK |
| Max. VS (Betrag) | 884.38 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 151.33 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 198.0 | kt |  |  |
| Max. IAS | 205.09 | kt |  |  |
| Max. Nicklage | 1.77 | ° |  |  |
| Min. Nicklage | -1.4 | ° |  |  |
| Max. Querneigung | 21.87 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 75.65 | s |  |  |
| Kurs-Überschwingen | 0.06 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 26.09 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 5.6 | ft |  |  |
| Haltephase: max. VS (Betrag) | 84.69 | ft/min |  |  |
| Haltephase: VS Streuung | 14.22 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 1.33 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.21 | kt |  |  |

## Manöver 4

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 3000.0 | ft |  |  |
| Starthöhe | 2006.27 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 60.04 | s |  |  |
| Höhen-Überschwingen | 10.43 | ft | ≤ 50 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 87.95 | s | erreicht | OK |
| Max. VS (Betrag) | 1260.92 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 138.58 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 193.88 | kt |  |  |
| Max. IAS | 202.02 | kt |  |  |
| Max. Nicklage | 1.77 | ° |  |  |
| Min. Nicklage | -2.42 | ° |  |  |
| Max. Querneigung | 1.04 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 10.43 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 2.51 | ft |  |  |
| Haltephase: max. VS (Betrag) | 58.13 | ft/min |  |  |
| Haltephase: VS Streuung | 15.12 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.3 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.12 | kt |  |  |

## Manöver 5

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 3010.41 | ft |  |  |
| Zielkurs | 0.0 | ° |  |  |
| Kurs zu Beginn | 179.94 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 49.45 | s |  |  |
| Höhen-Überschwingen | 44.29 | ft | ≤ 51 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 206.13 | s | erreicht | OK |
| Max. VS (Betrag) | 1663.73 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 176.46 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 2.0 |  |  |  |
| Min. IAS | 170.89 | kt |  |  |
| Max. IAS | 210.7 | kt |  |  |
| Max. Nicklage | 5.83 | ° |  |  |
| Min. Nicklage | 0.01 | ° |  |  |
| Max. Querneigung | 21.48 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 101.65 | s |  |  |
| Kurs-Überschwingen | 0.54 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 24.24 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 4.27 | ft |  |  |
| Haltephase: max. VS (Betrag) | 135.51 | ft/min |  |  |
| Haltephase: VS Streuung | 46.18 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.11 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.59 | kt |  |  |

## Manöver 6

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 500.0 | ft |  |  |
| Starthöhe | 1976.23 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 359.89 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 60.92 | s |  |  |
| Höhen-Überschwingen | 31.58 | ft | ≤ 74 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 201.7 | s | erreicht | OK |
| Max. VS (Betrag) | 2092.36 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 221.73 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 2.0 |  |  |  |
| Min. IAS | 174.7 | kt |  |  |
| Max. IAS | 210.52 | kt |  |  |
| Max. Nicklage | 7.34 | ° |  |  |
| Min. Nicklage | 0.08 | ° |  |  |
| Max. Querneigung | 21.57 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 102.59 | s |  |  |
| Kurs-Überschwingen | 0.37 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 17.18 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.04 | ft |  |  |
| Haltephase: max. VS (Betrag) | 42.28 | ft/min |  |  |
| Haltephase: VS Streuung | 21.15 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.29 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.19 | kt |  |  |

## Fünfeck-Route

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 441.97 | s |  |  |
| Wegpunkte passiert (≤ 500 m) | 1 | von 5 | 5 | ABWEICHUNG |
| WP1: kleinster Abstand | 509.29 | m | ≤ 500 m | ABWEICHUNG |
| WP1: Höhenfehler beim Passieren (Soll 1539.3700787401574 ft) | -119.24 | ft |  |  |
| WP1: IAS beim Passieren | 221.4 | kt |  |  |
| WP2: kleinster Abstand | 580.54 | m | ≤ 500 m | ABWEICHUNG |
| WP2: Höhenfehler beim Passieren (Soll 2036.0892388451443 ft) | -40.5 | ft |  |  |
| WP2: IAS beim Passieren | 191.96 | kt |  |  |
| Strecke 1→2: max. Seitenabweichung | 462.99 | m |  |  |
| WP3: kleinster Abstand | 621.6 | m | ≤ 500 m | ABWEICHUNG |
| WP3: Höhenfehler beim Passieren (Soll 1769.6850393700788 ft) | -29.79 | ft |  |  |
| WP3: IAS beim Passieren | 194.42 | kt |  |  |
| Strecke 2→3: max. Seitenabweichung | 480.17 | m |  |  |
| WP4: kleinster Abstand | 899.17 | m | ≤ 500 m | ABWEICHUNG |
| WP4: Höhenfehler beim Passieren (Soll 2763.1233595800527 ft) | -68.64 | ft |  |  |
| WP4: IAS beim Passieren | 209.45 | kt |  |  |
| Strecke 3→4: max. Seitenabweichung | 685.69 | m |  |  |
| WP5: kleinster Abstand | 394.78 | m | ≤ 500 m | OK |
| WP5: Höhenfehler beim Passieren (Soll 2526.246719160105 ft) | 14.93 | ft |  |  |
| WP5: IAS beim Passieren | 197.1 | kt |  |  |
| Strecke 4→5: max. Seitenabweichung | 765.26 | m |  |  |
| Seitenabweichung RMS (alle Strecken) | 161.35 | m |  |  |
| Höhenabweichung zur Wegpunkthöhe RMS | 408.67 | ft |  |  |
| Max. Querneigung | 30.22 | ° | ≤ 35° | OK |
| Min. IAS | 185.83 | kt |  |  |
| Max. IAS | 232.76 | kt |  |  |
| Max. VS (Betrag) | 2867.85 | ft/min |  |  |

## Gelände-Höhe

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 600.15 | s |  |  |
| Dauer nach Simulatoruhr | 600.15 | s |  |  |
| AGL-Sollwert (Datei-Gelände + Abstand) | 1000.0 | ft |  |  |
| AGL-Abweichung Mittel | 654.69 | ft |  |  |
| AGL-Abweichung Streuung | 357.55 | ft |  |  |
| Max. Unterschreitung des Sollwerts | 456.35 | ft | ≤ 200 ft | ABWEICHUNG |
| Max. Überschreitung des Sollwerts | 1202.06 | ft |  |  |
| Min. AGL | 543.65 | ft |  |  |
| Max. AGL | 2202.06 | ft |  |  |
| Zeitanteil innerhalb ±200 ft | 6.42 | % |  |  |
| Geländehöhe min | 445.78 | ft |  |  |
| Geländehöhe max | 1829.5 | ft |  |  |
| Max. VS (Betrag) | 1295.16 | ft/min |  |  |
| Min. IAS | 187.3 | kt |  |  |
| Max. IAS | 209.32 | kt |  |  |
| Max. Querneigung | 21.94 | ° |  |  |
| Max. Kursabweichung zum Beginn | 124.98 | ° |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
