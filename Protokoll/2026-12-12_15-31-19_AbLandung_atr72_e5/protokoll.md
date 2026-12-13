# Flugtest-Protokoll 2026-12-12_15-31-19

- Flugzeug: **ATR 72-600 Highline 01**
- Status: **ok**
- Start ab: Landung (Referenz: `C:\Users\manfr\AppData\Local\Temp\ref_atr72`)
- Commit: `bd22d19` (geänderte Dateien: 227)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 2000, "SideMeters": 8000, "ClickAutoThrottle": false, "StartAltitudeFeet": 3000, "Grossflugzeug": true, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2234, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 8000, "RouteTimeoutSeconds": 1200, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Landevorbereitung AP/ALT/HDG/A-THR | 1.1 | 101.1 | 100.0 | ok |
| 2 | Landung | 101.1 | 712.2 | 611.0 | ok |

## Gesamtergebnis: 6 Richtwerte erfüllt, 1 Abweichungen

- **Landung**: Aufsetzposition relativ zu P4 (vorwärts positiv) = 601.58 m (Richtwert 30–70 m)

**Es ist noch was zu verbessern.**


## Landevorbereitung AP/ALT/HDG/A-THR

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Beobachtungsdauer | 100.05 | s |  |  |

## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 611.03 | s |  |  |
| Flugplatz | EDDV |  |  |  |
| Längste Landebahn | 3198.0 | m | ≥ 1000 m | OK |
| Länge der tatsächlich gewählten Bahn | 3198.2 | m |  |  |
| IAS bei 1000 ft AGL | 137.84 | kt |  |  |
| VS bei 1000 ft AGL | -769.09 | ft/min |  |  |
| IAS bei 500 ft AGL | 125.9 | kt |  |  |
| VS bei 500 ft AGL | -679.65 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 2.47 | ° |  |  |
| IAS bei 200 ft AGL | 125.99 | kt |  |  |
| VS bei 200 ft AGL | -714.79 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 0.29 | ° |  |  |
| IAS bei 100 ft AGL | 125.57 | kt |  |  |
| VS bei 100 ft AGL | -710.31 | ft/min |  |  |
| IAS bei 50 ft AGL | 125.49 | kt |  |  |
| VS bei 50 ft AGL | -678.39 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.11 | ° |  |  |
| IAS bei 20 ft AGL | 124.55 | kt |  |  |
| VS bei 20 ft AGL | -416.53 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzposition relativ zu P4 (vorwärts positiv) | 601.58 | m | 30–70 m | ABWEICHUNG |
| Abstand zum Soll-Aufsetzpunkt längs der Bahn | 551.58 | m |  |  |
| Seitliche Abweichung beim Aufsetzen | 2.16 | m |  |  |
| Erster Bodenkontakt innerhalb der gewählten Bahn | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 546.29 | s |  |  |
| IAS beim Aufsetzen | 115.38 | kt |  |  |
| GS beim Aufsetzen | 116.76 | kt |  |  |
| Sinkrate beim Aufsetzen | -264.07 | ft/min | ≥ -300 | OK |
| Nicklage beim Aufsetzen | -2.51 | ° |  |  |
| Querneigung beim Aufsetzen | 0.0 | ° |  |  |
| Max. G beim Aufsetzen | 1.5 | g |  |  |
| Klappenstufe beim Aufsetzen | 2.0 |  |  |  |
| Bugfahrwerk beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk links beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk rechts beim Aufsetzen | 100.0 | % |  |  |
| Bremsklappen beim Aufsetzen | 0.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 0.0 | × | 0 | OK |
| Größte Höhe beim Wiederabheben | 0.0 | ft AGL |  |  |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 54.67 | s |  |  |
| Ausrollstrecke | 1588.76 | m |  |  |
| Max. Bremse (links) | 0.44 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 1.32 | % |  |  |
| Klappenwechsel 0→1: höchste VS (−1/+5 s) | -129.36 | ft/min |  |  |
| Klappenwechsel 1→2: höchste VS (−1/+5 s) | -149.04 | ft/min |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 426s:1 → 461s:2 → 602s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
