# Flugtest-Protokoll 2026-12-06_09-22-17

- Flugzeug: **L-39 Albatros**
- Status: **ok**
- Start ab: Landung (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-06_08-35-35_l39_referenz`)
- Commit: `abdba68` (geänderte Dateien: 200)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": true, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": true, "OhneFuenfeck": true, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Landevorbereitung AP/ATT/LVL | 16.1 | 118.5 | 102.5 | ok |
| 2 | Landung | 118.5 | 405.3 | 286.7 | ok |

## Gesamtergebnis: 5 Richtwerte erfüllt, 2 Abweichungen

- **Landung**: Aufsetzposition relativ zu P4 (vorwärts positiv) = 602.53 m (Richtwert 30–70 m)
- **Landung**: Sinkrate beim Aufsetzen = -319.68 ft/min (Richtwert ≥ -300)

**Es ist noch was zu verbessern.**


## Landevorbereitung AP/ATT/LVL

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Beobachtungsdauer | 102.47 | s |  |  |

## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 286.73 | s |  |  |
| Flugplatz | EDDV |  |  |  |
| Längste Landebahn | 3198.0 | m | ≥ 1000 m | OK |
| Länge der tatsächlich gewählten Bahn | 3198.2 | m |  |  |
| IAS bei 1000 ft AGL | 129.61 | kt |  |  |
| VS bei 1000 ft AGL | -507.82 | ft/min |  |  |
| IAS bei 500 ft AGL | 126.01 | kt |  |  |
| VS bei 500 ft AGL | -515.3 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 0.0 | ° |  |  |
| IAS bei 200 ft AGL | 123.78 | kt |  |  |
| VS bei 200 ft AGL | -643.57 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 1.0 | ° |  |  |
| IAS bei 100 ft AGL | 124.29 | kt |  |  |
| VS bei 100 ft AGL | -654.84 | ft/min |  |  |
| IAS bei 50 ft AGL | 124.46 | kt |  |  |
| VS bei 50 ft AGL | -654.26 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.28 | ° |  |  |
| IAS bei 20 ft AGL | 124.11 | kt |  |  |
| VS bei 20 ft AGL | -634.52 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzposition relativ zu P4 (vorwärts positiv) | 602.53 | m | 30–70 m | ABWEICHUNG |
| Abstand zum Soll-Aufsetzpunkt längs der Bahn | 552.53 | m |  |  |
| Seitliche Abweichung beim Aufsetzen | 2.23 | m |  |  |
| Erster Bodenkontakt innerhalb der gewählten Bahn | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 263.96 | s |  |  |
| IAS beim Aufsetzen | 103.7 | kt |  |  |
| GS beim Aufsetzen | 103.19 | kt |  |  |
| Sinkrate beim Aufsetzen | -319.68 | ft/min | ≥ -300 | ABWEICHUNG |
| Nicklage beim Aufsetzen | -4.57 | ° |  |  |
| Querneigung beim Aufsetzen | 0.17 | ° |  |  |
| Max. G beim Aufsetzen | 1.87 | g |  |  |
| Klappenstufe beim Aufsetzen | 2.0 |  |  |  |
| Bugfahrwerk beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk links beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk rechts beim Aufsetzen | 100.0 | % |  |  |
| Bremsklappen beim Aufsetzen | 0.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 0.0 | × | 0 | OK |
| Größte Höhe beim Wiederabheben | 0.0 | ft AGL |  |  |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 12.48 | s |  |  |
| Ausrollstrecke | 325.69 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 10.09 | % |  |  |
| Klappenwechsel 0→1: höchste VS (−1/+5 s) | 1044.39 | ft/min |  |  |
| Klappenwechsel 1→2: höchste VS (−1/+5 s) | -155.07 | ft/min |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 64s:1 → 136s:2 → 277s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
