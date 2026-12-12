# Flugtest-Protokoll 2026-12-09_18-22-36

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Start
- Commit: `abdba68` (geänderte Dateien: 498)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 2000 ft | 4.1 | 211.3 | 207.2 | ok |

## Gesamtergebnis: 7 Richtwerte erfüllt, 1 Abweichungen

- **Start**: Prüfmaß: Steigrate, Streuung vom Mittelwert = 4.35 % (Richtwert ≤ 3 %)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 207.18 | s |  |  |
| Rollbeginn nach Klick | 12.68 | s |  |  |
| IAS beim Abheben | 67.01 | kt |  |  |
| Rollzeit bis Abheben | 16.49 | s |  |  |
| Rollstrecke bis Abheben | 417.6 | m |  |  |
| Nicklage beim Abheben | -5.06 | ° |  |  |
| Max. Abweichung von der Mittellinie | 2.79 | m |  |  |
| Max. Kursabweichung beim Rollen | 0.47 | ° |  |  |
| Zeit Abheben bis 200 ft AGL | 17.26 | s |  |  |
| Größtes Absacken im Steigflug | 27.41 | ft |  |  |
| Min. VS im Steigflug | -368.75 | ft/min |  |  |
| Max. VS im Steigflug | 1096.45 | ft/min |  |  |
| Max. Nicklage | -1.03 | ° |  |  |
| Min. Nicklage | -10.44 | ° |  |  |
| Min. IAS in der Luft | 76.3 | kt |  |  |
| Max. IAS in der Luft | 111.04 | kt |  |  |
| Max. Querneigung | 1.77 | ° | ≤ 35° | OK |
| Überschwingen über 2000 ft | 48.8 | ft |  |  |
| Zeit bis 2000 ft (±50 ft) | 160.9 | s |  |  |
| 2000 ft stabil erreicht | 1 |  | ja | OK |
| Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) | 11.89 | ft | ≤ 25 ft | OK |
| Prüfmaß: Steigrate, Streuung vom Mittelwert | 4.35 | % | ≤ 3 % | ABWEICHUNG |
| Prüfmaß: Nicklage, Streuung | 0.12 | ° | ≤ 0,5° | OK |
| Prüfmaß: IAS, Spitze-Spitze | 1.25 | kt | ≤ 5 kt | OK |
| Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) | 0.49 | ° | ≤ 1,5° | OK |
| Prüfmaß: Fahrwerk (Festfahrwerk oder keine Fahrwerksdaten, nicht bewertet) | 0 |  |  |  |
| Prüfmaß: Startklappen, Einfahrbefehl nach bestätigter positiver Steigrate | 5.63 | s | 5 s ≤ t ≤ 8 s | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
