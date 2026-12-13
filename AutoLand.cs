namespace AutoFly;

/// <summary>AutoLand-Phasen für Planung, Markierung und Führung bis P5.</summary>
public enum AutoLandPhase { Inactive, Planning, Marking, Aligning }

/// <summary>Position in Grad.</summary>
public sealed record AutoLandPosition(double LatitudeDegrees, double LongitudeDegrees);

/// <summary>SimConnect-Bahngeometrie mit Höhe über Meer in Metern.</summary>
public sealed record AutoLandRunway(string PrimaryIdentifier, string SecondaryIdentifier,
    AutoLandPosition Center, double HeadingTrueDegrees, double LengthMeters, double WidthMeters,
    double AltitudeMeters, int SurfaceType = 0);

/// <summary>Vom Benutzer aus der Umgebungssuche ausgewählter Flughafen.</summary>
public sealed record AutoLandAirport(string Icao, string Name, AutoLandPosition Position,
    IReadOnlyList<AutoLandRunway> Runways);

/// <summary>
/// Planungseingabe mit den Geschwindigkeiten des aktiven Modells in Knoten. Mit Flugzeugkurs und Eindrehradius wählt die Planung die Landerichtung
/// so, dass das Flugzeug seine Flugrichtung beibehält (PA liegt voraus) und nur einen Eindreher fliegt; ohne Kurs gilt der nächste P1.
/// </summary>
public sealed record AutoLandPlanningInput(AutoLandAirport Airport, AutoLandPosition AircraftPosition,
    double ClimbSpeedKnots, double CruiseSpeedKnots, bool WaterLanding = false,
    double AircraftHeadingTrueDegrees = double.NaN, double EntryRadiusMeters = AutoLandEntryPath.DefaultRadiusMeters,
    double ApproachHeightFeet = AutoLandAlignment.TargetAltitudeFeet, double AircraftAltitudeMslFeet = double.NaN,
    double EntryDescentFeetPerMeter = 0.0, double EntryClimbFeetPerMeter = 0.0);

/// <summary>Markierung mit absoluter Höhe in Fuß und Entfernung vor der Anflugschwelle.</summary>
public sealed record AutoLandPoint(string Label, AutoLandPosition Position, double AltitudeFeet,
    double DistanceBeforeThresholdMeters);

/// <summary>Reiner Markierungsplan. PA liegt eine Seemeile vor P1 auf gleicher Höhe.</summary>
public sealed record AutoLandPlan(AutoLandAirport Airport, AutoLandRunway Runway,
    string SelectedDirection, double CourseTrueDegrees, AutoLandPosition SearchReference,
    double DistanceToP1Meters, IReadOnlyList<AutoLandPoint> Points, string? SelectionNote = null,
    double MinimumEntryLengthMeters = 0.0)
{
    /// <summary>Höhe von PA und P1 über der Bahn in Fuß (Klein 1500 ft, Groß 3000 ft).</summary>
    public double ApproachHeightFeet => Points[0].AltitudeFeet - Runway.AltitudeMeters / 0.3048;
}

/// <summary>Unveränderlicher Zustand mit Sitzungsschutz gegen verspätete Ergebnisse.</summary>
public sealed record AutoLandState(long Session = 0, AutoLandPhase Phase = AutoLandPhase.Inactive,
    AutoLandPlan? Plan = null);

/// <summary>Explizite Benutzer- beziehungsweise Planungseingabe.</summary>
public enum AutoLandAction { Begin, Mark, Cancel, Align }

/// <summary>Ein- und Ausgabe bleiben ohne UI oder Simulator testbar.</summary>
public sealed record AutoLandInput(AutoLandAction Action, long Session = 0, AutoLandPlan? Plan = null);

/// <summary>Startfreigabe nach der Markierung; fehlende Daten verwerfen die Sitzung nicht.</summary>
public sealed record AutoLandAlignmentStartInput(AutoLandState State, long Session,
    bool AutopilotReady, bool TelemetryReady);

public sealed record AutoLandAlignmentStartOutput(bool Start, bool Waiting);

/// <summary>Reine AutoLand-Zustandsübergänge und sphärische Bahnplanung ohne Flugregelung.</summary>
public static class AutoLand
{
    private const double EarthRadiusMeters = 6371000.0;
    private const double MetersPerNauticalMile = 1852.0;

    /// <summary>Sitzungsschutz für Planung, Markierung und Ausrichtung bis zum manuellen Abbruch.</summary>
    public static AutoLandState Update(AutoLandState state, AutoLandInput input)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(input);
        return input.Action switch
        {
            AutoLandAction.Begin when state.Phase == AutoLandPhase.Inactive =>
                new(checked(state.Session + 1), AutoLandPhase.Planning),
            AutoLandAction.Cancel when input.Session == state.Session => new(state.Session),
            AutoLandAction.Mark when state.Phase == AutoLandPhase.Planning &&
                input.Session == state.Session && input.Plan != null =>
                state with { Phase = AutoLandPhase.Marking, Plan = input.Plan },
            AutoLandAction.Align when state.Phase == AutoLandPhase.Marking &&
                input.Session == state.Session && state.Plan != null =>
                state with { Phase = AutoLandPhase.Aligning },
            _ => state
        };
    }

    /// <summary>Startet nur die aktuelle markierte Sitzung; vorübergehende Datenlücken bleiben wartend.</summary>
    public static AutoLandAlignmentStartOutput GetAlignmentStart(AutoLandAlignmentStartInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(input.State);
        bool pending = input.State.Phase == AutoLandPhase.Marking && input.State.Plan != null &&
            input.State.Session == input.Session;
        bool start = pending && input.AutopilotReady && input.TelemetryReady;
        return new(start, pending && !start);
    }

    /// <summary>Filtert nutzbare Bahnen und ordnet Flughäfen nach ihrer längsten Bahn.</summary>
    public static IReadOnlyList<AutoLandAirport> GetLandingCandidates(IEnumerable<AutoLandAirport> airports,
        bool waterLanding) => GetLandingCandidates(airports, waterLanding, false);

    /// <summary>Erkennt die vom Simulator gelieferte Hubschrauberkategorie; fehlende Kategorien gewähren keine Ausnahme.</summary>
    public static bool IsHelicopter(string? aircraftCategory) =>
        string.Equals(aircraftCategory?.Trim(), "Helicopter", StringComparison.OrdinalIgnoreCase);

    /// <summary>Filtert Flächenflugzeuge nach Mindestbahnlänge; Hubschrauber dürfen auch Plätze ohne Bahn auswählen.</summary>
    public static IReadOnlyList<AutoLandAirport> GetLandingCandidates(IEnumerable<AutoLandAirport> airports,
        bool waterLanding, bool helicopter) => GetLandingCandidates(airports, waterLanding, helicopter, 0.0);

    public static IReadOnlyList<AutoLandAirport> GetLandingCandidates(IEnumerable<AutoLandAirport> airports,
        bool waterLanding, bool helicopter, double minimumRunwayMeters)
    {
        ArgumentNullException.ThrowIfNull(airports);
        if (!double.IsFinite(minimumRunwayMeters) || minimumRunwayMeters < 0.0)
            throw new ArgumentOutOfRangeException(nameof(minimumRunwayMeters));
        List<AutoLandAirport> candidates = [];
        foreach (AutoLandAirport airport in airports)
        {
            ArgumentNullException.ThrowIfNull(airport);
            ArgumentNullException.ThrowIfNull(airport.Runways);
            if (string.IsNullOrWhiteSpace(airport.Icao) || string.IsNullOrWhiteSpace(airport.Name))
                continue;
            AutoLandRunway[] runways = [.. airport.Runways.Where(runway => IsUsableRunway(runway, waterLanding) &&
                (helicopter || runway.LengthMeters >= minimumRunwayMeters))];
            if (runways.Length > 0 || (helicopter && airport.Runways.Count == 0))
                candidates.Add(airport with { Runways = Array.AsReadOnly(runways) });
        }

        return Array.AsReadOnly(candidates.OrderByDescending(airport => airport.Runways.Select(runway => runway.LengthMeters).DefaultIfEmpty(0.0).Max())
            .ThenBy(airport => airport.Icao, StringComparer.Ordinal).ToArray());
    }

    private static bool IsUsableRunway(AutoLandRunway runway, bool waterLanding) =>
        runway is not null && runway.Center is not null &&
        double.IsFinite(runway.Center.LatitudeDegrees) && Math.Abs(runway.Center.LatitudeDegrees) <= 90.0 &&
        double.IsFinite(runway.Center.LongitudeDegrees) && Math.Abs(runway.Center.LongitudeDegrees) <= 180.0 &&
        double.IsFinite(runway.LengthMeters) && runway.LengthMeters > 0.0 &&
        double.IsFinite(runway.WidthMeters) && runway.WidthMeters > 0.0 &&
        double.IsFinite(runway.HeadingTrueDegrees) && double.IsFinite(runway.AltitudeMeters) &&
        (waterLanding || runway.SurfaceType is not (2 or >= 26 and <= 31));

    /// <summary>
    /// Wählt die längste nutzbare Bahn. Bei gleicher Länge entscheidet mit bekanntem Flugzeugkurs die Flugrichtung: Bevorzugt wird die Landerichtung, deren PA
    /// vor dem Flugzeug liegt (Kurs bleibt, nur ein Eindreher), darunter der kürzere Eindrehweg; ohne Kurs der nächstgelegene Anflug zu P1.
    /// </summary>
    public static AutoLandPlan CreatePlan(AutoLandPlanningInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(input.Airport);
        ArgumentNullException.ThrowIfNull(input.Airport.Runways);
        ValidatePosition(input.AircraftPosition);
        ValidatePosition(input.Airport.Position);
        RequirePositive(input.ClimbSpeedKnots, nameof(input.ClimbSpeedKnots));
        RequirePositive(input.CruiseSpeedKnots, nameof(input.CruiseSpeedKnots));
        if (input.Airport.Runways.Count == 0)
            throw new ArgumentException("Der Flughafen muss mindestens eine Start-/Landebahn enthalten.", nameof(input));

        AutoLandPlan? best = null;
        (bool Ahead, double Length)? bestMetrics = null;
        double? bestCross = null;
        List<(AutoLandRunway Runway, string Direction, bool Ahead, double Length)> considered = [];
        foreach (AutoLandRunway runway in input.Airport.Runways)
        {
            ArgumentNullException.ThrowIfNull(runway);
            ValidatePosition(runway.Center);
            RequirePositive(runway.LengthMeters, nameof(runway.LengthMeters));
            RequirePositive(runway.WidthMeters, nameof(runway.WidthMeters));
            if (!double.IsFinite(runway.HeadingTrueDegrees) || !double.IsFinite(runway.AltitudeMeters))
                throw new ArgumentException(null, nameof(input));
            if (!IsUsableRunway(runway, input.WaterLanding))
                continue;
            for (int direction = 0; direction < 2; direction++)
            {
                AutoLandPlan candidate = CreateDirection(input, runway, direction);
                (bool Ahead, double Length)? metrics = EntryMetrics(input, candidate);
                double? cross = CrossApproachDistanceMeters(input, candidate);
                if (metrics is { } measured)
                    considered.Add((runway, candidate.SelectedDirection, measured.Ahead, measured.Length));
                if (best == null || runway.LengthMeters > best.Runway.LengthMeters ||
                    (runway.LengthMeters == best.Runway.LengthMeters && IsBetterDirection(candidate, metrics, cross, best, bestMetrics, bestCross)))
                {
                    best = candidate;
                    bestMetrics = metrics;
                    bestCross = cross;
                }
            }
        }
        if (best == null)
            throw new ArgumentException(null, nameof(input));
        AutoLandPlan chosen = best;
        string[] listed = [.. considered.Where(item => ReferenceEquals(item.Runway, chosen.Runway)).Select(item =>
            FormattableString.Invariant($"{item.Direction}: PA {(item.Ahead ? "voraus" : "hinten")}, Eindrehweg {item.Length:F0} m"))];
        return listed.Length == 0 ? chosen : chosen with
        {
            SelectionNote = FormattableString.Invariant($"Bahn {chosen.Runway.PrimaryIdentifier}/{chosen.Runway.SecondaryIdentifier}: {string.Join("; ", listed)}; gewählt {chosen.SelectedDirection}") +
                (bestCross.HasValue ? "; Anflug quer zur Bahn: näheres Bahnende" : string.Empty)
        };
    }

    // Testvorschrift E, Stufe 1: Fliegt das Flugzeug quer zur Bahnachse (Kurs mindestens 45 Grad neben der Achse), bestimmt die Bahnhälfte, in der es liegt,
    // die Anflugseite: Gewählt wird die Richtung, deren PA am näheren Bahnende liegt (Abstand längs der Achse zwischen Flugzeug und PA, kleiner ist besser).
    private static double? CrossApproachDistanceMeters(AutoLandPlanningInput input, AutoLandPlan plan)
    {
        if (!double.IsFinite(input.AircraftHeadingTrueDegrees))
            return null;
        double offAxis = ((input.AircraftHeadingTrueDegrees - plan.Runway.HeadingTrueDegrees) % 180.0 + 180.0) % 180.0;
        if (Math.Min(offAxis, 180.0 - offAxis) < 45.0)
            return null;
        return Math.Abs(AlongAxisMeters(plan.Runway, input.AircraftPosition) - AlongAxisMeters(plan.Runway, plan.Points[0].Position));
    }

    private static double AlongAxisMeters(AutoLandRunway runway, AutoLandPosition position) =>
        DistanceMeters(runway.Center, position) * Math.Cos(Radians(BearingDegrees(runway.Center, position) - runway.HeadingTrueDegrees));

    // PA voraus: Die Peilung zu PA weicht höchstens 90° vom Flugzeugkurs ab; Eindrehweg = Länge der gezeichneten Kurve-Gerade-Kurve bis PA.
    private static (bool Ahead, double Length)? EntryMetrics(AutoLandPlanningInput input, AutoLandPlan plan)
    {
        if (!double.IsFinite(input.AircraftHeadingTrueDegrees) || !double.IsFinite(input.EntryRadiusMeters) || input.EntryRadiusMeters <= 0.0)
            return null;
        AutoLandPosition pa = plan.Points[0].Position;
        try
        {
            double bearing = BearingDegrees(input.AircraftPosition, pa);
            double difference = Math.Abs(Normalize(bearing - input.AircraftHeadingTrueDegrees + 180.0) - 180.0);
            double length = AutoLandEntryPath.Create(new(input.AircraftPosition, input.AircraftHeadingTrueDegrees, pa,
                plan.CourseTrueDegrees, input.EntryRadiusMeters, plan.MinimumEntryLengthMeters)).LengthMeters;
            return (difference <= 90.0, length);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    private static bool IsBetterDirection(AutoLandPlan candidate, (bool Ahead, double Length)? metrics, double? cross,
        AutoLandPlan best, (bool Ahead, double Length)? bestMetrics, double? bestCross)
    {
        if (cross is { } crossDistance && bestCross is { } bestCrossDistance)
            return crossDistance < bestCrossDistance;
        if (metrics is { } measured && bestMetrics is { } reference)
            return measured.Ahead != reference.Ahead ? measured.Ahead : measured.Length < reference.Length;
        return candidate.DistanceToP1Meters < best.DistanceToP1Meters;
    }

    private static double BearingDegrees(AutoLandPosition from, AutoLandPosition to)
    {
        double lat1 = Radians(from.LatitudeDegrees);
        double lat2 = Radians(to.LatitudeDegrees);
        double dLon = Radians(to.LongitudeDegrees - from.LongitudeDegrees);
        return Normalize(Math.Atan2(Math.Sin(dLon) * Math.Cos(lat2),
            Math.Cos(lat1) * Math.Sin(lat2) - Math.Sin(lat1) * Math.Cos(lat2) * Math.Cos(dLon)) * 180.0 / Math.PI);
    }

    private static AutoLandPlan CreateDirection(AutoLandPlanningInput input, AutoLandRunway runway, int direction)
    {
        double course = Normalize(runway.HeadingTrueDegrees + direction * 180.0);
        // Alle Punkte verwenden denselben Großkreis durch die Bahnmitte, auch bei hohen Breitengraden.
        // Die Abfangkurve muss bis 20 % Bahnlänge stetig flacher werden können.
        double glideSlope = Math.Tan(3.0 * Math.PI / 180.0);
        double touchdown = AutoLandDescentCurve.TouchdownAlongMeters(runway.LengthMeters);
        // P4 (Bahnschwelle) liegt auf 60 ft; auf kurzen Bahnen niedriger, damit der Endanflug P3-P4 nicht übermäßig versteilt.
        double thresholdHeight = Math.Min(60.0, 0.12 * touchdown);
        // PA und P1 liegen über der Bahn auf der Anflughöhe des Flugzeugs (Klein 1500 ft, Groß 3000 ft). Die Neigung P1-P3 (ca. 2,1°) und der Endanflug
        // (3°) bleiben gleich; P1-P2, P2-P3 und PA-P1 wachsen deshalb mit (Anflughöhe - 500 ft) / 1000 ft (Klein 1, Groß 2,5), damit ein
        // Großflugzeug die Geschwindigkeit auf der längeren Kurve abbauen kann.
        double approachHeight = input.ApproachHeightFeet;
        if (!double.IsFinite(approachHeight) || approachHeight < 1000.0 || approachHeight > 10000.0)
            throw new ArgumentOutOfRangeException(nameof(input), approachHeight, "Die Anflughöhe muss zwischen 1000 und 10000 ft liegen.");
        double lengthScale = (approachHeight - 500.0) / 1000.0;
        double p3 = (500.0 - thresholdHeight) * 0.3048 / glideSlope;
        double p2 = p3 + (approachHeight - 500.0) * 0.3048 / glideSlope;
        double p1 = p2 + lengthScale * 1.4 * MetersPerNauticalMile;
        double pa = p1 + lengthScale * MetersPerNauticalMile;
        double height = runway.AltitudeMeters / 0.3048;
        // Mindestlänge der Einflugkurve bis PA: Die Höhendifferenz zur Anflughöhe muss mit dem Sink- bzw. Steiggefälle des Flugzeugs
        // (ft je m, aus den Typwerten) abgebaut werden können. Die Starthöhe der Route ist nicht festgelegt.
        double minimumEntry = 0.0;
        if (double.IsFinite(input.AircraftAltitudeMslFeet))
        {
            double difference = input.AircraftAltitudeMslFeet - (height + approachHeight);
            if (difference > 50.0 && input.EntryDescentFeetPerMeter > 0.0)
                minimumEntry = difference / input.EntryDescentFeetPerMeter;
            else if (difference < -50.0 && input.EntryClimbFeetPerMeter > 0.0)
                minimumEntry = -difference / input.EntryClimbFeetPerMeter;
        }
        // Alle Punkte liegen relativ zu P4 (Bahnschwelle).
        AutoLandPosition before(double distance) => Destination(runway.Center, course + 180.0,
            runway.LengthMeters / 2.0 + distance - AutoLandDescentCurve.P4DistanceBehindThresholdMeters);
        AutoLandPosition first = before(p1);
        AutoLandPoint[] points =
        [
            new("PA", before(pa), height + approachHeight, pa),
            new("P1", first, height + approachHeight, p1),
            new("P2", before(p2), height + approachHeight - (approachHeight - 500.0) * (p1 - p2) / (p1 - p3), p2),
            new("P3", before(p3), height + 500.0, p3),
            new("P4", before(0.0), height + thresholdHeight, 0.0),
            new("P5", Destination(runway.Center, course, runway.LengthMeters / 2.0), height, -(runway.LengthMeters - AutoLandDescentCurve.P4DistanceBehindThresholdMeters))
        ];
        return new(input.Airport, runway,
            direction == 0 ? runway.PrimaryIdentifier : runway.SecondaryIdentifier,
            course, input.AircraftPosition, DistanceMeters(input.AircraftPosition, first),
            Array.AsReadOnly(points), MinimumEntryLengthMeters: minimumEntry);
    }

    /// <summary>Berechnet die Großkreisentfernung in Metern ohne Entfernungsbeschränkung.</summary>
    public static double DistanceMeters(AutoLandPosition from, AutoLandPosition to)
    {
        ValidatePosition(from);
        ValidatePosition(to);
        double lat1 = Radians(from.LatitudeDegrees);
        double lat2 = Radians(to.LatitudeDegrees);
        double dlat = lat2 - lat1;
        double dlon = Radians(to.LongitudeDegrees - from.LongitudeDegrees);
        double a = Math.Pow(Math.Sin(dlat / 2.0), 2) +
            Math.Cos(lat1) * Math.Cos(lat2) * Math.Pow(Math.Sin(dlon / 2.0), 2);
        return 2.0 * EarthRadiusMeters * Math.Asin(Math.Sqrt(Math.Clamp(a, 0.0, 1.0)));
    }

    /// <summary>Berechnet eine Position auf einem Großkreis aus wahrem Anfangskurs und Metern.</summary>
    public static AutoLandPosition Destination(AutoLandPosition origin, double courseTrueDegrees, double distanceMeters)
    {
        ValidatePosition(origin);
        if (!double.IsFinite(courseTrueDegrees) || !double.IsFinite(distanceMeters))
            throw new ArgumentException(null, nameof(distanceMeters));
        double lat = Radians(origin.LatitudeDegrees);
        double lon = Radians(origin.LongitudeDegrees);
        double bearing = Radians(courseTrueDegrees);
        double angle = distanceMeters / EarthRadiusMeters;
        double resultLat = Math.Asin(Math.Clamp(Math.Sin(lat) * Math.Cos(angle) +
            Math.Cos(lat) * Math.Sin(angle) * Math.Cos(bearing), -1.0, 1.0));
        double resultLon = lon + Math.Atan2(Math.Sin(bearing) * Math.Sin(angle) * Math.Cos(lat),
            Math.Cos(angle) - Math.Sin(lat) * Math.Sin(resultLat));
        return new(resultLat * 180.0 / Math.PI, (resultLon * 180.0 / Math.PI + 540.0) % 360.0 - 180.0);
    }

    private static void ValidatePosition(AutoLandPosition position)
    {
        ArgumentNullException.ThrowIfNull(position);
        if (!double.IsFinite(position.LatitudeDegrees) || Math.Abs(position.LatitudeDegrees) > 90.0 ||
            !double.IsFinite(position.LongitudeDegrees) || Math.Abs(position.LongitudeDegrees) > 180.0)
            throw new ArgumentOutOfRangeException(nameof(position));
    }

    private static void RequirePositive(double value, string name)
    {
        if (!double.IsFinite(value) || value <= 0.0)
            throw new ArgumentOutOfRangeException(name);
    }

    private static double Radians(double value) => value * Math.PI / 180.0;
    private static double Normalize(double value) => (value % 360.0 + 360.0) % 360.0;
}

/// <summary>Kurvenauswertung entlang der Bahn; Längskoordinate ab P4 vorwärts positiv.</summary>
public sealed record AutoLandCurveInput(AutoLandPlan Plan, double AlongMeters,
    double PaEntrySpeedKnots, double ClimbSpeedKnots);

/// <summary>Bahrelative Höhe, analytische Steigung in ft/m und gestaffelter IAS-Sollwert.</summary>
public sealed record AutoLandCurveOutput(double HeightAboveRunwayFeet, double SlopeFeetPerMeter,
    double TargetSpeedKnots, double TouchdownAlongMeters, double FlareStartAlongMeters = double.PositiveInfinity);

/// <summary>Lineare Sinksegmente und tangential anschließende, monoton abflachende Aufsetzkurve.</summary>
public static class AutoLandDescentCurve
{
    /// <summary>Soll-IAS P1-P3 und Klappenfreigabeband: Typwert approachSpeedKnots, sonst Endanflug-IAS + 20 kt.</summary>
    public static double ApproachSpeedKnots(double finalSpeedKnots) =>
        AircraftProfile.Active.LandingApproachSpeedKnots > 0 ? AircraftProfile.Active.LandingApproachSpeedKnots : finalSpeedKnots + 20;

    /// <summary>Obergrenze des Soll-Aufsetzpunkts hinter P4 (Bahnanfang) auf langen Bahnen.</summary>
    public const double MaximumTouchdownAfterThresholdMeters = 600.0;

    /// <summary>Anteil der Bahnlänge hinter P4, an dem die Anflugkurve den Boden berührt (Vorgabe-Kurve: ca. 20 %).</summary>
    public const double TouchdownRunwayFraction = 0.2;

    /// <summary>P4 liegt auf der Bahnschwelle.</summary>
    public const double P4DistanceBehindThresholdMeters = 0.0;

    /// <summary>Soll-Aufsetzpunkt der Kurve hinter P4 für die gegebene Bahnlänge.</summary>
    public static double TouchdownAlongMeters(double runwayLengthMeters) =>
        Math.Min(runwayLengthMeters * TouchdownRunwayFraction, MaximumTouchdownAfterThresholdMeters);

    // Abfangstrecke = Zeitkonstante * Bahngeschwindigkeit: Die Höhe nimmt im Abfangen mit exp(-s/Strecke) ab.
    private const double FlareTimeConstantSeconds = 1.5;
    // Sinkgeschwindigkeit der Kurve beim Aufsetzen in ft/s.
    private const double TouchdownSinkFeetPerSecond = 0.6;

    /// <summary>Wertet PA–Aufsetzen aus; nach dem Aufsetzpunkt bleiben Höhe und Steigung null.</summary>
    public static AutoLandCurveOutput Evaluate(AutoLandCurveInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(input.Plan);
        IReadOnlyList<AutoLandPoint> points = input.Plan.Points;
        if (points.Count != 6 || points[0].Label != "PA" || points[1].Label != "P1" ||
            points[3].Label != "P3" || points[4].Label != "P4" || points[4].DistanceBeforeThresholdMeters != 0 ||
            !double.IsFinite(input.AlongMeters) || !double.IsFinite(input.PaEntrySpeedKnots) ||
            !double.IsFinite(input.ClimbSpeedKnots) || input.ClimbSpeedKnots <= 0 ||
            input.PaEntrySpeedKnots <= 0 ||
            !double.IsFinite(input.Plan.Runway.LengthMeters) || input.Plan.Runway.LengthMeters <= 0)
            throw new ArgumentException(null, nameof(input));

        double pa = -points[0].DistanceBeforeThresholdMeters;
        double p1 = -points[1].DistanceBeforeThresholdMeters;
        double p3 = -points[3].DistanceBeforeThresholdMeters;
        double touchdown = Math.Min(TouchdownAlongMeters(input.Plan.Runway.LengthMeters) +
            AircraftProfile.Active.LandingTouchdownOffsetMeters, MaximumTouchdownAfterThresholdMeters);
        if (!(pa < p1 && p1 < p3 && p3 < 0))
            throw new ArgumentException(null, nameof(input));

        double runwayFeet = points[5].AltitudeFeet;
        double h1 = points[1].AltitudeFeet - runwayFeet;
        double h3 = points[3].AltitudeFeet - runwayFeet;
        double h4 = points[4].AltitudeFeet - runwayFeet;
        if (!(h1 > h3 && h3 > h4 && h4 > 0))
            throw new ArgumentException(null, nameof(input));

        double x = input.AlongMeters;
        double height, slope;
        double lineSlope = -(h1 - h3) / (p3 - p1);
        // Der Knick bei P1 (Steigung 0 -> Sinkpfad) wird symmetrisch um P1 parabolisch verrundet. Ein
        // Steigungssprung würde als Sollpfad-Ratenspitze einen Höhenruder-Stoß (Hüpfer) auslösen.
        double blend = Math.Min(600.0, 0.5 * (p3 - p1));
        // Gleiches Prinzip beim Übergang in den 3°-Endanflug bei P3.
        // Endanflug und Abfangen: Gerade vom P3 zum Bodenpunkt xg, davor beginnt bei x0 das Abfangen
        // h = a*exp(-(x-x0)/lambda) - b (tangential zur Geraden, Steigung a/lambda = Gleitwinkel) mit Bodenberührung
        // bei x = touchdown und der Restsinkrate b/lambda. Die Abfangstrecke lambda wächst mit der Bahngeschwindigkeit,
        // der Bodenpunkt xg liegt deshalb vor P4 und das Flugzeug setzt trotz Abfangen etwa bei touchdown auf.
        double lambda = FlareTimeConstantSeconds * input.ClimbSpeedKnots * 0.5144444444444445;
        double sinkB = TouchdownSinkFeetPerSecond * FlareTimeConstantSeconds;
        double glide = (h3 - h4) / -p3;
        double flareA = 0, flareStart = 0, groundPoint = 0;
        for (int iteration = 0; iteration < 6; iteration++)
        {
            flareA = glide * lambda;
            double flareHeight = flareA - sinkB;
            if (flareHeight <= 0)
                throw new ArgumentException(null, nameof(input));
            flareStart = touchdown - lambda * Math.Log(flareA / sinkB);
            groundPoint = flareStart + flareHeight / glide;
            glide = h3 / (groundPoint - p3);
        }
        double finalSlope = -glide;
        double finalBlend = Math.Min(400.0, Math.Min(0.5 * (p3 - p1 - blend / 2), -p3));
        if (flareStart <= p3 + finalBlend / 2)
            throw new ArgumentException(null, nameof(input));
        if (x <= p1 - blend / 2)
        {
            height = h1;
            slope = 0;
        }
        else if (x < p1 + blend / 2)
        {
            double u = x - p1 + blend / 2;
            height = h1 + lineSlope * u * u / (2 * blend);
            slope = lineSlope * u / blend;
        }
        else if (x <= p3 - finalBlend / 2)
        {
            slope = lineSlope;
            height = h1 + slope * (x - p1);
        }
        else if (x < p3 + finalBlend / 2)
        {
            double u = x - p3 + finalBlend / 2;
            slope = lineSlope + (finalSlope - lineSlope) * u / finalBlend;
            height = h3 + lineSlope * (x - p3) + (finalSlope - lineSlope) * u * u / (2 * finalBlend);
        }
        else if (x < flareStart)
        {
            slope = finalSlope;
            height = glide * (groundPoint - x);
        }
        else if (x < touchdown)
        {
            double decay = Math.Exp(-(x - flareStart) / lambda);
            height = flareA * decay - sinkB;
            slope = -flareA / lambda * decay;
        }
        else
        {
            height = slope = 0;
        }
        double speed = x >= p3 ? input.ClimbSpeedKnots :
            x >= p1 ? ApproachSpeedKnots(input.ClimbSpeedKnots) : input.PaEntrySpeedKnots;

        return new(height, slope, speed, touchdown, flareStart);
    }
}

/// <summary>Zustand der direkten Längsführung; Bodenkontakt und Schubabschaltung werden verriegelt.</summary>
public sealed record AutoLandLandingState(DateTime? SampleUtc = null, double? PreviousVerticalSpeedFeetPerSecond = null,
    double? PreviousSpeedKnots = null, bool AirborneObserved = false, int GroundContactSamples = 0,
    bool TouchdownConfirmed = false, bool ThrottleCut = false, bool FlapsStageOne = false, int StandstillSamples = 0,
    double? SimulationSeconds = null, double? PreviousPitchNoseUpDegrees = null,
    double PitchRateDegreesPerSecond = 0,
    double? PitchPathOffsetDegrees = null, double ElevatorBias = 0, double? ElevatorCommand = null,
    int RunwayContactSamples = 0, bool RunwayTouchdownConfirmed = false,
    double? PreviousCurvePathDegrees = null, double CurvePathRateDegreesPerSecond = 0,
    double? RawPitchRateDegreesPerSecond = null, double? PreviousMeasuredOffsetDegrees = null,
    double OffsetRateDegreesPerSecond = 0, double? PreviousDesiredPitchRate = null,
    double? PreviousFeedforwardPitch = null, double? PreviousTargetPathDegrees = null,
    double TargetPathRateDegreesPerSecond = 0, bool GearDownRequested = false,
    double? PaEntrySpeedKnots = null, bool PassedP1 = false, bool PassedP3 = false,
    int RequestedFlapsStage = 0,
    double? FlapsStageOneReleaseAlongMeters = null, double SpeedRateKnotsPerSecond = 0,
    double? GroundContactSinceSeconds = null, double? RunwayContactSinceSeconds = null,
    double? EarlyDecelerationStartAlongMeters = null, double? FlapsStageTwoConfirmedAlongMeters = null,
    AutoLandThrottleState? ContinuousThrottle = null);

/// <summary>Frischer vollständiger Flugframe und Modellgeschwindigkeiten, ohne Simulatorabhängigkeit.</summary>
public sealed record AutoLandLandingInput(AutoLandPlan Plan, AutoLandPosition Position,
    double AltitudeMslFeet, double AltitudeAboveGroundFeet, double VerticalSpeedFeetPerSecond,
    double GroundSpeedMetersPerSecond, double IndicatedAirspeedKnots, double ElevatorPosition,
    IReadOnlyList<double> ThrottlePositionsPercent, double ApproachSpeedKnots, double ClimbSpeedKnots,
    bool OnGround, DateTime SampleUtc, DateTime NowUtc,
    double PitchDegrees = double.NaN, double SimulationSeconds = double.NaN,
    double TrueAirspeedKnots = double.NaN, double WeightPounds = double.NaN, double GearHeightFeet = double.NaN,
    bool EarlyDecelerationConfigurationConfirmed = false, double FlapsHandleIndex = double.NaN);

/// <summary>Absolute Aktuatorausgabe; FlapsIndex fordert einmalig 0=Einfahren, 1=Stufe 1, 2=Stufe 2, 3=voll an,
/// nicht den tatsächlichen Flugzeug-Hebelindex. Klappen und Fahrwerk sind keine Positionsbestätigung.</summary>
public sealed record AutoLandLandingOutput(AutoLandLandingState State, bool HasCommand, bool Completed = false,
    double ElevatorPosition = 0, IReadOnlyList<double>? ThrottlePositionsPercent = null,
    bool FullBrakes = false, int? FlapsIndex = null, AutoLandCurveOutput? Curve = null,
    double TargetVerticalSpeedFeetPerSecond = 0, double TargetPitchNoseUpDegrees = 0,
    double PitchRateDegreesPerSecond = 0, bool InsideRunway = false, bool StoppedOutsideRunway = false,
    bool RequestGearDown = false, AutoLandGoAroundDecision? GoAround = null);

public readonly record struct AutoLandGoAroundInput(double P3AlongMeters, double AlongMeters,
    double P3HeightFeet, double HeightAboveRunwayFeet, double ThresholdHeightFeet,
    double GroundSpeedMetersPerSecond, double VerticalSpeedFeetPerSecond, bool OnGround);

public readonly record struct AutoLandGoAroundDecision(double HeightErrorFeet, double ProjectedThresholdHeightFeet, bool LateTouchdown = false);

public readonly record struct AutoLandGoAroundCapture(double? StableSinceSeconds = null, bool Captured = false);

public readonly record struct AutoLandGoAroundRetraction(int Attempts = 0, double LastAttemptSeconds = 0,
    bool Confirmed = false, bool UnconfirmedReported = false);

public readonly record struct AutoLandGoAroundRetractionOutput(AutoLandGoAroundRetraction State, bool SendCommand = false);

public readonly record struct AutoLandGoAroundFlapState(int? TargetStage = null,
    AutoLandGoAroundRetraction Retraction = default, double? ConfirmedSinceSeconds = null);

public readonly record struct AutoLandGoAroundFlapOutput(AutoLandGoAroundFlapState State, int? CommandStage = null);

public static class AutoLandGoAround
{
    public const double TargetHeightFeet = 2000;
    public const double GearNotDownTargetHeightFeet = 3000 / 0.3048;
    public const double HeightToleranceFeet = 75;
    public const double SpeedTargetKnots = 130;
    private const double ExcessAtP3Feet = 100;
    private const double ThresholdToleranceFeet = 50;
    private const double StableDescentFeetPerSecond = 1000.0 / 60;
    // Eine stabile Korrektur sinkt höchstens mit 5 Grad Bahnneigung (bei langsamen Flugzeugen kleiner als 1000 ft/min).
    private const double StableDescentAngleDegrees = 5.0;
    private const double ResponseSeconds = 4;

    /// <summary>Anteil der Bahnlänge hinter P4, bis zu dem das Flugzeug aufgesetzt haben muss (E12); später sind eine sichere Landung und das Abbremsen bis Bahnende nicht mehr möglich.</summary>
    public const double LateTouchdownRunwayFraction = 0.4;

    /// <summary>Testvorschrift F: Aufsetzen nicht bis 40 % der Bahnlänge hinter P4 - Durchstarten.</summary>
    public static bool ShouldGoAroundLateTouchdown(double alongMeters, double runwayLengthMeters, bool onGround, bool touchdownConfirmed) =>
        !onGround && !touchdownConfirmed && double.IsFinite(alongMeters) && double.IsFinite(runwayLengthMeters) && runwayLengthMeters > 0 &&
        alongMeters >= LateTouchdownRunwayFraction * runwayLengthMeters;

    public static bool ShouldGoAroundAtP4(double alongMeters, double onGround, double isGearRetractable,
        double gearCenter, double gearLeft, double gearRight) =>
        double.IsFinite(alongMeters) && alongMeters >= 0 && onGround == 0 && isGearRetractable == 1 &&
        !(gearCenter is >= 0.99 and <= 1 && gearLeft is >= 0.99 and <= 1 && gearRight is >= 0.99 and <= 1);

    public static AutoLandGoAroundDecision? Evaluate(AutoLandGoAroundInput input)
    {
        double error = input.HeightAboveRunwayFeet - input.P3HeightFeet;
        if (input.OnGround || !(input.AlongMeters >= input.P3AlongMeters && input.AlongMeters < 0) ||
            !double.IsFinite(error) || error < ExcessAtP3Feet ||
            !double.IsFinite(input.ThresholdHeightFeet) || !double.IsFinite(input.VerticalSpeedFeetPerSecond) ||
            !double.IsFinite(input.GroundSpeedMetersPerSecond) || input.GroundSpeedMetersPerSecond <= 0)
            return null;

        double secondsLeft = -input.AlongMeters / input.GroundSpeedMetersPerSecond;
        double stableDescent = Math.Min(StableDescentFeetPerSecond,
            Math.Tan(StableDescentAngleDegrees * Math.PI / 180.0) * input.GroundSpeedMetersPerSecond * 3.280839895);
        // Die aktuelle Sinkrate geht über vier Sekunden linear in die maximal angesetzte stabile Sinkrate über.
        double transition = Math.Min(ResponseSeconds, secondsLeft);
        double initialSink = Math.Min(-input.VerticalSpeedFeetPerSecond, stableDescent);
        double descentAvailable = initialSink * transition +
            (stableDescent - initialSink) * transition * transition / (2 * ResponseSeconds) +
            stableDescent * (secondsLeft - transition);
        double projectedHeight = input.HeightAboveRunwayFeet - descentAvailable;
        return projectedHeight > input.ThresholdHeightFeet + ThresholdToleranceFeet
            ? new(error, projectedHeight) : null;
    }

    public static AutoLandGoAroundCapture UpdateCapture(AutoLandGoAroundCapture state, double previousSeconds,
        double seconds, double heightFeet, double verticalSpeedFeetPerSecond, double targetHeightFeet = TargetHeightFeet)
    {
        if (state.Captured)
            return state;
        if (!double.IsFinite(seconds) || !(Math.Abs(heightFeet - targetHeightFeet) <= HeightToleranceFeet) ||
            !(Math.Abs(verticalSpeedFeetPerSecond) <= 150.0 / 60))
            return new();
        double since = seconds - previousSeconds is >= 0 and <= 2 ? state.StableSinceSeconds ?? seconds : seconds;
        return new(since, seconds - since >= 3);
    }

    public static AutoLandGoAroundRetractionOutput UpdateRetraction(AutoLandGoAroundRetraction state,
        double seconds, bool allowed, bool? retracted, double movementSeconds)
    {
        if (state.Confirmed || !double.IsFinite(seconds) ||
            (state.Attempts > 0 && seconds <= state.LastAttemptSeconds))
            return new(state);
        if (retracted == true)
            return new(state with { Confirmed = true });
        if (state.Attempts == 0 && allowed && retracted == false)
            return new(new(1, seconds), SendCommand: true);
        double elapsed = seconds - state.LastAttemptSeconds;
        if (state.Attempts == 1 && elapsed >= movementSeconds && elapsed < 2 * movementSeconds &&
            allowed && retracted == false)
            return new(new(2, seconds), SendCommand: true);
        if ((state.Attempts == 1 && elapsed >= 2 * movementSeconds) ||
            (state.Attempts == 2 && elapsed >= movementSeconds))
            return new(state with { UnconfirmedReported = true });
        return new(state);
    }

    public static AutoLandGoAroundFlapOutput UpdateFlapRetraction(AutoLandGoAroundFlapState state,
        double seconds, bool continuous, bool allowed, int? measuredStage, bool? fullyRetracted, bool surfacesStill)
    {
        const double pauseSeconds = 5;
        const double movementSeconds = 15;
        if (state.TargetStage == 0 && state.Retraction.Confirmed)
            return new(state);
        if (!double.IsFinite(seconds) || measuredStage is not (>= 0 and <= 3))
            return new(state with { ConfirmedSinceSeconds = null });

        int stage = measuredStage.Value;
        if (state.TargetStage is int target)
        {
            bool? reached = stage == 0 ? fullyRetracted : stage <= target;
            if (!state.Retraction.Confirmed || reached != true)
            {
                var result = UpdateRetraction(state.Retraction, seconds, allowed && stage == target + 1,
                    reached, movementSeconds);
                return new(state with { Retraction = result.State, ConfirmedSinceSeconds = result.State.Confirmed && reached == true && surfacesStill ? seconds : null },
                    result.SendCommand ? target : null);
            }

            if (!surfacesStill)
                return new(state with { ConfirmedSinceSeconds = null });
            double since = (continuous ? state.ConfirmedSinceSeconds : null) ?? seconds;
            state = state with { ConfirmedSinceSeconds = since };
            if (seconds - since < pauseSeconds)
                return new(state);
        }

        if (!allowed || stage == 0)
            return new(state);
        int next = stage - 1;
        return new(new(next, new(1, seconds)), next);
    }
}

public sealed record AutoLandSpeedbrakeInput(double IndicatedAirspeedKnots, double TargetSpeedKnots,
    double MaximumFraction, double ElapsedSeconds, bool DeploymentAllowed, double RampKnots = 20, double DeadbandKnots = 6);

public static class AutoLandSpeedbrakeController
{
    public static double Calculate(double previousFraction, AutoLandSpeedbrakeInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        if (!input.DeploymentAllowed || !double.IsFinite(input.IndicatedAirspeedKnots) ||
            !double.IsFinite(input.TargetSpeedKnots) || input.TargetSpeedKnots <= 0 ||
            !double.IsFinite(input.MaximumFraction) || input.MaximumFraction is <= 0 or > 1 ||
            !double.IsFinite(input.RampKnots) || input.RampKnots <= 0 ||
            !double.IsFinite(input.DeadbandKnots) || input.DeadbandKnots < 0 ||
            !double.IsFinite(input.ElapsedSeconds) || input.ElapsedSeconds <= 0 ||
            !double.IsFinite(previousFraction) || previousFraction is < 0 or > 1)
            return 0;
        double target = input.MaximumFraction * Math.Clamp(
            (input.IndicatedAirspeedKnots - input.TargetSpeedKnots - input.DeadbandKnots) / input.RampKnots, 0, 1);
        double step = 0.1 * Math.Min(input.ElapsedSeconds, 0.5);
        return Math.Clamp(previousFraction + Math.Clamp(target - previousFraction, -step, step),
            0, input.MaximumFraction);
    }
}

/// <summary>Direkte Sinkkurvenführung und bestätigtes Aufsetzen ohne Positionsabbruch oder AP-Regler.</summary>
public static class AutoLandLandingController
{
    // Vorläufige lokale Auslegung, keine Flugzeugparameter oder zusätzlichen Flug-/Abbruchlimits.
    // Räumliche Höhenrückführung mit messwertbasierter Vorsteuerung der Pitchdynamik.
    private const double PitchGain = 0.04;
    private const double PitchIntegralGain = 0.004;
    private const double PitchRateGain = 0.01;
    private const double PitchGainFactor = 1.25;
    private const double PitchRateFeedforward = 0.04;
    private const double PathLeadSeconds = 0.8;
    private const double PitchPathOffsetTimeConstantSeconds = 1;
    private const double ElevatorRateLimitPerSecond = 0.5;
    // Eigene AutoLand-Schrittperiode, unabhängig von der SIM_FRAME-Rate.

    /// <summary>Verarbeitet nur neue gültige Frames; positive Elevatorstellung zieht wie im Autostart hoch.</summary>
    public static AutoLandLandingOutput Update(AutoLandLandingState state, AutoLandLandingInput input)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(input.Plan);
        ArgumentNullException.ThrowIfNull(input.Position);
        ArgumentNullException.ThrowIfNull(input.ThrottlePositionsPercent);
        if (input.Plan.Points.Count != 6)
            throw new ArgumentException(null, nameof(input));
        double maximumMeasuredThrottle = AircraftProfile.Active.LandingThrottleLeverValidMaximumPercent;
        if (input.SampleUtc == default || input.SampleUtc.Kind != DateTimeKind.Utc ||
            input.NowUtc.Kind != DateTimeKind.Utc || input.SampleUtc > input.NowUtc ||
            (input.NowUtc - input.SampleUtc).TotalSeconds > 2 ||
            !double.IsFinite(input.Position.LatitudeDegrees) || Math.Abs(input.Position.LatitudeDegrees) > 90 ||
            !double.IsFinite(input.Position.LongitudeDegrees) || Math.Abs(input.Position.LongitudeDegrees) > 180 ||
            !double.IsFinite(input.AltitudeMslFeet) || !double.IsFinite(input.AltitudeAboveGroundFeet) ||
            !double.IsFinite(input.VerticalSpeedFeetPerSecond) ||
            !double.IsFinite(input.PitchDegrees) || Math.Abs(input.PitchDegrees) > 180 ||
            !double.IsFinite(input.SimulationSeconds) || input.SimulationSeconds < 0 ||
            !double.IsFinite(input.TrueAirspeedKnots) || input.TrueAirspeedKnots < 0 ||
            !double.IsFinite(input.GroundSpeedMetersPerSecond) || input.GroundSpeedMetersPerSecond < 0 ||
            !double.IsFinite(input.IndicatedAirspeedKnots) || input.IndicatedAirspeedKnots < 0 ||
            (state.PaEntrySpeedKnots is null && input.IndicatedAirspeedKnots <= 0) ||
            !double.IsFinite(input.ApproachSpeedKnots) || input.ApproachSpeedKnots <= 0 ||
            !double.IsFinite(input.ClimbSpeedKnots) || input.ClimbSpeedKnots <= 0 ||
            !double.IsFinite(input.ElevatorPosition) || Math.Abs(input.ElevatorPosition) > 1 ||
            input.ThrottlePositionsPercent.Count is < 1 or > 4 ||
            input.ThrottlePositionsPercent.Any(value => !double.IsFinite(value) || value < 0 || value > maximumMeasuredThrottle))
            return new(state with { PreviousVerticalSpeedFeetPerSecond = null,
                PreviousSpeedKnots = null, PreviousPitchNoseUpDegrees = null,
                GroundContactSamples = 0, RunwayContactSamples = 0, StandstillSamples = 0,
                GroundContactSinceSeconds = null, RunwayContactSinceSeconds = null }, false);
        if (state.SampleUtc is { } last && input.SampleUtc <= last)
            return new(state, false);
        if (state.SimulationSeconds is { } lastSimulation && input.SimulationSeconds == lastSimulation)
            return new(state, false);
        if (state.SimulationSeconds is { } futureSimulation && input.SimulationSeconds < futureSimulation)
            return new(state with { SimulationSeconds = null, PreviousPitchNoseUpDegrees = null,
                PreviousVerticalSpeedFeetPerSecond = null, PreviousSpeedKnots = null,
                GroundContactSamples = 0, RunwayContactSamples = 0, StandstillSamples = 0,
                GroundContactSinceSeconds = null, RunwayContactSinceSeconds = null }, false);
        double dt = state.SimulationSeconds is { } time ? input.SimulationSeconds - time : 0;
        bool continuous = dt > 0 && dt <= 2 && state.PreviousVerticalSpeedFeetPerSecond.HasValue &&
            state.PreviousSpeedKnots.HasValue && state.PreviousPitchNoseUpDegrees.HasValue;
        (double along, double cross) = AutoLandDirectController.GetOffsetsMeters(input.Plan.Points[4].Position,
            input.Plan.CourseTrueDegrees, input.Position);
        bool insideRunway = along >= -AutoLandDescentCurve.P4DistanceBehindThresholdMeters &&
            along <= input.Plan.Runway.LengthMeters - AutoLandDescentCurve.P4DistanceBehindThresholdMeters &&
            Math.Abs(cross) <= input.Plan.Runway.WidthMeters / 2;
        double paEntrySpeed = state.PaEntrySpeedKnots ?? input.IndicatedAirspeedKnots;
        double p1 = -input.Plan.Points[1].DistanceBeforeThresholdMeters;
        double p3 = -input.Plan.Points[3].DistanceBeforeThresholdMeters;
        bool passedP3 = state.PassedP3 || along >= p3;
        if (AircraftProfile.Active.LandingUseP3HighApproachGoAround && !state.PassedP3 && passedP3 &&
            !state.TouchdownConfirmed && !state.ThrottleCut)
        {
            double runwayFeet = input.Plan.Runway.AltitudeMeters / 0.3048;
            if (AutoLandGoAround.Evaluate(new(p3, along, input.Plan.Points[3].AltitudeFeet - runwayFeet,
                input.AltitudeMslFeet - runwayFeet, input.Plan.Points[4].AltitudeFeet - runwayFeet,
                input.GroundSpeedMetersPerSecond, input.VerticalSpeedFeetPerSecond, input.OnGround)) is { } decision)
                return new(state, false, GoAround: decision);
        }
        if (AircraftProfile.Active.LandingUseP3HighApproachGoAround &&
            AutoLandGoAround.ShouldGoAroundLateTouchdown(along, input.Plan.Runway.LengthMeters, input.OnGround, state.TouchdownConfirmed))
            return new(state, false, GoAround: new(0, input.AltitudeAboveGroundFeet, LateTouchdown: true));
        bool passedP1 = state.PassedP1 || passedP3 || along >= p1;
        double configurationSpeed = AircraftProfile.Active.LandingMidpointConfigurationKnots;
        bool midpointSchedule = configurationSpeed > 0;
        double targetSpeed = passedP3 ? input.ClimbSpeedKnots :
            passedP1 ? AutoLandDescentCurve.ApproachSpeedKnots(input.ClimbSpeedKnots) : paEntrySpeed;
        if (midpointSchedule && !passedP3 && (!state.GearDownRequested || state.RequestedFlapsStage < 3))
            targetSpeed = configurationSpeed;
        double decelerationRate = AircraftProfile.Active.LandingEarlyDecelerationKnotsPerMeter;
        double? decelerationStart = state.EarlyDecelerationStartAlongMeters;
        if (midpointSchedule && decelerationRate > 0)
        {
            if (!passedP3 && !input.OnGround && state.RequestedFlapsStage >= 3 && state.GearDownRequested &&
                input.EarlyDecelerationConfigurationConfirmed)
                decelerationStart ??= along;
            if (decelerationStart is double start)
                targetSpeed = Math.Max(input.ClimbSpeedKnots, configurationSpeed - Math.Max(0, along - start) * decelerationRate);
            else if (!passedP3)
                targetSpeed = configurationSpeed;
        }
        double stageTwoBuffer = AircraftProfile.Active.LandingFlapStageTwoSpeedBufferKnots;
        double stageTwoLimit = AircraftProfile.Active.LandingFlapLimitKnots(2);
        bool smoothFlapDeceleration = !midpointSchedule && AircraftProfile.Active.EnforceFlapSpeedLimits &&
            stageTwoBuffer > 0 && stageTwoLimit >= input.ClimbSpeedKnots + stageTwoBuffer;
        double? stageTwoConfirmedAlong = state.FlapsStageTwoConfirmedAlongMeters;
        if (smoothFlapDeceleration && passedP1)
        {
            double initialSpeed = Math.Clamp(paEntrySpeed, input.ClimbSpeedKnots, AutoLandDescentCurve.ApproachSpeedKnots(input.ClimbSpeedKnots));
            double stageTwoSpeed = Math.Min(initialSpeed, stageTwoLimit - stageTwoBuffer);
            double stageTwoGate = Math.Max(p1 + 1, ((state.FlapsStageOneReleaseAlongMeters ?? p1) + p3) / 2);
            double flapProgress = Math.Clamp((along - p1) / (stageTwoGate - p1), 0, 1);
            targetSpeed = initialSpeed + flapProgress * (stageTwoSpeed - initialSpeed);
            if (state.RequestedFlapsStage >= 2 && double.IsFinite(input.FlapsHandleIndex) && input.FlapsHandleIndex >= 2)
                stageTwoConfirmedAlong ??= along;
            if (stageTwoConfirmedAlong is double confirmation)
            {
                // Auch bei später Bestätigung bleibt der Sollwert stetig, statt an P3 zu springen.
                double finalProgress = Math.Clamp((along - confirmation) / Math.Max(500, p3 - confirmation), 0, 1);
                targetSpeed = stageTwoSpeed + finalProgress * (input.ClimbSpeedKnots - stageTwoSpeed);
            }
        }
        AutoLandCurveOutput curve = AutoLandDescentCurve.Evaluate(new(input.Plan, along,
            paEntrySpeed, input.ClimbSpeedKnots));
        double thresholdSpeed = input.ClimbSpeedKnots;
        double configuredThresholdSpeed = AircraftProfile.Active.LandingThresholdSpeedKnots;
        bool thresholdRampEnabled = configuredThresholdSpeed > 0 && configuredThresholdSpeed < input.ClimbSpeedKnots;
        bool thresholdConfigurationConfirmed = !thresholdRampEnabled ||
            input.FlapsHandleIndex >= AircraftProfile.Active.LandingThresholdSpeedMinimumFlapStage;
        if (thresholdRampEnabled && thresholdConfigurationConfirmed && passedP3)
        {
            thresholdSpeed = configuredThresholdSpeed;
            double approachProgress = Math.Clamp((along - p3) / -p3, 0, 1);
            targetSpeed = input.ClimbSpeedKnots + (thresholdSpeed - input.ClimbSpeedKnots) * approachProgress;
        }
        double touchdownSpeed = AircraftProfile.Active.LandingTouchdownSpeedKnots;
        bool touchdownRampActive = thresholdConfigurationConfirmed && touchdownSpeed > 0 && touchdownSpeed < thresholdSpeed &&
            along > 0 && curve.TouchdownAlongMeters > 0;
        if (touchdownRampActive)
        {
            double progress = Math.Clamp(along / curve.TouchdownAlongMeters, 0, 1);
            targetSpeed = thresholdSpeed + (touchdownSpeed - thresholdSpeed) * progress;
        }
        curve = curve with { TargetSpeedKnots = targetSpeed };
        bool airborne = state.AirborneObserved || !input.OnGround;
        int contacts = input.OnGround && airborne ? (continuous ? state.GroundContactSamples : 0) + 1 : 0;
        int runwayContacts = input.OnGround && airborne && insideRunway
            ? (continuous ? state.RunwayContactSamples : 0) + 1 : 0;
        double confirmationSeconds = AircraftProfile.Active.LandingGroundContactConfirmSeconds;
        // Telemetrielücken dürfen nicht als durchgehender Bodenkontakt zählen.
        bool continueContact = continuous && dt <= 0.25;
        double? groundSince = ContactSince(contacts, state.GroundContactSinceSeconds);
        double? runwaySince = ContactSince(runwayContacts, state.RunwayContactSinceSeconds);
        bool touchdown = state.TouchdownConfirmed || ContactConfirmed(contacts, groundSince);
        bool runwayTouchdown = state.RunwayTouchdownConfirmed || ContactConfirmed(runwayContacts, runwaySince);
        double? ContactSince(int count, double? previous) => confirmationSeconds > 0 && count > 0
            ? (continueContact ? previous : null) ?? input.SimulationSeconds : null;
        bool ContactConfirmed(int count, double? since) => confirmationSeconds > 0
            ? since is double start && input.SimulationSeconds - start >= confirmationSeconds : count >= 2;
        // Ab Beginn des Abfangens immer Leerlauf, damit das Flugzeug nicht mit Restschub über die Bahn schwebt.
        bool cut = state.ThrottleCut || along >= curve.FlareStartAlongMeters || input.AltitudeAboveGroundFeet <= AircraftProfile.Active.LandingThrottleCutAglFeet || touchdown;
        if (!cut && (!double.IsFinite(input.WeightPounds) || input.WeightPounds <= 0))
            return new(state with { PreviousVerticalSpeedFeetPerSecond = null,
                PreviousSpeedKnots = null, PreviousPitchNoseUpDegrees = null,
                GroundContactSamples = 0, RunwayContactSamples = 0, StandstillSamples = 0,
                GroundContactSinceSeconds = null, RunwayContactSinceSeconds = null }, false);
        int stopped = touchdown && input.OnGround && input.GroundSpeedMetersPerSecond <= 0.1
            ? (continuous ? state.StandstillSamples : 0) + 1 : 0;
        bool completed = stopped >= 2 && runwayTouchdown && insideRunway;
        bool stoppedOutside = stopped >= 2 && !insideRunway;
        double p2 = -input.Plan.Points[2].DistanceBeforeThresholdMeters;
        double configurationStart = p2;
        // Das Freigabeband bleibt auch nach P3 unabhängig vom dort niedrigeren Phasen-Sollwert.
        double flapsGateSpeed = AircraftProfile.Active.LandingFlapGateSpeedKnots is > 0 and var profileGate
            ? profileGate : AutoLandDescentCurve.ApproachSpeedKnots(input.ClimbSpeedKnots);
        bool profileGateActive = AircraftProfile.Active.LandingFlapGateSpeedKnots > 0;
        int requestedFlapsStage = state.RequestedFlapsStage;
        double? releaseAlong = state.FlapsStageOneReleaseAlongMeters;
        if (!completed)
        {
            if (midpointSchedule)
            {
                double middle = (configurationStart + p3) / 2;
                if (!input.OnGround)
                {
                    int stage = passedP3 ? 4 : along >= middle ? 3 : along >= configurationStart ? 2 : 0;
                    requestedFlapsStage = Math.Max(requestedFlapsStage, stage);
                }
            }
            else if (requestedFlapsStage == 0 && along >= p2 &&
                (profileGateActive ? input.IndicatedAirspeedKnots <= flapsGateSpeed + 2
                    : Math.Abs(input.IndicatedAirspeedKnots - flapsGateSpeed) <= 2) &&
                AircraftProfile.Active.LandingFlapSpeedAllowed(1, input.IndicatedAirspeedKnots))
            {
                requestedFlapsStage = 1;
                releaseAlong ??= along;
            }
            else if (requestedFlapsStage == 1 && releaseAlong is { } released &&
                along >= (released + p3) / 2 &&
                AircraftProfile.Active.LandingFlapSpeedAllowed(2, input.IndicatedAirspeedKnots))
                requestedFlapsStage = 2;
            else if (requestedFlapsStage == 2 && AircraftProfile.Active.LandingFinalFlapStage > 2 && passedP3 &&
                AircraftProfile.Active.LandingFlapSpeedAllowed(3, input.IndicatedAirspeedKnots))
                requestedFlapsStage = 3;
        }
        bool flaps = state.FlapsStageOne || requestedFlapsStage >= 1;
        // Der Schubregler ist langsam (ca. 1 %/s). Mit der reinen Ist-Fahrt sank die C172 nach dem Leerlauf ab P1 14 kt unter die
        // Klappenfreigabe (80 statt 94 kt), baute den Schub erst danach auf und hüpfte bei der Gegenbewegung. Der Vorhalt nutzt die
        // gefilterte Fahrtänderung.
        double speedRate = continuous
            ? state.SpeedRateKnotsPerSecond + (1 - Math.Exp(-dt / 1.0)) * ((input.IndicatedAirspeedKnots -
                state.PreviousSpeedKnots.GetValueOrDefault()) / dt - state.SpeedRateKnotsPerSecond) : 0;
        double predictedSpeed = input.IndicatedAirspeedKnots +
            AircraftProfile.Active.LandingSpeedLeadSeconds * Math.Clamp(speedRate, -4, 4);
        int? flapsIndex = completed ? 0 : requestedFlapsStage > state.RequestedFlapsStage ? requestedFlapsStage : null;
        // Ab P1 zu schnell fuer die Klappenfreigabe: Verzögert wird zuerst mit Leerlauf und Bremsklappen (falls vorhanden); reicht das nicht, bremst das
        // Fahrwerk (Einziehfahrwerk, IAS <= VLO aus), statt dass die Klappen erst im Abfangen freigegeben werden (Testvorschrift E).
        bool speedbrakeExhausted = AircraftProfile.Active.LandingSpeedbrakeMaximumFraction <= 0 ||
            input.IndicatedAirspeedKnots > flapsGateSpeed + 2 + AircraftProfile.Active.LandingSpeedbrakeRampKnots;
        bool throttleAtMinimum = state.ContinuousThrottle is { } commandedThrottle &&
            commandedThrottle.CommandPercent <= AircraftProfile.Active.LandingMinimumThrottlePercent + 3;
        bool gearBrake = passedP1 && speedbrakeExhausted && throttleAtMinimum &&
            (requestedFlapsStage == 0 && input.IndicatedAirspeedKnots > flapsGateSpeed + 2 ||
            profileGateActive && requestedFlapsStage == 1 &&
            !AircraftProfile.Active.LandingFlapSpeedAllowed(2, input.IndicatedAirspeedKnots)) &&
            AircraftProfile.Active.GearBrakeAllowed(input.IndicatedAirspeedKnots);
        bool requestGearDown = (midpointSchedule ? !input.OnGround && along >= configurationStart : passedP3 || gearBrake) && !state.GearDownRequested &&
            (!midpointSchedule || input.IndicatedAirspeedKnots <= configurationSpeed) &&
            AircraftProfile.Active.GearExtensionAllowed(input.IndicatedAirspeedKnots);
        double targetAltitude = input.Plan.Runway.AltitudeMeters / 0.3048 + curve.HeightAboveRunwayFeet;
        const double heightFeedbackRate = 0.2;
        double heightError = targetAltitude - input.AltitudeMslFeet;
        // Die Bahnhöhe aus der Flughafendatenbank liegt einige Fuß neben dem simulierten Boden (C152 ETNJ: ~5 ft);
        // die Kurve verlangte beim Radkontakt noch Sinken (-143 ft/min) und das Flugzeug hüpfte. Ab 300 m vor dem Abfangen
        // wird die Abweichung ab 40 ft Radhöhe weich (voll unter 20 ft) auf die gemessene Höhe der Räder über Grund umgestellt.
        if (along >= curve.FlareStartAlongMeters - 300 && !input.OnGround && double.IsFinite(input.GearHeightFeet) &&
            input.GearHeightFeet is >= -1 and <= 200)
        {
            double radarWeight = Math.Clamp((40 - input.GearHeightFeet) / 20, 0, 1);
            double radarError = (curve.HeightAboveRunwayFeet - Math.Max(0, input.GearHeightFeet)) *
                Math.Min(heightFeedbackRate, 0.5) / heightFeedbackRate;
            heightError = (1 - radarWeight) * heightError + radarWeight * radarError;
        }
        double heightCorrection = heightError * heightFeedbackRate;
        double captureLimit = AircraftProfile.Active.LandingCaptureHeightCorrectionFeetPerSecond;
        if (!passedP3 && captureLimit > 0)
            heightCorrection = Math.Clamp(heightCorrection, -captureLimit, captureLimit);
        // Nick und Bahn folgen dem Höhenruder um ca. 0,5-0,8 s verzögert. Ab P3 wird deshalb die Kurvensteigung der Position
        // eine Verzögerungszeit voraus verwendet; das Abfangen beginnt sonst zu spät und das Flugzeug setzt mit der vollen Sinkrate auf.
        double leadSlope = curve.SlopeFeetPerMeter;
        if (input.GroundSpeedMetersPerSecond > 0)
            leadSlope = AutoLandDescentCurve.Evaluate(new(input.Plan, along + PathLeadSeconds * input.GroundSpeedMetersPerSecond,
                paEntrySpeed, input.ClimbSpeedKnots)).SlopeFeetPerMeter;
        double targetVs = leadSlope * input.GroundSpeedMetersPerSecond + heightCorrection;
        double flareHeight = AircraftProfile.Active.LandingFlareAssistHeightFeet;
        if (flareHeight > 0 && !touchdown && !input.OnGround && passedP3 &&
            Math.Abs(cross) <= input.Plan.Runway.WidthMeters / 2 &&
            input.GearHeightFeet >= -1 && input.GearHeightFeet < flareHeight)
        {
            // Bei zu tiefem Anflug käme die streckenbasierte Abfangkurve erst nach Radkontakt.
            double gearHeight = Math.Max(0, input.GearHeightFeet);
            double blend = Math.Clamp((flareHeight - gearHeight) / (flareHeight * 0.55), 0, 1);
            double assistStart = AircraftProfile.Active.LandingFlareAssistStartBeforeThresholdMeters;
            blend *= Math.Clamp((along + assistStart) / (assistStart - 100), 0, 1);
            double sinkFloor = -(AircraftProfile.Active.LandingFlareAssistBaseSinkFeetPerSecond +
                gearHeight * AircraftProfile.Active.LandingFlareAssistHeightSlopePerSecond);
            targetVs += blend * Math.Max(0, sinkFloor - targetVs);
        }
        double pitch = -input.PitchDegrees;
        // Nur Istwerte schätzen den aerodynamischen Versatz; Sollabweichungen dürfen nicht darin verschwinden.
        // Der Tiefpass trennt die langsame Anpassung von der unmittelbaren Pitch-/Ratendämpfung.
        double measuredOffset = pitch - PathAngle(input.VerticalSpeedFeetPerSecond, input.TrueAirspeedKnots);
        double pathOffset = state.PitchPathOffsetDegrees ?? measuredOffset;
        if (continuous && !input.OnGround)
            pathOffset += (measuredOffset - pathOffset) * (1 - Math.Exp(-dt / PitchPathOffsetTimeConstantSeconds));
        double rateWeight = continuous ? -Math.Exp(-dt / 0.25) + 1 : 0;
        double measuredRateWeight = continuous ? -Math.Exp(-dt / 0.10) + 1 : 0;
        double rawPitchRate = continuous ? (pitch - state.PreviousPitchNoseUpDegrees.GetValueOrDefault()) / dt : 0;
        double pitchRate = continuous ? state.PitchRateDegreesPerSecond + measuredRateWeight *
            (rawPitchRate - state.PitchRateDegreesPerSecond) : 0;
        // Die Kurvenrotation vorsteuern, damit die Dämpfung nicht das verlangte Abfangen bremst.
        // Nur die geometrische Steigung differenzieren, nicht Höhensprünge oder die Versatzschätzung.
        double curvePath = Math.Atan(curve.SlopeFeetPerMeter * 0.3048) * 180 / Math.PI;
        double curvePathRate = continuous && state.PreviousCurvePathDegrees is { } previousCurvePath
            ? state.CurvePathRateDegreesPerSecond + rateWeight *
                ((curvePath - previousCurvePath) / dt - state.CurvePathRateDegreesPerSecond) : 0;
        double offsetRate = continuous && state.PreviousMeasuredOffsetDegrees is { } previousOffset
            ? state.OffsetRateDegreesPerSecond + rateWeight *
                ((measuredOffset - previousOffset) / dt - state.OffsetRateDegreesPerSecond) : 0;
        // Keine Online-Identifikation: Im ruhigen Anflug bewegt sich das Höhenruder nur um 1-3 %, die Nickreaktion geht im Rauschen unter
        // (C172-Protokoll: R^2 ~ 0, Autorität A schwankt 0,7-68). Die Schätzung trieb Verstärkung (10x zu hoch, Schwingung) und
        // Vorsteuerung (Limit, Höhenruderstoß) und war die gemeinsame Ursache der Hüpfer bei Klappenwechsel und Abfangbeginn.
        // Der aerodynamische Versatz Nase gegen Flugbahn kommt allein aus dem tiefpassgefilterten Istwert.
        double targetPath = PathAngle(targetVs, input.TrueAirspeedKnots);
        double targetPathRate = continuous && state.PreviousTargetPathDegrees is { } previousTargetPath
            ? state.TargetPathRateDegreesPerSecond + rateWeight *
                ((targetPath - previousTargetPath) / dt - state.TargetPathRateDegreesPerSecond) : 0;
        double predictedOffset = pathOffset;
        double targetPitch = predictedOffset + targetPath;
        double pitchError = targetPitch - pitch;
        double feedforwardPitch = targetPitch;
        double desiredPitchRate = continuous && state.PreviousFeedforwardPitch is { } previousFeedforwardPitch
            ? state.PreviousDesiredPitchRate.GetValueOrDefault() + rateWeight *
                ((feedforwardPitch - previousFeedforwardPitch) / dt - state.PreviousDesiredPitchRate.GetValueOrDefault()) : 0;
        // Nur die geplante Kurvenrotation vorsteuern, nicht die Ableitung der Höhenkorrektur und des geschätzten Anstellwinkels.
        if (AircraftProfile.Active.LandingPitchRateFromCurve)
            desiredPitchRate = curvePathRate;
        // Die Höhenruderwirkung wächst mit dem Quadrat der Fahrt; die Verstärkung wird auf die Klappenfreigabefahrt bezogen.
        double referenceSpeed = Math.Max(AutoLandDescentCurve.ApproachSpeedKnots(input.ClimbSpeedKnots), 1);
        double speedScale = Math.Clamp(Math.Pow(referenceSpeed / Math.Max(input.IndicatedAirspeedKnots, 1), 2), 0.6, 1.6);
        double pitchGain = Math.Clamp(PitchGain * PitchGainFactor * speedScale, AircraftProfile.Active.LandingPitchGainMinimum,
            AircraftProfile.Active.LandingPitchGainMaximum);
        // Im Abfangen (unter der Abfanghilfenhöhe) braucht ein Flugzeug mit träger Nickreaktion mehr Autorität, sonst bleibt die Sinkrate zu hoch.
        double flareAuthorityHeight = AircraftProfile.Active.LandingFlareAssistHeightFeet;
        bool flareActive = flareAuthorityHeight > 0 && passedP3 && !input.OnGround && double.IsFinite(input.GearHeightFeet) &&
            input.GearHeightFeet < flareAuthorityHeight;
        double flarePitchScale = flareActive ? AircraftProfile.Active.LandingFlarePitchGainScale : 1.0;
        pitchGain *= flarePitchScale;
        double pitchFeedback = pitchGain * pitchError - PitchRateGain * AircraftProfile.Active.LandingPitchRateGainScale * Math.Sqrt(flarePitchScale) * (pitchRate - desiredPitchRate) +
            PitchRateFeedforward * desiredPitchRate;
        double elevatorBias = state.PitchPathOffsetDegrees.HasValue ? state.ElevatorBias :
            input.ElevatorPosition - pitchFeedback;
        bool blendRolloutAtContact = AircraftProfile.Active.LandingRolloutBlendAtFirstContact;
        bool runwayContact = airborne && input.OnGround && insideRunway;
        bool contactPending = !touchdown && (confirmationSeconds > 0 && contacts > 0 || blendRolloutAtContact && runwayContact);
        if (continuous && !touchdown && !contactPending)
            elevatorBias = Integrate(elevatorBias, pitchFeedback,
                PitchIntegralGain * AircraftProfile.Active.LandingPitchIntegralScale * (along >= curve.FlareStartAlongMeters ? AircraftProfile.Active.LandingFlareIntegralFactor : 1) * pitchError * dt, -1, 1);
        double elevator = touchdown ? 0 : contactPending || !continuous ? state.ElevatorCommand ?? input.ElevatorPosition :
            Math.Clamp(elevatorBias + pitchFeedback, -1, 1);
        // Kein Höhenruderstoß: Die Stellrate des Befehls ist begrenzt (ein Pilot bewegt das Horn nicht in 0,02 s um 25 %).
        if (continuous && !touchdown && state.ElevatorCommand is { } previousElevator)
            elevator = previousElevator + Math.Clamp(elevator - previousElevator,
                -ElevatorRateLimitPerSecond * dt, ElevatorRateLimitPerSecond * dt);
        double rolloutNoseDown = AircraftProfile.Active.LandingRolloutNoseDownMaximum;
        if ((runwayTouchdown || blendRolloutAtContact && runwayContact) && !completed && runwayContact && rolloutNoseDown > 0 &&
            (continueContact || blendRolloutAtContact))
        {
            // Bei bereits zügig sinkender Nase bleibt nur der leichte Ausrolldruck übrig.
            double predictedPitch = pitch + 0.3 * Math.Min(pitchRate, 0);
            double pitchFraction = Math.Clamp((predictedPitch + 0.5) / 2.0, 0, 1);
            double speedFraction = Math.Clamp((input.GroundSpeedMetersPerSecond - 5) / 25, 0, 1);
            double descentDamping = Math.Clamp((2.0 + pitchRate) / 1.25, 0, 1);
            double rolloutTarget = -rolloutNoseDown * Math.Max(0.10, pitchFraction * speedFraction * descentDamping);
            double previous = state.ElevatorCommand ?? input.ElevatorPosition;
            double stepTime = continuous && dt <= 0.25 ? dt : blendRolloutAtContact ? 0 : dt;
            double buildupStep = ElevatorRateLimitPerSecond * (1 + 0.3 * descentDamping) * stepTime;
            double releaseStep = ElevatorRateLimitPerSecond * stepTime;
            elevator = previous + Math.Clamp(rolloutTarget - previous, -buildupStep, releaseStep);
        }
        else if (blendRolloutAtContact && runwayTouchdown && !input.OnGround && state.ElevatorCommand is { } lastRolloutElevator)
        {
            // Bei einem Hüpfer keinen zusätzlichen Tiefenruderbefehl in der Luft aufbauen und nicht abrupt neutralisieren.
            double step = continuous && dt <= 0.25 ? ElevatorRateLimitPerSecond * dt : 0;
            elevator = lastRolloutElevator + Math.Clamp(-lastRolloutElevator, -step, step);
        }
        // Mit Klappenfreigabeprofil bleibt der Schub auch nach Stufe 1 auf der Untergrenze, bis IAS die Stufe 2 erlaubt;
        // sonst fiel die Fahrt nur langsam und Stufe 2 blieb gesperrt.
        bool reduceForFlaps = midpointSchedule ? !state.GearDownRequested && predictedSpeed > configurationSpeed : !smoothFlapDeceleration && passedP1 && (requestedFlapsStage == 0 && predictedSpeed > flapsGateSpeed + 2 ||
            profileGateActive && requestedFlapsStage == 1 && !passedP3 &&
            !AircraftProfile.Active.LandingFlapSpeedAllowed(2, input.IndicatedAirspeedKnots));
        bool stillFastOnFinal = (passedP3 || decelerationStart.HasValue) && Math.Min(predictedSpeed, input.IndicatedAirspeedKnots) - targetSpeed >
            AircraftProfile.Active.LandingFinalDecelerationMarginKnots;
        // Erst nach bestätigter Konfiguration und nur bei Überschuss auch in der vorhergesagten Fahrt.
        bool idleForDeceleration = AircraftProfile.Active.LandingUseIdleForConfirmedConfigurationOverspeed &&
            decelerationStart.HasValue && input.EarlyDecelerationConfigurationConfirmed && !input.OnGround && stillFastOnFinal;
        double minimumThrottle = AircraftProfile.Active.LandingMinimumThrottlePercent;
        // Fällt die Soll-IAS ab P4 auf die Aufsetzgeschwindigkeit, darf der Schub bis auf die Leerlaufstellung sinken; mit der
        // Untergrenze von 25 % blieb die Fahrt beim Aufsetzen bei 67 kt (C172, c172_diag5) statt bei ca. 60 kt.
        if (touchdownRampActive)
            minimumThrottle = Math.Min(minimumThrottle, AircraftProfile.Active.LandingCutThrottlePercent);
        double maximumThrottle = Math.Min(100.0, AircraftProfile.Active.LandingMaximumThrottlePercent);
        AutoLandThrottleState? continuousThrottle = !cut
            ? AutoLandThrottleController.Update(state.ContinuousThrottle, new(input.IndicatedAirspeedKnots,
                targetSpeed, input.ThrottlePositionsPercent.Average(), continuous ? dt : 0, minimumThrottle, maximumThrottle,
                reduceForFlaps || idleForDeceleration))
            : null;
        double[] throttles = new double[input.ThrottlePositionsPercent.Count];
        Array.Fill(throttles, continuousThrottle?.CommandPercent ?? AircraftProfile.Active.LandingCutThrottlePercent);
        AutoLandLandingState updated = state with
        {
            SampleUtc = input.SampleUtc, SimulationSeconds = input.SimulationSeconds,
            PreviousVerticalSpeedFeetPerSecond = input.VerticalSpeedFeetPerSecond,
            PreviousSpeedKnots = input.IndicatedAirspeedKnots, PreviousPitchNoseUpDegrees = pitch,
            PitchRateDegreesPerSecond = pitchRate,
            PreviousCurvePathDegrees = curvePath, CurvePathRateDegreesPerSecond = curvePathRate,
            RawPitchRateDegreesPerSecond = continuous ? rawPitchRate : null,
            PreviousMeasuredOffsetDegrees = measuredOffset, OffsetRateDegreesPerSecond = offsetRate,
            PreviousDesiredPitchRate = desiredPitchRate, PreviousFeedforwardPitch = feedforwardPitch,
            PreviousTargetPathDegrees = targetPath, TargetPathRateDegreesPerSecond = targetPathRate,
            PitchPathOffsetDegrees = pathOffset, ElevatorBias = elevatorBias, ElevatorCommand = elevator,
            AirborneObserved = airborne, GroundContactSamples = contacts, TouchdownConfirmed = touchdown,
            ThrottleCut = cut, FlapsStageOne = flaps, StandstillSamples = stopped,
            RunwayContactSamples = runwayContacts, RunwayTouchdownConfirmed = runwayTouchdown,
            GroundContactSinceSeconds = groundSince, RunwayContactSinceSeconds = runwaySince,
            GearDownRequested = state.GearDownRequested || requestGearDown,
            PaEntrySpeedKnots = paEntrySpeed, PassedP1 = passedP1, PassedP3 = passedP3,
            RequestedFlapsStage = requestedFlapsStage, FlapsStageOneReleaseAlongMeters = releaseAlong,
            SpeedRateKnotsPerSecond = speedRate,
            EarlyDecelerationStartAlongMeters = decelerationStart,
            FlapsStageTwoConfirmedAlongMeters = stageTwoConfirmedAlong,
            ContinuousThrottle = continuousThrottle
        };

        return new(updated, true, completed, elevator, Array.AsReadOnly(throttles), touchdown,
            flapsIndex, curve, targetVs, targetPitch, pitchRate, insideRunway, stoppedOutside, requestGearDown);
    }

    private static double PathAngle(double verticalSpeedFeetPerSecond, double trueAirspeedKnots)
    {
        // GS bestimmt die räumliche Sinkrate; der aerodynamische Winkel bezieht sich auf TAS.
        double speed = trueAirspeedKnots * 1852 / 3600;
        return speed > 0 ? Math.Asin(Math.Clamp(verticalSpeedFeetPerSecond * 0.3048 / speed, -1, 1)) *
            180 / Math.PI : 0;
    }

    private static double Integrate(double bias, double feedback, double increment, double minimum, double maximum)
    {
        // Nur den Integrationsschritt begrenzen. Eine kurzzeitige P-/D-Sättigung darf
        // den übernommenen Gleichgewichtsbias nicht durch Rückrechnung verschieben.
        double command = bias + feedback;
        return bias + (increment >= 0 ? Math.Min(increment, Math.Max(0, maximum - command)) :
            Math.Max(increment, Math.Min(0, minimum - command)));
    }
}

/// <summary>Umgebungssuche mit höchstens drei Abrufen; nur ein leeres Ergebnis vergrößert den Radius.</summary>
internal static class AutoLandAirportSearch
{
    internal const double InitialRadiusNauticalMiles = 50.0;
    internal const int MaximumAttempts = 3;
    internal const double MetersPerNauticalMile = 1852.0;

    internal static async Task<IReadOnlyList<T>> FindAsync<T>(
        Func<double, CancellationToken, Task<IReadOnlyList<T>>> request,
        CancellationToken cancellationToken,
        double initialRadiusNauticalMiles = InitialRadiusNauticalMiles)
    {
        ArgumentNullException.ThrowIfNull(request);
        if (!double.IsFinite(initialRadiusNauticalMiles) || initialRadiusNauticalMiles <= 0.0 ||
            !double.IsFinite(initialRadiusNauticalMiles * 4.0))
            throw new ArgumentOutOfRangeException(nameof(initialRadiusNauticalMiles));
        double radius = initialRadiusNauticalMiles;
        for (int attempt = 0; attempt < MaximumAttempts; attempt++, radius *= 2.0)
        {
            cancellationToken.ThrowIfCancellationRequested();
            IReadOnlyList<T> airports = await request(radius, cancellationToken);
            cancellationToken.ThrowIfCancellationRequested();
            if (airports.Count != 0)
                return airports;
        }
        return [];
    }

    internal static bool IsWithinRadius(AutoLandPosition origin, AutoLandPosition airport,
        double radiusNauticalMiles)
    {
        if (!double.IsFinite(radiusNauticalMiles) || radiusNauticalMiles <= 0.0)
            throw new ArgumentOutOfRangeException(nameof(radiusNauticalMiles));
        // Kleine Toleranz für Rundungsfehler bei Punkten exakt auf dem Rand.
        return AutoLand.DistanceMeters(origin, airport) <= radiusNauticalMiles * MetersPerNauticalMile + 0.001;
    }
}

/// <summary>Begrenzter Detailabruf ohne UI- oder SimConnect-Abhängigkeit. Nutzung auf dem UI-Thread.</summary>
internal sealed class AutoLandFacilityLoadQueue<T> where T : notnull
{
    private readonly LinkedList<T> waiting = new();
    private readonly Dictionary<T, LinkedListNode<T>> queued = [];
    private readonly Dictionary<T, DateTimeOffset> pending = [];
    private readonly int maximumPending;
    private readonly TimeSpan timeout;

    internal AutoLandFacilityLoadQueue(IEnumerable<T> items, int maximumPending, TimeSpan timeout)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentOutOfRangeException.ThrowIfLessThan(maximumPending, 1);
        ArgumentOutOfRangeException.ThrowIfLessThanOrEqual(timeout, TimeSpan.Zero);
        this.maximumPending = maximumPending;
        this.timeout = timeout;
        foreach (T item in items)
        {
            if (!queued.ContainsKey(item))
                queued.Add(item, waiting.AddLast(item));
        }
    }

    internal int PendingCount => pending.Count;
    internal int WaitingCount => queued.Count;

    internal void Prioritize(T item)
    {
        if (!queued.TryGetValue(item, out LinkedListNode<T>? node))
            return;
        waiting.Remove(node);
        waiting.AddFirst(node);
    }

    internal IReadOnlyList<T> TakeReady(DateTimeOffset now)
    {
        List<T> result = [];
        while (pending.Count < maximumPending && waiting.First is { } node)
        {
            waiting.RemoveFirst();
            queued.Remove(node.Value);
            pending.Add(node.Value, now + timeout);
            result.Add(node.Value);
        }
        return result;
    }

    internal bool Complete(T item) => pending.Remove(item);

    internal IReadOnlyList<T> Expire(DateTimeOffset now)
    {
        T[] expired = [.. pending.Where(pair => pair.Value <= now).Select(pair => pair.Key)];
        foreach (T item in expired)
            pending.Remove(item);
        return expired;
    }
}

/// <summary>Nur Kartenplanung; Radius ist eine explizite Darstellungsgröße, kein Reglerlimit.</summary>
public sealed record AutoLandEntryInput(AutoLandPosition AircraftPosition, double HeadingTrueDegrees,
    AutoLandPosition Pa, double ApproachTrueDegrees, double RadiusMeters, double MinimumLengthMeters = 0.0);

public enum AutoLandEntryKind { Direct, TurnBack, PassPaThenTurnBack }

/// <summary>Geordnete Pfeilposition mit wahrer Flugrichtung.</summary>
public sealed record AutoLandEntryArrow(AutoLandPosition Position, double HeadingTrueDegrees);

public sealed record AutoLandEntryPlan(AutoLandEntryKind Kind, double StraightBeforeTurnMeters,
    double LengthMeters, IReadOnlyList<AutoLandEntryArrow> Arrows, double FinalStraightMeters = 0.0);

/// <summary>Reine geometrische Anflugmarkierung ohne Simulatorzugriff oder Flugsteuerung.</summary>
public static class AutoLandEntryPath
{
    public const double DefaultRadiusMeters = 1852.0;
    private const double Tau = 2 * Math.PI;
    private const double Degrees = 180 / Math.PI;
    // Reserve zur 30°-Reglergrenze für Rollverzögerung und Querfehlerkorrektur.
    private const double DesignBankDegrees = 24.0;

    public static double CalculateRadiusMeters(double trueAirspeedKnots, double groundSpeedKnots, double bankDegrees = DesignBankDegrees)
    {
        if (!double.IsFinite(trueAirspeedKnots) || trueAirspeedKnots <= 0)
            throw new ArgumentOutOfRangeException(nameof(trueAirspeedKnots));
        if (!double.IsFinite(groundSpeedKnots) || groundSpeedKnots <= 0)
            throw new ArgumentOutOfRangeException(nameof(groundSpeedKnots));
        if (!double.IsFinite(bankDegrees) || bankDegrees <= 0 || bankDegrees > 30)
            throw new ArgumentOutOfRangeException(nameof(bankDegrees));

        double speed = Math.Max(trueAirspeedKnots, groundSpeedKnots) * (1852.0 / 3600.0);
        return Math.Max(DefaultRadiusMeters, speed * speed / (9.80665 * Math.Tan(bankDegrees / Degrees)));
    }

    /// <summary>Planungs-Querneigung des Eindrehradius (Testvorschrift E: 15 bis 18 Grad).</summary>
    public const double PlanningBankDegrees = 16.0;

    /// <summary>Wahre Fluggeschwindigkeit aus der angezeigten (Normatmosphäre, Höhe in ft als Druckhöhe).</summary>
    public static double TrueAirspeedKnots(double indicatedAirspeedKnots, double altitudeFeet)
    {
        double densityRatio = Math.Pow(Math.Max(1.0 - 6.8755856e-6 * Math.Clamp(altitudeFeet, -1000.0, 40000.0), 0.01), 4.2558797);
        return indicatedAirspeedKnots / Math.Sqrt(densityRatio);
    }

    /// <summary>
    /// Eindrehradius der Planung (Testvorschrift E): so groß, dass das Flugzeug ihn leicht schafft. Mindestens 1 NM, der Radius bei der Planungs-Querneigung
    /// und 20 % über dem Mindestradius bei der größten Autopilot-Querneigung; der größte Wert gilt. Die Geschwindigkeit ist die größere von TAS und
    /// Geschwindigkeit über Grund.
    /// </summary>
    public static double CalculatePlanningRadiusMeters(double trueAirspeedKnots, double groundSpeedKnots, double planningBankDegrees,
        double maximumBankDegrees)
    {
        if (!double.IsFinite(trueAirspeedKnots) || trueAirspeedKnots <= 0)
            throw new ArgumentOutOfRangeException(nameof(trueAirspeedKnots));
        if (!double.IsFinite(groundSpeedKnots) || groundSpeedKnots <= 0)
            throw new ArgumentOutOfRangeException(nameof(groundSpeedKnots));
        if (!double.IsFinite(planningBankDegrees) || planningBankDegrees <= 0 || planningBankDegrees > 30 ||
            !double.IsFinite(maximumBankDegrees) || maximumBankDegrees <= 0 || maximumBankDegrees > 30)
            throw new ArgumentOutOfRangeException(nameof(planningBankDegrees));
        double speed = Math.Max(trueAirspeedKnots, groundSpeedKnots) * (1852.0 / 3600.0);
        double Turn(double bank) => speed * speed / (9.80665 * Math.Tan(bank / Degrees));
        return Math.Max(DefaultRadiusMeters, Math.Max(Turn(planningBankDegrees), 1.2 * Turn(maximumBankDegrees)));
    }

    private readonly record struct Point(double X, double Y)
    {
        public static Point operator +(Point a, Point b) => new(a.X + b.X, a.Y + b.Y);
        public static Point operator -(Point a, Point b) => new(a.X - b.X, a.Y - b.Y);
        public static Point operator *(double scale, Point p) => new(scale * p.X, scale * p.Y);
        public double Length => Math.Sqrt(X * X + Y * Y);
    }

    private sealed record Curve(Point StartCenter, Point EndCenter, int StartSide, int EndSide,
        double Tangent, double FirstAngle, double LastAngle, double Straight, double Length);

    public static AutoLandEntryPlan Create(AutoLandEntryInput input)
    {
        ArgumentNullException.ThrowIfNull(input);
        // Die vorhandenen öffentlichen Geometrie-APIs validieren beide Positionen.
        double distance = AutoLand.DistanceMeters(input.Pa, input.AircraftPosition);
        if (!double.IsFinite(input.HeadingTrueDegrees) || !double.IsFinite(input.ApproachTrueDegrees))
            throw new ArgumentException("Wahre Kurse müssen endlich sein.", nameof(input));
        if (!double.IsFinite(input.RadiusMeters) || input.RadiusMeters <= 0)
            throw new ArgumentOutOfRangeException(nameof(input), input.RadiusMeters, "RadiusMeters muss endlich und größer als 0 sein.");

        double course = Normalize(input.ApproachTrueDegrees / Degrees);
        double theta = Normalize(course - input.HeadingTrueDegrees / Degrees);
        double bearing = Bearing(input.Pa, input.AircraftPosition);
        double relative = course - bearing;
        Point original = new(distance * Math.Cos(relative), distance * Math.Sin(relative));
        Point start = original;
        double radius = input.RadiusMeters;
        bool opposite = Math.Cos(theta) < -1e-12;
        double forward = 0;
        AutoLandEntryKind kind = opposite ? AutoLandEntryKind.TurnBack : AutoLandEntryKind.Direct;
        // Alle CSC-Kandidaten unmittelbar ab der Flugzeugposition vergleichen.
        // Kein erzwungenes Passieren der PA-Querlinie vor der ersten Kurve.
        // Mit Endgerade endet die Kurve auf der verlängerten Mittellinie um finalStraight vor PA; von dort geht es geradeaus bis PA.
        Curve? FindBest(double finalStraight)
        {
            Curve? found = null;
            foreach (int firstSide in new[] { -1, 1 })
            foreach (int lastSide in new[] { -1, 1 })
            {
                Point firstCenter = start + (firstSide * radius) * Left(theta);
                Point lastCenter = new(-finalStraight, lastSide * radius);
                Point delta = lastCenter - firstCenter;
                double d = delta.Length;
                double offset = (lastSide - firstSide) * radius;
                double tangent;
                double straight;
                if (d < 1e-7)
                {
                    if (firstSide != lastSide)
                        continue;
                    tangent = 0;
                    straight = 0;
                }
                else
                {
                    if (Math.Abs(offset) > d + 1e-7)
                        continue;
                    tangent = Math.Atan2(delta.Y, delta.X) - Math.Asin(Math.Clamp(offset / d, -1, 1));
                    straight = Math.Sqrt(Math.Max(0, d * d - offset * offset));
                }
                double firstAngle = Normalize(firstSide * (tangent - theta));
                double lastAngle = Normalize(lastSide * -tangent);
                double length = radius * (firstAngle + lastAngle) + straight;
                if (found == null || length < found.Length)
                    found = new(firstCenter, lastCenter, firstSide, lastSide,
                        tangent, firstAngle, lastAngle, straight, length);
            }
            return found;
        }
        Curve curve = FindBest(0) ?? throw new ArgumentException("Keine tangentiale Anflugkurve möglich.", nameof(input));
        double finalStraightMeters = 0;
        if (double.IsFinite(input.MinimumLengthMeters) && input.MinimumLengthMeters > forward + curve.Length)
        {
            // Gesamtlänge (Endgerade + Kurve) wächst mit der Endgerade nicht ab; kleinste Endgerade, die die Mindestlänge erreicht.
            double low = 0, high = input.MinimumLengthMeters;
            for (int i = 0; i < 48; i++)
            {
                double middle = 0.5 * (low + high);
                Curve? candidate = FindBest(middle);
                if (candidate != null && forward + middle + candidate.Length >= input.MinimumLengthMeters)
                    high = middle;
                else
                    low = middle;
            }
            finalStraightMeters = high;
            curve = FindBest(high) ?? curve;
        }
        List<AutoLandEntryArrow> arrows = [];
        // Gleichmäßige Pfeilabstände; Kreise mit mindestens 36 Positionen pro Vollkreis.
        double spacing = Math.Min(250, radius * Math.PI / 18);
        double total = forward + curve.Length + finalStraightMeters;
        if (total < 1e-7)
            return new(kind, forward, 0, Array.AsReadOnly<AutoLandEntryArrow>(
                [new AutoLandEntryArrow(input.Pa, Normalize(course) * Degrees)]));
        int steps = Math.Max(1, (int)Math.Ceiling(total / spacing));
        for (int i = 0; i <= steps; i++)
        {
            double along = total * i / steps;
            Point point;
            double heading;
            if (along < forward)
            {
                point = original + along * Direction(theta);
                heading = theta;
            }
            else
            {
                double remaining = along - forward;
                double firstLength = radius * curve.FirstAngle;
                if (remaining < firstLength)
                {
                    heading = theta + curve.StartSide * remaining / radius;
                    point = curve.StartCenter - (curve.StartSide * radius) * Left(heading);
                }
                else if (remaining < firstLength + curve.Straight)
                {
                    heading = curve.Tangent;
                    point = curve.StartCenter - (curve.StartSide * radius) * Left(heading)
                        + (remaining - firstLength) * Direction(heading);
                }
                else if (remaining < firstLength + curve.Straight + radius * curve.LastAngle)
                {
                    heading = curve.Tangent + curve.EndSide *
                        Math.Clamp((remaining - firstLength - curve.Straight) / radius, 0, curve.LastAngle);
                    point = curve.EndCenter - (curve.EndSide * radius) * Left(heading);
                }
                else
                {
                    // Endgerade auf der verlängerten Mittellinie bis PA (Kurs = Anflugkurs, im Kurswinkelsystem 0).
                    heading = 0;
                    point = new Point(-finalStraightMeters, 0) +
                        (remaining - firstLength - curve.Straight - radius * curve.LastAngle) * Direction(0);
                }
            }
            AutoLandPosition position = i == steps ? input.Pa :
                AutoLand.Destination(input.Pa, (course - Math.Atan2(point.Y, point.X)) * Degrees, point.Length);
            arrows.Add(new(position, i == steps ? Normalize(course) * Degrees : Normalize(course - heading) * Degrees));
        }
        return new(kind, forward, total, arrows.AsReadOnly(), finalStraightMeters);
    }

    private static Point Direction(double angle) => new(Math.Cos(angle), Math.Sin(angle));
    private static Point Left(double angle) => new(-Math.Sin(angle), Math.Cos(angle));
    private static double Normalize(double angle)
    {
        double value = (angle % Tau + Tau) % Tau;
        return value < 1e-10 || Tau - value < 1e-10 ? 0 : value;
    }

    private static double Bearing(AutoLandPosition from, AutoLandPosition to)
    {
        double lat1 = from.LatitudeDegrees / Degrees;
        double lat2 = to.LatitudeDegrees / Degrees;
        double lon = (to.LongitudeDegrees - from.LongitudeDegrees) / Degrees;
        return Math.Atan2(Math.Sin(lon) * Math.Cos(lat2),
            Math.Cos(lat1) * Math.Sin(lat2) - Math.Sin(lat1) * Math.Cos(lat2) * Math.Cos(lon));
    }
}

/// <summary>Unveränderlicher Fortschritt auf genau der gezeichneten Kurve, keine P1-Navigation.</summary>
public sealed record AutoLandAlignmentState(int Segment = 0, AutoLandPosition? PreviousPosition = null,
    DateTime? SampleUtc = null, bool PaReached = false, double MaximumCrossTrackMeters = 0,
    double MaximumAltitudeErrorFeet = 0, int Samples = 0,
    double MinimumDistanceToPaMeters = double.PositiveInfinity, double MaximumRequiredBankDegrees = 0);

/// <summary>Telemetriesatz für die Ausrichtung entlang der Einflugkurve.</summary>
public sealed record AutoLandAlignmentInput(AutoLandEntryPlan Path, AutoLandPosition Position,
    double HeadingTrueDegrees, double GroundTrackTrueDegrees, double IndicatedAirspeedKnots,
    double StallSpeedKnots, double CruiseSpeedKnots, double AltitudeFeet,
    DateTime SampleUtc, double TargetAltitudeFeet = AutoLandAlignment.TargetAltitudeFeet);

public sealed record AutoLandAlignmentOutput(AutoLandAlignmentState State, double HeadingTrueDegrees,
    double CrossTrackMeters, double DistanceToPaMeters, double RemainingMeters,
    double GroundSpeedMetersPerSecond, double EstimatedRequiredBankDegrees);

/// <summary>Reine Kurvenführung über HDG-Sollwerte; bestehende ALT-/HDG-Regler bleiben unverändert.</summary>
public static class AutoLandAlignment
{
    /// <summary>Standard-Anflughöhe über Bahn (Kleinflugzeug); Großflugzeuge verwenden 3000 ft über die Planung.</summary>
    public const double TargetAltitudeFeet = 1500;
    // 10-s-HDG-Nachführung plus 0,5-Drehratenvorhalt des früheren Kursreglers.
    // Dies ist eine Führungsannahme, kein zusätzliches Bank-, Geschwindigkeits- oder Abbruchlimit.
    private const double HeadingResponseSeconds = 15;
    // Der HDG-Regler folgt einem Kurssollwert mit einer Verzögerung von rund 6 s (Drehratensoll = Fehler/5 s mit
    // Drehratendämpfung). Ein längerer Vorhalt lässt das Flugzeug in der Kurve enger als die Sollkurve fliegen.
    private const double PreviewSeconds = 6;

    public static AutoLandAlignmentOutput Update(AutoLandAlignmentState state, AutoLandAlignmentInput input)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(input.Path);
        IReadOnlyList<AutoLandEntryArrow> points = input.Path.Arrows;
        if (points.Count == 0 || !double.IsFinite(input.HeadingTrueDegrees) ||
            !double.IsFinite(input.GroundTrackTrueDegrees) ||
            !double.IsFinite(input.IndicatedAirspeedKnots) || input.IndicatedAirspeedKnots <= 0 ||
            !double.IsFinite(input.StallSpeedKnots) || input.StallSpeedKnots <= 0 ||
            !double.IsFinite(input.CruiseSpeedKnots) || input.CruiseSpeedKnots <= input.StallSpeedKnots ||
            !double.IsFinite(input.AltitudeFeet))
            throw new ArgumentException("Ungültige Ausrichtungstelemetrie oder Einflugkurve.", nameof(input));
        double paDistance = AutoLand.DistanceMeters(input.Position, points[^1].Position);
        if (state.SampleUtc is DateTime previousTime && input.SampleUtc <= previousTime)
            throw new ArgumentException("Die Ausrichtung benötigt einen neuen Positionsmesswert.", nameof(input));
        double dt = state.SampleUtc.HasValue ? (input.SampleUtc - state.SampleUtc.Value).TotalSeconds : 0;
        double travelled = state.PreviousPosition is { } previous ? AutoLand.DistanceMeters(previous, input.Position) : 0;
        // Dieselbe 2-s-Datenlückenerkennung wie im bestehenden HDG-Regler.
        bool continuous = dt > 0 && dt <= 2 && state.PreviousPosition != null;
        double groundSpeed = continuous ? travelled / dt : input.IndicatedAirspeedKnots * 0.5144444444444445;
        int segment = Math.Clamp(state.Segment, 0, Math.Max(0, points.Count - 2));
        // Nur ein Vorwärtsübertritt über die Querlinie zählt, nicht die Nähe zum Punkt.
        bool crossedPa = continuous && state.PreviousPosition is { } previousPosition &&
            CrossedPointLine(points[^1].Position, points[^1].HeadingTrueDegrees, previousPosition, input.Position);
        if (points.Count == 1)
            return new(state with { PaReached = state.PaReached || crossedPa, PreviousPosition = input.Position,
                SampleUtc = input.SampleUtc, Samples = state.Samples + 1 }, points[0].HeadingTrueDegrees,
                paDistance, paDistance, paDistance, groundSpeed, 0);

        var projection = Project(points[segment].Position, points[segment + 1].Position, input.Position);
        // Nur benachbarte Segmente vorwärts verfolgen: keine Sprünge auf eine spätere Schleife bei PA.
        while (segment + 2 < points.Count)
        {
            var next = Project(points[segment + 1].Position, points[segment + 2].Position, input.Position);
            if (next.Distance >= projection.Distance || projection.Fraction < 1)
                break;
            segment++;
            projection = next;
        }
        double fraction = Math.Clamp(projection.Fraction, 0, 1);
        double curvatureDegreesPerMeter = Difference(points[segment].HeadingTrueDegrees,
            points[segment + 1].HeadingTrueDegrees) / Math.Max(1e-6, projection.Length);
        double turnRate = curvatureDegreesPerMeter * groundSpeed;
        double speedFactor = 0.5 + 0.5 * Math.Clamp((input.IndicatedAirspeedKnots - input.StallSpeedKnots) /
            (input.CruiseSpeedKnots - input.StallSpeedKnots), 0, 1);
        double correction = -Math.Atan2(projection.Cross, Math.Max(1, groundSpeed * HeadingResponseSeconds)) * 180 / Math.PI;
        double windCorrection = Difference(input.GroundTrackTrueDegrees, input.HeadingTrueDegrees);
        // Den vorhandenen Vorhalthorizont entlang der geplanten Kurve auswerten,
        // statt die lokale Krümmung über Kurvenende/Krümmungswechsel hinaus fortzusetzen.
        // Bei konstanter Krümmung bleibt der bisherige Vorhalt unverändert.
        double previewHeading = PreviewHeading(points, segment, fraction,
            groundSpeed * PreviewSeconds / speedFactor);
        double target = Normalize(previewHeading + correction + windCorrection);
        // Auch am letzten Segment tangential führen: direktes Zurückpeilen auf PA
        // würde bei seitlichem Vorbeiflug einen unnötigen Vollkreis verlangen.
        double remaining = (1 - fraction) * projection.Length;
        for (int i = segment + 1; i + 1 < points.Count; i++)
            remaining += AutoLand.DistanceMeters(points[i].Position, points[i + 1].Position);
        // Passieren bedeutet vorwärts über die Querlinie durch PA, senkrecht zum
        // Endkurs (PA -> P1). Kein seitliches Samplelängen-Limit: das verwechselt
        // das Passieren mit einem exakten Punkttreffer. Nur das letzte Segment
        // und aufeinanderfolgende Samples dürfen diesen Übergang auslösen.
        bool reached = state.PaReached || (segment == points.Count - 2 && crossedPa);
        double bank = Math.Atan(groundSpeed * (turnRate * Math.PI / 180) / 9.80665) * 180 / Math.PI;
        AutoLandAlignmentState updated = state with
        {
            Segment = segment, PreviousPosition = input.Position, SampleUtc = input.SampleUtc,
            PaReached = reached, Samples = state.Samples + 1,
            MaximumCrossTrackMeters = Math.Max(state.MaximumCrossTrackMeters, projection.Distance),
            MaximumAltitudeErrorFeet = Math.Max(state.MaximumAltitudeErrorFeet,
                Math.Abs(input.AltitudeFeet - input.TargetAltitudeFeet)),
            MinimumDistanceToPaMeters = Math.Min(state.MinimumDistanceToPaMeters, paDistance),
            MaximumRequiredBankDegrees = Math.Max(state.MaximumRequiredBankDegrees, Math.Abs(bank))
        };
        return new(updated, target, projection.Cross, paDistance, remaining, groundSpeed, bank);
    }

    private static double PreviewHeading(IReadOnlyList<AutoLandEntryArrow> points, int segment,
        double fraction, double distance)
    {
        for (int i = segment; i + 1 < points.Count; i++)
        {
            double length = AutoLand.DistanceMeters(points[i].Position, points[i + 1].Position);
            double available = (1 - fraction) * length;
            if (length > 1e-6 && distance <= available)
                return points[i].HeadingTrueDegrees +
                    Difference(points[i].HeadingTrueDegrees, points[i + 1].HeadingTrueDegrees) *
                    (fraction + distance / length);
            distance -= available;
            fraction = 0;
        }
        // Hinter PA tangential weiterführen, ohne eine neue Flugphase vorwegzunehmen.
        return points[^1].HeadingTrueDegrees;
    }

    private static bool CrossedPointLine(AutoLandPosition point, double courseTrueDegrees,
        AutoLandPosition previous, AutoLandPosition current) =>
        AlongTrackMeters(point, courseTrueDegrees, previous) < 0 &&
        AlongTrackMeters(point, courseTrueDegrees, current) >= 0;

    private static double AlongTrackMeters(AutoLandPosition origin, double heading, AutoLandPosition position) =>
        AutoLand.DistanceMeters(origin, position) *
        Math.Cos(Difference(heading, Bearing(origin, position)) * Math.PI / 180);

    private static (double Fraction, double Cross, double Length, double Distance) Project(
        AutoLandPosition start, AutoLandPosition end, AutoLandPosition position)
    {
        double length = AutoLand.DistanceMeters(start, end);
        double distance = AutoLand.DistanceMeters(start, position);
        double angle = Difference(Bearing(start, end), Bearing(start, position)) * Math.PI / 180;
        double along = distance * Math.Cos(angle);
        double cross = distance * Math.Sin(angle); // Rechts der Flugrichtung positiv.
        double fraction = length > 1e-6 ? along / length : 1;
        double outside = along - Math.Clamp(along, 0, length);
        return (fraction, cross, length, Math.Sqrt(cross * cross + outside * outside));
    }

    private static double Bearing(AutoLandPosition from, AutoLandPosition to)
    {
        double a = from.LatitudeDegrees * Math.PI / 180, b = to.LatitudeDegrees * Math.PI / 180;
        double lon = (to.LongitudeDegrees - from.LongitudeDegrees) * Math.PI / 180;
        return Normalize(Math.Atan2(Math.Sin(lon) * Math.Cos(b),
            Math.Cos(a) * Math.Sin(b) - Math.Sin(a) * Math.Cos(b) * Math.Cos(lon)) * 180 / Math.PI);
    }

    private static double Normalize(double value) => (value % 360 + 360) % 360;
    private static double Difference(double from, double to) => Normalize(to - from + 180) - 180;
}

/// <summary>Fortschritt ab PA; NextPointIndex bezeichnet das nächste Ziel im Plan (P1 = 1).</summary>
public sealed record AutoLandDirectState(int NextPointIndex = 1, AutoLandPosition? PreviousPosition = null,
    DateTime? SampleUtc = null, double? PreviousBankDegrees = null);

/// <summary>Reine SIM_FRAME-Eingabe ohne Höhen-, Schub- oder Bremsvorgaben.</summary>
public sealed record AutoLandDirectInput(AutoLandPlan Plan, AutoLandPosition Position,
    double HeadingTrueDegrees, double GroundTrackTrueDegrees, double BankDegrees,
    double IndicatedAirspeedKnots, DateTime SampleUtc, DateTime NowUtc, bool ContinueAfterP5 = false,
    bool BlendP3LateralGuidance = false, double AileronScale = 1.0, double MaximumTargetBankDegrees = 5.0,
    double BankPerHeadingError = 0.5);

/// <summary>Normierte direkte Querruderstellung; bei fehlender Freigabe ist die Achse zu neutralisieren.</summary>
public sealed record AutoLandDirectOutput(AutoLandDirectState State, bool HasCommand, bool Completed,
    double AileronPosition = 0, double TargetHeadingTrueDegrees = 0, double TargetBankDegrees = 0,
    double RollRateDegreesPerSecond = 0);

/// <summary>Geordnete Querlinienpassagen PA–P5 und direkte Querruderführung wie im Autostart-Luftpfad.</summary>
public static class AutoLandDirectController
{
    /// <summary>Führt ausschließlich vorwärts; ungültige, alte oder nicht neue Telemetrie liefert keinen Achsenbefehl.</summary>
    public static AutoLandDirectOutput Update(AutoLandDirectState state, AutoLandDirectInput input)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(input);
        ArgumentNullException.ThrowIfNull(input.Plan);
        ArgumentNullException.ThrowIfNull(input.Position);
        IReadOnlyList<AutoLandPoint> points = input.Plan.Points;
        if (points.Count != 6 || points[0].Label != "PA" || points[1].Label != "P1" ||
            points[2].Label != "P2" || points[3].Label != "P3" || points[4].Label != "P4" || points[5].Label != "P5" ||
            !double.IsFinite(input.Plan.CourseTrueDegrees) || state.NextPointIndex is < 1 or > 6)
            throw new ArgumentException("Die Direktführung benötigt den geordneten Plan PA–P5.", nameof(input));
        if (state.NextPointIndex == points.Count && !input.ContinueAfterP5)
            return new(state, false, true);
        if (!ValidPosition(input.Position) || !double.IsFinite(input.HeadingTrueDegrees) ||
            !double.IsFinite(input.GroundTrackTrueDegrees) || !double.IsFinite(input.BankDegrees) ||
            !double.IsFinite(input.IndicatedAirspeedKnots) || input.IndicatedAirspeedKnots <= 0 ||
            input.SampleUtc.Kind != DateTimeKind.Utc || input.SampleUtc == default ||
            input.NowUtc.Kind != DateTimeKind.Utc || input.SampleUtc > input.NowUtc ||
            (input.NowUtc - input.SampleUtc).TotalSeconds > 2)
            return new(state with { PreviousPosition = null, PreviousBankDegrees = null }, false, false);
        if (state.SampleUtc is DateTime previousTime && input.SampleUtc <= previousTime)
            return new(state, false, false);

        double gap = state.SampleUtc is DateTime time ? (input.SampleUtc - time).TotalSeconds : 0;
        int next = state.NextPointIndex;
        if (gap > 0 && gap <= 2 && state.PreviousPosition is { } previous)
        {
            while (next < points.Count)
            {
                double before = GetOffsetsMeters(points[next].Position, input.Plan.CourseTrueDegrees, previous).Along;
                double after = GetOffsetsMeters(points[next].Position, input.Plan.CourseTrueDegrees, input.Position).Along;
                if (!(before < 0 && after >= 0 || before == 0 && after > 0))
                    break;
                next++;
            }
        }
        AutoLandDirectState updated = new(next, input.Position, input.SampleUtc, input.BankDegrees);
        if (next == points.Count && !input.ContinueAfterP5)
            return new(updated, false, true);

        int lateralPoint = input.BlendP3LateralGuidance ? Math.Min(next, 3) : Math.Min(next, points.Count - 1);
        double cross = GetOffsetsMeters(points[lateralPoint].Position, input.Plan.CourseTrueDegrees, input.Position).Cross;
        // Lokale Führungsannahme: 15 s Querabweichungsrückführung wie beim bisherigen Kurvenvorhalt,
        // inklusive gemessenem Windvorhalt; keine zusätzliche Bank- oder Abbruchgrenze.
        double correction = -Math.Atan2(cross, Math.Max(1, input.IndicatedAirspeedKnots * (1852.0 / 3600) * 15)) * 180 / Math.PI;
        double targetHeading = (input.Plan.CourseTrueDegrees + correction +
            Math.IEEERemainder(input.HeadingTrueDegrees - input.GroundTrackTrueDegrees, 360) + 360) % 360;
        double headingError = Math.IEEERemainder(targetHeading - input.HeadingTrueDegrees, 360);
        double rollRate = gap >= 0.05 && gap <= 0.25 && state.PreviousBankDegrees is double bank
            ? (input.BankDegrees - bank) / gap : 0;
        // Unverändert aus AutostartInitialClimbController: Rechtsbank negativ, Rechtsquerruder positiv.
        double bankLimit = double.IsFinite(input.MaximumTargetBankDegrees) && input.MaximumTargetBankDegrees > 0 ? input.MaximumTargetBankDegrees : 5.0;
        double aileronScale = double.IsFinite(input.AileronScale) && input.AileronScale > 0 ? input.AileronScale : 1.0;
        double bankPerError = double.IsFinite(input.BankPerHeadingError) && input.BankPerHeadingError > 0 ? input.BankPerHeadingError : 0.5;
        double targetBank = -Math.Clamp(headingError * bankPerError, -bankLimit, bankLimit);
        double blend = next >= 4 ? 1 : 0;
        if (input.BlendP3LateralGuidance)
        {
            double p3Along = GetOffsetsMeters(points[3].Position, input.Plan.CourseTrueDegrees, input.Position).Along;
            // Stetiger Übergang vor und nach P3, unabhängig vom Umschalten des Wegpunktindex.
            double progress = Math.Clamp((p3Along + 150) / 300, 0, 1);
            blend = progress * progress * (3 - 2 * progress);
        }
        if (blend > 0)
        {
            // Ab P3 feste Bahnmittellinie statt wechselnder Zielpunkt-Querlinien.
            // Vorläufige Auslegung: omega=0,2/s, kritische Dämpfung im idealen Querbewegungsmodell.
            // Keine Garantie für +/-1 m im realen Flugzeugmodell.
            double fixedCross = GetOffsetsMeters(input.Plan.Runway.Center,
                input.Plan.CourseTrueDegrees, input.Position).Cross;
            if (gap <= 0 || gap > 2 || state.PreviousPosition is not { } lastPosition)
                return new(updated, false, false);
            double previousCross = GetOffsetsMeters(input.Plan.Runway.Center,
                input.Plan.CourseTrueDegrees, lastPosition).Cross;
            double crossSpeed = (fixedCross - previousCross) / gap;
            double acceleration = -0.04 * fixedCross - 0.4 * crossSpeed;
            // Rechtsbeschleunigung positiv, SimConnect-Rechtsbank negativ.
            double centerlineBank = -Math.Clamp(Math.Atan(acceleration / 9.80665) * 180 / Math.PI, -5, 5);
            targetBank += blend * (centerlineBank - targetBank);
            double centerlineRollRate = state.PreviousBankDegrees is double previousBank
                ? (input.BankDegrees - previousBank) / gap : 0;
            rollRate += blend * (centerlineRollRate - rollRate);
        }
        double aileronLimit = aileronScale > 1 ? Math.Min(0.15 * aileronScale, 0.4) : 0.15 * aileronScale;
        double aileron = Math.Clamp(((input.BankDegrees - targetBank) * 0.02 + rollRate * 0.01) * aileronScale,
            -aileronLimit, aileronLimit);
        return new(updated, true, false, aileron, targetHeading, targetBank, rollRate);
    }

    /// <summary>Sphärische Querlinienkoordinaten: längs vorwärts positiv, quer rechts positiv.</summary>
    public static (double Along, double Cross) GetOffsetsMeters(AutoLandPosition point,
        double courseTrueDegrees, AutoLandPosition position)
    {
        ArgumentNullException.ThrowIfNull(point);
        ArgumentNullException.ThrowIfNull(position);
        if (!ValidPosition(point) || !ValidPosition(position) || !double.IsFinite(courseTrueDegrees))
            throw new ArgumentException("Ungültige Querliniengeometrie.", nameof(position));
        double latitude = position.LatitudeDegrees * Math.PI / 180;
        double pointLatitude = point.LatitudeDegrees * Math.PI / 180;
        double longitudeDifference = (position.LongitudeDegrees - point.LongitudeDegrees) * Math.PI / 180;
        double course = courseTrueDegrees * Math.PI / 180;
        double east = Math.Cos(latitude) * Math.Sin(longitudeDifference);
        double north = Math.Cos(pointLatitude) * Math.Sin(latitude) -
            Math.Sin(pointLatitude) * Math.Cos(latitude) * Math.Cos(longitudeDifference);
        double forward = east * Math.Sin(course) + north * Math.Cos(course);
        double right = east * Math.Cos(course) - north * Math.Sin(course);
        double dot = Math.Sin(pointLatitude) * Math.Sin(latitude) +
            Math.Cos(pointLatitude) * Math.Cos(latitude) * Math.Cos(longitudeDifference);
        return (6371000.0 * Math.Atan2(forward, dot),
            6371000.0 * Math.Asin(Math.Clamp(right, -1.0, 1.0)));
    }

    private static bool ValidPosition(AutoLandPosition position) =>
        double.IsFinite(position.LatitudeDegrees) && Math.Abs(position.LatitudeDegrees) <= 90 &&
        double.IsFinite(position.LongitudeDegrees) && Math.Abs(position.LongitudeDegrees) <= 180;
}

/// <summary>Zusammenhängender AutoLand-Empfang; unveränderte Werte behalten den Frame-Zeitstempel.</summary>
public sealed record AutoLandFlightSample(DateTime SampleUtc, double LatitudeDegrees, double LongitudeDegrees,
    double HeadingTrueDegrees, double HeadingMagneticDegrees, double GroundTrackTrueDegrees,
    double IndicatedAirspeedKnots, double IndicatedAltitudeFeet)
{
    public bool IsFreshAt(DateTime nowUtc) => SampleUtc.Kind == DateTimeKind.Utc && SampleUtc != default &&
        nowUtc.Kind == DateTimeKind.Utc && SampleUtc <= nowUtc && (nowUtc - SampleUtc).TotalSeconds <= 2 &&
        double.IsFinite(LatitudeDegrees) && double.IsFinite(LongitudeDegrees) &&
        double.IsFinite(HeadingTrueDegrees) && double.IsFinite(HeadingMagneticDegrees) &&
        double.IsFinite(GroundTrackTrueDegrees) && double.IsFinite(IndicatedAirspeedKnots) &&
        double.IsFinite(IndicatedAltitudeFeet);
}

public sealed record AutoLandRolloutState(DateTime? SampleUtc = null, double? HeadingErrorDegrees = null,
    double? RudderCommand = null, double? HeadingTrueDegrees = null, double YawRateDegreesPerSecond = 0,
    double? CrossMeters = null, double PositionDriftMetersPerSecond = 0);
public sealed record AutoLandRolloutInput(AutoLandPlan Plan, AutoLandPosition Position,
    double HeadingTrueDegrees, double GroundSpeedMetersPerSecond, double RudderPosition,
    bool OnGround, DateTime SampleUtc, DateTime NowUtc, bool TrackCenterline = false,
    double GroundTrackTrueDegrees = double.NaN, bool LightDifferentialBraking = false,
    bool UsePositionDrift = false);
public sealed record AutoLandRolloutOutput(AutoLandRolloutState State, bool HasCommand, double RudderPosition = 0,
    double LeftBrakeRelief = 0, double RightBrakeRelief = 0);
public static class AutoLandRolloutController
{
    public static AutoLandRolloutOutput Update(AutoLandRolloutState state, AutoLandRolloutInput input)
    {
        ArgumentNullException.ThrowIfNull(state);
        ArgumentNullException.ThrowIfNull(input);
        if (!input.OnGround || !double.IsFinite(input.GroundSpeedMetersPerSecond) || input.GroundSpeedMetersPerSecond <= 0.1 ||
            !double.IsFinite(input.HeadingTrueDegrees) || !double.IsFinite(input.RudderPosition) ||
            Math.Abs(input.RudderPosition) > 1 || input.SampleUtc == default ||
            input.SampleUtc.Kind != DateTimeKind.Utc || input.NowUtc.Kind != DateTimeKind.Utc ||
            input.SampleUtc > input.NowUtc || (input.NowUtc - input.SampleUtc).TotalSeconds > 2)
            return new(new(), false);
        double dt = state.SampleUtc is { } time ? (input.SampleUtc - time).TotalSeconds : 0.02;
        if (dt <= 0 || dt > 2) return new(new(), false);
        double cross = AutoLandDirectController.GetOffsetsMeters(input.Plan.Runway.Center,
            input.Plan.CourseTrueDegrees, input.Position).Cross;
        if (input.TrackCenterline)
        {
            double speed = input.GroundSpeedMetersPerSecond;
            if (speed >= 3 && !double.IsFinite(input.GroundTrackTrueDegrees))
                return new(new(), false);
            double aim = Math.Clamp(-Math.Atan2(cross, Math.Max(8, speed * 1.8)) * 180 / Math.PI, -12, 12);
            double headingOffset = Math.IEEERemainder(input.HeadingTrueDegrees - input.Plan.CourseTrueDegrees, 360);
            // Kurs über Grund erkennt seitliches Wegrutschen schon im ersten Kontaktframe.
            double trackWeight = Math.Clamp((speed - 3) / 7, 0, 1) * 0.65;
            double trackCorrection = trackWeight > 0
                ? Math.IEEERemainder(input.GroundTrackTrueDegrees - input.HeadingTrueDegrees, 360) : 0;
            double errorToCenterline = aim - headingOffset - trackWeight * trackCorrection;
            double lateralSpeed = trackWeight > 0
                ? speed * Math.Sin(Math.IEEERemainder(input.GroundTrackTrueDegrees - input.Plan.CourseTrueDegrees, 360)
                    * Math.PI / 180) : 0;
            double positionDrift = lateralSpeed;
            if (input.UsePositionDrift && dt <= 0.25 && state.CrossMeters is double previousCross && trackWeight > 0)
            {
                double maxCrossStep = speed * dt;
                double crossStep = cross - previousCross;
                if (Math.Abs(crossStep) <= maxCrossStep)
                {
                    double filterWeight = 1 - Math.Exp(-dt / 0.2);
                    positionDrift = state.PositionDriftMetersPerSecond + filterWeight *
                        (crossStep / dt - state.PositionDriftMetersPerSecond);
                    lateralSpeed += trackWeight * (positionDrift - lateralSpeed);
                }
            }
            double yawRate = 0;
            if (dt <= 0.25 && state.HeadingTrueDegrees is double previousHeading)
            {
                double measuredRate = Math.IEEERemainder(input.HeadingTrueDegrees - previousHeading, 360) / dt;
                yawRate = state.YawRateDegreesPerSecond + (1 - Math.Exp(-dt / 0.2)) *
                    (Math.Clamp(measuredRate, -25, 25) - state.YawRateDegreesPerSecond);
            }
            // Querbewegung auch vor dem Überqueren der Mittellinie abfangen.
            const double maximumRudder = 0.4;
            double driftLead = Math.Clamp(lateralSpeed * 4, -8, 8);
            double desired = Math.Clamp((errorToCenterline - driftLead - 0.7 * yawRate) / 30, -maximumRudder, maximumRudder);
            double previousCommand = Math.Clamp(state.RudderCommand ?? input.RudderPosition, -maximumRudder, maximumRudder);
            // Den Aufbau gegen die Drift beschleunigen, nicht die Rücknahme oder den Maximalausschlag.
            bool buildingCounterRudder = desired * lateralSpeed < 0 && (desired - previousCommand) * lateralSpeed < 0;
            double slew = buildingCounterRudder ? 0.55 + Math.Clamp(Math.Abs(lateralSpeed) / 2, 0, 1) * 1.65 : 0.55;
            // Beim ersten Kontakt darf bereits ein kleiner Gegenimpuls stehen; in der Luft bleibt das Ruder frei.
            double step = state.SampleUtc is null && buildingCounterRudder
                ? 0.04 * slew : Math.Min(dt, 0.1) * slew;
            double command = previousCommand + Math.Clamp(desired - previousCommand, -step, step);
            double brakeRelief = 0;
            if (input.LightDifferentialBraking && command * lateralSpeed < 0 && desired * lateralSpeed < 0)
            {
                double driftAuthority = Math.Clamp((Math.Abs(lateralSpeed) - 0.25) / 1.25, 0, 1);
                double speedAuthority = Math.Clamp((speed - 3) / 5, 0, 1);
                brakeRelief = 0.03 * driftAuthority * speedAuthority;
            }
            // Gegen Rechtsdrift: links voll bremsen, rechts leicht lösen (und umgekehrt).
            return new(new(input.SampleUtc, RudderCommand: command, HeadingTrueDegrees: input.HeadingTrueDegrees,
                YawRateDegreesPerSecond: yawRate, CrossMeters: input.UsePositionDrift ? cross : null,
                PositionDriftMetersPerSecond: input.UsePositionDrift ? positionDrift : 0), true, command,
                LeftBrakeRelief: lateralSpeed < 0 ? brakeRelief : 0,
                RightBrakeRelief: lateralSpeed > 0 ? brakeRelief : 0);
        }
        double correction = -Math.Atan2(cross, Math.Max(5, input.GroundSpeedMetersPerSecond * 3)) * 180 / Math.PI;
        double error = Math.IEEERemainder(input.Plan.CourseTrueDegrees + correction - input.HeadingTrueDegrees, 360);
        double derivative = state.HeadingErrorDegrees is double previous
            ? Math.IEEERemainder(error - previous, 360) / dt : 0;
        // Vorläufige lokale Boden-Auslegung, Vorzeichen wie vorhandene Autostart-Seitenruderführung.
        double rudder = Math.Clamp(input.RudderPosition + (error / 60 + derivative * 0.1) * dt, -1, 1);
        return new(new(input.SampleUtc, error), true, rudder);
    }
}
