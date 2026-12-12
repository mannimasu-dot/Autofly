# Flugtest-Protokoll 2026-12-10_15-07-32

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Manoever (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-10_14-31-05_AbManoever_ap_b6`)
- Commit: `abdba68` (geänderte Dateien: 521)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20, "IasStart": 110}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | AP Segment 1 | 277.9 | 410.8 | 132.9 | ok |
| 2 | AP Segment 2 | 410.8 | 747.6 | 336.9 | ok |
| 3 | AP Segment 3 | 747.7 | 978.0 | 230.4 | ok |
| 4 | AP Engkurve 360 Grad | 978.1 | 1102.2 | 124.2 | ok |
| 5 | AP IAS-Sprung -10 kt | 1102.2 | 1154.9 | 52.7 | ok |
| 6 | AP IAS-Sprung 10 kt | 1154.9 | 1220.0 | 65.1 | ok |
| 7 | AP Zielwechsel im Manoever | 1220.0 | 1624.5 | 404.5 | ok |

## Gesamtergebnis: 133 Richtwerte erfüllt, 6 Abweichungen

- **AP Segment 2**: Steigrate konstant (Streuung, mittlere 50 %) = 24.45 % (Richtwert ≤ 5 %)
- **AP Segment 2**: Schub: Spanne in der Haltephase (1 s geglättet) = 6.98 Punkte (Richtwert ≤ 5)
- **AP Segment 3**: Höhen-Überschwingen = 10.39 ft (Richtwert ≤ 10 ft)
- **AP Segment 3**: Steigrate konstant (Streuung, mittlere 50 %) = 10.29 % (Richtwert ≤ 5 %)
- **AP Segment 3**: Schub: Richtungswechsel > 5 Punkte nach dem Abfangen = 4.0  (Richtwert ≤ 2)
- **AP IAS-Sprung 10 kt**: Schub: Spanne in der Haltephase (1 s geglättet) = 6.88 Punkte (Richtwert ≤ 5)

**Es ist noch was zu verbessern.**


## AP Segment 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 1000 ft, +60° (Kurs 324°) |  |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.78 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 0.52 | ft | ≤ 10 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 86.45 | s | ≤ 210 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -851.82 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 4.14 | % | ≤ 5 % | OK |
| Steigrate: Streuung um den linearen Trend (nur Information) | 1.69 | % |  |  |
| Kurs-Überschwingen | 0.31 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 15.85 | s | ≤ 32 s (ωmax 5.1°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 1.79 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 5.77 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.31 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 0.68 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.6 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 77.69 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 2.22 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 27.97 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 1.92 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -4.21 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.86 … 1.22 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 1111.77 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 108.07 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 112.06 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2490.84 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.58 | ° | ≤ 8° | OK |

## AP Segment 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 3000 ft, +120° (Kurs 84°) |  |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.74 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 4.47 | ft | ≤ 20 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 293.52 | s | ≤ 360 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | 449.83 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 24.45 | % | ≤ 5 % | ABWEICHUNG |
| Steigrate: Streuung um den linearen Trend (nur Information) | 23.66 | % |  |  |
| Kurs-Überschwingen | 0.25 | ° | ≤ 1.2° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 27.06 | s | ≤ 43 s (ωmax 5.2°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 1.04 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 8.37 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.19 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.78 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.35 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 168.43 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 6.98 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 1.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.56 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 4.41 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 0.42 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.94 … 1.16 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 642.43 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 107.75 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 111.14 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2647.79 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.24 | ° | ≤ 8° | OK |

## AP Segment 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 2000 ft, +90° (Kurs 174°) |  |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.78 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 10.39 | ft | ≤ 10 ft | ABWEICHUNG |
| Höhenänderung bis stabil (±Toleranz) | 92.8 | s | ≤ 210 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -821.53 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 10.29 | % | ≤ 5 % | ABWEICHUNG |
| Steigrate: Streuung um den linearen Trend (nur Information) | 8.85 | % |  |  |
| Kurs-Überschwingen | 0.37 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 21.95 | s | ≤ 38 s (ωmax 5.1°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 2.61 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 2.93 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.19 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 0.71 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.33 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 117.47 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 2.4 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 4.0 |  | ≤ 2 | ABWEICHUNG |
| Querneigung (Maximum) | 27.99 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.55 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -4.64 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.84 … 1.24 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 1287.56 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 107.39 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 112.96 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2523.95 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.74 | ° | ≤ 8° | OK |

## AP Engkurve 360 Grad

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Gedrehter Winkel | 351.88 | ° | ≈ 360° | OK |
| Drehrate (10 % bis 90 % der Drehung) | 4.98 | °/s | ≥ 4.55 °/s (90 % von 5.06) | OK |
| Querneigung (Mittel zwischen 10 % und 90 %) | 28.11 | ° |  |  |
| Höhe in der Kurve (max. Abweichung) | 9.07 | ft | ≤ 20 ft | OK |
| IAS in der Kurve (max. Abweichung) | 2.66 | kt | ≤ 5 kt | OK |
| Schub: Spanne in der Kurve (1 s geglättet) | 10.14 | Punkte |  |  |
| Nach dem Kreis stabil auf Ausgangshöhe und -kurs | 1 |  | ja | OK |
| Haltephase: Höhe (max. Abweichung) | 12.97 | ft | ≤ 20 ft | OK |
| Querneigung (Maximum) | 28.34 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 3.01 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -0.61 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.94 … 1.23 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 304.42 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 108.29 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 112.66 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2557.74 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.47 | ° | ≤ 8° | OK |

## AP IAS-Sprung -10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.27 | s | ≤ 2 s | OK |
| IAS-Änderung -10 kt bis ±3 kt | 8.86 | s | ≤ 30 s | OK |
| Höhe bei IAS-Änderung (max. Abweichung) | 6.78 | ft | ≤ 30 ft | OK |
| Haltephase: IAS (max. Abweichung) | 0.57 | kt | ≤ 3 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 4.74 | ft | ≤ 20 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 2.31 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.42 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 3.19 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 1.41 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.97 … 1.04 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 142.63 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 99.86 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 108.3 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2465.57 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.45 | ° | ≤ 8° | OK |

## AP IAS-Sprung 10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.25 | s | ≤ 2 s | OK |
| IAS-Änderung +10 kt bis ±3 kt | 11.18 | s | ≤ 30 s | OK |
| Höhe bei IAS-Änderung (max. Abweichung) | 6.29 | ft | ≤ 30 ft | OK |
| Haltephase: IAS (max. Abweichung) | 1.04 | kt | ≤ 3 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 6.29 | ft | ≤ 20 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 6.88 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 1.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.66 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.78 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 0.3 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.97 … 1.03 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 118.93 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 99.87 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 111.04 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2639.51 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.45 | ° | ≤ 8° | OK |

## AP Zielwechsel im Manoever

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziele erreicht und stabil | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.74 | s | ≤ 2 s | OK |
| Vz: Vorzeichenwechsel im Manöver | 0.0 |  | 0 | OK |
| Höhen-Überschwingen | 1.47 | ft | ≤ 20 ft | OK |
| Kurs-Überschwingen | 0.23 | ° | ≤ 1.5° | OK |
| IAS in der Kurve (max. Abweichung) | 2.19 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 12.9 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.13 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.95 | kt | ≤ 3 kt | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 1.96 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.49 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 4.42 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 1.17 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.94 … 1.16 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 647.16 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 107.81 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 111.04 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2647.95 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.49 | ° | ≤ 8° | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
