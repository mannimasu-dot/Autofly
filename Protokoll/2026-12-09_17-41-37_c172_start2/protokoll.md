# Flugtest-Protokoll 2026-12-09_17-41-37

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Start
- Commit: `abdba68` (geänderte Dateien: 492)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 2000 ft | 4.1 | 195.3 | 191.2 | ok |

## Gesamtergebnis: 6 Richtwerte erfüllt, 1 Abweichungen

- **Start**: Prüfmaß: Steigrate, Streuung vom Mittelwert = 7.32 % (Richtwert ≤ 3 %)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 191.2 | s |  |  |
| Rollbeginn nach Klick | 12.68 | s |  |  |
| IAS beim Abheben | 66.13 | kt |  |  |
| Rollzeit bis Abheben | 16.23 | s |  |  |
| Rollstrecke bis Abheben | 407.56 | m |  |  |
| Nicklage beim Abheben | -5.1 | ° |  |  |
| Max. Abweichung von der Mittellinie | 2.17 | m |  |  |
| Max. Kursabweichung beim Rollen | 0.38 | ° |  |  |
| Zeit Abheben bis 200 ft AGL | 15.11 | s |  |  |
| Größtes Absacken im Steigflug | 4.88 | ft |  |  |
| Min. VS im Steigflug | -89.41 | ft/min |  |  |
| Max. VS im Steigflug | 1154.84 | ft/min |  |  |
| Max. Nicklage | -0.63 | ° |  |  |
| Min. Nicklage | -12.1 | ° |  |  |
| Min. IAS in der Luft | 71.86 | kt |  |  |
| Max. IAS in der Luft | 115.31 | kt |  |  |
| Max. Querneigung | 2.0 | ° | ≤ 35° | OK |
| Überschwingen über 2000 ft | 60.3 | ft |  |  |
| Zeit bis 2000 ft (±50 ft) | 157.94 | s |  |  |
| 2000 ft stabil erreicht | 1 |  | ja | OK |
| Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) | 17.7 | ft | ≤ 25 ft | OK |
| Prüfmaß: Steigrate, Streuung vom Mittelwert | 7.32 | % | ≤ 3 % | ABWEICHUNG |
| Prüfmaß: Nicklage, Streuung | 0.27 | ° | ≤ 0,5° | OK |
| Prüfmaß: IAS, Spitze-Spitze | 1.35 | kt | ≤ 5 kt | OK |
| Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) | 0.54 | ° | ≤ 1,5° | OK |
| Prüfmaß: Fahrwerk (Festfahrwerk oder keine Fahrwerksdaten, nicht bewertet) | 0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
