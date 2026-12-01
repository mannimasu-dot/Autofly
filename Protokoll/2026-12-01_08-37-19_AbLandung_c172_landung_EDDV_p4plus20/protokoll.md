# Flugtest-Protokoll 2026-12-01_08-37-19

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Landung (Referenz: `Protokoll\2026-11-30_17-12-01_c172_lauf2`)
- Commit: `456efe7` (geänderte Dateien: 30)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Landung | 15.4 | 435.7 | 420.3 | ok |

## Gesamtergebnis: 4 Richtwerte erfüllt, 1 Abweichungen

- **Landung**: Sinkrate beim Aufsetzen = -402.77 ft/min (Richtwert ≥ -300)


## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 420.28 | s |  |  |
| Flugplatz | EDDV |  |  |  |
| Längste Landebahn | 3198.0 | m | ≥ 1000 m | OK |
| IAS bei 1000 ft AGL | 95.42 | kt |  |  |
| VS bei 1000 ft AGL | -359.65 | ft/min |  |  |
| IAS bei 500 ft AGL | 93.39 | kt |  |  |
| VS bei 500 ft AGL | -346.72 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 2.92 | ° |  |  |
| IAS bei 200 ft AGL | 75.28 | kt |  |  |
| VS bei 200 ft AGL | -467.32 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 0.01 | ° |  |  |
| IAS bei 100 ft AGL | 73.28 | kt |  |  |
| VS bei 100 ft AGL | -437.25 | ft/min |  |  |
| IAS bei 50 ft AGL | 72.52 | kt |  |  |
| VS bei 50 ft AGL | -426.71 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.08 | ° |  |  |
| IAS bei 20 ft AGL | 72.15 | kt |  |  |
| VS bei 20 ft AGL | -419.79 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 392.27 | s |  |  |
| IAS beim Aufsetzen | 66.66 | kt |  |  |
| GS beim Aufsetzen | 71.69 | kt |  |  |
| Sinkrate beim Aufsetzen | -402.77 | ft/min | ≥ -300 | ABWEICHUNG |
| Nicklage beim Aufsetzen | -1.9 | ° |  |  |
| Querneigung beim Aufsetzen | 0.59 | ° |  |  |
| Max. G beim Aufsetzen | 1.22 | g |  |  |
| Klappen beim Aufsetzen | 3.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 0.0 | × | 0 | OK |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 17.94 | s |  |  |
| Ausrollstrecke | 338.37 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 8.84 | % |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 215s:1 → 269s:2 → 324s:3 → 411s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
