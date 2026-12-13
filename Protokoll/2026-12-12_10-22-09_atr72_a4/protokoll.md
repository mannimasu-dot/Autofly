# Flugtest-Protokoll 2026-12-12_10-22-09

- Flugzeug: **ATR 72-600 Highline 01**
- Status: **ok**
- Start ab: Start
- Commit: `bd22d19` (geänderte Dateien: 194)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 2000, "SideMeters": 8000, "ClickAutoThrottle": false, "StartAltitudeFeet": 3000, "Grossflugzeug": true, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2234, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 8000, "RouteTimeoutSeconds": 1200, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 3000 ft | 4.0 | 265.4 | 261.3 | ok |

## Gesamtergebnis: 4 Richtwerte erfüllt, 5 Abweichungen

- **Start**: Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) = 200.36 ft (Richtwert ≤ 25 ft)
- **Start**: Prüfmaß: Steigrate, Streuung vom Mittelwert = 85.49 % (Richtwert ≤ 5 %)
- **Start**: Prüfmaß: Nicklage, Streuung = 2.9 ° (Richtwert ≤ 0,5°)
- **Start**: Prüfmaß: IAS, Spitze-Spitze = 33.77 kt (Richtwert ≤ 5 kt)
- **Start**: Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) = 1.58 ° (Richtwert ≤ 1,5°)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 261.35 | s |  |  |
| Rollbeginn nach Klick | 5.48 | s |  |  |
| IAS beim Abheben | 130.6 | kt |  |  |
| Rollzeit bis Abheben | 20.97 | s |  |  |
| Rollstrecke bis Abheben | 777.85 | m |  |  |
| Nicklage beim Abheben | -2.9 | ° |  |  |
| Max. Abweichung von der Mittellinie | 0.53 | m |  |  |
| Max. Kursabweichung beim Rollen | 0.15 | ° |  |  |
| Zeit Abheben bis 200 ft AGL | 9.33 | s |  |  |
| Größtes Absacken im Steigflug | 261.68 | ft |  |  |
| Min. VS im Steigflug | -1512.7 | ft/min |  |  |
| Max. VS im Steigflug | 2088.59 | ft/min |  |  |
| Max. Nicklage | 2.16 | ° |  |  |
| Min. Nicklage | -10.69 | ° |  |  |
| Min. IAS in der Luft | 143.09 | kt |  |  |
| Max. IAS in der Luft | 176.89 | kt |  |  |
| Max. Querneigung | 2.13 | ° | ≤ 35° | OK |
| Überschwingen über 3000 ft | 257.8 | ft |  |  |
| Zeit bis 3000 ft (±50 ft) | 184.26 | s |  |  |
| 3000 ft stabil erreicht | 1 |  | ja | OK |
| Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) | 200.36 | ft | ≤ 25 ft | ABWEICHUNG |
| Prüfmaß: Steigrate, Streuung vom Mittelwert | 85.49 | % | ≤ 5 % | ABWEICHUNG |
| Prüfmaß: Nicklage, Streuung | 2.9 | ° | ≤ 0,5° | ABWEICHUNG |
| Prüfmaß: IAS, Spitze-Spitze | 33.77 | kt | ≤ 5 kt | ABWEICHUNG |
| Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) | 1.58 | ° | ≤ 1,5° | ABWEICHUNG |
| Prüfmaß: Fahrwerk, Beginn des Einfahrens nach bestätigter positiver Steigrate | 0.07 | s | ≤ 3 s | OK |
| Prüfmaß: Startklappen, Einfahrbefehl nach bestätigter positiver Steigrate | 6.33 | s | 5 s ≤ t ≤ 8 s | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
