# Flugtest-Protokoll 2026-12-11_08-41-22

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Start
- Commit: `abdba68` (geänderte Dateien: 525)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 3000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 3000, "RouteTimeoutSeconds": 600, "ManoeuvreHoldSeconds": 20, "IasStart": 110}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 2000 ft | 4.2 | 207.3 | 203.1 | ok |
| 2 | AP Segment 1 | 309.9 | 448.9 | 138.9 | ok |
| 3 | AP Segment 2 | 448.9 | 792.9 | 343.9 | ok |
| 4 | AP Segment 3 | 792.9 | 914.7 | 121.8 | ok |
| 5 | AP Engkurve 360 Grad | 914.7 | 1033.9 | 119.2 | ok |
| 6 | AP IAS-Sprung -10 kt | 1033.9 | 1086.0 | 52.1 | ok |
| 7 | AP IAS-Sprung 10 kt | 1086.0 | 1208.9 | 122.9 | zeitueberschreitung |
| 8 | AP Zielwechsel im Manoever | 1209.0 | 1581.4 | 372.5 | ok |
| 9 | Wegpunktfolge | 1798.4 | 2031.9 | 233.5 | ok |

## Gesamtergebnis: 135 Richtwerte erfüllt, 3 Abweichungen

- **Start**: Prüfmaß: Steigrate, Streuung vom Mittelwert = 6.22 % (Richtwert ≤ 5 %)
- **AP Segment 2**: Schub: Richtungswechsel > 5 Punkte nach dem Abfangen = 3.0  (Richtwert ≤ 2)
- **AP IAS-Sprung 10 kt**: Schub: Richtungswechsel > 5 Punkte nach dem Abfangen = 3.0  (Richtwert ≤ 2)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 203.1 | s |  |  |
| Rollbeginn nach Klick | 12.22 | s |  |  |
| IAS beim Abheben | 65.06 | kt |  |  |
| Rollzeit bis Abheben | 15.58 | s |  |  |
| Rollstrecke bis Abheben | 371.4 | m |  |  |
| Nicklage beim Abheben | -4.35 | ° |  |  |
| Max. Abweichung von der Mittellinie | 0.33 | m |  |  |
| Max. Kursabweichung beim Rollen | 0.13 | ° |  |  |
| Zeit Abheben bis 200 ft AGL | 18.29 | s |  |  |
| Größtes Absacken im Steigflug | 23.71 | ft |  |  |
| Min. VS im Steigflug | -350.35 | ft/min |  |  |
| Max. VS im Steigflug | 1128.77 | ft/min |  |  |
| Max. Nicklage | -0.37 | ° |  |  |
| Min. Nicklage | -11.08 | ° |  |  |
| Min. IAS in der Luft | 75.65 | kt |  |  |
| Max. IAS in der Luft | 86.42 | kt |  |  |
| Max. Querneigung | 1.08 | ° | ≤ 35° | OK |
| Überschwingen über 2000 ft | 10.52 | ft |  |  |
| Zeit bis 2000 ft (±50 ft) | 158.35 | s |  |  |
| 2000 ft stabil erreicht | 1 |  | ja | OK |
| Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) | 13.3 | ft | ≤ 25 ft | OK |
| Prüfmaß: Steigrate, Streuung vom Mittelwert | 6.22 | % | ≤ 5 % | ABWEICHUNG |
| Prüfmaß: Nicklage, Streuung | 0.19 | ° | ≤ 0,5° | OK |
| Prüfmaß: IAS, Spitze-Spitze | 1.35 | kt | ≤ 5 kt | OK |
| Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) | 0.53 | ° | ≤ 1,5° | OK |
| Prüfmaß: Fahrwerk (Festfahrwerk oder keine Fahrwerksdaten, nicht bewertet) | 0 |  |  |  |
| Prüfmaß: Startklappen, Einfahrbefehl nach bestätigter positiver Steigrate | 5.67 | s | 5 s ≤ t ≤ 8 s | OK |

## AP Segment 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 1000 ft, +60° (Kurs 324°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 71.02 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.77 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 1.56 | ft | ≤ 10 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 92.72 | s | ≤ 210 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -791.72 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 11.97 | % | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Steigrate: Streuung um den linearen Trend (nur Information) | 6.35 | % |  |  |
| Kurs-Überschwingen | 0.46 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 15.51 | s | ≤ 32 s (ωmax 5.2°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 3.02 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 7.13 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.21 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.65 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.41 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 99.22 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 4.56 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 27.92 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 1.56 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -4.84 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.84 … 1.24 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 1254.71 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 106.98 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 111.88 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2478.5 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.31 | ° | ≤ 8° | OK |

## AP Segment 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 3000 ft, +120° (Kurs 84°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 70.27 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.77 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 10.02 | ft | ≤ 20 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 288.42 | s | ≤ 360 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | 428.17 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 14.28 | % | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Steigrate: Streuung um den linearen Trend (nur Information) | 13.21 | % |  |  |
| Kurs-Überschwingen | 0.21 | ° | ≤ 1.2° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 27.08 | s | ≤ 43 s (ωmax 5.2°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 1.6 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 10.02 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.18 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.62 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.43 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 226.59 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 8.33 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 3.0 |  | ≤ 2 | ABWEICHUNG |
| Querneigung (Maximum) | 28.53 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 4.25 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -0.48 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.95 … 1.16 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 669.03 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 108.01 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 111.6 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2648.8 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 1.82 | ° | ≤ 8° | OK |

## AP Segment 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 2000 ft, +90° (Kurs 174°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 70.39 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.77 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 2.69 | ft | ≤ 10 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 79.99 | s | ≤ 210 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -915.85 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 5.61 | % | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Steigrate: Streuung um den linearen Trend (nur Information) | 5.56 | % |  |  |
| Kurs-Überschwingen | 0.29 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 21.98 | s | ≤ 38 s (ωmax 5.1°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 1.83 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 9.2 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.29 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.99 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.52 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 97.8 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 4.09 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 27.91 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 1.42 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -5.56 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.84 … 1.24 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 1276.58 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 108.17 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 111.99 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2495.56 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.21 | ° | ≤ 8° | OK |

## AP Engkurve 360 Grad

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Gedrehter Winkel | 351.86 | ° | ≈ 360° | OK |
| Drehrate (10 % bis 90 % der Drehung) | 4.96 | °/s | ≥ 4.54 °/s (90 % von 5.05) | OK |
| Querneigung (Mittel zwischen 10 % und 90 %) | 28.1 | ° |  |  |
| Höhe in der Kurve (max. Abweichung) | 16.97 | ft | ≤ 20 ft | OK |
| IAS in der Kurve (max. Abweichung) | 3.73 | kt | ≤ 5 kt | OK |
| Schub: Spanne in der Kurve (1 s geglättet) | 12.85 | Punkte |  |  |
| Nach dem Kreis stabil auf Ausgangshöhe und -kurs | 1 |  | ja | OK |
| Haltephase: Höhe (max. Abweichung) | 15.62 | ft | ≤ 20 ft | OK |
| Querneigung (Maximum) | 28.34 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.79 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -0.7 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.95 … 1.20 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 312.74 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 108.34 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 113.73 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2565.61 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 1.93 | ° | ≤ 8° | OK |

## AP IAS-Sprung -10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.22 | s | ≤ 2 s | OK |
| IAS-Änderung -10 kt bis ±3 kt | 9.73 | s | ≤ 30 s | OK |
| Höhe bei IAS-Änderung (max. Abweichung) | 10.33 | ft | ≤ 30 ft | OK |
| Haltephase: IAS (max. Abweichung) | 1.87 | kt | ≤ 3 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 10.33 | ft | ≤ 20 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 7.65 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 1.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.4 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 3.51 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 0.13 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.94 … 1.07 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 239.24 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 99.74 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 108.83 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2472.11 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.16 | ° | ≤ 8° | OK |

## AP IAS-Sprung 10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.3 | s | ≤ 2 s | OK |
| IAS-Änderung +10 kt bis ±3 kt | 6.81 | s | ≤ 30 s | OK |
| Höhe bei IAS-Änderung (max. Abweichung) | 18.73 | ft | ≤ 30 ft | OK |
| Haltephase: IAS (max. Abweichung) | 1.62 | kt | ≤ 3 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 11.5 | ft | ≤ 20 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 1.7 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 3.0 |  | ≤ 2 | ABWEICHUNG |
| Querneigung (Maximum) | 0.61 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.52 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -1.0 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.93 … 1.06 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 231.8 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 101.88 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 112.02 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2542.23 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 1.94 | ° | ≤ 8° | OK |

## AP Zielwechsel im Manoever

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziele erreicht und stabil | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.75 | s | ≤ 2 s | OK |
| Vz: Vorzeichenwechsel im Manöver | 0.0 |  | 0 | OK |
| Höhen-Überschwingen | 0.0 | ft | ≤ 20 ft | OK |
| Kurs-Überschwingen | 0.28 | ° | ≤ 1.5° | OK |
| IAS in der Kurve (max. Abweichung) | 1.66 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 9.76 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.17 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.49 | kt | ≤ 3 kt | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 2.59 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.51 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 4.11 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 0.49 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.94 … 1.16 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 617.65 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 108.34 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 110.84 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2648.26 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.06 | ° | ≤ 8° | OK |

## Wegpunktfolge

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 233.49 | s |  |  |
| Wegpunkte passiert | 5 | von 5 |  |  |
| WP1: kleinster Abstand | 350.99 | m |  |  |
| WP1: Höhenfehler beim Passieren (Soll 2427.952755905512 ft) | -231.13 | ft |  |  |
| WP2: kleinster Abstand | 434.64 | m |  |  |
| WP2: Höhenfehler beim Passieren (Soll 2019.6850393700788 ft) | 22.12 | ft |  |  |
| WP3: kleinster Abstand | 589.16 | m |  |  |
| WP3: Höhenfehler beim Passieren (Soll 2296.7191601049867 ft) | -74.44 | ft |  |  |
| WP4: kleinster Abstand | 240.12 | m |  |  |
| WP4: Höhenfehler beim Passieren (Soll 2646.7191601049867 ft) | -170.85 | ft |  |  |
| WP5: kleinster Abstand | 2.5 | m |  |  |
| WP5: Höhenfehler beim Passieren (Soll 2996.7191601049867 ft) | -239.18 | ft |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
