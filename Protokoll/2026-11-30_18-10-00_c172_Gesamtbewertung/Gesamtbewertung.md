# C172SP – Gesamtbewertung Standard-Flugtest (2026-11-30)

Referenzlauf: `Protokoll\2026-11-30_17-12-01_c172_lauf2` (Start bis 1500 ft, 6 Manöver, Fünfeck 10 km, Gelände-Höhe 10 min Harz, Auto-Landung EDBC). Alle Daten (CSV mit Drehzahl, Diagramm, Kennzahlen, Phasen, Debug-Log) liegen dort. Lauf 1 (`…17-05-12_c172_lauf1`) wurde bewusst abgebrochen, um das Drehzahl-Diagramm einzubauen.

**Ergebnis: 53 Richtwerte erfüllt, 0 Abweichungen. Standardprofil der C172 blieb unverändert.**

## Änderungen in dieser Testrunde
| Änderung | Datei |
|---|---|
| Drehzahl (`GENERAL ENG RPM:1`) und `ENGINE TYPE` (INT32) als Datenpunkte | `AutoflyMain.cs` |
| Live-Diagramm: bei Kolbenmotor Drehzahl (0–3000 U/min) statt Schub; Kopfzeile Flugzeugtyp + Datum/Uhrzeit | `FlightChartForm.cs`, `AutoflyMain.FlightChart.cs`, `Resources_DE/EN.resx` |
| Logger: CSV-Spalten `rpm`, `engType` | `Flugtest\Probe\Logger.cs` |
| Bericht: 4. Diagrammfeld (Drehzahl/Schub) und Kopfzeile im SVG | `Flugtest\Bericht.py` |
| (vorher) Jet: Fahrwerk als Bremse, Cut bei 30 ft AGL, Mindestschub 10 % | `AircraftProfile.cs`, `AutoLand.cs` |

## Kennzahlen C172 (Lauf 2)
| Phase | Ergebnis |
|---|---|
| Autostart | Abheben 66,7 kt nach 455 m, Mittellinienabweichung max. 1,8 m, Überschwingen 1500 ft: 42,8 ft (Grenze 75) |
| Manöver 1–6 | Überschwingen 20,0 / 19,0 / 23,6 / 35,1 / 3,7 / 6,2 ft; Kursüberschwingen ≤ 0,5° |
| Fünfeck | 5/5 Wegpunkte, kleinster Abstand 282–378 m (Grenze 500), Höhenfehler −19…+10 ft |
| Gelände-Höhe | kein Unterschreiten, min. AGL 1014 ft |
| Landung | EDBC, aufgesetzt bei ca. 16 % der Bahn, 69 kt, −153 ft/min, kein Prellen |

## Bewertung: was kann verbessert werden, was nicht
**Nicht verbesserungsbedürftig / systembedingt**
- Autostart-Rollphase und Mittellinie (1,8 m), Kurshaltung (≤ 0,5°), Haltephasen der Höhe (≤ 24 ft).
- Fünfeck-Streckenführung: Seitenabweichung auf der Strecke ≤ ca. 65 m; der Abstand von ca. 370 m zum Wegpunkt ist Fly-by-Kurvenabkürzung (Radius ca. 940 m bei 125 kt / 24° Bank).
- Gelände-Höhe: Soll liegt bewusst 1000 ft über Geländemaximum voraus, Absenken verzögert (30 s warten, 60 s linear) – das erklärt die große mittlere AGL-Abweichung (Entwurf, keine Fehlfunktion).

**Mögliche Verbesserungen (nicht zwingend, nicht umgesetzt – keine analytisch belegte Verschlechterung, Risiko für die 53/53)**
1. Steigflug-Nickschwingung: Nase bis 12,7° (Ziel 8°), VS-Spitze 1125 ft/min, gedämpft innerhalb ca. 25 s. Kandidat: C172-Profilwerte wie C152 (Nickraten-Fenster 0,1 s, Vorhalt 3–4 s). Der Überschwinger entsteht beim Abheben (Rotationsregler nutzt feste Konstanten), daher ist die Wirkung eines reinen Profilwerts unsicher.
2. Schubziel: Ziel = Design-Cruise ≈ 124 kt liegt nahe der Höchstgeschwindigkeit; in den Manövern steht die Drossel oft bei 100 % (rpm ca. 2720), die Regelung sättigt (ruhig, aber ohne Reserve). Kandidat: C172-Profilwert `AutoThrottleTargetKnots` ca. 110 kt.
3. Landeanflug: IAS bei 1000/500 ft AGL 93–95 kt (Ziel Endanflug 74 kt, Klappenfreigabe 94 kt); Aufsetzpunkt 16 % statt Ziel 20 %; Drehzahl in der Landung mit 8 Richtungswechseln.
4. Manöver 3: Überschwingen 23,6 ft nahe der Grenze 24 ft.

## Offene Punkte
- Änderungen 1–3 nur als C172-Profilwerte, anschließend Teilwiederholung (`-Ab Manoever` bzw. `-Ab Landung`) gegen `c172_lauf2`; Gegenprobe C152/Jet.
- Live-Diagramm in der App optisch noch nicht geprüft (nur Build; Anzeige nur auf `MANNI_PC`).
- Dokumentiert in `.github\copilot-instructions.md` (Prüfpunkt 5).
