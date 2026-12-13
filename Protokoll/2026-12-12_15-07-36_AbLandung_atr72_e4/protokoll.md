# Flugtest-Protokoll 2026-12-12_15-07-36

- Flugzeug: **ATR 72-600 Highline 01**
- Status: **ok**
- Start ab: Landung (Referenz: `C:\Users\manfr\AppData\Local\Temp\ref_atr72`)
- Commit: `bd22d19` (geänderte Dateien: 225)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 2000, "SideMeters": 8000, "ClickAutoThrottle": false, "StartAltitudeFeet": 3000, "Grossflugzeug": true, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2234, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 8000, "RouteTimeoutSeconds": 1200, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Landevorbereitung AP/ALT/HDG/A-THR | 1.0 | 246.8 | 245.7 | ok |
| 2 | Landung | 246.8 | 728.4 | 481.7 | ok |

## Gesamtergebnis: 6 Richtwerte erfüllt, 1 Abweichungen

- **Landung**: Aufsetzposition relativ zu P4 (vorwärts positiv) = 603.75 m (Richtwert 30–70 m)

**Es ist noch was zu verbessern.**


## Landevorbereitung AP/ALT/HDG/A-THR

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Beobachtungsdauer | 245.73 | s |  |  |

## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 481.68 | s |  |  |
| Flugplatz | EDDV |  |  |  |
| Längste Landebahn | 3198.0 | m | ≥ 1000 m | OK |
| Länge der tatsächlich gewählten Bahn | 3198.2 | m |  |  |
| IAS bei 1000 ft AGL | 136.01 | kt |  |  |
| VS bei 1000 ft AGL | -595.8 | ft/min |  |  |
| IAS bei 500 ft AGL | 125.85 | kt |  |  |
| VS bei 500 ft AGL | -678.12 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 4.05 | ° |  |  |
| IAS bei 200 ft AGL | 126.17 | kt |  |  |
| VS bei 200 ft AGL | -713.22 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 0.36 | ° |  |  |
| IAS bei 100 ft AGL | 125.59 | kt |  |  |
| VS bei 100 ft AGL | -711.46 | ft/min |  |  |
| IAS bei 50 ft AGL | 125.52 | kt |  |  |
| VS bei 50 ft AGL | -676.88 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.06 | ° |  |  |
| IAS bei 20 ft AGL | 124.58 | kt |  |  |
| VS bei 20 ft AGL | -419.22 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzposition relativ zu P4 (vorwärts positiv) | 603.75 | m | 30–70 m | ABWEICHUNG |
| Abstand zum Soll-Aufsetzpunkt längs der Bahn | 553.75 | m |  |  |
| Seitliche Abweichung beim Aufsetzen | 2.14 | m |  |  |
| Erster Bodenkontakt innerhalb der gewählten Bahn | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 416.61 | s |  |  |
| IAS beim Aufsetzen | 115.37 | kt |  |  |
| GS beim Aufsetzen | 116.75 | kt |  |  |
| Sinkrate beim Aufsetzen | -264.13 | ft/min | ≥ -300 | OK |
| Nicklage beim Aufsetzen | -2.49 | ° |  |  |
| Querneigung beim Aufsetzen | 0.0 | ° |  |  |
| Max. G beim Aufsetzen | 1.52 | g |  |  |
| Klappenstufe beim Aufsetzen | 2.0 |  |  |  |
| Bugfahrwerk beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk links beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk rechts beim Aufsetzen | 100.0 | % |  |  |
| Bremsklappen beim Aufsetzen | 0.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 0.0 | × | 0 | OK |
| Größte Höhe beim Wiederabheben | 0.0 | ft AGL |  |  |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 54.53 | s |  |  |
| Ausrollstrecke | 1590.39 | m |  |  |
| Max. Bremse (links) | 0.44 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 2.17 | % |  |  |
| Klappenwechsel 0→1: höchste VS (−1/+5 s) | -94.02 | ft/min |  |  |
| Klappenwechsel 1→2: höchste VS (−1/+5 s) | -130.22 | ft/min |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 290s:1 → 328s:2 → 472s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
