# Flugtest-Protokoll 2026-12-01_10-46-36

- Flugzeug: **Asobo Cessna Citation Longitude Passengers**
- Status: **ok**
- Start ab: Landung (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-01_09-59-22_longitude_komplett2`)
- Commit: `456efe7` (geänderte Dateien: 30)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Landung | 15.4 | 454.6 | 439.2 | ok |

## Gesamtergebnis: 4 Richtwerte erfüllt, 1 Abweichungen

- **Landung**: Sinkrate beim Aufsetzen = -935.32 ft/min (Richtwert ≥ -300)


## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 439.19 | s |  |  |
| Flugplatz | EDBC |  |  |  |
| Längste Landebahn | 2498.0 | m | ≥ 1000 m | OK |
| IAS bei 1000 ft AGL | 143.9 | kt |  |  |
| VS bei 1000 ft AGL | -564.74 | ft/min |  |  |
| IAS bei 500 ft AGL | 147.22 | kt |  |  |
| VS bei 500 ft AGL | -783.62 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 1.92 | ° |  |  |
| IAS bei 200 ft AGL | 147.99 | kt |  |  |
| VS bei 200 ft AGL | -843.52 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 0.11 | ° |  |  |
| IAS bei 100 ft AGL | 148.38 | kt |  |  |
| VS bei 100 ft AGL | -841.49 | ft/min |  |  |
| IAS bei 50 ft AGL | 148.53 | kt |  |  |
| VS bei 50 ft AGL | -839.87 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.26 | ° |  |  |
| IAS bei 20 ft AGL | 148.54 | kt |  |  |
| VS bei 20 ft AGL | -919.14 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 413.96 | s |  |  |
| IAS beim Aufsetzen | 143.35 | kt |  |  |
| GS beim Aufsetzen | 148.03 | kt |  |  |
| Sinkrate beim Aufsetzen | -935.32 | ft/min | ≥ -300 | ABWEICHUNG |
| Nicklage beim Aufsetzen | -11.38 | ° |  |  |
| Querneigung beim Aufsetzen | 0.04 | ° |  |  |
| Max. G beim Aufsetzen | 1.66 | g |  |  |
| Klappen beim Aufsetzen | 0.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 0.0 | × | 0 | OK |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 14.88 | s |  |  |
| Ausrollstrecke | 586.46 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 2.19 | % |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 415s:2 → 415s:3 → 429s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
