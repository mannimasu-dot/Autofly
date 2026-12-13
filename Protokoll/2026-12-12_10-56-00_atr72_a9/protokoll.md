# Flugtest-Protokoll 2026-12-12_10-56-00

- Flugzeug: **ATR 72-600 Highline 01**
- Status: **ok**
- Start ab: Start
- Commit: `bd22d19` (geänderte Dateien: 203)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 2000, "SideMeters": 8000, "ClickAutoThrottle": false, "StartAltitudeFeet": 3000, "Grossflugzeug": true, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2234, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 8000, "RouteTimeoutSeconds": 1200, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 3000 ft | 4.1 | 230.3 | 226.3 | ok |

## Gesamtergebnis: 4 Richtwerte erfüllt, 5 Abweichungen

- **Start**: Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) = 128.7 ft (Richtwert ≤ 25 ft)
- **Start**: Prüfmaß: Steigrate, Streuung vom Mittelwert = 53.99 % (Richtwert ≤ 5 %)
- **Start**: Prüfmaß: Nicklage, Streuung = 2.9 ° (Richtwert ≤ 0,5°)
- **Start**: Prüfmaß: IAS, Spitze-Spitze = 48.59 kt (Richtwert ≤ 5 kt)
- **Start**: Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) = 2.39 ° (Richtwert ≤ 1,5°)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 226.29 | s |  |  |
| Rollbeginn nach Klick | 5.37 | s |  |  |
| IAS beim Abheben | 130.72 | kt |  |  |
| Rollzeit bis Abheben | 21.03 | s |  |  |
| Rollstrecke bis Abheben | 779.53 | m |  |  |
| Nicklage beim Abheben | -2.96 | ° |  |  |
| Max. Abweichung von der Mittellinie | 0.55 | m |  |  |
| Max. Kursabweichung beim Rollen | 0.14 | ° |  |  |
| Zeit Abheben bis 200 ft AGL | 8.83 | s |  |  |
| Größtes Absacken im Steigflug | 52.54 | ft |  |  |
| Min. VS im Steigflug | -570.58 | ft/min |  |  |
| Max. VS im Steigflug | 5004.55 | ft/min |  |  |
| Max. Nicklage | -1.2 | ° |  |  |
| Min. Nicklage | -18.03 | ° |  |  |
| Min. IAS in der Luft | 136.74 | kt |  |  |
| Max. IAS in der Luft | 198.46 | kt |  |  |
| Max. Querneigung | 2.51 | ° | ≤ 35° | OK |
| Überschwingen über 3000 ft | 13.66 | ft |  |  |
| Zeit bis 3000 ft (±50 ft) | 126.0 | s |  |  |
| 3000 ft stabil erreicht | 1 |  | ja | OK |
| Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) | 128.7 | ft | ≤ 25 ft | ABWEICHUNG |
| Prüfmaß: Steigrate, Streuung vom Mittelwert | 53.99 | % | ≤ 5 % | ABWEICHUNG |
| Prüfmaß: Nicklage, Streuung | 2.9 | ° | ≤ 0,5° | ABWEICHUNG |
| Prüfmaß: IAS, Spitze-Spitze | 48.59 | kt | ≤ 5 kt | ABWEICHUNG |
| Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) | 2.39 | ° | ≤ 1,5° | ABWEICHUNG |
| Prüfmaß: Fahrwerk, Beginn des Einfahrens nach bestätigter positiver Steigrate | 0.1 | s | ≤ 3 s | OK |
| Prüfmaß: Startklappen, Einfahrbefehl nach bestätigter positiver Steigrate | 6.37 | s | 5 s ≤ t ≤ 8 s | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
