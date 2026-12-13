# Flugtest-Protokoll 2026-12-12_11-03-41

- Flugzeug: **ATR 72-600 Highline 01**
- Status: **ok**
- Start ab: Start
- Commit: `bd22d19` (geänderte Dateien: 208)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 2000, "SideMeters": 8000, "ClickAutoThrottle": false, "StartAltitudeFeet": 3000, "Grossflugzeug": true, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2234, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 8000, "RouteTimeoutSeconds": 1200, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 3000 ft | 4.0 | 188.5 | 184.5 | ok |

## Gesamtergebnis: 4 Richtwerte erfüllt, 5 Abweichungen

- **Start**: Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) = 79.48 ft (Richtwert ≤ 25 ft)
- **Start**: Prüfmaß: Steigrate, Streuung vom Mittelwert = 30.13 % (Richtwert ≤ 5 %)
- **Start**: Prüfmaß: Nicklage, Streuung = 2.27 ° (Richtwert ≤ 0,5°)
- **Start**: Prüfmaß: IAS, Spitze-Spitze = 24.59 kt (Richtwert ≤ 5 kt)
- **Start**: Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) = 2.5 ° (Richtwert ≤ 1,5°)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 184.48 | s |  |  |
| Rollbeginn nach Klick | 2.05 | s |  |  |
| IAS beim Abheben | 130.36 | kt |  |  |
| Rollzeit bis Abheben | 21.39 | s |  |  |
| Rollstrecke bis Abheben | 777.39 | m |  |  |
| Nicklage beim Abheben | -2.91 | ° |  |  |
| Max. Abweichung von der Mittellinie | 0.29 | m |  |  |
| Max. Kursabweichung beim Rollen | 0.14 | ° |  |  |
| Zeit Abheben bis 200 ft AGL | 8.85 | s |  |  |
| Größtes Absacken im Steigflug | 0.95 | ft |  |  |
| Min. VS im Steigflug | -30.6 | ft/min |  |  |
| Max. VS im Steigflug | 2557.0 | ft/min |  |  |
| Max. Nicklage | -2.79 | ° |  |  |
| Min. Nicklage | -12.58 | ° |  |  |
| Min. IAS in der Luft | 146.75 | kt |  |  |
| Max. IAS in der Luft | 175.43 | kt |  |  |
| Max. Querneigung | 2.8 | ° | ≤ 35° | OK |
| Überschwingen über 3000 ft | 0.0 | ft |  |  |
| Zeit bis 3000 ft (±50 ft) | 160.26 | s |  |  |
| 3000 ft stabil erreicht | 1 |  | ja | OK |
| Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) | 79.48 | ft | ≤ 25 ft | ABWEICHUNG |
| Prüfmaß: Steigrate, Streuung vom Mittelwert | 30.13 | % | ≤ 5 % | ABWEICHUNG |
| Prüfmaß: Nicklage, Streuung | 2.27 | ° | ≤ 0,5° | ABWEICHUNG |
| Prüfmaß: IAS, Spitze-Spitze | 24.59 | kt | ≤ 5 kt | ABWEICHUNG |
| Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) | 2.5 | ° | ≤ 1,5° | ABWEICHUNG |
| Prüfmaß: Fahrwerk, Beginn des Einfahrens nach bestätigter positiver Steigrate | 0.1 | s | ≤ 3 s | OK |
| Prüfmaß: Startklappen, Einfahrbefehl nach bestätigter positiver Steigrate | 6.38 | s | 5 s ≤ t ≤ 8 s | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
