# Flugtest-Protokoll 2026-12-10_14-01-02

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Manoever (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-10_13-38-45_AbManoever_ap_b4`)
- Commit: `abdba68` (geänderte Dateien: 516)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20, "IasStart": 110}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | AP Segment 1 | 482.7 | 597.9 | 115.2 | ok |
| 2 | AP Segment 2 | 597.9 | 937.5 | 339.6 | ok |
| 3 | AP Segment 3 | 937.5 | 1095.7 | 158.2 | ok |
| 4 | AP Engkurve 360 Grad | 1095.7 | 1216.8 | 121.1 | ok |
| 5 | AP IAS-Sprung -10 kt | 1216.8 | 1272.1 | 55.3 | ok |
| 6 | AP IAS-Sprung 10 kt | 1272.2 | 1344.5 | 72.4 | ok |
| 7 | AP Zielwechsel im Manoever | 1344.6 | 1744.3 | 399.8 | ok |

## Gesamtergebnis: 125 Richtwerte erfüllt, 14 Abweichungen

- **AP Segment 1**: Steigrate konstant (Streuung, mittlere 50 %) = 8.16 % (Richtwert ≤ 5 %)
- **AP Segment 1**: IAS in der Kurve (max. Abweichung) = 6.36 kt (Richtwert ≤ 5 kt)
- **AP Segment 1**: Lastvielfaches (Min … Max) = 0.79 … 1.20 g (Richtwert 0.8 … 1.25)
- **AP Segment 1**: Vz (Maximum, Betrag) = 1563.78 ft/min (Richtwert ≤ 1300)
- **AP Segment 2**: Steigrate konstant (Streuung, mittlere 50 %) = 24.87 % (Richtwert ≤ 5 %)
- **AP Segment 2**: Drehzahl (Maximum) = 2657.02 1/min (Richtwert ≤ 2650)
- **AP Segment 3**: Steigrate konstant (Streuung, mittlere 50 %) = 12.08 % (Richtwert ≤ 5 %)
- **AP Segment 3**: IAS in der Kurve (max. Abweichung) = 7.31 kt (Richtwert ≤ 5 kt)
- **AP Segment 3**: Haltephase: IAS (max. Abweichung) = 3.28 kt (Richtwert ≤ 3 kt)
- **AP Segment 3**: Schub: Spanne in der Haltephase (1 s geglättet) = 6.98 Punkte (Richtwert ≤ 5)
- **AP Segment 3**: Vz (Maximum, Betrag) = 1596.89 ft/min (Richtwert ≤ 1300)
- **AP Segment 3**: Drehzahl (Maximum) = 2651.35 1/min (Richtwert ≤ 2650)
- **AP IAS-Sprung 10 kt**: Schub: Spanne in der Haltephase (1 s geglättet) = 5.64 Punkte (Richtwert ≤ 5)
- **AP Zielwechsel im Manoever**: Drehzahl (Maximum) = 2651.18 1/min (Richtwert ≤ 2650)

**Es ist noch was zu verbessern.**


## AP Segment 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 1000 ft, +60° (Kurs 324°) |  |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.74 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 2.69 | ft | ≤ 10 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 61.85 | s | ≤ 210 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -1386.27 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 8.16 | % | ≤ 5 % | ABWEICHUNG |
| Steigrate: Streuung um den linearen Trend (nur Information) | 7.66 | % |  |  |
| Kurs-Überschwingen | 0.34 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 15.72 | s | ≤ 32 s (ωmax 5.2°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 6.36 | kt | ≤ 5 kt | ABWEICHUNG |
| Haltephase: Höhe (max. Abweichung) | 5.54 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.25 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.64 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.53 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 107.85 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 2.02 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 27.78 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 1.95 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -6.05 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.79 … 1.20 | g | 0.8 … 1.25 | ABWEICHUNG |
| Vz (Maximum, Betrag) | 1563.78 | ft/min | ≤ 1300 | ABWEICHUNG |
| IAS (Minimum) | 103.51 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 113.43 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2500.98 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.91 | ° | ≤ 8° | OK |

## AP Segment 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 3000 ft, +120° (Kurs 84°) |  |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.75 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 0.0 | ft | ≤ 20 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 297.1 | s | ≤ 360 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | 446.34 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 24.87 | % | ≤ 5 % | ABWEICHUNG |
| Steigrate: Streuung um den linearen Trend (nur Information) | 24.84 | % |  |  |
| Kurs-Überschwingen | 0.23 | ° | ≤ 1.2° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 26.7 | s | ≤ 43 s (ωmax 5.2°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 2.89 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 8.85 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.13 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 2.88 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.26 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 65.25 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 2.19 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.62 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 5.03 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 1.07 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.92 … 1.16 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 687.87 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 107.11 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 110.74 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2657.02 | 1/min | ≤ 2650 | ABWEICHUNG |
| Anstellwinkel (Maximum) | 2.44 | ° | ≤ 8° | OK |

## AP Segment 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 2000 ft, +90° (Kurs 174°) |  |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.76 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 8.47 | ft | ≤ 10 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 69.97 | s | ≤ 210 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -1304.66 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 12.08 | % | ≤ 5 % | ABWEICHUNG |
| Steigrate: Streuung um den linearen Trend (nur Information) | 3.17 | % |  |  |
| Kurs-Überschwingen | 0.4 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 21.77 | s | ≤ 37 s (ωmax 5.2°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 7.31 | kt | ≤ 5 kt | ABWEICHUNG |
| Haltephase: Höhe (max. Abweichung) | 9.45 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.3 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 3.28 | kt | ≤ 3 kt | ABWEICHUNG |
| Haltephase: Querneigung (max.) | 0.52 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 224.13 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 6.98 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 2.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 27.87 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 3.61 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -6.28 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.84 … 1.22 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 1596.89 | ft/min | ≤ 1300 | ABWEICHUNG |
| IAS (Minimum) | 90.05 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 115.07 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2651.35 | 1/min | ≤ 2650 | ABWEICHUNG |
| Anstellwinkel (Maximum) | 3.74 | ° | ≤ 8° | OK |

## AP Engkurve 360 Grad

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Gedrehter Winkel | 352.46 | ° | ≈ 360° | OK |
| Drehrate (10 % bis 90 % der Drehung) | 4.97 | °/s | ≥ 4.52 °/s (90 % von 5.02) | OK |
| Querneigung (Mittel zwischen 10 % und 90 %) | 28.09 | ° |  |  |
| Höhe in der Kurve (max. Abweichung) | 15.43 | ft | ≤ 20 ft | OK |
| IAS in der Kurve (max. Abweichung) | 4.54 | kt | ≤ 5 kt | OK |
| Schub: Spanne in der Kurve (1 s geglättet) | 14.09 | Punkte |  |  |
| Nach dem Kreis stabil auf Ausgangshöhe und -kurs | 1 |  | ja | OK |
| Haltephase: Höhe (max. Abweichung) | 11.95 | ft | ≤ 20 ft | OK |
| Querneigung (Maximum) | 28.4 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 3.69 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -0.36 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.93 … 1.21 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 322.44 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 106.57 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 114.54 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2570.89 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.42 | ° | ≤ 8° | OK |

## AP IAS-Sprung -10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.23 | s | ≤ 2 s | OK |
| IAS-Änderung -10 kt bis ±3 kt | 9.39 | s | ≤ 30 s | OK |
| Höhe bei IAS-Änderung (max. Abweichung) | 17.19 | ft | ≤ 30 ft | OK |
| Haltephase: IAS (max. Abweichung) | 0.77 | kt | ≤ 3 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 7.64 | ft | ≤ 20 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 2.46 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.43 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 3.22 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -0.13 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.96 … 1.04 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 261.46 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 99.26 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 110.67 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2417.36 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.63 | ° | ≤ 8° | OK |

## AP IAS-Sprung 10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.27 | s | ≤ 2 s | OK |
| IAS-Änderung +10 kt bis ±3 kt | 11.88 | s | ≤ 30 s | OK |
| Höhe bei IAS-Änderung (max. Abweichung) | 10.99 | ft | ≤ 30 ft | OK |
| Haltephase: IAS (max. Abweichung) | 1.68 | kt | ≤ 3 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 10.6 | ft | ≤ 20 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 5.64 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 1.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.71 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.91 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -0.59 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.95 … 1.05 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 259.99 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 100.58 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 111.68 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2584.71 | 1/min | ≤ 2650 | OK |
| Anstellwinkel (Maximum) | 2.46 | ° | ≤ 8° | OK |

## AP Zielwechsel im Manoever

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziele erreicht und stabil | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.75 | s | ≤ 2 s | OK |
| Vz: Vorzeichenwechsel im Manöver | 0.0 |  | 0 | OK |
| Höhen-Überschwingen | 3.34 | ft | ≤ 20 ft | OK |
| Kurs-Überschwingen | 0.72 | ° | ≤ 1.5° | OK |
| IAS in der Kurve (max. Abweichung) | 4.68 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 5.46 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.19 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.54 | kt | ≤ 3 kt | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 1.79 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.58 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 5.24 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 0.68 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.94 … 1.16 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 614.01 | ft/min | ≤ 1300 | OK |
| IAS (Minimum) | 105.32 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 110.87 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2651.18 | 1/min | ≤ 2650 | ABWEICHUNG |
| Anstellwinkel (Maximum) | 2.66 | ° | ≤ 8° | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
