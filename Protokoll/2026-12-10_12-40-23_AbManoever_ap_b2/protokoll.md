# Flugtest-Protokoll 2026-12-10_12-40-23

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Manoever (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-10_12-17-20_ap_b1`)
- Commit: `abdba68` (geänderte Dateien: 513)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20, "IasStart": 82}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | AP Segment 1 | 49.1 | 196.0 | 146.9 | ok |
| 2 | AP Segment 2 | 196.0 | 449.2 | 253.2 | ok |
| 3 | AP Segment 3 | 449.2 | 600.6 | 151.4 | ok |
| 4 | AP Engkurve 360 Grad | 600.7 | 726.1 | 125.4 | ok |
| 5 | AP IAS-Sprung -10 kt | 726.1 | 801.6 | 75.5 | ok |
| 6 | AP IAS-Sprung 10 kt | 801.6 | 855.9 | 54.2 | ok |
| 7 | AP Zielwechsel im Manoever | 855.9 | 1079.8 | 223.9 | ok |

## Gesamtergebnis: 113 Richtwerte erfüllt, 19 Abweichungen

- **AP Segment 1**: Steigrate konstant (Streuung, mittlere 50 %) = 6.44 % (Richtwert ≤ 5 %)
- **AP Segment 1**: Vz (Maximum, Betrag) = 1145.27 ft/min (Richtwert ≤ 1000)
- **AP Segment 2**: Steigrate konstant (Streuung, mittlere 50 %) = 10.93 % (Richtwert ≤ 5 %)
- **AP Segment 2**: Schub: Spanne in der Haltephase (1 s geglättet) = 5.08 Punkte (Richtwert ≤ 5)
- **AP Segment 2**: Schub: Richtungswechsel > 5 Punkte nach dem Abfangen = 3.0  (Richtwert ≤ 2)
- **AP Segment 2**: Vz (Maximum, Betrag) = 1045.62 ft/min (Richtwert ≤ 1000)
- **AP Segment 3**: Höhen-Überschwingen = 14.98 ft (Richtwert ≤ 10 ft)
- **AP Segment 3**: Steigrate konstant (Streuung, mittlere 50 %) = 14.08 % (Richtwert ≤ 5 %)
- **AP Segment 3**: Schub: Spanne in der Haltephase (1 s geglättet) = 12.53 Punkte (Richtwert ≤ 5)
- **AP Segment 3**: Lastvielfaches (Min … Max) = 0.82 … 1.25 g (Richtwert 0.8 … 1.25)
- **AP Segment 3**: Vz (Maximum, Betrag) = 1200.61 ft/min (Richtwert ≤ 1000)
- **AP Engkurve 360 Grad**: Höhe in der Kurve (max. Abweichung) = 30.63 ft (Richtwert ≤ 20 ft)
- **AP Engkurve 360 Grad**: Haltephase: Höhe (max. Abweichung) = 29.18 ft (Richtwert ≤ 20 ft)
- **AP IAS-Sprung -10 kt**: Schub: Spanne in der Haltephase (1 s geglättet) = 10.14 Punkte (Richtwert ≤ 5)
- **AP IAS-Sprung 10 kt**: Schub: Spanne in der Haltephase (1 s geglättet) = 9.99 Punkte (Richtwert ≤ 5)
- **AP IAS-Sprung 10 kt**: Schub: Richtungswechsel > 5 Punkte nach dem Abfangen = 3.0  (Richtwert ≤ 2)
- **AP Zielwechsel im Manoever**: IAS in der Kurve (max. Abweichung) = 5.24 kt (Richtwert ≤ 5 kt)
- **AP Zielwechsel im Manoever**: Haltephase: IAS (max. Abweichung) = 3.64 kt (Richtwert ≤ 3 kt)
- **AP Zielwechsel im Manoever**: Schub: Spanne in der Haltephase (1 s geglättet) = 10.03 Punkte (Richtwert ≤ 5)

**Es ist noch was zu verbessern.**


## AP Segment 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 1000 ft, +60° (Kurs 324°) |  |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.35 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 2.04 | ft | ≤ 10 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 92.16 | s | ≤ 159 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -700.43 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 6.44 | % | ≤ 5 % | ABWEICHUNG |
| Kurs-Überschwingen | 0.28 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 13.63 | s | ≤ 28 s (ωmax 7.3°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 4.15 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 3.94 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.15 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 0.42 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.24 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 45.32 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 1.57 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.1 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 5.38 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -1.97 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.82 … 1.20 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 1145.27 | ft/min | ≤ 1000 | ABWEICHUNG |
| IAS (Minimum) | 77.71 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 85.47 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2090.92 | 1/min | ≤ 2650 | OK |

## AP Segment 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 3000 ft, +120° (Kurs 84°) |  |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.39 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 7.23 | ft | ≤ 20 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 179.65 | s | ≤ 260 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | 696.39 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 10.93 | % | ≤ 5 % | ABWEICHUNG |
| Kurs-Überschwingen | 0.48 | ° | ≤ 1.2° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 21.66 | s | ≤ 37 s (ωmax 7.0°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 4.73 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 3.51 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.48 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.4 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.72 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 53.71 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 5.08 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 3.0 |  | ≤ 2 | ABWEICHUNG |
| Querneigung (Maximum) | 29.32 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 11.13 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 2.72 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.89 … 1.19 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 1045.62 | ft/min | ≤ 1000 | ABWEICHUNG |
| IAS (Minimum) | 72.61 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 83.4 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2577.29 | 1/min | ≤ 2650 | OK |

## AP Segment 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 2000 ft, +90° (Kurs 174°) |  |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.49 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 14.98 | ft | ≤ 10 ft | ABWEICHUNG |
| Höhenänderung bis stabil (±Toleranz) | 95.16 | s | ≤ 160 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -707.36 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 14.08 | % | ≤ 5 % | ABWEICHUNG |
| Kurs-Überschwingen | 0.8 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 1.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 19.27 | s | ≤ 33 s (ωmax 6.8°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 3.3 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 14.98 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.73 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 2.55 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.91 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 308.09 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 12.53 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 1.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.18 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 5.46 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -2.98 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.82 … 1.25 | g | 0.8 … 1.25 | ABWEICHUNG |
| Vz (Maximum, Betrag) | 1200.61 | ft/min | ≤ 1000 | ABWEICHUNG |
| IAS (Minimum) | 79.44 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 85.3 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2081.34 | 1/min | ≤ 2650 | OK |

## AP Engkurve 360 Grad

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Gedrehter Winkel | 352.69 | ° | ≈ 360° | OK |
| Drehrate (10 % bis 90 % der Drehung) | 6.55 | °/s | ≥ 6.20 °/s (90 % von 6.89) | OK |
| Querneigung (Mittel zwischen 10 % und 90 %) | 28.45 | ° |  |  |
| Höhe in der Kurve (max. Abweichung) | 30.63 | ft | ≤ 20 ft | ABWEICHUNG |
| IAS in der Kurve (max. Abweichung) | 2.51 | kt | ≤ 5 kt | OK |
| Schub: Spanne in der Kurve (1 s geglättet) | 14.27 | Punkte |  |  |
| Nach dem Kreis stabil auf Ausgangshöhe und -kurs | 1 |  | ja | OK |
| Haltephase: Höhe (max. Abweichung) | 29.18 | ft | ≤ 20 ft | ABWEICHUNG |
| Querneigung (Maximum) | 28.81 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 6.66 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 0.98 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.96 … 1.18 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 303.82 | ft/min | ≤ 1000 | OK |
| IAS (Minimum) | 78.88 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 85.84 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2200.78 | 1/min | ≤ 2650 | OK |

## AP IAS-Sprung -10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.22 | s | ≤ 2 s | OK |
| IAS-Änderung -10 kt bis ±3 kt | 10.21 | s | ≤ 30 s | OK |
| Höhe bei IAS-Änderung (max. Abweichung) | 20.29 | ft | ≤ 30 ft | OK |
| Haltephase: IAS (max. Abweichung) | 2.37 | kt | ≤ 3 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 7.8 | ft | ≤ 20 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 10.14 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 1.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.81 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 8.46 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 1.65 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.95 … 1.04 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 253.46 | ft/min | ≤ 1000 | OK |
| IAS (Minimum) | 69.85 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 85.34 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 1993.84 | 1/min | ≤ 2650 | OK |

## AP IAS-Sprung 10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.29 | s | ≤ 2 s | OK |
| IAS-Änderung +10 kt bis ±3 kt | 11.1 | s | ≤ 30 s | OK |
| Höhe bei IAS-Änderung (max. Abweichung) | 16.53 | ft | ≤ 30 ft | OK |
| Haltephase: IAS (max. Abweichung) | 1.6 | kt | ≤ 3 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 14.96 | ft | ≤ 20 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 9.99 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 3.0 |  | ≤ 2 | ABWEICHUNG |
| Querneigung (Maximum) | 0.34 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 6.63 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 2.7 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.94 … 1.08 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 273.6 | ft/min | ≤ 1000 | OK |
| IAS (Minimum) | 74.37 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 83.07 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2215.07 | 1/min | ≤ 2650 | OK |

## AP Zielwechsel im Manoever

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziele erreicht und stabil | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.37 | s | ≤ 2 s | OK |
| Vz: Vorzeichenwechsel im Manöver | 0.0 |  | 0 | OK |
| Höhen-Überschwingen | 5.21 | ft | ≤ 20 ft | OK |
| Kurs-Überschwingen | 0.21 | ° | ≤ 1.5° | OK |
| IAS in der Kurve (max. Abweichung) | 5.24 | kt | ≤ 5 kt | ABWEICHUNG |
| Haltephase: Höhe (max. Abweichung) | 5.55 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.21 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 3.64 | kt | ≤ 3 kt | ABWEICHUNG |
| Schub: Spanne in der Haltephase (1 s geglättet) | 10.03 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 29.4 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 11.33 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 3.49 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.92 … 1.19 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 974.24 | ft/min | ≤ 1000 | OK |
| IAS (Minimum) | 76.64 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 83.14 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2577.89 | 1/min | ≤ 2650 | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
