# Flugtest-Protokoll 2026-12-10_17-26-12

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Manoever (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-10_14-31-05_AbManoever_ap_b6`)
- Commit: `abdba68` (geänderte Dateien: 524)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20, "IasStart": 110}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | AP Segment 1 | 81.3 | 220.4 | 139.1 | ok |
| 2 | AP Segment 2 | 220.5 | 544.1 | 323.6 | ok |
| 3 | AP Segment 3 | 544.1 | 694.0 | 149.9 | ok |
| 4 | AP Engkurve 360 Grad | 694.0 | 823.9 | 129.9 | ok |
| 5 | AP IAS-Sprung -10 kt | 823.9 | 909.1 | 85.2 | ok |
| 6 | AP IAS-Sprung 10 kt | 909.1 | 997.9 | 88.8 | ok |
| 7 | AP Zielwechsel im Manoever | 997.9 | 1406.8 | 408.9 | ok |

## Gesamtergebnis: 125 Richtwerte erfüllt, 5 Abweichungen

- **AP Segment 1**: Lastvielfaches (Min … Max) = 0.84 … 1.31 g (Richtwert 0.8 … 1.25)
- **AP Segment 3**: Lastvielfaches (Min … Max) = 0.85 … 1.28 g (Richtwert 0.8 … 1.25)
- **AP Segment 3**: Vz (Maximum, Betrag) = 1324.48 ft/min (Richtwert ≤ 1300)
- **AP IAS-Sprung 10 kt**: Schub: Richtungswechsel > 5 Punkte nach dem Abfangen = 5.0  (Richtwert ≤ 2)
- **AP Zielwechsel im Manoever**: Drehzahl (Maximum) = 2651.25 1/min (Richtwert ≤ 2650)

**Es ist noch was zu verbessern.**


## AP Segment 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 1000 ft, +60° (Kurs 324°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 73.12 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.78 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 4.87 | ft | ≤ 10 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 93.42 | s | ≤ 210 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -820.06 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 9.83 | % | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Steigrate: Streuung um den linearen Trend (nur Information) | 6.07 | % |  |  |
| Kurs-Überschwingen | 0.27 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 15.41 | s | ≤ 32 s (ωmax 5.1°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 2.6 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 10.33 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.26 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.98 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.51 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 112.86 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 5.55 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.01 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.14 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -4.86 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.84 … 1.31 | g | 0.8 … 1.25 | ABWEICHUNG |
| Vz (Maximum, Betrag) | 1294.94 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 108.37 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 112.6 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2501.25 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.82 | ° | ≤ 8° | OK |

## AP Segment 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 3000 ft, +120° (Kurs 84°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 99.24 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.78 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 8.63 | ft | ≤ 20 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 283.52 | s | ≤ 360 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | 455.03 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 26.59 | % | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Steigrate: Streuung um den linearen Trend (nur Information) | 22.94 | % |  |  |
| Kurs-Überschwingen | 0.3 | ° | ≤ 1.2° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 26.95 | s | ≤ 43 s (ωmax 5.2°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 1.3 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 10.72 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.21 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 2.03 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.37 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 201.06 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 5.37 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.55 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 4.41 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -0.14 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.93 … 1.15 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 679.92 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 107.97 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 111.04 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2646.78 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.21 | ° | ≤ 8° | OK |

## AP Segment 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 2000 ft, +90° (Kurs 174°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 94.35 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.79 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 6.53 | ft | ≤ 10 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 82.01 | s | ≤ 211 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -900.88 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 4.51 | % | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Steigrate: Streuung um den linearen Trend (nur Information) | 4.5 | % |  |  |
| Kurs-Überschwingen | 0.31 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 22.06 | s | ≤ 38 s (ωmax 5.1°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 3.65 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 7.1 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.19 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 0.76 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.34 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 164.83 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 5.41 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 2.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.0 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.41 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -4.89 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.85 … 1.28 | g | 0.8 … 1.25 | ABWEICHUNG |
| Vz (Maximum, Betrag) | 1324.48 | ft/min | ≤ 1300 | ABWEICHUNG |
| IAS (Minimum) | 109.17 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 113.65 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2498.93 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.61 | ° | ≤ 8° | OK |

## AP Engkurve 360 Grad

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Gedrehter Winkel | 351.66 | ° | ≈ 360° | OK |
| Drehrate (10 % bis 90 % der Drehung) | 4.97 | °/s | ≥ 4.55 °/s (90 % von 5.05) | OK |
| Querneigung (Mittel zwischen 10 % und 90 %) | 28.11 | ° |  |  |
| Höhe in der Kurve (max. Abweichung) | 10.6 | ft | ≤ 20 ft | OK |
| IAS in der Kurve (max. Abweichung) | 3.09 | kt | ≤ 5 kt | OK |
| Schub: Spanne in der Kurve (1 s geglättet) | 14.22 | Punkte |  |  |
| Nach dem Kreis stabil auf Ausgangshöhe und -kurs | 1 |  | ja | OK |
| Haltephase: Höhe (max. Abweichung) | 8.21 | ft | ≤ 20 ft | OK |
| Querneigung (Maximum) | 28.41 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 3.6 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -0.23 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.95 … 1.22 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 310.15 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 108.17 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 113.16 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2590.95 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.44 | ° | ≤ 8° | OK |

## AP IAS-Sprung -10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.26 | s | ≤ 2 s | OK |
| IAS-Änderung -10 kt bis ±3 kt | 9.19 | s | ≤ 30 s | OK |
| Höhe bei IAS-Änderung (max. Abweichung) | 9.99 | ft | ≤ 30 ft | OK |
| Haltephase: IAS (max. Abweichung) | 0.57 | kt | ≤ 3 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 2.8 | ft | ≤ 20 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 2.6 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 2.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.67 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 3.08 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 0.6 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.96 … 1.04 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 167.73 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 99.43 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 108.86 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2461.21 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.5 | ° | ≤ 8° | OK |

## AP IAS-Sprung 10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.26 | s | ≤ 2 s | OK |
| IAS-Änderung +10 kt bis ±3 kt | 11.0 | s | ≤ 30 s | OK |
| Höhe bei IAS-Änderung (max. Abweichung) | 11.21 | ft | ≤ 30 ft | OK |
| Haltephase: IAS (max. Abweichung) | 1.75 | kt | ≤ 3 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 11.09 | ft | ≤ 20 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 10.63 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 5.0 |  | ≤ 2 | ABWEICHUNG |
| Querneigung (Maximum) | 0.57 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.87 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -0.38 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.93 … 1.08 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 290.74 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 99.63 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 111.28 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2640.66 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.41 | ° | ≤ 8° | OK |

## AP Zielwechsel im Manoever

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziele erreicht und stabil | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.76 | s | ≤ 2 s | OK |
| Vz: Vorzeichenwechsel im Manöver | 0.0 |  | 0 | OK |
| Höhen-Überschwingen | 0.0 | ft | ≤ 20 ft | OK |
| Kurs-Überschwingen | 0.61 | ° | ≤ 1.5° | OK |
| IAS in der Kurve (max. Abweichung) | 1.73 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 12.15 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.12 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.02 | kt | ≤ 3 kt | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 6.48 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 1.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.44 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 3.8 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 0.39 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.94 … 1.19 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 717.23 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 108.25 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 111.73 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2651.25 | 1/min | ≤ 2650 | ABWEICHUNG |
| Anstellwinkel (Maximum) | 2.3 | ° | ≤ 8° | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
