# Flugtest-Protokoll 2026-12-07_10-22-11

- Flugzeug: **AT802 Aerial Application Sprayer**
- Status: **ok**
- Start ab: Start
- Commit: `abdba68` (geänderte Dateien: 237)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": true, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": true, "OhneFuenfeck": true, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 2000 ft | 4.1 | 149.6 | 145.5 | ok |
| 2 | Manoever 1 | 149.8 | 263.6 | 113.8 | ok |
| 3 | Manoever 2 | 263.7 | 443.9 | 180.3 | ok |
| 4 | Manoever 3 | 444.0 | 556.6 | 112.7 | ok |
| 5 | Landevorbereitung AP/ATT/LVL | 556.6 | 636.6 | 79.9 | ok |
| 6 | Landung | 636.6 | 1130.4 | 493.8 | ok |

## Gesamtergebnis: 29 Richtwerte erfüllt, 2 Abweichungen

- **Landung**: Aufsetzposition relativ zu P4 (vorwärts positiv) = 660.87 m (Richtwert 30–70 m)
- **Landung**: Prellen (Wiederabheben nach Aufsetzen) = 1.0 × (Richtwert 0)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 145.51 | s |  |  |
| Rollbeginn nach Klick | 8.22 | s |  |  |
| IAS beim Abheben | 69.73 | kt |  |  |
| Rollzeit bis Abheben | 9.95 | s |  |  |
| Rollstrecke bis Abheben | 204.84 | m |  |  |
| Nicklage beim Abheben | -9.81 | ° |  |  |
| Max. Abweichung von der Mittellinie | 2.63 | m | ≤ 5 m | OK |
| Max. Kursabweichung beim Rollen | 2.32 | ° | ≤ 5° | OK |
| Zeit Abheben bis 200 ft AGL | 6.82 | s |  |  |
| Größtes Absacken im Steigflug | 0.17 | ft | ≤ 50 ft | OK |
| Min. VS im Steigflug | 14.57 | ft/min |  |  |
| Max. VS im Steigflug | 2133.8 | ft/min |  |  |
| Max. Nicklage | 0.24 | ° |  |  |
| Min. Nicklage | -23.37 | ° |  |  |
| Min. IAS in der Luft | 71.93 | kt |  |  |
| Max. IAS in der Luft | 133.28 | kt |  |  |
| Max. Querneigung | 5.26 | ° | ≤ 35° | OK |
| Überschwingen über 2000 ft | 14.08 | ft | ≤ 75 ft | OK |
| Zeit bis 2000 ft (±50 ft) | 125.07 | s |  |  |
| 2000 ft stabil erreicht | 1 |  | ja | OK |

## Manöver 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 1000.0 | ft |  |  |
| Starthöhe | 2014.13 | ft |  |  |
| Zielkurs | 60.0 | ° |  |  |
| Kurs zu Beginn | 74.03 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 67.62 | s |  |  |
| Höhen-Überschwingen | 5.29 | ft | ≤ 51 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 93.15 | s | erreicht | OK |
| Max. VS (Betrag) | 1025.8 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 186.65 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 133.34 | kt |  |  |
| Max. IAS | 145.85 | kt |  |  |
| Max. Nicklage | 5.5 | ° |  |  |
| Min. Nicklage | 0.21 | ° |  |  |
| Max. Querneigung | 9.11 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 16.89 | s |  |  |
| Kurs-Überschwingen | 0.8 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 5.29 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 0.41 | ft |  |  |
| Haltephase: max. VS (Betrag) | 48.44 | ft/min |  |  |
| Haltephase: VS Streuung | 20.6 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.71 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.58 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.02 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.29 | ° |  |  |

## Manöver 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 3000.0 | ft |  |  |
| Starthöhe | 996.33 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 59.57 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 123.44 | s |  |  |
| Höhen-Überschwingen | 17.36 | ft | ≤ 100 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 159.6 | s | erreicht | OK |
| Max. VS (Betrag) | 1017.03 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 292.92 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 117.64 | kt |  |  |
| Max. IAS | 140.08 | kt |  |  |
| Max. Nicklage | 1.0 | ° |  |  |
| Min. Nicklage | -5.46 | ° |  |  |
| Max. Querneigung | 24.58 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 71.72 | s |  |  |
| Kurs-Überschwingen | 0.44 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 17.36 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.66 | ft |  |  |
| Haltephase: max. VS (Betrag) | 47.67 | ft/min |  |  |
| Haltephase: VS Streuung | 20.05 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.44 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 1.05 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.04 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.26 | ° |  |  |

## Manöver 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 3011.78 | ft |  |  |
| Zielkurs | 270.0 | ° |  |  |
| Kurs zu Beginn | 180.22 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 65.16 | s |  |  |
| Höhen-Überschwingen | 9.1 | ft | ≤ 51 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 91.99 | s | erreicht | OK |
| Max. VS (Betrag) | 1007.78 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 181.9 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 135.15 | kt |  |  |
| Max. IAS | 145.67 | kt |  |  |
| Max. Nicklage | 5.88 | ° |  |  |
| Min. Nicklage | 0.43 | ° |  |  |
| Max. Querneigung | 24.71 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 39.63 | s |  |  |
| Kurs-Überschwingen | 0.08 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 9.1 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.09 | ft |  |  |
| Haltephase: max. VS (Betrag) | 43.44 | ft/min |  |  |
| Haltephase: VS Streuung | 21.95 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.46 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.45 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.01 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.21 | ° |  |  |

## Landevorbereitung AP/ATT/LVL

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Beobachtungsdauer | 79.92 | s |  |  |

## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 493.82 | s |  |  |
| Flugplatz | EDDV |  |  |  |
| Längste Landebahn | 3198.0 | m | ≥ 1000 m | OK |
| Länge der tatsächlich gewählten Bahn | 3198.2 | m |  |  |
| IAS bei 1000 ft AGL | 111.94 | kt |  |  |
| VS bei 1000 ft AGL | -420.27 | ft/min |  |  |
| IAS bei 500 ft AGL | 99.93 | kt |  |  |
| VS bei 500 ft AGL | -399.63 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 3.14 | ° |  |  |
| IAS bei 200 ft AGL | 93.71 | kt |  |  |
| VS bei 200 ft AGL | -454.37 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 2.09 | ° |  |  |
| IAS bei 100 ft AGL | 94.31 | kt |  |  |
| VS bei 100 ft AGL | -465.27 | ft/min |  |  |
| IAS bei 50 ft AGL | 94.46 | kt |  |  |
| VS bei 50 ft AGL | -469.4 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 2.31 | ° |  |  |
| IAS bei 20 ft AGL | 94.33 | kt |  |  |
| VS bei 20 ft AGL | -394.69 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzposition relativ zu P4 (vorwärts positiv) | 660.87 | m | 30–70 m | ABWEICHUNG |
| Abstand zum Soll-Aufsetzpunkt längs der Bahn | 610.87 | m |  |  |
| Seitliche Abweichung beim Aufsetzen | 7.76 | m |  |  |
| Erster Bodenkontakt innerhalb der gewählten Bahn | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 468.19 | s |  |  |
| IAS beim Aufsetzen | 79.92 | kt |  |  |
| GS beim Aufsetzen | 78.74 | kt |  |  |
| Sinkrate beim Aufsetzen | -206.43 | ft/min | ≥ -300 | OK |
| Nicklage beim Aufsetzen | 0.42 | ° |  |  |
| Querneigung beim Aufsetzen | 1.76 | ° |  |  |
| Max. G beim Aufsetzen | 1.15 | g |  |  |
| Klappenstufe beim Aufsetzen | 2.0 |  |  |  |
| Bugfahrwerk beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk links beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk rechts beim Aufsetzen | 100.0 | % |  |  |
| Bremsklappen beim Aufsetzen | 0.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 1.0 | × | 0 | ABWEICHUNG |
| Größte Höhe beim Wiederabheben | 18.39 | ft AGL |  |  |
| Längste gemessene Luftphase bis zum erneuten Aufsetzen | 5.66 | s |  |  |
| Zweiter Bodenkontakt nach dem ersten Aufsetzen | 5.89 | s |  |  |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 15.35 | s |  |  |
| Ausrollstrecke | 375.37 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 33.29 | % |  |  |
| Klappenwechsel 0→1: höchste VS (−1/+5 s) | -132.79 | ft/min |  |  |
| Klappenwechsel 1→2: höchste VS (−1/+5 s) | 202.78 | ft/min |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 301s:1 → 348s:2 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
