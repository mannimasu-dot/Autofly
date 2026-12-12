# Flugtest-Protokoll 2026-12-05_09-18-18

- Flugzeug: **Microsoft Vision Jet Executive Seating**
- Status: **ok**
- Start ab: Landung (Referenz: `.\Protokoll\2026-12-03_13-30-58_AbLandung_jet_diag1`)
- Commit: `abdba68` (geänderte Dateien: 157)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "FirstPointMeters": 10000}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Landevorbereitung AP/ATT/LVL | 26.8 | 292.9 | 266.2 | ok |
| 2 | Landung | 292.9 | 596.8 | 303.9 | ok |

## Gesamtergebnis: 6 Richtwerte erfüllt, 1 Abweichungen

- **Landung**: Aufsetzposition relativ zu P4 (vorwärts positiv) = 835.5 m (Richtwert 30–70 m)

**Es ist noch was zu verbessern.**


## Landevorbereitung AP/ATT/LVL

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Beobachtungsdauer | 266.19 | s |  |  |

## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 303.88 | s |  |  |
| Flugplatz | EDDV |  |  |  |
| Längste Landebahn | 3198.0 | m | ≥ 1000 m | OK |
| Länge der tatsächlich gewählten Bahn | 3198.2 | m |  |  |
| IAS bei 1000 ft AGL | 118.59 | kt |  |  |
| VS bei 1000 ft AGL | -493.45 | ft/min |  |  |
| IAS bei 500 ft AGL | 123.91 | kt |  |  |
| VS bei 500 ft AGL | -527.48 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 0.24 | ° |  |  |
| IAS bei 200 ft AGL | 103.6 | kt |  |  |
| VS bei 200 ft AGL | -494.69 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 0.07 | ° |  |  |
| IAS bei 100 ft AGL | 104.78 | kt |  |  |
| VS bei 100 ft AGL | -492.23 | ft/min |  |  |
| IAS bei 50 ft AGL | 105.18 | kt |  |  |
| VS bei 50 ft AGL | -504.36 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.04 | ° |  |  |
| IAS bei 20 ft AGL | 104.76 | kt |  |  |
| VS bei 20 ft AGL | -461.7 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzposition relativ zu P4 (vorwärts positiv) | 835.5 | m | 30–70 m | ABWEICHUNG |
| Abstand zum Soll-Aufsetzpunkt längs der Bahn | 785.5 | m |  |  |
| Seitliche Abweichung beim Aufsetzen | 0.3 | m |  |  |
| Erster Bodenkontakt innerhalb der gewählten Bahn | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 283.79 | s |  |  |
| IAS beim Aufsetzen | 85.68 | kt |  |  |
| GS beim Aufsetzen | 84.79 | kt |  |  |
| Sinkrate beim Aufsetzen | -82.94 | ft/min | ≥ -300 | OK |
| Nicklage beim Aufsetzen | -1.79 | ° |  |  |
| Querneigung beim Aufsetzen | 0.31 | ° |  |  |
| Max. G beim Aufsetzen | 1.17 | g |  |  |
| Klappenstufe beim Aufsetzen | 2.0 |  |  |  |
| Bugfahrwerk beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk links beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk rechts beim Aufsetzen | 100.0 | % |  |  |
| Bremsklappen beim Aufsetzen | 0.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 0.0 | × | 0 | OK |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 9.65 | s |  |  |
| Ausrollstrecke | 224.77 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 4.48 | % |  |  |
| Klappenwechsel 0→1: höchste VS (−1/+5 s) | -260.68 | ft/min |  |  |
| Klappenwechsel 1→2: höchste VS (−1/+5 s) | -452.52 | ft/min |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 132s:1 → 221s:2 → 294s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
