# Flugtest-Protokoll 2026-12-05_11-44-55

- Flugzeug: **Cessna C152 Aerobat**
- Status: **ok**
- Start ab: Landung (Referenz: `.\Protokoll\2026-12-03_13-19-25_AbLandung_c152_diag1`)
- Commit: `abdba68` (geänderte Dateien: 162)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": true, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Landevorbereitung AP/ATT/LVL | 16.0 | 208.5 | 192.5 | ok |
| 2 | Landung | 208.5 | 680.2 | 471.7 | ok |

## Gesamtergebnis: 6 Richtwerte erfüllt, 1 Abweichungen

- **Landung**: Aufsetzposition relativ zu P4 (vorwärts positiv) = 653.07 m (Richtwert 30–70 m)

**Es ist noch was zu verbessern.**


## Landevorbereitung AP/ATT/LVL

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Beobachtungsdauer | 192.5 | s |  |  |

## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 471.7 | s |  |  |
| Flugplatz | EDDV |  |  |  |
| Längste Landebahn | 3198.0 | m | ≥ 1000 m | OK |
| Länge der tatsächlich gewählten Bahn | 3198.2 | m |  |  |
| IAS bei 1000 ft AGL | 82.93 | kt |  |  |
| VS bei 1000 ft AGL | -315.41 | ft/min |  |  |
| IAS bei 500 ft AGL | 79.99 | kt |  |  |
| VS bei 500 ft AGL | -331.81 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 0.14 | ° |  |  |
| IAS bei 200 ft AGL | 66.85 | kt |  |  |
| VS bei 200 ft AGL | -340.94 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 0.12 | ° |  |  |
| IAS bei 100 ft AGL | 66.88 | kt |  |  |
| VS bei 100 ft AGL | -343.92 | ft/min |  |  |
| IAS bei 50 ft AGL | 66.77 | kt |  |  |
| VS bei 50 ft AGL | -344.45 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.12 | ° |  |  |
| IAS bei 20 ft AGL | 66.7 | kt |  |  |
| VS bei 20 ft AGL | -339.52 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzposition relativ zu P4 (vorwärts positiv) | 653.07 | m | 30–70 m | ABWEICHUNG |
| Abstand zum Soll-Aufsetzpunkt längs der Bahn | 603.07 | m |  |  |
| Seitliche Abweichung beim Aufsetzen | 1.61 | m |  |  |
| Erster Bodenkontakt innerhalb der gewählten Bahn | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 447.41 | s |  |  |
| IAS beim Aufsetzen | 53.98 | kt |  |  |
| GS beim Aufsetzen | 58.25 | kt |  |  |
| Sinkrate beim Aufsetzen | -140.4 | ft/min | ≥ -300 | OK |
| Nicklage beim Aufsetzen | -1.42 | ° |  |  |
| Querneigung beim Aufsetzen | 0.33 | ° |  |  |
| Max. G beim Aufsetzen | 1.05 | g |  |  |
| Klappenstufe beim Aufsetzen | 3.0 |  |  |  |
| Bugfahrwerk beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk links beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk rechts beim Aufsetzen | 100.0 | % |  |  |
| Bremsklappen beim Aufsetzen | 0.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 0.0 | × | 0 | OK |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 14.2 | s |  |  |
| Ausrollstrecke | 212.09 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 19.35 | % |  |  |
| Klappenwechsel 0→1: höchste VS (−1/+5 s) | -210.9 | ft/min |  |  |
| Klappenwechsel 1→2: höchste VS (−1/+5 s) | -223.69 | ft/min |  |  |
| Klappenwechsel 2→3: höchste VS (−1/+5 s) | -298.49 | ft/min |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 220s:1 → 287s:2 → 358s:3 → 462s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
