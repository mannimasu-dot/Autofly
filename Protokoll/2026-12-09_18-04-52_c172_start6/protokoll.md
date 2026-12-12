# Flugtest-Protokoll 2026-12-09_18-04-52

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Start
- Commit: `abdba68` (geänderte Dateien: 496)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 2000 ft | 4.1 | 208.1 | 204.0 | ok |

## Gesamtergebnis: 6 Richtwerte erfüllt, 2 Abweichungen

- **Start**: Prüfmaß: Steigrate, Streuung vom Mittelwert = 5.55 % (Richtwert ≤ 3 %)
- **Start**: Prüfmaß: IAS, Spitze-Spitze = 5.75 kt (Richtwert ≤ 5 kt)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 203.96 | s |  |  |
| Rollbeginn nach Klick | 12.66 | s |  |  |
| IAS beim Abheben | 65.16 | kt |  |  |
| Rollzeit bis Abheben | 15.92 | s |  |  |
| Rollstrecke bis Abheben | 395.6 | m |  |  |
| Nicklage beim Abheben | -5.33 | ° |  |  |
| Max. Abweichung von der Mittellinie | 2.21 | m |  |  |
| Max. Kursabweichung beim Rollen | 0.4 | ° |  |  |
| Zeit Abheben bis 200 ft AGL | 17.51 | s |  |  |
| Größtes Absacken im Steigflug | 37.84 | ft |  |  |
| Min. VS im Steigflug | -438.04 | ft/min |  |  |
| Max. VS im Steigflug | 1300.43 | ft/min |  |  |
| Max. Nicklage | -0.61 | ° |  |  |
| Min. Nicklage | -12.3 | ° |  |  |
| Min. IAS in der Luft | 75.7 | kt |  |  |
| Max. IAS in der Luft | 88.1 | kt |  |  |
| Max. Querneigung | 1.33 | ° | ≤ 35° | OK |
| Überschwingen über 2000 ft | 2.33 | ft |  |  |
| Zeit bis 2000 ft (±50 ft) | 154.14 | s |  |  |
| 2000 ft stabil erreicht | 1 |  | ja | OK |
| Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) | 5.6 | ft | ≤ 25 ft | OK |
| Prüfmaß: Steigrate, Streuung vom Mittelwert | 5.55 | % | ≤ 3 % | ABWEICHUNG |
| Prüfmaß: Nicklage, Streuung | 0.28 | ° | ≤ 0,5° | OK |
| Prüfmaß: IAS, Spitze-Spitze | 5.75 | kt | ≤ 5 kt | ABWEICHUNG |
| Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) | 0.4 | ° | ≤ 1,5° | OK |
| Prüfmaß: Fahrwerk (Festfahrwerk oder keine Fahrwerksdaten, nicht bewertet) | 0 |  |  |  |
| Prüfmaß: Startklappen, Beginn des Einfahrens nach bestätigter positiver Steigrate | -0.17 | s | ≤ 3 s | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
