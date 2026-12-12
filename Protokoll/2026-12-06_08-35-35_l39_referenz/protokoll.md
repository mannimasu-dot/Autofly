# Flugtest-Protokoll 2026-12-06_08-35-35

- Flugzeug: **L-39 Albatros**
- Status: **ok**
- Start ab: Start
- Commit: `abdba68` (geänderte Dateien: 198)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": true, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": true, "OhneFuenfeck": true, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 2000 ft | 4.1 | 211.0 | 206.9 | ok |
| 2 | Manoever 1 | 211.1 | 412.3 | 201.2 | ok |
| 3 | Manoever 2 | 412.3 | 537.8 | 125.5 | ok |
| 4 | Manoever 3 | 537.8 | 646.7 | 108.9 | ok |
| 5 | Manoever 4 | 646.8 | 781.4 | 134.7 | ok |
| 6 | Manoever 5 | 781.4 | 950.8 | 169.3 | ok |
| 7 | Manoever 6 | 950.8 | 1151.1 | 200.4 | ok |
| 8 | Landevorbereitung AP/ATT/LVL | 1151.1 | 1272.8 | 121.7 | ok |
| 9 | Landung | 1272.8 | 1566.3 | 293.5 | ok |

## Gesamtergebnis: 44 Richtwerte erfüllt, 3 Abweichungen

- **Start**: Größtes Absacken im Steigflug = 58.84 ft (Richtwert ≤ 50 ft)
- **Landung**: Aufsetzposition relativ zu P4 (vorwärts positiv) = 688.99 m (Richtwert 30–70 m)
- **Landung**: Prellen (Wiederabheben nach Aufsetzen) = 2.0 × (Richtwert 0)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 206.92 | s |  |  |
| Rollbeginn nach Klick | 7.71 | s |  |  |
| IAS beim Abheben | 113.61 | kt |  |  |
| Rollzeit bis Abheben | 18.22 | s |  |  |
| Rollstrecke bis Abheben | 544.97 | m |  |  |
| Nicklage beim Abheben | -3.28 | ° |  |  |
| Max. Abweichung von der Mittellinie | 0.19 | m | ≤ 5 m | OK |
| Max. Kursabweichung beim Rollen | 0.05 | ° | ≤ 5° | OK |
| Zeit Abheben bis 200 ft AGL | 13.08 | s |  |  |
| Größtes Absacken im Steigflug | 58.84 | ft | ≤ 50 ft | ABWEICHUNG |
| Min. VS im Steigflug | -650.59 | ft/min |  |  |
| Max. VS im Steigflug | 2171.73 | ft/min |  |  |
| Max. Nicklage | 1.18 | ° |  |  |
| Min. Nicklage | -9.51 | ° |  |  |
| Min. IAS in der Luft | 138.57 | kt |  |  |
| Max. IAS in der Luft | 216.37 | kt |  |  |
| Max. Querneigung | 0.59 | ° | ≤ 35° | OK |
| Überschwingen über 2000 ft | 14.03 | ft | ≤ 75 ft | OK |
| Zeit bis 2000 ft (±50 ft) | 173.8 | s |  |  |
| 2000 ft stabil erreicht | 1 |  | ja | OK |

## Manöver 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 1000.0 | ft |  |  |
| Starthöhe | 2012.92 | ft |  |  |
| Zielkurs | 60.0 | ° |  |  |
| Kurs zu Beginn | 254.04 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 88.33 | s |  |  |
| Höhen-Überschwingen | 36.86 | ft | ≤ 51 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 180.48 | s | erreicht | OK |
| Max. VS (Betrag) | 1431.4 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 243.37 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 11.0 |  |  |  |
| Min. IAS | 181.76 | kt |  |  |
| Max. IAS | 203.3 | kt |  |  |
| Max. Nicklage | 3.55 | ° |  |  |
| Min. Nicklage | -3.92 | ° |  |  |
| Max. Querneigung | 21.89 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 102.45 | s |  |  |
| Kurs-Überschwingen | 0.7 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 14.52 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 6.32 | ft |  |  |
| Haltephase: max. VS (Betrag) | 202.57 | ft/min |  |  |
| Haltephase: VS Streuung | 88.24 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.61 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 2.01 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.26 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.4 | ° |  |  |

## Manöver 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 1500.0 | ft |  |  |
| Starthöhe | 992.28 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 34.95 | s |  |  |
| Höhen-Überschwingen | 17.96 | ft | ≤ 25 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 104.87 | s | erreicht | OK |
| Max. VS (Betrag) | 1064.11 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 170.13 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 4.0 |  |  |  |
| Min. IAS | 189.14 | kt |  |  |
| Max. IAS | 199.27 | kt |  |  |
| Max. Nicklage | -0.09 | ° |  |  |
| Min. Nicklage | -4.4 | ° |  |  |
| Max. Querneigung | 1.02 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 7.94 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 3.12 | ft |  |  |
| Haltephase: max. VS (Betrag) | 53.34 | ft/min |  |  |
| Haltephase: VS Streuung | 20.14 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.22 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.44 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.14 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.15 | ° |  |  |

## Manöver 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 1492.27 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 60.22 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 42.96 | s |  |  |
| Höhen-Überschwingen | 25.1 | ft | ≤ 25 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 88.31 | s | erreicht | OK |
| Max. VS (Betrag) | 1099.36 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 144.23 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 2.0 |  |  |  |
| Min. IAS | 190.71 | kt |  |  |
| Max. IAS | 198.32 | kt |  |  |
| Max. Nicklage | -0.12 | ° |  |  |
| Min. Nicklage | -4.24 | ° |  |  |
| Max. Querneigung | 20.92 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 80.05 | s |  |  |
| Kurs-Überschwingen | 0.44 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 11.96 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 6.06 | ft |  |  |
| Haltephase: max. VS (Betrag) | 160.16 | ft/min |  |  |
| Haltephase: VS Streuung | 91.06 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 1.74 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 2.06 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.22 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.22 | ° |  |  |

## Manöver 4

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 3000.0 | ft |  |  |
| Starthöhe | 1994.87 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 67.77 | s |  |  |
| Höhen-Überschwingen | 22.01 | ft | ≤ 50 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 114.02 | s | erreicht | OK |
| Max. VS (Betrag) | 1258.98 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 240.03 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 4.0 |  |  |  |
| Min. IAS | 184.39 | kt |  |  |
| Max. IAS | 207.63 | kt |  |  |
| Max. Nicklage | -0.29 | ° |  |  |
| Min. Nicklage | -4.56 | ° |  |  |
| Max. Querneigung | 1.3 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 16.98 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 8.66 | ft |  |  |
| Haltephase: max. VS (Betrag) | 217.88 | ft/min |  |  |
| Haltephase: VS Streuung | 107.58 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.13 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 1.6 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.27 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.53 | ° |  |  |

## Manöver 5

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 2991.9 | ft |  |  |
| Zielkurs | 0.0 | ° |  |  |
| Kurs zu Beginn | 180.09 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 79.14 | s |  |  |
| Höhen-Überschwingen | 18.0 | ft | ≤ 50 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 148.62 | s | erreicht | OK |
| Max. VS (Betrag) | 1521.8 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 304.18 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 4.0 |  |  |  |
| Min. IAS | 183.72 | kt |  |  |
| Max. IAS | 201.08 | kt |  |  |
| Max. Nicklage | 3.23 | ° |  |  |
| Min. Nicklage | -3.56 | ° |  |  |
| Max. Querneigung | 20.81 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 111.2 | s |  |  |
| Kurs-Überschwingen | 0.56 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 7.78 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 3.26 | ft |  |  |
| Haltephase: max. VS (Betrag) | 91.69 | ft/min |  |  |
| Haltephase: VS Streuung | 46.52 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.56 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 1.37 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.18 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.19 | ° |  |  |

## Manöver 6

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 500.0 | ft |  |  |
| Starthöhe | 2004.75 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 359.86 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 125.44 | s |  |  |
| Höhen-Überschwingen | 20.15 | ft | ≤ 75 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 179.69 | s | erreicht | OK |
| Max. VS (Betrag) | 1390.37 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 309.67 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 5.0 |  |  |  |
| Min. IAS | 179.59 | kt |  |  |
| Max. IAS | 205.78 | kt |  |  |
| Max. Nicklage | 3.43 | ° |  |  |
| Min. Nicklage | -2.75 | ° |  |  |
| Max. Querneigung | 21.27 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 109.68 | s |  |  |
| Kurs-Überschwingen | 0.39 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 13.05 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 6.68 | ft |  |  |
| Haltephase: max. VS (Betrag) | 245.18 | ft/min |  |  |
| Haltephase: VS Streuung | 121.95 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.38 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 2.92 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.26 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.54 | ° |  |  |

## Landevorbereitung AP/ATT/LVL

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Beobachtungsdauer | 121.65 | s |  |  |

## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 293.52 | s |  |  |
| Flugplatz | EDDV |  |  |  |
| Längste Landebahn | 3198.0 | m | ≥ 1000 m | OK |
| Länge der tatsächlich gewählten Bahn | 3198.2 | m |  |  |
| IAS bei 1000 ft AGL | 124.02 | kt |  |  |
| VS bei 1000 ft AGL | -513.3 | ft/min |  |  |
| IAS bei 500 ft AGL | 125.86 | kt |  |  |
| VS bei 500 ft AGL | -517.07 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 0.26 | ° |  |  |
| IAS bei 200 ft AGL | 123.96 | kt |  |  |
| VS bei 200 ft AGL | -625.74 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 0.68 | ° |  |  |
| IAS bei 100 ft AGL | 124.41 | kt |  |  |
| VS bei 100 ft AGL | -638.44 | ft/min |  |  |
| IAS bei 50 ft AGL | 124.51 | kt |  |  |
| VS bei 50 ft AGL | -633.98 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.16 | ° |  |  |
| IAS bei 20 ft AGL | 124.22 | kt |  |  |
| VS bei 20 ft AGL | -613.04 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzposition relativ zu P4 (vorwärts positiv) | 688.99 | m | 30–70 m | ABWEICHUNG |
| Abstand zum Soll-Aufsetzpunkt längs der Bahn | 638.99 | m |  |  |
| Seitliche Abweichung beim Aufsetzen | 1.45 | m |  |  |
| Erster Bodenkontakt innerhalb der gewählten Bahn | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 267.72 | s |  |  |
| IAS beim Aufsetzen | 103.24 | kt |  |  |
| GS beim Aufsetzen | 102.45 | kt |  |  |
| Sinkrate beim Aufsetzen | -291.18 | ft/min | ≥ -300 | OK |
| Nicklage beim Aufsetzen | -3.97 | ° |  |  |
| Querneigung beim Aufsetzen | 0.2 | ° |  |  |
| Max. G beim Aufsetzen | 1.65 | g |  |  |
| Klappenstufe beim Aufsetzen | 2.0 |  |  |  |
| Bugfahrwerk beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk links beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk rechts beim Aufsetzen | 100.0 | % |  |  |
| Bremsklappen beim Aufsetzen | 0.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 2.0 | × | 0 | ABWEICHUNG |
| Größte Höhe beim Wiederabheben | 17.49 | ft AGL |  |  |
| Längste gemessene Luftphase bis zum erneuten Aufsetzen | 5.18 | s |  |  |
| Zweiter Bodenkontakt nach dem ersten Aufsetzen | 0.74 | s |  |  |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 15.41 | s |  |  |
| Ausrollstrecke | 457.96 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 15.95 | % |  |  |
| Klappenwechsel 0→1: höchste VS (−1/+5 s) | 677.11 | ft/min |  |  |
| Klappenwechsel 1→2: höchste VS (−1/+5 s) | -192.73 | ft/min |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 62s:1 → 137s:2 → 283s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
