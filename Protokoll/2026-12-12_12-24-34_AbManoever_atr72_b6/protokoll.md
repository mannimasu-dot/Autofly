# Flugtest-Protokoll 2026-12-12_12-24-34

- Flugzeug: **ATR 72-600 Highline 01**
- Status: **ok**
- Start ab: Manoever (Referenz: `C:\Users\manfr\AppData\Local\Temp\ref_atr72`)
- Commit: `bd22d19` (geänderte Dateien: 222)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 2000, "SideMeters": 8000, "ClickAutoThrottle": false, "StartAltitudeFeet": 3000, "Grossflugzeug": true, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2234, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 8000, "RouteTimeoutSeconds": 1200, "ManoeuvreHoldSeconds": 20, "IasStart": 210}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | AP Segment 1 | 73.1 | 222.3 | 149.2 | ok |
| 2 | AP Segment 2 | 222.3 | 631.7 | 409.4 | ok |
| 3 | AP Segment 3 | 631.7 | 1292.3 | 660.5 | ok |
| 4 | AP Segment 4 | 1292.3 | 1528.2 | 236.0 | ok |
| 5 | AP Engkurve 360 Grad | 1528.2 | 1795.2 | 267.0 | ok |
| 6 | AP IAS-Sprung -20 kt | 1795.3 | 1947.8 | 152.5 | zeitueberschreitung |
| 7 | AP IAS-Sprung 20 kt | 1947.8 | 2092.8 | 145.1 | ok |
| 8 | AP Zielwechsel im Manoever | 2092.8 | 2269.7 | 176.9 | ok |

## Gesamtergebnis: 117 Richtwerte erfüllt, 18 Abweichungen

- **AP Segment 1**: Höhe in der Kurve nach dem Abfangen (max. Abweichung) = 85.41 ft (Richtwert ≤ 50 ft)
- **AP Segment 1**: Lastvielfaches (Min … Max) = 0.97 … 1.16 g (Richtwert 0.85 … 1.15)
- **AP Segment 2**: Lastvielfaches (Min … Max) = 0.95 … 1.19 g (Richtwert 0.85 … 1.15)
- **AP Segment 3**: Höhenänderung bis stabil (±Toleranz) = 605.36 s (Richtwert ≤ 570 s)
- **AP Segment 3**: Kurs-Überschwingen = 180.0 ° (Richtwert ≤ 1.5°)
- **AP Segment 3**: Kurs: Nulldurchgänge = 2.0  (Richtwert ≤ 1)
- **AP Segment 3**: Haltephase: IAS (max. Abweichung) = 13.3 kt (Richtwert ≤ 5 kt)
- **AP Segment 3**: Lastvielfaches (Min … Max) = 0.90 … 1.18 g (Richtwert 0.85 … 1.15)
- **AP Segment 4**: IAS in der Kurve (max. Abweichung) = 14.44 kt (Richtwert ≤ 10 kt)
- **AP Segment 4**: Lastvielfaches (Min … Max) = 0.97 … 1.16 g (Richtwert 0.85 … 1.15)
- **AP Engkurve 360 Grad**: Höhe in der Kurve (max. Abweichung) = 52.96 ft (Richtwert ≤ 50 ft)
- **AP Engkurve 360 Grad**: Lastvielfaches (Min … Max) = 0.96 … 1.16 g (Richtwert 0.85 … 1.15)
- **AP IAS-Sprung -20 kt**: Reaktion auf Zielwechsel (erste Stellbewegung) = 8.81 s (Richtwert ≤ 2 s)
- **AP IAS-Sprung -20 kt**: IAS-Änderung -20 kt bis ±5 kt = 116.1 s (Richtwert ≤ 60 s)
- **AP IAS-Sprung 20 kt**: Reaktion auf Zielwechsel (erste Stellbewegung) = 9.0 s (Richtwert ≤ 2 s)
- **AP IAS-Sprung 20 kt**: IAS-Änderung +20 kt bis ±5 kt = 80.66 s (Richtwert ≤ 60 s)
- **AP Zielwechsel im Manoever**: Haltephase: IAS (max. Abweichung) = 13.39 kt (Richtwert ≤ 5 kt)
- **AP Zielwechsel im Manoever**: Lastvielfaches (Min … Max) = 0.91 … 1.16 g (Richtwert 0.85 … 1.15)

**Es ist noch was zu verbessern.**


## AP Segment 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 3000 ft, +60° (Kurs 324°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 91.77 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.85 | s | ≤ 2 s | OK |
| Kurs-Überschwingen | 0.33 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 33.44 | s | ≤ 47 s (ωmax 2.2°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 9.31 | kt | ≤ 10 kt | OK |
| Höhe in der Kurve nach dem Abfangen (max. Abweichung) | 85.41 | ft | ≤ 50 ft | ABWEICHUNG |
| Haltephase: Höhe (max. Abweichung) | 18.52 | ft | ≤ 50 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.2 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.43 | kt | ≤ 5 kt | OK |
| Haltephase: Querneigung (max.) | 0.46 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 173.99 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 0.4 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 25.22 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.26 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | -0.25 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.97 … 1.16 | g | 0.85 … 1.15 | ABWEICHUNG |
| Vz (Maximum, Betrag) | 515.8 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 219.31 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 1.57 | ° | ≤ 12° | OK |

## AP Segment 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 9500 ft, +120° (Kurs 84°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 33.85 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.82 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 0.63 | ft | ≤ 50 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 285.06 | s | ≤ 450 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | 1662.5 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 7.59 | % | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Steigrate: Streuung um den linearen Trend (nur Information) | 3.5 | % |  |  |
| Kurs-Überschwingen | 0.11 | ° | ≤ 1.2° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 58.9 | s | ≤ 72 s (ωmax 2.3°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 3.97 | kt | ≤ 10 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 7.42 | ft | ≤ 50 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.02 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.82 | kt | ≤ 5 kt | OK |
| Haltephase: Querneigung (max.) | 0.06 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 30.77 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 0.69 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 25.27 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 6.56 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | 0.88 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.95 … 1.19 | g | 0.85 … 1.15 | ABWEICHUNG |
| Vz (Maximum, Betrag) | 2003.46 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 214.88 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 1.95 | ° | ≤ 12° | OK |

## AP Segment 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 1000 ft, +180° (Kurs 264°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 62.23 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.82 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 1.49 | ft | ≤ 50 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 605.36 | s | ≤ 570 s | ABWEICHUNG |
| Steigrate im mittleren Teil (Mittelwert) | -884.83 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 8.45 | % | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Steigrate: Streuung um den linearen Trend (nur Information) | 6.79 | % |  |  |
| Kurs-Überschwingen | 180.0 | ° | ≤ 1.5° | ABWEICHUNG |
| Kurs: Nulldurchgänge | 2.0 |  | ≤ 1 | ABWEICHUNG |
| Kursänderung bis stabil (±1,5°) | 92.6 | s | ≤ 106 s (ωmax 2.1°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 5.45 | kt | ≤ 10 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 23.98 | ft | ≤ 50 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.08 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 13.3 | kt | ≤ 5 kt | ABWEICHUNG |
| Haltephase: Querneigung (max.) | 0.24 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 66.85 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 7.72 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 1.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 25.04 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 1.35 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | -2.69 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.90 … 1.18 | g | 0.85 … 1.15 | ABWEICHUNG |
| Vz (Maximum, Betrag) | 1719.15 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 223.3 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 1.84 | ° | ≤ 12° | OK |

## AP Segment 4

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 2000 ft, -90° (Kurs 174°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 83.02 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.88 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 8.38 | ft | ≤ 25 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 88.73 | s | ≤ 120 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | 2045.73 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 10.71 | % | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Steigrate: Streuung um den linearen Trend (nur Information) | 10.56 | % |  |  |
| Kurs-Überschwingen | 0.25 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 46.75 | s | ≤ 60 s (ωmax 2.2°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 14.44 | kt | ≤ 10 kt | ABWEICHUNG |
| Haltephase: Höhe (max. Abweichung) | 9.26 | ft | ≤ 50 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.21 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 0.49 | kt | ≤ 5 kt | OK |
| Haltephase: Querneigung (max.) | 0.43 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 163.57 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 0.2 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 25.48 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 7.18 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | 0.61 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.97 … 1.16 | g | 0.85 … 1.15 | ABWEICHUNG |
| Vz (Maximum, Betrag) | 2326.56 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 224.9 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 1.74 | ° | ≤ 12° | OK |

## AP Engkurve 360 Grad

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Gedrehter Winkel | 351.21 | ° | ≈ 360° | OK |
| Drehrate (10 % bis 90 % der Drehung) | 2.3 | °/s | ≥ 2.11 °/s (90 % von 2.34) | OK |
| Querneigung (Mittel zwischen 10 % und 90 %) | 25.05 | ° |  |  |
| Höhe in der Kurve (max. Abweichung) | 52.96 | ft | ≤ 50 ft | ABWEICHUNG |
| IAS in der Kurve (max. Abweichung) | 4.68 | kt | ≤ 10 kt | OK |
| Schub: Spanne in der Kurve (1 s geglättet) | 3.33 | Punkte |  |  |
| Nach dem Kreis stabil auf Ausgangshöhe und -kurs | 1 |  | ja | OK |
| Haltephase: Höhe (max. Abweichung) | 17.13 | ft | ≤ 50 ft | OK |
| Querneigung (Maximum) | 25.2 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.47 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | 0.32 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.96 … 1.16 | g | 0.85 … 1.15 | ABWEICHUNG |
| Vz (Maximum, Betrag) | 339.37 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 214.68 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 1.91 | ° | ≤ 12° | OK |

## AP IAS-Sprung -20 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 8.81 | s | ≤ 2 s | ABWEICHUNG |
| IAS-Änderung -20 kt bis ±5 kt | 116.1 | s | ≤ 60 s | ABWEICHUNG |
| Höhe bei IAS-Änderung (max. Abweichung) | 43.52 | ft | ≤ 60 ft | OK |
| Haltephase: IAS (max. Abweichung) | 2.99 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 29.27 | ft | ≤ 50 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 1.52 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.85 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.76 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | 1.34 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.97 … 1.03 | g | 0.85 … 1.15 | OK |
| Vz (Maximum, Betrag) | 165.96 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 210.52 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 2.77 | ° | ≤ 12° | OK |

## AP IAS-Sprung 20 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 9.0 | s | ≤ 2 s | ABWEICHUNG |
| IAS-Änderung +20 kt bis ±5 kt | 80.66 | s | ≤ 60 s | ABWEICHUNG |
| Höhe bei IAS-Änderung (max. Abweichung) | 25.57 | ft | ≤ 60 ft | OK |
| Haltephase: IAS (max. Abweichung) | 1.17 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 15.85 | ft | ≤ 50 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 0.68 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.71 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 1.87 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | 0.67 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.97 … 1.03 | g | 0.85 … 1.15 | OK |
| Vz (Maximum, Betrag) | 177.78 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 216.4 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 2.17 | ° | ≤ 12° | OK |

## AP Zielwechsel im Manoever

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziele erreicht und stabil | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.87 | s | ≤ 2 s | OK |
| Vz: Vorzeichenwechsel im Manöver | 0.0 |  | 0 | OK |
| Höhen-Überschwingen | 9.57 | ft | ≤ 25 ft | OK |
| Kurs-Überschwingen | 0.14 | ° | ≤ 1.5° | OK |
| IAS in der Kurve (max. Abweichung) | 4.82 | kt | ≤ 10 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 18.17 | ft | ≤ 50 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.08 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 13.39 | kt | ≤ 5 kt | ABWEICHUNG |
| Schub: Spanne in der Haltephase (1 s geglättet) | 6.39 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 1.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 25.34 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 6.8 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | 0.04 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.91 … 1.16 | g | 0.85 … 1.15 | ABWEICHUNG |
| Vz (Maximum, Betrag) | 2119.07 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 229.06 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 1.91 | ° | ≤ 12° | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
