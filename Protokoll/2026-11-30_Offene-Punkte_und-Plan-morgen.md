# Offene Punkte und Plan für morgen (Stand 30.11.2026, 20:06)

## Stand heute (Cessna 152 Aerobat)

- Autostart, 6 Manöver, Gelände und Auto-Landung laufen.
- **Landung erledigt:** Aufsetzen 54,4 m (v3) und 61,7 m (v2) hinter P4. Das liegt im Fenster 50 m ±20 m. Weich (−147 ft/min, 1,13 g), kein Prellen.
  - Protokolle: `2026-11-30_19-42-12_AbLandung_c152_landung_EDDV_v3`, `2026-11-30_19-29-14_AbLandung_c152_landung_EDDV_v2`.
  - Änderungen: neue Abfangkurve in `AutoLand.cs` (`AutoLandDescentCurve`, `MaximumTouchdownAfterThresholdMeters = 40`, `FlareTimeConstantSeconds = 1.5`, `TouchdownSinkFeetPerSecond = 0.6`), Schubcut ab Abfangbeginn, C152-Profil `LandingThrottleCutAglFeet = 12`.
- Alle Änderungen sind noch **nicht committet**.

## Offen: Cessna 152

1. **Fünfeck:** nur 4 von 5 Wegpunkten erreicht.
   - `RouteTimeoutSeconds` 900 reicht bei 93 kt nicht (ca. 1400 s nötig). Wiederholen mit `-RouteTimeoutSeconds 1400`.
   - Querneigung blieb bei 17° statt bis 30° („kleinste Kurve“ nicht erreicht). Ursache vermutlich `HeadingTurnController` (`Autopilot.cs` ab ca. Zeile 1033): `anticipatedTurnRate` und `speedFactor` halten die Solldrehrate klein. Waypoint setzt Bank-Limit 30° (`Waypoint.cs` ca. 762–787), `FlyByDesignBankDegrees = 27`.
   - ALT/HDG-Tuning soll unverändert bleiben, deshalb nur analysieren und eine Lösung abstimmen.
2. **Gelände (Harz):** 233 ft Unterschreitung bei Grenze 200 ft. Ursache vermutlich die Steigleistungsgrenze (Vollgas, 71 kt). Prüfen in `AutoTerrain.cs` (Vorausschau, C152-Profilwert), danach `-Ab Gelaende` wiederholen.
3. **Nick-Ruck beim Abfangen** (Nick −0,2 → −1,2 → 0,1°): beobachtet, nicht kritisch. Nur bei Bedarf untersuchen.
4. **Dokumentation:** Gesamtbewertung `Protokoll\<Datum>_c152_Gesamtbewertung\Gesamtbewertung.md` schreiben. `.github\copilot-instructions.md` (C152-Stand, Prüfpunkt 6) und die Anleitungen (Landung/Abfangen) aktualisieren.

## Morgen: Gegenproben C172 und Vision Jet

Die neue Abfangkurve ist gemeinsamer Code mit Standardparametern. λ ergibt sich aus `ClimbSpeedKnots`. Im Sim war bisher nur die C152 geladen, die beiden anderen Typen sind mit der neuen Kurve **ungetestet**.

**Vorbereitung:** Im Sim zuerst die C172, danach den Vision Jet laden. Das Flugzeug steht dann auf der Bahn bereit.

**Test je Typ:** nur die Landung, mit dem bekannten Aufruf:

```
Flugtest\Flugtest.ps1 -Ab Landung -Referenz Protokoll\2026-11-30_18-12-25_c152_lauf1 -Zusatz <typ>_landung_EDDV -LandingIcao EDDV -LandingStartLat 52.445 -LandingStartLon 10.008 -LandingStartAltFeet 3200 -LandingStartHeading 270
```

Falls ein Typ-spezifischer Referenz-Snapshot existiert (z. B. `c172_lauf2`), diesen statt des C152-Snapshots verwenden.

**Prüfkriterien:**

| Kriterium | C172 | Vision Jet |
|---|---|---|
| Aufsetzen hinter P4 | 30–70 m | 30–70 m |
| Sinkrate beim Aufsetzen | weich (VS-Richtwert ok) | weich (VS-Richtwert ok) |
| Prellen | 0 | 0 |
| Schubcut | Standard 5 ft | 30 ft, Leerlauf bleibt ≥ 10 % |
| Besonderheit | Bahnlänge prüfen | Endanflug 105 kt, λ ≈ 81 m, Abfangbeginn früher |

**Falls ein Typ außerhalb des Fensters liegt:**
- Zuerst nur Profilwerte anpassen (`AircraftProfile.cs`: `LandingThrottleCutAglFeet`, ggf. Aufsetzziel / `FlareTimeConstantSeconds`), nicht den gemeinsamen Code.
- Die C152 darf dabei nicht schlechter werden.
- Danach den Typ wiederholen, bis das Fenster erreicht ist.

**Auswertung:** Die Aufsetzposition steht nicht in `kennzahlen.json`. Das Hilfsskript `touch.py` ist gelöscht. Es rechnete aus `flugdaten.csv` die Position hinter P4 aus (P4 für EDDV 27R: lat 52.4669541, lon 9.6997960, Kurs 272.583). Falls es wieder gebraucht wird, neu schreiben oder fest in `Flugtest\Bericht.py` als Kennzahl einbauen.

## Hinweise für den Testbetrieb

- Prozesse nur per ausdrücklicher PID beenden (nie per Namens- oder Befehlszeilenfilter).
- Das Debug-Log (`app-debug.log`) ist unvollständig. Auswertung nur über `flugdaten.csv` und `kennzahlen.json`.
- Das Testskript startet AutoFly, Probe und dbwin selbst und beendet alte Instanzen.
- Ein Landelauf dauert ca. 10–12 Minuten.
- Am Ende jeder Auswertung: klare Aussage „Es ist noch was zu verbessern“ oder „Es ist nichts zu verbessern“.
