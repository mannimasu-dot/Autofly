# Flugtest-Protokoll 2026-12-12_14-13-52

- Flugzeug: **ATR 72-600 Highline 01**
- Status: **ok**
- Start ab: Fuenfeck (Referenz: `C:\Users\manfr\AppData\Local\Temp\ref_atr72`)
- Commit: `bd22d19` (geänderte Dateien: 217)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 600, "TerrainHeading": 90, "MinRunwayMeters": 2000, "SideMeters": 8000, "ClickAutoThrottle": false, "StartAltitudeFeet": 3000, "Grossflugzeug": true, "OhneGelaende": false, "OhneFuenfeck": false, "TerrainStartAltFeet": 2234, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 8000, "RouteTimeoutSeconds": 1200, "ManoeuvreHoldSeconds": 20}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Wegpunktfolge | 235.1 | 574.0 | 338.9 | ok |
| 2 | Auto-Hoehe Bad Grund (600 s ab Versatz) | 581.2 | 1181.6 | 600.5 | ok |

## Gesamtergebnis: 0 Richtwerte erfüllt, 0 Abweichungen


**Es ist noch was zu verbessern.**


## Wegpunktfolge

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 338.89 | s |  |  |
| Wegpunkte passiert | 5 | von 5 |  |  |
| WP1: kleinster Abstand | 393.9 | m |  |  |
| WP1: Höhenfehler beim Passieren (Soll 4727.952755905511 ft) | -425.25 | ft |  |  |
| WP2: kleinster Abstand | 378.34 | m |  |  |
| WP2: Höhenfehler beim Passieren (Soll 4045.9317585301837 ft) | -8.77 | ft |  |  |
| WP3: kleinster Abstand | 574.72 | m |  |  |
| WP3: Höhenfehler beim Passieren (Soll 4626.246719160105 ft) | -138.29 | ft |  |  |
| WP4: kleinster Abstand | 355.44 | m |  |  |
| WP4: Höhenfehler beim Passieren (Soll 5319.685039370079 ft) | -122.43 | ft |  |  |
| WP5: kleinster Abstand | 1.18 | m |  |  |
| WP5: Höhenfehler beim Passieren (Soll 6029.527559055118 ft) | -109.91 | ft |  |  |

## Gelände-Höhe

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 600.46 | s |  |  |
| Dauer nach Simulatoruhr | 600.46 | s |  |  |
| AGL-Sollwert (Boden unter dem Flugzeug + Abstand) | 1000.0 | ft |  |  |
| AGL-Abweichung Mittel | 730.41 | ft |  |  |
| AGL-Abweichung Streuung | 383.62 | ft |  |  |
| Max. Unterschreitung des Sollwerts | 773.85 | ft |  |  |
| Max. Überschreitung des Sollwerts | 1468.97 | ft |  |  |
| Min. AGL | 226.15 | ft |  |  |
| Max. AGL | 2468.97 | ft |  |  |
| Zeitanteil innerhalb ±200 ft | 3.1 | % |  |  |
| Geländehöhe min | 234.89 | ft |  |  |
| Geländehöhe max | 2001.54 | ft |  |  |
| Max. VS (Betrag) | 2995.0 | ft/min |  |  |
| Min. IAS | 178.31 | kt |  |  |
| Max. IAS | 215.85 | kt |  |  |
| Max. Querneigung | 22.37 | ° |  |  |
| Max. Kursabweichung zum Beginn | 154.24 | ° |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
