# Flugtest-Protokoll 2026-12-10_12-17-20

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Start
- Commit: `abdba68` (geänderte Dateien: 512)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20, "IasStart": 83}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 2000 ft | 4.0 | 209.3 | 205.3 | ok |
| 2 | AP Segment 1 | 253.3 | 405.9 | 152.6 | ok |
| 3 | AP Segment 2 | 405.9 | 638.6 | 232.7 | ok |
| 4 | AP Segment 3 | 638.6 | 786.4 | 147.8 | ok |
| 5 | AP Engkurve 360 Grad | 786.4 | 899.9 | 113.5 | ok |
| 6 | AP IAS-Sprung -10 kt | 899.9 | 1016.3 | 116.4 | ok |
| 7 | AP IAS-Sprung 10 kt | 1016.3 | 1115.6 | 99.3 | ok |
| 8 | AP Zielwechsel im Manoever | 1115.6 | 1312.4 | 196.8 | ok |

## Gesamtergebnis: 114 Richtwerte erfüllt, 26 Abweichungen

- **Start**: Prüfmaß: Steigrate, Streuung vom Mittelwert = 6.81 % (Richtwert ≤ 5 %)
- **AP Segment 1**: Steigrate konstant (Streuung, mittlere 50 %) = 8.25 % (Richtwert ≤ 5 %)
- **AP Segment 1**: IAS in der Kurve (max. Abweichung) = 9.95 kt (Richtwert ≤ 5 kt)
- **AP Segment 1**: Schub: Spanne in der Haltephase (1 s geglättet) = 5.19 Punkte (Richtwert ≤ 5)
- **AP Segment 2**: Steigrate konstant (Streuung, mittlere 50 %) = 8.74 % (Richtwert ≤ 5 %)
- **AP Segment 2**: IAS in der Kurve (max. Abweichung) = 9.86 kt (Richtwert ≤ 5 kt)
- **AP Segment 2**: Haltephase: IAS (max. Abweichung) = 3.65 kt (Richtwert ≤ 3 kt)
- **AP Segment 2**: Schub: Spanne in der Haltephase (1 s geglättet) = 9.95 Punkte (Richtwert ≤ 5)
- **AP Segment 2**: Vz (Maximum, Betrag) = 1183.08 ft/min (Richtwert ≤ 1000)
- **AP Segment 3**: Höhen-Überschwingen = 12.45 ft (Richtwert ≤ 10 ft)
- **AP Segment 3**: IAS in der Kurve (max. Abweichung) = 8.22 kt (Richtwert ≤ 5 kt)
- **AP Segment 3**: Schub: Spanne in der Haltephase (1 s geglättet) = 5.42 Punkte (Richtwert ≤ 5)
- **AP Segment 3**: Vz (Maximum, Betrag) = 1026.95 ft/min (Richtwert ≤ 1000)
- **AP Engkurve 360 Grad**: IAS in der Kurve (max. Abweichung) = 5.61 kt (Richtwert ≤ 5 kt)
- **AP IAS-Sprung -10 kt**: IAS-Änderung -10 kt bis ±3 kt = 115.7 s (Richtwert ≤ 30 s)
- **AP IAS-Sprung -10 kt**: Höhe bei IAS-Änderung (max. Abweichung) = 36.78 ft (Richtwert ≤ 30 ft)
- **AP IAS-Sprung -10 kt**: Haltephase: IAS (max. Abweichung) = 3.28 kt (Richtwert ≤ 3 kt)
- **AP IAS-Sprung -10 kt**: Haltephase: Höhe (max. Abweichung) = 34.36 ft (Richtwert ≤ 20 ft)
- **AP IAS-Sprung -10 kt**: Schub: Spanne in der Haltephase (1 s geglättet) = 10.65 Punkte (Richtwert ≤ 5)
- **AP IAS-Sprung 10 kt**: IAS-Änderung +10 kt bis ±3 kt = 75.95 s (Richtwert ≤ 30 s)
- **AP IAS-Sprung 10 kt**: Höhe bei IAS-Änderung (max. Abweichung) = 46.45 ft (Richtwert ≤ 30 ft)
- **AP IAS-Sprung 10 kt**: Haltephase: IAS (max. Abweichung) = 3.01 kt (Richtwert ≤ 3 kt)
- **AP IAS-Sprung 10 kt**: Haltephase: Höhe (max. Abweichung) = 45.18 ft (Richtwert ≤ 20 ft)
- **AP IAS-Sprung 10 kt**: Schub: Spanne in der Haltephase (1 s geglättet) = 7.04 Punkte (Richtwert ≤ 5)
- **AP Zielwechsel im Manoever**: IAS in der Kurve (max. Abweichung) = 7.57 kt (Richtwert ≤ 5 kt)
- **AP Zielwechsel im Manoever**: Vz (Maximum, Betrag) = 1192.61 ft/min (Richtwert ≤ 1000)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 205.26 | s |  |  |
| Rollbeginn nach Klick | 12.17 | s |  |  |
| IAS beim Abheben | 64.92 | kt |  |  |
| Rollzeit bis Abheben | 15.53 | s |  |  |
| Rollstrecke bis Abheben | 369.79 | m |  |  |
| Nicklage beim Abheben | -4.54 | ° |  |  |
| Max. Abweichung von der Mittellinie | 0.54 | m |  |  |
| Max. Kursabweichung beim Rollen | 0.17 | ° |  |  |
| Zeit Abheben bis 200 ft AGL | 18.25 | s |  |  |
| Größtes Absacken im Steigflug | 30.39 | ft |  |  |
| Min. VS im Steigflug | -356.72 | ft/min |  |  |
| Max. VS im Steigflug | 1141.3 | ft/min |  |  |
| Max. Nicklage | -0.51 | ° |  |  |
| Min. Nicklage | -11.16 | ° |  |  |
| Min. IAS in der Luft | 75.44 | kt |  |  |
| Max. IAS in der Luft | 87.83 | kt |  |  |
| Max. Querneigung | 1.28 | ° | ≤ 35° | OK |
| Überschwingen über 2000 ft | 12.84 | ft |  |  |
| Zeit bis 2000 ft (±50 ft) | 157.22 | s |  |  |
| 2000 ft stabil erreicht | 1 |  | ja | OK |
| Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) | 14.81 | ft | ≤ 25 ft | OK |
| Prüfmaß: Steigrate, Streuung vom Mittelwert | 6.81 | % | ≤ 5 % | ABWEICHUNG |
| Prüfmaß: Nicklage, Streuung | 0.21 | ° | ≤ 0,5° | OK |
| Prüfmaß: IAS, Spitze-Spitze | 1.26 | kt | ≤ 5 kt | OK |
| Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) | 0.49 | ° | ≤ 1,5° | OK |
| Prüfmaß: Fahrwerk (Festfahrwerk oder keine Fahrwerksdaten, nicht bewertet) | 0 |  |  |  |
| Prüfmaß: Startklappen, Einfahrbefehl nach bestätigter positiver Steigrate | 5.91 | s | 5 s ≤ t ≤ 8 s | OK |

## AP Segment 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 1000 ft, +60° (Kurs 324°) |  |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.02 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 6.79 | ft | ≤ 10 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 97.39 | s | ≤ 146 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -848.69 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 8.25 | % | ≤ 5 % | ABWEICHUNG |
| Kurs-Überschwingen | 0.51 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 1.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 13.6 | s | ≤ 29 s (ωmax 6.9°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 9.95 | kt | ≤ 5 kt | ABWEICHUNG |
| Haltephase: Höhe (max. Abweichung) | 6.06 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.22 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.65 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.32 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 124.27 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 5.19 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 1.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.5 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 4.39 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -1.94 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.97 … 1.12 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 968.06 | ft/min | ≤ 1000 | OK |
| IAS (Minimum) | 72.1 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 88.55 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2242.19 | 1/min | ≤ 2650 | OK |

## AP Segment 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 3000 ft, +120° (Kurs 84°) |  |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.04 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 13.19 | ft | ≤ 20 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 152.67 | s | ≤ 231 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | 974.94 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 8.74 | % | ≤ 5 % | ABWEICHUNG |
| Kurs-Überschwingen | 0.4 | ° | ≤ 1.2° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 23.01 | s | ≤ 38 s (ωmax 6.9°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 9.86 | kt | ≤ 5 kt | ABWEICHUNG |
| Haltephase: Höhe (max. Abweichung) | 15.16 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.3 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 3.65 | kt | ≤ 3 kt | ABWEICHUNG |
| Haltephase: Querneigung (max.) | 0.43 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 260.8 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 9.95 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 2.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.7 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 9.54 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 0.85 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.91 … 1.22 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 1183.08 | ft/min | ≤ 1000 | ABWEICHUNG |
| IAS (Minimum) | 76.18 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 92.86 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2616.04 | 1/min | ≤ 2650 | OK |

## AP Segment 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 2000 ft, +90° (Kurs 174°) |  |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.05 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 12.45 | ft | ≤ 10 ft | ABWEICHUNG |
| Höhenänderung bis stabil (±Toleranz) | 98.24 | s | ≤ 146 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -997.17 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 2.46 | % | ≤ 5 % | OK |
| Kurs-Überschwingen | 0.32 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 18.93 | s | ≤ 34 s (ωmax 6.6°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 8.22 | kt | ≤ 5 kt | ABWEICHUNG |
| Haltephase: Höhe (max. Abweichung) | 8.37 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.16 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 2.72 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.23 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 135.22 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 5.42 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 1.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.35 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 4.89 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -1.95 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.95 … 1.14 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 1026.95 | ft/min | ≤ 1000 | ABWEICHUNG |
| IAS (Minimum) | 74.54 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 88.28 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2233.42 | 1/min | ≤ 2650 | OK |

## AP Engkurve 360 Grad

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Gedrehter Winkel | 353.6 | ° | ≈ 360° | OK |
| Drehrate (10 % bis 90 % der Drehung) | 6.33 | °/s | ≥ 5.94 °/s (90 % von 6.60) | OK |
| Querneigung (Mittel zwischen 10 % und 90 %) | 28.26 | ° |  |  |
| Höhe in der Kurve (max. Abweichung) | 19.07 | ft | ≤ 20 ft | OK |
| IAS in der Kurve (max. Abweichung) | 5.61 | kt | ≤ 5 kt | ABWEICHUNG |
| Schub: Spanne in der Kurve (1 s geglättet) | 10.0 | Punkte |  |  |
| Nach dem Kreis stabil auf Ausgangshöhe und -kurs | 1 |  | ja | OK |
| Haltephase: Höhe (max. Abweichung) | 10.18 | ft | ≤ 20 ft | OK |
| Querneigung (Maximum) | 28.5 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 5.34 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 0.69 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.92 … 1.18 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 383.97 | ft/min | ≤ 1000 | OK |
| IAS (Minimum) | 78.16 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 88.61 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2144.2 | 1/min | ≤ 2650 | OK |

## AP IAS-Sprung -10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.54 | s | ≤ 2 s | OK |
| IAS-Änderung -10 kt bis ±3 kt | 115.7 | s | ≤ 30 s | ABWEICHUNG |
| Höhe bei IAS-Änderung (max. Abweichung) | 36.78 | ft | ≤ 30 ft | ABWEICHUNG |
| Haltephase: IAS (max. Abweichung) | 3.28 | kt | ≤ 3 kt | ABWEICHUNG |
| Haltephase: Höhe (max. Abweichung) | 34.36 | ft | ≤ 20 ft | ABWEICHUNG |
| Schub: Spanne in der Haltephase (1 s geglättet) | 10.65 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.67 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 6.37 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 1.16 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.96 … 1.05 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 206.75 | ft/min | ≤ 1000 | OK |
| IAS (Minimum) | 69.69 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 83.49 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2111.98 | 1/min | ≤ 2650 | OK |

## AP IAS-Sprung 10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.55 | s | ≤ 2 s | OK |
| IAS-Änderung +10 kt bis ±3 kt | 75.95 | s | ≤ 30 s | ABWEICHUNG |
| Höhe bei IAS-Änderung (max. Abweichung) | 46.45 | ft | ≤ 30 ft | ABWEICHUNG |
| Haltephase: IAS (max. Abweichung) | 3.01 | kt | ≤ 3 kt | ABWEICHUNG |
| Haltephase: Höhe (max. Abweichung) | 45.18 | ft | ≤ 20 ft | ABWEICHUNG |
| Schub: Spanne in der Haltephase (1 s geglättet) | 7.04 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.59 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 7.32 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 1.73 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.92 … 1.05 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 364.92 | ft/min | ≤ 1000 | OK |
| IAS (Minimum) | 69.7 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 86.73 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2341.77 | 1/min | ≤ 2650 | OK |

## AP Zielwechsel im Manoever

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziele erreicht und stabil | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.08 | s | ≤ 2 s | OK |
| Vz: Vorzeichenwechsel im Manöver | 0.0 |  | 0 | OK |
| Höhen-Überschwingen | 1.48 | ft | ≤ 20 ft | OK |
| Kurs-Überschwingen | 0.31 | ° | ≤ 1.5° | OK |
| IAS in der Kurve (max. Abweichung) | 7.57 | kt | ≤ 5 kt | ABWEICHUNG |
| Haltephase: Höhe (max. Abweichung) | 5.24 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.12 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.72 | kt | ≤ 3 kt | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 2.35 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.8 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 9.13 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 3.42 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.92 … 1.25 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 1192.61 | ft/min | ≤ 1000 | ABWEICHUNG |
| IAS (Minimum) | 77.73 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 90.57 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2607.22 | 1/min | ≤ 2650 | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
