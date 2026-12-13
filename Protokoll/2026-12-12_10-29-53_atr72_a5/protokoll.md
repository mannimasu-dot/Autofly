# Flugtest-Protokoll 2026-12-12_10-29-53

- Flugzeug: **ATR 72-600 Highline 01**
- Status: **ok**
- Start ab: Start
- Commit: `bd22d19` (geänderte Dateien: 196)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 2000, "SideMeters": 8000, "ClickAutoThrottle": false, "StartAltitudeFeet": 3000, "Grossflugzeug": true, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2234, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 8000, "RouteTimeoutSeconds": 1200, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 3000 ft | 4.0 | 243.6 | 239.6 | ok |

## Gesamtergebnis: 5 Richtwerte erfüllt, 4 Abweichungen

- **Start**: Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) = 163.32 ft (Richtwert ≤ 25 ft)
- **Start**: Prüfmaß: Steigrate, Streuung vom Mittelwert = 79.65 % (Richtwert ≤ 5 %)
- **Start**: Prüfmaß: Nicklage, Streuung = 2.64 ° (Richtwert ≤ 0,5°)
- **Start**: Prüfmaß: IAS, Spitze-Spitze = 30.45 kt (Richtwert ≤ 5 kt)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 239.63 | s |  |  |
| Rollbeginn nach Klick | 5.37 | s |  |  |
| IAS beim Abheben | 130.54 | kt |  |  |
| Rollzeit bis Abheben | 21.04 | s |  |  |
| Rollstrecke bis Abheben | 777.39 | m |  |  |
| Nicklage beim Abheben | -2.92 | ° |  |  |
| Max. Abweichung von der Mittellinie | 0.55 | m |  |  |
| Max. Kursabweichung beim Rollen | 0.15 | ° |  |  |
| Zeit Abheben bis 200 ft AGL | 9.24 | s |  |  |
| Größtes Absacken im Steigflug | 40.03 | ft |  |  |
| Min. VS im Steigflug | -350.62 | ft/min |  |  |
| Max. VS im Steigflug | 2020.1 | ft/min |  |  |
| Max. Nicklage | -2.23 | ° |  |  |
| Min. Nicklage | -11.52 | ° |  |  |
| Min. IAS in der Luft | 140.63 | kt |  |  |
| Max. IAS in der Luft | 175.94 | kt |  |  |
| Max. Querneigung | 2.77 | ° | ≤ 35° | OK |
| Überschwingen über 3000 ft | 6.49 | ft |  |  |
| Zeit bis 3000 ft (±50 ft) | 202.91 | s |  |  |
| 3000 ft stabil erreicht | 1 |  | ja | OK |
| Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) | 163.32 | ft | ≤ 25 ft | ABWEICHUNG |
| Prüfmaß: Steigrate, Streuung vom Mittelwert | 79.65 | % | ≤ 5 % | ABWEICHUNG |
| Prüfmaß: Nicklage, Streuung | 2.64 | ° | ≤ 0,5° | ABWEICHUNG |
| Prüfmaß: IAS, Spitze-Spitze | 30.45 | kt | ≤ 5 kt | ABWEICHUNG |
| Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) | 1.37 | ° | ≤ 1,5° | OK |
| Prüfmaß: Fahrwerk, Beginn des Einfahrens nach bestätigter positiver Steigrate | 0.1 | s | ≤ 3 s | OK |
| Prüfmaß: Startklappen, Einfahrbefehl nach bestätigter positiver Steigrate | 6.35 | s | 5 s ≤ t ≤ 8 s | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
