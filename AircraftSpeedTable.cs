using System.Globalization;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.RegularExpressions;

namespace AutoFly;

/// <summary>
/// Geschwindigkeitsgrenzen (KIAS) eines Flugzeugtyps aus aircraft-speeds.json. 0 = nicht angegeben.
/// </summary>
public sealed record AircraftSpeeds
{
    public string Column { get; init; } = string.Empty;
    public double VnoKnots { get; init; }
    public double VneKnots { get; init; }
    /// <summary>VFE der ersten Klappenstellung.</summary>
    public double FlapLimitFirstKnots { get; init; }
    /// <summary>VFE der weiteren Klappenstellungen (ohne eigene Angabe wie die erste).</summary>
    public double FlapLimitLastKnots { get; init; }
    public double GearRetractMaxKnots { get; init; }
    public double GearExtendMaxKnots { get; init; }
    public double? LandingMinimumRunwayMeters { get; init; }
    /// <summary>Typwerte des Autostart-Sollablaufs (Testvorschrift A); ohne vollständigen Eintrag gilt der bisherige Autostart.</summary>
    public AutostartTypeValues? Autostart { get; init; }
    /// <summary>Typwerte des Autopiloten (Testvorschrift B); nicht angegebene Werte werden aus den Simulatordaten und Klassenstandards abgeleitet.</summary>
    public AutopilotTypeValues? Autopilot { get; init; }

    /// <summary>Obergrenze für Sollgeschwindigkeiten: VNO, sonst 15 kt unter VNE/VMO.</summary>
    public double CruiseCeilingKnots => VnoKnots > 0 ? VnoKnots : VneKnots > 0 ? VneKnots - 15 : 0;

    /// <summary>Ab dieser Fahrt begrenzt die AP-Schubautomatik den Hebel auf höchstens 20 %.</summary>
    public double OverspeedKnots => VneKnots > 0 ? VneKnots : 0;

    /// <summary>VFE für die Klappenstellung 1, 2, … (0 = keine Angabe oder eingefahren).</summary>
    public double FlapLimitKnots(int detent) => ConfigurationSafetyFactor * (detent <= 0 ? 0 :
        detent == 1 ? FlapLimitFirstKnots : FlapLimitLastKnots > 0 ? FlapLimitLastKnots : FlapLimitFirstKnots);

    /// <summary>Sicherheitsabschlag: Klappen und Fahrwerk werden nur bis 90 % der Tabellenwerte (VFE, VLO) bewegt.</summary>
    public const double ConfigurationSafetyFactor = 0.9;

    /// <summary>Fahrwerk einfahren bis VLO ein minus 10 % (0 = keine Angabe).</summary>
    public double GearRetractLimitKnots => ConfigurationSafetyFactor * GearRetractMaxKnots;

    /// <summary>Fahrwerk ausfahren bis VLO aus minus 10 % (0 = keine Angabe).</summary>
    public double GearExtendLimitKnots => ConfigurationSafetyFactor * GearExtendMaxKnots;

    public override string ToString() => string.Create(CultureInfo.InvariantCulture,
        $"{Column}: VNO={VnoKnots:0} VNE={VneKnots:0} VFE={FlapLimitFirstKnots:0}/{FlapLimitLastKnots:0} VLOein={GearRetractMaxKnots:0} VLOaus={GearExtendMaxKnots:0}");
}

/// <summary>
/// Typwerte für den Autostart-Sollablauf (Testvorschrift A): Geschwindigkeiten in KIAS, Winkel in Grad, Höhen in ft.
/// V1 gilt solange gleich VR, bis eine V1-Tabelle existiert. 0 = nicht angegeben (Regler-Standard).
/// </summary>
public sealed record AutostartTypeValues
{
    /// <summary>Zielhöhe (angezeigte Höhe) des Autostarts: Kleinflugzeug 2000 ft, Großflugzeug 3000 ft.</summary>
    public double TargetAltitudeFeet { get; init; } = 2000.0;
    /// <summary>Rotationsgeschwindigkeit VR.</summary>
    public double VrKnots { get; init; }
    /// <summary>Sicherheitsgeschwindigkeit V2; die IAS fällt im Steigflug nie darunter.</summary>
    public double V2Knots { get; init; }
    /// <summary>Zielgeschwindigkeit Phase 2 (V2 + 10 bis 20 kt).</summary>
    public double ClimbSpeedKnots { get; init; }
    /// <summary>Zielgeschwindigkeit Phase 3 (Vy bzw. 250 kt, begrenzt durch die Typgrenzen).</summary>
    public double AccelerationSpeedKnots { get; init; }
    /// <summary>Beschleunigungshöhe über Grund, Beginn der Phase 3.</summary>
    public double AccelerationAltitudeFeet { get; init; } = 1500.0;
    /// <summary>Rotations-Nicklage (Nase hoch positiv).</summary>
    public double RotationPitchDegrees { get; init; }
    /// <summary>Erwartete stationäre Steig-Nicklage bei der Zielgeschwindigkeit der Phase 2 (Vorsteuerung).</summary>
    public double ClimbPitchDegrees { get; init; }
    /// <summary>Untere und obere Nicklage-Grenze der Phase 2 (geglättet).</summary>
    public double ClimbPitchMinDegrees { get; init; }
    public double ClimbPitchMaxDegrees { get; init; }
    /// <summary>Obere Nicklage während des Beschleunigens in Phase 3 (Nase senken).</summary>
    public double AccelerationPitchDegrees { get; init; }
    /// <summary>Klappen werden in Phase 3 erst ab dieser IAS eingefahren.</summary>
    public double FlapsUpMinimumKnots { get; init; }
    /// <summary>Schubhebel im Steigflug ab bestätigter positiver Steigrate (Steigleistung statt Startleistung); 0 = unverändert.</summary>
    public double ClimbThrottlePercent { get; init; }
    /// <summary>Höhe über Grund, ab der ClimbThrottlePercent gilt (0 = sofort nach bestätigter positiver Steigrate); darunter bleibt die Startleistung.</summary>
    public double ClimbThrottleFromFeet { get; init; }
    /// <summary>Schubhebel im Höhenfang (Dauerleistung für den Reiseflug); 0 = unverändert.</summary>
    public double LevelThrottlePercent { get; init; }
    /// <summary>Obergrenze der Triebwerksdrehzahl (U/min) im Flug: darüber wird der Schub zurückgenommen; 0 = keine Begrenzung.</summary>
    public double MaximumRpm { get; init; }
    /// <summary>Geschwindigkeitsregler: Nicklage je kt Abweichung, Integralanteil je kt und s, Beschleunigungsanteil in s.</summary>
    public double SpeedPitchPerKnotDegrees { get; init; } = 0.5;
    public double SpeedPitchIntegralPerKnotSecond { get; init; } = 0.02;
    public double SpeedPitchAccelerationSeconds { get; init; } = 1.0;
    /// <summary>Nicklageregler (Höhenruder, Anteil 0..1 je Grad bzw. je Grad/s): P-, I- und Raten-Verstärkung.</summary>
    public double PitchProportionalGain { get; init; } = 0.015;
    /// <summary>Typisches Höhenruder (Prozent) im stationären Steigflug: Startwert des Integralanteils nach der Rotation.</summary>
    public double ClimbElevatorPercent { get; init; }
    /// <summary>Festes Höhenruder im Steigflug: ClimbElevatorPercent (Phase 2; 0 = Nick-Regelung) und AccelerationElevatorPercent (Phase 3; 0 = wie Phase 2) statt Nick-Regelung; im Höhenfang regelt die Nicklage.</summary>
    public bool HoldClimbElevator { get; init; }
    public double AccelerationElevatorPercent { get; init; }
    /// <summary>Höhe über Grund, ab der das feste Höhenruder gilt (0 = Standard 100 ft); darunter regelt die Nicklage.</summary>
    public double ClimbElevatorHoldStartFeet { get; init; }
    /// <summary>Schubhebel in Phase 3 (Beschleunigung und Steigflug über der Beschleunigungshöhe); 0 = wie ClimbThrottlePercent.</summary>
    public double AccelerationThrottlePercent { get; init; }
    /// <summary>Der Höhenfang vor der Zielhöhe wird vom Regelkern des Autopiloten (Flugbahnregelung) gerechnet statt vom einfachen Fanggesetz.</summary>
    public bool CaptureWithAutopilot { get; init; }
    public double PitchIntegralGain { get; init; } = 0.004;
    public double PitchRateGain { get; init; } = 0.006;
    /// <summary>Verstärkung der Rotation (Faktor auf die Standard-I-Verstärkung 0,005 je Grad und Sekunde).</summary>
    public double RotationGainScale { get; init; } = 1.0;

    /// <summary>Übergabe: Schubautomatik (A/THR) zusammen mit AP, ALT, HDG und LVL einschalten.</summary>
    public bool AutoThrottleAfterHandover { get; init; }

    public bool IsValid => new[] { TargetAltitudeFeet, VrKnots, V2Knots, ClimbSpeedKnots, AccelerationSpeedKnots,
        AccelerationAltitudeFeet, RotationPitchDegrees, ClimbPitchDegrees, ClimbPitchMinDegrees, ClimbPitchMaxDegrees,
        AccelerationPitchDegrees, FlapsUpMinimumKnots, ClimbThrottlePercent, ClimbThrottleFromFeet, LevelThrottlePercent, MaximumRpm, SpeedPitchPerKnotDegrees,
        SpeedPitchIntegralPerKnotSecond,
        SpeedPitchAccelerationSeconds, PitchProportionalGain, ClimbElevatorPercent, AccelerationElevatorPercent, AccelerationThrottlePercent, ClimbElevatorHoldStartFeet, PitchIntegralGain, PitchRateGain, RotationGainScale }.All(x => double.IsFinite(x) && x >= 0);

    /// <summary>
    /// Der Sollablauf gilt für alle Flugzeuge. Fehlende Typwerte (0) werden aus den Simulator-Designgeschwindigkeiten und den
    /// Standardwerten des Ablaufs ergänzt; vorhandene Typwerte aus aircraft-speeds.json haben Vorrang.
    /// </summary>
    public static AutostartTypeValues Resolve(AutostartTypeValues? typed, double simulatorRotationKnots,
        double simulatorClimbKnots, double ceilingKnots)
    {
        AutostartTypeValues values = typed ?? new AutostartTypeValues();
        double vr = values.VrKnots > 0 ? values.VrKnots : simulatorRotationKnots;
        double v2 = values.V2Knots > 0 ? Math.Max(values.V2Knots, vr) : vr + 5.0;
        double climb = values.ClimbSpeedKnots > 0 ? values.ClimbSpeedKnots : Math.Max(v2 + 10.0, simulatorClimbKnots);
        double acceleration = values.AccelerationSpeedKnots > 0 ? values.AccelerationSpeedKnots : climb + 10.0;
        if (ceilingKnots > 0 && values.AccelerationSpeedKnots <= 0)
            acceleration = Math.Min(acceleration, ceilingKnots);
        acceleration = Math.Max(acceleration, climb);
        double minimum = values.ClimbPitchMinDegrees > 0 ? values.ClimbPitchMinDegrees : 4.0;
        double maximum = values.ClimbPitchMaxDegrees > minimum ? values.ClimbPitchMaxDegrees : Math.Max(11.0, minimum + 1.0);
        double climbPitch = Math.Clamp(values.ClimbPitchDegrees > 0 ? values.ClimbPitchDegrees : 8.0, minimum, maximum);
        double accelerationPitch = Math.Clamp(values.AccelerationPitchDegrees > 0 ? values.AccelerationPitchDegrees : climbPitch - 1.0,
            minimum, maximum);
        return values with
        {
            VrKnots = vr,
            V2Knots = v2,
            ClimbSpeedKnots = climb,
            AccelerationSpeedKnots = acceleration,
            RotationPitchDegrees = values.RotationPitchDegrees > 0 ? values.RotationPitchDegrees : 8.0,
            ClimbPitchMinDegrees = minimum,
            ClimbPitchMaxDegrees = maximum,
            ClimbPitchDegrees = climbPitch,
            AccelerationPitchDegrees = accelerationPitch,
            FlapsUpMinimumKnots = values.FlapsUpMinimumKnots > 0 ? values.FlapsUpMinimumKnots : v2
        };
    }
}

/// <summary>
/// Liest die Geschwindigkeitsgrenzen aus der gemeinsamen JSON-Konfiguration.
/// </summary>
public static partial class AircraftSpeedTable
{
    public const string FileName = "aircraft-speeds.json";

    private static readonly Lazy<ReadOnlyCollection<AircraftSpeeds>> Cached = new(Load);

    /// <summary>Die beim ersten Zugriff (Programmstart) gelesene Tabelle; ohne Datei leer.</summary>
    public static IReadOnlyList<AircraftSpeeds> Table => Cached.Value;

    private static ReadOnlyCollection<AircraftSpeeds> Load() =>
        Array.AsReadOnly(AircraftConfiguration.Current.Load().AircraftSpeeds);

    [GeneratedRegex(@"[^\p{L}\p{N}]+")]
    private static partial Regex AircraftNameSeparator();

    /// <summary>Zeile über den Schlüssel (Teil des Flugzeugnamens), sonst über alle Wörter des Namens im Titel.</summary>
    public static AircraftSpeeds? Find(string? aircraftTitle, string? key)
    {
        IReadOnlyList<AircraftSpeeds> table = Table;
        if (!string.IsNullOrWhiteSpace(key) &&
            table.FirstOrDefault(s => s.Column.Contains(key, StringComparison.OrdinalIgnoreCase)) is { } byKey)
            return byKey;
        if (string.IsNullOrWhiteSpace(aircraftTitle))
            return null;
        return table.FirstOrDefault(s =>
        {
            string[] words = [.. AircraftNameSeparator().Split(s.Column.ToLowerInvariant()).Where(w => w.Length > 0)];
            return words.Length > 0 && words.All(w => aircraftTitle.Contains(w, StringComparison.OrdinalIgnoreCase));
        });
    }

    internal static IReadOnlyList<AircraftSpeeds> ParseLegacy(byte[] bytes) => Parse(Decode(bytes));

    public static IReadOnlyList<AircraftSpeeds> Parse(string text)
    {
        List<AircraftSpeeds> result = [];
        Dictionary<string, int>? columns = null;
        foreach (string rawLine in text.Split('\n'))
        {
            string line = rawLine.Trim();
            // Excel setzt Kommentarzeilen mit Trennzeichen oder Anführungszeichen in Anführungszeichen ("# ...").
            if (line.Length == 0 || line.TrimStart('"').StartsWith('#'))
                continue;
            string[] fields = line.Split(';');
            if (columns == null)
            {
                columns = new(fields.Length, StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < fields.Length; i++)
                    columns[fields[i].Trim()] = i;
                if (!columns.ContainsKey("Flugzeug"))
                    return result;
                continue;
            }
            string name = Field(fields, columns, "Flugzeug");
            if (name.Length == 0)
                continue;
            result.Add(new AircraftSpeeds
            {
                Column = name,
                VnoKnots = Knots(fields, columns, "VNO"),
                VneKnots = Knots(fields, columns, "VNE_VMO"),
                FlapLimitFirstKnots = Knots(fields, columns, "VFE_1"),
                FlapLimitLastKnots = Knots(fields, columns, "VFE_weitere"),
                GearRetractMaxKnots = Knots(fields, columns, "VLO_ein"),
                GearExtendMaxKnots = Knots(fields, columns, "VLO_aus")
            });
        }
        return result;
    }

    private static string Field(string[] fields, Dictionary<string, int> columns, string column) =>
        columns.TryGetValue(column, out int index) && index < fields.Length ? fields[index].Trim() : string.Empty;

    // Leer, "-" oder ungültig bedeutet keine Angabe (0).
    private static double Knots(string[] fields, Dictionary<string, int> columns, string column) =>
        double.TryParse(Field(fields, columns, column).Replace(',', '.'), NumberStyles.Float,
            CultureInfo.InvariantCulture, out double value) && value > 0 ? value : 0.0;

    // Excel speichert die Datei als Windows-1252; UTF-8 (mit oder ohne BOM) wird ebenfalls gelesen.
    private static string Decode(byte[] bytes)
    {
        try
        {
            return new UTF8Encoding(false, true).GetString(bytes).TrimStart('\uFEFF');
        }
        catch (ArgumentException)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            return Encoding.GetEncoding(1252).GetString(bytes);
        }
    }
}
