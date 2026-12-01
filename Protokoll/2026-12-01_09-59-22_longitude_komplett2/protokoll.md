# Flugtest-Protokoll 2026-12-01_09-59-22

- Flugzeug: **Asobo Cessna Citation Longitude Passengers**
- Status: **ok**
- Start ab: Start
- Commit: `456efe7` (geänderte Dateien: 29)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 1500 ft | 4.0 | 176.5 | 172.5 | ok |
| 2 | Manoever 1 | 176.6 | 267.2 | 90.6 | ok |
| 3 | Manoever 2 | 267.3 | 363.0 | 95.7 | ok |
| 4 | Manoever 3 | 363.0 | 498.0 | 135.0 | ok |
| 5 | Manoever 4 | 498.0 | 618.6 | 120.6 | ok |
| 6 | Manoever 5 | 618.6 | 779.2 | 160.6 | ok |
| 7 | Manoever 6 | 779.3 | 938.5 | 159.3 | ok |
| 8 | Fuenfeck-Route | 938.5 | 1336.9 | 398.3 | ok |
| 9 | Gelaende-Hoehe 10 min | 1401.0 | 2006.0 | 605.0 | ok |
| 10 | Landung | 2006.0 | 2456.0 | 450.0 | ok |

## Gesamtergebnis: 47 Richtwerte erfüllt, 6 Abweichungen

- **Manöver 3**: Höhen-Überschwingen = 61.28 ft (Richtwert ≤ 24 ft)
- **Fünfeck-Route**: Wegpunkte passiert (≤ 500 m) = 2 von 5 (Richtwert 5)
- **Fünfeck-Route**: WP2: kleinster Abstand = 622.51 m (Richtwert ≤ 500 m)
- **Fünfeck-Route**: WP3: kleinster Abstand = 661.98 m (Richtwert ≤ 500 m)
- **Fünfeck-Route**: WP4: kleinster Abstand = 637.64 m (Richtwert ≤ 500 m)
- **Landung**: Prellen (Wiederabheben nach Aufsetzen) = 1.0 × (Richtwert 0)


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 172.52 | s |  |  |
| Rollbeginn nach Klick | 8.35 | s |  |  |
| IAS beim Abheben | 142.01 | kt |  |  |
| Rollzeit bis Abheben | 28.32 | s |  |  |
| Rollstrecke bis Abheben | 1093.89 | m |  |  |
| Nicklage beim Abheben | -5.05 | ° |  |  |
| Max. Abweichung von der Mittellinie | 0.43 | m | ≤ 5 m | OK |
| Max. Kursabweichung beim Rollen | 0.03 | ° | ≤ 5° | OK |
| Zeit Abheben bis 200 ft AGL | 14.98 | s |  |  |
| Größtes Absacken im Steigflug | 29.07 | ft | ≤ 50 ft | OK |
| Min. VS im Steigflug | -117.29 | ft/min |  |  |
| Max. VS im Steigflug | 3354.62 | ft/min |  |  |
| Max. Nicklage | -0.48 | ° |  |  |
| Min. Nicklage | -13.24 | ° |  |  |
| Min. IAS in der Luft | 176.88 | kt |  |  |
| Max. IAS in der Luft | 243.12 | kt |  |  |
| Max. Querneigung | 0.43 | ° | ≤ 35° | OK |
| Überschwingen über 1500 ft | 61.18 | ft | ≤ 75 ft | OK |
| Zeit bis 1500 ft (±50 ft) | 104.09 | s |  |  |
| 1500 ft stabil erreicht | 1 |  | ja | OK |

## Manöver 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 1000.0 | ft |  |  |
| Starthöhe | 1532.03 | ft |  |  |
| Zielkurs | 60.0 | ° |  |  |
| Kurs zu Beginn | 73.96 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 44.58 | s |  |  |
| Höhen-Überschwingen | 16.44 | ft | ≤ 27 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 69.96 | s | erreicht | OK |
| Max. VS (Betrag) | 1131.23 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 79.96 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 227.49 | kt |  |  |
| Max. IAS | 247.46 | kt |  |  |
| Max. Nicklage | 1.87 | ° |  |  |
| Min. Nicklage | -1.34 | ° |  |  |
| Max. Querneigung | 12.6 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 20.54 | s |  |  |
| Kurs-Überschwingen | 0.52 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 16.44 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 2.19 | ft |  |  |
| Haltephase: max. VS (Betrag) | 79.35 | ft/min |  |  |
| Haltephase: VS Streuung | 21.6 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.52 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 1.34 | kt |  |  |

## Manöver 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 1500.0 | ft |  |  |
| Starthöhe | 983.91 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 52.71 | s |  |  |
| Höhen-Überschwingen | 11.12 | ft | ≤ 26 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 75.02 | s | erreicht | OK |
| Max. VS (Betrag) | 905.95 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 56.75 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 206.33 | kt |  |  |
| Max. IAS | 227.48 | kt |  |  |
| Max. Nicklage | -1.28 | ° |  |  |
| Min. Nicklage | -4.08 | ° |  |  |
| Max. Querneigung | 0.33 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 11.12 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 4.4 | ft |  |  |
| Haltephase: max. VS (Betrag) | 64.73 | ft/min |  |  |
| Haltephase: VS Streuung | 16.98 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.17 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 1.57 | kt |  |  |

## Manöver 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 1511.13 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 59.9 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 51.2 | s |  |  |
| Höhen-Überschwingen | 61.28 | ft | ≤ 24 ft | ABWEICHUNG |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 114.32 | s | erreicht | OK |
| Max. VS (Betrag) | 919.42 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 141.59 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 1.0 |  |  |  |
| Min. IAS | 211.12 | kt |  |  |
| Max. IAS | 235.51 | kt |  |  |
| Max. Nicklage | -0.68 | ° |  |  |
| Min. Nicklage | -4.7 | ° |  |  |
| Max. Querneigung | 20.61 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 88.93 | s |  |  |
| Kurs-Überschwingen | 0.34 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 23.7 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 3.49 | ft |  |  |
| Haltephase: max. VS (Betrag) | 79.24 | ft/min |  |  |
| Haltephase: VS Streuung | 22.86 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.34 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.51 | kt |  |  |

## Manöver 4

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 3000.0 | ft |  |  |
| Starthöhe | 2010.83 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 64.23 | s |  |  |
| Höhen-Überschwingen | 27.26 | ft | ≤ 49 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 99.9 | s | erreicht | OK |
| Max. VS (Betrag) | 1263.83 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 87.41 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 201.59 | kt |  |  |
| Max. IAS | 235.51 | kt |  |  |
| Max. Nicklage | -1.04 | ° |  |  |
| Min. Nicklage | -4.92 | ° |  |  |
| Max. Querneigung | 0.47 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 27.26 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 5.52 | ft |  |  |
| Haltephase: max. VS (Betrag) | 97.56 | ft/min |  |  |
| Haltephase: VS Streuung | 18.54 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.08 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 2.98 | kt |  |  |

## Manöver 5

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 3027.16 | ft |  |  |
| Zielkurs | 0.0 | ° |  |  |
| Kurs zu Beginn | 180.02 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 59.61 | s |  |  |
| Höhen-Überschwingen | 12.29 | ft | ≤ 51 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 139.87 | s | erreicht | OK |
| Max. VS (Betrag) | 1560.65 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 116.29 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 217.09 | kt |  |  |
| Max. IAS | 240.21 | kt |  |  |
| Max. Nicklage | 2.28 | ° |  |  |
| Min. Nicklage | -1.85 | ° |  |  |
| Max. Querneigung | 20.73 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 131.31 | s |  |  |
| Kurs-Überschwingen | 0.02 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 5.03 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 0.65 | ft |  |  |
| Haltephase: max. VS (Betrag) | 34.25 | ft/min |  |  |
| Haltephase: VS Streuung | 19.28 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 1.44 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.75 | kt |  |  |

## Manöver 6

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 500.0 | ft |  |  |
| Starthöhe | 2002.2 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 0.03 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 69.15 | s |  |  |
| Höhen-Überschwingen | 18.41 | ft | ≤ 75 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 138.51 | s | erreicht | OK |
| Max. VS (Betrag) | 1843.06 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 155.14 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 1.0 |  |  |  |
| Min. IAS | 216.52 | kt |  |  |
| Max. IAS | 246.28 | kt |  |  |
| Max. Nicklage | 2.88 | ° |  |  |
| Min. Nicklage | -1.67 | ° |  |  |
| Max. Querneigung | 20.77 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 130.11 | s |  |  |
| Kurs-Überschwingen | 0.05 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 3.22 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.63 | ft |  |  |
| Haltephase: max. VS (Betrag) | 77.49 | ft/min |  |  |
| Haltephase: VS Streuung | 19.47 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 1.43 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.86 | kt |  |  |

## Fünfeck-Route

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 398.34 | s |  |  |
| Wegpunkte passiert (≤ 500 m) | 2 | von 5 | 5 | ABWEICHUNG |
| WP1: kleinster Abstand | 363.21 | m | ≤ 500 m | OK |
| WP1: Höhenfehler beim Passieren (Soll 1500 ft) | -58.96 | ft |  |  |
| WP1: IAS beim Passieren | 241.71 | kt |  |  |
| WP2: kleinster Abstand | 622.51 | m | ≤ 500 m | ABWEICHUNG |
| WP2: Höhenfehler beim Passieren (Soll 2000 ft) | -76.01 | ft |  |  |
| WP2: IAS beim Passieren | 222.19 | kt |  |  |
| Strecke 1→2: max. Seitenabweichung | 518.03 | m |  |  |
| WP3: kleinster Abstand | 661.98 | m | ≤ 500 m | ABWEICHUNG |
| WP3: Höhenfehler beim Passieren (Soll 1200 ft) | -92.16 | ft |  |  |
| WP3: IAS beim Passieren | 227.45 | kt |  |  |
| Strecke 2→3: max. Seitenabweichung | 529.7 | m |  |  |
| WP4: kleinster Abstand | 637.64 | m | ≤ 500 m | ABWEICHUNG |
| WP4: Höhenfehler beim Passieren (Soll 2500 ft) | -92.82 | ft |  |  |
| WP4: IAS beim Passieren | 237.4 | kt |  |  |
| Strecke 3→4: max. Seitenabweichung | 540.68 | m |  |  |
| WP5: kleinster Abstand | 362.07 | m | ≤ 500 m | OK |
| WP5: Höhenfehler beim Passieren (Soll 1800 ft) | 25.59 | ft |  |  |
| WP5: IAS beim Passieren | 238.25 | kt |  |  |
| Strecke 4→5: max. Seitenabweichung | 513.67 | m |  |  |
| Seitenabweichung RMS (alle Strecken) | 207.45 | m |  |  |
| Höhenabweichung zur Wegpunkthöhe RMS | 563.68 | ft |  |  |
| Max. Querneigung | 29.26 | ° | ≤ 35° | OK |
| Min. IAS | 216.66 | kt |  |  |
| Max. IAS | 247.65 | kt |  |  |
| Max. VS (Betrag) | 1810.44 | ft/min |  |  |

## Gelände-Höhe

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 604.98 | s |  |  |
| AGL-Sollwert (Datei-Gelände + Abstand) | 1000.0 | ft |  |  |
| AGL-Abweichung Mittel | 456.01 | ft |  |  |
| AGL-Abweichung Streuung | 175.6 | ft |  |  |
| Max. Unterschreitung des Sollwerts | 23.1 | ft | ≤ 200 ft | OK |
| Max. Überschreitung des Sollwerts | 880.56 | ft |  |  |
| Min. AGL | 976.9 | ft |  |  |
| Max. AGL | 1880.56 | ft |  |  |
| Zeitanteil innerhalb ±200 ft | 3.93 | % |  |  |
| Geländehöhe min | 408.62 | ft |  |  |
| Geländehöhe max | 1063.12 | ft |  |  |
| Max. VS (Betrag) | 1168.81 | ft/min |  |  |
| Min. IAS | 205.43 | kt |  |  |
| Max. IAS | 236.7 | kt |  |  |
| Max. Querneigung | 20.67 | ° |  |  |
| Max. Kursabweichung zum Beginn | 137.91 | ° |  |  |

## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 450.01 | s |  |  |
| Flugplatz | EDBC |  |  |  |
| Längste Landebahn | 2498.0 | m | ≥ 1000 m | OK |
| IAS bei 1000 ft AGL | 149.63 | kt |  |  |
| VS bei 1000 ft AGL | -752.06 | ft/min |  |  |
| IAS bei 500 ft AGL | 140.15 | kt |  |  |
| VS bei 500 ft AGL | -330.24 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 3.2 | ° |  |  |
| IAS bei 200 ft AGL | 130.16 | kt |  |  |
| VS bei 200 ft AGL | -918.86 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 0.23 | ° |  |  |
| IAS bei 100 ft AGL | 129.05 | kt |  |  |
| VS bei 100 ft AGL | -866.93 | ft/min |  |  |
| IAS bei 50 ft AGL | 128.48 | kt |  |  |
| VS bei 50 ft AGL | -847.46 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.04 | ° |  |  |
| IAS bei 20 ft AGL | 127.09 | kt |  |  |
| VS bei 20 ft AGL | -897.47 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 426.11 | s |  |  |
| IAS beim Aufsetzen | 117.48 | kt |  |  |
| GS beim Aufsetzen | 119.82 | kt |  |  |
| Sinkrate beim Aufsetzen | -159.08 | ft/min | ≥ -300 | OK |
| Nicklage beim Aufsetzen | -5.14 | ° |  |  |
| Querneigung beim Aufsetzen | 0.0 | ° |  |  |
| Max. G beim Aufsetzen | 1.2 | g |  |  |
| Klappen beim Aufsetzen | 3.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 1.0 | × | 0 | ABWEICHUNG |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 13.45 | s |  |  |
| Ausrollstrecke | 469.49 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 5.64 | % |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 338s:1 → 360s:2 → 382s:3 → 440s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
