# Flugtest-Protokoll 2026-12-09_18-16-27

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Start
- Commit: `abdba68` (geänderte Dateien: 497)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 2000 ft | 4.1 | 211.2 | 207.1 | ok |

## Gesamtergebnis: 6 Richtwerte erfüllt, 2 Abweichungen

- **Start**: Prüfmaß: Steigrate, Streuung vom Mittelwert = 4.04 % (Richtwert ≤ 3 %)
- **Start**: Prüfmaß: Startklappen, Einfahrbefehl nach bestätigter positiver Steigrate = 4.66 s (Richtwert 5 s ≤ t ≤ 8 s)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 207.05 | s |  |  |
| Rollbeginn nach Klick | 12.73 | s |  |  |
| IAS beim Abheben | 66.98 | kt |  |  |
| Rollzeit bis Abheben | 16.48 | s |  |  |
| Rollstrecke bis Abheben | 417.34 | m |  |  |
| Nicklage beim Abheben | -4.99 | ° |  |  |
| Max. Abweichung von der Mittellinie | 2.68 | m |  |  |
| Max. Kursabweichung beim Rollen | 0.44 | ° |  |  |
| Zeit Abheben bis 200 ft AGL | 17.13 | s |  |  |
| Größtes Absacken im Steigflug | 26.94 | ft |  |  |
| Min. VS im Steigflug | -364.03 | ft/min |  |  |
| Max. VS im Steigflug | 1094.7 | ft/min |  |  |
| Max. Nicklage | -1.07 | ° |  |  |
| Min. Nicklage | -10.43 | ° |  |  |
| Min. IAS in der Luft | 77.29 | kt |  |  |
| Max. IAS in der Luft | 111.83 | kt |  |  |
| Max. Querneigung | 1.82 | ° | ≤ 35° | OK |
| Überschwingen über 2000 ft | 49.28 | ft |  |  |
| Zeit bis 2000 ft (±50 ft) | 160.92 | s |  |  |
| 2000 ft stabil erreicht | 1 |  | ja | OK |
| Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) | 11.68 | ft | ≤ 25 ft | OK |
| Prüfmaß: Steigrate, Streuung vom Mittelwert | 4.04 | % | ≤ 3 % | ABWEICHUNG |
| Prüfmaß: Nicklage, Streuung | 0.11 | ° | ≤ 0,5° | OK |
| Prüfmaß: IAS, Spitze-Spitze | 1.25 | kt | ≤ 5 kt | OK |
| Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) | 0.47 | ° | ≤ 1,5° | OK |
| Prüfmaß: Fahrwerk (Festfahrwerk oder keine Fahrwerksdaten, nicht bewertet) | 0 |  |  |  |
| Prüfmaß: Startklappen, Einfahrbefehl nach bestätigter positiver Steigrate | 4.66 | s | 5 s ≤ t ≤ 8 s | ABWEICHUNG |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
