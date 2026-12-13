# Flugtest-Protokoll 2026-12-12_10-41-10

- Flugzeug: **ATR 72-600 Highline 01**
- Status: **ok**
- Start ab: Start
- Commit: `bd22d19` (geänderte Dateien: 199)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 2000, "SideMeters": 8000, "ClickAutoThrottle": false, "StartAltitudeFeet": 3000, "Grossflugzeug": true, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2234, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 8000, "RouteTimeoutSeconds": 1200, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 3000 ft | 4.0 | 242.8 | 238.8 | ok |

## Gesamtergebnis: 5 Richtwerte erfüllt, 4 Abweichungen

- **Start**: Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) = 131.42 ft (Richtwert ≤ 25 ft)
- **Start**: Prüfmaß: Steigrate, Streuung vom Mittelwert = 69.45 % (Richtwert ≤ 5 %)
- **Start**: Prüfmaß: Nicklage, Streuung = 2.95 ° (Richtwert ≤ 0,5°)
- **Start**: Prüfmaß: IAS, Spitze-Spitze = 26.09 kt (Richtwert ≤ 5 kt)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 238.76 | s |  |  |
| Rollbeginn nach Klick | 5.48 | s |  |  |
| IAS beim Abheben | 130.48 | kt |  |  |
| Rollzeit bis Abheben | 21.02 | s |  |  |
| Rollstrecke bis Abheben | 775.92 | m |  |  |
| Nicklage beim Abheben | -2.9 | ° |  |  |
| Max. Abweichung von der Mittellinie | 0.53 | m |  |  |
| Max. Kursabweichung beim Rollen | 0.15 | ° |  |  |
| Zeit Abheben bis 200 ft AGL | 9.13 | s |  |  |
| Größtes Absacken im Steigflug | 16.93 | ft |  |  |
| Min. VS im Steigflug | -182.72 | ft/min |  |  |
| Max. VS im Steigflug | 2354.19 | ft/min |  |  |
| Max. Nicklage | -2.08 | ° |  |  |
| Min. Nicklage | -13.76 | ° |  |  |
| Min. IAS in der Luft | 137.03 | kt |  |  |
| Max. IAS in der Luft | 178.44 | kt |  |  |
| Max. Querneigung | 2.26 | ° | ≤ 35° | OK |
| Überschwingen über 3000 ft | 6.97 | ft |  |  |
| Zeit bis 3000 ft (±50 ft) | 186.06 | s |  |  |
| 3000 ft stabil erreicht | 1 |  | ja | OK |
| Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) | 131.42 | ft | ≤ 25 ft | ABWEICHUNG |
| Prüfmaß: Steigrate, Streuung vom Mittelwert | 69.45 | % | ≤ 5 % | ABWEICHUNG |
| Prüfmaß: Nicklage, Streuung | 2.95 | ° | ≤ 0,5° | ABWEICHUNG |
| Prüfmaß: IAS, Spitze-Spitze | 26.09 | kt | ≤ 5 kt | ABWEICHUNG |
| Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) | 1.23 | ° | ≤ 1,5° | OK |
| Prüfmaß: Fahrwerk, Beginn des Einfahrens nach bestätigter positiver Steigrate | 0.1 | s | ≤ 3 s | OK |
| Prüfmaß: Startklappen, Einfahrbefehl nach bestätigter positiver Steigrate | 6.37 | s | 5 s ≤ t ≤ 8 s | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
