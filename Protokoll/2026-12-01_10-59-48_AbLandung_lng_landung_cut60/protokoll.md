# Flugtest-Protokoll 2026-12-01_10-59-48

- Flugzeug: **Asobo Cessna Citation Longitude Passengers**
- Status: **ok**
- Start ab: Landung (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-01_09-59-22_longitude_komplett2`)
- Commit: `456efe7` (geänderte Dateien: 30)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Landung | 15.8 | 444.6 | 428.8 | ok |

## Gesamtergebnis: 3 Richtwerte erfüllt, 2 Abweichungen

- **Landung**: Sinkrate beim Aufsetzen = -983.91 ft/min (Richtwert ≥ -300)
- **Landung**: Prellen (Wiederabheben nach Aufsetzen) = 1.0 × (Richtwert 0)


## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 428.75 | s |  |  |
| Flugplatz | EDBC |  |  |  |
| Längste Landebahn | 2498.0 | m | ≥ 1000 m | OK |
| IAS bei 1000 ft AGL | 147.88 | kt |  |  |
| VS bei 1000 ft AGL | -646.67 | ft/min |  |  |
| IAS bei 500 ft AGL | 141.55 | kt |  |  |
| VS bei 500 ft AGL | -182.04 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 3.25 | ° |  |  |
| IAS bei 200 ft AGL | 129.42 | kt |  |  |
| VS bei 200 ft AGL | -1020.55 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 0.32 | ° |  |  |
| IAS bei 100 ft AGL | 127.16 | kt |  |  |
| VS bei 100 ft AGL | -969.61 | ft/min |  |  |
| IAS bei 50 ft AGL | 126.29 | kt |  |  |
| VS bei 50 ft AGL | -936.38 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.1 | ° |  |  |
| IAS bei 20 ft AGL | 125.55 | kt |  |  |
| VS bei 20 ft AGL | -964.56 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 404.38 | s |  |  |
| IAS beim Aufsetzen | 122.9 | kt |  |  |
| GS beim Aufsetzen | 126.4 | kt |  |  |
| Sinkrate beim Aufsetzen | -983.91 | ft/min | ≥ -300 | ABWEICHUNG |
| Nicklage beim Aufsetzen | -9.04 | ° |  |  |
| Querneigung beim Aufsetzen | 0.05 | ° |  |  |
| Max. G beim Aufsetzen | 2.14 | g |  |  |
| Klappen beim Aufsetzen | 3.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 1.0 | × | 0 | ABWEICHUNG |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 13.87 | s |  |  |
| Ausrollstrecke | 494.87 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 4.15 | % |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 319s:1 → 343s:2 → 366s:3 → 418s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
