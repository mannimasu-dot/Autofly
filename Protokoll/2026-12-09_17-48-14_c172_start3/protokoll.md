# Flugtest-Protokoll 2026-12-09_17-48-14

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Start
- Commit: `abdba68` (geänderte Dateien: 493)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 2000 ft | 4.2 | 215.9 | 211.8 | ok |

## Gesamtergebnis: 6 Richtwerte erfüllt, 1 Abweichungen

- **Start**: Prüfmaß: Steigrate, Streuung vom Mittelwert = 7.54 % (Richtwert ≤ 3 %)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 211.77 | s |  |  |
| Rollbeginn nach Klick | 12.69 | s |  |  |
| IAS beim Abheben | 65.17 | kt |  |  |
| Rollzeit bis Abheben | 15.93 | s |  |  |
| Rollstrecke bis Abheben | 395.67 | m |  |  |
| Nicklage beim Abheben | -5.29 | ° |  |  |
| Max. Abweichung von der Mittellinie | 2.73 | m |  |  |
| Max. Kursabweichung beim Rollen | 0.49 | ° |  |  |
| Zeit Abheben bis 200 ft AGL | 14.99 | s |  |  |
| Größtes Absacken im Steigflug | 42.66 | ft |  |  |
| Min. VS im Steigflug | -488.38 | ft/min |  |  |
| Max. VS im Steigflug | 1138.27 | ft/min |  |  |
| Max. Nicklage | -0.14 | ° |  |  |
| Min. Nicklage | -12.38 | ° |  |  |
| Min. IAS in der Luft | 71.27 | kt |  |  |
| Max. IAS in der Luft | 87.94 | kt |  |  |
| Max. Querneigung | 2.0 | ° | ≤ 35° | OK |
| Überschwingen über 2000 ft | 2.1 | ft |  |  |
| Zeit bis 2000 ft (±50 ft) | 163.4 | s |  |  |
| 2000 ft stabil erreicht | 1 |  | ja | OK |
| Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) | 19.81 | ft | ≤ 25 ft | OK |
| Prüfmaß: Steigrate, Streuung vom Mittelwert | 7.54 | % | ≤ 3 % | ABWEICHUNG |
| Prüfmaß: Nicklage, Streuung | 0.25 | ° | ≤ 0,5° | OK |
| Prüfmaß: IAS, Spitze-Spitze | 2.53 | kt | ≤ 5 kt | OK |
| Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) | 0.52 | ° | ≤ 1,5° | OK |
| Prüfmaß: Fahrwerk (Festfahrwerk oder keine Fahrwerksdaten, nicht bewertet) | 0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
