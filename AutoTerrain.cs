using GeoTerrain.Storage;
using System.Globalization;
using System.Security;

namespace AutoFly;

/// <summary>
/// Führt den ALT-Sollwert der Auto-Höhe über dem Gelände. Mit Geländedatei gilt: Boden unter dem Flugzeug (Simulator) plus 1000 ft, rechtzeitig
/// angehoben vor höherem Gelände laut Datei (<see cref="TerrainProfile"/>); Absenken gedrosselt. Ohne Datei: 30 s warten, dann 60 s linear abwärts.
/// </summary>
public sealed class TerrainFollow : IAsyncDisposable
{
    public const double HeightAboveGroundFeet = 2000.0;             // Abstand über dem Boden in Fuß, der als Zielhöhe verwendet wird.
    private const double DescentDelaySeconds = 30.0;                // Zeit in Sekunden, die vor einer Absenkung gewartet wird,
                                                                    // um kurzzeitige Geländeabsenkungen zu ignorieren.
    private const double DescentDurationSeconds = 60.0;             // Zeit in Sekunden, über die die Absenkung linear erfolgt,
                                                                    // um ein sanftes Absenken zu ermöglichen.
    private const string GeoPointsFileSearchPattern = "*.gtt";      // Dateisuche nach GeoPoints-Dateien im Programmverzeichnis;
                                                                    // die erste passende Datei wird ausgewählt.
    private static readonly bool geoPointsEnabled = true;           // Die erste passende Datei im Programmverzeichnis wird ausgewählt.
    private const double FileHeightAboveGroundFeet = 1000.0;        // Abstand über dem Boden in Fuß, der als Zielhöhe verwendet wird,
                                                                    // wenn eine GeoPoints-Datei verwendet wird.
    private const double FeetPerMeter = 1.0 / 0.3048;               // Umrechnung von Metern in Fuß.
    public const double LookAheadSeconds = 150.0;                   // Vorausschau in Flugsekunden: Gelände entlang des Tracks bis dahin geht in die Höhenplanung ein.
    private const double FileBandTrust = 0.5;                       // Vertrauen in die Dateihöhe: 1 = Dateihöhe gilt als wahr (sicher), 0,5 = Mitte der Höhenstufe.
                                                                    // Bei 0,5 bleibt vor höherem Gelände mindestens 1000 ft - halbe Stufe (ca. 500 ft) Abstand zum wahren Gelände.
    private const double FileDescentFeetPerMinute = 500.0;          // Größte Absenkrate des Sollwerts mit Geländedatei; Anheben geschieht sofort (Rampe der Planung).
    private const double MaximumFileStepSeconds = 2.0;              // Längster Zeitschritt für die Absenkung (Datenlücken zählen nicht mit).
    private const double FileRiseSmoothingSeconds = 3.0;            // Zeitkonstante, mit der der Sollwert dem Bedarf nach oben folgt. Der Simulatorboden ändert sich in Stufen von ca. 50 ft,
                                                                    // ein Sprung im Sollwert regt den Höhenfang (Steigrate = 6 · Fehler) zu Nickschwingungen an.
    private const double FileRiseDirectFeet = 300.0;                // Liegt der Bedarf mehr als so weit über dem Sollwert, gilt er sofort (Sicherheit vor Gelände).
    private const double DefaultFileUpdateSeconds = 0.5;            // Zeitschritt, wenn der letzte Zeitpunkt fehlt (erste Aktualisierung nach einer Datenlücke).
    private const int EdgeRefinementSteps = 6;                      // Halbierungen zur Bestimmung der Geländestufe zwischen zwei Abtastpunkten (250 m / 64 ≈ 4 m).
    public const double DefaultClimbRateFeetPerMinute = 600.0;      // Steigrate für die Rampe, wenn der Typ keine bestClimbRateFpm angibt.
    private const double MinimumLookAheadMeters = 200.0;             // Mindestlänge der Vorausschau (z. B. im Stand oder ohne Geschwindigkeitswert).
    private const double MaximumLookAheadMeters = 20000.0;           // Obergrenze der Vorausschau (schnelle Flugzeuge).
    private const double MinimumSampleStepMeters = 100.0;           // Kleinster Abstand der Abtastpunkte entlang des Tracks.
    private const int MaximumSampleCount = 120;                      // Höchstzahl der Abtastpunkte entlang des Tracks je Abfrage.
    private const double LateralOffsetKilometers = 0.03;             // Seitlicher Abstand der Zusatzpunkte links und rechts des Tracks.
    private readonly System.Threading.Lock stateGate = new();       // Sperre für den Zugriff auf den internen Zustand,
                                                                    // der von mehreren Threads gelesen und geschrieben wird.
    private readonly TimeProvider timeProvider;                     // Monotone Zeitquelle für die Absenkberechnung.
    private Task ioTask = Task.CompletedTask;                       // Aufgabe für asynchrone E/A-Operationen. 
    private bool readInProgress;                                    // Gibt an, ob eine Leseoperation im Gange ist,
                                                                    // um parallele Leseanforderungen zu verhindern.
    private bool disposed;                                          // Gibt an, ob die Instanz bereits verworfen wurde,
                                                                    // um weitere Operationen zu verhindern.
    private long version;                                           // Gibt die aktuelle Version der Höhenquelle an,
                                                                    // die bei Änderungen inkrementiert wird,
                                                                    // um veraltete Ergebnisse zu erkennen.
    private string? activeFilePath;                                 // Pfad der aktuell verwendeten GeoPoints-Datei,
                                                                    // die für die Höhenberechnung verwendet wird.
    private TransformedTerrainReader? reader;                       // Reader für die GeoPoints-Datei, der die Höhenabfrage durchführt.
    private string? readerPath;                                     // Pfad der aktuell geöffneten GeoPoints-Datei im Reader,
                                                                    // um zu erkennen, ob ein Reader neu geöffnet werden muss.
    private long readerVersion;                                     // Version der Höhenquelle, die beim Öffnen des Readers verwendet wurde,
                                                                    // um zu erkennen, ob der Reader veraltet ist.
    private bool fileSearchCompleted;                               // Gibt an, ob die Suche nach einer GeoPoints-Datei abgeschlossen ist,
                                                                    // um zu verhindern, dass die Suche erneut gestartet wird.
    private bool fileSearchFailed;                                  // Gibt an, ob die Suche nach einer GeoPoints-Datei fehlgeschlagen ist,
                                                                    // um zu verhindern, dass die Suche erneut gestartet wird.
    private double? targetGroundAltitudeFeet;                       // Zielhöhe über dem Boden in Fuß, die von der Höhenquelle berechnet wird.
    private long? descentRequestedTimestamp;                        // Zeitstempel der letzten Anforderung einer Absenkung,
                                                                    // um die Absenkberechnung zu steuern.
    private double lastDescentElapsedSeconds;                       // Zeit in Sekunden, die seit der letzten Absenkberechnung vergangen ist,
                                                                    // um die Absenkberechnung zu steuern.
    private double? requestedTargetAltitudeFeet;                    // Nötige Höhe laut Planung (Bedarf), vor der Absenkdrosselung.
    private double? fileTargetFeet;                                 // Geführter Sollwert mit Geländedatei (Anheben sofort, Absenken gedrosselt).
    private long? fileTargetTimestamp;                              // Zeitstempel der letzten Aktualisierung des geführten Sollwerts.
    private string lastPlanDescription = string.Empty;              // Kurzbeschreibung der letzten Planung (nur für die Diagnoseausgabe).
    private double lastLookAheadMeters;                             // Länge der zuletzt verwendeten Vorausschau (nur für die Diagnoseausgabe).
    public bool Enabled { get; private set; }                       // Schaltet die Höhenquelle ein oder aus.

    /// <summary>Erstellt eine Geländeführung mit der monotonen Systemzeit.</summary>
    public TerrainFollow() : this(TimeProvider.System)
    {
    }

    /// <summary>Erstellt eine Geländeführung mit austauschbarer monotoner Zeitquelle.</summary>
    public TerrainFollow(TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(timeProvider);
        this.timeProvider = timeProvider;
    }

    internal static bool GeoPointsEnabled => geoPointsEnabled;
    internal string? GeoPointsFilePath { get; private set; }
    internal bool UsesGeoPointsFile => geoPointsEnabled &&
        (!fileSearchCompleted || fileSearchFailed || GeoPointsFilePath is not null);
    internal long Version { get { lock (stateGate) return version; } }
    internal double? RequestedTargetAltitudeFeet { get { lock (stateGate) return requestedTargetAltitudeFeet; } }
    internal double LastLookAheadMeters { get { lock (stateGate) return lastLookAheadMeters; } }
    internal string LastPlanDescription { get { lock (stateGate) return lastPlanDescription; } }

    /// <summary>Länge der Vorausschau in Metern: <see cref="LookAheadSeconds"/> Flugzeit bei der Geschwindigkeit über Grund, mindestens 200 m, höchstens 20 km.</summary>
    public static double LookAheadMeters(double? groundSpeedKnots) =>
        groundSpeedKnots is double speed && double.IsFinite(speed) && speed > 0.0
            ? Math.Clamp(speed * 0.514444 * LookAheadSeconds, MinimumLookAheadMeters, MaximumLookAheadMeters)
            : MinimumLookAheadMeters;

    internal async Task FindGeoPointsFileAsync(CancellationToken cancellationToken)
    {
        if (!geoPointsEnabled)
            return;

        string? path = null;
        bool failed = false;
        try
        {
            path = await Task.Run(() =>
            {
                cancellationToken.ThrowIfCancellationRequested();
                string? found = Directory.EnumerateFiles(AppContext.BaseDirectory, GeoPointsFileSearchPattern)
                    .FirstOrDefault();
                cancellationToken.ThrowIfCancellationRequested();

                return found;
            }, cancellationToken).ConfigureAwait(false);
        }
        catch (IOException) { failed = true; }
        catch (UnauthorizedAccessException) { failed = true; }
        catch (SecurityException) { failed = true; }

        lock (stateGate)
        {
            if (disposed || cancellationToken.IsCancellationRequested)
                return;
            if (GeoPointsFilePath != path || fileSearchFailed != failed || !fileSearchCompleted)
            {
                version++;
                ResetTarget();
                ioTask = ReleaseReaderAfterAsync(ioTask);
            }
            GeoPointsFilePath = path;
            activeFilePath = path;
            fileSearchFailed = failed;
            fileSearchCompleted = true;
        }
    }

    /// <summary>Schaltet die Höhenquelle um; die erste gültige Position liefert sofort eine Zielhöhe.</summary>
    public void SetEnabled(bool enabled)
    {
        lock (stateGate)
        {
            if (disposed)
                return;
            Enabled = enabled;
            version++;
            ResetTarget();
            ioTask = ReleaseReaderAfterAsync(ioTask);
        }
    }

    private void ResetTarget()
    {
        targetGroundAltitudeFeet = null;
        requestedTargetAltitudeFeet = null;
        descentRequestedTimestamp = null;
        lastDescentElapsedSeconds = 0.0;
        fileTargetFeet = null;
        fileTargetTimestamp = null;
    }

    internal void HoldFileTargetAltitude(bool invalidatePending = false)
    {
        lock (stateGate)
        {
            if (invalidatePending)
                version++;
            // Eine Datenlücke darf weder die Absenkung fortsetzen noch ihre Wartezeit verbrauchen.
            descentRequestedTimestamp = null;
            lastDescentElapsedSeconds = 0.0;
            fileTargetTimestamp = null;
        }
    }

    /// <summary>
    /// Liest außerhalb des Aufruferthreads die Datei-Höhen entlang des wahren GPS-Tracks für die nächsten <see cref="LookAheadSeconds"/> Sekunden
    /// Flugzeit (Geschwindigkeit über Grund, mindestens 200 m), abgetastet im halben Zellraster der Datei, jeweils mit Punkten 30 m links und
    /// rechts, und plant daraus mit <see cref="TerrainProfile"/> die nötige Höhe: Boden unter dem Flugzeug (groundAltitudeFeet, Simulator)
    /// plus Bodenabstand, rechtzeitig angehoben vor höherem Gelände der Datei. Der Sollwert steigt sofort auf den Bedarf und sinkt höchstens
    /// mit <see cref="FileDescentFeetPerMinute"/>, nie unter den Bedarf. Dateihöhen gelten als Meter direkt in Fuß, ohne Datum- oder Druckkorrektur.
    /// Bei fehlenden Daten, Lesefehlern, Zustandswechsel oder belegtem Reader bedeutet null: den zuletzt angewendeten ALT-Sollwert unverändert halten.
    /// Mit currentAltitudeFeet beginnt das Absenken bei der aktuellen Höhe, wenn diese beim Einschalten über dem Bedarf liegt.
    /// </summary>
    public Task<double?> GetFileTargetAltitudeAsync(string path, double latitude, double longitude,
        double groundTrueTrack, double? currentAltitudeFeet = null, double? groundSpeedKnots = null,
        double? groundAltitudeFeet = null, double climbRateFeetPerMinute = DefaultClimbRateFeetPerMinute,
        CancellationToken cancellationToken = default)
    {
        lock (stateGate)
        {
            if (disposed || !Enabled)
                return Task.FromResult<double?>(null);
            if (cancellationToken.IsCancellationRequested || string.IsNullOrWhiteSpace(path) || !ValidPosition(latitude, longitude) ||
                !double.IsFinite(groundTrueTrack) ||
                (currentAltitudeFeet.HasValue && !double.IsFinite(currentAltitudeFeet.Value)))
            {
                HoldFileTargetAltitude(invalidatePending: true);
                return Task.FromResult<double?>(null);
            }
            if (!string.Equals(activeFilePath, path, StringComparison.OrdinalIgnoreCase))
            {
                activeFilePath = path;
                version++;
                ResetTarget();
            }
            if (readInProgress)
                return Task.FromResult<double?>(null);
            readInProgress = true;
            Task<double?> operation = ReadFileTargetAltitudeAsync(ioTask, path, latitude, longitude,
                groundTrueTrack, version, currentAltitudeFeet, LookAheadMeters(groundSpeedKnots),
                groundSpeedKnots ?? 0.0, groundAltitudeFeet, climbRateFeetPerMinute, cancellationToken);
            ioTask = operation;

            return operation;
        }
    }

    private async Task<double?> ReadFileTargetAltitudeAsync(Task previous, string path, double latitude,
        double longitude, double track, long requestVersion, double? currentAltitudeFeet,
        double lookAheadMeters, double groundSpeedKnots, double? groundAltitudeFeet,
        double climbRateFeetPerMinute, CancellationToken cancellationToken)
    {
        try
        {
            await previous.ConfigureAwait(false);
            (IReadOnlyList<TerrainSample> Samples, double BandFeet)? profile = await Task.Run(() =>
            {
                lock (stateGate)
                {
                    if (disposed || !Enabled || requestVersion != version || cancellationToken.IsCancellationRequested)
                        return ((IReadOnlyList<TerrainSample> Samples, double BandFeet)?)null;
                }

                return QueryTerrainProfile(path, latitude, longitude, track, requestVersion, lookAheadMeters);
            }).ConfigureAwait(false);
            lock (stateGate)
            {
                if (disposed || !Enabled || requestVersion != version)
                    return null;
                TerrainProfilePlan? plan = profile is null || cancellationToken.IsCancellationRequested ? null :
                    TerrainProfile.Plan(new TerrainProfileInput(profile.Value.Samples, groundAltitudeFeet, groundSpeedKnots, profile.Value.BandFeet),
                        new TerrainProfileSettings(FileHeightAboveGroundFeet, FileBandTrust, climbRateFeetPerMinute));
                if (plan is null || !double.IsFinite(plan.RequiredAltitudeFeet) ||
                    plan.RequiredAltitudeFeet < int.MinValue || plan.RequiredAltitudeFeet > int.MaxValue)
                {
                    HoldFileTargetAltitude();
                    return null;
                }

                lastLookAheadMeters = lookAheadMeters;
                lastPlanDescription = plan.GoverningDistanceMeters is double distance
                    ? $"Steigung:{plan.GradientFeetPerMeter * 1000.0:F0} ft/km bestimmt von:{distance:F0} m Datei:{plan.GoverningFileHeightFeet:F0} ft"
                    : $"Steigung:{plan.GradientFeetPerMeter * 1000.0:F0} ft/km bestimmt vom Boden:{groundAltitudeFeet:F0} ft";
                return UpdateFileTarget(plan, currentAltitudeFeet);
            }
        }
        finally
        {
            lock (stateGate) readInProgress = false;
        }
    }

    /// <summary>
    /// Anheben auf den Bedarf mit der Zeitkonstante <see cref="FileRiseSmoothingSeconds"/> (bei mehr als <see cref="FileRiseDirectFeet"/> Abstand sofort),
    /// Absenken höchstens mit <see cref="FileDescentFeetPerMinute"/> und nie unter den Bedarf.
    /// </summary>
    private double UpdateFileTarget(TerrainProfilePlan plan, double? currentAltitudeFeet)
    {
        long timestamp = timeProvider.GetTimestamp();
        double required = plan.RequiredAltitudeFeet;
        requestedTargetAltitudeFeet = required;
        double seconds = fileTargetTimestamp is long last
            ? Math.Min(timeProvider.GetElapsedTime(last, timestamp).TotalSeconds, MaximumFileStepSeconds)
            : DefaultFileUpdateSeconds;
        if (fileTargetFeet is not double previous)
        {
            // Beim Einschalten über dem Bedarf von der aktuellen Höhe aus absenken, nicht abrupt.
            fileTargetFeet = Math.Max(required, currentAltitudeFeet ?? required);
        }
        else if (required >= previous)
        {
            double blend = required - previous > FileRiseDirectFeet ? 1.0 : 1.0 - Math.Exp(-seconds / FileRiseSmoothingSeconds);
            fileTargetFeet = previous + (required - previous) * blend;
        }
        else
        {
            fileTargetFeet = Math.Max(required, previous - FileDescentFeetPerMinute / 60.0 * seconds);
        }
        fileTargetTimestamp = timestamp;

        return fileTargetFeet.Value;
    }

    private (IReadOnlyList<TerrainSample> Samples, double BandFeet)? QueryTerrainProfile(string path, double latitude, double longitude, double track,
        long requestVersion, double lookAheadMeters)
    {
        try
        {
            if (reader is null || readerVersion != requestVersion ||
                !string.Equals(readerPath, path, StringComparison.OrdinalIgnoreCase))
            {
                CloseReader();
                // Open prüft Datum, CRS und die tatsächliche Zell-/Höhenschrittweite der Metadaten.
                reader = TransformedTerrainReader.Open(path);
                readerPath = path;
                readerVersion = requestVersion;
            }
            double bearing = (track % 360.0 + 360.0) % 360.0;
            // Abtastung entlang des Tracks von der eigenen Position bis zum Ende der Vorausschau, im halben Zellraster der Datei,
            // damit auch schräg durchflogene Zellen nicht übersprungen werden.
            double stepMeters = Math.Max(Math.Max(reader.Metadata.CellSizeMeters / 2.0, MinimumSampleStepMeters),
                lookAheadMeters / MaximumSampleCount);
            TransformedTerrainReader terrain = reader;
            // Höchste Dateihöhe (Mitte, links, rechts) in Metern an der Strecke ahead; null ohne gültige Daten.
            double? MaximumMetersAt(double ahead)
            {
                (double Latitude, double Longitude) center = WaypointManager.Destination(latitude, longitude, bearing, ahead / 1000.0);
                (double Latitude, double Longitude) left = WaypointManager.Destination(center.Latitude, center.Longitude, bearing - 90.0, LateralOffsetKilometers);
                (double Latitude, double Longitude) right = WaypointManager.Destination(center.Latitude, center.Longitude, bearing + 90.0, LateralOffsetKilometers);
                double? maximum = null;
                foreach ((double lat, double lon) in new[] { center, left, right })
                {
                    TransformedTerrainResult result = terrain.QueryPoint(lat, lon);
                    if (result.Status is not (TransformedCellStatus.Observed or TransformedCellStatus.Water or
                        TransformedCellStatus.Estimated or TransformedCellStatus.Partial) ||
                        result.HeightMeters is not double meters || !double.IsFinite(meters))
                        continue;
                    maximum = maximum is double height ? Math.Max(height, meters) : meters;
                }

                return maximum;
            }
            List<TerrainSample> samples = [];
            double? previousMeters = null;
            double previousAhead = 0.0;
            for (double distance = 0.0; ; distance += stepMeters)
            {
                double ahead = Math.Min(distance, lookAheadMeters);
                double? maximum = MaximumMetersAt(ahead);
                if (maximum is double maximumMeters)
                {
                    double sampleAhead = ahead;
                    if (previousMeters is double lowerMeters && maximumMeters > lowerMeters)
                    {
                        // Stufe nach oben zwischen zwei Abtastpunkten: Kante genau bestimmen, damit die Rampe der Planung stetig
                        // mit der Flugstrecke wächst und nicht in Stufen des Abtastrasters springt.
                        double low = previousAhead, high = ahead;
                        for (int step = 0; step < EdgeRefinementSteps; step++)
                        {
                            double middle = 0.5 * (low + high);
                            if (MaximumMetersAt(middle) is double middleMeters && middleMeters >= maximumMeters)
                                high = middle;
                            else
                                low = middle;
                        }
                        sampleAhead = high;
                    }
                    samples.Add(new TerrainSample(sampleAhead, maximumMeters * FeetPerMeter));
                    previousMeters = maximumMeters;
                    previousAhead = ahead;
                }
                if (ahead >= lookAheadMeters)
                    break;
            }
            if (samples.Count > 0)
                return (samples, reader.Metadata.HeightStepMeters * FeetPerMeter);
        }
        catch (InvalidDataException) { }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        catch (SecurityException) { }
        catch (ArgumentException) { }
        catch (NotSupportedException) { }
        // Bei vorhandener, aber unbrauchbarer Datei ist stilles Halten ausdrücklich vorgesehen.
        return null;
    }

    private void CloseReader()
    {
        try { reader?.Dispose(); }
        catch (IOException) { }
        finally
        {
            reader = null;
            readerPath = null;
        }
    }

    private async Task ReleaseReaderAfterAsync(Task previous)
    {
        try { await previous.ConfigureAwait(false); }
        finally { await Task.Run(CloseReader).ConfigureAwait(false); }
    }

    /// <summary>Invalidiert ausstehende Ergebnisse sofort und gibt den Reader nach dem letzten Lesevorgang außerhalb des UI-Threads frei.</summary>
    public ValueTask DisposeAsync()
    {
        lock (stateGate)
        {
            if (!disposed)
            {
                disposed = true;
                Enabled = false;
                version++;
                ResetTarget();
                ioTask = ReleaseReaderAfterAsync(ioTask);
            }

            return new ValueTask(ioTask);
        }
    }

    private static bool ValidPosition(double latitude, double longitude) =>
        double.IsFinite(latitude) && latitude >= -90.0 && latitude <= 90.0 &&
        double.IsFinite(longitude) && longitude >= -180.0 && longitude <= 180.0;

    /// <summary>Liefert den geführten ALT-Sollwert. Ohne Flugzeughöhe bleibt die bisherige geländebasierte API kompatibel.</summary>
    public bool TryGetTargetAltitude(double latitude, double longitude, double groundAltitudeFeet,
        out double targetAltitudeFeet, double? currentAltitudeFeet = null)
    {
        targetAltitudeFeet = 0.0;
        if (!Enabled || !double.IsFinite(latitude) || latitude < -90.0 || latitude > 90.0 ||
            !double.IsFinite(longitude) || longitude < -180.0 || longitude > 180.0 ||
            !double.IsFinite(groundAltitudeFeet) ||
            !double.IsFinite(groundAltitudeFeet + HeightAboveGroundFeet) ||
            (currentAltitudeFeet.HasValue && !double.IsFinite(currentAltitudeFeet.Value)))
            return false;

        lock (stateGate)
        {
            if (disposed || !Enabled)
                return false;
            targetAltitudeFeet = UpdateTarget(groundAltitudeFeet, HeightAboveGroundFeet, currentAltitudeFeet);
        }

        return true;
    }

    private double UpdateTarget(double groundAltitudeFeet, double clearanceFeet, double? currentAltitudeFeet)
    {
        long timestamp = timeProvider.GetTimestamp();
        double waitRemainingSeconds = DescentDelaySeconds;
        double descentRemainingSeconds = DescentDurationSeconds;
        double descentProgressPercent = 0.0;
        requestedTargetAltitudeFeet = groundAltitudeFeet + clearanceFeet;
        bool shouldDescend = false;
        if (currentAltitudeFeet is double aircraftAltitudeFeet)
        {
            if (aircraftAltitudeFeet <= requestedTargetAltitudeFeet.Value)
            {
                // Keine Absenkung nötig: höhere Zielhöhen unmittelbar freigeben.
                targetGroundAltitudeFeet = groundAltitudeFeet;
                descentRequestedTimestamp = null;
                lastDescentElapsedSeconds = 0.0;
            }
            else
            {
                shouldDescend = true;
                if (descentRequestedTimestamp is null)
                {
                    // Während der Wartezeit die Höhe beim Start der Anforderung halten.
                    targetGroundAltitudeFeet = aircraftAltitudeFeet - clearanceFeet;
                }
            }
        }
        else if (targetGroundAltitudeFeet is not double previousTarget)
        {
            targetGroundAltitudeFeet = groundAltitudeFeet;
        }
        else if (groundAltitudeFeet > previousTarget)
        {
            // Kompatibilität für bestehende Aufrufer ohne Flugzeughöhe.
            targetGroundAltitudeFeet = groundAltitudeFeet;
            descentRequestedTimestamp = null;
        }
        else
        {
            shouldDescend = groundAltitudeFeet < previousTarget || descentRequestedTimestamp is not null;
        }

        if (shouldDescend)
        {
            if (descentRequestedTimestamp is null)
            {
                descentRequestedTimestamp = timestamp;
                lastDescentElapsedSeconds = 0.0;
            }

            double elapsedSeconds = timeProvider.GetElapsedTime(descentRequestedTimestamp.Value, timestamp).TotalSeconds;
            double previousElapsedSeconds = Math.Max(DescentDelaySeconds, lastDescentElapsedSeconds);
            double remainingSeconds = DescentDelaySeconds + DescentDurationSeconds - previousElapsedSeconds;
            double progress = remainingSeconds <= 0.0
                ? 1.0
                : Math.Clamp((elapsedSeconds - previousElapsedSeconds) / remainingSeconds, 0.0, 1.0);
            double currentTarget = targetGroundAltitudeFeet!.Value;
            // Nur den seit dem letzten Messwert verstrichenen Anteil absenken.
            // Bei konstantem Gelände wird das Ziel nach 30 + 60 Sekunden linear erreicht.
            targetGroundAltitudeFeet = Math.Max(groundAltitudeFeet,
                (1.0 - progress) * currentTarget + progress * groundAltitudeFeet);
            lastDescentElapsedSeconds = elapsedSeconds;
            double descentSeconds = Math.Clamp(elapsedSeconds - DescentDelaySeconds, 0.0, DescentDurationSeconds);
            waitRemainingSeconds = Math.Clamp(DescentDelaySeconds - elapsedSeconds, 0.0, DescentDelaySeconds);
            descentRemainingSeconds = DescentDurationSeconds - descentSeconds;
            descentProgressPercent = descentSeconds / DescentDurationSeconds * 100.0;
            // Nach Ablauf bei weiterhin höherem Istwert keinen neuen Wartezyklus starten.
            if (progress >= 1.0 && currentAltitudeFeet is null)
                descentRequestedTimestamp = null;
        }

        System.Diagnostics.Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [TerrainFollow Time ] Warten: {waitRemainingSeconds:F0}s Absenk: {descentRemainingSeconds:F0}s Fortschritt: {descentProgressPercent.ToString("F1", CultureInfo.GetCultureInfo("de-DE"))}%");
        return targetGroundAltitudeFeet!.Value + clearanceFeet;
    }
}

public partial class AutoflyMain
{
    private readonly TerrainFollow terrainFollow = new();
    private Task terrainFollowUpdateTask = Task.CompletedTask;
    private TerrainSnapshot? pendingTerrainSnapshot;
    private int terrainTelemetrySession;
    private bool terrainLatitudeReceived;
    private bool terrainLongitudeReceived;
    private bool terrainTrackReceived;
    private sealed record TerrainSnapshot(double Latitude, double Longitude, double Track, double AircraftAltitudeFeet, string Path,
        long Version, int Session, double? GroundSpeedKnots, double? GroundAltitudeFeet, double ClimbRateFeetPerMinute);

    // Steigflug der Auto-Höhe: Liegt die Soll-Höhe deutlich über der Ist-Höhe, fliegt der Autopilot mit Vy (beste Steigrate, Typwert
    // bestClimbSpeedKnots in aircraft-speeds.json, sonst DESIGN SPEED CLIMB des Simulators) statt mit der eingestellten IAS.
    private const double TerrainClimbEnterFeet = 100.0;                // Soll über Ist: ab hier gilt Vy (die Rampe der Planung liegt nur wenig vor dem Flugzeug).
    private const double TerrainClimbExitFeet = 40.0;                  // Soll über Ist: darunter gilt wieder die eingestellte IAS.
    private const long TerrainClimbMinimumMilliseconds = 15000;        // Mindestdauer je Zustand gegen Hin- und Herschalten.
    private bool terrainClimbSpeedActive;                              // Vy gilt gerade statt der eingestellten IAS.
    private int terrainClimbSpeedApplied;                              // Die als Vy an den Autopiloten übergebene IAS.
    private int terrainClimbSpeedSaved;                                // Die eingestellte IAS, die nach dem Steigflug wieder gilt.
    private long terrainClimbSpeedChangedTick = long.MinValue / 2;     // Zeitpunkt des letzten Wechsels (Environment.TickCount64).

    private async void TerrainFollow_ShownAsync(object? sender, EventArgs e)
    {
        TsbAutoElevation.Image = null;
        if (!TerrainFollow.GeoPointsEnabled)
            return;

        using CancellationTokenSource cancellation = new();
        void cancelSearch(object? sender, FormClosedEventArgs e) => cancellation.Cancel();
        FormClosed += cancelSearch;
        try
        {
            await terrainFollow.FindGeoPointsFileAsync(cancellation.Token);
            if (IsDisposed || Disposing || cancellation.IsCancellationRequested)
                return;

            TsbAutoElevation.Image = terrainFollow.GeoPointsFilePath is null
                ? null
                : (Image?)Resources_DE.ResourceManager.GetObject("Waypoint.gtt_file");
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
        {
            System.Diagnostics.Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [TerrainFollow] GTT-Dateisuche abgebrochen.");
        }
        finally
        {
            FormClosed -= cancelSearch;
        }
    }

    private void TsbAutoElevation_Click(object? sender, EventArgs e)
    {
        if (IsAutostartActive)
            return;
        if (terrainFollow.Enabled)
        {
            terrainFollow.SetEnabled(false);
            TsbAutoElevation.BackColor = System.Drawing.Color.LightGray;
            System.Diagnostics.Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [TerrainFollow] Auto-Höhe AUS");
            ApplyOperationLock();
            ApplyWaypointNavigation();
            return;
        }
        if (simconnect == null || autopilot == null || relocationControlsSuspended ||
            (!terrainFollow.UsesGeoPointsFile && !TryGetTerrainTelemetry(out _, out _, out _)))
            return;

        SetWaypointFollowing(false);
        if (!_isHDGActive && TryGetWaypointTelemetry(
            Flight_Data.PLANE_HEADING_DEGREES_MAGNETIC.Value, out double heading))
        {
            _targetHeading = RoundTargetHeading(heading);
            autopilot.LocalTargetHdgDeg = _targetHeading;
            tstbHeading.Text = _targetHeading.ToString(CultureInfo.InvariantCulture);
        }
        if (!_isLocalAutopilotActive)
            TsbAP_Click(TsbAutoElevation, e);
        if (!_isHDGActive)
            TsbHDG_Click(TsbAutoElevation, e);
        if (!_isALTActive)
            TsbALT_Click(TsbAutoElevation, e);
        // Ohne Schubregelung wächst die Geschwindigkeit bei Absenkungen mit vollem Gas über den Normalbereich.
        if (!_isAutoThrottleActive)
            TsbAutoThrottle_Click(TsbAutoElevation, e);

        terrainFollow.SetEnabled(true);
        TsbAutoElevation.BackColor = System.Drawing.Color.LightGreen;
        ApplyOperationLock();
        System.Diagnostics.Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [TerrainFollow] Auto-Höhe EIN");
        ApplyTerrainFollow();
    }

    private static bool TryGetTerrainTelemetry(out double latitude, out double longitude, out double groundAltitude)
    {
        bool latitudeValid = TryGetWaypointTelemetry(Flight_Data.PLANE_LATITUDE.Value, out latitude);
        bool longitudeValid = TryGetWaypointTelemetry(Flight_Data.PLANE_LONGITUDE.Value, out longitude);
        bool groundValid = TryGetWaypointTelemetry(Flight_Data.GROUND_ALTITUDE.Value, out groundAltitude);

        return latitudeValid && longitudeValid && groundValid &&
            latitude >= -90.0 && latitude <= 90.0 && longitude >= -180.0 && longitude <= 180.0;
    }

    private void ApplyTerrainFollow()
    {
        if (terrainFollow.UsesGeoPointsFile || IsAutostartActive || !terrainFollow.Enabled || autopilot == null || relocationControlsSuspended ||
            !TryGetTerrainTelemetry(out double latitude, out double longitude, out double groundAltitude) ||
            !TryGetWaypointTelemetry(Flight_Data.PLANE_ALTITUDE.Value, out double aircraftAltitudeFeet) ||
            !terrainFollow.TryGetTargetAltitude(latitude, longitude, groundAltitude, out double targetAltitude,
                currentAltitudeFeet: aircraftAltitudeFeet))
            return;

        _targetAltitude = RoundTargetAltitude(targetAltitude);
        autopilot.localTargetAltDeg = _targetAltitude;
        tstbAltitude.Text = _targetAltitude.ToString(CultureInfo.InvariantCulture);
        System.Diagnostics.Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [TerrainFollow Inter] " +
            $"ALT Ist:{aircraftAltitudeFeet:F0} ALT Soll:{(groundAltitude + TerrainFollow.HeightAboveGroundFeet):F0} " +
            $"diff:{(groundAltitude + TerrainFollow.HeightAboveGroundFeet - aircraftAltitudeFeet):F0} ft");
    }

    private void ResetTerrainTelemetry()
    {
        terrainTelemetrySession++;
        terrainLatitudeReceived = false;
        terrainLongitudeReceived = false;
        terrainTrackReceived = false;
        pendingTerrainSnapshot = null;
        terrainFollow.SetEnabled(terrainFollow.Enabled);
    }

    private void ObserveTerrainTelemetry(DataItem item)
    {
        if (ReferenceEquals(item, Flight_Data.PLANE_LATITUDE))
            terrainLatitudeReceived = true;
        else if (ReferenceEquals(item, Flight_Data.PLANE_LONGITUDE))
            terrainLongitudeReceived = true;
        else if (ReferenceEquals(item, Flight_Data.GPS_GROUND_TRUE_TRACK))
            terrainTrackReceived = true;
    }

    private Task QueueFileTerrainFollowUpdate()
    {
        if (!terrainFollow.UsesGeoPointsFile)
            return Task.CompletedTask;

        if (!terrainFollow.Enabled || IsAutostartActive ||
            simconnect == null || autopilot == null || relocationControlsSuspended || IsDisposed || Disposing ||
            !terrainLatitudeReceived || !terrainLongitudeReceived || !terrainTrackReceived ||
            terrainFollow.GeoPointsFilePath is not string path ||
            !TryGetWaypointTelemetry(Flight_Data.PLANE_LATITUDE.Value, out double latitude) ||
            !TryGetWaypointTelemetry(Flight_Data.PLANE_LONGITUDE.Value, out double longitude) ||
            !TryGetWaypointTelemetry(Flight_Data.GPS_GROUND_TRUE_TRACK.Value, out double track) ||
            !TryGetWaypointTelemetry(Flight_Data.PLANE_ALTITUDE.Value, out double aircraftAltitudeFeet) ||
            latitude < -90.0 || latitude > 90.0 || longitude < -180.0 || longitude > 180.0)
        {
            pendingTerrainSnapshot = null;
            terrainFollow.HoldFileTargetAltitude(invalidatePending: true);
            return Task.CompletedTask;
        }

        pendingTerrainSnapshot = new(latitude, longitude, track, aircraftAltitudeFeet, path, terrainFollow.Version, terrainTelemetrySession,
            TryGetWaypointTelemetry(Flight_Data.GROUND_VELOCITY.Value, out double groundSpeed) ? groundSpeed : null,
            TryGetWaypointTelemetry(Flight_Data.GROUND_ALTITUDE.Value, out double groundAltitude) ? groundAltitude : null,
            TerrainClimbRateFeetPerMinute());
        if (!terrainFollowUpdateTask.IsCompleted)
            return Task.CompletedTask;

        terrainFollowUpdateTask = ProcessFileTerrainFollowAsync();

        return terrainFollowUpdateTask;
    }

    private async Task ProcessFileTerrainFollowAsync()
    {
        while (pendingTerrainSnapshot is TerrainSnapshot snapshot)
        {
            pendingTerrainSnapshot = null;
            if (snapshot.Session != terrainTelemetrySession || snapshot.Version != terrainFollow.Version ||
                !terrainFollow.Enabled || IsAutostartActive || relocationControlsSuspended || IsDisposed || Disposing)
                continue;

            double? target = await terrainFollow.GetFileTargetAltitudeAsync(snapshot.Path,
                snapshot.Latitude, snapshot.Longitude, snapshot.Track,
                currentAltitudeFeet: snapshot.AircraftAltitudeFeet, groundSpeedKnots: snapshot.GroundSpeedKnots,
                groundAltitudeFeet: snapshot.GroundAltitudeFeet, climbRateFeetPerMinute: snapshot.ClimbRateFeetPerMinute);
            if (target is not double targetAltitude || snapshot.Session != terrainTelemetrySession ||
                snapshot.Version != terrainFollow.Version || !terrainFollow.Enabled || IsAutostartActive ||
                relocationControlsSuspended || simconnect == null || autopilot == null || IsDisposed || Disposing ||
                terrainFollow.RequestedTargetAltitudeFeet is not double requestedAltitudeFeet)
                continue;

            _targetAltitude = RoundTargetAltitude(targetAltitude);
            autopilot.localTargetAltDeg = _targetAltitude;
            tstbAltitude.Text = _targetAltitude.ToString(CultureInfo.InvariantCulture);
            System.Diagnostics.Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [TerrainFollow File ] " +
                $"ALT Ist:{snapshot.AircraftAltitudeFeet:F0} ALT Soll:{targetAltitude:F0} Bedarf:{requestedAltitudeFeet:F0} " +
                $"diff:{targetAltitude - snapshot.AircraftAltitudeFeet:F0} ft Vorausschau:{terrainFollow.LastLookAheadMeters:F0} m {terrainFollow.LastPlanDescription}");
        }
    }

    /// <summary>Steigrate (ft/min) des Typs für die Rampe der Auto-Höhe: Typwert bestClimbRateFpm, sonst die Hälfte der maximalen Steigrate des Autopiloten.</summary>
    private static double TerrainClimbRateFeetPerMinute()
    {
        AutopilotTypeValues? typed = AircraftProfile.Active.Speeds?.Autopilot;
        if (typed?.BestClimbRateFpm is double rate && double.IsFinite(rate) && rate > 0.0)
            return rate;
        if (typed?.MaxClimbVerticalSpeedFpm is double maximum && double.IsFinite(maximum) && maximum > 0.0)
            return 0.5 * maximum;

        return TerrainFollow.DefaultClimbRateFeetPerMinute;
    }

    /// <summary>Vy der Auto-Höhe: Typwert bestClimbSpeedKnots, sonst DESIGN SPEED CLIMB des Simulators; 0 = nicht bekannt.</summary>
    private static double TerrainClimbSpeedKnots(out string source)
    {
        if (AircraftProfile.Active.Speeds?.Autopilot?.BestClimbSpeedKnots is double typed && double.IsFinite(typed) && typed > 0.0)
        {
            source = "aircraft-speeds.json";
            return typed;
        }
        if (TryGetWaypointTelemetry(Flight_Model.DESIGN_SPEED_CLIMB.Value, out double simulator) && simulator > 0.0)
        {
            source = "DESIGN SPEED CLIMB";
            return simulator;
        }
        source = string.Empty;

        return 0.0;
    }

    /// <summary>
    /// Setzt im Steigflug der Auto-Höhe die Ziel-IAS des Autopiloten auf Vy und stellt danach die eingestellte IAS wieder her.
    /// Greift nur bei eingeschalteter Auto-Höhe, lokalem AP und A/THR; ändert die Eingabe der IAS nicht dauerhaft.
    /// </summary>
    private void UpdateTerrainClimbSpeed()
    {
        if (autopilot == null)
            return;
        if (!terrainFollow.Enabled || !_isLocalAutopilotActive || !_isAutoThrottleActive)
        {
            EndTerrainClimbSpeed();
            return;
        }

        if (terrainClimbSpeedActive && autopilot.LocalTargetSpeedKnots != terrainClimbSpeedApplied)
        {
            // Eine neue IAS-Eingabe während des Steigflugs gilt nach dem Steigflug; im Steigflug bleibt Vy.
            terrainClimbSpeedSaved = autopilot.LocalTargetSpeedKnots;
            autopilot.LocalTargetSpeedKnots = terrainClimbSpeedApplied;
        }

        double vy = TerrainClimbSpeedKnots(out string source);
        if (vy <= 0.0 || !TryGetWaypointTelemetry(Flight_Data.INDICATED_ALTITUDE.Value, out double altitudeFeet))
            return;
        double errorFeet = _targetAltitude - altitudeFeet;
        int selectedSpeed = terrainClimbSpeedActive ? terrainClimbSpeedSaved : autopilot.LocalTargetSpeedKnots;
        bool wanted = (terrainClimbSpeedActive ? errorFeet > TerrainClimbExitFeet : errorFeet > TerrainClimbEnterFeet) &&
            selectedSpeed > RoundTargetSpeed(vy);
        if (wanted == terrainClimbSpeedActive ||
            Environment.TickCount64 - terrainClimbSpeedChangedTick < TerrainClimbMinimumMilliseconds)
            return;

        if (wanted)
        {
            terrainClimbSpeedSaved = selectedSpeed;
            terrainClimbSpeedApplied = RoundTargetSpeed(vy);
            autopilot.LocalTargetSpeedKnots = terrainClimbSpeedApplied;
            terrainClimbSpeedActive = true;
            terrainClimbSpeedChangedTick = Environment.TickCount64;
            System.Diagnostics.Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [TerrainFollow] Steigflug: IAS {terrainClimbSpeedSaved} -> " +
                $"{terrainClimbSpeedApplied} kt (Vy, {source}), ALT Ist:{altitudeFeet:F0} Soll:{_targetAltitude}");
        }
        else
            EndTerrainClimbSpeed();
    }

    private void EndTerrainClimbSpeed()
    {
        if (!terrainClimbSpeedActive)
            return;
        terrainClimbSpeedActive = false;
        terrainClimbSpeedChangedTick = Environment.TickCount64;
        // Nur zurücksetzen, wenn niemand sonst (z. B. AutoLand) die IAS inzwischen verändert hat.
        if (autopilot != null && autopilot.LocalTargetSpeedKnots == terrainClimbSpeedApplied)
            autopilot.LocalTargetSpeedKnots = terrainClimbSpeedSaved;
        System.Diagnostics.Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [TerrainFollow] Steigflug beendet: IAS wieder {terrainClimbSpeedSaved} kt");
    }
}
