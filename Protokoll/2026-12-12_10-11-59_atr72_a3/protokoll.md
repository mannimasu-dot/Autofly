# Flugtest-Protokoll 2026-12-12_10-11-59

- Flugzeug: **ATR 72-600 Highline 01**
- Status: **ok**
- Start ab: Start
- Commit: `bd22d19` (geänderte Dateien: 192)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 2000, "SideMeters": 8000, "ClickAutoThrottle": false, "StartAltitudeFeet": 3000, "Grossflugzeug": true, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2234, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 8000, "RouteTimeoutSeconds": 1200, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 3000 ft | 4.1 | 161.9 | 157.8 | ok |

## Gesamtergebnis: 4 Richtwerte erfüllt, 5 Abweichungen

- **Start**: Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) = 106.08 ft (Richtwert ≤ 25 ft)
- **Start**: Prüfmaß: Steigrate, Streuung vom Mittelwert = 38.07 % (Richtwert ≤ 5 %)
- **Start**: Prüfmaß: Nicklage, Streuung = 3.34 ° (Richtwert ≤ 0,5°)
- **Start**: Prüfmaß: IAS, Spitze-Spitze = 16.86 kt (Richtwert ≤ 5 kt)
- **Start**: Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) = 2.26 ° (Richtwert ≤ 1,5°)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 157.78 | s |  |  |
| Rollbeginn nach Klick | 5.34 | s |  |  |
| IAS beim Abheben | 130.57 | kt |  |  |
| Rollzeit bis Abheben | 21.02 | s |  |  |
| Rollstrecke bis Abheben | 777.39 | m |  |  |
| Nicklage beim Abheben | -2.92 | ° |  |  |
| Max. Abweichung von der Mittellinie | 0.55 | m |  |  |
| Max. Kursabweichung beim Rollen | 0.15 | ° |  |  |
| Zeit Abheben bis 200 ft AGL | 9.18 | s |  |  |
| Größtes Absacken im Steigflug | 253.18 | ft |  |  |
| Min. VS im Steigflug | -1588.64 | ft/min |  |  |
| Max. VS im Steigflug | 4168.93 | ft/min |  |  |
| Max. Nicklage | 2.68 | ° |  |  |
| Min. Nicklage | -17.96 | ° |  |  |
| Min. IAS in der Luft | 145.96 | kt |  |  |
| Max. IAS in der Luft | 183.45 | kt |  |  |
| Max. Querneigung | 2.12 | ° | ≤ 35° | OK |
| Überschwingen über 3000 ft | 435.71 | ft |  |  |
| Zeit bis 3000 ft (±50 ft) | 118.74 | s |  |  |
| 3000 ft stabil erreicht | 1 |  | ja | OK |
| Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) | 106.08 | ft | ≤ 25 ft | ABWEICHUNG |
| Prüfmaß: Steigrate, Streuung vom Mittelwert | 38.07 | % | ≤ 5 % | ABWEICHUNG |
| Prüfmaß: Nicklage, Streuung | 3.34 | ° | ≤ 0,5° | ABWEICHUNG |
| Prüfmaß: IAS, Spitze-Spitze | 16.86 | kt | ≤ 5 kt | ABWEICHUNG |
| Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) | 2.26 | ° | ≤ 1,5° | ABWEICHUNG |
| Prüfmaß: Fahrwerk, Beginn des Einfahrens nach bestätigter positiver Steigrate | 0.1 | s | ≤ 3 s | OK |
| Prüfmaß: Startklappen, Einfahrbefehl nach bestätigter positiver Steigrate | 6.34 | s | 5 s ≤ t ≤ 8 s | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
