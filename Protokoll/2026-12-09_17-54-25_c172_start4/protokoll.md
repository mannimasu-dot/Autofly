# Flugtest-Protokoll 2026-12-09_17-54-25

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Start
- Commit: `abdba68` (geänderte Dateien: 494)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 2000 ft | 4.1 | 216.9 | 212.8 | ok |

## Gesamtergebnis: 6 Richtwerte erfüllt, 1 Abweichungen

- **Start**: Prüfmaß: Steigrate, Streuung vom Mittelwert = 5.88 % (Richtwert ≤ 3 %)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 212.81 | s |  |  |
| Rollbeginn nach Klick | 12.69 | s |  |  |
| IAS beim Abheben | 65.11 | kt |  |  |
| Rollzeit bis Abheben | 15.9 | s |  |  |
| Rollstrecke bis Abheben | 394.83 | m |  |  |
| Nicklage beim Abheben | -5.3 | ° |  |  |
| Max. Abweichung von der Mittellinie | 3.39 | m |  |  |
| Max. Kursabweichung beim Rollen | 0.59 | ° |  |  |
| Zeit Abheben bis 200 ft AGL | 14.94 | s |  |  |
| Größtes Absacken im Steigflug | 45.55 | ft |  |  |
| Min. VS im Steigflug | -510.05 | ft/min |  |  |
| Max. VS im Steigflug | 1158.33 | ft/min |  |  |
| Max. Nicklage | -0.0 | ° |  |  |
| Min. Nicklage | -12.47 | ° |  |  |
| Min. IAS in der Luft | 72.2 | kt |  |  |
| Max. IAS in der Luft | 88.23 | kt |  |  |
| Max. Querneigung | 1.75 | ° | ≤ 35° | OK |
| Überschwingen über 2000 ft | 1.87 | ft |  |  |
| Zeit bis 2000 ft (±50 ft) | 162.52 | s |  |  |
| 2000 ft stabil erreicht | 1 |  | ja | OK |
| Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) | 14.7 | ft | ≤ 25 ft | OK |
| Prüfmaß: Steigrate, Streuung vom Mittelwert | 5.88 | % | ≤ 3 % | ABWEICHUNG |
| Prüfmaß: Nicklage, Streuung | 0.18 | ° | ≤ 0,5° | OK |
| Prüfmaß: IAS, Spitze-Spitze | 2.13 | kt | ≤ 5 kt | OK |
| Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) | 0.62 | ° | ≤ 1,5° | OK |
| Prüfmaß: Fahrwerk (Festfahrwerk oder keine Fahrwerksdaten, nicht bewertet) | 0 |  |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
