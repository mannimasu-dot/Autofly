# Flugtest-Protokoll 2026-12-01_08-26-57

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Landung (Referenz: `Protokoll\2026-11-30_17-12-01_c172_lauf2`)
- Commit: `456efe7` (geänderte Dateien: 30)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Landung | 15.3 | 437.7 | 422.4 | ok |

## Gesamtergebnis: 4 Richtwerte erfüllt, 1 Abweichungen

- **Landung**: Sinkrate beim Aufsetzen = -403.31 ft/min (Richtwert ≥ -300)


## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 422.38 | s |  |  |
| Flugplatz | EDDV |  |  |  |
| Längste Landebahn | 3198.0 | m | ≥ 1000 m | OK |
| IAS bei 1000 ft AGL | 95.99 | kt |  |  |
| VS bei 1000 ft AGL | -368.35 | ft/min |  |  |
| IAS bei 500 ft AGL | 92.49 | kt |  |  |
| VS bei 500 ft AGL | -325.36 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 2.68 | ° |  |  |
| IAS bei 200 ft AGL | 74.66 | kt |  |  |
| VS bei 200 ft AGL | -461.23 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 0.04 | ° |  |  |
| IAS bei 100 ft AGL | 72.88 | kt |  |  |
| VS bei 100 ft AGL | -434.62 | ft/min |  |  |
| IAS bei 50 ft AGL | 72.16 | kt |  |  |
| VS bei 50 ft AGL | -425.76 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.03 | ° |  |  |
| IAS bei 20 ft AGL | 71.93 | kt |  |  |
| VS bei 20 ft AGL | -422.14 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 394.61 | s |  |  |
| IAS beim Aufsetzen | 66.33 | kt |  |  |
| GS beim Aufsetzen | 71.4 | kt |  |  |
| Sinkrate beim Aufsetzen | -403.31 | ft/min | ≥ -300 | ABWEICHUNG |
| Nicklage beim Aufsetzen | -2.07 | ° |  |  |
| Querneigung beim Aufsetzen | 0.63 | ° |  |  |
| Max. G beim Aufsetzen | 1.23 | g |  |  |
| Klappen beim Aufsetzen | 3.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 0.0 | × | 0 | OK |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 17.67 | s |  |  |
| Ausrollstrecke | 332.67 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 7.78 | % |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 215s:1 → 270s:2 → 326s:3 → 413s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
