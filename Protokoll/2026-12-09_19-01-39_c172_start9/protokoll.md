# Flugtest-Protokoll 2026-12-09_19-01-39

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Start
- Commit: `abdba68` (geänderte Dateien: 500)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 2000 ft | 4.1 | 211.9 | 207.8 | ok |

## Gesamtergebnis: 8 Richtwerte erfüllt, 0 Abweichungen


**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 207.8 | s |  |  |
| Rollbeginn nach Klick | 12.71 | s |  |  |
| IAS beim Abheben | 66.86 | kt |  |  |
| Rollzeit bis Abheben | 16.44 | s |  |  |
| Rollstrecke bis Abheben | 415.63 | m |  |  |
| Nicklage beim Abheben | -5.01 | ° |  |  |
| Max. Abweichung von der Mittellinie | 2.24 | m |  |  |
| Max. Kursabweichung beim Rollen | 0.39 | ° |  |  |
| Zeit Abheben bis 200 ft AGL | 17.29 | s |  |  |
| Größtes Absacken im Steigflug | 28.28 | ft |  |  |
| Min. VS im Steigflug | -371.77 | ft/min |  |  |
| Max. VS im Steigflug | 1073.23 | ft/min |  |  |
| Max. Nicklage | -0.96 | ° |  |  |
| Min. Nicklage | -10.47 | ° |  |  |
| Min. IAS in der Luft | 76.27 | kt |  |  |
| Max. IAS in der Luft | 111.15 | kt |  |  |
| Max. Querneigung | 1.78 | ° | ≤ 35° | OK |
| Überschwingen über 2000 ft | 47.94 | ft |  |  |
| Zeit bis 2000 ft (±50 ft) | 161.55 | s |  |  |
| 2000 ft stabil erreicht | 1 |  | ja | OK |
| Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) | 10.44 | ft | ≤ 25 ft | OK |
| Prüfmaß: Steigrate, Streuung vom Mittelwert | 4.03 | % | ≤ 5 % | OK |
| Prüfmaß: Nicklage, Streuung | 0.12 | ° | ≤ 0,5° | OK |
| Prüfmaß: IAS, Spitze-Spitze | 1.08 | kt | ≤ 5 kt | OK |
| Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) | 0.45 | ° | ≤ 1,5° | OK |
| Prüfmaß: Fahrwerk (Festfahrwerk oder keine Fahrwerksdaten, nicht bewertet) | 0 |  |  |  |
| Prüfmaß: Startklappen, Einfahrbefehl nach bestätigter positiver Steigrate | 5.71 | s | 5 s ≤ t ≤ 8 s | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
