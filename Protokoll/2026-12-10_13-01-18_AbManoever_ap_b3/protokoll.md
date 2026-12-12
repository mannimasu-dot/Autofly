# Flugtest-Protokoll 2026-12-10_13-01-18

- Flugzeug: **C172SP G1000 Passengers**
- Status: **ok**
- Start ab: Manoever (Referenz: `C:\Users\manfr\source\repos\AutoFly\Protokoll\2026-12-10_12-40-23_AbManoever_ap_b2`)
- Commit: `abdba68` (geänderte Dateien: 514)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000, "RouteTimeoutSeconds": 1500, "ManoeuvreHoldSeconds": 20, "IasStart": 78}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | AP Segment 1 | 119.9 | 273.4 | 153.5 | ok |
| 2 | AP Segment 2 | 273.4 | 537.8 | 264.4 | ok |
| 3 | AP Segment 3 | 537.8 | 726.1 | 188.3 | ok |
| 4 | AP Engkurve 360 Grad | 726.1 | 923.2 | 197.1 | zeitueberschreitung |
| 5 | AP IAS-Sprung -10 kt | 923.2 | 977.5 | 54.3 | ok |
| 6 | AP IAS-Sprung 10 kt | 977.5 | 1067.0 | 89.4 | ok |
| 7 | AP Zielwechsel im Manoever | 1067.0 | 1311.8 | 244.8 | ok |

## Gesamtergebnis: 112 Richtwerte erfüllt, 20 Abweichungen

- **AP Segment 1**: Steigrate konstant (Streuung, mittlere 50 %) = 8.78 % (Richtwert ≤ 5 %)
- **AP Segment 2**: Steigrate konstant (Streuung, mittlere 50 %) = 19.35 % (Richtwert ≤ 5 %)
- **AP Segment 2**: Haltephase: IAS (max. Abweichung) = 3.51 kt (Richtwert ≤ 3 kt)
- **AP Segment 2**: Schub: Spanne in der Haltephase (1 s geglättet) = 16.38 Punkte (Richtwert ≤ 5)
- **AP Segment 3**: Höhen-Überschwingen = 17.13 ft (Richtwert ≤ 10 ft)
- **AP Segment 3**: Steigrate konstant (Streuung, mittlere 50 %) = 13.47 % (Richtwert ≤ 5 %)
- **AP Segment 3**: Haltephase: IAS (max. Abweichung) = 4.24 kt (Richtwert ≤ 3 kt)
- **AP Segment 3**: Schub: Spanne in der Haltephase (1 s geglättet) = 18.02 Punkte (Richtwert ≤ 5)
- **AP Segment 3**: Schub: Richtungswechsel > 5 Punkte nach dem Abfangen = 6.0  (Richtwert ≤ 2)
- **AP Segment 3**: Vz (Maximum, Betrag) = 1055.71 ft/min (Richtwert ≤ 1000)
- **AP Engkurve 360 Grad**: Nach dem Kreis stabil auf Ausgangshöhe und -kurs = 0  (Richtwert ja)
- **AP IAS-Sprung -10 kt**: Höhe bei IAS-Änderung (max. Abweichung) = 78.6 ft (Richtwert ≤ 30 ft)
- **AP IAS-Sprung -10 kt**: Haltephase: Höhe (max. Abweichung) = 78.6 ft (Richtwert ≤ 20 ft)
- **AP IAS-Sprung -10 kt**: Schub: Spanne in der Haltephase (1 s geglättet) = 10.93 Punkte (Richtwert ≤ 5)
- **AP IAS-Sprung 10 kt**: IAS-Änderung +10 kt bis ±3 kt = 45.4 s (Richtwert ≤ 30 s)
- **AP IAS-Sprung 10 kt**: Höhe bei IAS-Änderung (max. Abweichung) = 92.21 ft (Richtwert ≤ 30 ft)
- **AP IAS-Sprung 10 kt**: Haltephase: Höhe (max. Abweichung) = 92.21 ft (Richtwert ≤ 20 ft)
- **AP IAS-Sprung 10 kt**: Schub: Spanne in der Haltephase (1 s geglättet) = 9.68 Punkte (Richtwert ≤ 5)
- **AP IAS-Sprung 10 kt**: Schub: Richtungswechsel > 5 Punkte nach dem Abfangen = 4.0  (Richtwert ≤ 2)
- **AP Zielwechsel im Manoever**: Schub: Spanne in der Haltephase (1 s geglättet) = 11.36 Punkte (Richtwert ≤ 5)

**Es ist noch was zu verbessern.**


## AP Segment 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 1000 ft, +60° (Kurs 324°) |  |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.45 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 6.41 | ft | ≤ 10 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 97.06 | s | ≤ 160 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -678.97 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 8.78 | % | ≤ 5 % | ABWEICHUNG |
| Kurs-Überschwingen | 0.39 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 13.79 | s | ≤ 28 s (ωmax 7.3°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 1.89 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 3.64 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.28 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 0.99 | kt | ≤ 3 kt | OK |
| Haltephase: Querneigung (max.) | 0.39 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 71.65 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 1.79 | Punkte | ≤ 5 | OK |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 28.17 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 5.8 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -0.9 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.86 … 1.18 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 960.19 | ft/min | ≤ 1000 | OK |
| IAS (Minimum) | 75.77 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 81.4 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2025.13 | 1/min | ≤ 2650 | OK |

## AP Segment 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 3000 ft, +120° (Kurs 84°) |  |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.43 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 11.36 | ft | ≤ 20 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 208.94 | s | ≤ 260 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | 602.62 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 19.35 | % | ≤ 5 % | ABWEICHUNG |
| Kurs-Überschwingen | 0.24 | ° | ≤ 1.2° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 21.37 | s | ≤ 36 s (ωmax 7.4°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 3.25 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 11.36 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.24 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 3.51 | kt | ≤ 3 kt | ABWEICHUNG |
| Haltephase: Querneigung (max.) | 0.33 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 136.91 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 16.38 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 2.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 29.34 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 10.61 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 2.4 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.92 … 1.13 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 804.14 | ft/min | ≤ 1000 | OK |
| IAS (Minimum) | 74.32 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 81.51 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2563.97 | 1/min | ≤ 2650 | OK |

## AP Segment 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 2000 ft, +90° (Kurs 174°) |  |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.41 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 17.13 | ft | ≤ 10 ft | ABWEICHUNG |
| Höhenänderung bis stabil (±Toleranz) | 102.2 | s | ≤ 160 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -721.43 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 13.47 | % | ≤ 5 % | ABWEICHUNG |
| Kurs-Überschwingen | 0.45 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 19.03 | s | ≤ 33 s (ωmax 6.8°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 4.93 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 17.13 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.33 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 4.24 | kt | ≤ 3 kt | ABWEICHUNG |
| Haltephase: Querneigung (max.) | 0.49 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 274.14 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 18.02 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 6.0 |  | ≤ 2 | ABWEICHUNG |
| Querneigung (Maximum) | 28.2 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 8.38 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | -2.05 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.86 … 1.24 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 1055.71 | ft/min | ≤ 1000 | ABWEICHUNG |
| IAS (Minimum) | 71.39 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 82.93 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2372.84 | 1/min | ≤ 2650 | OK |

## AP Engkurve 360 Grad

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Gedrehter Winkel | 353.11 | ° | ≈ 360° | OK |
| Drehrate (10 % bis 90 % der Drehung) | 6.83 | °/s | ≥ 6.53 °/s (90 % von 7.26) | OK |
| Querneigung (Mittel zwischen 10 % und 90 %) | 28.6 | ° |  |  |
| Höhe in der Kurve (max. Abweichung) | 18.29 | ft | ≤ 20 ft | OK |
| IAS in der Kurve (max. Abweichung) | 2.36 | kt | ≤ 5 kt | OK |
| Schub: Spanne in der Kurve (1 s geglättet) | 9.3 | Punkte |  |  |
| Nach dem Kreis stabil auf Ausgangshöhe und -kurs | 0 |  | ja | ABWEICHUNG |
| Haltephase: Höhe (max. Abweichung) | 11.58 | ft | ≤ 20 ft | OK |
| Querneigung (Maximum) | 28.88 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 7.68 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 2.56 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.93 … 1.18 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 332.07 | ft/min | ≤ 1000 | OK |
| IAS (Minimum) | 75.25 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 80.9 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2249.62 | 1/min | ≤ 2650 | OK |

## AP IAS-Sprung -10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.27 | s | ≤ 2 s | OK |
| IAS-Änderung -10 kt bis ±3 kt | 12.08 | s | ≤ 30 s | OK |
| Höhe bei IAS-Änderung (max. Abweichung) | 78.6 | ft | ≤ 30 ft | ABWEICHUNG |
| Haltephase: IAS (max. Abweichung) | 2.04 | kt | ≤ 3 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 78.6 | ft | ≤ 20 ft | ABWEICHUNG |
| Schub: Spanne in der Haltephase (1 s geglättet) | 10.93 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.52 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 7.9 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 2.12 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.93 … 1.08 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 395.3 | ft/min | ≤ 1000 | OK |
| IAS (Minimum) | 65.96 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 77.61 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 1992.81 | 1/min | ≤ 2650 | OK |

## AP IAS-Sprung 10 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.24 | s | ≤ 2 s | OK |
| IAS-Änderung +10 kt bis ±3 kt | 45.4 | s | ≤ 30 s | ABWEICHUNG |
| Höhe bei IAS-Änderung (max. Abweichung) | 92.21 | ft | ≤ 30 ft | ABWEICHUNG |
| Haltephase: IAS (max. Abweichung) | 1.48 | kt | ≤ 3 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 92.21 | ft | ≤ 20 ft | ABWEICHUNG |
| Schub: Spanne in der Haltephase (1 s geglättet) | 9.68 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 4.0 |  | ≤ 2 | ABWEICHUNG |
| Querneigung (Maximum) | 0.74 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 8.79 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 1.45 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.93 … 1.06 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 476.03 | ft/min | ≤ 1000 | OK |
| IAS (Minimum) | 65.91 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 82.39 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2370.59 | 1/min | ≤ 2650 | OK |

## AP Zielwechsel im Manoever

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziele erreicht und stabil | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.31 | s | ≤ 2 s | OK |
| Vz: Vorzeichenwechsel im Manöver | 0.0 |  | 0 | OK |
| Höhen-Überschwingen | 8.37 | ft | ≤ 20 ft | OK |
| Kurs-Überschwingen | 0.31 | ° | ≤ 1.5° | OK |
| IAS in der Kurve (max. Abweichung) | 3.36 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 12.32 | ft | ≤ 20 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.16 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 2.3 | kt | ≤ 3 kt | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 11.36 | Punkte | ≤ 5 | ABWEICHUNG |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 29.31 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 10.04 | ° | ≤ 12° | OK |
| Nicklage Nase tief (Minimum) | 3.63 | ° | ≥ -8° | OK |
| Lastvielfaches (Min … Max) | 0.92 … 1.15 | g | 0.8 … 1.25 | OK |
| Vz (Maximum, Betrag) | 809.43 | ft/min | ≤ 1000 | OK |
| IAS (Minimum) | 74.64 | kt | ≥ 62.4 | OK |
| IAS (Maximum) | 79.84 | kt | ≤ 158 | OK |
| Drehzahl (Maximum) | 2557.76 | 1/min | ≤ 2650 | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
