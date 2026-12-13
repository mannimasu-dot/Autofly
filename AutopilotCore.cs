namespace AutoFly;

/// <summary>
/// Typwerte des Autopiloten aus aircraft-speeds.json (Abschnitt "autopilot"). Nicht angegebene Werte (null) leitet
/// <see cref="AutopilotSettings.Resolve"/> aus den Simulatordaten und Klassenstandards ab.
/// </summary>
public sealed record AutopilotTypeValues
{
    public bool? Large { get; init; }
    public double? MaxBankDegrees { get; init; }
    public double? PitchMinDegrees { get; init; }
    public double? PitchMaxDegrees { get; init; }
    public double? ClimbVerticalSpeedFpm { get; init; }
    public double? DescentVerticalSpeedFpm { get; init; }
    public double? MaxClimbVerticalSpeedFpm { get; init; }
    public double? MaxDescentVerticalSpeedFpm { get; init; }
    public double? ClimbThrottlePercent { get; init; }
    // Reiseflugleistung: Ausgangswert fürs Abfangen und Höhenhalten (der Autopilot lernt den tatsächlichen Wert).
    public double? CruiseThrottlePercent { get; init; }
    // Sinkflugleistung (fester Schub im Sinkflug des Level-Change); ohne Angabe Leerlauf. Sie ist so gewählt, dass die Sinkrate unter dem Typ-Maximum bleibt.
    public double? DescentThrottlePercent { get; init; }
    public double? IdleThrottlePercent { get; init; }
    public double? ContinuousThrottlePercent { get; init; }
    public double? ThrottleSlewPercentPerSecond { get; init; }
    public double? MaximumRpm { get; init; }
    public double? MaximumN1Percent { get; init; }
    public double? MaximumTorquePercent { get; init; }
    public double? ServiceCeilingFeet { get; init; }
    public bool? HasSpeedbrake { get; init; }
    public double? LoadFactorMinimum { get; init; }
    public double? LoadFactorMaximum { get; init; }
    public double? MaxRollRateDegreesPerSecond { get; init; }
    public double? MaxPitchRateDegreesPerSecond { get; init; }
    // Feinabstimmung der Regelkreise je Typ.
    public double? GainReferenceKnots { get; init; }
    public double? PitchProportionalGain { get; init; }
    public double? PitchIntegralGain { get; init; }
    public double? PitchRateGain { get; init; }
    public double? ElevatorSlewPerSecond { get; init; }
    public double? SpeedPitchPerKnotDegrees { get; init; }
    public double? SpeedPitchIntegralPerKnotSecond { get; init; }
    public double? FlightPathProportionalGain { get; init; }
    public double? FlightPathIntegralGain { get; init; }
    public double? TurnPitchDegrees { get; init; }
    public double? AileronBankGain { get; init; }
    public double? AileronRateGain { get; init; }
    public double? AileronIntegralGain { get; init; }
    public double? HeadingTimeSeconds { get; init; }
    public double? ThrottleSpeedProportionalGain { get; init; }
    public double? ThrottleSpeedIntegralGain { get; init; }
    public double? ThrottlePercentPerFlightPathDegree { get; init; }
    public double? ThrottleHoldFlightPathFeedforward { get; init; }
    public double? ThrottleSpeedFilterSeconds { get; init; }
    public double? ThrottleSpeedLeadSeconds { get; init; }
    public double? AlphaFilterSeconds { get; init; }
    // Anstellwinkel bei Auftrieb null (negativ); bestimmt, wie stark die Nicklage der Geschwindigkeit folgt.
    public double? ZeroLiftAlphaDegrees { get; init; }
    // Grenzwert des Anstellwinkels (Schutz vor Strömungsabriss); ab 1,5° darunter wirken Schub und Nase tief.
    public double? MaxAlphaDegrees { get; init; }
    // Reisegeschwindigkeit (IAS) des Typs; die Abnahme fliegt damit, weil im Langsamflug der Anstellwinkel zu hoch ist.
    public double? CruiseSpeedKnots { get; init; }
    // Beste Steigfluggeschwindigkeit Vy (IAS): Im Steigflug der Auto-Höhe gilt sie statt der eingestellten IAS; ohne Angabe DESIGN SPEED CLIMB des Simulators.
    public double? BestClimbSpeedKnots { get; init; }
    // Verlässliche Steigrate (ft/min) bei Vy für die Anstiegsrampe der Auto-Höhe (etwas unter der gemessenen); ohne Angabe die Hälfte von MaxClimbVerticalSpeedFpm.
    public double? BestClimbRateFpm { get; init; }
    public double? TrimOffloadRadiansPerSecond { get; init; }
    // Fangzeit der Höhenregelung: Soll-Vz = Resthöhe / Fangzeit (Standard 10 s); länger = weicheres Einfangen mit weniger Überschwingen.
    public double? CaptureSeconds { get; init; }
    // Glättung der Schubausgabe: Zeitkonstante (s) eines Tiefpasses auf den rampenbegrenzten Schubbefehl (rundet die Ecken der Rampen ab); 0 = aus (Standard).
    public double? ThrottleSmoothingSeconds { get; init; }
    // Zusatzschub je 1000 ft Hoehe fuer den Reiseflug bei gleicher IAS (duenne Luft: mehr Schub); cruiseThrottlePercent gilt dann auf Meereshoehe. 0 = Reiseschub unabhaengig von der Hoehe (Standard).
    public double? CruiseThrottlePercentPerThousandFeet { get; init; }
    // Untere Grenze der Soll-IAS und Beginn des Langsamflug-Schutzes (10 kt darüber). Ohne Angabe 1,3 x VS1 des Simulators (VS1 gilt ohne Klappen und ist im Landeanflug zu hoch). Der Anstellwinkel-Schutz bleibt unabhängig davon aktiv.
    public double? MinimumSpeedKnots { get; init; }
    // Anflug-IAS der Auto-Landung (Testvorschrift E): approachSpeedKnots gilt P1-P3 (zugleich Klappenfreigabeband), finalApproachSpeedKnots P3-P4.
    // Ohne Angabe: DESIGN SPEED CLIMB + 20 kt bzw. DESIGN SPEED CLIMB (Profilwert LandingFinalSpeedKnots, falls gesetzt).
    public double? ApproachSpeedKnots { get; init; }
    public double? FinalApproachSpeedKnots { get; init; }

    [System.Text.Json.Serialization.JsonIgnore]
    public bool IsValid => new[] { MaxBankDegrees, ClimbVerticalSpeedFpm, DescentVerticalSpeedFpm, MaxClimbVerticalSpeedFpm,
        MaxDescentVerticalSpeedFpm, ClimbThrottlePercent, CruiseThrottlePercent, DescentThrottlePercent, IdleThrottlePercent, ContinuousThrottlePercent, ThrottleSlewPercentPerSecond,
        MaximumRpm, MaximumN1Percent, MaximumTorquePercent, ServiceCeilingFeet, LoadFactorMinimum, LoadFactorMaximum,
        MaxRollRateDegreesPerSecond, MaxPitchRateDegreesPerSecond, GainReferenceKnots, PitchProportionalGain, PitchIntegralGain,
        PitchRateGain, ElevatorSlewPerSecond, SpeedPitchPerKnotDegrees, SpeedPitchIntegralPerKnotSecond, FlightPathProportionalGain,
        FlightPathIntegralGain, TurnPitchDegrees, AileronBankGain, AileronRateGain, AileronIntegralGain, HeadingTimeSeconds,
        ThrottleSpeedProportionalGain, ThrottleSpeedIntegralGain, ThrottlePercentPerFlightPathDegree, ThrottleHoldFlightPathFeedforward, ThrottleSpeedFilterSeconds, ThrottleSpeedLeadSeconds, AlphaFilterSeconds, TrimOffloadRadiansPerSecond, CaptureSeconds, ThrottleSmoothingSeconds, CruiseThrottlePercentPerThousandFeet, MinimumSpeedKnots, ApproachSpeedKnots, FinalApproachSpeedKnots }
        .All(value => value is null || (double.IsFinite(value.Value) && value.Value >= 0.0)) &&
        (PitchMinDegrees is null || double.IsFinite(PitchMinDegrees.Value)) &&
        (ZeroLiftAlphaDegrees is null || double.IsFinite(ZeroLiftAlphaDegrees.Value)) &&
        (MaxAlphaDegrees is null || (double.IsFinite(MaxAlphaDegrees.Value) && MaxAlphaDegrees.Value > 2.0)) &&
        (CruiseSpeedKnots is null || (double.IsFinite(CruiseSpeedKnots.Value) && CruiseSpeedKnots.Value >= 0.0)) &&
        (BestClimbSpeedKnots is null || (double.IsFinite(BestClimbSpeedKnots.Value) && BestClimbSpeedKnots.Value >= 0.0)) &&
        (BestClimbRateFpm is null || (double.IsFinite(BestClimbRateFpm.Value) && BestClimbRateFpm.Value >= 0.0)) &&
        (PitchMaxDegrees is null || double.IsFinite(PitchMaxDegrees.Value)) &&
        (MaxBankDegrees is null or <= 30.0);
}

/// <summary>Modelldaten des Simulators für die Auflösung der Typwerte.</summary>
public sealed record AutopilotModel(double Vs1Knots, double CruiseSpeedKnots, double ClimbSpeedKnots,
    double TypicalDescentRateFpm, double NormalOperatingKnots, double NeverExceedKnots, double AutostartMaximumRpm);

/// <summary>Aufgelöste Werte des Autopiloten (alle Zahlen gesetzt).</summary>
public sealed record AutopilotSettings
{
    public bool Large { get; init; }
    public double MaxBankDegrees { get; init; } = 28.0;
    public double PitchMinDegrees { get; init; } = -8.0;
    public double PitchMaxDegrees { get; init; } = 12.0;
    public double ClimbVerticalSpeedFpm { get; init; } = 700.0;
    public double DescentVerticalSpeedFpm { get; init; } = 500.0;
    public double MaxClimbVerticalSpeedFpm { get; init; } = 1500.0;
    public double MaxDescentVerticalSpeedFpm { get; init; } = 1000.0;
    public double ClimbThrottlePercent { get; init; } = 100.0;
    public double CruiseThrottlePercent { get; init; } = 60.0;
    public double DescentThrottlePercent { get; init; }
    public double IdleThrottlePercent { get; init; } = 0.0;
    public double ContinuousThrottlePercent { get; init; } = 100.0;
    public double ThrottleSlewPercentPerSecond { get; init; } = 8.0;
    public double MaximumRpm { get; init; }
    public double MaximumN1Percent { get; init; }
    public double MaximumTorquePercent { get; init; }
    public double ServiceCeilingFeet { get; init; } = 14000.0;
    public bool HasSpeedbrake { get; init; }
    public double LoadFactorMinimum { get; init; } = 0.8;
    public double LoadFactorMaximum { get; init; } = 1.25;
    public double MaxRollRateDegreesPerSecond { get; init; } = 6.0;
    public double MaxPitchRateDegreesPerSecond { get; init; } = 2.5;
    public double MinimumSpeedKnots { get; init; } = 60.0;
    public double MaximumTargetSpeedKnots { get; init; } = 129.0;
    public double HardSpeedLimitKnots { get; init; } = 158.0;
    public double GainReferenceKnots { get; init; } = 80.0;
    public double PitchProportionalGain { get; init; } = 0.06;
    public double PitchIntegralGain { get; init; } = 0.02;
    public double PitchRateGain { get; init; } = 0.009;
    public double ElevatorSlewPerSecond { get; init; } = 1.0;
    public double SpeedPitchPerKnotDegrees { get; init; } = 0.4;
    public double SpeedPitchIntegralPerKnotSecond { get; init; } = 0.02;
    public double FlightPathProportionalGain { get; init; } = 0.8;
    public double FlightPathIntegralGain { get; init; } = 0.15;
    public double TurnPitchDegrees { get; init; } = 7.0;
    public double AileronBankGain { get; init; } = 1.2;
    public double AileronRateGain { get; init; } = 0.05;
    public double AileronIntegralGain { get; init; } = 0.1;
    public double HeadingTimeSeconds { get; init; } = 3.0;
    public double ThrottleSpeedProportionalGain { get; init; } = 3.0;
    public double ThrottleSpeedIntegralGain { get; init; } = 0.04;
    public double ThrottlePercentPerFlightPathDegree { get; init; } = 7.0;
    public double ThrottleHoldFlightPathFeedforward { get; init; } = 0.0;
    public double ThrottleSpeedFilterSeconds { get; init; } = 0.5;
    public double ThrottleSpeedLeadSeconds { get; init; } = 2.0;
    public double AlphaFilterSeconds { get; init; } = 8.0;
    public double ZeroLiftAlphaDegrees { get; init; } = -6.0;
    public double MaxAlphaDegrees { get; init; } = 10.0;
    public double CruiseSpeedKnots { get; init; }
    public double TrimOffloadRadiansPerSecond { get; init; } = 0.02;
    public double CaptureSeconds { get; init; } = 10.0;
    public double ThrottleSmoothingSeconds { get; init; }
    public double CruiseThrottlePercentPerThousandFeet { get; init; }

    /// <summary>Löst Typwerte (aircraft-speeds.json) und Modelldaten zu vollständigen Einstellungen auf.</summary>
    public static AutopilotSettings Resolve(AutopilotTypeValues? typed, AutopilotModel model)
    {
        ArgumentNullException.ThrowIfNull(model);
        AutopilotTypeValues t = typed ?? new AutopilotTypeValues();
        bool large = t.Large ?? false;
        double vs1 = model.Vs1Knots > 0 ? model.Vs1Knots : model.CruiseSpeedKnots > 0 ? 0.55 * model.CruiseSpeedKnots : 50.0;
        double ceiling = model.NormalOperatingKnots > 0 ? model.NormalOperatingKnots
            : model.NeverExceedKnots > 0 ? model.NeverExceedKnots - 15.0
            : model.CruiseSpeedKnots > 0 ? 1.1 * model.CruiseSpeedKnots : 150.0;
        double hard = model.NeverExceedKnots > 0 ? model.NeverExceedKnots - 5.0 : ceiling + 10.0;
        double typicalDescent = model.TypicalDescentRateFpm > 0 ? model.TypicalDescentRateFpm : large ? 1500.0 : 500.0;
        double maxBank = Math.Min(30.0, t.MaxBankDegrees ?? (large ? 25.0 : 28.0));
        return new AutopilotSettings
        {
            Large = large,
            MaxBankDegrees = maxBank,
            PitchMinDegrees = t.PitchMinDegrees ?? (large ? -5.0 : -8.0),
            PitchMaxDegrees = t.PitchMaxDegrees ?? (large ? 10.0 : 12.0),
            ClimbVerticalSpeedFpm = t.ClimbVerticalSpeedFpm ?? (large ? 2000.0 : 700.0),
            DescentVerticalSpeedFpm = t.DescentVerticalSpeedFpm ?? Math.Min(typicalDescent, large ? 2000.0 : 800.0),
            MaxClimbVerticalSpeedFpm = t.MaxClimbVerticalSpeedFpm ?? (large ? 3500.0 : 1500.0),
            MaxDescentVerticalSpeedFpm = t.MaxDescentVerticalSpeedFpm ?? (large ? 2500.0 : 1000.0),
            ClimbThrottlePercent = t.ClimbThrottlePercent ?? 100.0,
            CruiseThrottlePercent = t.CruiseThrottlePercent ?? 0.6 * (t.ClimbThrottlePercent ?? 100.0),
            DescentThrottlePercent = t.DescentThrottlePercent ?? (t.IdleThrottlePercent ?? 0.0),
            IdleThrottlePercent = t.IdleThrottlePercent ?? 0.0,
            ContinuousThrottlePercent = t.ContinuousThrottlePercent ?? 100.0,
            ThrottleSlewPercentPerSecond = t.ThrottleSlewPercentPerSecond ?? (large ? 3.0 : 8.0),
            MaximumRpm = t.MaximumRpm ?? model.AutostartMaximumRpm,
            MaximumN1Percent = t.MaximumN1Percent ?? 0.0,
            MaximumTorquePercent = t.MaximumTorquePercent ?? 0.0,
            ServiceCeilingFeet = t.ServiceCeilingFeet ?? (large ? 35000.0 : 14000.0),
            HasSpeedbrake = t.HasSpeedbrake ?? false,
            LoadFactorMinimum = t.LoadFactorMinimum ?? (large ? 0.85 : 0.8),
            LoadFactorMaximum = t.LoadFactorMaximum ?? (large ? 1.15 : 1.25),
            MaxRollRateDegreesPerSecond = t.MaxRollRateDegreesPerSecond ?? (large ? 3.0 : 6.0),
            MaxPitchRateDegreesPerSecond = t.MaxPitchRateDegreesPerSecond ?? (large ? 2.0 : 2.5),
            MinimumSpeedKnots = t.MinimumSpeedKnots is > 0.0 ? t.MinimumSpeedKnots.Value : 1.3 * vs1,
            MaximumTargetSpeedKnots = ceiling,
            HardSpeedLimitKnots = hard,
            GainReferenceKnots = t.GainReferenceKnots ?? (model.ClimbSpeedKnots > 0 ? model.ClimbSpeedKnots : 80.0),
            PitchProportionalGain = t.PitchProportionalGain ?? 0.06,
            PitchIntegralGain = t.PitchIntegralGain ?? 0.02,
            PitchRateGain = t.PitchRateGain ?? 0.009,
            ElevatorSlewPerSecond = t.ElevatorSlewPerSecond ?? 1.0,
            SpeedPitchPerKnotDegrees = t.SpeedPitchPerKnotDegrees ?? 0.4,
            SpeedPitchIntegralPerKnotSecond = t.SpeedPitchIntegralPerKnotSecond ?? 0.02,
            FlightPathProportionalGain = t.FlightPathProportionalGain ?? 0.8,
            FlightPathIntegralGain = t.FlightPathIntegralGain ?? 0.15,
            TurnPitchDegrees = t.TurnPitchDegrees ?? 7.0,
            AileronBankGain = t.AileronBankGain ?? 1.2,
            AileronRateGain = t.AileronRateGain ?? 0.05,
            AileronIntegralGain = t.AileronIntegralGain ?? 0.1,
            HeadingTimeSeconds = t.HeadingTimeSeconds ?? 3.0,
            ThrottleSpeedProportionalGain = t.ThrottleSpeedProportionalGain ?? (large ? 1.5 : 3.0),
            ThrottleSpeedIntegralGain = t.ThrottleSpeedIntegralGain ?? (large ? 0.07 : 0.04),
            ThrottlePercentPerFlightPathDegree = t.ThrottlePercentPerFlightPathDegree ?? (large ? 6.0 : 7.0),
            ThrottleHoldFlightPathFeedforward = t.ThrottleHoldFlightPathFeedforward ?? 0.0,
            ThrottleSpeedFilterSeconds = t.ThrottleSpeedFilterSeconds ?? 0.5,
            ThrottleSpeedLeadSeconds = t.ThrottleSpeedLeadSeconds ?? 2.0,
            AlphaFilterSeconds = t.AlphaFilterSeconds ?? 8.0,
            ZeroLiftAlphaDegrees = t.ZeroLiftAlphaDegrees ?? -6.0,
            MaxAlphaDegrees = t.MaxAlphaDegrees ?? 10.0,
            CruiseSpeedKnots = t.CruiseSpeedKnots ?? 0.0,
            TrimOffloadRadiansPerSecond = t.TrimOffloadRadiansPerSecond ?? 0.02,
            CaptureSeconds = Math.Max(t.CaptureSeconds ?? 10.0, 3.0),
            ThrottleSmoothingSeconds = t.ThrottleSmoothingSeconds ?? 0.0,
            CruiseThrottlePercentPerThousandFeet = t.CruiseThrottlePercentPerThousandFeet ?? 0.0
        };
    }
}

/// <summary>Ein zusammengehöriges Telemetriepaket. Nicklage nase-hoch positiv, Querneigung rechts positiv, Querruder rechts positiv.</summary>
public sealed record AutopilotInput(
    DateTime SampleUtc, double IasKnots, double TasKnots, double AltitudeFeet, double VerticalSpeedFpm,
    double NoseUpDegrees, double BankRightDegrees, double HeadingMagneticDegrees,
    double ElevatorPosition, double AileronPosition, double ElevatorTrimRadians, double ElevatorTrimLimitRadians,
    double ThrottleLeverPercent, double EngineRpm, double N1Percent, double TorquePercent, bool OnGround,
    double PitchRateDegreesPerSecond = double.NaN, double RollRateDegreesPerSecond = double.NaN);

/// <summary>Zielwerte, wie sie der Nutzer oder eine andere Funktion vorgibt; der Autopilot kennt ihre Herkunft nicht.</summary>
public sealed record AutopilotTargets(double AltitudeFeet, double HeadingMagneticDegrees, double SpeedKnots);

public sealed record AutopilotModes(bool Master, bool Altitude, bool Heading, bool AutoThrottle);

/// <summary>Stellgrößen; null bedeutet, die Achse wird nicht geführt (freigegeben).</summary>
public sealed record AutopilotOutput
{
    public static AutopilotOutput None { get; } = new();
    public bool IsNewSample { get; init; }
    public double? ElevatorPosition { get; init; }
    public double? AileronPosition { get; init; }
    public double? ThrottlePercent { get; init; }
    public double? ElevatorTrimRadians { get; init; }
    public double SpeedbrakePosition { get; init; }
    public string VerticalMode { get; init; } = "-";
    public double TargetNoseUpDegrees { get; init; }
    public double TargetBankDegrees { get; init; }
    public double TargetVerticalSpeedFpm { get; init; }
    public double TargetSpeedKnots { get; init; }
    public double AltitudeErrorFeet { get; init; }
    public double HeadingErrorDegrees { get; init; }
}

/// <summary>
/// Autopilot-Regelkern (Testvorschrift B). Ohne Simulatorzugriff, zustandsbehaftet, ein Aufruf je neuem Telemetriepaket.
/// Höhe: Steig-/Sinkflug mit festem Schub und Nicklage auf IAS, im Fangbereich Nicklage auf Flugbahnwinkel; Kurs: Soll-Drehrate
/// begrenzt durch maximale Querneigung; Schub: Geschwindigkeitsregelung mit Drehzahl-/N1-/Drehmomentgrenze.
/// </summary>
public sealed class AutopilotController
{
    private const double Gravity = 9.80665;
    private const double KnotsToMetersPerSecond = 0.514444;
    private const double FeetPerMinuteToMetersPerSecond = 0.00508;
    private const double HardBankDegrees = 30.0;
    private const double LevelChangeEnterMinimumFeet = 150.0;
    private const double LevelChangeExitMinimumFeet = 60.0;
    private const double RpmReleaseMarginRpm = 40.0;
    private const double RolloutRateFraction = 0.6;
    private const double SpeedLeadSeconds = 2.0;
    private const double GammaFeedforwardSeconds = 3.0;
    private const double VerticalSpeedLimitIntegralGain = 0.012;
    // Die Vz-Grenze greift ab diesem Anteil des Typ-Maximums, damit Überschwinger das Maximum nicht erreichen.
    private const double VerticalSpeedLimitStart = 0.93;
    // Schubänderung im Level-Change schneller als in der Haltephase.
    private const double LevelChangeThrottleSlewFactor = 3.0;
    private const double CaptureThrottleSlewFactor = 0.4;
    private const double CaptureSlewWeightLimit = 0.2;
    private const double AlphaProtectionBandDegrees = 1.5;
    // Erwartete Sinkrate im Leerlauf als Anteil des Typ-Maximums (Vorsteuerung der Nicklage beim Wechsel).
    private const double LevelChangeDescentFraction = 0.85;
    // Zeitkonstante, mit der die Schub-Vorsteuerung nach dem Level-Change ausläuft.
    private const double HoldTransitionSeconds = 5.0;
    // Mehrschub in der Kurve relativ zum Grundschub je (1/cos φ − 1); der Integralanteil gleicht den Rest aus.
    private const double BankThrottleFactor = 0.8;

    // Drehrate aus den letzten ca. 0,1 s (Ausgleichsgerade): geringe Verzögerung (≈ 50 ms), kaum Rauschen bei 30–60 Bildern/s.
    private sealed class RateTracker
    {
        private const double WindowSeconds = 0.10;
        private readonly Queue<(double T, double V)> window = new();
        private DateTime origin;
        private double rate;

        public double Update(double value, DateTime utc)
        {
            if (window.Count == 0)
                origin = utc;
            double t = (utc - origin).TotalSeconds;
            if (window.Count > 0 && t - window.Peek().T > 1.0)
                window.Clear();
            window.Enqueue((t, value));
            while (window.Count > 2 && t - window.Peek().T > WindowSeconds)
                window.Dequeue();
            if (window.Count >= 2)
            {
                double meanT = window.Average(p => p.T), meanV = window.Average(p => p.V);
                double num = 0.0, den = 0.0;
                foreach ((double pt, double pv) in window)
                {
                    num += (pt - meanT) * (pv - meanV);
                    den += (pt - meanT) * (pt - meanT);
                }
                if (den > 1e-9)
                    rate = num / den;
            }
            return rate;
        }

        public void Reset()
        {
            window.Clear();
            rate = 0.0;
        }
    }

    private readonly RateTracker pitchRate = new();
    private readonly RateTracker rollRate = new();
    private bool initialized;
    private DateTime lastUtc;
    private double iasFiltered;
    private double iasAcceleration;
    private double verticalSpeedFiltered;
    private double alphaFiltered;
    private double alphaSpeedFiltered;
    private double alphaProtectionFiltered;
    // Höhenachse
    private bool altitudeEngaged;
    private bool levelChange;
    private bool previousLevelChange;
    private double elevatorIntegral;
    private double elevatorOutput;
    private double pitchCommand;
    private double speedPitchIntegral;
    private double flightPathIntegral;
    private double elevatorFiltered;
    private double trimCommand;
    // Querachse
    private bool headingEngaged;
    private double aileronIntegral;
    private double aileronOutput;
    private int turnDirection;
    // Schub
    private bool throttleEngaged;
    private double throttleCommand;
    private double throttleOutput;
    private double throttleBase;
    private bool levelChangeThrottleActive;
    private double holdTransitionWeight;
    private double levelStableSeconds;
    private double levelThrustMemory;
    private double levelThrustMemorySpeed;
    private bool levelThrustMemoryValid;
    private double verticalSpeedBias;
    private double gammaThrust;
    private double speedForThrust;
    private double protectionLimit = 100.0;
    private double speedbrake;

    public AutopilotOutput Update(AutopilotInput input, AutopilotTargets targets, AutopilotModes modes, AutopilotSettings settings)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(targets);
        ArgumentNullException.ThrowIfNull(modes);
        ArgumentNullException.ThrowIfNull(settings);
        if (!IsValid(input, targets) || input.OnGround)
        {
            Release();
            return AutopilotOutput.None;
        }
        if (initialized && input.SampleUtc <= lastUtc)
            return AutopilotOutput.None;
        double dt = initialized ? (input.SampleUtc - lastUtc).TotalSeconds : 0.02;
        if (dt > 0.5)
        {
            Release();
            dt = 0.02;
        }
        dt = Math.Clamp(dt, 0.005, 0.25);
        lastUtc = input.SampleUtc;

        double tas = Math.Max(input.TasKnots, 20.0) * KnotsToMetersPerSecond;
        if (!initialized)
        {
            initialized = true;
            iasFiltered = input.IasKnots;
            verticalSpeedFiltered = input.VerticalSpeedFpm;
        }
        else
        {
            double previousIas = iasFiltered;
            iasFiltered = Lpf(iasFiltered, input.IasKnots, dt, 0.4);
            iasAcceleration = Lpf(iasAcceleration, (iasFiltered - previousIas) / dt, dt, 1.0);
            verticalSpeedFiltered = Lpf(verticalSpeedFiltered, input.VerticalSpeedFpm, dt, 0.8);
        }
        double gamma = FlightPathDegrees(verticalSpeedFiltered, tas);
        double alpha = input.NoseUpDegrees - gamma;
        alphaFiltered = alphaFiltered == 0.0 ? alpha : Lpf(alphaFiltered, alpha, dt, settings.AlphaFilterSeconds);
        alphaSpeedFiltered = alphaSpeedFiltered == 0.0 ? iasFiltered : Lpf(alphaSpeedFiltered, iasFiltered, dt, settings.AlphaFilterSeconds);
        // Anstellwinkel-Schutz: Nähert sich der (über 1 s geglättete) Anstellwinkel dem Grenzwert, wirkt wie bei zu kleiner Geschwindigkeit
        // Schub nach oben und Nase nach unten. Er gilt für jede Konfiguration, auch bei Kurve und Beladung.
        alphaProtectionFiltered = alphaProtectionFiltered == 0.0 ? alpha : Lpf(alphaProtectionFiltered, alpha, dt, 1.0);
        double alphaProtection = Math.Clamp((alphaProtectionFiltered - (settings.MaxAlphaDegrees - AlphaProtectionBandDegrees)) / AlphaProtectionBandDegrees, 0.0, 1.0);
        double lowSpeedFactor = Math.Max(Math.Clamp((settings.MinimumSpeedKnots + 10.0 - iasFiltered) / 10.0, 0.0, 1.0), alphaProtection);
        double derivedPitchRate = pitchRate.Update(input.NoseUpDegrees, input.SampleUtc);
        double derivedRollRate = rollRate.Update(input.BankRightDegrees, input.SampleUtc);
        double pitchRatePerSecond = double.IsFinite(input.PitchRateDegreesPerSecond) ? input.PitchRateDegreesPerSecond : derivedPitchRate;
        double rollRatePerSecond = double.IsFinite(input.RollRateDegreesPerSecond) ? input.RollRateDegreesPerSecond : derivedRollRate;

        if (!modes.Master)
        {
            ReleaseAxes();
            return new AutopilotOutput { IsNewSample = true };
        }

        double speedTarget = Math.Clamp(targets.SpeedKnots > 0 ? targets.SpeedKnots : iasFiltered,
            settings.MinimumSpeedKnots, Math.Max(settings.MinimumSpeedKnots, settings.MaximumTargetSpeedKnots));
        double bankRadians = input.BankRightDegrees * Math.PI / 180.0;
        double bankFactor = 1.0 / Math.Max(Math.Cos(Math.Min(Math.Abs(bankRadians), 1.2)), 0.3) - 1.0;

        double? aileron = null;
        double targetBank = 0.0;
        double headingError = Wrap180(targets.HeadingMagneticDegrees - input.HeadingMagneticDegrees);
        if (modes.Heading)
        {
            if (!headingEngaged)
            {
                headingEngaged = true;
                aileronIntegral = Math.Clamp(input.AileronPosition, -0.3, 0.3);
                aileronOutput = input.AileronPosition;
                turnDirection = 0;
            }
            (aileron, targetBank) = ComputeAileron(input, headingError, tas, rollRatePerSecond, dt, settings);
        }
        else
            headingEngaged = false;

        double? elevator = null;
        double? trim = null;
        double targetVerticalSpeed = 0.0;
        string verticalMode = "-";
        double altitudeError = targets.AltitudeFeet - input.AltitudeFeet;
        double gammaForThrust = gamma;
        bool throttleRequested = modes.AutoThrottle;
        if (modes.Altitude)
        {
            if (!altitudeEngaged)
            {
                altitudeEngaged = true;
                levelChange = false;
                previousLevelChange = false;
                elevatorIntegral = Math.Clamp(input.ElevatorPosition, -0.5, 0.5);
                elevatorOutput = input.ElevatorPosition;
                pitchCommand = input.NoseUpDegrees;
                speedPitchIntegral = input.NoseUpDegrees;
                flightPathIntegral = 0.0;
                elevatorFiltered = input.ElevatorPosition;
                trimCommand = input.ElevatorTrimRadians;
            }
            double absoluteError = Math.Abs(altitudeError);
            double captureFeet = Math.Abs(verticalSpeedFiltered) * settings.CaptureSeconds / 60.0;
            // Die Untergrenze wächst mit der Fangzeit (Standard 10 s = 150 ft): Fällt die Vz im Fang kurz unter den geforderten Wert,
            // darf das nicht zurück in den Level-Change (Schubsprung nach oben) führen.
            double enterFeet = Math.Max(LevelChangeEnterMinimumFeet * Math.Max(settings.CaptureSeconds / 10.0, 1.0), 1.3 * captureFeet);
            if (throttleRequested)
            {
                if (!levelChange && absoluteError > enterFeet)
                    levelChange = true;
                else if (levelChange && absoluteError <= Math.Max(captureFeet, LevelChangeExitMinimumFeet))
                    levelChange = false;
            }
            else
                levelChange = false;
            if (levelChange != previousLevelChange)
            {
                if (levelChange)
                {
                    // Erwartete Bahnneigung bei festem Schub vorsteuern, damit die Geschwindigkeit beim Wechsel nicht wegläuft:
                    // Steigflug aus dem Schubüberschuss gegenüber der Reiseflugleistung, Sinkflug im Leerlauf als Anteil des Vz-Maximums.
                    double expectedGamma = altitudeError > 0
                        ? Math.Max(0.0, settings.ClimbThrottlePercent - settings.CruiseThrottlePercent - settings.CruiseThrottlePercentPerThousandFeet * input.AltitudeFeet / 1000.0) / Math.Max(settings.ThrottlePercentPerFlightPathDegree, 1.0)
                        : FlightPathDegrees(-LevelChangeDescentFraction * settings.MaxDescentVerticalSpeedFpm, tas);
                    speedPitchIntegral = pitchCommand + (expectedGamma - gamma) -
                        settings.SpeedPitchPerKnotDegrees * (iasFiltered - speedTarget);
                }
                previousLevelChange = levelChange;
            }

            double lowSpeed = lowSpeedFactor;
            double desiredPitch;
            if (levelChange)
            {
                verticalMode = altitudeError > 0 ? "LC-Steigflug" : "LC-Sinkflug";
                double speedError = iasFiltered - speedTarget;
                double minimum = settings.PitchMinDegrees, maximum = settings.PitchMaxDegrees;
                double raw = speedPitchIntegral + settings.SpeedPitchPerKnotDegrees * (speedError + SpeedLeadSeconds * iasAcceleration);
                bool windup = (raw > maximum && speedError > 0) || (raw < minimum && speedError < 0);
                if (!windup)
                    speedPitchIntegral = Math.Clamp(speedPitchIntegral + settings.SpeedPitchIntegralPerKnotSecond * speedError * dt,
                        minimum - 3.0, maximum + 3.0);
                desiredPitch = raw;
                targetVerticalSpeed = verticalSpeedFiltered;
            }
            else
            {
                verticalMode = throttleRequested ? "Fang" : "Vz";
                double limitUp = throttleRequested ? settings.MaxClimbVerticalSpeedFpm : settings.ClimbVerticalSpeedFpm;
                double limitDown = throttleRequested ? settings.MaxDescentVerticalSpeedFpm : settings.DescentVerticalSpeedFpm;
                targetVerticalSpeed = Math.Clamp(altitudeError * (60.0 / settings.CaptureSeconds), -limitDown, limitUp);
                if (lowSpeed > 0.0)
                    targetVerticalSpeed = Math.Min(targetVerticalSpeed, 0.0);
                double gammaCommand = FlightPathDegrees(targetVerticalSpeed, tas);
                gammaForThrust = gammaCommand;
                double gammaError = gammaCommand - gamma;
                // Auftriebsbeiwert ~ 1/V²: Der langsam gemittelte Anstellwinkel wird mit der aktuellen Geschwindigkeit nachgeführt,
                // damit Geschwindigkeitsänderungen die Höhenregelung nicht stören.
                double speedRatio = Math.Clamp(alphaSpeedFiltered / Math.Max(iasFiltered, 30.0), 0.7, 1.4);
                double alphaModel = settings.ZeroLiftAlphaDegrees + (alphaFiltered - settings.ZeroLiftAlphaDegrees) * speedRatio * speedRatio;
                double baseline = alphaModel + gammaCommand + settings.FlightPathProportionalGain * gammaError;
                flightPathIntegral = Math.Clamp(flightPathIntegral + settings.FlightPathIntegralGain * gammaError * dt, -4.0, 4.0);
                desiredPitch = baseline + flightPathIntegral;
            }
            desiredPitch += settings.TurnPitchDegrees * bankFactor;
            desiredPitch -= 6.0 * lowSpeed;
            desiredPitch = Math.Clamp(desiredPitch, settings.PitchMinDegrees, settings.PitchMaxDegrees);
            // Die Nickrate wird so begrenzt, dass die Lastvielfachen-Grenzen auch bei hoher Geschwindigkeit eingehalten werden
            // (Δn = V·q/g); 70 % des Spielraums zu den g-Grenzen stehen dem Nickmanöver zur Verfügung.
            double loadAllowance = 0.7 * Math.Min(1.0 - settings.LoadFactorMinimum, settings.LoadFactorMaximum - 1.0);
            double pitchRateLimit = Math.Min(settings.MaxPitchRateDegreesPerSecond, loadAllowance * Gravity / tas * 180.0 / Math.PI);
            double maximumStep = pitchRateLimit * dt;
            double filtered = pitchCommand + (desiredPitch - pitchCommand) * dt / (0.5 + dt);
            pitchCommand += Math.Clamp(filtered - pitchCommand, -maximumStep, maximumStep);

            double scale = Math.Clamp(Math.Pow(settings.GainReferenceKnots / Math.Max(iasFiltered, 0.5 * settings.GainReferenceKnots), 2.0), 0.35, 1.6);
            double pitchError = pitchCommand - input.NoseUpDegrees;
            double proportional = scale * settings.PitchProportionalGain * pitchError;
            double damping = scale * settings.PitchRateGain * pitchRatePerSecond;
            double unsaturated = elevatorIntegral + proportional - damping;
            if (Math.Abs(unsaturated) < 0.95 || Math.Sign(unsaturated) != Math.Sign(pitchError))
                elevatorIntegral = Math.Clamp(elevatorIntegral + scale * settings.PitchIntegralGain * pitchError * dt, -0.6, 0.6);
            double requested = Math.Clamp(elevatorIntegral + proportional - damping, -1.0, 1.0);
            double slew = settings.ElevatorSlewPerSecond * dt;
            elevatorOutput = Math.Clamp(requested, elevatorOutput - slew, elevatorOutput + slew);
            elevator = elevatorOutput;
            elevatorFiltered = Lpf(elevatorFiltered, elevatorOutput, dt, 4.0);
            if (input.ElevatorTrimLimitRadians > 0.0)
            {
                double limit = input.ElevatorTrimLimitRadians;
                trimCommand = Math.Clamp(trimCommand + elevatorFiltered * settings.TrimOffloadRadiansPerSecond * dt, -limit, limit);
                trim = trimCommand;
            }
        }
        else
            altitudeEngaged = false;

        double? throttle = null;
        double brake = 0.0;
        gammaThrust = throttleRequested ? Lpf(gammaThrust, gammaForThrust, dt, GammaFeedforwardSeconds) : gamma;
        speedForThrust = Lpf(speedForThrust, iasFiltered, dt, settings.ThrottleSpeedFilterSeconds);
        if (throttleRequested)
        {
            if (!throttleEngaged)
            {
                throttleEngaged = true;
                throttleCommand = input.ThrottleLeverPercent;
                throttleOutput = throttleCommand;
                throttleBase = input.ThrottleLeverPercent - settings.ThrottlePercentPerFlightPathDegree * gamma;
                speedForThrust = iasFiltered;
                verticalSpeedBias = 0.0;
                protectionLimit = settings.ContinuousThrottlePercent;
            }
            double idle = settings.IdleThrottlePercent;
            double ceiling = Math.Max(idle, settings.ContinuousThrottlePercent);
            double thrustTarget;
            double altitudeThrust = settings.CruiseThrottlePercentPerThousandFeet * input.AltitudeFeet / 1000.0;
            if (modes.Altitude && levelChange)
            {
                bool climb = altitudeError > 0;
                // Level-Change (wie FLCH): Der Schub steht fest auf Steigleistung bzw. Leerlauf, die IAS hält der Nick.
                // Die Vz stellt sich dabei von selbst ein; das Typ-Maximum wird nur als Sicherung begrenzt.
                levelChangeThrottleActive = true;
                thrustTarget = climb ? Math.Min(settings.ClimbThrottlePercent, ceiling) : Math.Clamp(settings.DescentThrottlePercent, idle, ceiling);
                // Das Vz-Maximum des Typs wird als Sicherung eingehalten: Der Schub wird so weit angehoben (Sinkflug) bzw. gesenkt (Steigflug),
                // bis die Vz unter dem Grenzwert liegt (Integral, ohne Pumpen; bei Reserve wird er wieder abgebaut).
                double excess = climb
                    ? verticalSpeedFiltered - VerticalSpeedLimitStart * settings.MaxClimbVerticalSpeedFpm
                    : -verticalSpeedFiltered - VerticalSpeedLimitStart * settings.MaxDescentVerticalSpeedFpm;
                verticalSpeedBias = Math.Clamp(verticalSpeedBias + VerticalSpeedLimitIntegralGain * excess * dt, 0.0, 100.0);
                thrustTarget = Math.Clamp(climb ? thrustTarget - verticalSpeedBias : thrustTarget + verticalSpeedBias, idle, ceiling);
                // Ausgangswert fürs Abfangen: der gemerkte Reiseflugschub (gleiche IAS), sonst der Typwert Reiseflugleistung;
                // beide werden auf die aktuelle Höhe umgerechnet (Typwert cruiseThrottlePercentPerThousandFeet).
                throttleBase = levelThrustMemoryValid && Math.Abs(speedTarget - levelThrustMemorySpeed) <= 4.0
                    ? Math.Clamp(levelThrustMemory + altitudeThrust, idle, ceiling)
                    : Math.Clamp(settings.CruiseThrottlePercent + altitudeThrust, idle, ceiling);
            }
            else
            {
                if (levelChangeThrottleActive)
                {
                    levelChangeThrottleActive = false;
                    holdTransitionWeight = 1.0;
                }
                else
                    holdTransitionWeight *= Math.Exp(-dt / HoldTransitionSeconds);
                verticalSpeedBias = 0.0;
                double slowSpeedError = speedTarget - speedForThrust;
                throttleBase = Math.Clamp(throttleBase + settings.ThrottleSpeedIntegralGain * slowSpeedError * dt, idle, ceiling);
                // Vorhalt aus der Beschleunigung dämpft die Wechselwirkung von Höhen- und Geschwindigkeitsregelung (Phygoide).
                // Nach dem Level-Change folgt der Schub kurz der Sollbahn (Abfangen), damit die Vz nicht zu früh null wird.
                double leadError = slowSpeedError - settings.ThrottleSpeedLeadSeconds * iasAcceleration;
                thrustTarget = throttleBase + settings.ThrottleSpeedProportionalGain * leadError +
                    (settings.ThrottleHoldFlightPathFeedforward + holdTransitionWeight * settings.ThrottlePercentPerFlightPathDegree) * gammaThrust;
                thrustTarget += Math.Max(throttleBase, 20.0) * BankThrottleFactor * bankFactor;
                thrustTarget = Math.Clamp(thrustTarget, idle, ceiling);
                // Reiseflugschub merken: Er dient beim nächsten Level-Change-Ende als Ausgangswert.
                bool stableLevel = modes.Altitude && Math.Abs(verticalSpeedFiltered) < 100.0 && Math.Abs(altitudeError) < 25.0 &&
                    Math.Abs(input.BankRightDegrees) < 3.0 && Math.Abs(iasFiltered - speedTarget) < 3.0;
                levelStableSeconds = stableLevel ? levelStableSeconds + dt : 0.0;
                if (levelStableSeconds > 8.0)
                {
                    double levelThrust = throttleCommand - altitudeThrust;
                    levelThrustMemory = levelThrustMemoryValid && Math.Abs(speedTarget - levelThrustMemorySpeed) <= 4.0
                        ? Lpf(levelThrustMemory, levelThrust, dt, 8.0) : levelThrust;
                    levelThrustMemoryValid = true;
                    levelThrustMemorySpeed = speedTarget;
                }
            }
            double lowSpeed = lowSpeedFactor;
            if (lowSpeed > 0.0)
                thrustTarget = Math.Max(thrustTarget, idle + lowSpeed * (Math.Min(settings.ClimbThrottlePercent, ceiling) - idle));
            if (settings.HasSpeedbrake && modes.Altitude && levelChange && altitudeError < 0)
                brake = Math.Clamp((iasFiltered - speedTarget - 10.0) / 15.0, 0.0, 1.0);
            if (iasFiltered > settings.HardSpeedLimitKnots - 10.0)
                thrustTarget = idle;
            UpdateProtection(input, settings, dt);
            thrustTarget = Math.Min(thrustTarget, protectionLimit);
            // Level-Change: schnell auf Steig-/Leerlaufleistung. Beim Abfangen langsam auf den Reiseflugschub, weil der Nick
            // einen Schubsprung nicht so schnell ausregelt und die Vz sonst zu früh null wird.
            double slewFactor = modes.Altitude && levelChange ? LevelChangeThrottleSlewFactor
                : holdTransitionWeight > CaptureSlewWeightLimit ? CaptureThrottleSlewFactor : 1.0;
            double step = settings.ThrottleSlewPercentPerSecond * slewFactor * dt;
            double protectedStep = protectionLimit < throttleCommand ? 10.0 * dt : step;
            throttleCommand = Math.Clamp(thrustTarget, throttleCommand - Math.Max(step, protectedStep), throttleCommand + step);
            // Tiefpass auf den rampenbegrenzten Befehl: weiche Schubaenderungen ohne Ecken; die Schutzgrenze bleibt hart.
            throttleOutput = settings.ThrottleSmoothingSeconds > 0.0
                ? Math.Min(Lpf(throttleOutput, throttleCommand, dt, settings.ThrottleSmoothingSeconds), Math.Max(protectionLimit, idle))
                : throttleCommand;
            throttle = throttleOutput;
        }
        else
        {
            throttleEngaged = false;
            levelChangeThrottleActive = false;
        }
        speedbrake = Lpf(speedbrake, brake, dt, 1.0);

        return new AutopilotOutput
        {
            IsNewSample = true,
            ElevatorPosition = elevator,
            AileronPosition = aileron,
            ThrottlePercent = throttle,
            ElevatorTrimRadians = trim,
            SpeedbrakePosition = speedbrake,
            VerticalMode = verticalMode,
            TargetNoseUpDegrees = pitchCommand,
            TargetBankDegrees = targetBank,
            TargetVerticalSpeedFpm = targetVerticalSpeed,
            TargetSpeedKnots = speedTarget,
            AltitudeErrorFeet = altitudeError,
            HeadingErrorDegrees = headingError
        };
    }

    private (double Aileron, double TargetBank) ComputeAileron(AutopilotInput input, double headingError, double tas,
        double rollRatePerSecond, double dt, AutopilotSettings settings)
    {
        double error = headingError;
        // Kürzester Weg; nahe 180° die einmal gewählte Richtung beibehalten.
        if (Math.Abs(error) > 170.0)
        {
            if (turnDirection == 0)
                turnDirection = error >= 0 ? 1 : -1;
            error = turnDirection * Math.Abs(error);
        }
        else
            turnDirection = 0;
        double maxBank = Math.Min(settings.MaxBankDegrees, HardBankDegrees - 2.0);
        double omegaMax = Gravity * Math.Tan(maxBank * Math.PI / 180.0) / tas;
        double omega = Math.Clamp(error * Math.PI / 180.0 / settings.HeadingTimeSeconds, -omegaMax, omegaMax);
        double bankCommand = Math.Clamp(Math.Atan(tas * omega / Gravity) * 180.0 / Math.PI, -maxBank, maxBank);
        // Roll-out: die Kurve läuft beim Ausrollen weiter (Δψ ≈ g/V · φ²/(2·p)); die Querneigung wird so begrenzt, dass
        // der Restkurs mit einem Teil der möglichen Rollrate gerade verbraucht wird.
        double rolloutRate = RolloutRateFraction * settings.MaxRollRateDegreesPerSecond * Math.PI / 180.0;
        double bankLimitForError = Math.Sqrt(2.0 * rolloutRate * tas * Math.Abs(error) * Math.PI / 180.0 / Gravity) * 180.0 / Math.PI;
        bankCommand = Math.Sign(bankCommand) * Math.Min(Math.Abs(bankCommand), bankLimitForError);
        double bank = input.BankRightDegrees;
        double rollLimit = settings.MaxRollRateDegreesPerSecond;
        double rateCommand = Math.Clamp(settings.AileronBankGain * (bankCommand - bank), -rollLimit, rollLimit);
        if (Math.Abs(bank) > HardBankDegrees)
        {
            rateCommand = -Math.Sign(bank) * rollLimit;
            aileronIntegral *= 0.98;
        }
        double scale = Math.Clamp(settings.GainReferenceKnots / Math.Max(iasFiltered, 0.5 * settings.GainReferenceKnots), 0.5, 1.6);
        // PI auf den Rollratenfehler: die Rollrate folgt der Sollrate ohne bleibende Abweichung, der Bankfehler wird über die Sollrate ausgeregelt.
        double rateError = rateCommand - rollRatePerSecond;
        double requestedUnclamped = aileronIntegral + scale * settings.AileronRateGain * rateError;
        if (Math.Abs(requestedUnclamped) < 0.95 || Math.Sign(requestedUnclamped) != Math.Sign(rateError))
            aileronIntegral = Math.Clamp(aileronIntegral + scale * settings.AileronIntegralGain * rateError * dt, -0.4, 0.4);
        double requested = Math.Clamp(aileronIntegral + scale * settings.AileronRateGain * rateError, -1.0, 1.0);
        double slew = 4.0 * dt;
        aileronOutput = Math.Clamp(requested, aileronOutput - slew, aileronOutput + slew);
        return (aileronOutput, bankCommand);
    }

    private void UpdateProtection(AutopilotInput input, AutopilotSettings settings, double dt)
    {
        bool over = (settings.MaximumRpm > 0 && input.EngineRpm > settings.MaximumRpm) ||
            (settings.MaximumN1Percent > 0 && input.N1Percent > settings.MaximumN1Percent) ||
            (settings.MaximumTorquePercent > 0 && input.TorquePercent > settings.MaximumTorquePercent);
        bool clear = (settings.MaximumRpm <= 0 || input.EngineRpm < settings.MaximumRpm - RpmReleaseMarginRpm) &&
            (settings.MaximumN1Percent <= 0 || input.N1Percent < settings.MaximumN1Percent - 1.0) &&
            (settings.MaximumTorquePercent <= 0 || input.TorquePercent < settings.MaximumTorquePercent - 2.0);
        if (over)
            protectionLimit = Math.Max(settings.IdleThrottlePercent, protectionLimit - 10.0 * dt);
        else if (clear)
            protectionLimit = Math.Min(settings.ContinuousThrottlePercent, protectionLimit + 3.0 * dt);
    }

    /// <summary>Gibt alle Achsen frei und vergisst Zustände (z. B. nach Datenlücke, Flugzeugwechsel oder Positionsreset).</summary>
    public void Release()
    {
        ReleaseAxes();
        initialized = false;
        iasFiltered = 0.0;
        iasAcceleration = 0.0;
        verticalSpeedFiltered = 0.0;
        alphaFiltered = 0.0;
        alphaSpeedFiltered = 0.0;
        alphaProtectionFiltered = 0.0;
        levelThrustMemoryValid = false;
        levelStableSeconds = 0.0;
        holdTransitionWeight = 0.0;
        pitchRate.Reset();
        rollRate.Reset();
    }

    private void ReleaseAxes()
    {
        altitudeEngaged = false;
        headingEngaged = false;
        throttleEngaged = false;
        levelChangeThrottleActive = false;
        levelChange = false;
        previousLevelChange = false;
        speedbrake = 0.0;
        protectionLimit = 100.0;
    }

    private static bool IsValid(AutopilotInput i, AutopilotTargets t) =>
        i.SampleUtc != default && double.IsFinite(i.IasKnots) && i.IasKnots >= 0 && double.IsFinite(i.TasKnots) &&
        double.IsFinite(i.AltitudeFeet) && double.IsFinite(i.VerticalSpeedFpm) && double.IsFinite(i.NoseUpDegrees) &&
        Math.Abs(i.NoseUpDegrees) <= 90 && double.IsFinite(i.BankRightDegrees) && Math.Abs(i.BankRightDegrees) <= 180 &&
        double.IsFinite(i.HeadingMagneticDegrees) && double.IsFinite(i.ElevatorPosition) && double.IsFinite(i.AileronPosition) &&
        double.IsFinite(i.ElevatorTrimRadians) && double.IsFinite(i.ThrottleLeverPercent) &&
        double.IsFinite(t.AltitudeFeet) && double.IsFinite(t.HeadingMagneticDegrees) && double.IsFinite(t.SpeedKnots);

    private static double Lpf(double state, double value, double dt, double tau) => state + (value - state) * dt / (tau + dt);

    private static double FlightPathDegrees(double verticalSpeedFpm, double tasMetersPerSecond) =>
        Math.Asin(Math.Clamp(verticalSpeedFpm * FeetPerMinuteToMetersPerSecond / Math.Max(tasMetersPerSecond, 10.0), -0.5, 0.5)) * 180.0 / Math.PI;

    /// <summary>Winkeldifferenz in (-180, 180].</summary>
    public static double Wrap180(double degrees)
    {
        double value = degrees % 360.0;
        if (value > 180.0) value -= 360.0;
        else if (value <= -180.0) value += 360.0;
        return value;
    }
}
