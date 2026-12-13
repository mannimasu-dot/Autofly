# Flugtest-Protokoll 2026-12-12_09-35-53

- Flugzeug: **ATR 72-600 Highline 01**
- Status: **ok**
- Start ab: Start
- Commit: `bd22d19` (geänderte Dateien: 182)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 2000, "SideMeters": 8000, "ClickAutoThrottle": false, "StartAltitudeFeet": 3000, "Grossflugzeug": true, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2234, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 8000, "RouteTimeoutSeconds": 1200, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 3000 ft | 4.1 | 441.0 | 436.8 | zeitueberschreitung |

## Gesamtergebnis: 3 Richtwerte erfüllt, 6 Abweichungen

- **Start**: 3000 ft stabil erreicht = 0  (Richtwert ja)
- **Start**: Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) = 34.09 ft (Richtwert ≤ 25 ft)
- **Start**: Prüfmaß: Steigrate, Streuung vom Mittelwert = 12.29 % (Richtwert ≤ 5 %)
- **Start**: Prüfmaß: Nicklage, Streuung = 1.21 ° (Richtwert ≤ 0,5°)
- **Start**: Prüfmaß: IAS, Spitze-Spitze = 10.7 kt (Richtwert ≤ 5 kt)
- **Start**: Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) = 2.68 ° (Richtwert ≤ 1,5°)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 436.83 | s |  |  |
| Rollbeginn nach Klick | 5.49 | s |  |  |
| IAS beim Abheben | 130.35 | kt |  |  |
| Rollzeit bis Abheben | 20.99 | s |  |  |
| Rollstrecke bis Abheben | 773.7 | m |  |  |
| Nicklage beim Abheben | -2.86 | ° |  |  |
| Max. Abweichung von der Mittellinie | 0.55 | m |  |  |
| Max. Kursabweichung beim Rollen | 0.15 | ° |  |  |
| Zeit Abheben bis 200 ft AGL | 8.84 | s |  |  |
| Größtes Absacken im Steigflug | 417.73 | ft |  |  |
| Min. VS im Steigflug | -2441.59 | ft/min |  |  |
| Max. VS im Steigflug | 3995.72 | ft/min |  |  |
| Max. Nicklage | 5.75 | ° |  |  |
| Min. Nicklage | -17.23 | ° |  |  |
| Min. IAS in der Luft | 146.76 | kt |  |  |
| Max. IAS in der Luft | 195.06 | kt |  |  |
| Max. Querneigung | 2.93 | ° | ≤ 35° | OK |
| Überschwingen über 3000 ft | 256.53 | ft |  |  |
| Zeit bis 3000 ft (±50 ft) | 95.76 | s |  |  |
| 3000 ft stabil erreicht | 0 |  | ja | ABWEICHUNG |
| Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) | 34.09 | ft | ≤ 25 ft | ABWEICHUNG |
| Prüfmaß: Steigrate, Streuung vom Mittelwert | 12.29 | % | ≤ 5 % | ABWEICHUNG |
| Prüfmaß: Nicklage, Streuung | 1.21 | ° | ≤ 0,5° | ABWEICHUNG |
| Prüfmaß: IAS, Spitze-Spitze | 10.7 | kt | ≤ 5 kt | ABWEICHUNG |
| Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) | 2.68 | ° | ≤ 1,5° | ABWEICHUNG |
| Prüfmaß: Fahrwerk, Beginn des Einfahrens nach bestätigter positiver Steigrate | 0.08 | s | ≤ 3 s | OK |
| Prüfmaß: Startklappen, Einfahrbefehl nach bestätigter positiver Steigrate | 6.33 | s | 5 s ≤ t ≤ 8 s | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
