# AutoFly – Standard-Flugtest (verbindlich für alle Flugzeuge)

Diese Vorschrift gilt für **jedes** Flugzeug und **jede** Änderung an Start-, Höhen-, Kurs-, Routen-,
Gelände- oder Landeregelung. Pro Flugzeug wird **ein** durchgehender Testflug ohne Neustart geflogen.
Teiltests (nur Start, nur Landung usw.) dienen der Fehlersuche und ersetzen den
Standard-Flugtest nicht. Vor einer Abnahme wird immer der vollständige Ablauf geflogen.

## Durchführung

Der Testtreiber bedient AutoFly und MSFS und zeichnet die Telemetrie auf. Ein Referenzlauf
ändert keine Flugregler. Regleränderungen erfolgen erst nach Auswertung und Freigabe.

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Flugtest\Flugtest.ps1
python Flugtest\Vergleich.py                                               # letzte zwei Protokolle vergleichen
```

Wenn der Testauftrag Phase 4 ausdrücklich ausnimmt, lässt `-OhneGelaende` den Flug
direkt von der Wegpunktfolge zur Landevorbereitung übergehen. Mit `-Grossflugzeug` kann die
große Testvariante für weitere Typen wie die ATR 42-600 gewählt werden.

Voraussetzungen: MSFS 2024 läuft, das zu testende Flugzeug steht startbereit auf der Bahn
(`probe reset` setzt es zurück, `probe repair` behebt Simulatorschäden).

## Ablauf (immer in dieser Reihenfolge, ohne Neustart)

| Nr. | Phase | Vorgabe | Ende |
|-----|-------|---------|------|
| 1 | Start | „Auto-Start“ nach Sollablauf A) bis 2000 ft, Großflugzeug 3000 ft | Ende des Autostarts nach A): Zielhöhe − 10 ft und \|VS\| ≤ 150 ft/min; Prüfmaße A) |
| 2 | Abnahmeflug Autopilot | Segmente, Engkurve, IAS-Sprung und Zielwechsel nach B) (Klein: 1000 ft/+60°, 3000 ft/+120°, 2000 ft/+90°; Groß: 3000 ft/+60°, 9500 ft/+120°, 1000 ft/+180°, 2000 ft/−90°) | alle Kriterien aus B) erfüllt |
| 3 | Wegpunktfolge | Nach C): 5 neue Wegpunkte (Klein 4 km Abstand, WP1 4 km vom Standort, 2000–3000 ft; Groß 8 km, 8 km, 4000–6000 ft), nacheinander dem Autopiloten übergeben („laden“, „folgen“) | fünfter Wegpunkt passiert oder Zeitlimit; keine Abnahmekriterien |
| 4 | Auto-Höhe | Nach D): Versetzen nach Bad Grund (51,810° N / 10,237° E, Geländehöhe 1234 ft + 1000 ft = 2234 ft MSL), „Auto-Höhe“ einschalten, Kurs 90°. | 420 s Simulatorzeit ab bestätigtem Versatz, Großflugzeug 600 s; Restzeit jede Minute ausgeben; danach Kurs 90° → 300° mit der letzten Höhe; keine Abnahmekriterien |
| 5 | Landung | AP + ALT + HDG + A/THR des neuen Autopiloten auf Kurs und Landeanflughöhe (PA) über Bahn (Klein 1500 ft, Groß 3000 ft; EDDV-Bahn 171 ft, also 1670 / 3170 ft MSL), 20 s stabilisieren. Versetzen nach Burgdorf, Großflugzeug nach Katensen, dann „Auto-Landung“ auf Hannover (EDDV). | Stillstand (GS < 3 kt, 10 s) oder Zeitlimit (Standard 1500 s); Kriterien E1–E19 aus E) |

Die Zielwerte (Höhe, Kurs, IAS) werden immer über die Eingabefelder der Anwendung gesetzt, so wie es
der Nutzer tut. Nur die Testparameter dürfen je Flugzeug angepasst werden, nicht die
Segmentfolge.

Die Phasen 3 und 4 geben dem Autopiloten Höhe und Kurs vor. Sie gelten, sobald Wegpunktfolge und Auto-Höhe an den neuen Autopiloten angebunden sind.

### Allgemeine Regeln für alle Tests (Stand 2026-12-13)

- **Abnahmeumfang:** Jedes Flugzeug muss den kompletten Standardflug (A bis E, ein durchgehender Flug) bestehen, und zwar in zwei aufeinanderfolgenden Gesamtläufen. Teiltests dienen dazu, Grenzwerte und Regler zu berichtigen; sie ersetzen die Abnahme nicht. F (Durchstarten) ist ein eigener Teiltest.
- **Klein/Groß:** Die Einteilung folgt aus `autopilot.large` in `aircraft-speeds.json` (true = Groß). Die Grenzen müssen für den Typ machbar sein. Weicht ein Typ ab, steht der Wert in `aircraft-speeds.json`, mit Begründung und Messung; ohne Nachweis, dass die Standardgrenze nicht machbar ist, gilt sie unverändert.
- **Wetter:** Immer Klarer Himmel, Wind unter 5 kt, Turbulenz aus. Das Wetter wird im Simulator eingestellt (per SimConnect nicht setzbar); der Testtreiber warnt, wenn Wind oder Vertikalluft das nicht erfüllen.
- **Toleranzen und Ausnahmespitzen** (für alle Grenzwerte der Abnahmekriterien):

| Art | Beispiele | Regel |
|-----|-----------|-------|
| Harte Grenzen | Bodenkontakt am Gelände, Bahn verlassen, Prellen, VFE/VNO/VLO überschreiten, Mindest-IAS 1,2 × VS1, Sinkrate und g beim Aufsetzen | keine Ausnahme |
| Genauigkeit | Querablage, Höhenabweichung, IAS-Abweichung, Nicklage, Querneigung, Kurs | Eine Spitze bis 1,25 × Grenze ist erlaubt, wenn sie insgesamt höchstens 3 s je Segment bzw. je Landestufe dauert |
| Von der Vertikalluft abhängig | VS-Streuung, g im Flug | Bewertung nach Abzug der Vertikalluft (`windY`) |
| Typgrenzen | Zeiten, Reaktion, IAS in der Kurve, Höhenänderung | Klein/Groß-Standard; ein Typ darf in `aircraft-speeds.json` abweichen, wenn die Grenze nachweislich nicht machbar ist |

### Interne Simulation vor dem Flugtest

`-InterneSimulation` führt vor Build, Profilübernahme und SimConnect-Verbindung einen
Offline-Vorlauf aus. Er benötigt `-Profil` (mit genau einem Flugzeugtitel),
`-SimulationsKalibrierung` (mindestens zwei Protokollverzeichnisse) und
`-SimulationsVergleich` (einen separaten Lauf desselben Flugzeugtyps).
`-NurInterneSimulation` erstellt nur die Auswertung, ohne MSFS zu bedienen.

Der derzeitige Vorlauf modelliert den Längslauf zwischen 10 und 150 kt GS und
vergleicht Zeit und Strecke mit dem separaten Lauf (jeweils höchstens 15 %
relative Modellabweichung). Das ist eine Modellprüfung und kein Nachweis einer
zulässigen Startleistung. `simulation.md` und `simulation.json` trennen
Profilvorgaben, Modellwerte, archivierte Messwerte und fehlende Nachweise.
Der Vorlauf prüft weder produktive Regler noch Seitenführung, Rotation, Flug
oder Landung. Der nachgeschaltete MSFS-Lauf bleibt deshalb gesperrt. Der Vorlauf
optimiert oder überschreibt keine produktiven Reglerparameter. Andere
Testaufrufe bleiben unverändert.

Für Hannover (EDDV) liegt ein Anflugpunkt bei 52,446° N / 10,006° E, 3000 ft MSL und Kurs 277° wahr.
Ist das Fahrwerk nach dem Bahnreset nicht unten, den Simulatorflug mit ESC → Neustart → Neustart → Bereit zum Fliegen neu laden.

## Sollverhalten (verbindlich, gilt für alle bisherigen und künftigen Tests)

Die Sollverhalten gelten für alle Flugzeuge. Spezielle Anpassungen je Flugzeugtyp stehen immer in `aircraft-speeds.json`.
Funktioniert eine Routine trotz Typanpassung für ein Flugzeug nicht, wird das gemeldet und gemeinsam eine Lösung gesucht
(keine stillen Sonderregeln im Code).

### A) Autostart (Sollablauf)

**Geltung:** Der Ablauf ist für alle Flugzeuge gleich; nur die Zahlenwerte sind typabhängig. Schwankungen, Schwingungen und
Unregelmäßigkeiten in den Kurven sind kein typabhängiges Verhalten, sondern Fehler.

**Zielhöhe:**

- Kleinflugzeug: 2.000 ft.
- Großflugzeug (Airliner mit mehr als 10 Sitzplätzen, z. B. A320, Citation Longitude, ATR 72/42): 3.000 ft.

**Grundsätze:**

1. Der Autostart besteht aus drei aufeinanderfolgenden Phasen: Startlauf, initialer Steigflug, Beschleunigung und Steigflug auf Zielhöhe.
2. In allen Phasen wird das Flugzeug genau auf dem Kurs der Landebahn gehalten.
3. In Phase 2 wird die Geschwindigkeit geregelt. Die Nicklage ist die Stellgröße und wird nur als geglätteter Begrenzer je Typ eingesetzt.
4. Der Autostart endet erst mit dem Erreichen der Zielflughöhe. Eine frühere Übergabe an den Autopiloten gibt es nicht.

**Datenquellen je Typ** (alle in `aircraft-speeds.json`): Pitch-Werte, V2 und Zielgeschwindigkeiten, V1-Tabelle.

#### Phase 1: Startlauf und Abheben (0 ft)

Ziel: die typbedingte Abhebegeschwindigkeit so schnell wie möglich erreichen und die Bahn sicher verlassen.

1. **Schub setzen:** Startschub (TOGA bzw. Flex-Temp, Wert je Typ), Klappen auf Startstellung.
2. **Beschleunigen bis V1:** Bis V1 kann der Start sicher abgebrochen werden (Leerlauf, Bremsen). Ab V1 wird der Start fortgesetzt.
   \*Solange keine V1-Tabelle existiert, gilt V1 = VR.
3. **Rotation bei VR:** Das Höhenruder wird sanft und ohne Sprünge gezogen, bis die Nase den Rotations-Pitch des Typs erreicht
   (aus `aircraft-speeds.json`, bei Airlinern meist 10° bis 15°). Die Nase darf den Wert nicht überschwingen.
4. **Abheben bei VLOF:** Das Flugzeug hebt ab und beschleunigt im Bodeneffekt bei unveränderter Nicklage auf V2.

#### Phase 2: Initialer Steigflug (bis Beschleunigungshöhe, ca. 1.000–1.500 ft AGL)

Hier erreicht das Flugzeug mit vollem Startschub die höchste Steigrate.

1. **Geschwindigkeitsregelung auf V2 + 10 bis 20 kt:** Der Zielwert je Typ steht in `aircraft-speeds.json`. Gestellt wird über die
   Nicklage. Der Begrenzer (untere und obere Nicklage je Typ, aus `aircraft-speeds.json`) greift weich und geglättet.
   Ergebnis: konstante IAS, konstante Steigrate (Vy), Höhe über Grund als gerade Linie.
2. **Fahrwerk einfahren:** Sobald eine positive Steigrate bestätigt ist (VS > 0 für 1 s), kommt der Einfahrbefehl spätestens 3 s
   später. Die Fahrwerksgrenzgeschwindigkeit wird beachtet.
3. **Start-Klappen einfahren:** Sobald eine positive Steigrate bestätigt ist (VS > 0 für 1 s), kommt der Einfahrbefehl frühestens
   nach 5 s, spätestens 8 s später. Die Klappengrenzgeschwindigkeit wird beachtet.
4. **Geschwindigkeitsverlust vermeiden:** Die Nase wird nie steiler gezogen als zum Halten der Zielgeschwindigkeit nötig.
   Fällt die IAS unter die Zielgeschwindigkeit, wird die Nase gesenkt. Die IAS fällt nie unter V2.

#### Phase 3: Beschleunigung und Steigflug auf Zielhöhe

Beginn bei der Beschleunigungshöhe (Acceleration Altitude, meist 1.000 bis 1.500 ft AGL). \*Standardwert 1.500 ft, je Typ in
`aircraft-speeds.json` änderbar. Der maximale Anfangssteigflug endet hier aus Lärmschutz- und Triebwerksschonungsgründen.

| Parameter | Kleinflugzeug (bis 2.000 ft) | Großflugzeug (bis 3.000 ft) |
| --- | --- | --- |
| Schubreduktion | von Start- auf Dauersteigleistung | von TOGA auf Steigschub (CLB) |
| Pitch / VS | Nase leicht senken (ca. 7°–10°), VS sinkt temporär | Nase senken auf ca. 8°–10°, VS sinkt auf ca. 1.500–2.500 ft/min |
| Konfiguration | Startklappen einfahren (bei sicherer Geschwindigkeit) | Auftriebshilfen (Flaps/Slats) stufenweise einfahren |
| Zielgeschwindigkeit | beschleunigen auf Vy (z. B. 75–90 kt) | beschleunigen auf 250 kt (gesetzliches Limit unter 10.000 ft), begrenzt durch die Typgrenzen |

Ablauf im Detail:

1. **Nase senken (Energiemanagement):** Der Pitch wird reduziert, um den Geschwindigkeitsverlust beim Zurücknehmen des Schubs
   auszugleichen. Die Energie geht in die Beschleunigung statt in Höhe. Die Pitch-Werte je Typ stehen in `aircraft-speeds.json`.
2. **Klappen einfahren:** Sobald die Mindestgeschwindigkeit der nächsten Stellung erreicht ist, fahren die Klappen stufenweise
   ein. Weniger Widerstand erlaubt wieder mehr Steigleistung.
3. **Beschleunigen** auf die Zielgeschwindigkeit der Phase 3 (Vy bzw. 250 kt).
4. **Finaler Steigflug:** Ist das Flugzeug „clean“ und hat die Zielgeschwindigkeit erreicht, wird die Nase wieder leicht angehoben.
   Die verbleibenden Fuß bis zur Zielhöhe werden mit maximal möglicher VS bei konstanter Geschwindigkeit geflogen.
5. \*Abfangen auf die Zielhöhe: Die Steigrate wird vor der Zielhöhe weich und ohne Überschwingen auf 0 zurückgeführt, mit geglätteter
   Nicklage. Beginn, wenn die Resthöhe kleiner ist als 10 s × aktuelle VS.

#### Ende des Autostarts und Übergabe

- Der Autostart endet erst, wenn die Zielflughöhe erreicht ist (Zielhöhe − 10 ft und \|VS\| ≤ 150 ft/min). Bis dahin regelt der
  Autostart Kurs, Geschwindigkeit, Nicklage, Schub, Klappen und Fahrwerk selbst.
- Danach folgt die Übergabe ohne Sprung an den lokalen Autopiloten: AP, ALT (Zielhöhe), HDG (Bahnkurs) und A/THR je Profil.

#### Prüfmaße (Abnahme; Fenster 200–1000 ft über Grund)

| Maß | Grenze |
| --- | --- |
| Höhe, max. Abweichung von der Ausgleichsgeraden | ≤ 25 ft |
| Steigrate, Streuung | ≤ 5 % vom Mittelwert |
| Nicklage, Streuung | ≤ 0,5° |
| IAS, Spitze-Spitze | ≤ 5 kt |
| Kurs, max. Abweichung vom Bahnkurs | ≤ 1,5° |
| Fahrwerk | Einfahrbefehl ≤ 3 s nach bestätigter positiver Steigrate |
| Startklappen | Einfahrbefehl frühestens 5 s, spätestens 8 s nach bestätigter positiver Steigrate |

Ein Lauf ist erst bestanden, wenn alle Maße erfüllt sind. Anpassungen erfolgen nur über die Typwerte, nicht über zusätzliche
Sonderregeln. Der Bericht (`Bericht.py`) wertet die Maße je Lauf aus (Steigrate und Nicklage über 1 s geglättet).

#### Typwerte

| Quelle | Wert |
| --- | --- |
| `aircraft-speeds.json` (je Typ) | Rotations-Pitch; Pitch-Begrenzer Phase 2 (min/max); Pitch Phase 3 (Nase senken); V1; V2; Abstand V2 + 10…20 kt (Zielgeschwindigkeit Phase 2); Zielgeschwindigkeit Phase 3 (Vy bzw. 250 kt, begrenzt durch Typgrenzen); Beschleunigungshöhe; Startschub und Steigschub; Mindestgeschwindigkeit je Klappenstufe; Kennzeichen Großflugzeug |

### B) Autopilot Flugverhalten (Sollablauf, verbindlich für alle bisherigen und künftigen Tests)

#### 1. Aufgabe

Der Autopilot führt das Flugzeug auf die vorgegebene Höhe (ALT), den Kurs (HDG) und die Geschwindigkeit (IAS) und hält sie.
A/THR regelt Schub bzw. Drehzahl.

- **Eingaben:** Er kennt nur diese Zielwerte. Wo sie herkommen (Nutzer, Wegpunktfolge, Auto-Höhe), weiß er nicht.
- **Zielwechsel:** Ziele dürfen jederzeit und auch laufend wechseln. Er übernimmt sie ohne Sprung.
- **Schalter:** AP gibt frei, ALT und HDG schalten je ihre Achse, A/THR die Schubregelung.
- **Kurven:** Er fliegt die Kurve auf dem kürzesten Weg zum Zielkurs, so eng wie möglich, mit höchstens 30° Querneigung
  (absolutes Maximum).
- **Kopplung:** Dabei verliert er weder Kurs noch Höhe, und die Geschwindigkeit bleibt im Toleranzband.

#### 2. Funktionsprinzip (Anforderungen)

- **Höhe:**
  - Steigen und Sinken mit konstanter Vertikalgeschwindigkeit.
  - Das Abfangen beginnt bei Resthöhe ≤ 10 s × Vz.
  - Kein Überschwingen.
- **Kurve:**
  - Die Solldrehrate ist die maximale. Sie wird durch Bank, Geschwindigkeit und Rollrate begrenzt.
  - Die Querneigung läuft sanft ein und aus, ohne Nachpendeln.
  - Schub: A/THR hält die IAS und gleicht den Mehrbedarf in der Kurve (1,155 g bei 30°) mit Schub aus.
- **Schub und Triebwerk:**
  - Steigflug mit Steigleistung, Sinkflug im Leerlauf.
  - Luftbremse nur bei Bedarf.
  - Drehzahl, N1 und Drehmoment bleiben unter den Typgrenzen.
  - Kein Pumpen.
- **Vorrang bei Konflikt:** Reicht die Leistung nicht (z. B. Kurve und Steigflug), geht die Geschwindigkeit vor der Steigrate.
  Die Querneigung wird nur reduziert, wenn die Mindestfahrt sonst unterschritten würde.
- **Eingaben werden begrenzt:** IAS auf 1,3 × VS1 bis VNO bzw. VMO − 15 kt, Höhe bis Dienstgipfel.

#### 3. Abnahmekriterien (Klein / Groß)

Klein = Kleinflugzeug. Groß = Airliner mit mehr als 10 Sitzen.

**Genauigkeit** (stationär, nach dem Einschwingen)

| Maß | Klein | Groß |
| --- | --- | --- |
| Höhe | ±20 ft | ±50 ft |
| Kurs | ±1,5° | ±1,5° |
| IAS | ±3 kt | ±5 kt |
| Querneigung im Geradeausflug | ≤ 2° | ≤ 2° |

**Schnelligkeit und Dynamik**

| Maß | Klein | Groß |
| --- | --- | --- |
| Reaktion auf Zielwechsel (erste Stellbewegung) | ≤ 2 s | ≤ 2 s |
| Höhenänderung bis stabil | ≤ Δh / Soll-Vz + 60 s | wie Klein |
| Höhen-Überschwingen | ≤ 1 % der Änderung, mind. 10 ft, höchstens 20 ft | mind. 25 ft, höchstens 50 ft |
| Kursänderung bis stabil | ≤ Δψ / ωmax + 20 s | wie Klein |
| Kurs-Überschwingen | ≤ 1 % der Änderung, mind. 1°, höchstens 1,5°; höchstens 1 Nulldurchgang | wie Klein |
| Engkurve: Drehrate | ≥ 90 % von g·tan(Bank) / TAS | wie Klein |
| IAS-Änderung bis ±Toleranz | ≤ 30 s je 10 kt | ≤ 60 s je 20 kt |
| Steigrate konstant (mittlere 50 % der Änderung) | nur Information (unter Vorbehalt aus den Kriterien genommen, Stand 2026-12-10; bei einem anderen Flugzeugtyp erneut betrachten) | wie Klein |

ωmax ist die maximale Drehrate bei Typ-Maximalbank (Beispiele unten).

**Kopplung** (Hauptforderung: „ohne Kurs und Höhe zu verlieren“)

| Maß | Klein | Groß |
| --- | --- | --- |
| Höhe in der Kurve | ±20 ft | ±50 ft |
| IAS in der Kurve | ±5 kt | ±10 kt |
| Höhe bei IAS-Änderung | ≤ 30 ft | ≤ 60 ft |
| Schub ohne Pumpen | nach dem Abfangen ≤ 2 Richtungswechsel größer 5 Punkte; die Spanne in der Haltephase ist nur Information (unter Vorbehalt aus den Kriterien genommen, Stand 2026-12-10; bei einem anderen Flugzeugtyp erneut betrachten) | wie Klein |

**Grenzen** (nie verletzt, auch nicht kurzzeitig)

| Maß | Klein | Groß |
| --- | --- | --- |
| Querneigung | ≤ 30° absolut | ≤ 30° absolut |
| Soll-Querneigung (Typwert, Vorschlag) | max. 28° | max. 25° |
| IAS | ≥ 1,3 × VS1 | wie Klein |
| IAS nach oben | ≤ VNE bzw. VMO − 5 kt | wie Klein |
| Drehzahl, N1, Drehmoment | unter Typgrenze | wie Klein |
| Anstellwinkel | unter Typgrenze (Schutz vor Strömungsabriss) | wie Klein |
| Nicklage (Typwert, Vorschlag) | −8…+12° | −5…+10° |
| Lastvielfaches | 0,8…1,25 g | 0,85…1,15 g |
| Vz | ≤ Typ-Maximum | wie Klein |

Eine Soll-Bank von 28° statt 30° lässt der Regelung Spielraum, damit das Überschwingen die 30° nie erreicht. Bei Groß entspricht
25° einer Last von 1,10 g und passt damit in den Komfortbereich.

Beispiele für ωmax: C172 bei 90 kt etwa 6,5°/s (Radius etwa 400 m). Airliner bei 250 kt IAS und 25° etwa 2°/s (Radius etwa 4 km).

#### 4. Abnahmeflug

- **Ausgangslage:** ruhiger Horizontalflug auf 2000 ft (Klein) bzw. 3000 ft (Groß), AP + ALT + HDG + A/THR an. Das IAS-Feld bekommt die Reisegeschwindigkeit des Typs (`cruiseSpeedKnots`, C172 110 kt);
  der Abnahmeflug beginnt erst, wenn sie stabil erreicht ist (im Langsamflug ist der Anstellwinkel zu hoch). Wetter: immer Klarer Himmel, Wind unter 5 kt, Turbulenz aus (siehe Allgemeine Regeln).
- **Segmente** (Kursänderung relativ zum Kurs zu Beginn, rechts positiv, Höhe angezeigt in MSL):

| Nr. | Klein | Groß |
| --- | --- | --- |
| 1 | 1000 ft, +60° | 3000 ft (keine Höhenänderung), +60° |
| 2 | 3000 ft, +120° | 9500 ft, +120° |
| 3 | 2000 ft, +90° | 1000 ft, +180° |
| 4 | – | 2000 ft, −90° |

**Zusatzprüfungen im Abnahmeflug**

- **Engkurve:** Vollkreis 360° rechts bei konstanter Höhe (Drehrate, Höhe und IAS in der Kurve).
- **IAS-Sprung im Horizontalflug:** erst −Δ, dann +Δ (Klein 10 kt, Groß 20 kt).
- **Zielwechsel mitten im Manöver:** z. B. Höhenziel +1000 ft im Steigflug und Kurs +60° in der Kurve. Die Ziele werden erreicht,
  die Toleranzen gelten unverändert, und die Vz wechselt dabei nicht das Vorzeichen.

**Gelände:** Alle Sollhöhen haben mindestens 500 ft Abstand zum Gelände entlang der Route. Wird das verletzt, werden alle
Sollhöhen um ganze 500 ft angehoben.

Ein Flug besteht nur, wenn alle Kriterien erfüllt sind. Die Anpassung erfolgt nur über Typwerte.

#### 5. Typdaten (`aircraft-speeds.json`, Recherche im Netz, Freigabe durch den Nutzer)

- Klein/Groß.
- Maximale Soll-Querneigung.
- Nick min/max.
- Soll-Vz Steigen und Sinken sowie Maximalwerte.
- Steigleistung, Reiseflugleistung, Sinkflugleistung (Leerlauf, solange die Sinkrate unter dem Maximum bleibt), Leerlauf, Dauerleistung (Obergrenze) und Schubänderungsrate.
- Drehzahl-, N1- und Drehmoment-Grenze.
- Anstellwinkel-Grenze.
- VS1, VNO, VNE/VMO.
- Dienstgipfel.
- Luftbremse ja/nein.
- g-Grenzen.

#### Messdefinitionen (Umsetzung der Auswertung)

- **Einschwingen:** Höhe und Kurs innerhalb der Genauigkeits-Toleranz und \|Vz\| ≤ 100 ft/min für 8 s. Die Haltephase sind die
  folgenden 20 s.
- **Überschwingen:** größte Überschreitung des Ziels in Änderungsrichtung. Δh und Δψ sind die Änderung zwischen Zielwechsel und Ziel.
- **Steigrate konstant (nur Information):** Streuung der über 1 s geglätteten Vz zwischen 25 % und 75 % der Höhenänderung. Im Simulator verursacht Vertikalluft (σ ca. 60–80 ft/min, Korrelation mit `AMBIENT WIND Y` 0,8–1,0) Streuungen von 6–25 %.
- **Engkurve:** ωmax = g·tan(Typ-Soll-Querneigung) / TAS (TAS aus IAS und Höhe). Gemessen wird die Drehrate zwischen 10 % und 90 %
  der Kursänderung.
- **Zielwechsel-Test:** aus dem Horizontalflug Höhenziel +1000 ft und Kurs +90°; nach 10 s, bei laufendem Steigflug und laufender Kurve,
  Höhenziel auf +2000 ft und Kurs auf +150° gegenüber dem Ausgang.
- **IAS-Eingaben** (Übernahme und Sprung) bleiben im zulässigen Bereich der Eingabebegrenzung.

### C) Wegpunktfolge (Sollablauf, verbindlich für alle bisherigen und künftigen Tests)

Quelle: `doc\Testvorgaben.txt`, Abschnitt C). Einfacher Testflug ohne Abnahmekriterien.

- 5 neue Wegpunkte, bei jedem Lauf neu erzeugt, weil erst beim Erstellen die Höhe am jeweiligen Ort festgelegt wird.
- Verschiedene Winkel zueinander, Abstand der Wegpunkte untereinander 4 km (Klein) bzw. 8 km (Groß).
- WP1 liegt 4 km (Klein) bzw. 8 km (Groß) von der aktuellen Flugzeugposition entfernt.
- Unterschiedliche Höhen: 2000–3000 ft (Klein), 4000–6000 ft (Groß) über Grund.
- Die Wegpunkte werden dem Autopiloten nacheinander zum Abfliegen übergeben (Button „laden“, dann „folgen“).
- Treiberwerte: Kursänderungen +60/−80/+100/−45° (Groß +45/−60/+70/−40°), Höhen 2300/2000/2300/2650/3000 ft (Groß 4600/4000/4600/5300/6000 ft).
- Ende: Der fünfte Wegpunkt ist passiert, spätestens nach 600 s (Groß 1200 s). Die Daten des letzten Wegpunkts bleiben im Autopilot, der mit diesen weiterfliegt. „folgen“ wird ausgeschaltet.

Protokoll (nur Beobachtung): Dauer, Anzahl passierter Wegpunkte sowie kleinster Abstand und Höhe beim Passieren je Wegpunkt. `phasen.json`, `fuenfeck.json` und `fuenfeck.resolved.json` halten die erzeugten Punkte mit Gelände- und Sollhöhe fest.

### D) Auto-Höhe (Sollablauf, verbindlich für alle bisherigen und künftigen Tests)

Einfacher Testflug ohne Abnahmekriterien. Ausgewertet wird nur das Diagramm, wie die Höhen eingehalten werden.

- Das Flugzeug wird nach Bad Grund (51,810° N / 10,237° E) auf Geländehöhe + 1000 ft (1234 + 1000 = 2234 ft MSL) versetzt (Kurs 90°, Trimmung 0, IAS 80 kt = Vy des Typs) und fliegt Kurs 90° über den Harz, damit messbare Höhenunterschiede gefordert werden. AP, ALT, HDG und A/THR sind an.
- „Auto-Höhe“ wird eingeschaltet. Sie übergibt dem Autopiloten laufend die Soll-Höhe aus dem Gelände voraus; die Wegpunktfolge ist aus.
- Dauer: 7 Minuten (Klein) bzw. 10 Minuten (Groß) Simulatorzeit ab bestätigtem Versatz, nicht länger. Die verbleibenden Minuten werden jede Minute ausgegeben.
- Ende: Die Zeit ist abgelaufen, „Auto-Höhe“ wird ausgeschaltet. Die Daten nach Zeitablauf bleiben im Autopilot: Er dreht von Kurs 90° auf 300° und hält die letzte Höhe.

Protokoll und Diagramm (nur Beobachtung, zum Vergleichen der Läufe und als Material für Verbesserungsvorschläge): Ist-Höhe (MSL), Soll-Höhe (aus `[AP-Diag]` im Debugprotokoll), Geländehöhe unter dem Flugzeug und Höhe über Grund über der Zeit.

### E) Auto-Landung (Sollablauf, verbindlich für alle bisherigen und künftigen Tests)

Quelle: `doc\Testvorgaben.txt`, Abschnitt E), geprüft gegen `AutoLand.cs` (Anflugpunkte, Sollkurve `AutoLandDescentCurve`). Die Kriterien sind vorläufig und werden wie bei B) nach dem Gesamttest anhand der Referenzläufe (`c172_lauf2`, Longitude `diag4`) geprüft.

Die Auto-Landung besteht aus 3 Stufen:

1. Anflug auf den Landeanflug (Flughafenauswahl, Planung und Markierung, Eindrehen auf PA)
2. Landeanflug (PA – P1 – P2 – P3 – P4) auf einer Sollkurve mit ca. 2° und 3° Gleitwinkel
3. Landung (Abfangen, Aufsetzen hinter P4, Ausrollen bis zum Stillstand vor P5)

Anflugpunkte (bahnbezogen, Höhen über Bahn, Abstände vor P4 bei langer Bahn; auf kurzen Bahnen liegen P3/P4 niedriger und näher). PA und P1 liegen auf der Anflughöhe des Flugzeugs: **Kleinflugzeug 1500 ft, Großflugzeug 3000 ft über Bahn** (nicht für alle Flugzeuge 1500 ft). Die Neigungen bleiben gleich (P1 bis P3 ca. 2,1°, P3 bis P4 3,0°). Darum wachsen die Abstände PA–P1, P1–P2 und P2–P3 mit dem Faktor (Anflughöhe − 500 ft) / 1000 ft (Klein 1, Groß 2,5): Die Landekurve des Großflugzeugs ist länger, damit es die Geschwindigkeit bis zur Schwelle abbauen kann.

| Punkt | Klein: Abstand vor P4 | Klein: Höhe über Bahn | Groß: Abstand vor P4 | Groß: Höhe über Bahn |
|-------|---------------:|----------------|---------------:|----------------|
| PA | ca. 6,9 NM | 1500 ft | ca. 15,2 NM | 3000 ft |
| P1 | ca. 5,9 NM | 1500 ft | ca. 12,7 NM | 3000 ft |
| P2 | ca. 4,5 NM | ca. 1190 ft | ca. 9,2 NM | ca. 2230 ft |
| P3 | ca. 1,4 NM | 500 ft | ca. 1,4 NM | 500 ft |
| P4 | Bahnschwelle | Punkthöhe bis 60 ft (auf kurzen Bahnen niedriger) | Bahnschwelle | wie Klein |
| P5 | Bahnende | 0 ft | Bahnende | 0 ft |

Aufsetzen ca. 20 % der Bahnlänge hinter P4 (höchstens 600 m, zuzüglich Typkorrektur), Stillstand bei ca. 40 % der Bahnlänge.

#### 1. Anflug auf den Landeanflug (Eindrehen auf PA)

Das Bild `doc\Anflug Landsanflug.jpg` zeigt Beispiele für das Eindrehen auf PA (Beginn des Endanflugs).

- AutoFly wählt den Flughafen (Bahn mindestens `landingMinimumRunwayMeters` des Typs; im Test ohne Versetzen Abstand mindestens 15 NM Groß / 8 NM Klein), berechnet ab der Flugzeugposition den kürzesten Weg Kurve – Gerade – Kurve auf die Anfluglinie (Landerichtung und Wegart siehe unten) und markiert ihn in der Karte.
- Kleinflugzeug: enger Bogen bei ca. 75–85 kt.
- Großflugzeug: großer Bogen mit flachem Anschneidewinkel, ca. 10–15 NM vor der Schwelle bei ca. 180–210 kt.
- Ausrichten mit AP, ALT, HDG und A/THR auf Kurs und Höhe der Anfluglinie bis PA.
- **Landerichtung und Wegart** (Vorlage: Bilder 1 bis 3 in `doc\Anflug Landsanflug.jpg`): Das Flugzeug behält zunächst seine Flugrichtung. Bahnachse ist die Linie durch beide Schwellen; „längs“ heißt Kurs weniger als 45° neben der Achse, sonst „quer“.
  - a) **Längs** (bei einer Ost-West-Bahn Flug nach Osten oder Westen): Gewählt wird die Landerichtung, deren PA vor dem Flugzeug liegt (Peilung zu PA höchstens 90° vom Kurs); liegt PA bei beiden Richtungen vor dem Flugzeug, gilt der kürzere Eindrehweg. Ist das Flugzeug vor der Bahn (Bild 3) und reicht der Weg zum Eindrehen (kürzester Weg Kurve – Gerade – Kurve ohne Umkehr), wird direkt angeflogen. Sonst wird die Platzrunde geflogen. Die Platzrunde ist die Schleife aus Bild 1+2: Das Flugzeug fliegt geradeaus weiter, dreht eine 180°-Kurve und ist bei PA auf der Mittellinie.
  - b) **Quer** (bei einer Ost-West-Bahn Anflug aus Nord oder Süd): Die Bahnmitte teilt die Bahn in zwei Hälften und bestimmt die Anflugseite (Bahn in der Karte waagerecht, links – Mitte – rechts): Rechts der Mitte Rechtsanflug (PA liegt am rechten Bahnende), links der Mitte Linksanflug (PA am linken Bahnende). Bei einer nicht waagerechten Bahn gilt das näher liegende Bahnende.
- **Eindrehradius:** Er wird aus Flugzeugtyp, Querneigung und Geschwindigkeit so groß gewählt, dass das Flugzeug ihn leicht schafft. Planung mit 15 bis 18° Querneigung (Wert 16°) und der Ausrichtgeschwindigkeit des Typs (TAS und Geschwindigkeit über Grund auf der Planungshöhe, nicht die Ist-Geschwindigkeit beim Planen); mindestens 1 NM und mindestens 20 % über dem Mindestradius, den das Flugzeug mit der größten Autopilot-Querneigung bei dieser Geschwindigkeit fliegt. Der größere Wert gilt. Die Querneigung im Eindrehen bleibt unter 30° (E2).
- **Länge der Einflugkurve:** Die Höhe, aus der die Anflugroute nach PA beginnt, ist nicht festgelegt und soll es nicht sein. Weil bei PA die Anflughöhe (Klein 1500 ft, Groß 3000 ft über Bahn) einzuhalten ist, wird der Weg bis PA mindestens so lang ausgelegt, dass der Höhenunterschied zur Anflughöhe abgebaut werden kann (Sinkgefälle für alle Flugzeuge 3°; Steiggefälle aus dem Typwert Soll-Vz Steigen bei der Ausrichtgeschwindigkeit, 25 % Reserve; Höhenunterschiede bis 50 ft zählen nicht). Reicht der kürzeste Weg Kurve – Gerade – Kurve dafür nicht, endet er früher auf der verlängerten Mittellinie, und eine Gerade führt von dort bis PA.

#### 2. Der Landeanflug (PA – P1 – P2 – P3 – P4)

Ab PA ist das Flugzeug auf der verlängerten Mittellinie und baut kontrolliert Geschwindigkeit und Höhe ab.

- **PA bis P1:** Horizontalflug auf Anflughöhe (Klein 1500 ft, Groß 3000 ft über Bahn), Geschwindigkeit reduzieren. Ab PA bleibt der AP-Hauptschalter an; HDG wird ausgeschaltet, die Querruderführung folgt direkt der Mittellinie (ALT bleibt aktiv).
- **P1 bis P3:** Sinken mit ca. 2,1° (Klein 1500 auf 500 ft, Groß 3000 auf 500 ft). Soll-IAS = Typwert `approachSpeedKnots` (C172 85 kt, ATR 72 135 kt; ohne Typwert DESIGN SPEED CLIMB + 20 kt). Beim C172 ist 85 kt auch die Grenze (VFE) für Klappen 20° und 30° laut Handbuch. Ab P1 25 % Gas anfordern. Ist das Flugzeug zu schnell, wird zuerst verzögert: Leerlauf, dann Bremsklappen (falls vorhanden); reicht das nicht, darf das Fahrwerk (Einziehfahrwerk) ab P1 als Bremshilfe ausfahren, sonst spätestens bei P3. Klappen Stufe 1 frühestens ab P2 (für alle Flugzeuge), wenn die IAS innerhalb ±2 kt der Soll-IAS liegt; Stufe 2 mittig zwischen tatsächlicher Freigabe und P3; voll bei P3 (Stufen 1 – 2 – voll, C172: 10° / 20° / 30°). Großflugzeug: Slats und Flaps typabhängig in gleicher Staffelung.
- **P3 bis P4:** Endanflug mit 3,0° bis knapp über die Schwelle. Soll-IAS = Typwert `finalApproachSpeedKnots` (C172 65 kt, ATR 72 120–125 kt; ohne Typwert DESIGN SPEED CLIMB, C172 ca. 74 kt).
- Die Sinkrate folgt aus Bodengeschwindigkeit mal tan(Gleitwinkel): Kleinflugzeug ca. 350–400 ft/min, Großflugzeug (135–145 kt) ca. 500 ft/min bis P3, ca. 700–800 ft/min ab P3.

#### 3. Die Landung (P4 – Aufsetzen – P5)

- **Abfangen:** Es beginnt tangential aus der 3°-Linie (Teil der Sollkurve, Zeitkonstante 1,5 s mal Anfluggeschwindigkeit). Die Nase hebt sich, die Sinkrate geht auf ca. 0,6 ft/s. Schub auf Leerlauf bei Abfangbeginn, spätestens bei Typwert `LandingThrottleCutAglFeet` über Grund.
- **Aufsetzen** (Hauptfahrwerk) ca. 20 % der Bahnlänge hinter P4, höchstens 600 m. Kleinflugzeug bei ca. 60 kt sanft (nie unter 1,2 × VS1, C172 ca. 57 kt); Großflugzeug gezielt und fest auf die Aufsetzzone, nicht ausgehungert.
- **Ausrollen:** Bugrad senkt sich gedämpft ab (keine Nickschwingung). Radbremsen. Großflugzeug: Spoiler (Auto-Spoiler), Autobrake und Schubumkehr, soweit das Modell sie hat. Stillstand bei ca. 40 % der Bahnlänge, vor P5. Rollweg Kleinflugzeug oft 200–400 m, Großflugzeug ca. 1500–2000 m.
- **Lichter:** Mit dem Start der Auto-Landung an (Position, Beacon, Strobe, Landelicht, Instrumente); nach der Landung Landelicht und Strobe aus.

#### Standardflug und Messung

- Test wie in der Ablauftabelle (Versetzen nach Burgdorf, Großflugzeug Katensen, AP/ALT/HDG/A/THR, 20 s stabilisieren, Auto-Landung auf EDDV), ein durchgehender Flug ohne Eingriff. Teilwiederholung (`-Ab Landung`) zur Fehlersuche, Abnahme nur im Gesamtlauf.
- Bahnkoordinaten: s = Längsabstand von P4 (vorwärts positiv), q = Querablage zur Mittellinie, aus lat/lon in `flugdaten.csv` und dem Bahnplan im `app-debug.log`. Soll-Höhe und Soll-Steigung aus der Sollkurve (`AutoLandDescentCurve`).
- Auswertungshinweise: Der Bahnplan steht im `app-debug.log` (`[AutoLand] PA … P5` mit Koordinaten und absoluten Höhen, `Bahnmitte` mit Länge, Breite, Höhe und Gegenkurs, `P4 überflogen` mit Soll-IAS und Soll-Aufsetzpunkt). Nicklage Nase hoch = −`pitch`; `flaps` ist der Klappenindex (0 bis 3, Strahlflugzeuge bis 4); `brkL` und `spoilers` liegen zwischen 0 und 1; ein Durchstarten erscheint im Debugprotokoll als „Durchstarten …“.

#### Abnahmekriterien (Klein / Groß; alle müssen erfüllt sein; vorläufig; Toleranzen und Ausnahmespitzen siehe „Allgemeine Regeln“)

**Stufe 1: Eindrehen**

| Nr. | Kriterium |
|-----|-----------|
| E1 | Gewählter Flughafen = vorgegeben (EDDV); gewählte Bahn länger als `landingMinimumRunwayMeters` des Typs. |
| E2 | Querneigung im Eindrehen höchstens 30°; IAS unter VNO (ohne VNO: VNE minus 10 kt). |
| E3 | Ab PA: Querablage höchstens 100 m / 200 m, Kursabweichung zur Bahn höchstens 5°, Höhe = Anflughöhe (Klein 1500 ft, Groß 3000 ft) über Bahn ±100 ft. |

**Stufe 2: Landeanflug**

| Nr. | Kriterium |
|-----|-----------|
| E4 | Höhenabweichung zur Sollkurve: P1 bis P3 höchstens 50 ft / 75 ft; P3 bis Abfangbeginn höchstens 30 ft / 50 ft. |
| E5 | Querablage ab P1 höchstens 30 m / 50 m; ab P3 höchstens 10 m / 20 m; Kursabweichung über Grund höchstens 3°. |
| E6 | Stetiger Sinkflug: VS höchstens +100 ft/min zwischen P1 und Abfangbeginn (keine Steigphase); Vertikalbeschleunigung 0,9 bis 1,1 g / 0,9 bis 1,15 g; Abweichung der VS vom Soll (Steigung mal Bodengeschwindigkeit) höchstens 150 ft/min / 250 ft/min. |
| E7 | Klappen- oder Fahrwerkswechsel (kein Hüpfer): VS-Änderung binnen 10 s höchstens 200 ft/min / 300 ft/min gegenüber 2 s vor dem Wechsel. |
| E8 | IAS: ab 20 s nach P1 und P3 höchstens 5 kt / 8 kt vom Soll; ab P1 nie unter 1,2 mal VS1; bei jedem Klappenwechsel IAS höchstens `flapLimit` der Stufe, bei Fahrwerk höchstens `gearExtendMax`. |
| E9 | Konfiguration: Klappen Stufe 1 nicht vor P2; Klappen voll und Fahrwerk unten und verriegelt spätestens bei P3; Stufen in Folge, keine übersprungen (außer Freigabe an oder nach P3). |
| E10 | Nick: Spitze-Spitze höchstens 2,5° in jedem 10-s-Fenster zwischen P1 und Abfangbeginn (3 s um Klappenwechsel ausgenommen); keine Durchstart-Auslösung. |

**Stufe 3: Landung und Ausrollen**

| Nr. | Kriterium |
|-----|-----------|
| E11 | Schub auf Leerlauf spätestens bei Abfangbeginn bzw. `LandingThrottleCutAglFeet`; danach nicht wieder angehoben. |
| E12 | Aufsetzpunkt: Abweichung zum Soll (20 % der Bahnlänge, höchstens 600 m, plus Typkorrektur) höchstens ±100 m / ±200 m und innerhalb 0 bis 40 % der Bahnlänge hinter P4. |
| E13 | Beim Aufsetzen: Querablage höchstens 5 m / 8 m, Kursabweichung höchstens 3°, Querneigung höchstens 3°. |
| E14 | Sinkrate beim Aufsetzen (letzte 2 s) höchstens 300 ft/min / 360 ft/min; maximale g in den ersten 2 s höchstens 1,3 g / 1,5 g. |
| E15 | Nicklage beim Aufsetzen +1° bis +10° / +1° bis +8° (kein Heckaufsetzer); IAS zwischen VS1 und der Soll-IAS ab P3. |
| E16 | Kein Prellen: kein Wiederabheben über 3 ft über Grund nach dem Erstkontakt. |
| E17 | Ausrollen: Querablage höchstens 5 m / 10 m, Kursabweichung höchstens 3°, Bahn nicht verlassen; Radbremsen binnen 3 s; Spoiler (falls vorhanden) binnen 2 s mindestens 80 %; Nickwinkel fällt gedämpft (höchstens ein Richtungswechsel über 1°). |
| E18 | Stillstand (GS unter 2 kt) innerhalb der Bahn bei höchstens 60 % der Bahnlänge hinter P4, vor P5. |
| E19 | Lichter wie oben (Landelicht und Strobe nach der Landung aus). |

Abnahme nur, wenn alle Kriterien in **zwei aufeinanderfolgenden Gesamtläufen** erfüllt sind (die Vertikalluft von σ 60–160 ft/min macht Einzelläufe zufällig). Das Diagramm E) liegt dem Lauf bei (siehe „Pflicht: Diagrammblatt“).

Nicht Teil des Standardtests: das **Durchstarten** (siehe F). Es darf im Standardtest nicht auslösen (E10).

**Diagramm E:** Höhe über der Bahnlänge bzw. dem Abstand zu P4 mit der Soll-Sinkkurve (`AutoLandDescentCurve`), Querablage, Höhenabweichung zur Sollkurve, Sinkrate, IAS, Nicklage, Klappen/Fahrwerk, Aufsetzpunkt mit Sinkrate und g-Kraft.

Offen (Stand 2026-12-13): Typwerte `approachSpeedKnots` und `finalApproachSpeedKnots` je Typ (C172 85 / 65 kt, ATR 72 135 / 120–125 kt); weitere Typen erhalten sie nach ihrem Test (bis dahin DESIGN SPEED CLIMB + 20 kt bzw. DESIGN SPEED CLIMB).

### F) Durchstarten (eigener Teiltest, Sollablauf, verbindlich für alle bisherigen und künftigen Tests)

Quelle: `doc\Testvorgaben.txt`, Abschnitt F). Das Durchstarten gehört nicht zum Standardflug A bis E (dort darf es nicht auslösen, E10). Es wird als eigener Teiltest F geflogen.

- **Auslöser:** Sobald eine sichere Landung und das Abbremsen auf der Bahn bis zum Bahnende nicht mehr möglich ist, löst AutoFly das Durchstarten aus. Bisherige Beispiele: mehr als 100 ft über Soll bei P3, Fahrwerk nicht unten bei P4.
- **Sollverhalten:** Das Flugzeug steigt mit dem Autopiloten (AP, ALT, HDG, A/THR) auf 2000 ft (Großflugzeug 3000 ft) über Bahn und wird dort vom Autopiloten gehalten.
- **Durchführung:** Normaler Landeanflug. Der Auslöser wird absichtlich herbeigeführt, indem das Flugzeug im Anflug kurz vor P3 deutlich zu hoch gesetzt wird (z. B. 450 ft über Soll; nur 150 ft lösen nicht aus, weil der Anflug dann noch mit höchstens 5° Bahnneigung korrigierbar ist).

| Nr. | Kriterium |
|-----|-----------|
| F1 | Das Durchstarten wird von AutoFly ausgelöst, bevor das Flugzeug aufsetzt; danach kein Bodenkontakt. |
| F2 | Schub auf Startleistung binnen 3 s nach der Auslösung; Steigrate positiv binnen 5 s und danach nie unter 0 ft/min bis zur Zielhöhe. |
| F3 | Kursabweichung zum Bahnkurs im Steigflug höchstens 5°; IAS nie unter 1,2 × VS1; Klappen und Fahrwerk nur innerhalb der Typgrenzen (VFE, VLO). |
| F4 | Zielhöhe 2000 ft (Großflugzeug 3000 ft) über Bahn erreicht, Überschwingen höchstens 100 ft (Klein) / 150 ft (Groß), danach hält der Autopilot die Höhe auf ±50 ft. |

## Wiederholung ab einer Phase (Absturz, Abbruch, Regleränderung)

Wenn ein Test wiederholt werden muss (z. B. Absturz bei der Landung), startet der nächste Test **nicht
komplett von vorn**, sondern in der betroffenen Phase, bei der Landung also im Landeanflug:

1. Bei Simulatorschäden zuerst reparieren (`probe repair`).
2. Mit `probe air` fliegend in den Zustand zu Beginn der Phase versetzen. Position, Höhe, Kurs, IAS,
   Schub und Trimmung aus dem Referenzprotokoll (`phasen.json`, `snap`) übernehmen.
3. Autopilot und Schubregelung bei Bedarf über AutoFly einschalten und die Phase wiederholen.
4. Bei einer Landewiederholung denselben Flugplatz wie im Referenzlauf wählen.

Das Protokoll heißt dann `…_AbLandung` und enthält nur die geflogenen Phasen. Dieselben Kennzahlen
lassen sich mit `Vergleich.py` gegen den Vollauf vergleichen. Für die Abnahme einer Änderung wird
zusätzlich einmal der vollständige Standard-Flugtest geflogen.

## Protokoll

Für jeden Lauf einen Ordner `Protokoll\JJJJ-MM-TT_HH-MM-SS[_Zusatz]\` anlegen:

| Datei | Inhalt |
|-------|--------|
| `protokoll.md` | Kennzahlen je Phase mit Richtwert und Bewertung, Phasenübersicht |
| `kennzahlen.json` | alle Kennzahlen flach, Grundlage für `Vergleich.py` |
| `flugdaten.csv` | alle Telemetriedaten des gesamten Flugs (ca. 18 Zeilen/s) |
| `phasen\NN_name.csv` | Telemetrie je Phase |
| `phasen.json` | Phasen, Sollwerte, Zeitpunkte, Wegpunkte, Testparameter, Commit |
| `diagramm.svg` | Höhe, IAS und VS über der Zeit mit Phasengrenzen |
| `fuenfeck.json` | neu erzeugte Route mit Geländeabständen |
| `fuenfeck.resolved.json` | von AutoFly vollständig aufgelöste Route mit Gelände- und MSL-Höhen; Grundlage der Freigabe |
| `app-debug.log` | Debug-Ausgaben von AutoFly (Profil, Autostart, AutoLand) |
| `ablauf.log` | Ablaufprotokoll und gemeldete Auffälligkeiten |

### Pflicht: Diagrammblatt `SVG\Testablauf_<Typ>_<Laufordner>.svg`

Nach jedem Test (Gesamtlauf und Teilwiederholung) wird im Ordner `SVG\` im Projektverzeichnis (nicht im Protokollordner) eine Datei
`Testablauf_<Typ>_<Laufordner>.svg` erzeugt, z. B. `SVG\Testablauf_Cessna_172S_2026-12-09_19-01-39_c172_start9.svg`. Der Laufordner im
Namen sorgt dafür, dass kein Blatt ein früheres überschreibt. Sie enthält je Teil des Tests untereinander gestapelte Diagramme mit
gemeinsamer Zeitachse, Phasengrenzen und den
Sollwerten bzw. Prüfmaßen als Hilfslinien. Mindestens:

- **A) Autostart (Steigflug):** Höhe (MSL und AGL, mit Ausgleichsgerade im Fenster 200–1000 ft), Steigrate, Fluggeschwindigkeit (IAS mit
  Zielgeschwindigkeit und V2), Nicklage; weitere zu definieren (Vorschlag: Schub, Kursabweichung zum Bahnkurs, Fahrwerks-/Klappenstellung).
- **B) Autopilot:** je Segment Soll- und Ist-Höhe, Soll- und Ist-Kurs, Soll- und Ist-IAS, Steigrate, Querneigung, Schub bzw. Drehzahl;
  zusätzlich Engkurve, IAS-Sprung und Zielwechsel; weitere zu definieren.
- **C) Wegpunktfolge:** Draufsicht (Sollroute, Wegpunkte, Flugspur) und Queransicht (Höhe MSL und über Grund über der geflogenen Strecke mit der Soll-Höhe je Wegpunkt und den Passierstellen), damit sichtbar wird, wie die Höhen erreicht werden; weitere zu definieren.
- **D) Auto-Höhe:** Ist-Höhe (MSL), Soll-Höhe, Geländehöhe und Höhe über Grund über der Zeit.
- **E) Auto-Landung:** Höhe über der Bahnlänge bzw. dem Abstand zu P4 mit der Soll-Sinkkurve (`AutoLandDescentCurve` in `AutoLand.cs`; die früher genannte `doc\Sinkkurve3.txt` liegt nicht im Projekt), Sinkrate, IAS,
  Nicklage, Klappen/Fahrwerk, Aufsetzpunkt mit Sinkrate und g-Kraft; ergänzend vorgeschlagen: Querablage und Höhenabweichung zur Sollkurve; weitere zu definieren.

Die genaue Auswahl der weiteren Diagramme legt der Nutzer fest; bis dahin gelten die genannten Mindestkurven. Die Datei entsteht aus
`flugdaten.csv` und `phasen.json` (kein Eingriff in vorhandene Protokolldateien) und gehört zur Abnahme des Laufs.

Protokolle werden nicht überschrieben und nicht nachträglich verändert. Zum Vergleich zweier Läufe
dient `python Flugtest\Vergleich.py [Ordner_A Ordner_B]` (Standard: die zwei neuesten Läufe). Das
Ergebnis steht als `Vergleich_A_vs_B.md` in `Protokoll\`.

## Richtwerte (Bewertung im Protokoll)

| Kennzahl | Richtwert |
|----------|-----------|
| Autopilot (Höhe, Kurs, Querneigung, Schub, Geschwindigkeit) | Kriterien aus B); die früheren Richtwerte für Manöver entfallen |
| Wegpunkte | nur Beobachtung (siehe C) |
| Gelände-Höhe | nur Beobachtung (siehe D) |
| Aufsetzen | Kriterien E12–E18 aus E) (Soll-Aufsetzpunkt ca. 20 % der Bahnlänge hinter P4, höchstens 600 m; Sinkrate ≤ 300 ft/min Klein bzw. ≤ 360 ft/min Groß; kein Prellen; Stillstand bei ca. 40 % der Bahnlänge) |

Die Richtwerte sind kein Abbruchkriterium der Regelung, sondern dienen dem Vergleich der Läufe.
Hinweis: `Bericht.py` bewertet die Landung nach den Kriterien E1–E19 aus E) und den Durchstart-Teiltest nach F1–F4 (Phasentyp `durchstarten`); Toleranzen und Ausnahmespitzen nach „Allgemeine Regeln“. Nicht messbar sind Kriterien, für die Daten fehlen (z. B. VS1 beim ATR); sie stehen als „nicht messbar“ im Bericht.
Hinweis: `Flugtest.ps1` und `Bericht.py` fliegen und bewerten die Manöver noch nach dem früheren Profil, bis sie auf B) umgestellt sind.

## Regeln für Änderungen und Auswertung

- Auswertung immer zuerst anhand des vollständigen Protokolls; keine Wiederholung eines Tests ohne
  Begründung, welche Daten fehlen.
- Ein Lauf ist **ungültig**, wenn der Start nicht ausgelöst wurde (Telemetrie, Klick zu früh) oder der
  Simulator beschädigt war. Er wird wiederholt und im Protokoll als abgebrochen gekennzeichnet.
- Neue Flugzeuge: belastbare modellbezogene VNO-, VNE/VMO-, VFE- und gegebenenfalls VLO-Werte in
  `aircraft-speeds.json` eintragen und den Referenzlauf protokollieren.
- Änderungen an Reglern werden mit dem Protokoll des Vorlaufs verglichen. C172 und C152 dürfen nicht
  schlechter werden.
