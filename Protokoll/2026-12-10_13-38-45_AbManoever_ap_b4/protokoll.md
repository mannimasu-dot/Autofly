# Flugtest-Protokoll 2026-12-10_13-38-45

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Manoever (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-10_13-01-18_AbManoever_ap_b3`)
- Commit: `abdba68` (geänderte Dateien: 515)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20, "IasStart": 78}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | AP Segment 1 | 83.7 | 216.6 | 132.9 | ok |
| 2 | AP Segment 2 | 216.6 | 580.1 | 363.5 | zeitueberschreitung |
| 3 | AP Segment 3 | 580.1 | 708.1 | 128.1 | ok |
| 4 | AP Engkurve 360 Grad | 708.2 | 823.4 | 115.2 | ok |
| 5 | AP IAS-Sprung -10 kt | 823.4 | 908.6 | 85.2 | ok |
| 6 | AP IAS-Sprung 10 kt | 908.6 | 999.6 | 91.0 | ok |
| 7 | AP Zielwechsel im Manoever | 999.6 | 1282.1 | 282.5 | ok |

## Gesamtergebnis: 124 Richtwerte erfüllt, 15 Abweichungen

- **AP Segment 1**: Steigrate konstant (Streuung, mittlere 50 %) = 11.02 % (Richtwert ≤ 5 %)
- **AP Segment 2**: Zielwerte stabil erreicht = 0  (Richtwert ja)
- **AP Segment 2**: Steigrate konstant (Streuung, mittlere 50 %) = 18.46 % (Richtwert ≤ 5 %)
- **AP Segment 2**: Schub: Richtungswechsel > 5 Punkte nach dem Abfangen = 6.0  (Richtwert ≤ 2)
- **AP Segment 3**: Steigrate konstant (Streuung, mittlere 50 %) = 8.0 % (Richtwert ≤ 5 %)
- **AP IAS-Sprung -10 kt**: IAS-Änderung -10 kt bis ±3 kt = 83.28 s (Richtwert ≤ 30 s)
- **AP IAS-Sprung -10 kt**: Höhe bei IAS-Änderung (max. Abweichung) = 79.68 ft (Richtwert ≤ 30 ft)
- **AP IAS-Sprung -10 kt**: Haltephase: IAS (max. Abweichung) = 3.06 kt (Richtwert ≤ 3 kt)
- **AP IAS-Sprung -10 kt**: Haltephase: Höhe (max. Abweichung) = 79.68 ft (Richtwert ≤ 20 ft)
- **AP IAS-Sprung -10 kt**: Schub: Spanne in der Haltephase (1 s geglättet) = 13.03 Punkte (Richtwert ≤ 5)
- **AP IAS-Sprung -10 kt**: Anstellwinkel (Maximum) = 8.38 ° (Richtwert ≤ 8°)
- **AP IAS-Sprung 10 kt**: IAS-Änderung +10 kt bis ±3 kt = 47.68 s (Richtwert ≤ 30 s)
- **AP IAS-Sprung 10 kt**: Höhe bei IAS-Änderung (max. Abweichung) = 107.67 ft (Richtwert ≤ 30 ft)
- **AP IAS-Sprung 10 kt**: Haltephase: Höhe (max. Abweichung) = 95.45 ft (Richtwert ≤ 20 ft)
- **AP IAS-Sprung 10 kt**: Anstellwinkel (Maximum) = 8.31 ° (Richtwert ≤ 8°)

**Es ist noch was zu verbessern.**


## AP Segment 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 1000 ft, +60° (Kurs 324°) |  |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.36 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 5.4 | ft | ≤ 10 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 85.15 | s | ≤ 160 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -818.5 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 11.02 | % | ≤ 5 % | ABWEICHUNG |
| Steigrate: Streuung um den linearen Trend (nur Information) | 11.01 | % |  |  |
| Kurs-Überschwingen | 0.51 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 1.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 13.87 | s | ≤ 28 s (ωmax 7.3°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 3.43 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 8.27 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.28 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 0.84 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.33 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 99.24 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 2.11 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.2 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 6.1 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -1.22 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.82 … 1.18 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 1075.03 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 74.51 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 82.59 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2053.08 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 7.3 | ° | ≤ 8° | OK |

## AP Segment 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 3000 ft, +120° (Kurs 84°) |  |  |  |
| Zielwerte stabil erreicht | 0 |  | ja | ABWEICHUNG |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.39 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 12.41 | ft | ≤ 20 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 220.47 | s | ≤ 261 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | 577.35 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 18.46 | % | ≤ 5 % | ABWEICHUNG |
| Steigrate: Streuung um den linearen Trend (nur Information) | 17.87 | % |  |  |
| Kurs-Überschwingen | 0.26 | ° | ≤ 1.2° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 21.21 | s | ≤ 36 s (ωmax 7.4°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 3.57 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 9.18 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.17 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.22 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.27 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 195.07 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 3.54 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 6.0 |  | ≤ 2 | ABWEICHUNG |
| Querneigung (Maximum) | 29.32 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 10.11 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 2.76 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.94 … 1.13 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 841.41 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 73.38 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 81.51 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2408.55 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 6.99 | ° | ≤ 8° | OK |

## AP Segment 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 2000 ft, +90° (Kurs 174°) |  |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.37 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 0.0 | ft | ≤ 10 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 84.94 | s | ≤ 159 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -887.9 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 8.0 | % | ≤ 5 % | ABWEICHUNG |
| Steigrate: Streuung um den linearen Trend (nur Information) | 7.01 | % |  |  |
| Kurs-Überschwingen | 0.37 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 18.63 | s | ≤ 33 s (ωmax 7.1°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 3.76 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 10.2 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.34 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.6 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.49 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 181.56 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 4.28 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.24 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 7.36 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -1.34 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.82 … 1.18 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 999.42 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 73.26 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 79.6 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2139.68 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 7.28 | ° | ≤ 8° | OK |

## AP Engkurve 360 Grad

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Gedrehter Winkel | 367.06 | ° | ≈ 360° | OK |
| Drehrate (10 % bis 90 % der Drehung) | 6.8 | °/s | ≥ 6.50 °/s (90 % von 7.22) | OK |
| Querneigung (Mittel zwischen 10 % und 90 %) | 28.57 | ° |  |  |
| Höhe in der Kurve (max. Abweichung) | 18.97 | ft | ≤ 20 ft | OK |
| IAS in der Kurve (max. Abweichung) | 2.98 | kt | ≤ 5 kt | OK |
| Schub: Spanne in der Kurve (1 s geglättet) | 12.52 | Punkte |  |  |
| Nach dem Kreis stabil auf Ausgangshöhe und -kurs | 1 |  | ja | OK |
| Haltephase: Höhe (max. Abweichung) | 19.7 | ft | ≤ 20 ft | OK |
| Querneigung (Maximum) | 28.86 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 8.02 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 3.2 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.95 … 1.19 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 264.72 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 75.33 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 80.98 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2215.63 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 6.63 | ° | ≤ 8° | OK |

## AP IAS-Sprung -10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.28 | s | ≤ 2 s | OK |
| IAS-Änderung -10 kt bis ±3 kt | 83.28 | s | ≤ 30 s | ABWEICHUNG |
| Höhe bei IAS-Änderung (max. Abweichung) | 79.68 | ft | ≤ 30 ft | ABWEICHUNG |
| Haltephase: IAS (max. Abweichung) | 3.06 | kt | ≤ 3 kt | ABWEICHUNG |
| Haltephase: Höhe (max. Abweichung) | 79.68 | ft | ≤ 20 ft | ABWEICHUNG |
| Schub: Spanne in der Haltephase (1 s geglättet) | 13.03 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.65 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 8.18 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 4.78 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.95 … 1.03 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 208.97 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 64.94 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 77.2 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2012.53 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 8.38 | ° | ≤ 8° | ABWEICHUNG |

## AP IAS-Sprung 10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.3 | s | ≤ 2 s | OK |
| IAS-Änderung +10 kt bis ±3 kt | 47.68 | s | ≤ 30 s | ABWEICHUNG |
| Höhe bei IAS-Änderung (max. Abweichung) | 107.67 | ft | ≤ 30 ft | ABWEICHUNG |
| Haltephase: IAS (max. Abweichung) | 1.25 | kt | ≤ 3 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 95.45 | ft | ≤ 20 ft | ABWEICHUNG |
| Schub: Spanne in der Haltephase (1 s geglättet) | 3.48 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.37 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 9.35 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 2.1 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.93 … 1.08 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 455.7 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 65.19 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 82.49 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2347.42 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 8.31 | ° | ≤ 8° | ABWEICHUNG |

## AP Zielwechsel im Manoever

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziele erreicht und stabil | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.37 | s | ≤ 2 s | OK |
| Vz: Vorzeichenwechsel im Manöver | 0.0 |  | 0 | OK |
| Höhen-Überschwingen | 3.9 | ft | ≤ 20 ft | OK |
| Kurs-Überschwingen | 0.29 | ° | ≤ 1.5° | OK |
| IAS in der Kurve (max. Abweichung) | 4.09 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 8.81 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.2 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.86 | kt | ≤ 3 kt | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 3.4 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 29.16 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 10.05 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 3.74 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.94 … 1.18 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 726.89 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 73.91 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 79.86 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2404.07 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 7.36 | ° | ≤ 8° | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
