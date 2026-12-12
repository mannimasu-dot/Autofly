namespace AutoFly;

/// <summary>Abtastpunkt der Gelände-Vorausschau: Strecke ab dem Flugzeug und höchste Dateihöhe an diesem Punkt (Mitte, links, rechts).</summary>
public sealed record TerrainSample(double DistanceMeters, double FileHeightFeet);

/// <summary>
/// Eingaben der Höhenplanung: Vorausschau-Punkte aus der Geländedatei, Boden unter dem Flugzeug aus dem Simulator (exakt, null = unbekannt),
/// Geschwindigkeit über Grund und Höhenstufe der Datei (Dateihöhen liegen bis zu einer Stufe über dem wahren Gelände).
/// </summary>
public sealed record TerrainProfileInput(IReadOnlyList<TerrainSample> Samples, double? GroundNowFeet, double GroundSpeedKnots, double BandFeet);

/// <summary>
/// Planungswerte: Bodenabstand, Vertrauen in die Dateihöhe (1 = Dateihöhe gilt als wahres Gelände, 0 = Stufenunterkante gilt)
/// und die Steigrate, mit der die Anstiegsrampe geplant wird.
/// </summary>
public sealed record TerrainProfileSettings(double ClearanceFeet, double BandTrust, double ClimbRateFeetPerMinute);

/// <summary>Ergebnis der Planung: nötige Höhe jetzt, geplante Steigung und was sie bestimmt (Entfernung null = Boden unter dem Flugzeug).</summary>
public sealed record TerrainProfilePlan(double RequiredAltitudeFeet, double GradientFeetPerMeter, double? GoverningDistanceMeters,
    double? GoverningFileHeightFeet);

/// <summary>
/// Höhenplanung der Auto-Höhe über der Geländedatei. Die Datei kennt das Gelände nur in groben Stufen und nach oben gerundet,
/// der Simulator liefert den Boden unter dem Flugzeug dagegen exakt. Deshalb gilt: Der Bedarf ist das Maximum aus dem Boden
/// unter dem Flugzeug plus Abstand und, für jeden Vorausschau-Punkt, der geschätzten Geländehöhe plus Abstand abzüglich der Höhe,
/// die das Flugzeug bis dorthin noch steigen kann (Rampe). So steigt der Sollwert rechtzeitig vor höherem Gelände mit der
/// Steigung, die das Flugzeug schafft, und folgt sonst dem Boden.
/// </summary>
public static class TerrainProfile
{
    private const double MetersPerSecondPerKnot = 0.514444;
    private const double MinimumSpeedMetersPerSecond = 15.0;          // Untergrenze der Geschwindigkeit über Grund für die Steigung (Stand, Messlücken).
    private const double MinimumClimbRateFeetPerMinute = 100.0;       // Untergrenze der Planungs-Steigrate, damit immer eine Rampe entsteht.

    /// <summary>Berechnet die nötige Höhe; null, wenn weder ein Boden unter dem Flugzeug noch ein gültiger Vorausschau-Punkt vorliegt.</summary>
    public static TerrainProfilePlan? Plan(TerrainProfileInput input, TerrainProfileSettings settings)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(settings);

        double speed = double.IsFinite(input.GroundSpeedKnots)
            ? Math.Max(input.GroundSpeedKnots * MetersPerSecondPerKnot, MinimumSpeedMetersPerSecond)
            : MinimumSpeedMetersPerSecond;
        double climbRate = double.IsFinite(settings.ClimbRateFeetPerMinute)
            ? Math.Max(settings.ClimbRateFeetPerMinute, MinimumClimbRateFeetPerMinute)
            : MinimumClimbRateFeetPerMinute;
        double gradient = climbRate / 60.0 / speed;
        double trust = double.IsFinite(settings.BandTrust) ? Math.Clamp(settings.BandTrust, 0.0, 1.0) : 1.0;
        double band = double.IsFinite(input.BandFeet) ? Math.Max(input.BandFeet, 0.0) : 0.0;

        double? required = null;
        double? distance = null;
        double? fileHeight = null;
        if (input.GroundNowFeet is double ground && double.IsFinite(ground))
            required = ground + settings.ClearanceFeet;

        foreach (TerrainSample sample in input.Samples)
        {
            if (!double.IsFinite(sample.DistanceMeters) || !double.IsFinite(sample.FileHeightFeet))
                continue;
            double need = sample.FileHeightFeet - (1.0 - trust) * band + settings.ClearanceFeet
                - gradient * Math.Max(sample.DistanceMeters, 0.0);
            if (required is null || need > required)
            {
                required = need;
                distance = sample.DistanceMeters;
                fileHeight = sample.FileHeightFeet;
            }
        }

        return required is double result ? new TerrainProfilePlan(result, gradient, distance, fileHeight) : null;
    }
}
