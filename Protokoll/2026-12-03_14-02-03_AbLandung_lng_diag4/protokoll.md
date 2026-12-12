# Flugtest-Protokoll 2026-12-03_14-02-03

- Flugzeug: **Asobo Cessna Citation Longitude Passengers**
- Status: **ok**
- Start ab: Landung (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-01_11-17-33_AbLandung_lng_kurve2`)
- Commit: `abdba68` (geänderte Dateien: 100)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 500, "SideMeters": 10000, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 900, "LandingIcao": "EDBC", "ClickAutoThrottle": false, "TrimDiagnose": false, "StartDannLandung": false, "VorversatzMitATT": false, "StartAltitudeFeet": 1500, "Grossflugzeug": false}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Landung | 21.6 | 436.6 | 415.0 | ok |

## Gesamtergebnis: 5 Richtwerte erfüllt, 0 Abweichungen



## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 414.99 | s |  |  |
| Flugplatz | EDBC |  |  |  |
| Längste Landebahn | 2498.0 | m | > 500 m | OK |
| IAS bei 1000 ft AGL | 223.72 | kt |  |  |
| VS bei 1000 ft AGL | -414.93 | ft/min |  |  |
| IAS bei 500 ft AGL | 150.86 | kt |  |  |
| VS bei 500 ft AGL | -683.88 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 2.65 | ° |  |  |
| IAS bei 200 ft AGL | 127.26 | kt |  |  |
| VS bei 200 ft AGL | -792.94 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 0.25 | ° |  |  |
| IAS bei 100 ft AGL | 127.99 | kt |  |  |
| VS bei 100 ft AGL | -684.02 | ft/min |  |  |
| IAS bei 50 ft AGL | 129.73 | kt |  |  |
| VS bei 50 ft AGL | -622.61 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.07 | ° |  |  |
| IAS bei 20 ft AGL | 130.66 | kt |  |  |
| VS bei 20 ft AGL | -586.88 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzposition relativ zu P4 | nicht messbar: Bahnplan fehlt |  |  |  |
| Aufsetzzeit nach Start der Phase | 392.34 | s |  |  |
| IAS beim Aufsetzen | 117.63 | kt |  |  |
| GS beim Aufsetzen | 119.86 | kt |  |  |
| Sinkrate beim Aufsetzen | -221.29 | ft/min | ≥ -300 | OK |
| Nicklage beim Aufsetzen | -2.85 | ° |  |  |
| Querneigung beim Aufsetzen | 0.09 | ° |  |  |
| Max. G beim Aufsetzen | 1.5 | g |  |  |
| Klappen beim Aufsetzen | 3.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 0.0 | × | 0 | OK |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 12.16 | s |  |  |
| Ausrollstrecke | 395.25 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 5.59 | % |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 300s:1 → 323s:2 → 346s:3 → 405s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
