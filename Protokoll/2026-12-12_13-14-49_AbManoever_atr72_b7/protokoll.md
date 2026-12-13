# Flugtest-Protokoll 2026-12-12_13-14-49

- Flugzeug: **ATR 72-600 Highline 01**
- Status: **ok**
- Start ab: Manoever (Referenz: `C:\Users\manfr\AppData\Local\Temp\ref_atr72`)
- Commit: `bd22d19` (geänderte Dateien: 215)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 2000, "SideMeters": 8000, "ClickAutoThrottle": false, "StartAltitudeFeet": 3000, "Grossflugzeug": true, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2234, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 8000, "RouteTimeoutSeconds": 1200, "ManoeuvreHoldSeconds": 20, "IasStart": 210}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | AP Segment 1 | 59.6 | 167.0 | 107.4 | ok |
| 2 | AP Segment 2 | 167.0 | 508.2 | 341.2 | ok |
| 3 | AP Segment 3 | 508.2 | 1233.1 | 724.9 | ok |
| 4 | AP Segment 4 | 1233.1 | 1488.3 | 255.1 | ok |
| 5 | AP Engkurve 360 Grad | 1488.3 | 1723.7 | 235.4 | ok |
| 6 | AP IAS-Sprung -20 kt | 1723.7 | 1838.3 | 114.7 | ok |
| 7 | AP IAS-Sprung 20 kt | 1838.4 | 1966.0 | 127.6 | ok |
| 8 | AP Zielwechsel im Manoever | 1966.0 | 2147.2 | 181.1 | ok |

## Gesamtergebnis: 128 Richtwerte erfüllt, 7 Abweichungen

- **AP Segment 3**: Höhenänderung bis stabil (±Toleranz) = 609.22 s (Richtwert ≤ 570 s)
- **AP Segment 3**: Lastvielfaches (Min … Max) = 0.90 … 1.18 g (Richtwert 0.85 … 1.15)
- **AP Segment 4**: IAS in der Kurve (max. Abweichung) = 12.64 kt (Richtwert ≤ 10 kt)
- **AP IAS-Sprung -20 kt**: Reaktion auf Zielwechsel (erste Stellbewegung) = 12.34 s (Richtwert ≤ 2 s)
- **AP IAS-Sprung 20 kt**: Reaktion auf Zielwechsel (erste Stellbewegung) = 12.3 s (Richtwert ≤ 2 s)
- **AP Zielwechsel im Manoever**: IAS in der Kurve (max. Abweichung) = 10.04 kt (Richtwert ≤ 10 kt)
- **AP Zielwechsel im Manoever**: Lastvielfaches (Min … Max) = 0.97 … 1.15 g (Richtwert 0.85 … 1.15)

**Es ist noch was zu verbessern.**


## AP Segment 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 3000 ft, +60° (Kurs 324°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 87.46 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.81 | s | ≤ 2 s | OK |
| Kurs-Überschwingen | 0.11 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 34.32 | s | ≤ 49 s (ωmax 2.1°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 6.46 | kt | ≤ 10 kt | OK |
| Höhe in der Kurve nach dem Abfangen (max. Abweichung) | 43.9 | ft | ≤ 50 ft | OK |
| Haltephase: Höhe (max. Abweichung) | 30.13 | ft | ≤ 50 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.13 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 3.31 | kt | ≤ 5 kt | OK |
| Haltephase: Querneigung (max.) | 0.34 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 205.94 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 1.43 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 22.2 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.69 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | 0.45 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.97 … 1.11 | g | 0.85 … 1.15 | OK |
| Vz (Maximum, Betrag) | 275.31 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 208.92 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 2.04 | ° | ≤ 12° | OK |

## AP Segment 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 9500 ft, +120° (Kurs 84°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 31.5 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.85 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 0.0 | ft | ≤ 50 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 287.41 | s | ≤ 451 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | 1667.55 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 7.75 | % | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Steigrate: Streuung um den linearen Trend (nur Information) | 3.03 | % |  |  |
| Kurs-Überschwingen | 0.05 | ° | ≤ 1.2° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 64.94 | s | ≤ 79 s (ωmax 2.0°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 4.97 | kt | ≤ 10 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 11.71 | ft | ≤ 50 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.05 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.39 | kt | ≤ 5 kt | OK |
| Haltephase: Querneigung (max.) | 0.11 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 44.18 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 0.25 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 22.26 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 6.28 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | 1.26 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.95 … 1.14 | g | 0.85 … 1.15 | OK |
| Vz (Maximum, Betrag) | 2010.99 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 216.42 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 1.93 | ° | ≤ 12° | OK |

## AP Segment 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 1000 ft, +180° (Kurs 264°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 49.8 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.81 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 6.48 | ft | ≤ 50 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 609.22 | s | ≤ 570 s | ABWEICHUNG |
| Steigrate im mittleren Teil (Mittelwert) | -886.02 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 6.92 | % | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Steigrate: Streuung um den linearen Trend (nur Information) | 4.24 | % |  |  |
| Kurs-Überschwingen | 0.18 | ° | ≤ 1.5° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 104.53 | s | ≤ 119 s (ωmax 1.8°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 7.13 | kt | ≤ 10 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 6.48 | ft | ≤ 50 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.04 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 2.87 | kt | ≤ 5 kt | OK |
| Haltephase: Querneigung (max.) | 0.13 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 44.52 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 0.86 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 22.07 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 1.48 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | -2.19 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.90 … 1.18 | g | 0.85 … 1.15 | ABWEICHUNG |
| Vz (Maximum, Betrag) | 1498.57 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 217.13 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 1.76 | ° | ≤ 12° | OK |

## AP Segment 4

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 2000 ft, -90° (Kurs 174°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 75.12 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.82 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 14.7 | ft | ≤ 25 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 101.44 | s | ≤ 120 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | 1481.72 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 24.23 | % | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Steigrate: Streuung um den linearen Trend (nur Information) | 12.09 | % |  |  |
| Kurs-Überschwingen | 0.22 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 49.57 | s | ≤ 63 s (ωmax 2.1°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 12.64 | kt | ≤ 10 kt | ABWEICHUNG |
| Haltephase: Höhe (max. Abweichung) | 10.52 | ft | ≤ 50 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.2 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 3.05 | kt | ≤ 5 kt | OK |
| Haltephase: Querneigung (max.) | 0.47 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 77.32 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 0.98 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 22.42 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 6.56 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | 0.12 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.95 … 1.13 | g | 0.85 … 1.15 | OK |
| Vz (Maximum, Betrag) | 1913.83 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 227.35 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 2.0 | ° | ≤ 12° | OK |

## AP Engkurve 360 Grad

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Gedrehter Winkel | 353.11 | ° | ≈ 360° | OK |
| Drehrate (10 % bis 90 % der Drehung) | 1.99 | °/s | ≥ 1.82 °/s (90 % von 2.02) | OK |
| Querneigung (Mittel zwischen 10 % und 90 %) | 22.04 | ° |  |  |
| Höhe in der Kurve (max. Abweichung) | 35.42 | ft | ≤ 50 ft | OK |
| IAS in der Kurve (max. Abweichung) | 3.24 | kt | ≤ 10 kt | OK |
| Schub: Spanne in der Kurve (1 s geglättet) | 1.38 | Punkte |  |  |
| Nach dem Kreis stabil auf Ausgangshöhe und -kurs | 1 |  | ja | OK |
| Haltephase: Höhe (max. Abweichung) | 31.45 | ft | ≤ 50 ft | OK |
| Querneigung (Maximum) | 22.21 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 1.74 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | 0.8 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.98 … 1.11 | g | 0.85 … 1.15 | OK |
| Vz (Maximum, Betrag) | 233.61 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 213.24 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 1.73 | ° | ≤ 12° | OK |

## AP IAS-Sprung -20 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 12.34 | s | ≤ 2 s | ABWEICHUNG |
| IAS-Änderung -20 kt bis ±5 kt | 55.4 | s | ≤ 60 s | OK |
| Höhe bei IAS-Änderung (max. Abweichung) | 28.72 | ft | ≤ 60 ft | OK |
| Haltephase: IAS (max. Abweichung) | 0.54 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 28.72 | ft | ≤ 50 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 0.34 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.45 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.16 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | 1.05 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.98 … 1.03 | g | 0.85 … 1.15 | OK |
| Vz (Maximum, Betrag) | 147.44 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 207.44 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 2.41 | ° | ≤ 12° | OK |

## AP IAS-Sprung 20 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 12.3 | s | ≤ 2 s | ABWEICHUNG |
| IAS-Änderung +20 kt bis ±5 kt | 56.8 | s | ≤ 60 s | OK |
| Höhe bei IAS-Änderung (max. Abweichung) | 20.91 | ft | ≤ 60 ft | OK |
| Haltephase: IAS (max. Abweichung) | 1.51 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 18.62 | ft | ≤ 50 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 0.95 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.57 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.18 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | 0.98 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.98 … 1.03 | g | 0.85 … 1.15 | OK |
| Vz (Maximum, Betrag) | 146.17 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 210.08 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 2.4 | ° | ≤ 12° | OK |

## AP Zielwechsel im Manoever

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziele erreicht und stabil | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.8 | s | ≤ 2 s | OK |
| Vz: Vorzeichenwechsel im Manöver | 0.0 |  | 0 | OK |
| Höhen-Überschwingen | 4.44 | ft | ≤ 25 ft | OK |
| Kurs-Überschwingen | 0.2 | ° | ≤ 1.5° | OK |
| IAS in der Kurve (max. Abweichung) | 10.04 | kt | ≤ 10 kt | ABWEICHUNG |
| Haltephase: Höhe (max. Abweichung) | 4.91 | ft | ≤ 50 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.08 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 3.15 | kt | ≤ 5 kt | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 0.84 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 22.44 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 6.84 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | 1.11 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.97 … 1.15 | g | 0.85 … 1.15 | ABWEICHUNG |
| Vz (Maximum, Betrag) | 2204.52 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 220.33 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 2.01 | ° | ≤ 12° | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
