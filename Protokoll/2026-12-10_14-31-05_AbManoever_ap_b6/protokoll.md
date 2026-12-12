# Flugtest-Protokoll 2026-12-10_14-31-05

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Manoever (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-10_14-01-02_AbManoever_ap_b5`)
- Commit: `abdba68` (geänderte Dateien: 517)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20, "IasStart": 108}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | AP Segment 1 | 61.8 | 184.7 | 122.9 | ok |
| 2 | AP Segment 2 | 184.8 | 490.2 | 305.5 | ok |
| 3 | AP Segment 3 | 490.3 | 610.3 | 120.0 | ok |
| 4 | AP Engkurve 360 Grad | 610.3 | 729.1 | 118.8 | ok |
| 5 | AP IAS-Sprung -10 kt | 729.1 | 809.4 | 80.2 | ok |
| 6 | AP IAS-Sprung 10 kt | 809.4 | 931.9 | 122.5 | zeitueberschreitung |
| 7 | AP Zielwechsel im Manoever | 931.9 | 1301.6 | 369.7 | ok |

## Gesamtergebnis: 129 Richtwerte erfüllt, 10 Abweichungen

- **AP Segment 1**: Steigrate konstant (Streuung, mittlere 50 %) = 11.95 % (Richtwert ≤ 5 %)
- **AP Segment 1**: Vz (Maximum, Betrag) = 1583.33 ft/min (Richtwert ≤ 1300)
- **AP Segment 2**: Steigrate konstant (Streuung, mittlere 50 %) = 19.88 % (Richtwert ≤ 5 %)
- **AP Segment 3**: Steigrate konstant (Streuung, mittlere 50 %) = 13.42 % (Richtwert ≤ 5 %)
- **AP Segment 3**: Haltephase: IAS (max. Abweichung) = 3.17 kt (Richtwert ≤ 3 kt)
- **AP Segment 3**: Schub: Spanne in der Haltephase (1 s geglättet) = 7.57 Punkte (Richtwert ≤ 5)
- **AP Segment 3**: Vz (Maximum, Betrag) = 1563.03 ft/min (Richtwert ≤ 1300)
- **AP IAS-Sprung -10 kt**: IAS-Änderung -10 kt bis ±3 kt = 79.28 s (Richtwert ≤ 30 s)
- **AP IAS-Sprung -10 kt**: Haltephase: IAS (max. Abweichung) = 3.22 kt (Richtwert ≤ 3 kt)
- **AP IAS-Sprung -10 kt**: Schub: Spanne in der Haltephase (1 s geglättet) = 10.35 Punkte (Richtwert ≤ 5)

**Es ist noch was zu verbessern.**


## AP Segment 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 1000 ft, +60° (Kurs 324°) |  |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.76 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 1.56 | ft | ≤ 10 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 76.66 | s | ≤ 210 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -890.68 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 11.95 | % | ≤ 5 % | ABWEICHUNG |
| Steigrate: Streuung um den linearen Trend (nur Information) | 10.34 | % |  |  |
| Kurs-Überschwingen | 0.34 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 15.55 | s | ≤ 32 s (ωmax 5.1°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 2.23 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 7.38 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.2 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 2.8 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.35 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 71.08 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 4.14 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 27.78 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.07 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -6.1 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.84 … 1.21 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 1583.33 | ft/min | ≤ 1300 | ABWEICHUNG |
| IAS (Minimum) | 104.12 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 112.13 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2484.79 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.93 | ° | ≤ 8° | OK |

## AP Segment 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 3000 ft, +120° (Kurs 84°) |  |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.75 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 6.38 | ft | ≤ 20 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 264.24 | s | ≤ 360 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | 459.14 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 19.88 | % | ≤ 5 % | ABWEICHUNG |
| Steigrate: Streuung um den linearen Trend (nur Information) | 19.55 | % |  |  |
| Kurs-Überschwingen | 0.22 | ° | ≤ 1.2° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 26.64 | s | ≤ 43 s (ωmax 5.3°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 1.26 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 6.38 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.2 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 2.71 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.37 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 112.44 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 3.31 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.59 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 4.73 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 0.53 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.94 … 1.16 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 724.53 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 105.14 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 109.13 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2637.51 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.42 | ° | ≤ 8° | OK |

## AP Segment 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 2000 ft, +90° (Kurs 174°) |  |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.71 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 5.05 | ft | ≤ 10 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 74.59 | s | ≤ 211 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -894.73 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 13.42 | % | ≤ 5 % | ABWEICHUNG |
| Steigrate: Streuung um den linearen Trend (nur Information) | 12.14 | % |  |  |
| Kurs-Überschwingen | 0.41 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 21.21 | s | ≤ 38 s (ωmax 5.1°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 2.46 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 9.55 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.34 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 3.17 | kt | ≤ 3 kt | ABWEICHUNG |
| Haltephase: Querneigung (max.) | 0.58 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 108.67 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 7.57 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 27.82 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.25 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -6.04 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.82 … 1.20 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 1563.03 | ft/min | ≤ 1300 | ABWEICHUNG |
| IAS (Minimum) | 105.35 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 111.17 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2464.25 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.93 | ° | ≤ 8° | OK |

## AP Engkurve 360 Grad

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Gedrehter Winkel | 355.72 | ° | ≈ 360° | OK |
| Drehrate (10 % bis 90 % der Drehung) | 5.08 | °/s | ≥ 4.65 °/s (90 % von 5.16) | OK |
| Querneigung (Mittel zwischen 10 % und 90 %) | 28.14 | ° |  |  |
| Höhe in der Kurve (max. Abweichung) | 11.36 | ft | ≤ 20 ft | OK |
| IAS in der Kurve (max. Abweichung) | 2.02 | kt | ≤ 5 kt | OK |
| Schub: Spanne in der Kurve (1 s geglättet) | 6.5 | Punkte |  |  |
| Nach dem Kreis stabil auf Ausgangshöhe und -kurs | 1 |  | ja | OK |
| Haltephase: Höhe (max. Abweichung) | 9.17 | ft | ≤ 20 ft | OK |
| Querneigung (Maximum) | 28.42 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 3.25 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 0.88 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.95 … 1.19 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 224.21 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 105.94 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 110.02 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2532.23 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.61 | ° | ≤ 8° | OK |

## AP IAS-Sprung -10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.25 | s | ≤ 2 s | OK |
| IAS-Änderung -10 kt bis ±3 kt | 79.28 | s | ≤ 30 s | ABWEICHUNG |
| Höhe bei IAS-Änderung (max. Abweichung) | 13.94 | ft | ≤ 30 ft | OK |
| Haltephase: IAS (max. Abweichung) | 3.22 | kt | ≤ 3 kt | ABWEICHUNG |
| Haltephase: Höhe (max. Abweichung) | 10.42 | ft | ≤ 20 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 10.35 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.46 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 3.08 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 0.09 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.94 … 1.06 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 212.99 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 96.78 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 106.54 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2435.72 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.82 | ° | ≤ 8° | OK |

## AP IAS-Sprung 10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.23 | s | ≤ 2 s | OK |
| IAS-Änderung +10 kt bis ±3 kt | 23.2 | s | ≤ 30 s | OK |
| Höhe bei IAS-Änderung (max. Abweichung) | 9.87 | ft | ≤ 30 ft | OK |
| Haltephase: IAS (max. Abweichung) | 1.12 | kt | ≤ 3 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 9.87 | ft | ≤ 20 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 3.76 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 1.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.66 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.59 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -0.09 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.93 … 1.06 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 241.38 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 100.68 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 110.22 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2464.17 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.4 | ° | ≤ 8° | OK |

## AP Zielwechsel im Manoever

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziele erreicht und stabil | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.77 | s | ≤ 2 s | OK |
| Vz: Vorzeichenwechsel im Manöver | 0.0 |  | 0 | OK |
| Höhen-Überschwingen | 0.0 | ft | ≤ 20 ft | OK |
| Kurs-Überschwingen | 0.3 | ° | ≤ 1.5° | OK |
| IAS in der Kurve (max. Abweichung) | 2.0 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 6.41 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.14 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 2.44 | kt | ≤ 3 kt | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 1.45 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.56 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 4.48 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 1.71 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.96 … 1.17 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 723.59 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 104.77 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 109.15 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2639.49 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.67 | ° | ≤ 8° | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
