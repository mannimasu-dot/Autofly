# Flugtest-Protokoll 2026-12-01_11-17-33

- Flugzeug: **Asobo Cessna Citation Longitude Passengers**
- Status: **ok**
- Start ab: Landung (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-01_09-59-22_longitude_komplett2`)
- Commit: `456efe7` (geänderte Dateien: 30)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Landung | 15.4 | 450.0 | 434.5 | ok |

## Gesamtergebnis: 3 Richtwerte erfüllt, 2 Abweichungen

- **Landung**: Sinkrate beim Aufsetzen = -801.89 ft/min (Richtwert ≥ -300)
- **Landung**: Prellen (Wiederabheben nach Aufsetzen) = 2.0 × (Richtwert 0)


## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 434.54 | s |  |  |
| Flugplatz | EDBC |  |  |  |
| Längste Landebahn | 2498.0 | m | ≥ 1000 m | OK |
| IAS bei 1000 ft AGL | 149.03 | kt |  |  |
| VS bei 1000 ft AGL | -691.67 | ft/min |  |  |
| IAS bei 500 ft AGL | 133.09 | kt |  |  |
| VS bei 500 ft AGL | -406.23 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 0.68 | ° |  |  |
| IAS bei 200 ft AGL | 129.22 | kt |  |  |
| VS bei 200 ft AGL | -891.07 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 0.27 | ° |  |  |
| IAS bei 100 ft AGL | 127.48 | kt |  |  |
| VS bei 100 ft AGL | -840.85 | ft/min |  |  |
| IAS bei 50 ft AGL | 127.06 | kt |  |  |
| VS bei 50 ft AGL | -814.36 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.09 | ° |  |  |
| IAS bei 20 ft AGL | 127.39 | kt |  |  |
| VS bei 20 ft AGL | -800.15 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 408.89 | s |  |  |
| IAS beim Aufsetzen | 124.57 | kt |  |  |
| GS beim Aufsetzen | 125.97 | kt |  |  |
| Sinkrate beim Aufsetzen | -801.89 | ft/min | ≥ -300 | ABWEICHUNG |
| Nicklage beim Aufsetzen | -3.18 | ° |  |  |
| Querneigung beim Aufsetzen | 0.03 | ° |  |  |
| Max. G beim Aufsetzen | 1.2 | g |  |  |
| Klappen beim Aufsetzen | 3.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 2.0 | × | 0 | ABWEICHUNG |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 15.1 | s |  |  |
| Ausrollstrecke | 562.28 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 3.46 | % |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 322s:1 → 344s:2 → 367s:3 → 424s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
