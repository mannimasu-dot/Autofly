# Flugtest-Protokoll 2026-12-03_13-07-54

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Landung (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-01_11-30-12_AbLandung_c172_kurve1`)
- Commit: `abdba68` (geänderte Dateien: 93)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 500, "SideMeters": 10000, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 900, "LandingIcao": "EDDV", "ClickAutoThrottle": false, "TrimDiagnose": false, "StartDannLandung": false, "VorversatzMitATT": false, "StartAltitudeFeet": 1500, "Grossflugzeug": false}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Landung | 21.5 | 445.2 | 423.7 | ok |

## Gesamtergebnis: 5 Richtwerte erfüllt, 0 Abweichungen



## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 423.68 | s |  |  |
| Flugplatz | EDDV |  |  |  |
| Längste Landebahn | 3198.0 | m | > 500 m | OK |
| IAS bei 1000 ft AGL | 95.11 | kt |  |  |
| VS bei 1000 ft AGL | -386.81 | ft/min |  |  |
| IAS bei 500 ft AGL | 93.6 | kt |  |  |
| VS bei 500 ft AGL | -400.52 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 0.01 | ° |  |  |
| IAS bei 200 ft AGL | 75.82 | kt |  |  |
| VS bei 200 ft AGL | -402.17 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 0.03 | ° |  |  |
| IAS bei 100 ft AGL | 74.79 | kt |  |  |
| VS bei 100 ft AGL | -394.89 | ft/min |  |  |
| IAS bei 50 ft AGL | 74.51 | kt |  |  |
| VS bei 50 ft AGL | -392.58 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.05 | ° |  |  |
| IAS bei 20 ft AGL | 74.21 | kt |  |  |
| VS bei 20 ft AGL | -363.56 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzposition relativ zu P4 | nicht messbar: Bahnplan fehlt |  |  |  |
| Aufsetzzeit nach Start der Phase | 395.35 | s |  |  |
| IAS beim Aufsetzen | 66.77 | kt |  |  |
| GS beim Aufsetzen | 71.75 | kt |  |  |
| Sinkrate beim Aufsetzen | -255.01 | ft/min | ≥ -300 | OK |
| Nicklage beim Aufsetzen | -2.75 | ° |  |  |
| Querneigung beim Aufsetzen | 0.81 | ° |  |  |
| Max. G beim Aufsetzen | 1.22 | g |  |  |
| Klappen beim Aufsetzen | 3.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 0.0 | × | 0 | OK |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 17.83 | s |  |  |
| Ausrollstrecke | 334.84 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 7.89 | % |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 209s:1 → 264s:2 → 321s:3 → 414s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
