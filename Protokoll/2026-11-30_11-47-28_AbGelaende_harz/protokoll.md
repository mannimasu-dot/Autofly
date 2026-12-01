# Flugtest-Protokoll 2026-11-30_11-47-28

- Flugzeug: **Microsoft Vision Jet Executive Seating**
- Status: **laeuft**
- Start ab: Gelaende (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-11-30_11-36-58_AbFuenfeck_bank30`)
- Commit: `456efe7` (geänderte Dateien: 29)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Gelaende-Hoehe 10 min | 49.8 | 654.5 | 604.7 | ok |
| 2 | Landung | 654.5 | 670.8 | 16.3 | laeuft |

## Gesamtergebnis: 0 Richtwerte erfüllt, 2 Abweichungen

- **Gelände-Höhe**: Max. Unterschreitung des Sollwerts = 357.57 ft (Richtwert ≤ 200 ft)
- **Landung**: Aufgesetzt = 0  (Richtwert ja)


## Gelände-Höhe

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 604.71 | s |  |  |
| AGL-Sollwert (Datei-Gelände + Abstand) | 1000.0 | ft |  |  |
| AGL-Abweichung Mittel | 730.25 | ft |  |  |
| AGL-Abweichung Streuung | 487.53 | ft |  |  |
| Max. Unterschreitung des Sollwerts | 357.57 | ft | ≤ 200 ft | ABWEICHUNG |
| Max. Überschreitung des Sollwerts | 1957.84 | ft |  |  |
| Min. AGL | 642.43 | ft |  |  |
| Max. AGL | 2957.84 | ft |  |  |
| Zeitanteil innerhalb ±200 ft | 15.06 | % |  |  |
| Geländehöhe min | 472.08 | ft |  |  |
| Geländehöhe max | 2414.74 | ft |  |  |
| Max. VS (Betrag) | 2301.0 | ft/min |  |  |
| Min. IAS | 196.22 | kt |  |  |
| Max. IAS | 224.85 | kt |  |  |
| Max. Querneigung | 20.99 | ° |  |  |
| Max. Kursabweichung zum Beginn | 22.85 | ° |  |  |

## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 16.27 | s |  |  |
| Aufgesetzt | 0 |  | ja | ABWEICHUNG |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
