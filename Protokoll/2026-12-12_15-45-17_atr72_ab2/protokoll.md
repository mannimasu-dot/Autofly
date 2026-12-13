# Flugtest-Protokoll 2026-12-12_15-45-17

- Flugzeug: **ATR 72-600 Highline 01**
- Status: **ok**
- Start ab: Start
- Commit: `bd22d19` (geänderte Dateien: 229)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 2000, "SideMeters": 8000, "ClickAutoThrottle": false, "StartAltitudeFeet": 3000, "Grossflugzeug": true, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2234, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 8000, "RouteTimeoutSeconds": 1200, "ManoeuvreHoldSeconds": 20, "IasStart": 210}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Start bis 3000 ft | 4.1 | 272.2 | 268.1 | ok |
| 2 | AP Segment 1 | 370.6 | 482.7 | 112.1 | ok |
| 3 | AP Segment 2 | 482.7 | 822.9 | 340.2 | ok |
| 4 | AP Segment 3 | 822.9 | 1529.3 | 706.4 | ok |
| 5 | AP Segment 4 | 1529.4 | 1740.1 | 210.7 | ok |
| 6 | AP Engkurve 360 Grad | 1740.1 | 1954.0 | 213.9 | ok |
| 7 | AP IAS-Sprung -20 kt | 1954.0 | 2058.8 | 104.8 | ok |
| 8 | AP IAS-Sprung 20 kt | 2058.8 | 2181.2 | 122.4 | ok |
| 9 | AP Zielwechsel im Manoever | 2181.2 | 2349.9 | 168.7 | ok |

## Gesamtergebnis: 134 Richtwerte erfüllt, 10 Abweichungen

- **Start**: Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) = 142.67 ft (Richtwert ≤ 25 ft)
- **Start**: Prüfmaß: Steigrate, Streuung vom Mittelwert = 74.11 % (Richtwert ≤ 5 %)
- **Start**: Prüfmaß: Nicklage, Streuung = 3.11 ° (Richtwert ≤ 0,5°)
- **Start**: Prüfmaß: IAS, Spitze-Spitze = 37.76 kt (Richtwert ≤ 5 kt)
- **Start**: Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) = 2.79 ° (Richtwert ≤ 1,5°)
- **AP Segment 3**: Kurs-Überschwingen = 180.0 ° (Richtwert ≤ 1.5°)
- **AP Segment 3**: Lastvielfaches (Min … Max) = 0.90 … 1.16 g (Richtwert 0.85 … 1.15)
- **AP Segment 4**: IAS in der Kurve (max. Abweichung) = 10.87 kt (Richtwert ≤ 10 kt)
- **AP IAS-Sprung -20 kt**: Reaktion auf Zielwechsel (erste Stellbewegung) = 11.39 s (Richtwert ≤ 2 s)
- **AP IAS-Sprung 20 kt**: Reaktion auf Zielwechsel (erste Stellbewegung) = 10.07 s (Richtwert ≤ 2 s)

**Es ist noch was zu verbessern.**


## Start

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 268.07 | s |  |  |
| Rollbeginn nach Klick | 5.48 | s |  |  |
| IAS beim Abheben | 131.99 | kt |  |  |
| Rollzeit bis Abheben | 24.15 | s |  |  |
| Rollstrecke bis Abheben | 914.07 | m |  |  |
| Nicklage beim Abheben | -4.38 | ° |  |  |
| Max. Abweichung von der Mittellinie | 1.86 | m |  |  |
| Max. Kursabweichung beim Rollen | 0.24 | ° |  |  |
| Zeit Abheben bis 200 ft AGL | 9.24 | s |  |  |
| Größtes Absacken im Steigflug | 2.58 | ft |  |  |
| Min. VS im Steigflug | -47.25 | ft/min |  |  |
| Max. VS im Steigflug | 2244.12 | ft/min |  |  |
| Max. Nicklage | -2.77 | ° |  |  |
| Min. Nicklage | -11.6 | ° |  |  |
| Min. IAS in der Luft | 145.16 | kt |  |  |
| Max. IAS in der Luft | 186.46 | kt |  |  |
| Max. Querneigung | 2.05 | ° | ≤ 35° | OK |
| Überschwingen über 3000 ft | 0.0 | ft |  |  |
| Zeit bis 3000 ft (±50 ft) | 218.93 | s |  |  |
| 3000 ft stabil erreicht | 1 |  | ja | OK |
| Prüfmaß: Höhe, max. Abweichung von der Ausgleichsgeraden (200–1000 ft) | 142.67 | ft | ≤ 25 ft | ABWEICHUNG |
| Prüfmaß: Steigrate, Streuung vom Mittelwert | 74.11 | % | ≤ 5 % | ABWEICHUNG |
| Prüfmaß: Nicklage, Streuung | 3.11 | ° | ≤ 0,5° | ABWEICHUNG |
| Prüfmaß: IAS, Spitze-Spitze | 37.76 | kt | ≤ 5 kt | ABWEICHUNG |
| Prüfmaß: Kurs, max. Abweichung vom Bahnkurs (Rollbeginn bis 1000 ft) | 2.79 | ° | ≤ 1,5° | ABWEICHUNG |
| Prüfmaß: Fahrwerk, Beginn des Einfahrens nach bestätigter positiver Steigrate | 0.04 | s | ≤ 3 s | OK |
| Prüfmaß: Startklappen, Einfahrbefehl nach bestätigter positiver Steigrate | 6.3 | s | 5 s ≤ t ≤ 8 s | OK |

## AP Segment 1

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 3000 ft, +60° (Kurs 324°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 26.42 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.87 | s | ≤ 2 s | OK |
| Kurs-Überschwingen | 0.07 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 35.51 | s | ≤ 50 s (ωmax 2.0°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 3.77 | kt | ≤ 10 kt | OK |
| Höhe in der Kurve nach dem Abfangen (max. Abweichung) | 45.93 | ft | ≤ 50 ft | OK |
| Haltephase: Höhe (max. Abweichung) | 5.54 | ft | ≤ 50 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.12 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 2.45 | kt | ≤ 5 kt | OK |
| Haltephase: Querneigung (max.) | 0.3 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 69.68 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 0.8 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 22.21 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.36 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | 0.5 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.97 … 1.11 | g | 0.85 … 1.15 | OK |
| Vz (Maximum, Betrag) | 310.33 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 214.93 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 1.62 | ° | ≤ 12° | OK |

## AP Segment 2

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 9500 ft, +120° (Kurs 84°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 21.72 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.85 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 0.0 | ft | ≤ 50 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 287.77 | s | ≤ 493 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | 1647.12 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 7.83 | % | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Steigrate: Streuung um den linearen Trend (nur Information) | 3.38 | % |  |  |
| Kurs-Überschwingen | 0.02 | ° | ≤ 1.2° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 65.2 | s | ≤ 80 s (ωmax 2.0°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 2.65 | kt | ≤ 10 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 13.4 | ft | ≤ 50 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.01 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 1.59 | kt | ≤ 5 kt | OK |
| Haltephase: Querneigung (max.) | 0.05 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 54.09 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 0.65 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 22.3 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 6.28 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | 1.24 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.95 … 1.12 | g | 0.85 … 1.15 | OK |
| Vz (Maximum, Betrag) | 1951.23 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 215.66 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 1.83 | ° | ≤ 12° | OK |

## AP Segment 3

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 1000 ft, +180° (Kurs 264°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 30.26 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.8 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 5.47 | ft | ≤ 50 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 596.04 | s | ≤ 627 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | -891.22 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 6.32 | % | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Steigrate: Streuung um den linearen Trend (nur Information) | 3.24 | % |  |  |
| Kurs-Überschwingen | 180.0 | ° | ≤ 1.5° | ABWEICHUNG |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 104.57 | s | ≤ 120 s (ωmax 1.8°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 6.94 | kt | ≤ 10 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 5.47 | ft | ≤ 50 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.04 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 2.87 | kt | ≤ 5 kt | OK |
| Haltephase: Querneigung (max.) | 0.12 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 39.86 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 0.78 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 22.12 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 1.47 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | -2.08 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.90 … 1.16 | g | 0.85 … 1.15 | ABWEICHUNG |
| Vz (Maximum, Betrag) | 1463.42 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 216.94 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 1.74 | ° | ≤ 12° | OK |

## AP Segment 4

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziel | 2000 ft, -90° (Kurs 174°) |  |  |  |
| Vertikalluft: Streuung (nur Information; ruhig unter 30 ft/min) | 45.87 | ft/min |  |  |
| Zielwerte stabil erreicht | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.83 | s | ≤ 2 s | OK |
| Höhen-Überschwingen | 5.38 | ft | ≤ 25 ft | OK |
| Höhenänderung bis stabil (±Toleranz) | 91.65 | s | ≤ 127 s | OK |
| Steigrate im mittleren Teil (Mittelwert) | 1557.63 | ft/min |  |  |
| Steigrate konstant (Streuung, mittlere 50 %) | 19.23 | % | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Steigrate: Streuung um den linearen Trend (nur Information) | 12.01 | % |  |  |
| Kurs-Überschwingen | 0.18 | ° | ≤ 1.0° | OK |
| Kurs: Nulldurchgänge | 0.0 |  | ≤ 1 | OK |
| Kursänderung bis stabil (±1,5°) | 49.75 | s | ≤ 63 s (ωmax 2.1°/s) | OK |
| IAS in der Kurve (max. Abweichung) | 10.87 | kt | ≤ 10 kt | ABWEICHUNG |
| Haltephase: Höhe (max. Abweichung) | 13.0 | ft | ≤ 50 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.12 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 2.21 | kt | ≤ 5 kt | OK |
| Haltephase: Querneigung (max.) | 0.17 | ° | ≤ 2° | OK |
| Haltephase: Vz (max., Betrag; Einschwingmaß ≤ 100 ft/min für 8 s) | 63.59 | ft/min |  |  |
| Schub: Spanne in der Haltephase (1 s geglättet) | 0.99 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 22.39 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 6.69 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | 0.84 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.97 … 1.12 | g | 0.85 … 1.15 | OK |
| Vz (Maximum, Betrag) | 1949.83 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 222.52 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 1.98 | ° | ≤ 12° | OK |

## AP Engkurve 360 Grad

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Gedrehter Winkel | 352.49 | ° | ≈ 360° | OK |
| Drehrate (10 % bis 90 % der Drehung) | 1.99 | °/s | ≥ 1.82 °/s (90 % von 2.03) | OK |
| Querneigung (Mittel zwischen 10 % und 90 %) | 22.04 | ° |  |  |
| Höhe in der Kurve (max. Abweichung) | 47.74 | ft | ≤ 50 ft | OK |
| IAS in der Kurve (max. Abweichung) | 3.53 | kt | ≤ 10 kt | OK |
| Schub: Spanne in der Kurve (1 s geglättet) | 2.32 | Punkte |  |  |
| Nach dem Kreis stabil auf Ausgangshöhe und -kurs | 1 |  | ja | OK |
| Haltephase: Höhe (max. Abweichung) | 29.8 | ft | ≤ 50 ft | OK |
| Querneigung (Maximum) | 22.2 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.25 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | 0.68 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.98 … 1.10 | g | 0.85 … 1.15 | OK |
| Vz (Maximum, Betrag) | 260.1 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 213.53 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 1.76 | ° | ≤ 12° | OK |

## AP IAS-Sprung -20 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 11.39 | s | ≤ 2 s | ABWEICHUNG |
| IAS-Änderung -20 kt bis ±5 kt | 43.22 | s | ≤ 60 s | OK |
| Höhe bei IAS-Änderung (max. Abweichung) | 39.89 | ft | ≤ 60 ft | OK |
| Haltephase: IAS (max. Abweichung) | 1.09 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 39.89 | ft | ≤ 50 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 0.66 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.27 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.24 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | 1.42 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.99 … 1.02 | g | 0.85 … 1.15 | OK |
| Vz (Maximum, Betrag) | 80.49 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 208.47 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 2.4 | ° | ≤ 12° | OK |

## AP IAS-Sprung 20 kt

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Reaktion auf Zielwechsel (erste Stellbewegung) | 10.07 | s | ≤ 2 s | ABWEICHUNG |
| IAS-Änderung +20 kt bis ±5 kt | 47.82 | s | ≤ 60 s | OK |
| Höhe bei IAS-Änderung (max. Abweichung) | 13.23 | ft | ≤ 60 ft | OK |
| Haltephase: IAS (max. Abweichung) | 0.92 | kt | ≤ 5 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 6.2 | ft | ≤ 50 ft | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 1.11 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 0.3 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 2.34 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | 1.06 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.98 … 1.02 | g | 0.85 … 1.15 | OK |
| Vz (Maximum, Betrag) | 92.22 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 210.53 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 2.39 | ° | ≤ 12° | OK |

## AP Zielwechsel im Manoever

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Ziele erreicht und stabil | 1 |  | ja | OK |
| Reaktion auf Zielwechsel (erste Stellbewegung) | 0.86 | s | ≤ 2 s | OK |
| Vz: Vorzeichenwechsel im Manöver | 0.0 |  | 0 | OK |
| Höhen-Überschwingen | 0.0 | ft | ≤ 25 ft | OK |
| Kurs-Überschwingen | 0.13 | ° | ≤ 1.5° | OK |
| IAS in der Kurve (max. Abweichung) | 8.94 | kt | ≤ 10 kt | OK |
| Haltephase: Höhe (max. Abweichung) | 8.3 | ft | ≤ 50 ft | OK |
| Haltephase: Kurs (max. Abweichung) | 0.13 | ° | ≤ 1,5° | OK |
| Haltephase: IAS (max. Abweichung) | 2.26 | kt | ≤ 5 kt | OK |
| Schub: Spanne in der Haltephase (1 s geglättet) | 0.82 | Punkte | nur Information (unter Vorbehalt aus den Kriterien genommen) |  |
| Schub: Richtungswechsel > 5 Punkte nach dem Abfangen | 0.0 |  | ≤ 2 | OK |
| Querneigung (Maximum) | 22.26 | ° | ≤ 30° | OK |
| Nicklage Nase hoch (Maximum) | 6.53 | ° | ≤ 10° | OK |
| Nicklage Nase tief (Minimum) | 0.99 | ° | ≥ -6° | OK |
| Lastvielfaches (Min … Max) | 0.97 … 1.12 | g | 0.85 … 1.15 | OK |
| Vz (Maximum, Betrag) | 2022.21 | ft/min | ≤ 2600 | OK |
| IAS (Maximum) | 219.09 | kt | ≤ 245 | OK |
| Anstellwinkel (Maximum) | 1.92 | ° | ≤ 12° | OK |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
