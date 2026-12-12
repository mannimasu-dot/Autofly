# Flugtest-Protokoll 2026-12-10_15-44-03

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Manoever (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-10_14-31-05_AbManoever_ap_b6`)
- Commit: `abdba68` (geänderte Dateien: 522)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20, "IasStart": 110}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | AP Segment 1 | 64.8 | 199.1 | 134.4 | ok |
| 2 | AP Segment 2 | 199.2 | 555.0 | 355.9 | ok |
| 3 | AP Segment 3 | 555.1 | 696.0 | 140.9 | ok |
| 4 | AP Engkurve 360 Grad | 696.0 | 810.4 | 114.4 | ok |
| 5 | AP IAS-Sprung -10 kt | 810.4 | 873.9 | 63.5 | ok |
| 6 | AP IAS-Sprung 10 kt | 873.9 | 951.0 | 77.1 | ok |
| 7 | AP Zielwechsel im Manoever | 951.0 | 1392.0 | 441.0 | ok |

## Gesamtergebnis: 131 Richtwerte erfüllt, 8 Abweichungen

- **AP Segment 1**: Steigrate konstant (Streuung, mittlere 50 %) = 6.37 % (Richtwert ≤ 5 %)
- **AP Segment 2**: Steigrate konstant (Streuung, mittlere 50 %) = 21.01 % (Richtwert ≤ 5 %)
- **AP Segment 2**: Schub: Spanne in der Haltephase (1 s geglättet) = 6.38 Punkte (Richtwert ≤ 5)
- **AP Segment 3**: Steigrate konstant (Streuung, mittlere 50 %) = 6.56 % (Richtwert ≤ 5 %)
- **AP Segment 3**: Lastvielfaches (Min … Max) = 0.83 … 1.28 g (Richtwert 0.8 … 1.25)
- **AP Segment 3**: Vz (Maximum, Betrag) = 1397.18 ft/min (Richtwert ≤ 1300)
- **AP IAS-Sprung -10 kt**: Schub: Spanne in der Haltephase (1 s geglättet) = 5.59 Punkte (Richtwert ≤ 5)
- **AP IAS-Sprung 10 kt**: Schub: Spanne in der Haltephase (1 s geglättet) = 6.05 Punkte (Richtwert ≤ 5)

**Es ist noch was zu verbessern.**


## AP Segment 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 1000 ft, +60° (Kurs 324°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 48.47 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.78 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 2.47 | ft | ≤ 10 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 84.33 | s | ≤ 209 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -834.51 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 6.37 | % | ≤ 5 % | ABWEICHUNG |
| Steigrate: Streuung um den linearen Trend (nur Information) | 5.9 | % |  |  |
| Kurs-Überschwingen | 0.3 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 15.59 | s | ≤ 32 s (ωmax 5.2°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 2.13 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 4.63 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.23 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 0.84 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.41 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 47.18 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 3.02 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 27.92 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 1.77 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -4.86 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.84 … 1.24 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 1297.22 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 108.14 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 112.13 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2421.83 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.61 | ° | ≤ 8° | OK |

## AP Segment 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 3000 ft, +120° (Kurs 84°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 65.45 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.77 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 6.43 | ft | ≤ 20 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 309.49 | s | ≤ 360 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | 425.15 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 21.01 | % | ≤ 5 % | ABWEICHUNG |
| Steigrate: Streuung um den linearen Trend (nur Information) | 19.39 | % |  |  |
| Kurs-Überschwingen | 0.22 | ° | ≤ 1.2° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 27.09 | s | ≤ 43 s (ωmax 5.2°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 1.37 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 6.43 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.22 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 2.36 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.39 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 119.4 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 6.38 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 1.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.58 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 4.43 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 0.48 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.95 … 1.15 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 678.22 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 107.64 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 110.99 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2644.92 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.35 | ° | ≤ 8° | OK |

## AP Segment 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 2000 ft, +90° (Kurs 174°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 76.06 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.79 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 3.61 | ft | ≤ 10 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 88.05 | s | ≤ 210 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -891.0 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 6.56 | % | ≤ 5 % | ABWEICHUNG |
| Steigrate: Streuung um den linearen Trend (nur Information) | 5.2 | % |  |  |
| Kurs-Überschwingen | 0.31 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 22.18 | s | ≤ 38 s (ωmax 5.1°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 2.94 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 1.59 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.16 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 0.26 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.31 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 28.56 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 1.2 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 27.99 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.02 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -5.38 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.83 … 1.28 | g | 0.8 … 1.25 | ABWEICHUNG |
| Vz (Maximum, Betrag) | 1397.18 | ft/min | ≤ 1300 | ABWEICHUNG |
| IAS (Minimum) | 108.11 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 112.94 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2524.09 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.74 | ° | ≤ 8° | OK |

## AP Engkurve 360 Grad

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Gedrehter Winkel | 351.9 | ° | ≈ 360° | OK |
| Drehrate (10 % bis 90 % der Drehung) | 4.98 | °/s | ≥ 4.54 °/s (90 % von 5.05) | OK |
| Querneigung (Mittel zwischen 10 % und 90 %) | 28.11 | ° |  |  |
| Höhe in der Kurve (max. Abweichung) | 11.59 | ft | ≤ 20 ft | OK |
| IAS in der Kurve (max. Abweichung) | 3.38 | kt | ≤ 5 kt | OK |
| Schub: Spanne in der Kurve (1 s geglättet) | 13.94 | Punkte |  |  |
| Nach dem Kreis stabil auf Ausgangshöhe und -kurs | 1 |  | ja | OK |
| Haltephase: Höhe (max. Abweichung) | 8.06 | ft | ≤ 20 ft | OK |
| Querneigung (Maximum) | 28.4 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 3.02 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -0.12 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.95 … 1.18 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 202.61 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 108.82 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 113.38 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2575.59 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.38 | ° | ≤ 8° | OK |

## AP IAS-Sprung -10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.26 | s | ≤ 2 s | OK |
| IAS-Änderung -10 kt bis ±3 kt | 12.38 | s | ≤ 30 s | OK |
| Höhe bei IAS-Änderung (max. Abweichung) | 8.73 | ft | ≤ 30 ft | OK |
| Haltephase: IAS (max. Abweichung) | 1.37 | kt | ≤ 3 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 8.73 | ft | ≤ 20 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 5.59 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 1.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.49 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.77 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 0.22 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.97 … 1.03 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 137.69 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 99.85 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 109.31 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2456.9 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.53 | ° | ≤ 8° | OK |

## AP IAS-Sprung 10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.23 | s | ≤ 2 s | OK |
| IAS-Änderung +10 kt bis ±3 kt | 12.26 | s | ≤ 30 s | OK |
| Höhe bei IAS-Änderung (max. Abweichung) | 12.69 | ft | ≤ 30 ft | OK |
| Haltephase: IAS (max. Abweichung) | 1.01 | kt | ≤ 3 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 12.69 | ft | ≤ 20 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 6.05 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.48 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 3.06 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 0.42 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.96 … 1.03 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 119.37 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 100.22 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 110.79 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2639.48 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.49 | ° | ≤ 8° | OK |

## AP Zielwechsel im Manoever

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziele erreicht und stabil | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.74 | s | ≤ 2 s | OK |
| Vz: Vorzeichenwechsel im Manöver | 0.0 |  | 0 | OK |
| Höhen-Überschwingen | 0.0 | ft | ≤ 20 ft | OK |
| Kurs-Überschwingen | 0.32 | ° | ≤ 1.5° | OK |
| IAS in der Kurve (max. Abweichung) | 1.41 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 7.27 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.32 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.63 | kt | ≤ 3 kt | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 3.4 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.5 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 4.24 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 1.03 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.94 … 1.16 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 537.0 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 107.57 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 111.29 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2649.28 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.4 | ° | ≤ 8° | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
