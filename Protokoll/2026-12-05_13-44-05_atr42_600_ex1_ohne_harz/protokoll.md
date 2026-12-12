# Flugtest-Protokoll 2026-12-05_13-44-05

- Flugzeug: **ATR 42-600 Highline 02**
- Status: **ok**
- Start ab: Start
- Commit: `abdba68` (geänderte Dateien: 167)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 1016, "SideMeters": 25000, "ClickAutoThrottle": true, "StartAltitudeFeet": 5000, "Grossflugzeug": true, "OhneGelaende": true, "TerrainStartAltFeet": 3000, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 25000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 5000 ft | 4.0 | 388.7 | 384.7 | ok |
| 2 | Manoever 1 | 388.8 | 564.7 | 175.9 | ok |
| 3 | Manoever 2 | 564.8 | 1016.4 | 451.6 | ok |
| 4 | Manoever 3 | 1016.4 | 1350.9 | 334.5 | ok |
| 5 | Manoever 4 | 1350.9 | 1731.6 | 380.7 | ok |
| 6 | Manoever 5 | 1731.6 | 1971.4 | 239.7 | ok |
| 7 | Manoever 6 | 1971.4 | 2338.4 | 367.1 | ok |
| 8 | Fuenfeck-Route | 2338.4 | 3299.1 | 960.7 | ok |
| 9 | Landevorbereitung AP/ATT/LVL | 3299.1 | 3387.4 | 88.2 | ok |
| 10 | Landung | 3387.4 | 3716.0 | 328.6 | ok |

## Gesamtergebnis: 47 Richtwerte erfüllt, 8 Abweichungen

- **Start**: Größtes Absacken im Steigflug = 161.63 ft (Richtwert ≤ 50 ft)
- **Fünfeck-Route**: Wegpunkte passiert (≤ 500 m) = 2 von 5 (Richtwert 5)
- **Fünfeck-Route**: WP2: kleinster Abstand = 836.46 m (Richtwert ≤ 500 m)
- **Fünfeck-Route**: WP3: kleinster Abstand = 799.88 m (Richtwert ≤ 500 m)
- **Fünfeck-Route**: WP4: kleinster Abstand = 768.15 m (Richtwert ≤ 500 m)
- **Landung**: Aufsetzposition relativ zu P4 (vorwärts positiv) = 1141.76 m (Richtwert 30–70 m)
- **Landung**: Sinkrate beim Aufsetzen = -381.9 ft/min (Richtwert ≥ -300)
- **Landung**: Prellen (Wiederabheben nach Aufsetzen) = 1.0 × (Richtwert 0)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 384.69 | s |  |  |
| Rollbeginn nach Klick | 8.55 | s |  |  |
| IAS beim Abheben | 133.12 | kt |  |  |
| Rollzeit bis Abheben | 40.08 | s |  |  |
| Rollstrecke bis Abheben | 1459.4 | m |  |  |
| Nicklage beim Abheben | -4.71 | ° |  |  |
| Max. Abweichung von der Mittellinie | 1.68 | m | ≤ 5 m | OK |
| Max. Kursabweichung beim Rollen | 0.56 | ° | ≤ 5° | OK |
| Zeit Abheben bis 200 ft AGL | 6.71 | s |  |  |
| Größtes Absacken im Steigflug | 161.63 | ft | ≤ 50 ft | ABWEICHUNG |
| Min. VS im Steigflug | -1717.62 | ft/min |  |  |
| Max. VS im Steigflug | 3063.05 | ft/min |  |  |
| Max. Nicklage | 3.83 | ° |  |  |
| Min. Nicklage | -14.97 | ° |  |  |
| Min. IAS in der Luft | 143.81 | kt |  |  |
| Max. IAS in der Luft | 245.37 | kt |  |  |
| Max. Querneigung | 2.08 | ° | ≤ 35° | OK |
| Überschwingen über 5000 ft | 0.0 | ft | ≤ 75 ft | OK |
| Zeit bis 5000 ft (±50 ft) | 366.62 | s |  |  |
| 5000 ft stabil erreicht | 1 |  | ja | OK |

## Manöver 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 3000.0 | ft |  |  |
| Starthöhe | 4994.09 | ft |  |  |
| Zielkurs | 60.0 | ° |  |  |
| Kurs zu Beginn | 254.41 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 122.73 | s |  |  |
| Höhen-Überschwingen | 6.84 | ft | ≤ 100 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 155.22 | s | erreicht | OK |
| Max. VS (Betrag) | 1074.24 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 294.44 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 228.14 | kt |  |  |
| Max. IAS | 245.75 | kt |  |  |
| Max. Nicklage | 2.4 | ° |  |  |
| Min. Nicklage | -0.21 | ° |  |  |
| Max. Querneigung | 20.76 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 117.03 | s |  |  |
| Kurs-Überschwingen | 0.39 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 6.14 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 2.75 | ft |  |  |
| Haltephase: max. VS (Betrag) | 84.17 | ft/min |  |  |
| Haltephase: VS Streuung | 32.14 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.39 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 2.61 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.1 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.08 | ° |  |  |

## Manöver 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 9500.0 | ft |  |  |
| Starthöhe | 2999.68 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 369.23 | s |  |  |
| Höhen-Überschwingen | 0.0 | ft | ≤ 325 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 430.95 | s | erreicht | OK |
| Max. VS (Betrag) | 1026.71 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 433.39 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 226.56 | kt |  |  |
| Max. IAS | 245.33 | kt |  |  |
| Max. Nicklage | 0.11 | ° |  |  |
| Min. Nicklage | -2.47 | ° |  |  |
| Max. Querneigung | 1.37 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 15.92 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 3.38 | ft |  |  |
| Haltephase: max. VS (Betrag) | 95.83 | ft/min |  |  |
| Haltephase: VS Streuung | 52.46 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.39 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 2.58 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.1 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.07 | ° |  |  |

## Manöver 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 5000.0 | ft |  |  |
| Starthöhe | 9495.27 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 59.94 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 264.23 | s |  |  |
| Höhen-Überschwingen | 9.4 | ft | ≤ 225 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 313.79 | s | erreicht | OK |
| Max. VS (Betrag) | 1042.57 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 400.17 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 230.77 | kt |  |  |
| Max. IAS | 245.5 | kt |  |  |
| Max. Nicklage | 2.51 | ° |  |  |
| Min. Nicklage | -0.22 | ° |  |  |
| Max. Querneigung | 22.36 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 90.8 | s |  |  |
| Kurs-Überschwingen | 0.42 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 9.4 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 1.75 | ft |  |  |
| Haltephase: max. VS (Betrag) | 44.53 | ft/min |  |  |
| Haltephase: VS Streuung | 14.93 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.17 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 1.79 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.06 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.06 | ° |  |  |

## Manöver 4

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 10000.0 | ft |  |  |
| Starthöhe | 4990.6 | ft |  |  |
| Zeit bis 90 % der Höhenänderung | 286.69 | s |  |  |
| Höhen-Überschwingen | 11.68 | ft | ≤ 250 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 360.13 | s | erreicht | OK |
| Max. VS (Betrag) | 1003.67 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 414.55 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 1.0 |  |  |  |
| Min. IAS | 227.33 | kt |  |  |
| Max. IAS | 245.31 | kt |  |  |
| Max. Nicklage | 0.43 | ° |  |  |
| Min. Nicklage | -2.26 | ° |  |  |
| Max. Querneigung | 1.44 | ° | ≤ 35° | OK |
| Haltephase: max. Höhenabweichung | 13.82 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 6.15 | ft |  |  |
| Haltephase: max. VS (Betrag) | 78.97 | ft/min |  |  |
| Haltephase: VS Streuung | 16.16 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.37 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 2.3 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.08 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.07 | ° |  |  |

## Manöver 5

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 7000.0 | ft |  |  |
| Starthöhe | 10006.49 | ft |  |  |
| Zielkurs | 0.0 | ° |  |  |
| Kurs zu Beginn | 179.95 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 178.24 | s |  |  |
| Höhen-Überschwingen | 9.98 | ft | ≤ 150 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 219.01 | s | erreicht | OK |
| Max. VS (Betrag) | 1059.61 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 369.32 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 230.54 | kt |  |  |
| Max. IAS | 245.43 | kt |  |  |
| Max. Nicklage | 2.35 | ° |  |  |
| Min. Nicklage | -0.17 | ° |  |  |
| Max. Querneigung | 20.77 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 132.34 | s |  |  |
| Kurs-Überschwingen | 0.42 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 9.41 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 5.29 | ft |  |  |
| Haltephase: max. VS (Betrag) | 78.85 | ft/min |  |  |
| Haltephase: VS Streuung | 19.81 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.37 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 2.68 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.1 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.09 | ° |  |  |

## Manöver 6

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 7009.41 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 359.98 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 293.52 | s |  |  |
| Höhen-Überschwingen | 12.87 | ft | ≤ 250 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 346.31 | s | erreicht | OK |
| Max. VS (Betrag) | 1203.45 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 398.22 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 0.0 |  |  |  |
| Min. IAS | 230.74 | kt |  |  |
| Max. IAS | 245.17 | kt |  |  |
| Max. Nicklage | 2.9 | ° |  |  |
| Min. Nicklage | -0.2 | ° |  |  |
| Max. Querneigung | 20.88 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 127.2 | s |  |  |
| Kurs-Überschwingen | 0.52 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 12.87 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 3.34 | ft |  |  |
| Haltephase: max. VS (Betrag) | 101.73 | ft/min |  |  |
| Haltephase: VS Streuung | 61.7 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.19 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 2.25 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.08 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.11 | ° |  |  |

## Fünfeck-Route

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 960.7 | s |  |  |
| Route vollständig (P1 bis P5) | 5 | von 5 | 5 | OK |
| Wegpunkte passiert (≤ 500 m) | 2 | von 5 | 5 | ABWEICHUNG |
| WP1: kleinster Abstand | 426.34 | m | ≤ 500 m | OK |
| WP1: Höhenfehler beim Passieren (Soll 2588.582677165354 ft) | -32.91 | ft |  |  |
| WP1: IAS beim Passieren | 236.07 | kt |  |  |
| WP2: kleinster Abstand | 836.46 | m | ≤ 500 m | ABWEICHUNG |
| WP2: Höhenfehler beim Passieren (Soll 3634.514435695538 ft) | -77.16 | ft |  |  |
| WP2: IAS beim Passieren | 230.85 | kt |  |  |
| Strecke 1→2: max. Seitenabweichung | 646.41 | m |  |  |
| WP3: kleinster Abstand | 799.88 | m | ≤ 500 m | ABWEICHUNG |
| WP3: Höhenfehler beim Passieren (Soll 2367.45406824147 ft) | -51.51 | ft |  |  |
| WP3: IAS beim Passieren | 232.38 | kt |  |  |
| Strecke 2→3: max. Seitenabweichung | 704.31 | m |  |  |
| WP4: kleinster Abstand | 768.15 | m | ≤ 500 m | ABWEICHUNG |
| WP4: Höhenfehler beim Passieren (Soll 5374.015748031496 ft) | -167.41 | ft |  |  |
| WP4: IAS beim Passieren | 239.55 | kt |  |  |
| Strecke 3→4: max. Seitenabweichung | 681.12 | m |  |  |
| WP5: kleinster Abstand | 341.83 | m | ≤ 500 m | OK |
| WP5: Höhenfehler beim Passieren (Soll 3170.6036745406823 ft) | -6.02 | ft |  |  |
| WP5: IAS beim Passieren | 237.14 | kt |  |  |
| Strecke 4→5: max. Seitenabweichung | 621.56 | m |  |  |
| Seitenabweichung RMS (alle Strecken) | 109.63 | m |  |  |
| Höhenabweichung zur Wegpunkthöhe RMS | 1060.77 | ft |  |  |
| Max. Querneigung | 30.89 | ° | ≤ 35° | OK |
| Min. IAS | 227.47 | kt |  |  |
| Max. IAS | 245.7 | kt |  |  |
| Max. VS (Betrag) | 1287.67 | ft/min |  |  |

## Landevorbereitung AP/ATT/LVL

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Beobachtungsdauer | 88.22 | s |  |  |

## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 328.63 | s |  |  |
| Flugplatz | EDDV |  |  |  |
| Längste Landebahn | 3198.0 | m | ≥ 1000 m | OK |
| Länge der tatsächlich gewählten Bahn | 3198.2 | m |  |  |
| IAS bei 1000 ft AGL | 224.18 | kt |  |  |
| VS bei 1000 ft AGL | -824.54 | ft/min |  |  |
| IAS bei 500 ft AGL | 214.44 | kt |  |  |
| VS bei 500 ft AGL | -814.96 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 0.42 | ° |  |  |
| IAS bei 200 ft AGL | 216.48 | kt |  |  |
| VS bei 200 ft AGL | -1107.66 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 3.25 | ° |  |  |
| IAS bei 100 ft AGL | 217.04 | kt |  |  |
| VS bei 100 ft AGL | -1119.83 | ft/min |  |  |
| IAS bei 50 ft AGL | 217.31 | kt |  |  |
| VS bei 50 ft AGL | -1130.59 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.08 | ° |  |  |
| IAS bei 20 ft AGL | 217.21 | kt |  |  |
| VS bei 20 ft AGL | -987.09 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzposition relativ zu P4 (vorwärts positiv) | 1141.76 | m | 30–70 m | ABWEICHUNG |
| Abstand zum Soll-Aufsetzpunkt längs der Bahn | 1091.76 | m |  |  |
| Seitliche Abweichung beim Aufsetzen | 2.38 | m |  |  |
| Erster Bodenkontakt innerhalb der gewählten Bahn | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 279.83 | s |  |  |
| IAS beim Aufsetzen | 189.74 | kt |  |  |
| GS beim Aufsetzen | 188.79 | kt |  |  |
| Sinkrate beim Aufsetzen | -381.9 | ft/min | ≥ -300 | ABWEICHUNG |
| Nicklage beim Aufsetzen | 0.43 | ° |  |  |
| Querneigung beim Aufsetzen | 0.29 | ° |  |  |
| Max. G beim Aufsetzen | 1.5 | g |  |  |
| Klappenstufe beim Aufsetzen | 3.0 |  |  |  |
| Bugfahrwerk beim Aufsetzen | 0.0 | % |  |  |
| Hauptfahrwerk links beim Aufsetzen | 0.0 | % |  |  |
| Hauptfahrwerk rechts beim Aufsetzen | 0.0 | % |  |  |
| Bremsklappen beim Aufsetzen | 100.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 1.0 | × | 0 | ABWEICHUNG |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 0.51 | s |  |  |
| Ausrollstrecke | 41.9 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 0.02 | % |  |  |
| Klappenwechsel 0→1: höchste VS (−1/+5 s) | -6.07 | ft/min |  |  |
| Klappenwechsel 1→3: höchste VS (−1/+5 s) | -25.44 | ft/min |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 279s:1 → 279s:3 → 280s:0 → 318s:1 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
