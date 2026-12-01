# Flugtest-Protokoll 2026-12-01_11-30-12

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Landung (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-01_08-37-19_AbLandung_c172_landung_EDDV_p4plus20`)
- Commit: `456efe7` (geänderte Dateien: 30)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Landung | 15.4 | 438.1 | 422.7 | ok |

## Gesamtergebnis: 4 Richtwerte erfüllt, 1 Abweichungen

- **Landung**: Sinkrate beim Aufsetzen = -387.28 ft/min (Richtwert ≥ -300)


## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 422.74 | s |  |  |
| Flugplatz | EDDV |  |  |  |
| Längste Landebahn | 3198.0 | m | ≥ 1000 m | OK |
| IAS bei 1000 ft AGL | 94.49 | kt |  |  |
| VS bei 1000 ft AGL | -351.78 | ft/min |  |  |
| IAS bei 500 ft AGL | 95.98 | kt |  |  |
| VS bei 500 ft AGL | -408.03 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 0.03 | ° |  |  |
| IAS bei 200 ft AGL | 74.55 | kt |  |  |
| VS bei 200 ft AGL | -426.82 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 0.02 | ° |  |  |
| IAS bei 100 ft AGL | 72.51 | kt |  |  |
| VS bei 100 ft AGL | -397.85 | ft/min |  |  |
| IAS bei 50 ft AGL | 71.87 | kt |  |  |
| VS bei 50 ft AGL | -391.3 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.01 | ° |  |  |
| IAS bei 20 ft AGL | 72.04 | kt |  |  |
| VS bei 20 ft AGL | -373.39 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 395.14 | s |  |  |
| IAS beim Aufsetzen | 66.5 | kt |  |  |
| GS beim Aufsetzen | 71.53 | kt |  |  |
| Sinkrate beim Aufsetzen | -387.28 | ft/min | ≥ -300 | ABWEICHUNG |
| Nicklage beim Aufsetzen | -2.21 | ° |  |  |
| Querneigung beim Aufsetzen | 0.83 | ° |  |  |
| Max. G beim Aufsetzen | 1.33 | g |  |  |
| Klappen beim Aufsetzen | 3.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 0.0 | × | 0 | OK |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 17.14 | s |  |  |
| Ausrollstrecke | 321.15 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 8.49 | % |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 210s:1 → 265s:2 → 321s:3 → 413s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
