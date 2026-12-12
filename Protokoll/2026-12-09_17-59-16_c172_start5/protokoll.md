# Flugtest-Protokoll 2026-12-09_17-59-16

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Start
- Commit: `abdba68` (geänderte Dateien: 495)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 2000 ft | 4.1 | 217.3 | 213.2 | ok |

## Gesamtergebnis: 6 Richtwerte erfüllt, 1 Abweichungen

- **Start**: Prüfmaß: Steigrate, Streuung vom Mittelwert = 4.42 % (Richtwert ≤ 3 %)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 213.24 | s |  |  |
| Rollbeginn nach Klick | 12.65 | s |  |  |
| IAS beim Abheben | 65.22 | kt |  |  |
| Rollzeit bis Abheben | 15.92 | s |  |  |
| Rollstrecke bis Abheben | 396.17 | m |  |  |
| Nicklage beim Abheben | -5.29 | ° |  |  |
| Max. Abweichung von der Mittellinie | 2.81 | m |  |  |
| Max. Kursabweichung beim Rollen | 0.52 | ° |  |  |
| Zeit Abheben bis 200 ft AGL | 16.25 | s |  |  |
| Größtes Absacken im Steigflug | 46.5 | ft |  |  |
| Min. VS im Steigflug | -531.4 | ft/min |  |  |
| Max. VS im Steigflug | 1143.01 | ft/min |  |  |
| Max. Nicklage | 0.06 | ° |  |  |
| Min. Nicklage | -11.5 | ° |  |  |
| Min. IAS in der Luft | 73.65 | kt |  |  |
| Max. IAS in der Luft | 87.87 | kt |  |  |
| Max. Querneigung | 1.29 | ° | ≤ 35° | OK |
| Überschwingen über 2000 ft | 2.04 | ft |  |  |
| Zeit bis 2000 ft (±50 ft) | 162.67 | s |  |  |
| 2000 ft stabil erreicht | 1 |  | ja | OK |
| Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) | 6.96 | ft | ≤ 25 ft | OK |
| Prüfmaß: Steigrate, Streuung vom Mittelwert | 4.42 | % | ≤ 3 % | ABWEICHUNG |
| Prüfmaß: Nicklage, Streuung | 0.17 | ° | ≤ 0,5° | OK |
| Prüfmaß: IAS, Spitze-Spitze | 2.13 | kt | ≤ 5 kt | OK |
| Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) | 0.52 | ° | ≤ 1,5° | OK |
| Prüfmaß: Fahrwerk (Festfahrwerk oder keine Fahrwerksdaten, nicht bewertet) | 0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
