using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace AutoFly;

/// <summary>
/// Flugzeugabhängige Reglerwerte. Standardwerte sind die für die Cessna 172 abgestimmten Werte;
/// andere Typen werden über den Titel (Teilzeichenfolge) zugeordnet. Optional überschreibt
/// aircraft-profiles.json im Programmverzeichnis oder ergänzt Profile (Schlüssel = Titelteil).
/// </summary>
public sealed record AircraftProfile
{
    public string Name { get; init; } = "Standard (Cessna 172)";
    // Autostart-Anfangssteigflug: I-Verstärkung, Nickraten-Vorhalt und Sollnase je kt Abweichung von Vy+5.
    public double ClimbPitchIntegralGain { get; init; } = 0.002;
    public double ClimbPitchLeadSeconds { get; init; } = 2.0;
    public double ClimbPitchPerKnotDegrees { get; init; } = 0.25;
    // 0 = Nickrate nur aus direkt aufeinanderfolgenden Samples (50..250 ms, Verhalten der Cessna 172).
    // > 0 = Nickrate über mindestens dieses Zeitfenster; bei Samples unter 50 ms bleibt der Vorhalt sonst wirkungslos.
    public double ClimbPitchRateWindowSeconds { get; init; } = 0.0;
    // Manche Modelle (z. B. Vision Jet) ignorieren das Schreiben von GENERAL ENG THROTTLE LEVER POSITION;
    // dort wirkt nur das Event THROTTLEn_SET (0..16383).
    public bool ThrottleViaEvent { get; init; } = false;
    // Modelle, die das Schreiben von ELEVATOR/AILERON/RUDDER POSITION ignorieren (A310): Ruder per AXIS_*_SET-Ereignis.
    public bool ControlSurfacesViaAxisEvents { get; init; } = false;
    // Modelle, die das Schreiben von ELEVATOR TRIM POSITION ignorieren (A310): Trimmung per AXIS_ELEV_TRIM_SET. Wert = Trimmwinkel in
    // Radiant, der dem Achsen-Vollausschlag 16383 entspricht (A310 gemessen 14 Grad); 0 = SimVar schreiben.
    public double PitchTrimAxisFullScaleRadians { get; init; } = 0.0;
    // Gemessenes Verhältnis Hebelposition / Sollwert bei THROTTLEn_SET (Vision Jet 0,96, Longitude 0,927). Die Istwert-Rückführung
    // des Autostarts stagniert sonst bei einem Gleichgewichtspunkt unterhalb des Startschubs.
    public double ThrottleEventLeverGain { get; init; } = 0.96;
    // Gemessene Kennlinie von THROTTLEn_SET (Wert in %) auf die Hebelposition (%), jeweils aufsteigend (A310: Wert 0 ergibt Hebel 36 %).
    // Gesetzt = ersetzt ThrottleEventLeverGain; Sollwerte unter ThrottleEventCutBelowPercent gehen als THROTTLE_CUT auf Leerlauf.
    public double[]? ThrottleEventCurveValues { get; init; }
    public double[]? ThrottleEventCurveLevers { get; init; }
    public double ThrottleEventCutBelowPercent { get; init; } = 0.0;
    // Gesetzt: Der Autostart rampt den Schubbefehl mit dieser Rate (%/s) vom letzten Befehl; sonst Istwert + 10 %/s (der A310-Hebel folgt
    // einem Befehl nur mit ca. 3 s Verzögerung, die Istwert-Rückführung ergab 0,45 %/s und der Start brach an der Bahnreserve ab).
    public double? AutostartThrottleRampPercentPerSecond { get; init; }
    // Gesetzt: ersetzt DESIGN SPEED MIN ROTATION des Modells als Rotationsgeschwindigkeit (A310: Modell 125 kt, gemessen hebt er
    // von Hand bei ca. 155 kt IAS mit Klappen 2 ab; bei 125 kt gab es keine Wirkung des Höhenruders).
    public double? AutostartRotationSpeedKnots { get; init; }
    // Klappenstufe für den Start über die Standard-Events FLAPS_1/FLAPS_2 (A310 startet von Hand mit Stufe 2).
    public int AutostartTakeoffFlapsStage { get; init; } = 1;
    // Modelle, deren Klappen, Fahrwerk und Parkbremse nur auf MSFS-Eingabeereignisse reagieren (Name des Input Events).
    // Klappenwahl: Wert = Stufe (0, 1, 2), Fahrwerkshebel: 0 = ein, 1 = aus, Parkbremse: 0 = gelöst, 1 = gesetzt.
    public string? FlapSelectorInputEvent { get; init; }
    public string? GearLeverInputEvent { get; init; }
    public string? ParkingBrakeInputEvent { get; init; }
    // > 0: Die Trimschrittweite der Höhenregelung wird oberhalb dieser IAS mit (Referenz/IAS)^2 verkleinert, weil die
    // Höhenruderwirkung mit dem Staudruck steigt. 0 = unverändert (Cessna 172).
    public double PitchTrimReferenceSpeedKnots { get; init; } = 0.0;
    public double PitchTrimMinimumScale { get; init; } = 0.15;
    // > 0: Sollgeschwindigkeit der Schubregelung (IAS) statt DESIGN SPEED VC. Der Jet erreicht VC (305 kt) in der
    // Reiseflughöhe der Tests nicht; der Schub bliebe auf 100 % und liefe in den Überschwindigkeitsschutz.
    public double AutoThrottleTargetKnots { get; init; } = 0.0;
    // > 0: Höhenvorhalt der ALT-Regelung in Sekunden (Soll-VS aus Höhenabweichung minus VS*Vorhalt).
    public double AltitudeLeadSeconds { get; init; } = 0.0;
    // Faktor auf die Schrittweite der Schubregelung je Regelschritt (1 = unverändert). Kleinere Werte verhindern, dass der Jet
    // mit grober Schubstufung 65-91 % pendelt und damit die Höhen-/Nickregelung anregt.
    public double AutoThrottleStepScale { get; init; } = 1.0;
    // Totzone der Schubregelung um die Sollgeschwindigkeit in kt (2 = bisheriges Verhalten). Eine größere Totzone hält den Schub
    // im Reiseflug konstant; sonst moduliert der Schub im Takt der VS-Schwingung (IAS folgt der VS) und fachte sie an.
    public double AutoThrottleDeadbandKnots { get; init; } = 2.0;
    // Fester Schub bei großen Höhenänderungen (beide > 0 = aktiv): Steigen mit ...ClimbPercent, Sinken mit ...DescentPercent, bis nur
    // noch ...RegulateFraction der Strecke zur Sollhöhe fehlt; danach regelt die normale Schubregelung. Aktiv ab ...MinimumFeet
    // Abweichung beim Setzen der Sollhöhe; bei IAS > Soll + 15 kt endet der feste Schub. 0 = aus (Cessna 172/152 unverändert).
    public double AutoThrottleFixedClimbPercent { get; init; } = 0.0;
    public double AutoThrottleFixedDescentPercent { get; init; } = 0.0;
    public double AutoThrottleFixedMinimumFeet { get; init; } = 1000.0;
    public double AutoThrottleFixedRegulateFraction { get; init; } = 0.2;
    // Der feste Schub endet vorzeitig, wenn IAS um mehr als diesen Wert über der Sollgeschwindigkeit liegt (0 = nie; dann schützt nur VNE).
    public double AutoThrottleFixedSpeedExitKnots { get; init; } = 35.0;
    // true: Die VS-Vorsteuerung wirkt nur, wenn die VS zur Sollhöhe hin zeigt (sonst 0). Standard false = unverändert.
    public bool AutoThrottleFeedforwardOnlyTowardTarget { get; init; }
    // < 0: tatsächliche untere Trimmgrenze in Grad (sie liegt tiefer als die SimVar-Grenze); 0 = SimVar-Grenze.
    public double PitchTrimMinimumDegrees { get; init; }
    public double AutoThrottleFixedSlewPercentPerSecond { get; init; } = 6.0;
    // > 0: glatte Schubregelung statt der Stufenregelung: außerhalb der Totzone steigt/sinkt der Schub mit diesem Wert in
    // %/s je kt Abweichung der gefilterten IAS (höchstens ...MaxSlewPercentPerSecond), innerhalb bleibt er konstant.
    // 0 = Stufenregelung (Cessna 172/152 unverändert).
    public double AutoThrottleIntegralGain { get; init; } = 0.0;
    public double AutoThrottleMaxSlewPercentPerSecond { get; init; } = 1.5;
    public double AutoThrottleSpeedFilterSeconds { get; init; } = 8.0;
    // Glatte Regelung: Schubanteil in %-Punkten je ft/min gefilterter VS (Energiebilanz: Steigen braucht mehr, Sinken weniger
    // Schub). Der Schub folgt so dem Profil der Höhenänderung, ohne auf die IAS-Schwingung zu reagieren.
    public double AutoThrottleVerticalSpeedFeedforward { get; init; } = 0.0;
    // Wie oben für negative VS (Sinkflug); 0 = gleicher Wert. Beim Sinken liegt der Schub weiter unter dem Reiseflugschub als beim
    // Steigen darüber (Jet: Leerlauf bei -2000 ft/min, Steigschub nur ca. +16 Punkte bei +2000 ft/min).
    public double AutoThrottleVerticalSpeedFeedforwardDescent { get; init; } = 0.0;
    // Grenzen der Schubbasis (Schub bei VS 0) der glatten Regelung gegen Aufwickeln bei langer IAS-Abweichung; Standard = unbegrenzt.
    public double AutoThrottleBaseMinimumPercent { get; init; } = -100.0;
    public double AutoThrottleBaseMaximumPercent { get; init; } = 200.0;
    // Dämpfungsanteil der VS-Änderungsrate in der Höhenregelung relativ zum Fehlerterm (2 = bisheriges Verhalten).
    public double PitchTrimRateDamping { get; init; } = 2.0;
    // Mehrfaches der Trimmschrittweite bei kleiner VS-Abweichung (unter 300 ft/min, volle Wirkung bei 0); 1 = unverändert.
    // Mit niedriger Fahrtskalierung nähert sich der Jet der Sollhöhe sonst nur kriechend und mit lang nachlaufender VS.
    public double PitchTrimFineGain { get; init; } = 1.0;
    // Stufige Verstärkung nach Höhenabweichung |Soll-Ist|: bis PitchTrimNearAltitudeFeet Faktor 1, ab PitchTrimFarAltitudeFeet
    // PitchTrimFarGain, dazwischen linear (1 = unverändert; Cessna 172/152 unverändert).
    public double PitchTrimFarGain { get; init; } = 1.0;
    public double PitchTrimNearAltitudeFeet { get; init; } = 100.0;
    public double PitchTrimFarAltitudeFeet { get; init; } = 500.0;
    // Erlaubte Soll-VS entgegen dem Vorzeichen der Höhenabweichung (ft/min): 0 = nie sinken unter der Sollhöhe und nie steigen
    // darüber; größer erlaubt dem Höhenvorhalt, vor der Sollhöhe bis zu diesem Wert zu bremsen.
    public double AltitudeCounterVerticalSpeedFeetPerMinute { get; init; } = 0.0;
    // Maximale Soll-VS der Höhenregelung (ft/min) bei über 250 ft Abweichung, voll bei 1000 ft; 1000 = unverändert. Auch die
    // Notfallgrenze der VS-Dämpfung wird auf diesen Wert angehoben.
    public double AltitudeMaxVerticalSpeedFeetPerMinute { get; init; } = 1000.0;
    // > 0: Trim-Vorsteuerung bei Fahrtänderung in Grad·kt²: Gleichgewichtstrimmung ≈ c + K/IAS² (Jet: 2,15e5 aus Flugmessung
    // 231/143/125 kt). 0 = keine Vorsteuerung (Cessna 172/152 unverändert).
    public double PitchTrimSpeedFeedforward { get; init; } = 0.0;
    // > 0: Endanfluggeschwindigkeit (IAS) der Auto-Landung statt DESIGN SPEED CLIMB (Vy); P1-P3 = Wert + 20 kt.
    public double LandingFinalSpeedKnots { get; init; } = 0.0;
    // > 0: Geschwindigkeit beim Ausrichten (A/THR-Ziel) und Bezugsgeschwindigkeit statt DESIGN SPEED VC.
    public double LandingAlignmentSpeedKnots { get; init; } = 0.0;
    // Klappenwahlhebel-Wert je AutoLand-Klappenstufe 0..3 (Stufe 3 = voll); null = Standard-Events.
    public int[]? LandingFlapSelectors { get; init; }
    // Untere Schubgrenze (%) der Landeregelung; der Jet muss auf die Klappenfreigabegeschwindigkeit abbremsen können.
    public double LandingMinimumThrottlePercent { get; init; } = 25.0;
    // Höhe über Grund (ft) der Schubabschaltung vor dem Aufsetzen. Der Jet zeigt am Boden ca. 3 ft AGL und schwebt im
    // Bodeneffekt mit 66-74 % Schub bei 6,5-12 ft über die Bahn (Cut bei 9 ft: 15 s Schweben, Aufsetzen bei 62 % der
    // Bahn statt bei 20 %); Leerlauf daher schon beim Abfangen (ca. 30 ft, etwa an der Schwelle).
    public double LandingThrottleCutAglFeet { get; init; } = 5.0;
    // Schub (%) nach der Schubabschaltung; der Jet soll nie auf 0 % gehen (Leerlauf-Untergrenze 10 %).
    public double LandingCutThrottlePercent { get; init; } = 0.0;
    // Teil des Flugzeugnamens in aircraft-speeds.csv (neben der EXE); ohne Angabe werden die Wörter des Namens mit dem
    // Flugzeugtitel verglichen.
    public string? SpeedTableKey { get; init; }
    // true: Die Startautomatik schaltet bei der Übergabe (200 ft) die Schubregelung ein. Der Jet beschleunigte mit dem Startschub
    // (91 %) im Steigflug/Reiseflug bis 250 kt (VMO) und schwang dann in der Höhen- und Nickregelung (2000 -> 2460 ft).
    public bool AutoThrottleAfterHandover { get; init; } = false;
    // true: Die Auto-Landung setzt Klappenstufen erst bei IAS <= VFE der Stufe (Tabelle). Beim Jet erprobt; bei C172/C152
    // liegt die Zielgeschwindigkeit 94/87 kt über VFE 85 kt der Stufen 2/3 bzw. 1; dort bis zum nächsten Test aus.
    public bool EnforceFlapSpeedLimits { get; init; } = false;
    /// <summary>Geschwindigkeitsgrenzen aus aircraft-speeds.csv (null = Flugzeugtyp nicht in der Datei).</summary>
    [JsonIgnore]
    public AircraftSpeeds? Speeds { get; init; }

    /// <summary>Begrenzt eine Sollgeschwindigkeit auf VNO (bzw. VNE/VMO minus 15 kt).</summary>
    public double LimitSpeedTarget(double targetKnots) =>
        Speeds is { CruiseCeilingKnots: > 0 } speeds ? Math.Min(targetKnots, speeds.CruiseCeilingKnots) : targetKnots;

    /// <summary>Über VNE/VMO minus 5 kt: Schub zurücknehmen.</summary>
    public bool IsOverspeed(double indicatedAirspeedKnots) =>
        Speeds is { OverspeedKnots: > 0 } speeds && double.IsFinite(indicatedAirspeedKnots) &&
        indicatedAirspeedKnots > speeds.OverspeedKnots;

    public bool GearRetractionAllowed(double indicatedAirspeedKnots) =>
        Speeds is not { GearRetractMaxKnots: > 0 } speeds || !double.IsFinite(indicatedAirspeedKnots) ||
        indicatedAirspeedKnots <= speeds.GearRetractLimitKnots;

    /// <summary>Ausfahren des Einziehfahrwerks nur bis VLO aus minus 10 %; ohne Angabe immer erlaubt.</summary>
    public bool GearExtensionAllowed(double indicatedAirspeedKnots) =>
        Speeds is not { GearExtendMaxKnots: > 0 } speeds || !double.IsFinite(indicatedAirspeedKnots) ||
        indicatedAirspeedKnots <= speeds.GearExtendLimitKnots;

    /// <summary>true bei Einziehfahrwerk mit VLO aus und IAS <= VLO aus: das Fahrwerk darf als Bremse ausgefahren werden.</summary>
    public bool GearBrakeAllowed(double indicatedAirspeedKnots) =>
        Speeds is { GearExtendMaxKnots: > 0 } speeds && double.IsFinite(indicatedAirspeedKnots) &&
        indicatedAirspeedKnots <= speeds.GearExtendLimitKnots;

    /// <summary>VFE der AutoLand-Klappenstufe 1..3 (0 = keine Angabe).</summary>
    public double LandingFlapLimitKnots(int stage) =>
        Speeds == null || stage <= 0 ? 0.0 : Speeds.FlapLimitKnots(LandingFlapSelector(stage) ?? stage);

    public bool LandingFlapSpeedAllowed(int stage, double indicatedAirspeedKnots)
    {
        if (!EnforceFlapSpeedLimits)
            return true;
        double limit = LandingFlapLimitKnots(stage);
        return limit <= 0 || !double.IsFinite(indicatedAirspeedKnots) || indicatedAirspeedKnots <= limit;
    }

    public int? LandingFlapSelector(int stage) =>
        LandingFlapSelectors is { Length: > 0 } selectors ? selectors[Math.Clamp(stage, 0, selectors.Length - 1)] : null;

    public double PitchTrimGainScale(double indicatedAirspeedKnots)
    {
        if (PitchTrimReferenceSpeedKnots <= 0.0 || !double.IsFinite(indicatedAirspeedKnots) ||
            indicatedAirspeedKnots <= PitchTrimReferenceSpeedKnots)
            return 1.0;
        double ratio = PitchTrimReferenceSpeedKnots / indicatedAirspeedKnots;
        return Math.Max(PitchTrimMinimumScale, ratio * ratio);
    }

    public static AircraftProfile Default { get; } = new();

    private static string? activeTitle;
    private static AircraftProfile active = Default;
    /// <summary>Profil des aktuell gemeldeten Flugzeugs (gesetzt aus der TITLE-Telemetrie).</summary>
    public static AircraftProfile Active => active;

    public static void SetActiveTitle(string? title)
    {
        if (string.Equals(title, activeTitle, StringComparison.Ordinal))
            return;
        active = Resolve(title);
        activeTitle = title;
        Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Profil] {title}: {active.Name}, Schub per Event={active.ThrottleViaEvent}");
        Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Profil] V-Speeds: {(active.Speeds?.ToString() ?? "nicht in der Tabelle")}");
    }

    // Cessna 152: leichter und träger gedämpft; Messung c152b zeigte Phugoide (Nase hoch 10,5 -> 2,8 -> 11 Grad)
    // bei der Standard-Dämpfung. Stärkerer Nickraten-Vorhalt und schwächere Geschwindigkeitskopplung.
    private static readonly Dictionary<string, AircraftProfile> BuiltIn = new(StringComparer.OrdinalIgnoreCase)
    {
        ["C152"] = new AircraftProfile
        {
            Name = "Cessna 152",
            SpeedTableKey = "152",
            ClimbPitchIntegralGain = 0.003,
            ClimbPitchLeadSeconds = 4.0,
            ClimbPitchPerKnotDegrees = 0.15,
            ClimbPitchRateWindowSeconds = 0.1,
            // Messung c152_landung1: Beim Abfangen schwebte die C152 bei 6 ft AGL (Bodeneffekt) mit 87-90 % Schub über 7 s
            // über die Bahn und prellte; Schubabschaltung daher schon bei 12 ft (Aufsetzen bei 28 % statt 20 % der Bahn).
            LandingThrottleCutAglFeet = 12.0
        },
        ["Vision Jet"] = new AircraftProfile
        {
            Name = "Cirrus Vision Jet",
            SpeedTableKey = "Vision Jet",
            EnforceFlapSpeedLimits = true,
            AutoThrottleAfterHandover = true,
            ClimbPitchRateWindowSeconds = 0.1,
            ClimbPitchLeadSeconds = 3.0,
            PitchTrimReferenceSpeedKnots = 110.0,
            AutoThrottleTargetKnots = 200.0,
            AutoThrottleDeadbandKnots = 5.0,
            AltitudeMaxVerticalSpeedFeetPerMinute = 2000.0,
            // Glatte Schubregelung: fester Steig-/Sinkschub (unterhalb des Hebel-Rastpunkts bei ca. 92 %),
            // VS-Vorsteuerung und langsamer Integrator statt Stufenregler (der schwang im Takt der VS).
            AutoThrottleFixedClimbPercent = 90.0,
            AutoThrottleFixedDescentPercent = 20.0,
            AutoThrottleFixedSlewPercentPerSecond = 3.0,
            AutoThrottleVerticalSpeedFeedforward = 0.008,
            AutoThrottleVerticalSpeedFeedforwardDescent = 0.0275,
            AutoThrottleIntegralGain = 0.015,
            AutoThrottleMaxSlewPercentPerSecond = 0.5,
            AutoThrottleSpeedFilterSeconds = 10.0,
            AltitudeLeadSeconds = 6.0,
            PitchTrimSpeedFeedforward = 0.0,
            LandingFinalSpeedKnots = 105.0,
            LandingAlignmentSpeedKnots = 130.0,
            LandingFlapSelectors = [0, 1, 1, 2],
            LandingMinimumThrottlePercent = 10.0,
            LandingCutThrottlePercent = 10.0,
            LandingThrottleCutAglFeet = 30.0,
            ThrottleViaEvent = true,
            FlapSelectorInputEvent = "SF50_HANDLING_FLAP_SELECTOR",
            GearLeverInputEvent = "SF50_HANDLING_LANDING_GEAR_LEVER",
            ParkingBrakeInputEvent = "SF50_HANDLING_PARKING_BRAKE"
        },
        // Cessna Citation Longitude (Asobo, MSFS 2024): erste Werte aus dem Vision-Jet-Profil; Werte werden im Standard-Flugtest erprobt.
        ["Longitude"] = new AircraftProfile
        {
            Name = "Cessna Citation Longitude",
            SpeedTableKey = "Longitude",
            EnforceFlapSpeedLimits = true,
            AutoThrottleAfterHandover = true,
            ClimbPitchRateWindowSeconds = 0.1,
            ClimbPitchLeadSeconds = 3.0,
            PitchTrimReferenceSpeedKnots = 130.0,
            AutoThrottleTargetKnots = 220.0,
            AutoThrottleDeadbandKnots = 5.0,
            AltitudeMaxVerticalSpeedFeetPerMinute = 2000.0,
            AutoThrottleFixedClimbPercent = 65.0,
            AutoThrottleFixedDescentPercent = 20.0,
            AutoThrottleFixedSlewPercentPerSecond = 3.0,
            AutoThrottleVerticalSpeedFeedforward = 0.008,
            AutoThrottleVerticalSpeedFeedforwardDescent = 0.0275,
            AutoThrottleIntegralGain = 0.03,
            AutoThrottleMaxSlewPercentPerSecond = 1.0,
            AutoThrottleSpeedFilterSeconds = 10.0,
            // Gemessen (Lauf longitude_komplett1): Reiseflug mit 205 kt braucht ca. 40-45 % Schub; die Basis darf nicht höher liegen,
            // sonst beschleunigt die Maschine beim Einfangen auf 265 kt und überschwingt die Sollhöhe um über 200 ft.
            AutoThrottleBaseMinimumPercent = 30.0,
            AutoThrottleBaseMaximumPercent = 50.0,
            // Bei 245 kt skaliert die Trimmverstärkung auf ca. 0,28; die Feinkorrektur kroch dort 25-40 ft unter die Sollhöhe.
            PitchTrimFineGain = 2.5,
            AltitudeLeadSeconds = 6.0,
            // Läufe lng_landung_v120 (Endanflug 120 kt) und lng_landung_cut60 (Schubcut 60 ft) waren schlechter: Klappenfreigabe nicht erreicht
            // bzw. hartes Aufsetzen (-984 ft/min, 2,1 g). Bester Stand: 130 kt / Cut 30 ft (aufgesetzt ca. 120 m hinter P4).
            LandingFinalSpeedKnots = 130.0,
            LandingAlignmentSpeedKnots = 160.0,
            LandingMinimumThrottlePercent = 10.0,
            LandingCutThrottlePercent = 10.0,
            LandingThrottleCutAglFeet = 30.0,
            // Gemessen (Probe jet/brk): Die Schub-SimVar wird überschrieben, nur THROTTLE_SET wirkt; PARKING_BRAKE_SET kippt die
            // Parkbremse nur ~40 ms, nur das Input-Event löst sie. Klappen (FLAPS_UP/FLAPS_INCR) wirken über Standard-Events.
            ThrottleViaEvent = true,
            ThrottleEventLeverGain = 0.927,
            ParkingBrakeInputEvent = "LNG_BRAKES_PARKING_BRAKE"
        },
        // Airbus A310 (MSFS 2024): Startwerte aus dem Longitude-Profil; werden im Standard-Flugtest erprobt. Gemessen (Probe jet/brk/gear):
        // nur THROTTLEn_SET wirkt (SimVar wird zurückgeschrieben); Wert 0 ergibt Hebel 36 % (N1 48 %), Leerlauf nur über THROTTLE_CUT.
        // Parkbremse (PARKING_BRAKE_SET) und Klappen (FLAPS_UP/1/2/3) wirken über Standard-Events; Hebel bis 101,9 % (Wert 100).
        ["A310"] = new AircraftProfile
        {
            Name = "Airbus A310",
            SpeedTableKey = "A310",
            EnforceFlapSpeedLimits = true,
            AutoThrottleAfterHandover = true,
            ClimbPitchRateWindowSeconds = 0.1,
            ClimbPitchLeadSeconds = 3.0,
            PitchTrimReferenceSpeedKnots = 140.0,
            AutoThrottleTargetKnots = 230.0,
            AutoThrottleDeadbandKnots = 5.0,
            AltitudeMaxVerticalSpeedFeetPerMinute = 2000.0,
            // Steigflug: 95 % Schub, bis 70 % der Strecke zur Sollhöhe erreicht sind (Lauf 7: Schub fiel schon bei 600 ft auf 45 %).
            AutoThrottleFixedClimbPercent = 95.0,
            AutoThrottleFixedRegulateFraction = 0.3,
            // Die Trimmung des A310 reicht nur von -3 bis +14 Grad (gemessen); über ca. 265 kt reicht die Nase-unten-Trimmung nicht mehr
            // (Lauf 8: 100 % Schub, 320 kt, Steigflug mit 8000 ft/min bis 7800 ft). Der feste Schub endet daher bei IAS > Soll + 35 kt.
            PitchTrimMinimumDegrees = -3.0,
            AutoThrottleFeedforwardOnlyTowardTarget = true,
            AutoThrottleFixedDescentPercent = 15.0,
            AutoThrottleFixedSlewPercentPerSecond = 3.0,
            AutoThrottleVerticalSpeedFeedforward = 0.008,
            AutoThrottleVerticalSpeedFeedforwardDescent = 0.0275,
            // Lauf 6: Nach dem Steigflug fiel der Schub auf 39 % (Basis-Untergrenze 30 %), IAS sank von 280 auf 204 kt und die Maschine
            // verlor 400 ft unter der Sollhöhe. Waagerecht braucht der A310 bei 204 kt ca. 54 %, bei 230 kt ca. 60 %.
            AutoThrottleIntegralGain = 0.06,
            AutoThrottleMaxSlewPercentPerSecond = 1.5,
            AutoThrottleSpeedFilterSeconds = 10.0,
            AutoThrottleBaseMinimumPercent = 45.0,
            AutoThrottleBaseMaximumPercent = 85.0,
            PitchTrimFineGain = 2.0,
            AltitudeLeadSeconds = 6.0,
            LandingFinalSpeedKnots = 138.0,
            LandingAlignmentSpeedKnots = 185.0,
            LandingMinimumThrottlePercent = 10.0,
            LandingCutThrottlePercent = 10.0,
            // Die Radhöhe am Boden beträgt 15 ft AGL.
            LandingThrottleCutAglFeet = 45.0,
            ThrottleViaEvent = true,
            ControlSurfacesViaAxisEvents = true,
            PitchTrimAxisFullScaleRadians = 14.0 * Math.PI / 180.0,
            ThrottleEventCurveValues = [0.0, 20.0, 50.0, 70.0, 100.0],
            ThrottleEventCurveLevers = [36.2, 50.0, 70.8, 84.6, 101.9],
            ThrottleEventCutBelowPercent = 20.0,
            AutostartThrottleRampPercentPerSecond = 25.0,
            AutostartRotationSpeedKnots = 150.0,
            AutostartTakeoffFlapsStage = 2,
            // GEAR_UP/GEAR_DOWN wirken am A310 nicht; nur der Input-Event des Fahrwerkshebels (0 = ein, 1 = aus).
            GearLeverInputEvent = "AIRLINER_GEAR_LEVER"
        },
        // Cessna 172: Standardwerte, nur die V-Speeds-Spalte wird zugeordnet.
        ["Skyhawk"] = new AircraftProfile { SpeedTableKey = "172" },
        ["172"] = new AircraftProfile { SpeedTableKey = "172" }
    };

    /// <summary>Ermittelt das Profil zum Flugzeugtitel; ohne Treffer gilt das Standardprofil.</summary>
    public static AircraftProfile Resolve(string? aircraftTitle)
    {
        if (string.IsNullOrWhiteSpace(aircraftTitle))
            return Default;
        AircraftProfile profile = ResolveProfile(aircraftTitle);
        return AircraftSpeedTable.Find(aircraftTitle, profile.SpeedTableKey) is { } speeds
            ? profile with { Speeds = speeds } : profile;
    }

    private static AircraftProfile ResolveProfile(string aircraftTitle)
    {
        Dictionary<string, AircraftProfile> table = new(BuiltIn, StringComparer.OrdinalIgnoreCase);
        try
        {
            string path = Path.Combine(AppContext.BaseDirectory, "aircraft-profiles.json");
            if (File.Exists(path))
            {
                var external = JsonSerializer.Deserialize<Dictionary<string, AircraftProfile>>(
                    File.ReadAllText(path), new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                if (external != null)
                    foreach (var entry in external)
                        table[entry.Key] = entry.Value;
            }
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - aircraft-profiles.json ignoriert: {ex.Message}");
        }
        foreach (var entry in table)
            if (aircraftTitle.Contains(entry.Key, StringComparison.OrdinalIgnoreCase))
                return entry.Value;
        return Default;
    }
}
