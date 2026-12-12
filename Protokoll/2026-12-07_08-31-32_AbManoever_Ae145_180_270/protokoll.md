# Flugtest-Protokoll 2026-12-07_08-31-32

- Flugzeug: **Aero Ae145 - OM-NHS**
- Status: **unvollstaendig: siehe Phasen**
- Start ab: Manoever (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-07_08-24-00_Ae145_Basis`)
- Commit: `abdba68` (geänderte Dateien: 230)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": true, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": true, "OhneFuenfeck": true, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Manoever 1 | 145.3 | 468.9 | 323.6 | zeitueberschreitung |
| 2 | Manoever 2 | 468.9 | 749.4 | 280.5 | ok |
| 3 | Landevorbereitung AP/ATT/LVL | 749.5 | 844.7 | 95.3 | ok |
| 4 | Landung | 844.7 | 1232.2 | 387.5 | ok |

## Gesamtergebnis: 14 Richtwerte erfüllt, 5 Abweichungen

- **Manöver 1**: Höhen-Überschwingen = 58.68 ft (Richtwert ≤ 49 ft)
- **Manöver 1**: Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) = None s (Richtwert erreicht)
- **Manöver 1**: Haltephase: max. Höhenabweichung = 66.1 ft (Richtwert ≤ 30 ft)
- **Manöver 2**: Höhen-Überschwingen = 92.93 ft (Richtwert ≤ 48 ft)
- **Landung**: Aufsetzposition relativ zu P4 (vorwärts positiv) = 598.13 m (Richtwert 30–70 m)

**Es ist noch was zu verbessern.**


## Manöver 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 3000.0 | ft |  |  |
| Starthöhe | 2016.69 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 269.27 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 92.92 | s |  |  |
| Höhen-Überschwingen | 58.68 | ft | ≤ 49 ft | ABWEICHUNG |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | – | s | erreicht | ABWEICHUNG |
| Max. VS (Betrag) | 1018.19 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 191.65 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 6.0 |  |  |  |
| Min. IAS | 86.84 | kt |  |  |
| Max. IAS | 108.49 | kt |  |  |
| Max. Nicklage | 0.08 | ° |  |  |
| Min. Nicklage | -8.06 | ° |  |  |
| Max. Querneigung | 18.32 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 50.89 | s |  |  |
| Kurs-Überschwingen | 1.48 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 66.1 | ft | ≤ 30 ft | ABWEICHUNG |
| Haltephase: Höhe Streuung | 4.62 | ft |  |  |
| Haltephase: max. VS (Betrag) | 209.93 | ft/min |  |  |
| Haltephase: VS Streuung | 90.16 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.78 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 1.08 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.21 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.44 | ° |  |  |

## Manöver 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 2951.89 | ft |  |  |
| Zielkurs | 270.0 | ° |  |  |
| Kurs zu Beginn | 180.78 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 80.55 | s |  |  |
| Höhen-Überschwingen | 92.93 | ft | ≤ 48 ft | ABWEICHUNG |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 259.77 | s | erreicht | OK |
| Max. VS (Betrag) | 1062.44 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 187.09 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 5.0 |  |  |  |
| Min. IAS | 89.17 | kt |  |  |
| Max. IAS | 116.18 | kt |  |  |
| Max. Nicklage | 3.92 | ° |  |  |
| Min. Nicklage | -5.19 | ° |  |  |
| Max. Querneigung | 18.82 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 47.89 | s |  |  |
| Kurs-Überschwingen | 1.06 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 24.52 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 9.53 | ft |  |  |
| Haltephase: max. VS (Betrag) | 230.19 | ft/min |  |  |
| Haltephase: VS Streuung | 69.05 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.86 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.5 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.2 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.62 | ° |  |  |

## Landevorbereitung AP/ATT/LVL

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Beobachtungsdauer | 95.27 | s |  |  |

## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 387.46 | s |  |  |
| Flugplatz | EDDV |  |  |  |
| Längste Landebahn | 3198.0 | m | ≥ 1000 m | OK |
| Länge der tatsächlich gewählten Bahn | 3198.2 | m |  |  |
| IAS bei 1000 ft AGL | 99.96 | kt |  |  |
| VS bei 1000 ft AGL | -368.54 | ft/min |  |  |
| IAS bei 500 ft AGL | 98.92 | kt |  |  |
| VS bei 500 ft AGL | -393.52 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 0.18 | ° |  |  |
| IAS bei 200 ft AGL | 78.73 | kt |  |  |
| VS bei 200 ft AGL | -388.34 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 0.13 | ° |  |  |
| IAS bei 100 ft AGL | 78.32 | kt |  |  |
| VS bei 100 ft AGL | -378.55 | ft/min |  |  |
| IAS bei 50 ft AGL | 78.95 | kt |  |  |
| VS bei 50 ft AGL | -383.83 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.05 | ° |  |  |
| IAS bei 20 ft AGL | 79.34 | kt |  |  |
| VS bei 20 ft AGL | -364.25 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzposition relativ zu P4 (vorwärts positiv) | 598.13 | m | 30–70 m | ABWEICHUNG |
| Abstand zum Soll-Aufsetzpunkt längs der Bahn | 548.13 | m |  |  |
| Seitliche Abweichung beim Aufsetzen | 3.87 | m |  |  |
| Erster Bodenkontakt innerhalb der gewählten Bahn | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 359.12 | s |  |  |
| IAS beim Aufsetzen | 76.28 | kt |  |  |
| GS beim Aufsetzen | 77.37 | kt |  |  |
| Sinkrate beim Aufsetzen | -148.79 | ft/min | ≥ -300 | OK |
| Nicklage beim Aufsetzen | -2.19 | ° |  |  |
| Querneigung beim Aufsetzen | 0.02 | ° |  |  |
| Max. G beim Aufsetzen | 1.17 | g |  |  |
| Klappenstufe beim Aufsetzen | 2.0 |  |  |  |
| Bugfahrwerk beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk links beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk rechts beim Aufsetzen | 100.0 | % |  |  |
| Bremsklappen beim Aufsetzen | 0.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 0.0 | × | 0 | OK |
| Größte Höhe beim Wiederabheben | 0.0 | ft AGL |  |  |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 17.6 | s |  |  |
| Ausrollstrecke | 359.18 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 7.51 | % |  |  |
| Klappenwechsel 0→1: höchste VS (−1/+5 s) | -292.53 | ft/min |  |  |
| Klappenwechsel 1→2: höchste VS (−1/+5 s) | -191.67 | ft/min |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 171s:1 → 228s:2 → 377s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
