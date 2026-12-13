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
    public double LandingMinimumRunwayMeters { get; init; } = 1000.0;
    // Autostart-Anfangssteigflug: I-Verstärkung, Nickraten-Vorhalt und Sollnase je kt Abweichung von Vy+5.
    public double ClimbPitchIntegralGain { get; init; } = 0.002;
    public double ClimbPitchLeadSeconds { get; init; } = 2.0;
    public double ClimbPitchPerKnotDegrees { get; init; } = 0.25;
    public double? ClimbFlapsUpMinimumNoseUpDegrees { get; init; }
    // Fly-by-wire (A320neo): Der Stick fordert eine Nickrate und das Höhenruder integriert intern weiter; ein I-Regler auf dem Befehl
    // schwingt dort zum Doppelintegrator auf (Lauf Gesamt5: Stick 10 % hielt, Nase stieg bis 29 Grad). Gesetzt = Stick ohne Integration:
    // Stick (%) = Kp * (Sollnase - Nase) - Kd * Nickrate, mit Anstiegsbegrenzung und Grenze.
    public double? ClimbPitchStickPerDegree { get; init; }
    public double ClimbPitchStickPerDegreePerSecond { get; init; }
    public double ClimbPitchStickSlewPercentPerSecond { get; init; } = 10.0;
    public double ClimbPitchStickLimitPercent { get; init; } = 15.0;
    // 0 = Nickrate nur aus direkt aufeinanderfolgenden Samples (50..250 ms, Verhalten der Cessna 172).
    // > 0 = Nickrate über mindestens dieses Zeitfenster; bei Samples unter 50 ms bleibt der Vorhalt sonst wirkungslos.
    public double ClimbPitchRateWindowSeconds { get; init; } = 0.0;
    // Manche Modelle (z. B. Vision Jet) ignorieren das Schreiben von GENERAL ENG THROTTLE LEVER POSITION;
    // dort wirkt nur das Event THROTTLEn_SET (0..16383).
    public bool ThrottleViaEvent { get; init; } = false;
    public bool ThrottleViaExtendedAxis { get; init; }
    // A320neo: Schub nur per Dauerstrom AXIS_THROTTLE_SET (10 Hz, siehe ThrottleOutput); alle anderen Events und SimVars wirken nicht.
    public bool ThrottleViaAxisStream { get; init; }
    // A320neo: Der Bremsklappenhebel fährt beim Startlauf selbst aus (IAS ca. 74 kt, Wert 1,0, im Flug 0,25); SPOILERS_OFF wirkt nicht.
    // SPOILERS_SET 0 fährt ihn ein; der Autostart sendet es nur bei gemessenem Ausfahren (Steuerung und Nachlaufüberwachung).
    public bool AutostartRetractsSpoilers { get; init; }
    // Modelle, die das Schreiben von ELEVATOR/AILERON/RUDDER POSITION ignorieren: Ruder per AXIS_*_SET-Ereignis.
    public bool ControlSurfacesViaAxisEvents { get; init; } = false;
    // Modelle, die das Schreiben von ELEVATOR TRIM POSITION ignorieren: Trimmung per AXIS_ELEV_TRIM_SET. Wert = Trimmwinkel in
    // Radiant, der dem Achsen-Vollausschlag 16383 entspricht; 0 = SimVar schreiben.
    public double PitchTrimAxisFullScaleRadians { get; init; } = 0.0;
    // Fly-by-wire mit Autotrim (A320neo): die Trimmung folgt dem Befehl nur mit ca. 0,02 Grad/s, der Regler stand im Anschlag. Die Soll-VS
    // wird stattdessen über das Höhenruder (Seitenstick, Bruchteil 0..1) geregelt; neutraler Stick hält die aktuelle Bahn.
    public bool AltitudeHoldViaElevator { get; init; } = false;
    // Stickanteil je ft/min VS-Abweichung, Dämpfung je ft/min/s VS-Änderung und Grenze des Stickanteils.
    public double AltitudeElevatorGainPerFpm { get; init; } = 0.0001;
    public double AltitudeElevatorRateDamping { get; init; } = 0.0004;
    public double AltitudeElevatorLimit { get; init; } = 0.15;
    // Fly-by-wire (A320neo): Querruder-Achse ist ein Rollratenbefehl. Der Regler-Vollausschlag (Achseinheiten, 0 = aus dem Flächengewicht)
    // muss die Referenz-Rollrate des internen AP erreichen (ca. 6 Grad/s beim Einrollen; 30 % Achse gaben ca. 4 Grad/s).
    public double HeadingMaximumDeflection { get; init; } = 0.0;
    // Gemessenes Verhältnis Hebelposition / Sollwert bei THROTTLEn_SET (Vision Jet 0,96, Longitude 0,927). Die Istwert-Rückführung
    // des Autostarts stagniert sonst bei einem Gleichgewichtspunkt unterhalb des Startschubs.
    public double ThrottleEventLeverGain { get; init; } = 0.96;
    // Gemessene Kennlinie von THROTTLEn_SET (Wert in %) auf die Hebelposition (%), jeweils aufsteigend.
    // Gesetzt = ersetzt ThrottleEventLeverGain; Sollwerte unter ThrottleEventCutBelowPercent gehen als THROTTLE_CUT auf Leerlauf.
    public double[]? ThrottleEventCurveValues { get; init; }
    public double[]? ThrottleEventCurveLevers { get; init; }
    public double ThrottleEventCutBelowPercent { get; init; } = 0.0;
    // Gesetzt: Der Autostart rampt den Schubbefehl mit dieser Rate (%/s) vom letzten Befehl; sonst Istwert + 10 %/s (bei Hebeln, die einem
    // Befehl nur mit Verzögerung folgen, ergibt die Istwert-Rückführung eine zu kleine Rate).
    public double? AutostartThrottleRampPercentPerSecond { get; init; }
    public double AutostartTakeoffThrottleMaximumPercent { get; init; } = 97.0;
    public double AutostartTransitionBelowRotationKnots { get; init; }
    public double AutostartTransitionThrottlePercent { get; init; } = 100.0;
    public double? AutostartClimbThrottlePercent { get; init; }
    public double AutostartGearRetractionMinimumAglFeet { get; init; } = 100.0;
    public double AutostartHandoverMinimumAglFeet { get; init; }
    public double AutostartHandoverMinimumVerticalSpeedFpm { get; init; } = double.NegativeInfinity;
    // Fly-by-wire-Modelle (A320neo gemessen): ELEVATOR POSITION folgt dem Achsenbefehl am Boden nicht, die Rückführung des Istwerts
    // verhindert die Rotation (Abheben erst bei 205 kt). Gesetzt: Rotation integriert den eigenen Befehl, Verstärkung und Grenze
    // wirken nur auf die Rotationsphase.
    public bool AutostartRotationIntegratesCommand { get; init; }
    public double AutostartRotationGainScale { get; init; } = 1.0;
    public double AutostartRotationElevatorLimit { get; init; } = 1.0;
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
    // > 0: Obergrenze der Steigfahrt (DESIGN_SPEED_CLIMB) für die Steigsperre der Höhenregelung; sie darf nicht über der Soll-IAS
    // der Schubregelung liegen, sonst bleibt die Soll-VS unter der Sollhöhe bei 0. 0 = Simulatorwert (unverändert).
    public double ClimbSpeedMaximumKnots { get; init; }
    public double? ModelClimbSpeedFallbackKnots { get; init; }

    public double ResolveModelClimbSpeed(double simulatorKnots) =>
        double.IsFinite(simulatorKnots) && simulatorKnots > 0 ? simulatorKnots : ModelClimbSpeedFallbackKnots ?? simulatorKnots;
    // Größte Abweichung zwischen gemessenem Hebel und eigener Schubvorgabe, bis zu der die Vorgabe als Ausgangswert gilt. Liest der
    // Hebel im Flug einige Punkte über der Vorgabe, würde sonst der Messwert übernommen und der Schub nie sinken.
    public double AutoThrottleCommandTrustPercent { get; init; } = 6.0;
    // Größter gemessener Hebelwert, der noch als gültige Telemetrie gilt; darüber ruht die Schubregelung.
    public double ThrottleLeverValidMaximumPercent { get; init; } = 105.0;
    public double AutoThrottleFixedSlewPercentPerSecond { get; init; } = 6.0;
    public double? AutoThrottleSmoothSlewPercentPerSecond { get; init; }
    public double AutostartThrottleClimbReductionPercentPerSecond { get; init; }
    // Obergrenze des Hebels der Schubregelung in Prozent (100 = keine Begrenzung). Bei Airbus-Hebeln liegt über ca. 82 % die Raste FLX/MCT/TOGA;
    // die Regelung soll im Flug in der Steigrast (CL) bleiben.
    public double AutoThrottleMaximumPercent { get; init; } = 100.0;
    // > 0: profilspezifischer Integrator: außerhalb der Totzone steigt/sinkt der Schub mit diesem Wert in
    // %/s je kt Abweichung der gefilterten IAS (höchstens ...MaxSlewPercentPerSecond), innerhalb bleibt er konstant.
    // 0 = gemeinsamer stetiger PI-Regler.
    public double AutoThrottleIntegralGain { get; init; } = 0.0;
    public double AutoThrottlePiProportionalScale { get; init; } = 1.0;
    public double AutoThrottlePiIntegralScale { get; init; } = 1.0;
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
    public double PitchTrimRateDampingMinimumRange { get; init; }
    // Skaliert den Trimmschritt einschließlich Ratendämpfung und Notfallkorrektur.
    public double PitchTrimStepScale { get; init; } = 1.0;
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
    // Null behält die bisherige Wegpunktführung bei. Die Werte beschreiben die Kurvenauslegung, nicht den HDG-Regler.
    public double? WaypointTurnBankDegrees { get; init; }
    public double WaypointTurnResponseSeconds { get; init; } = 8.0;
    // > 0: Endanfluggeschwindigkeit (IAS) der Auto-Landung statt DESIGN SPEED CLIMB (Vy); P1-P3 = Wert + 20 kt (ohne Typwert approachSpeedKnots).
    public double LandingFinalSpeedKnots { get; init; } = 0.0;
    /// <summary>Typwert approachSpeedKnots (aircraft-speeds.json, Abschnitt autopilot): Soll-IAS P1-P3 und Klappenfreigabeband; 0 = DESIGN SPEED CLIMB + 20 kt.</summary>
    [JsonIgnore]
    public double LandingApproachSpeedKnots => Speeds?.Autopilot?.ApproachSpeedKnots ?? 0.0;
    /// <summary>Typwert finalApproachSpeedKnots: Soll-IAS P3-P4; 0 = Profilwert LandingFinalSpeedKnots bzw. DESIGN SPEED CLIMB.</summary>
    [JsonIgnore]
    public double LandingTypedFinalSpeedKnots => Speeds?.Autopilot?.FinalApproachSpeedKnots ?? 0.0;
    public double LandingThresholdSpeedKnots { get; init; }
    public int LandingThresholdSpeedMinimumFlapStage { get; init; }
    public double LandingTouchdownSpeedKnots { get; init; }
    public bool LandingBlendP3LateralGuidance { get; init; }
    // Direkte Querruderführung ab PA: Skalierung des Querruderbefehls und Sollbankgrenze (Standard unverändert 1 und 5 Grad).
    // A320neo: Der FBW-Rollratenbefehl unter ca. 0,1 Achse bleibt ohne Wirkung.
    public double LandingDirectAileronScale { get; init; } = 1.0;
    public double LandingDirectMaximumBankDegrees { get; init; } = 5.0;
    public double LandingDirectBankPerHeadingError { get; init; } = 0.5;
    public bool LandingRolloutTrackCenterline { get; init; }
    public bool LandingRolloutUsePositionDrift { get; init; }
    public bool LandingRolloutLightDifferentialBraking { get; init; }
    // > 0: Geschwindigkeit beim Ausrichten (A/THR-Ziel) und Bezugsgeschwindigkeit statt DESIGN SPEED VC.
    public double LandingAlignmentSpeedKnots { get; init; } = 0.0;
    public bool LandingSpeedBasedEntryRadius { get; init; }
    // > 0: Anflughöhe (PA und P1) über der Bahn in ft, überschreibt die Ableitung aus den Typdaten. Testvorschrift E: Klein 1500 ft, Groß 3000 ft.
    public double LandingApproachHeightOverrideFeet { get; init; }
    /// <summary>PA-/P1-Höhe über der Bahn: Klein 1500 ft, Groß 3000 ft (Typwert large der Autopilotdaten, sonst Profilwert).</summary>
    [JsonIgnore]
    public double LandingApproachHeightFeet => LandingApproachHeightOverrideFeet > 0 ? LandingApproachHeightOverrideFeet
        : Speeds?.Autopilot?.Large == true ? 3000.0 : 1500.0;
    // > 0: Querneigung (Grad), mit der der Eindrehradius geplant wird; ohne Angabe 16 Grad (Testvorschrift E: 15 bis 18 Grad).
    public double LandingEntryBankDegrees { get; init; }
    // Ohne Wirkung: Der Eindrehradius wird für alle Typen aus Querneigung und Ausrichtgeschwindigkeit berechnet.
    // (Das Feld LandingSpeedBasedEntryRadius oben bleibt nur für vorhandene Profildateien erhalten.)
    // > 0: Klappenstufe 1 wird ab P1 freigegeben, sobald IAS höchstens diesen Wert + 2 kt beträgt (Flugzeuge, bei denen ohne Klappen bei hoher
    // IAS der Alpha-floor auslöst). 0 = Freigabe ab P2 im Band +-2 kt um Endanflug + 20 kt (alle anderen Flugzeuge).
    public double LandingFlapGateSpeedKnots { get; init; } = 0.0;
    public double LandingFlapStageTwoSpeedBufferKnots { get; init; }
    public int LandingFinalFlapStage { get; init; } = 3;
    // Durchstarten (Testvorschrift F) gilt für alle Flugzeuge; false schaltet es für ein Profil ab.
    public bool LandingUseP3HighApproachGoAround { get; init; } = true;
    // > 0: Fahrtziel (IAS) des Durchstartens; ohne Angabe approachSpeedKnots des Typs, sonst höchstens 130 kt oder Endanflug + 20 kt.
    public double LandingGoAroundSpeedKnots { get; init; }
    /// <summary>Zielhöhe des Durchstartens über der Bahn: 2000 ft, Großflugzeug 3000 ft (Testvorschrift F).</summary>
    [JsonIgnore]
    public double LandingGoAroundHeightFeet => LandingApproachHeightFeet >= 3000.0 ? 3000.0 : 2000.0;
    public double LandingSpeedbrakeMaximumFraction { get; init; }
    public double LandingSpeedbrakeRampKnots { get; init; } = 20;
    public double LandingGroundContactConfirmSeconds { get; init; }
    public double LandingRolloutNoseDownMaximum { get; init; }
    public bool LandingRolloutBlendAtFirstContact { get; init; }
    public double LandingFlareAssistHeightFeet { get; init; }
    public double LandingFlareAssistHeightSlopePerSecond { get; init; } = 0.25;
    public double LandingFlareAssistBaseSinkFeetPerSecond { get; init; } = 3.0;
    public double LandingFlareAssistStartBeforeThresholdMeters { get; init; } = 300.0;
    public double LandingTouchdownOffsetMeters { get; init; }
    // Grenzen der AutoLand-Nickverstärkung (Höhenruder je Grad Nickfehler). Die frühere Online-Identifikation sprang zwischen 0,02 und 0,85;
    // jetzt gilt eine feste, fahrtskalierte Verstärkung, die hier je Flugzeug begrenzt werden kann.
    public double LandingPitchGainMinimum { get; init; } = 0.0;
    public double LandingPitchGainMaximum { get; init; } = double.PositiveInfinity;
    // Skalierung der Nickraten-Dämpfung und des Bias-Integrals des Landereglers (Standard 1 = unverändert).
    public double LandingPitchRateGainScale { get; init; } = 1.0;
    public double LandingPitchIntegralScale { get; init; } = 1.0;
    public double LandingFlarePitchGainScale { get; init; } = 1.0;
    public bool LandingPitchRateFromCurve { get; init; }
    public double LandingFlareIntegralFactor { get; init; } = 10.0;
    // Vorhalt der Landegeschwindigkeitsregelung in Sekunden (Fahrt + Vorhalt * Fahrtänderung); 0 = Ist-Fahrt.
    public double LandingSpeedLeadSeconds { get; init; } = 5.0;
    // Außerhalb dieses IAS-Überschusses im Endanflug hat der Abbau der Fahrt Vorrang vor der Ratendämpfung.
    public double LandingFinalDecelerationMarginKnots { get; init; } = double.PositiveInfinity;
    public double LandingEarlyDecelerationKnotsPerMeter { get; init; }
    public bool LandingUseIdleForConfirmedConfigurationOverspeed { get; init; }
    // Obere Schubgrenze (Befehl, %) der Landeregelung.
    public double LandingMaximumThrottlePercent { get; init; } = 100.0;
    public double LandingCaptureHeightCorrectionFeetPerSecond { get; init; }
    // Klappenwahlhebel-Wert je AutoLand-Klappenstufe 0..3 (Stufe 3 = voll); null = Standard-Events.
    public int[]? LandingFlapSelectors { get; init; }
    // Untere Schubgrenze (%) der Landeregelung; der Jet muss auf die Klappenfreigabegeschwindigkeit abbremsen können.
    public double LandingMinimumThrottlePercent { get; init; } = 25.0;
    public double LandingThrottleLeverValidMaximumPercent { get; init; } = 100.0;
    // Höhe über Grund (ft) der Schubabschaltung vor dem Aufsetzen. Der Jet zeigt am Boden ca. 3 ft AGL und schwebt im
    // Bodeneffekt mit 66-74 % Schub bei 6,5-12 ft über die Bahn (Cut bei 9 ft: 15 s Schweben, Aufsetzen bei 62 % der
    // Bahn statt bei 20 %); Leerlauf daher schon beim Abfangen (ca. 30 ft, etwa an der Schwelle).
    public double LandingThrottleCutAglFeet { get; init; } = 5.0;
    // Schub (%) nach der Schubabschaltung; der Jet soll nie auf 0 % gehen (Leerlauf-Untergrenze 10 %).
    public double LandingCutThrottlePercent { get; init; } = 0.0;
    // Teil des Flugzeugnamens in aircraft-speeds.json (neben der EXE); ohne Angabe werden die Wörter des Namens mit dem
    // Flugzeugtitel verglichen.
    public string? SpeedTableKey { get; init; }
    // true: Die Startautomatik schaltet bei der Übergabe (200 ft) die Schubregelung ein. Der Jet beschleunigte mit dem Startschub
    // (91 %) im Steigflug/Reiseflug bis 250 kt (VMO) und schwang dann in der Höhen- und Nickregelung (2000 -> 2460 ft).
    public bool AutoThrottleAfterHandover { get; init; } = false;
    // true: Die Auto-Landung setzt Klappenstufen erst bei IAS <= VFE der Stufe (Tabelle). Beim Jet erprobt; bei C172/C152
    // liegt die Zielgeschwindigkeit 94/87 kt über VFE 85 kt der Stufen 2/3 bzw. 1; dort aus.
    public bool EnforceFlapSpeedLimits { get; init; } = false;
    // true: Auch ohne EnforceFlapSpeedLimits werden Klappenstufe 2 und 3 nur bei IAS <= VFE der Tabelle (ohne den 10-%-Abschlag) ausgefahren (C172: 85 kt laut Handbuch).
    public bool EnforceFlapTableLimits { get; init; }
    // Fahrtziel und IAS-Obergrenze für das Fahrwerk ab P2; Klappen 2 bei P2, 3 in der Mitte P2–P3, voll bei P3. 0 = Standardfolge.
    public double LandingMidpointConfigurationKnots { get; init; }
    /// <summary>Geschwindigkeitsgrenzen aus aircraft-speeds.json (null = Flugzeugtyp nicht in der Datei).</summary>
    [JsonIgnore]
    public AircraftSpeeds? Speeds { get; init; }

    /// <summary>Typwerte des Autostart-Sollablaufs aus aircraft-speeds.json (null = keine eigenen Werte, es gelten die Standardwerte).</summary>
    [JsonIgnore]
    public AutostartTypeValues? AutostartTypeValues => Speeds?.Autostart;

    /// <summary>Begrenzt eine Sollgeschwindigkeit auf VNO (bzw. VNE/VMO minus 15 kt).</summary>
    public double LimitSpeedTarget(double targetKnots) =>
        Speeds is { CruiseCeilingKnots: > 0 } speeds ? Math.Min(targetKnots, speeds.CruiseCeilingKnots) : targetKnots;

    public double LimitAutoThrottleSpeedTarget(double targetKnots, double deadbandKnots)
    {
        double limited = LimitSpeedTarget(targetKnots);
        double start = AutoThrottleOverspeedProtection.StartSpeedKnots(Speeds?.OverspeedKnots ?? 0.0);
        return start > deadbandKnots ? Math.Min(limited, start - deadbandKnots) : limited;
    }

    /// <summary>Die hinterlegte VNE/VMO ist erreicht oder überschritten.</summary>
    public bool IsOverspeed(double indicatedAirspeedKnots) =>
        GetAutoThrottleOverspeedProtection(indicatedAirspeedKnots).AtOrAboveLimit;

    public AutoThrottleOverspeedProtection GetAutoThrottleOverspeedProtection(double indicatedAirspeedKnots) =>
        AutoThrottleOverspeedProtection.Evaluate(indicatedAirspeedKnots, Speeds?.OverspeedKnots ?? 0.0);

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
        {
            if (!EnforceFlapTableLimits || stage < 2 || !double.IsFinite(indicatedAirspeedKnots))
                return true;
            double tableLimit = LandingFlapLimitKnots(stage) / AircraftSpeeds.ConfigurationSafetyFactor;
            return tableLimit <= 0 || indicatedAirspeedKnots <= tableLimit;
        }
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
        Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Profil] {title}: {active.Name}, Schubausgabe={ThrottleOutput.EventPattern(active) ?? "SimVar"}");
        Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Profil] V-Speeds: {(active.Speeds?.ToString() ?? "nicht in der Tabelle")}");
    }

    // Aufsetz-IAS ca. 60 kt (Testvorschrift E: Kleinflugzeug setzt bei ca. 60 kt sanft auf, nie unter 1,2 x VS1 = ca. 57 kt); die Soll-IAS
    // fällt ab P4 linear auf diesen Wert. Letzter Lauf vor der Anpassung (c172_diag5): 67 kt.
    private static readonly AircraftProfile Cessna172 = new() { SpeedTableKey = "172", LandingTouchdownSpeedKnots = 60.0, EnforceFlapTableLimits = true };

    // Cessna 152: leichter und träger gedämpft; Messung c152b zeigte Phugoide (Nase hoch 10,5 -> 2,8 -> 11 Grad)
    // bei der Standard-Dämpfung. Stärkerer Nickraten-Vorhalt und schwächere Geschwindigkeitskopplung.
    private static readonly Dictionary<string, AircraftProfile> BuiltIn = new(StringComparer.OrdinalIgnoreCase)
    {
        ["AT802 Aerial Application Sprayer"] = new AircraftProfile
        {
            Name = "AT802 Aerial Application Sprayer",
            LandingRolloutTrackCenterline = true
        },
        ["C152"] = new AircraftProfile
        {
            Name = "Cessna 152",
            SpeedTableKey = "152",
            PitchTrimStepScale = 0.45,
            PitchTrimRateDampingMinimumRange = 120.0,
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
            AltitudeMaxVerticalSpeedFeetPerMinute = 1500.0,
            // Glatte Schubregelung: fester Steig-/Sinkschub (unterhalb des Hebel-Rastpunkts bei ca. 92 %),
            // VS-Vorsteuerung und langsamer Integrator statt Stufenregler (der schwang im Takt der VS).
            AutoThrottleFixedClimbPercent = 90.0,
            AutoThrottleFixedDescentPercent = 20.0,
            AutoThrottleFixedSlewPercentPerSecond = 3.0,
            AutoThrottleSmoothSlewPercentPerSecond = 1.5,
            AutoThrottleVerticalSpeedFeedforward = 0.004,
            AutoThrottleVerticalSpeedFeedforwardDescent = 0.007,
            AutoThrottleIntegralGain = 0.015,
            AutoThrottleMaxSlewPercentPerSecond = 0.5,
            AutoThrottleSpeedFilterSeconds = 10.0,
            AltitudeLeadSeconds = 10.0,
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
        // Airbus A320neo (MSFS 2024, Titel "A320neo V2"): Airbus-Großflugzeugklasse mit Asobo-Airliner-Steuerung;
        // Geschwindigkeiten und Konfiguration nach aircraft-speeds.json (VFE1 230, VLO aus 250, VLO ein 220)
        // und Trimmgrenzen des Modells (+13,5/-4 Grad). Werte werden im Standard-Flugtest erprobt.
        ["A320neo"] = new AircraftProfile
        {
            Name = "Airbus A320neo",
            SpeedTableKey = "A320neo",
            WaypointTurnBankDegrees = 27.0,
            EnforceFlapSpeedLimits = true,
            AutoThrottleAfterHandover = true,
            ClimbPitchRateWindowSeconds = 0.1,
            ClimbPitchLeadSeconds = 3.0,
            ClimbPitchStickPerDegree = 2.0,
            ClimbPitchStickPerDegreePerSecond = 1.5,
            PitchTrimReferenceSpeedKnots = 140.0,
            AutoThrottleTargetKnots = 230.0,
            AutoThrottleDeadbandKnots = 5.0,
            AltitudeMaxVerticalSpeedFeetPerMinute = 2000.0,
            AutoThrottleFixedClimbPercent = 95.0,
            AutoThrottleFixedRegulateFraction = 0.3,
            PitchTrimMinimumDegrees = -4.0,
            ClimbSpeedMaximumKnots = 215.0,
            AutoThrottleCommandTrustPercent = 20.0,
            ThrottleLeverValidMaximumPercent = 120.0,
            AutoThrottleFixedSpeedExitKnots = 15.0,
            AutoThrottleFeedforwardOnlyTowardTarget = true,
            AutoThrottleFixedDescentPercent = 15.0,
            AutoThrottleFixedSlewPercentPerSecond = 3.0,
            AutostartThrottleClimbReductionPercentPerSecond = 1.25,
            AutoThrottleVerticalSpeedFeedforward = 0.008,
            AutoThrottleVerticalSpeedFeedforwardDescent = 0.0275,
            AutoThrottleIntegralGain = 0.08,
            AutoThrottleMaxSlewPercentPerSecond = 3.0,
            AutoThrottleSpeedFilterSeconds = 6.0,
            AutoThrottleBaseMinimumPercent = 45.0,
            AutoThrottleBaseMaximumPercent = 85.0,
            AutoThrottleMaximumPercent = 75.0,
            PitchTrimFineGain = 2.0,
            AltitudeLeadSeconds = 6.0,
            LandingFinalSpeedKnots = 138.0,
            // VFE1 230 kt (Grenze 207 kt) und VLO aus 250 kt (Grenze 225 kt): Ausrichten bei 200 kt, Klappenband 205 kt.
            LandingAlignmentSpeedKnots = 200.0,
            LandingSpeedBasedEntryRadius = true,
            LandingApproachHeightOverrideFeet = 3000.0,
            LandingFlapGateSpeedKnots = 205.0,
            LandingMidpointConfigurationKnots = 190.0,
            LandingSpeedbrakeMaximumFraction = 1.0,
            LandingSpeedbrakeRampKnots = 5.0,
            LandingGroundContactConfirmSeconds = 1.0,
            LandingRolloutNoseDownMaximum = 0.20,
            LandingFlareAssistHeightFeet = 100.0,
            LandingFlareAssistHeightSlopePerSecond = 0.125,
            LandingFlareAssistBaseSinkFeetPerSecond = 4.0,
            LandingFlareAssistStartBeforeThresholdMeters = 600.0,
            LandingTouchdownOffsetMeters = 25.0,
            // FBW: Der Steuerknüppel gibt eine Nickrate vor; Land5 schwang mit 0,045 und schwachem Integral-/Ratenanteil ±4 Grad (Periode ca. 14 s).
            LandingPitchGainMaximum = 0.022,
            LandingPitchRateGainScale = 2.0,
            LandingPitchIntegralScale = 0.3,
            LandingFlarePitchGainScale = 4.0,
            LandingPitchRateFromCurve = true,
            LandingFlareIntegralFactor = 2.0,
            LandingFinalDecelerationMarginKnots = 10.0,
            LandingEarlyDecelerationKnotsPerMeter = 0.021,
            LandingUseIdleForConfirmedConfigurationOverspeed = true,
            LandingMaximumThrottlePercent = 85.0,
            LandingCaptureHeightCorrectionFeetPerSecond = 12.0,
            LandingMinimumThrottlePercent = 25.0,
            LandingThrottleLeverValidMaximumPercent = 120.0,
            LandingCutThrottlePercent = 10.0,
            LandingThrottleCutAglFeet = 45.0,
            ThrottleViaEvent = true,
            ThrottleViaAxisStream = true,
            AutostartRetractsSpoilers = true,
            ControlSurfacesViaAxisEvents = true,
            PitchTrimAxisFullScaleRadians = 13.5 * Math.PI / 180.0,
            AltitudeHoldViaElevator = true,
            AltitudeElevatorLimit = 0.05,
            HeadingMaximumDeflection = 6000.0,
            LandingDirectAileronScale = 4.0,
            LandingDirectMaximumBankDegrees = 12.0,
            LandingDirectBankPerHeadingError = 1.0,
            ThrottleEventCurveValues = [0.0, 20.0, 50.0, 70.0, 100.0],
            ThrottleEventCurveLevers = [36.2, 50.0, 70.8, 84.6, 101.9],
            ThrottleEventCutBelowPercent = 5.0,
            AutostartThrottleRampPercentPerSecond = 25.0,
            AutostartTransitionBelowRotationKnots = 10.0,
            // Handstart gemessen: Hebel 80-84 %, Bremsklappen blieben bis 190 kt eingefahren.
            AutostartTakeoffThrottleMaximumPercent = 84.0,
            AutostartTransitionThrottlePercent = 84.0,
            AutostartClimbThrottlePercent = 86.0,
            ClimbFlapsUpMinimumNoseUpDegrees = 6.0,
            AutostartRotationIntegratesCommand = true,
            AutostartRotationGainScale = 2.5,
            AutostartRotationElevatorLimit = 0.5,
            AutostartHandoverMinimumAglFeet = 800.0,
            AutostartHandoverMinimumVerticalSpeedFpm = 300.0
        },
        ["L-39 Albatros"] = new AircraftProfile
        {
            Name = "L-39 Albatros",
            PitchTrimStepScale = 0.65,
            PitchTrimRateDamping = 3.0,
            // MSFS meldet -1 kt. Für diesen Simulatortyp dient die veröffentlichte Vx (300 km/h) als Steigreferenz.
            ModelClimbSpeedFallbackKnots = 162,
            AutoThrottleTargetKnots = 195,
            AutoThrottlePiProportionalScale = 0.45,
            AutoThrottlePiIntegralScale = 0.45,
            LandingAlignmentSpeedKnots = 145,
            LandingFinalSpeedKnots = 125,
            LandingFlapGateSpeedKnots = 145,
            LandingFlapStageTwoSpeedBufferKnots = 3,
            LandingFinalFlapStage = 2,
            LandingTouchdownOffsetMeters = -90,
            LandingRolloutBlendAtFirstContact = true,
            LandingRolloutNoseDownMaximum = 0.20,
            LandingMinimumThrottlePercent = 0,
            EnforceFlapSpeedLimits = true
        },
        ["ATR 72-600"] = new AircraftProfile
        {
            Name = "ATR 72-600",
            // The simulator ignores the standard throttle events; these EX1 points were measured on both engines.
            ThrottleViaExtendedAxis = true,
            ThrottleEventCurveValues = [-7800, 0, 8192, 12000, 16383],
            ThrottleEventCurveLevers = [0.0, 23.0, 47.4, 61.0, 72.8],
            AutostartThrottleRampPercentPerSecond = 10.0,
            ParkingBrakeInputEvent = "HANDLING_LANDING_GEAR_SWITCH_PARKINGBRAKE",
            AutoThrottleMaximumPercent = 72.8,
            AutoThrottleTargetKnots = 220.0,
            AutoThrottlePiProportionalScale = 0.80,
            // Eindrehen auf PA mit 190 kt: Bei 145 kt sinkt die ATR im Leerlauf nicht (Horizontalflug), bei 175 kt nur mit ca. 250 ft/min;
            // bei 190 kt sind es ca. 550 ft/min (Soll Großflugzeug laut Testvorschrift E: 180-210 kt).
            LandingAlignmentSpeedKnots = 190.0,
            LandingFinalSpeedKnots = 125.0,
            LandingTouchdownOffsetMeters = -175.0,
            LandingFlapGateSpeedKnots = 150.0,
            LandingFlapStageTwoSpeedBufferKnots = 3.0,
            LandingMinimumThrottlePercent = 0.0,
            LandingMaximumThrottlePercent = 72.8,
            LandingFinalFlapStage = 2,
            LandingRolloutBlendAtFirstContact = true,
            LandingRolloutNoseDownMaximum = 0.20,
            EnforceFlapSpeedLimits = true
        },
        ["ATR 42-600"] = new AircraftProfile
        {
            Name = "ATR 42-600",
            ThrottleViaExtendedAxis = true,
            ThrottleEventCurveValues = [-7800, 0, 8192, 12000, 16383],
            ThrottleEventCurveLevers = [0.0, 21.8, 44.9, 56.5, 64.1],
            AutostartThrottleRampPercentPerSecond = 10.0,
            // Simulatortest: bereits vor PA unter die Fahrwerksfreigabe (153 kt) bremsen.
            LandingAlignmentSpeedKnots = 145.0,
            LandingFinalSpeedKnots = 125.0,
            LandingFlapGateSpeedKnots = 150.0,
            LandingFlapStageTwoSpeedBufferKnots = 3.0,
            LandingUseP3HighApproachGoAround = true,
            EnforceFlapSpeedLimits = true,
            LandingRolloutNoseDownMaximum = 0.20,
            LandingRolloutBlendAtFirstContact = true,
            LandingMinimumThrottlePercent = 0.0,
            LandingMaximumThrottlePercent = 64.1 // Oberes Ende der kalibrierten Hebelkennlinie.
        },
        ["Optica"] = new AircraftProfile
        {
            Name = "AeroElvira Optica",
            LandingFinalSpeedKnots = 62.0,
            LandingRolloutBlendAtFirstContact = true,
            LandingRolloutNoseDownMaximum = 0.20
        },
        ["Skyhawk"] = Cessna172,
        ["172"] = Cessna172
    };

    /// <summary>Ermittelt das Profil zum Flugzeugtitel; ohne Treffer gilt das Standardprofil.</summary>
    public static AircraftProfile Resolve(string? aircraftTitle)
    {
        if (string.IsNullOrWhiteSpace(aircraftTitle))
            return Default;
        AircraftProfile profile = ResolveProfile(aircraftTitle);
        return AircraftSpeedTable.Find(aircraftTitle, profile.SpeedTableKey) is { } speeds
            ? profile with
            {
                Speeds = speeds,
                LandingMinimumRunwayMeters = speeds.LandingMinimumRunwayMeters ?? profile.LandingMinimumRunwayMeters
            }
            : profile;
    }

    private static readonly JsonSerializerOptions ProfileJsonOptions = new() { PropertyNameCaseInsensitive = true };

    private static AircraftProfile ResolveProfile(string aircraftTitle)
    {
        Dictionary<string, AircraftProfile> table = new(BuiltIn, StringComparer.OrdinalIgnoreCase);
        try
        {
            string path = Path.Combine(AppContext.BaseDirectory, "aircraft-profiles.json");
            if (File.Exists(path))
            {
                var external = JsonSerializer.Deserialize<Dictionary<string, AircraftProfile>>(
                    File.ReadAllText(path), ProfileJsonOptions);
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
