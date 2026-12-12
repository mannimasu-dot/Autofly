# Flugtest-Protokoll 2026-12-05_18-09-08

- Flugzeug: **ATR 42-600 Highline 02**
- Status: **ok**
- Start ab: Landung (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-05_13-44-05_atr42_600_ex1_ohne_harz`)
- Commit: `abdba68` (geänderte Dateien: 189)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 1016, "SideMeters": 25000, "ClickAutoThrottle": true, "StartAltitudeFeet": 5000, "Grossflugzeug": true, "OhneGelaende": true, "TerrainStartAltFeet": 3000, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 25000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Landevorbereitung AP/ATT/LVL | 12.7 | 94.7 | 82.0 | ok |
| 2 | Landung | 94.7 | 562.8 | 468.1 | ok |

## Gesamtergebnis: 5 Richtwerte erfüllt, 2 Abweichungen

- **Landung**: Aufsetzposition relativ zu P4 (vorwärts positiv) = 738.2 m (Richtwert 30–70 m)
- **Landung**: Prellen (Wiederabheben nach Aufsetzen) = 1.0 × (Richtwert 0)

**Es ist noch was zu verbessern.**


## Landevorbereitung AP/ATT/LVL

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Beobachtungsdauer | 82.0 | s |  |  |

## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 468.1 | s |  |  |
| Flugplatz | EDDV |  |  |  |
| Längste Landebahn | 3198.0 | m | ≥ 1000 m | OK |
| Länge der tatsächlich gewählten Bahn | 3198.2 | m |  |  |
| IAS bei 1000 ft AGL | 139.83 | kt |  |  |
| VS bei 1000 ft AGL | -75.82 | ft/min |  |  |
| IAS bei 500 ft AGL | 144.5 | kt |  |  |
| VS bei 500 ft AGL | -615.78 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 0.13 | ° |  |  |
| IAS bei 200 ft AGL | 129.63 | kt |  |  |
| VS bei 200 ft AGL | -704.13 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 0.06 | ° |  |  |
| IAS bei 100 ft AGL | 127.09 | kt |  |  |
| VS bei 100 ft AGL | -686.75 | ft/min |  |  |
| IAS bei 50 ft AGL | 125.57 | kt |  |  |
| VS bei 50 ft AGL | -649.63 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.1 | ° |  |  |
| IAS bei 20 ft AGL | 124.52 | kt |  |  |
| VS bei 20 ft AGL | -551.46 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzposition relativ zu P4 (vorwärts positiv) | 738.2 | m | 30–70 m | ABWEICHUNG |
| Abstand zum Soll-Aufsetzpunkt längs der Bahn | 688.2 | m |  |  |
| Seitliche Abweichung beim Aufsetzen | 1.55 | m |  |  |
| Erster Bodenkontakt innerhalb der gewählten Bahn | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 427.4 | s |  |  |
| IAS beim Aufsetzen | 115.15 | kt |  |  |
| GS beim Aufsetzen | 114.57 | kt |  |  |
| Sinkrate beim Aufsetzen | -195.96 | ft/min | ≥ -300 | OK |
| Nicklage beim Aufsetzen | -3.48 | ° |  |  |
| Querneigung beim Aufsetzen | 0.11 | ° |  |  |
| Max. G beim Aufsetzen | 1.17 | g |  |  |
| Klappenstufe beim Aufsetzen | 3.0 |  |  |  |
| Bugfahrwerk beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk links beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk rechts beim Aufsetzen | 100.0 | % |  |  |
| Bremsklappen beim Aufsetzen | 0.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 1.0 | × | 0 | ABWEICHUNG |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 30.02 | s |  |  |
| Ausrollstrecke | 947.3 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 14.75 | % |  |  |
| Klappenwechsel 0→1: höchste VS (−1/+5 s) | 404.72 | ft/min |  |  |
| Klappenwechsel 1→2: höchste VS (−1/+5 s) | -20.59 | ft/min |  |  |
| Klappenwechsel 2→3: höchste VS (−1/+5 s) | -480.07 | ft/min |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 239s:1 → 309s:2 → 393s:3 → 458s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
