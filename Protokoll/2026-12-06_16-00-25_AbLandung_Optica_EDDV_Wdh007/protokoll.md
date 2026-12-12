# Flugtest-Protokoll 2026-12-06_16-00-25

- Flugzeug: **Optica: Passengers**
- Status: **ok**
- Start ab: Landung (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-06_14-32-02_Optica_Basis`)
- Commit: `abdba68` (geänderte Dateien: 224)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": true, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": true, "OhneFuenfeck": true, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Landevorbereitung AP/ATT/LVL | 0.9 | 84.5 | 83.6 | ok |
| 2 | Landung | 84.5 | 517.9 | 433.4 | ok |

## Gesamtergebnis: 5 Richtwerte erfüllt, 2 Abweichungen

- **Landung**: Aufsetzposition relativ zu P4 (vorwärts positiv) = 602.62 m (Richtwert 30–70 m)
- **Landung**: Prellen (Wiederabheben nach Aufsetzen) = 3.0 × (Richtwert 0)

**Es ist noch was zu verbessern.**


## Landevorbereitung AP/ATT/LVL

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Beobachtungsdauer | 83.59 | s |  |  |

## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 433.37 | s |  |  |
| Flugplatz | EDDV |  |  |  |
| Längste Landebahn | 3198.0 | m | ≥ 1000 m | OK |
| Länge der tatsächlich gewählten Bahn | 3198.2 | m |  |  |
| IAS bei 1000 ft AGL | 84.34 | kt |  |  |
| VS bei 1000 ft AGL | -346.22 | ft/min |  |  |
| IAS bei 500 ft AGL | 85.07 | kt |  |  |
| VS bei 500 ft AGL | -356.95 | ft/min |  |  |
| Querneigung bei 500 ft AGL | 0.24 | ° |  |  |
| IAS bei 200 ft AGL | 64.23 | kt |  |  |
| VS bei 200 ft AGL | -340.08 | ft/min |  |  |
| Querneigung bei 200 ft AGL | 0.26 | ° |  |  |
| IAS bei 100 ft AGL | 64.82 | kt |  |  |
| VS bei 100 ft AGL | -348.02 | ft/min |  |  |
| IAS bei 50 ft AGL | 64.92 | kt |  |  |
| VS bei 50 ft AGL | -350.31 | ft/min |  |  |
| Querneigung bei 50 ft AGL | 0.23 | ° |  |  |
| IAS bei 20 ft AGL | 64.97 | kt |  |  |
| VS bei 20 ft AGL | -316.31 | ft/min |  |  |
| Aufgesetzt | 1 |  | ja | OK |
| Aufsetzposition relativ zu P4 (vorwärts positiv) | 602.62 | m | 30–70 m | ABWEICHUNG |
| Abstand zum Soll-Aufsetzpunkt längs der Bahn | 552.62 | m |  |  |
| Seitliche Abweichung beim Aufsetzen | 0.23 | m |  |  |
| Erster Bodenkontakt innerhalb der gewählten Bahn | 1 |  | ja | OK |
| Aufsetzzeit nach Start der Phase | 409.13 | s |  |  |
| IAS beim Aufsetzen | 60.25 | kt |  |  |
| GS beim Aufsetzen | 65.89 | kt |  |  |
| Sinkrate beim Aufsetzen | -163.01 | ft/min | ≥ -300 | OK |
| Nicklage beim Aufsetzen | 1.25 | ° |  |  |
| Querneigung beim Aufsetzen | 0.53 | ° |  |  |
| Max. G beim Aufsetzen | 1.29 | g |  |  |
| Klappenstufe beim Aufsetzen | 5.0 |  |  |  |
| Bugfahrwerk beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk links beim Aufsetzen | 100.0 | % |  |  |
| Hauptfahrwerk rechts beim Aufsetzen | 100.0 | % |  |  |
| Bremsklappen beim Aufsetzen | 0.0 | % |  |  |
| Prellen (Wiederabheben nach Aufsetzen) | 3.0 | × | 0 | ABWEICHUNG |
| Größte Höhe beim Wiederabheben | 4.57 | ft AGL |  |  |
| Längste gemessene Luftphase bis zum erneuten Aufsetzen | 0.86 | s |  |  |
| Zweiter Bodenkontakt nach dem ersten Aufsetzen | 1.18 | s |  |  |
| Stillstand erreicht | 1 |  | ja | OK |
| Ausrollzeit | 13.89 | s |  |  |
| Ausrollstrecke | 305.11 | m |  |  |
| Max. Bremse (links) | 1.0 | % |  |  |
| Max. Seitenruder (Betrag) im Ausrollen | 15.61 | % |  |  |
| Klappenwechsel 0→1: höchste VS (−1/+5 s) | -141.77 | ft/min |  |  |
| Klappenwechsel 1→2: höchste VS (−1/+5 s) | -211.39 | ft/min |  |  |
| Klappenwechsel 2→5: höchste VS (−1/+5 s) | -48.05 | ft/min |  |  |
| Klappenverlauf (Zeit seit Phasenstart : Stellung) | 0s:0 → 194s:1 → 259s:2 → 323s:5 → 423s:0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
