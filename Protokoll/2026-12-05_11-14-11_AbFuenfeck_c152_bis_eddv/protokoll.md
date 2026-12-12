# Flugtest-Protokoll 2026-12-05_11-14-11

- Flugzeug: **Cessna C152 Aerobat**
- Status: **abgebrochen: Telemetrie steht still**
- Start ab: Fuenfeck (Referenz: `.\Protokoll\2026-12-05_10-33-06_c152_aerobat_bad_grund`)
- Commit: `abdba68` (geänderte Dateien: 160)
- Parameter: `{"Trim": 3, "Flaps": -1, "TerrainSeconds": 420, "TerrainHeading": 90, "MinRunwayMeters": 1000, "SideMeters": 10000, "ClickAutoThrottle": false, "StartAltitudeFeet": 2000, "Grossflugzeug": false, "TerrainStartAltFeet": 2500, "TerrainLat": 51.81, "TerrainLon": 10.237, "FirstPointMeters": 10000}`

## Phasenübersicht

| Nr. | Phase | Beginn (s) | Ende (s) | Dauer (s) | Ergebnis |
|----:|-------|-----------:|---------:|----------:|----------|
| 1 | Fuenfeck-Route | 27.7 | 1051.9 | 1024.2 | ok |
| 2 | Auto-Hoehe Bad Grund (420 s ab Versatz) | 1055.1 | 1444.6 | 389.5 | abgebrochen |

## Gesamtergebnis: 8 Richtwerte erfüllt, 0 Abweichungen


**Es ist noch was zu verbessern.**


## Fünfeck-Route

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 1024.21 | s |  |  |
| Wegpunkte passiert (≤ 500 m) | 5 | von 5 | 5 | OK |
| WP1: kleinster Abstand | 224.09 | m | ≤ 500 m | OK |
| WP1: Höhenfehler beim Passieren (Soll 1516.4041994750655 ft) | -3.25 | ft |  |  |
| WP1: IAS beim Passieren | 93.29 | kt |  |  |
| WP2: kleinster Abstand | 224.44 | m | ≤ 500 m | OK |
| WP2: Höhenfehler beim Passieren (Soll 2019.6850393700788 ft) | -5.92 | ft |  |  |
| WP2: IAS beim Passieren | 92.25 | kt |  |  |
| Strecke 1→2: max. Seitenabweichung | 204.99 | m |  |  |
| WP3: kleinster Abstand | 249.97 | m | ≤ 500 m | OK |
| WP3: Höhenfehler beim Passieren (Soll 1750 ft) | -14.24 | ft |  |  |
| WP3: IAS beim Passieren | 92.75 | kt |  |  |
| Strecke 2→3: max. Seitenabweichung | 189.6 | m |  |  |
| WP4: kleinster Abstand | 258.65 | m | ≤ 500 m | OK |
| WP4: Höhenfehler beim Passieren (Soll 2759.8425196850394 ft) | -1.12 | ft |  |  |
| WP4: IAS beim Passieren | 92.09 | kt |  |  |
| Strecke 3→4: max. Seitenabweichung | 213.35 | m |  |  |
| WP5: kleinster Abstand | 394.13 | m | ≤ 500 m | OK |
| WP5: Höhenfehler beim Passieren (Soll 2500 ft) | -12.21 | ft |  |  |
| WP5: IAS beim Passieren | 91.66 | kt |  |  |
| Strecke 4→5: max. Seitenabweichung | 217.37 | m |  |  |
| Seitenabweichung RMS (alle Strecken) | 39.35 | m |  |  |
| Höhenabweichung zur Wegpunkthöhe RMS | 230.1 | ft |  |  |
| Max. Querneigung | 16.75 | ° | ≤ 35° | OK |
| Min. IAS | 70.57 | kt |  |  |
| Max. IAS | 111.44 | kt |  |  |
| Max. VS (Betrag) | 843.17 | ft/min |  |  |

## Gelände-Höhe

| Kennzahl | Wert | Einheit | Richtwert | Bewertung |
|----------|-----:|---------|-----------|-----------|
| Dauer der Phase | 389.52 | s |  |  |
| AGL-Sollwert (Datei-Gelände + Abstand) | 1000.0 | ft |  |  |
| AGL-Abweichung Mittel | 701.78 | ft |  |  |
| AGL-Abweichung Streuung | 382.55 | ft |  |  |
| Max. Unterschreitung des Sollwerts | 28.26 | ft | ≤ 200 ft | OK |
| Max. Überschreitung des Sollwerts | 1306.49 | ft |  |  |
| Min. AGL | 971.74 | ft |  |  |
| Max. AGL | 2306.49 | ft |  |  |
| Zeitanteil innerhalb ±200 ft | 14.11 | % |  |  |
| Geländehöhe min | 671.63 | ft |  |  |
| Geländehöhe max | 1977.99 | ft |  |  |
| Max. VS (Betrag) | 794.53 | ft/min |  |  |
| Min. IAS | 70.03 | kt |  |  |
| Max. IAS | 99.81 | kt |  |  |
| Max. Querneigung | 18.0 | ° |  |  |
| Max. Kursabweichung zum Beginn | 89.05 | ° |  |  |

Alle Rohdaten: `flugdaten.csv` (gesamt) und `phasen\NN_*.csv` (je Phase). Diagramm: `diagramm.svg`.
