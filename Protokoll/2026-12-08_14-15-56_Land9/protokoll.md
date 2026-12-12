# Flugtest-Protokoll 2026-12-08_14-15-56

- Flugzeug: **A320neo V2**
- Status: **ok**
- Start ab: Start
- Commit: `abdba68` (geänderte Dateien: 292)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 2000, "SideMeters": 25000, "ClickAutoThrottle": false, "StartAltitudeFeet": 3000, "Grossflugzeug": true, "OhneGelaende": true, "OhneFuenfeck": true, "TerrainStartAltFeet": 3000, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 25000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 3000 ft | 4.1 | 179.9 | 175.9 | ok |
| 2 | Manoever 1 | 180.0 | 229.3 | 49.3 | ok |
| 3 | Landevorbereitung AP/ATT/LVL | 229.3 | 379.0 | 149.6 | ok |
| 4 | Landung | 379.0 | 617.9 | 239.0 | ok |

## Gesamtergebnis: 16 Richtwerte erfüllt, 2 Abweichungen

- **Landung**: Aufsetzposition relativ zu P4 (vorwärts positiv) = 422.53 m (Richtwert 30–70 m)
- **Landung**: Sinkrate beim Aufsetzen = -454.82 ft/min (Richtwert ≥ -300)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 175.88 | s |  |  |
| Rollbeginn nach Klick | 2.09 | s |  |  |
| IAS beim Abheben | 163.67 | kt |  |  |
| Rollzeit bis Abheben | 28.14 | s |  |  |
| Rollstrecke bis Abheben | 1252.59 | m |  |  |
| Nicklage beim Abheben | -3.38 | ° |  |  |
| Max. Abweichung von der Mittellinie | 0.13 | m | ≤ 5 m | OK |
| Max. Kursabweichung beim Rollen | 0.05 | ° | ≤ 5° | OK |
| Zeit Abheben bis 200 ft AGL | 14.95 | s |  |  |
| Größtes Absacken im Steigflug | 0.49 | ft | ≤ 50 ft | OK |
| Min. VS im Steigflug | 57.52 | ft/min |  |  |
| Max. VS im Steigflug | 2213.32 | ft/min |  |  |
| Max. Nicklage | -2.25 | ° |  |  |
| Min. Nicklage | -5.7 | ° |  |  |
| Min. IAS in der Luft | 194.86 | kt |  |  |
| Max. IAS in der Luft | 282.8 | kt |  |  |
| Max. Querneigung | 0.99 | ° | ≤ 35° | OK |
| Überschwingen über 3000 ft | 0.0 | ft | ≤ 75 ft | OK |
| Zeit bis 3000 ft (±50 ft) | 158.5 | s |  |  |
| 3000 ft stabil erreicht | 1 |  | ja | OK |

## Manöver 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 3000.0 | ft |  |  |
| Starthöhe | 2996.33 | ft |  |  |
| Zielkurs | 60.0 | ° |  |  |
| Kurs zu Beginn | 74.2 | ° |  |  |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 28.6 | s | erreicht | OK |
| Max. VS (Betrag) | 64.7 | ft/min |  |  |
| Min. IAS | 248.4 | kt |  |  |
| Max. IAS | 252.98 | kt |  |  |
| Max. Nicklage | -2.16 | ° |  |  |
| Min. Nicklage | -2.51 | ° |  |  |
| Max. Querneigung | 14.35 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 20.03 | s |  |  |
| Kurs-Überschwingen | 0.0 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 1.85 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 0.8 | ft |  |  |
| Haltephase: max. VS (Betrag) | 20.22 | ft/min |  |  |
| Haltephase: VS Streuung | 9.82 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 1.53 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.69 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.01 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.03 | ° |  |  |

## Landevorbereitung AP/ATT/LVL

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Beobachtungsdauer | 149.64 | s |  |  |

## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 238.96 | s |  |  |
| Flugplatz | EDDV |  |  |  |
| Längste Landebahn | 3198.0 | m | ≥ 1000 m | OK |
| Länge der tatsächlich gewählten Bahn | 3198.2 | m |  |  |
| IAS bei 1000 ft AGL | 197.82 | kt |  |  |
| VS bei 1000 ft AGL | -863.05 | ft/min |  |  |
| IAS bei 500 ft AGL | 172.34 | kt |  |  |
| VS bei 500 ft AGL | -993.87 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 0.45 | ° |  |  |
| IAS bei 200 ft AGL | 155.74 | kt |  |  |
| VS bei 200 ft AGL | -1055.87 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 0.46 | ° |  |  |
| IAS bei 100 ft AGL | 152.53 | kt |  |  |
| VS bei 100 ft AGL | -871.49 | ft/min |  |  |
| IAS bei 50 ft AGL | 147.93 | kt |  |  |
| VS bei 50 ft AGL | -458.73 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.25 | ° |  |  |
| IAS bei 20 ft AGL | 143.33 | kt |  |  |
| VS bei 20 ft AGL | -449.94 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzposition relativ zu P4 (vorwärts positiv) | 422.53 | m | 30–70 m | ABWEICHUNG |
| Abstand zum Soll-Aufsetzpunkt längs der Bahn | 372.53 | m |  |  |
| Seitliche Abweichung beim Aufsetzen | 2.99 | m |  |  |
| Erster Bodenkontakt innerhalb der gewählten Bahn | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 201.05 | s |  |  |
| IAS beim Aufsetzen | 142.12 | kt |  |  |
| GS beim Aufsetzen | 141.73 | kt |  |  |
| Sinkrate beim Aufsetzen | -454.82 | ft/min | ≥ -300 | ABWEICHUNG |
| Nicklage beim Aufsetzen | -3.29 | ° |  |  |
| Querneigung beim Aufsetzen | 0.24 | ° |  |  |
| Max. G beim Aufsetzen | 1.37 | g |  |  |
| Klappenstufe beim Aufsetzen | 4.0 |  |  |  |
| Bugfahrwerk beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk links beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk rechts beim Aufsetzen | 100.0 | % |  |  |
| Bremsklappen beim Aufsetzen | 0.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 0.0 | × | 0 | OK |
| Größte Höhe beim Wiederabheben | 0.0 | ft AGL |  |  |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 27.56 | s |  |  |
| Ausrollstrecke | 961.77 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 0.73 | % |  |  |
| Klappenwechsel 0→2: höchste VS (−1/+5 s) | -247.71 | ft/min |  |  |
| Klappenwechsel 2→3: höchste VS (−1/+5 s) | -556.27 | ft/min |  |  |
| Klappenwechsel 3→4: höchste VS (−1/+5 s) | -667.42 | ft/min |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 105s:2 → 133s:3 → 164s:4 → 229s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
