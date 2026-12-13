# Flugtest-Protokoll 2026-12-12_10-48-35

- Flugzeug: **ATR 72-600 Highline 01**
- Status: **ok**
- Start ab: Start
- Commit: `bd22d19` (geänderte Dateien: 201)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 2000, "SideMeters": 8000, "ClickAutoThrottle": false, "StartAltitudeFeet": 3000, "Grossflugzeug": true, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2234, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 8000, "RouteTimeoutSeconds": 1200, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 3000 ft | 4.0 | 243.0 | 238.9 | ok |

## Gesamtergebnis: 5 Richtwerte erfüllt, 4 Abweichungen

- **Start**: Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) = 75.86 ft (Richtwert ≤ 25 ft)
- **Start**: Prüfmaß: Steigrate, Streuung vom Mittelwert = 47.78 % (Richtwert ≤ 5 %)
- **Start**: Prüfmaß: Nicklage, Streuung = 1.7 ° (Richtwert ≤ 0,5°)
- **Start**: Prüfmaß: IAS, Spitze-Spitze = 15.79 kt (Richtwert ≤ 5 kt)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 238.92 | s |  |  |
| Rollbeginn nach Klick | 5.45 | s |  |  |
| IAS beim Abheben | 130.52 | kt |  |  |
| Rollzeit bis Abheben | 20.97 | s |  |  |
| Rollstrecke bis Abheben | 776.25 | m |  |  |
| Nicklage beim Abheben | -2.93 | ° |  |  |
| Max. Abweichung von der Mittellinie | 0.54 | m |  |  |
| Max. Kursabweichung beim Rollen | 0.15 | ° |  |  |
| Zeit Abheben bis 200 ft AGL | 9.03 | s |  |  |
| Größtes Absacken im Steigflug | 16.93 | ft |  |  |
| Min. VS im Steigflug | -181.98 | ft/min |  |  |
| Max. VS im Steigflug | 2134.87 | ft/min |  |  |
| Max. Nicklage | -2.08 | ° |  |  |
| Min. Nicklage | -11.91 | ° |  |  |
| Min. IAS in der Luft | 139.84 | kt |  |  |
| Max. IAS in der Luft | 178.96 | kt |  |  |
| Max. Querneigung | 2.63 | ° | ≤ 35° | OK |
| Überschwingen über 3000 ft | 6.69 | ft |  |  |
| Zeit bis 3000 ft (±50 ft) | 185.8 | s |  |  |
| 3000 ft stabil erreicht | 1 |  | ja | OK |
| Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) | 75.86 | ft | ≤ 25 ft | ABWEICHUNG |
| Prüfmaß: Steigrate, Streuung vom Mittelwert | 47.78 | % | ≤ 5 % | ABWEICHUNG |
| Prüfmaß: Nicklage, Streuung | 1.7 | ° | ≤ 0,5° | ABWEICHUNG |
| Prüfmaß: IAS, Spitze-Spitze | 15.79 | kt | ≤ 5 kt | ABWEICHUNG |
| Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) | 1.43 | ° | ≤ 1,5° | OK |
| Prüfmaß: Fahrwerk, Beginn des Einfahrens nach bestätigter positiver Steigrate | 0.07 | s | ≤ 3 s | OK |
| Prüfmaß: Startklappen, Einfahrbefehl nach bestätigter positiver Steigrate | 6.32 | s | 5 s ≤ t ≤ 8 s | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
