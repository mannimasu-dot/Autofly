# Flugtest-Protokoll 2026-12-07_08-55-18

- Flugzeug: **Aero Ae45 - Prototype**
- Status: **unvollstaendig: siehe Phasen**
- Start ab: Start
- Commit: `abdba68` (geänderte Dateien: 231)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": true, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": true, "OhneFuenfeck": true, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 2000 ft | 4.2 | 210.9 | 206.7 | ok |
| 2 | Manoever 1 | 211.1 | 464.4 | 253.3 | ok |
| 3 | Manoever 2 | 464.4 | 688.0 | 223.6 | ok |
| 4 | Manoever 3 | 688.0 | 905.9 | 217.9 | ok |
| 5 | Landevorbereitung AP/ATT/LVL | 905.9 | 1059.1 | 153.2 | ok |
| 6 | Landung | 1059.1 | 1976.5 | 917.3 | zeitueberschreitung: nicht aufgesetzt |

## Gesamtergebnis: 21 Richtwerte erfüllt, 5 Abweichungen

- **Manöver 1**: Höhen-Überschwingen = 113.61 ft (Richtwert ≤ 51 ft)
- **Manöver 2**: Haltephase: max. Höhenabweichung = 36.66 ft (Richtwert ≤ 30 ft)
- **Manöver 3**: Höhen-Überschwingen = 95.12 ft (Richtwert ≤ 48 ft)
- **Manöver 3**: Haltephase: max. Höhenabweichung = 30.56 ft (Richtwert ≤ 30 ft)
- **Landung**: Aufgesetzt = 0  (Richtwert ja)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 206.67 | s |  |  |
| Rollbeginn nach Klick | 11.97 | s |  |  |
| IAS beim Abheben | 76.59 | kt |  |  |
| Rollzeit bis Abheben | 20.13 | s |  |  |
| Rollstrecke bis Abheben | 503.35 | m |  |  |
| Nicklage beim Abheben | -2.88 | ° |  |  |
| Max. Abweichung von der Mittellinie | 0.73 | m | ≤ 5 m | OK |
| Max. Kursabweichung beim Rollen | 0.58 | ° | ≤ 5° | OK |
| Zeit Abheben bis 200 ft AGL | 15.72 | s |  |  |
| Größtes Absacken im Steigflug | 49.18 | ft | ≤ 50 ft | OK |
| Min. VS im Steigflug | -830.76 | ft/min |  |  |
| Max. VS im Steigflug | 1169.96 | ft/min |  |  |
| Max. Nicklage | 3.72 | ° |  |  |
| Min. Nicklage | -10.94 | ° |  |  |
| Min. IAS in der Luft | 77.72 | kt |  |  |
| Max. IAS in der Luft | 107.14 | kt |  |  |
| Max. Querneigung | 1.37 | ° | ≤ 35° | OK |
| Überschwingen über 2000 ft | 11.26 | ft | ≤ 75 ft | OK |
| Zeit bis 2000 ft (±50 ft) | 185.72 | s |  |  |
| 2000 ft stabil erreicht | 1 |  | ja | OK |

## Manöver 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 1000.0 | ft |  |  |
| Starthöhe | 2011.38 | ft |  |  |
| Zielkurs | 60.0 | ° |  |  |
| Kurs zu Beginn | 268.44 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 69.7 | s |  |  |
| Höhen-Überschwingen | 113.61 | ft | ≤ 51 ft | ABWEICHUNG |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 232.65 | s | erreicht | OK |
| Max. VS (Betrag) | 1023.99 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 223.75 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 3.0 |  |  |  |
| Min. IAS | 88.29 | kt |  |  |
| Max. IAS | 113.39 | kt |  |  |
| Max. Nicklage | 4.33 | ° |  |  |
| Min. Nicklage | -4.97 | ° |  |  |
| Max. Querneigung | 20.3 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 69.61 | s |  |  |
| Kurs-Überschwingen | 0.4 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 19.9 | ft | ≤ 30 ft | OK |
| Haltephase: Höhe Streuung | 9.09 | ft |  |  |
| Haltephase: max. VS (Betrag) | 140.66 | ft/min |  |  |
| Haltephase: VS Streuung | 15.44 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.22 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.51 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.2 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.22 | ° |  |  |

## Manöver 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 3000.0 | ft |  |  |
| Starthöhe | 1011.95 | ft |  |  |
| Zielkurs | 180.0 | ° |  |  |
| Kurs zu Beginn | 60.03 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 134.51 | s |  |  |
| Höhen-Überschwingen | 35.69 | ft | ≤ 99 ft | OK |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 202.89 | s | erreicht | OK |
| Max. VS (Betrag) | 1142.38 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 314.31 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 4.0 |  |  |  |
| Min. IAS | 89.45 | kt |  |  |
| Max. IAS | 104.48 | kt |  |  |
| Max. Nicklage | -0.04 | ° |  |  |
| Min. Nicklage | -8.46 | ° |  |  |
| Max. Querneigung | 19.07 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 55.23 | s |  |  |
| Kurs-Überschwingen | 1.48 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 36.66 | ft | ≤ 30 ft | ABWEICHUNG |
| Haltephase: Höhe Streuung | 3.25 | ft |  |  |
| Haltephase: max. VS (Betrag) | 175.64 | ft/min |  |  |
| Haltephase: VS Streuung | 102.44 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 1.09 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 1.2 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.32 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.73 | ° |  |  |

## Manöver 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Zielhöhe | 2000.0 | ft |  |  |
| Starthöhe | 2966.32 | ft |  |  |
| Zielkurs | 270.0 | ° |  |  |
| Kurs zu Beginn | 180.44 | ° |  |  |
| Zeit bis 90 % der Höhenänderung | 67.83 | s |  |  |
| Höhen-Überschwingen | 95.12 | ft | ≤ 48 ft | ABWEICHUNG |
| Einschwingzeit (Höhe ±30 ft, VS ±100, Kurs ±3°) | 197.26 | s | erreicht | OK |
| Max. VS (Betrag) | 1010.73 | ft/min |  |  |
| VS-Streuung nach 90 % der Höhenänderung | 238.77 | ft/min |  |  |
| VS-Vorzeichenwechsel nach 90 % (±100 ft/min) | 3.0 |  |  |  |
| Min. IAS | 87.42 | kt |  |  |
| Max. IAS | 107.34 | kt |  |  |
| Max. Nicklage | 4.27 | ° |  |  |
| Min. Nicklage | -4.67 | ° |  |  |
| Max. Querneigung | 18.94 | ° | ≤ 35° | OK |
| Zeit bis Kurs ±3° | 47.85 | s |  |  |
| Kurs-Überschwingen | 1.13 | ° | ≤ 10° | OK |
| Haltephase: max. Höhenabweichung | 30.56 | ft | ≤ 30 ft | ABWEICHUNG |
| Haltephase: Höhe Streuung | 5.89 | ft |  |  |
| Haltephase: max. VS (Betrag) | 219.06 | ft/min |  |  |
| Haltephase: VS Streuung | 88.97 | ft/min |  |  |
| Haltephase: max. Kursabweichung | 0.57 | ° | ≤ 3° | OK |
| Haltephase: IAS Streuung | 0.47 | kt |  |  |
| Haltephase: Trimmwinkel-Streuung | 0.21 | ° |  |  |
| Haltephase: Nickwinkel-Streuung | 0.73 | ° |  |  |

## Landevorbereitung AP/ATT/LVL

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Beobachtungsdauer | 153.2 | s |  |  |

## Landung

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 917.34 | s |  |  |
| Flugplatz | EDDV |  |  |  |
| Längste Landebahn | 3198.0 | m | ≥ 1000 m | OK |
| Länge der tatsächlich gewählten Bahn | 3198.2 | m |  |  |
| Aufgesetzt | 0 |  | ja | ABWEICHUNG |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
