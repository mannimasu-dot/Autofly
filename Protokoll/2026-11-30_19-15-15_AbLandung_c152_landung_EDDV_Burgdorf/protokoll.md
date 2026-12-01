# Flugtest-Protokoll 2026-11-30_19-15-15

- Flugzeug: **Cessna C152 Aerobat**
- Status: **ok**
- Start ab: Landung (Referenz: `Protokoll\2026-11-30_18-12-25_c152_lauf1`)
- Commit: `456efe7` (geänderte Dateien: 30)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Landung | 15.4 | 523.3 | 507.9 | ok |

## Gesamtergebnis: 3 Richtwerte erfüllt, 2 Abweichungen

- **Landung**: Sinkrate beim Aufsetzen = -357.21 ft/min (Richtwert ≥ -300)
- **Landung**: Prellen (Wiederabheben nach Aufsetzen) = 2.0 × (Richtwert 0)


## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 507.89 | s |  |  |
| Flugplatz | EDDV |  |  |  |
| Längste Landebahn | 3198.0 | m | ≥ 1000 m | OK |
| IAS bei 1000 ft AGL | 83.61 | kt |  |  |
| VS bei 1000 ft AGL | -316.82 | ft/min |  |  |
| IAS bei 500 ft AGL | 77.3 | kt |  |  |
| VS bei 500 ft AGL | -353.2 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 0.65 | ° |  |  |
| IAS bei 200 ft AGL | 65.86 | kt |  |  |
| VS bei 200 ft AGL | -369.22 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 0.1 | ° |  |  |
| IAS bei 100 ft AGL | 65.59 | kt |  |  |
| VS bei 100 ft AGL | -358.98 | ft/min |  |  |
| IAS bei 50 ft AGL | 65.53 | kt |  |  |
| VS bei 50 ft AGL | -359.26 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.11 | ° |  |  |
| IAS bei 20 ft AGL | 65.56 | kt |  |  |
| VS bei 20 ft AGL | -358.82 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 480.13 | s |  |  |
| IAS beim Aufsetzen | 64.88 | kt |  |  |
| GS beim Aufsetzen | 67.24 | kt |  |  |
| Sinkrate beim Aufsetzen | -357.21 | ft/min | ≥ -300 | ABWEICHUNG |
| Nicklage beim Aufsetzen | 0.74 | ° |  |  |
| Querneigung beim Aufsetzen | 0.02 | ° |  |  |
| Max. G beim Aufsetzen | 1.46 | g |  |  |
| Klappen beim Aufsetzen | 3.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 2.0 | × | 0 | ABWEICHUNG |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 17.32 | s |  |  |
| Ausrollstrecke | 310.48 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 7.65 | % |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 264s:1 → 329s:2 → 399s:3 → 498s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
