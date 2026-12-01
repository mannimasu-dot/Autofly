# Flugtest-Protokoll 2026-11-30_18-57-12

- Flugzeug: **Cessna C152 Aerobat**
- Status: **ok**
- Start ab: Landung (Referenz: `Protokoll\2026-11-30_18-12-25_c152_lauf1`)
- Commit: `456efe7` (geänderte Dateien: 30)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": true}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Landung | 15.4 | 530.5 | 515.1 | ok |

## Gesamtergebnis: 4 Richtwerte erfüllt, 1 Abweichungen

- **Landung**: Prellen (Wiederabheben nach Aufsetzen) = 1.0 × (Richtwert 0)


## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 515.1 | s |  |  |
| Flugplatz | EDVM |  |  |  |
| Längste Landebahn | 1220.0 | m | ≥ 1000 m | OK |
| IAS bei 1000 ft AGL | 83.79 | kt |  |  |
| VS bei 1000 ft AGL | -308.64 | ft/min |  |  |
| IAS bei 500 ft AGL | 79.15 | kt |  |  |
| VS bei 500 ft AGL | -341.3 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 0.04 | ° |  |  |
| IAS bei 200 ft AGL | 66.0 | kt |  |  |
| VS bei 200 ft AGL | -374.82 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 0.26 | ° |  |  |
| IAS bei 100 ft AGL | 65.5 | kt |  |  |
| VS bei 100 ft AGL | -366.69 | ft/min |  |  |
| IAS bei 50 ft AGL | 65.53 | kt |  |  |
| VS bei 50 ft AGL | -369.42 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.17 | ° |  |  |
| IAS bei 20 ft AGL | 65.51 | kt |  |  |
| VS bei 20 ft AGL | -360.02 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 488.57 | s |  |  |
| IAS beim Aufsetzen | 59.98 | kt |  |  |
| GS beim Aufsetzen | 63.48 | kt |  |  |
| Sinkrate beim Aufsetzen | -30.05 | ft/min | ≥ -300 | OK |
| Nicklage beim Aufsetzen | -0.75 | ° |  |  |
| Querneigung beim Aufsetzen | 0.07 | ° |  |  |
| Max. G beim Aufsetzen | 1.06 | g |  |  |
| Klappen beim Aufsetzen | 3.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 1.0 | × | 0 | ABWEICHUNG |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 16.31 | s |  |  |
| Ausrollstrecke | 276.75 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 7.88 | % |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 258s:1 → 323s:2 → 394s:3 → 505s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
