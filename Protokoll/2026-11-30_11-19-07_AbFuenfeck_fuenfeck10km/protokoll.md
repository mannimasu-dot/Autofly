# Flugtest-Protokoll 2026-11-30_11-19-07

- Flugzeug: **Microsoft Vision Jet Executive Seating**
- Status: **abgebrochen: AutoFly beendet (Phase Fuenfeck-Route)**
- Start ab: Fuenfeck (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-11-30_10-44-23_erstlauf`)
- Commit: `456efe7` (geänderte Dateien: 29)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 180, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Fuenfeck-Route | 30.9 | 57.2 | 26.3 | abgebrochen |

## Gesamtergebnis: 1 Richtwerte erfüllt, 1 Abweichungen

- **Fünfeck-Route**: Wegpunkte passiert (≤ 500 m) = 0 von 5 (Richtwert 5)


## Fünfeck-Route

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 26.29 | s |  |  |
| Wegpunkte passiert (≤ 500 m) | 0 | von 5 | 5 | ABWEICHUNG |
| Max. Querneigung | 7.88 | ° | ≤ 35° | OK |
| Min. IAS | 0.0 | kt |  |  |
| Max. IAS | 5.24 | kt |  |  |
| Max. VS (Betrag) | 29.81 | ft/min |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
