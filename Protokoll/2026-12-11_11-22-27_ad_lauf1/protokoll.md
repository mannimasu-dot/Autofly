# Flugtest-Protokoll 2026-12-11_11-22-27

- Flugzeug: **C172SP G1000 Passengers**
- Status: **abgebrochen: Kurs fuer Gelaendeflug nicht gesetzt**
- Start ab: Start
- Commit: `abdba68` (geänderte Dateien: 527)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 4000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 4000, "RouteTimeoutSeconds": 600, "ManoeuvreHoldSeconds": 20, "IasStart": 110}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 2000 ft | 4.1 | 215.6 | 211.4 | ok |
| 2 | AP Segment 1 | 350.7 | 481.4 | 130.7 | ok |
| 3 | AP Segment 2 | 481.4 | 845.0 | 363.6 | zeitueberschreitung |
| 4 | AP Segment 3 | 845.0 | 985.4 | 140.3 | ok |
| 5 | AP Engkurve 360 Grad | 985.4 | 1141.6 | 156.2 | ok |
| 6 | AP IAS-Sprung -10 kt | 1141.6 | 1203.5 | 61.9 | ok |
| 7 | AP IAS-Sprung 10 kt | 1203.6 | 1276.2 | 72.7 | ok |
| 8 | AP Zielwechsel im Manoever | 1276.3 | 1701.3 | 425.1 | ok |
| 9 | Wegpunktfolge | 1883.7 | 2198.2 | 314.5 | ok |

## Gesamtergebnis: 130 Richtwerte erfüllt, 8 Abweichungen

- **Start**: Prüfmaß: Steigrate, Streuung vom Mittelwert = 5.71 % (Richtwert ≤ 5 %)
- **AP Segment 1**: Lastvielfaches (Min … Max) = 0.84 … 1.26 g (Richtwert 0.8 … 1.25)
- **AP Segment 1**: Vz (Maximum, Betrag) = 1303.11 ft/min (Richtwert ≤ 1300)
- **AP Segment 2**: Zielwerte stabil erreicht = 0  (Richtwert ja)
- **AP Engkurve 360 Grad**: Haltephase: Höhe (max. Abweichung) = 20.88 ft (Richtwert ≤ 20 ft)
- **AP IAS-Sprung 10 kt**: Schub: Richtungswechsel > 5 Punkte nach dem Abfangen = 3.0  (Richtwert ≤ 2)
- **AP Zielwechsel im Manoever**: Vz: Vorzeichenwechsel im Manöver = 1.0  (Richtwert 0)
- **AP Zielwechsel im Manoever**: Schub: Richtungswechsel > 5 Punkte nach dem Abfangen = 3.0  (Richtwert ≤ 2)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 211.44 | s |  |  |
| Rollbeginn nach Klick | 13.14 | s |  |  |
| IAS beim Abheben | 67.11 | kt |  |  |
| Rollzeit bis Abheben | 18.14 | s |  |  |
| Rollstrecke bis Abheben | 459.74 | m |  |  |
| Nicklage beim Abheben | -5.18 | ° |  |  |
| Max. Abweichung von der Mittellinie | 1.67 | m |  |  |
| Max. Kursabweichung beim Rollen | 0.28 | ° |  |  |
| Zeit Abheben bis 200 ft AGL | 20.0 | s |  |  |
| Größtes Absacken im Steigflug | 13.41 | ft |  |  |
| Min. VS im Steigflug | -193.68 | ft/min |  |  |
| Max. VS im Steigflug | 1082.93 | ft/min |  |  |
| Max. Nicklage | -2.83 | ° |  |  |
| Min. Nicklage | -10.55 | ° |  |  |
| Min. IAS in der Luft | 75.95 | kt |  |  |
| Max. IAS in der Luft | 87.3 | kt |  |  |
| Max. Querneigung | 1.73 | ° | ≤ 35° | OK |
| Überschwingen über 2000 ft | 4.88 | ft |  |  |
| Zeit bis 2000 ft (±50 ft) | 178.91 | s |  |  |
| 2000 ft stabil erreicht | 1 |  | ja | OK |
| Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) | 8.01 | ft | ≤ 25 ft | OK |
| Prüfmaß: Steigrate, Streuung vom Mittelwert | 5.71 | % | ≤ 5 % | ABWEICHUNG |
| Prüfmaß: Nicklage, Streuung | 0.17 | ° | ≤ 0,5° | OK |
| Prüfmaß: IAS, Spitze-Spitze | 1.42 | kt | ≤ 5 kt | OK |
| Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) | 0.41 | ° | ≤ 1,5° | OK |
| Prüfmaß: Fahrwerk (Festfahrwerk oder keine Fahrwerksdaten, nicht bewertet) | 0 |  |  |  |
| Prüfmaß: Startklappen, Einfahrbefehl nach bestätigter positiver Steigrate | 5.43 | s | 5 s ≤ t ≤ 8 s | OK |

## AP Segment 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 1000 ft, +60° (Kurs 134°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 78.84 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.77 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 4.97 | ft | ≤ 10 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 90.55 | s | ≤ 210 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -798.77 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 7.92 | % | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Steigrate: Streuung um den linearen Trend (nur Information) | 7.5 | % |  |  |
| Kurs-Überschwingen | 0.38 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 15.81 | s | ≤ 32 s (ωmax 5.2°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 2.1 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 12.2 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.38 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.71 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.46 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 153.2 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 5.68 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 27.92 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.14 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -4.87 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.84 … 1.26 | g | 0.8 … 1.25 | ABWEICHUNG |
| Vz (Maximum, Betrag) | 1303.11 | ft/min | ≤ 1300 | ABWEICHUNG |
| IAS (Minimum) | 107.9 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 111.75 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2463.34 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.69 | ° | ≤ 8° | OK |

## AP Segment 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 3000 ft, +120° (Kurs 254°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 59.86 | ft/min |  |  |
| Zielwerte stabil erreicht | 0 |  | ja | ABWEICHUNG |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.75 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 2.84 | ft | ≤ 20 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 320.34 | s | ≤ 360 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | 396.59 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 20.46 | % | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Steigrate: Streuung um den linearen Trend (nur Information) | 20.46 | % |  |  |
| Kurs-Überschwingen | 0.15 | ° | ≤ 1.2° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 27.01 | s | ≤ 43 s (ωmax 5.2°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 0.96 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 8.43 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.15 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 2.23 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.32 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 168.34 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 5.8 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.53 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 4.37 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 0.6 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.95 … 1.15 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 662.03 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 107.38 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 111.16 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2646.8 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.29 | ° | ≤ 8° | OK |

## AP Segment 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 2000 ft, +90° (Kurs 344°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 113.84 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.76 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 0.0 | ft | ≤ 10 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 95.79 | s | ≤ 210 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -727.61 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 22.67 | % | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Steigrate: Streuung um den linearen Trend (nur Information) | 20.46 | % |  |  |
| Kurs-Überschwingen | 0.43 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 21.4 | s | ≤ 38 s (ωmax 5.1°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 2.66 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 7.45 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.18 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.12 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.38 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 111.47 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 4.44 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 27.95 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 1.91 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -4.24 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.85 … 1.23 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 1213.56 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 107.16 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 111.44 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2477.38 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.69 | ° | ≤ 8° | OK |

## AP Engkurve 360 Grad

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Gedrehter Winkel | 352.46 | ° | ≈ 360° | OK |
| Drehrate (10 % bis 90 % der Drehung) | 4.99 | °/s | ≥ 4.55 °/s (90 % von 5.05) | OK |
| Querneigung (Mittel zwischen 10 % und 90 %) | 28.09 | ° |  |  |
| Höhe in der Kurve (max. Abweichung) | 16.88 | ft | ≤ 20 ft | OK |
| IAS in der Kurve (max. Abweichung) | 3.05 | kt | ≤ 5 kt | OK |
| Schub: Spanne in der Kurve (1 s geglättet) | 12.24 | Punkte |  |  |
| Nach dem Kreis stabil auf Ausgangshöhe und -kurs | 1 |  | ja | OK |
| Haltephase: Höhe (max. Abweichung) | 20.88 | ft | ≤ 20 ft | ABWEICHUNG |
| Querneigung (Maximum) | 28.35 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 3.05 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -0.5 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.91 … 1.20 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 376.67 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 107.57 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 113.05 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2530.02 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.31 | ° | ≤ 8° | OK |

## AP IAS-Sprung -10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.26 | s | ≤ 2 s | OK |
| IAS-Änderung -10 kt bis ±3 kt | 10.37 | s | ≤ 30 s | OK |
| Höhe bei IAS-Änderung (max. Abweichung) | 12.53 | ft | ≤ 30 ft | OK |
| Haltephase: IAS (max. Abweichung) | 0.78 | kt | ≤ 3 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 7.5 | ft | ≤ 20 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 5.26 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 1.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.77 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 3.6 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -0.15 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.89 … 1.10 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 364.76 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 99.22 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 109.11 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2427.59 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.62 | ° | ≤ 8° | OK |

## AP IAS-Sprung 10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.27 | s | ≤ 2 s | OK |
| IAS-Änderung +10 kt bis ±3 kt | 8.73 | s | ≤ 30 s | OK |
| Höhe bei IAS-Änderung (max. Abweichung) | 13.96 | ft | ≤ 30 ft | OK |
| Haltephase: IAS (max. Abweichung) | 1.4 | kt | ≤ 3 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 8.89 | ft | ≤ 20 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 9.25 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 3.0 |  | ≤ 2 | ABWEICHUNG |
| Querneigung (Maximum) | 0.6 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.62 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -0.66 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.92 … 1.06 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 309.8 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 100.49 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 111.4 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2621.37 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.63 | ° | ≤ 8° | OK |

## AP Zielwechsel im Manoever

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziele erreicht und stabil | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.74 | s | ≤ 2 s | OK |
| Vz: Vorzeichenwechsel im Manöver | 1.0 |  | 0 | ABWEICHUNG |
| Höhen-Überschwingen | 5.07 | ft | ≤ 20 ft | OK |
| Kurs-Überschwingen | 0.31 | ° | ≤ 1.5° | OK |
| IAS in der Kurve (max. Abweichung) | 2.38 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 1.72 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.12 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.51 | kt | ≤ 3 kt | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 0.66 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 3.0 |  | ≤ 2 | ABWEICHUNG |
| Querneigung (Maximum) | 28.55 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 4.6 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 0.36 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.94 … 1.16 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 685.66 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 107.62 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 110.77 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2647.38 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.48 | ° | ≤ 8° | OK |

## Wegpunktfolge

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 314.53 | s |  |  |
| Wegpunkte passiert | 5 | von 5 |  |  |
| WP1: kleinster Abstand | 345.47 | m |  |  |
| WP1: Höhenfehler beim Passieren (Soll 2319.685039370079 ft) | -4.27 | ft |  |  |
| WP2: kleinster Abstand | 490.05 | m |  |  |
| WP2: Höhenfehler beim Passieren (Soll 2019.6850393700788 ft) | 14.43 | ft |  |  |
| WP3: kleinster Abstand | 528.68 | m |  |  |
| WP3: Höhenfehler beim Passieren (Soll 2336.0892388451443 ft) | -22.23 | ft |  |  |
| WP4: kleinster Abstand | 296.75 | m |  |  |
| WP4: Höhenfehler beim Passieren (Soll 2695.9317585301837 ft) | -60.13 | ft |  |  |
| WP5: kleinster Abstand | 8.32 | m |  |  |
| WP5: Höhenfehler beim Passieren (Soll 3045.9317585301837 ft) | -88.08 | ft |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
