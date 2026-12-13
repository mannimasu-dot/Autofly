using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text.Json;
using Microsoft.FlightSimulator.SimConnect;

namespace AutoFly;

public partial class AutoflyMain
{
    private enum AutoLandDefinitionId : uint
    {
        Airport = 14000, FlightSample = 14006, AileronPosition = 14007, RudderPosition = 14009,
        ElevatorPosition = 14010, Throttle1 = 14011, Throttle2, Throttle3, Throttle4
    }
    private enum AutoLandEventId : uint { LeftBrake = 14020, RightBrake, FlapsStageOne, FlapsRetract, GearDown, FlapsStageTwo, FlapsFull, SpeedbrakeSet, FlapsStageThree, GearUp }
    private enum AutoLandRequestId : uint { First = 0xC0000000 }

    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    private struct AutoLandFlightData
    {
        public double Latitude, Longitude, HeadingTrue, HeadingMagnetic, GroundTrack, IndicatedAirspeed,
            IndicatedAltitude, AltitudeAboveGroundFeet, AltitudeMsl, BankDegrees, GroundSpeed, OnGround, RudderPosition,
            VerticalSpeedFeetPerSecond, ElevatorPosition, EngineCount, Throttle1, Throttle2, Throttle3, Throttle4,
            PitchDegrees, SimulationSeconds, TrueAirspeedKnots, WeightPounds, GearHeightFeet,
            FlapsHandleIndex, SpeedbrakeHandle, SpoilersLeft, SpoilersRight, GearCenter, GearLeft, GearRight,
            GearHandle, IsGearRetractable, LeadingFlapsLeft, LeadingFlapsRight, TrailingFlapsLeft, TrailingFlapsRight;
    }

    private sealed class AutoLandFacility(string icao, string region)
    {
        internal string Icao { get; } = icao;
        internal string Region { get; } = region;
        internal AirportFields? Airport;
        internal uint AirportUniqueId;
        internal bool Invalid;
        internal bool Complete;
        internal uint Request;
        internal double DistanceNauticalMiles;
        internal Dictionary<uint, AirportRunwayItem> Runways { get; } = [];
    }

    private sealed record AutoLandChoice(AutoLandFacility Facility, AutoLandAirport Airport);

    private readonly Dictionary<ToolStripItem, bool> autoLandPreviousEnabled = [];

    // Schrittweise Umsetzung (Nutzerwunsch 2026-12-12): true = nur Flughafenwahl, Planung und Markierung des Anflugs (Eindrehen auf PA, P1-P5)
    // in der Karte. Es gibt keine Flugführung: A/THR, AP, Lichter und Sollwerte bleiben unverändert, das Flugzeug fliegt mit dem eigenen Autopiloten weiter.
    // Ein erneuter Klick auf die Schaltfläche beendet die Anzeige und erlaubt eine neue Auswahl. false = vollständige Auto-Landung wie bisher.
    // Nutzerauftrag 2026-12-12 (17:02): Stufen 1-3 der Testvorschrift E) freigegeben (Eindrehen bis PA, Landeanflug PA-P4, Aufsetzen und Ausrollen bis Stillstand).
    private static readonly bool AutoLandMarkOnly = false;
    private readonly Dictionary<uint, AutoLandFacility> autoLandFacilities = [];
    private readonly Dictionary<string, AutoLandFacility> autoLandAirportList = [];
    private readonly HashSet<uint> autoLandListPackets = [];
    private readonly Dictionary<uint, uint> autoLandSentPackets = [];
    private AutoLandState autoLandState = new();
    private AutoLandEntryPlan? autoLandEntry;
    private AutoLandAlignmentState autoLandAlignment = new();
    private AutoLandDirectState autoLandDirect = new();
    private bool autoLandDirectActive;
    private DateTime autoLandDirectDiagUtc;
    private bool autoLandPastP4;
    private bool autoLandP4GearChecked;
    private bool autoLandGearGoAround;
    // Durchstart mit nicht ausgefahrenem Fahrwerk: AutoLand schreibt Vollschub selbst, solange A/THR des Autopiloten aus bleibt.
    private bool autoLandGoAroundFullPower;
    private AutoLandLandingState autoLandLanding = new();
    private AutoLandGoAroundCapture? autoLandGoAroundCapture;
    private double autoLandGoAroundLastSeconds;
    private double? autoLandGoAroundClimbSince;
    private AutoLandGoAroundRetraction autoLandGoAroundGear;
    private AutoLandGoAroundFlapState autoLandGoAroundFlaps;
    private (double LeadingLeft, double LeadingRight, double TrailingLeft, double TrailingRight)? autoLandGoAroundFlapReference;
    private int autoLandGearResendsRemaining;
    private bool autoLandGearConfirmed;
    private bool autoLandGearMovementLogged;
    private DateTime autoLandGearLastSendUtc;    private AutoLandFlightData? autoLandLongitudinalFrame;
    private AutoLandLandingOutput? autoLandLongitudinalOutput;
    private AutoLandFlightData? autoLandLastAirborneFrame;
    private (double Along, double Time)? autoLandPreviousThresholdSample;
    private double? autoLandThresholdCrossingSeconds;
    private bool? autoLandPreviousGround;
    private bool autoLandLandingTelemetryMissing, autoLandOutsideStopReported;
    private double autoLandApproachSpeedKnots, autoLandClimbSpeedKnots;
    private double autoLandSpeedbrakeCommand;
    private double? autoLandSpeedbrakeUpdateSeconds, autoLandSpeedbrakeLogSeconds;
    private SimConnect? autoLandElevatorConnection;
    private AutoLandRolloutState autoLandRollout = new();
    private SimConnect? autoLandRudderConnection;
    private bool autoLandAxisOwned;
    private SimConnect? autoLandAxisConnection;
    private double autoLandBankDegrees = double.NaN;
    private uint autoLandFlightRequest = 0xAFFFFFFF;
    private AutoLandFlightSample? autoLandFlightSample;
    private double autoLandAltitudeMslFeet = double.NaN;
    private SimConnect? autoLandFlightConnection;
    private DateTime autoLandAlignmentStartedUtc;
    private bool autoLandTelemetryMissing;
    private CancellationTokenSource? autoLandCancellation;
    private SimConnect? autoLandConnection;
    private SimConnect? autoLandDefinitionConnection;
    private bool autoLandDefinitionRegistered;
    private uint autoLandSequence = (uint)AutoLandRequestId.First;
    private uint autoLandListRequest;
    private uint? autoLandListPacketCount;
    private TaskCompletionSource<bool>? autoLandListReady;
    private TaskCompletionSource<AutoLandPlan?>? autoLandSelection;
    private Form? autoLandDialog;
    private ListView? autoLandChoices;
    private bool? autoLandWaterLanding;
    private AutoLandFacilityLoadQueue<AutoLandFacility>? autoLandLoadQueue;
    private AutoLandPosition? autoLandSearchOrigin;
    private double autoLandSearchRadiusNauticalMiles;

    private static string AutoLandText(string key) => Resources_DE.GetString("AutoLand." + key);

    private ToolStripItem[] AutoLandLockedItems =>
    [
        tsbAP, tsbALT, tsbHDG, tsbAutoThrottle,
        TsbAutoElevation, tsbTakeOff, TsbFollow, tstbHeading, tstbAltitude, tstbSpeed, GetCurrHDG, GetCurrALT, GetCurrIAS
    ];

    private void InitializeAutoLandControls()
    {
        tsbAutoland.Click += TsbAutoland_ClickAsync;
        tsbAutoland.AccessibleName = AutoLandText("Land");
        tsbAutoland.AccessibleDescription = AutoLandText("Description");
        tsbAutoland.ToolTipText = AutoLandText("Description");
        SetAutoLandButton(false);
        Disposed += AutoLandDisposed;
    }

    private void SetAutoLandButton(bool active)
    {
        tsbAutoland.Checked = active;
        tsbAutoland.BackColor = active ? Color.LightGreen : Color.LightGray;
        tsbAutoland.Text = AutoLandText(active ? "Abort" : "Land");
        tsbAutoland.ToolTipText = AutoLandText("Description");
        tsbAutoland.Enabled = true;
        ApplyOperationLock();
    }

    private async void TsbAutoland_ClickAsync(object? sender, EventArgs e)
    {
        long session = autoLandState.Session;
        try
        {
            if (autoLandState.Phase != AutoLandPhase.Inactive)
            {
                await CancelAutoLandAsync();
                return;
            }

            if (!TryGetWaypointTelemetry(Flight_Data.SIM_ON_GROUND.Value, out double onGround) || onGround != 0)
                return;

            // Autostart stellt seine Sperren selbst wieder her, bevor AutoLand sie übernimmt.
            CancelAutostart(preserveModes: true);
            SetWaypointFollowing(false);
            terrainFollow.SetEnabled(false);
            TsbAutoElevation.Checked = false;
            TsbAutoElevation.BackColor = Color.LightGray;
            autoLandState = AutoLand.Update(autoLandState, new(AutoLandAction.Begin));
            if (!AutoLandMarkOnly)
            {
                autopilot?.AutoThrottleOnOff(false);
                _isAutoThrottleActive = false;
                tsbAutoThrottle.BackColor = Color.LightGray;
            }
            session = autoLandState.Session;
            autoLandCancellation = new();
            CancellationToken token = autoLandCancellation.Token;
            foreach (ToolStripItem item in AutoLandLockedItems)
            {
                autoLandPreviousEnabled[item] = item.Enabled;
                item.Enabled = false;
            }
            SetAutoLandButton(true);
            LogAutoLandStatus(AutoLandText("Loading"));
            if (simconnect is not { } connection)
            {
                LogAutoLandStatus(AutoLandText("Unavailable"));
                return;
            }
            if (!AutoLandMarkOnly)
            {
                autopilot?.DisablePlaneAutopilot();
                AircraftLights.TakeoffOrLanding(connection);
            }
            AttachAutoLandFacilities(connection);
            RegisterAutoLandDefinition(connection);
            StartAutoLandFlightTelemetry(connection);
            IReadOnlyList<AutoLandFacility> nearby = await AutoLandAirportSearch.FindAsync<AutoLandFacility>(
                (radius, cancellation) => RequestNearbyAutoLandAirportsAsync(connection, radius, cancellation), token);
            token.ThrowIfCancellationRequested();
            if (!AutoLandSessionActive(session))
                return;
            if (nearby.Count == 0)
            {
                DetachAutoLandFacilities();
                LogAutoLandStatus(AutoLandText("NoNearbyAirports"));
                return;
            }
            AutoLandPlan? plan = await ChooseAutoLandAirportAsync(connection, token);
            token.ThrowIfCancellationRequested();
            if (!AutoLandSessionActive(session))
                return;
            if (plan == null)
            {
                await CancelAutoLandAsync();
                return;
            }
            LogAutoLandPlan(plan);
            if (plan.SelectionNote is { } selectionNote)
                LogAutoLandStatus("Landerichtung: " + selectionNote);
            if (webView2.CoreWebView2 is not { } core)
            {
                LogAutoLandStatus(AutoLandText("MapUnavailable"));
                return;
            }
            if (!TryGetWaypointTelemetry(Flight_Data.PLANE_LATITUDE.Value, out double latitude) ||
                !TryGetWaypointTelemetry(Flight_Data.PLANE_LONGITUDE.Value, out double longitude) ||
                !TryGetWaypointTelemetry(Flight_Data.PLANE_HEADING_DEGREES_TRUE.Value, out double trueHeading))
            {
                Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [AutoLand] Anflugmarkierung: Position oder wahrer Kurs fehlt.");
                return;
            }
            if (!TryGetWaypointTelemetry(Flight_Model.DESIGN_SPEED_VC.Value, out double designCruise))
                throw new InvalidOperationException("Einflugradius: DESIGN SPEED VC fehlt.");
            double entryRadiusMeters = AutoLandPlanningEntryRadiusMeters(designCruise, plan.Points.Single(point => point.Label == "PA").AltitudeFeet);
            LogAutoLandStatus(FormattableString.Invariant($"Einflugradius: Planungs-Querneigung={AutoLandEntryBankDegrees():F0}°; Radius={entryRadiusMeters:F0}m"));
            AutoLandEntryPlan entry = AutoLandEntryPath.Create(new(new(latitude, longitude), trueHeading,
                plan.Points.Single(point => point.Label == "PA").Position, plan.CourseTrueDegrees, entryRadiusMeters,
                plan.MinimumEntryLengthMeters));
            string arrows = JsonSerializer.Serialize(entry.Arrows.Select(arrow => new
            {
                lat = arrow.Position.LatitudeDegrees,
                lon = arrow.Position.LongitudeDegrees,
                heading = arrow.HeadingTrueDegrees
            }));
            string points = JsonSerializer.Serialize(plan.Points.Select(point => new
            {
                label = AutoLandText("MapPoint." + point.Label),
                lat = point.Position.LatitudeDegrees,
                lon = point.Position.LongitudeDegrees
            }));
            string result = await core.ExecuteScriptAsync($"window.setAutoLandMarkers({session}, {points}, {arrows});");
            token.ThrowIfCancellationRequested();
            if (!AutoLandSessionActive(session))
                return;
            if (result != "true")
            {
                LogAutoLandStatus(AutoLandText("MapUnavailable"));
                return;
            }
            autoLandState = AutoLand.Update(autoLandState, new(AutoLandAction.Mark, session, plan));
            DetachAutoLandFacilities();
            LogAutoLandStatus(string.Format(CultureInfo.CurrentCulture, AutoLandText("Marked"),
                plan.Airport.Icao, plan.SelectedDirection));
            LogAutoLandEntry(entry, entryRadiusMeters, new(latitude, longitude), trueHeading, plan);
            if (AutoLandMarkOnly)
            {
                LogAutoLandStatus("Nur Planung und Markierung: keine Flugführung, das Flugzeug fliegt mit dem eigenen Autopiloten weiter. Zum Beenden oder für eine neue Auswahl die Schaltfläche erneut klicken.");
                return;
            }
            StartAutoLandAlignment(entry, session);
        }
        catch (OperationCanceledException) when (!AutoLandSessionActive(session))
        {
            // Ausschließlich expliziter Benutzerabbruch beziehungsweise Formularende.
        }
        catch (Exception ex) when (ex is COMException or InvalidOperationException or ArgumentException or TimeoutException)
        {
            if (AutoLandSessionActive(session))
                ReportAutoLandFailure(ex);
        }
    }

    private bool AutoLandSessionActive(long session) => !IsDisposed && !Disposing &&
        autoLandState.Phase != AutoLandPhase.Inactive && autoLandState.Session == session;

    private static readonly Lock AutoLandFileLogSync = new();

    // OutputDebugString geht beim Flugtest verloren (DBWIN-Puffer); die Meldungen stehen daher zusätzlich in einer Datei neben der EXE.
    private static void LogAutoLandStatus(string message)
    {
        string text = message.Replace("[AutoLand] ", string.Empty, StringComparison.Ordinal);
        Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [AutoLand] {text}");
        try
        {
            lock (AutoLandFileLogSync)
                File.AppendAllText(Path.Combine(AppContext.BaseDirectory, "autoland.log"),
                    $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} {text}{Environment.NewLine}");
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }

    // Prüft die Landegeschwindigkeiten gegen die V-Speeds-Tabelle; nur Hinweise, die Regelung bleibt unverändert.
    private void LogAutoLandSpeedTable()
    {
        AircraftProfile profile = AircraftProfile.Active;
        if (profile.Speeds is not { } speeds)
        {
            LogAutoLandStatus("V-Speeds: Flugzeugtyp nicht in der Tabelle, keine Geschwindigkeitsgrenzen.");
            return;
        }
        double gate = AutoLandDescentCurve.ApproachSpeedKnots(autoLandClimbSpeedKnots);
        string gearOut = speeds.GearExtendMaxKnots > 0 && gate > speeds.GearExtendLimitKnots
            ? "; Fahrwerk über VLO" : string.Empty;
        string flaps = string.Join(", ", Enumerable.Range(1, 3).Select(stage =>
            FormattableString.Invariant($"Stufe {stage}: VFE-10% {profile.LandingFlapLimitKnots(stage):F0} kt")));
        LogAutoLandStatus(FormattableString.Invariant(
            $"V-Speeds: Endanflug {autoLandClimbSpeedKnots:F0} kt, Klappenfreigabe {gate:F0} kt, {flaps}, Grenze Sollgeschwindigkeit {speeds.CruiseCeilingKnots:F0} kt, Klappengrenzen {(profile.EnforceFlapSpeedLimits ? "aktiv" : "nur Hinweis")}{gearOut}"));
        for (int stage = 1; stage <= 3; stage++)
        {
            double limit = profile.LandingFlapLimitKnots(stage);
            double targetSpeed = stage == 3 ? autoLandClimbSpeedKnots : gate;
            if (limit > 0 && targetSpeed > limit && !profile.EnforceFlapSpeedLimits)
                LogAutoLandStatus(FormattableString.Invariant(
                    $"V-Speeds Hinweis: Klappenstufe {stage} bei Sollgeschwindigkeit {targetSpeed:F0} kt über VFE {limit:F0} kt."));
        }
    }

    private static bool TryGetAutoLandModelClimbSpeed(out double climb)
    {
        bool available = TryGetWaypointTelemetry(Flight_Model.DESIGN_SPEED_CLIMB.Value, out double reported);
        climb = AircraftProfile.Active.ResolveModelClimbSpeed(available ? reported : double.NaN);
        return double.IsFinite(climb) && climb > 0;
    }

    private bool TryReadAutoLandAlignment(out AutoLandAlignmentInput input)
    {
        input = null!;
        if (autoLandEntry is not { } entry)
            return false;
        DateTime now = DateTime.UtcNow;
        // Ein zusammenhängender Frame statt einer Mischung einzelner CHANGED-Zeitstempel.
        if (autoLandFlightSample is not { } telemetry || !telemetry.IsFreshAt(now) ||
            !TryGetWaypointTelemetry(Flight_Model.DESIGN_SPEED_VS1.Value, out double stall) || stall <= 0 ||
            !TryGetWaypointTelemetry(Flight_Model.DESIGN_SPEED_VC.Value, out double cruise) || cruise <= stall ||
            !TryGetAutoLandModelClimbSpeed(out double climb) ||
            climb > cruise || !double.IsFinite(autoLandAltitudeMslFeet) || autoLandState.Plan is not { } plan)
            return false;
        double speed = telemetry.IndicatedAirspeedKnots;
        double latitude = telemetry.LatitudeDegrees, longitude = telemetry.LongitudeDegrees;
        if (speed <= 0 || Math.Abs(latitude) > 90 || Math.Abs(longitude) > 180)
            return false;
        input = new(entry, new(latitude, longitude), telemetry.HeadingTrueDegrees,
            telemetry.GroundTrackTrueDegrees, speed, stall, cruise,
            autoLandAltitudeMslFeet - plan.Runway.AltitudeMeters / 0.3048, telemetry.SampleUtc, plan.ApproachHeightFeet);
        return true;
    }

    private void StartAutoLandAlignment(AutoLandEntryPlan entry, long session)
    {
        if (!AutoLandSessionActive(session) || autoLandState.Phase != AutoLandPhase.Marking)
            return;
        autoLandEntry = entry;
        autoLandAlignment = new();
        bool telemetryReady = TryReadAutoLandAlignment(out AutoLandAlignmentInput sample);
        AutoLandAlignmentStartOutput start = AutoLand.GetAlignmentStart(new(autoLandState, session,
            autopilot is { IsReady: true }, telemetryReady));
        if (!start.Start || autopilot == null)
        {
            if (start.Waiting && !autoLandTelemetryMissing)
                LogAutoLandStatus("Ausrichtung wartet auf bereiten Autopiloten und vollständige frische Flug-/Modelltelemetrie; Start wird automatisch nachgeholt.");
            autoLandTelemetryMissing = true;
            return;
        }
        autoLandAlignmentStartedUtc = DateTime.UtcNow;
        autoLandTelemetryMissing = false;
        if (simconnect is SimConnect inputEventConnection)
            InputEventOutput.Refresh(inputEventConnection);
        autoLandApproachSpeedKnots = AircraftProfile.Active.LimitSpeedTarget(
            AircraftProfile.Active.LandingAlignmentSpeedKnots > 0
                ? AircraftProfile.Active.LandingAlignmentSpeedKnots : sample.CruiseSpeedKnots);
        if (AircraftProfile.Active.LandingTypedFinalSpeedKnots > 0)
            autoLandClimbSpeedKnots = AircraftProfile.Active.LandingTypedFinalSpeedKnots;
        else if (AircraftProfile.Active.LandingFinalSpeedKnots > 0)
            autoLandClimbSpeedKnots = AircraftProfile.Active.LandingFinalSpeedKnots;
        else
            TryGetAutoLandModelClimbSpeed(out autoLandClimbSpeedKnots);
        LogAutoLandSpeedTable();
        _targetAltitude = (int)Math.Round(autoLandFlightSample!.IndicatedAltitudeFeet +
            sample.TargetAltitudeFeet - sample.AltitudeFeet);
        _targetHeading = RoundTargetHeading(autoLandFlightSample!.HeadingMagneticDegrees);
        _targetSpeed = RoundTargetSpeed(autoLandApproachSpeedKnots);
        autopilot.localTargetAltDeg = _targetAltitude;
        autopilot.LocalTargetHdgDeg = _targetHeading;
        autopilot.LocalTargetSpeedKnots = _targetSpeed;
        autopilot.DisablePlaneAutopilot();
        autopilot.AutoThrottleOnOff(true);
        if (!_isLocalAutopilotActive)
        {
            autopilot.AutopilotLocalOnOff(true);
        }
        if (!_isALTActive) autopilot.AltOnOff(true);
        if (!_isHDGActive) autopilot.HdgOnOff(true);
        _isAutoThrottleActive = true;
        _isLocalAutopilotActive = _isALTActive = _isHDGActive = true;
        foreach (ToolStripItem item in new ToolStripItem[] { tsbAP, tsbALT, tsbHDG, tsbAutoThrottle })
            item.BackColor = Color.LightGreen;
        tstbAltitude.Text = _targetAltitude.ToString(CultureInfo.InvariantCulture);
        tstbHeading.Text = _targetHeading.ToString(CultureInfo.InvariantCulture);
        tstbSpeed.Text = _targetSpeed.ToString(CultureInfo.InvariantCulture);
        autoLandState = AutoLand.Update(autoLandState, new(AutoLandAction.Align, session));
        LogAutoLandStatus(FormattableString.Invariant($"Ausrichten: IAS={sample.IndicatedAirspeedKnots:F2}kt; AutoThrottle AN; ALT-Soll={_targetAltitude}ft indicated, {sample.TargetAltitudeFeet:F0}ft über Bahn; Kurve={entry.Kind}; Länge={entry.LengthMeters:F1}m; davon Gerade vor PA={entry.FinalStraightMeters:F0}m"));
    }

    private void ApplyAutoLandAlignment()
    {
        if (autoLandDirectActive)
        {
            if (autoLandFlightSample is not { } current || !current.IsFreshAt(DateTime.UtcNow))
            {
                ResetAutoLandLandingTelemetry();
            }
            return;
        }
        // Die Dialogpause kann vorübergehend alte Messwerte hinterlassen.
        // Die markierte Sitzung behält ihren Pfad und startet erst mit frischen Daten.
        if (!AutoLandMarkOnly && autoLandState.Phase == AutoLandPhase.Marking && autoLandEntry is { } pendingEntry)
            StartAutoLandAlignment(pendingEntry, autoLandState.Session);
        if (autoLandState.Phase != AutoLandPhase.Aligning || autoLandAlignment.PaReached ||
            autopilot == null || autoLandEntry == null)
            return;
        if (!TryReadAutoLandAlignment(out AutoLandAlignmentInput sample))
        {
            if (!autoLandTelemetryMissing)
                LogAutoLandStatus("Ausrichtung: Telemetrie fehlt/veraltet; keine neuen Kurven-Sollwerte.");
            autoLandTelemetryMissing = true;
            return;
        }
        if (autoLandAlignment.SampleUtc is DateTime previous && sample.SampleUtc <= previous)
            return;
        if (autoLandTelemetryMissing)
        {
            LogAutoLandStatus("Ausrichtung: Telemetrie wieder gültig.");
            autoLandAlignment = autoLandAlignment with { PreviousPosition = null, SampleUtc = null };
            autoLandTelemetryMissing = false;
        }
        AutoLandAlignmentState previousAlignment = autoLandAlignment;
        SetAutoLandAltitudeTarget((int)Math.Round(autoLandFlightSample!.IndicatedAltitudeFeet +
            sample.TargetAltitudeFeet - sample.AltitudeFeet));
        AutoLandAlignmentOutput output = AutoLandAlignment.Update(autoLandAlignment, sample);
        autoLandAlignment = output.State;
        if (output.State.PaReached)
        {
            // Den letzten HDG-Sollwert erhalten; ab diesem Frame nur noch die direkte Achse führen.
            if (autoLandState.Plan is { } plan && autoLandFlightSample is { } telemetry &&
                plan.Points.FirstOrDefault(point => point.Label == "PA") is { } pa)
                WriteAutoLandPassageDebug(plan, pa, telemetry, FormattableString.Invariant($"Abstand={output.DistanceToPaMeters:F1}m"));
            StartAutoLandDirect(previousAlignment, sample.IndicatedAirspeedKnots);
            return;
        }
        ApplyAutoLandHeading(output.HeadingTrueDegrees, sample);
    }

    private void StartAutoLandDirect(AutoLandAlignmentState previousAlignment, double paEntrySpeedKnots)
    {
        if (autoLandDirectActive || autopilot == null)
            return;
        autoLandDirectActive = true;
        autoLandDirect = new(PreviousPosition: previousAlignment.PreviousPosition,
            SampleUtc: previousAlignment.SampleUtc);
        if (AircraftProfile.Active.LandingCaptureHeightCorrectionFeetPerSecond > 0)
            paEntrySpeedKnots = Math.Min(paEntrySpeedKnots, autoLandApproachSpeedKnots);
        autoLandLanding = new(PaEntrySpeedKnots: paEntrySpeedKnots);
        autoLandGearResendsRemaining = 0;
        autoLandGearConfirmed = false;
        autoLandGearMovementLogged = false;
        autoLandLongitudinalOutput = null;
        autoLandLandingTelemetryMissing = autoLandOutsideStopReported = false;
        autoLandPastP4 = false;
        autoLandP4GearChecked = false;
        // Alle bisherigen Neutral-/Freigabebefehle müssen vor dem ersten direkten Achsenbefehl liegen.
        DisableAutoLandAutopilot();
        // Der Reise-AutoThrottle verwendet fest VC und darf die direkten Schubwerte nicht überschreiben.
        _isAutoThrottleActive = true;
        tsbAutoThrottle.BackColor = Color.LightGreen;
    }

    private bool ApplyAutoLandDirect(AutoLandFlightSample sample)
    {
        if (!autoLandDirectActive || autoLandState.Plan is not { } plan ||
            autoLandFlightConnection is not { } connection || !ReferenceEquals(connection, simconnect))
            return false;
        int previousPoint = autoLandDirect.NextPointIndex;
        AutoLandDirectOutput output = AutoLandDirectController.Update(autoLandDirect,
            new(plan, new(sample.LatitudeDegrees, sample.LongitudeDegrees), sample.HeadingTrueDegrees,
                sample.GroundTrackTrueDegrees, autoLandBankDegrees, sample.IndicatedAirspeedKnots,
                sample.SampleUtc, DateTime.UtcNow, ContinueAfterP5: true,
                BlendP3LateralGuidance: AircraftProfile.Active.LandingBlendP3LateralGuidance,
                AileronScale: AircraftProfile.Active.LandingDirectAileronScale,
                MaximumTargetBankDegrees: AircraftProfile.Active.LandingDirectMaximumBankDegrees,
                BankPerHeadingError: AircraftProfile.Active.LandingDirectBankPerHeadingError));
        autoLandDirect = output.State;
        for (int index = previousPoint; index < output.State.NextPointIndex; index++)
            WriteAutoLandPassageDebug(plan, plan.Points[index], sample,
                plan.Points[index].Label == "P3" && AircraftProfile.Active.LandingBlendP3LateralGuidance && output.HasCommand
                    ? FormattableString.Invariant($"Bank-Soll={output.TargetBankDegrees:F2}deg; Bank-Ist={autoLandBankDegrees:F2}deg; Querbefehl={output.AileronPosition:F3}; Klappen-Ist={autoLandLongitudinalFrame?.FlapsHandleIndex:F0}") : "");
        if (!output.HasCommand)
        {
            return output.Completed;
        }
        if ((DateTime.UtcNow - autoLandDirectDiagUtc).TotalSeconds >= 3)
        {
            autoLandDirectDiagUtc = DateTime.UtcNow;
            Debug.WriteLine(FormattableString.Invariant($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [AutoLand] Quer: Punkt={output.State.NextPointIndex}; Kurs-Soll={output.TargetHeadingTrueDegrees:F1}; Kurs-Ist={sample.HeadingTrueDegrees:F1}; Bank-Soll={output.TargetBankDegrees:F2}; Bank-Ist={autoLandBankDegrees:F2}; Querbefehl={output.AileronPosition:F4}"));
        }
        double directDeclination = sample.HeadingTrueDegrees - sample.HeadingMagneticDegrees;
        ShowAutoLandTargets(null, RoundTargetHeading(((output.TargetHeadingTrueDegrees - directDeclination) % 360.0 + 360.0) % 360.0));
        autoLandAxisConnection = connection;
        autoLandAxisOwned = true;
        try
        {
            if (!ControlSurfaceOutput.TrySend(connection, ControlSurface.Aileron, output.AileronPosition))
                connection.SetDataOnSimObject(AutoLandDefinitionId.AileronPosition,
                    SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, output.AileronPosition);
        }
        catch (Exception ex) when (ex is COMException or InvalidOperationException)
        {
            ReleaseAutoLandAxis();
            throw;
        }
        return false;
    }

    private void ReleaseAutoLandAxis()
    {
        if (!autoLandAxisOwned)
            return;
        try
        {
            if (autoLandAxisConnection != null &&
                !ControlSurfaceOutput.TrySend(autoLandAxisConnection, ControlSurface.Aileron, 0.0))
                autoLandAxisConnection.SetDataOnSimObject(AutoLandDefinitionId.AileronPosition,
                    SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, 0.0);
        }
        catch (Exception ex) when (ex is COMException or InvalidOperationException)
        {
            Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [AutoLand] Querruderfreigabe fehlgeschlagen: {ex.Message}");
        }
        finally
        {
            autoLandAxisOwned = false;
            autoLandAxisConnection = null;
        }
    }

    private void DisableAutoLandAutopilot()
    {
        autoLandGoAroundFullPower = false;
        autopilot?.AutoThrottleOnOff(false);
        autopilot?.HdgOnOff(false);
        autopilot?.AltOnOff(false);
        autopilot?.AutopilotLocalOnOff(false);
        _isLocalAutopilotActive = _isALTActive = _isHDGActive = _isAutoThrottleActive = false;
        foreach (ToolStripItem item in new ToolStripItem[] { tsbAP, tsbALT, tsbHDG, tsbAutoThrottle })
            item.BackColor = Color.LightGray;
    }

    private void ApplyAutoLandHeading(double headingTrueDegrees, AutoLandAlignmentInput sample)
    {
        if (autopilot == null) return;
        double declination = sample.HeadingTrueDegrees - autoLandFlightSample!.HeadingMagneticDegrees;
        _targetHeading = RoundTargetHeading(headingTrueDegrees - declination);
        autopilot.LocalTargetHdgDeg = _targetHeading;
        double displayHeading = ((headingTrueDegrees - declination) % 360.0 + 360.0) % 360.0;
        displayHeading = Math.Round(displayHeading, 0, MidpointRounding.AwayFromZero) % 360.0;
        tstbHeading.Text = displayHeading.ToString("F0", CultureInfo.GetCultureInfo("de-DE"));
    }

    private void HoldAutoLandCurrentDirectionAndAltitude()
    {
        if (autopilot == null)
            return;
        if (TryGetWaypointTelemetry(Flight_Data.PLANE_HEADING_DEGREES_MAGNETIC.Value, out double heading))
        {
            _targetHeading = RoundTargetHeading(heading);
            autopilot.LocalTargetHdgDeg = _targetHeading;
            tstbHeading.Text = _targetHeading.ToString(CultureInfo.InvariantCulture);
        }
        if (!autoLandDirectActive && TryGetWaypointTelemetry(Flight_Data.INDICATED_ALTITUDE.Value, out double altitude) &&
            altitude >= int.MinValue && altitude <= int.MaxValue)
        {
            _targetAltitude = (int)Math.Round(altitude);
            autopilot.localTargetAltDeg = _targetAltitude;
            tstbAltitude.Text = _targetAltitude.ToString(CultureInfo.InvariantCulture);
        }
    }

    private uint NextAutoLandRequest()
    {
        if (autoLandSequence == uint.MaxValue)
            throw new InvalidOperationException(AutoLandText("Unavailable"));
        return ++autoLandSequence;
    }

    private void TrackAutoLandPacket(SimConnect connection, uint request)
        => autoLandSentPackets[connection.GetLastSentPacketID()] = request;

    private void AttachAutoLandFacilities(SimConnect connection)
    {
        autoLandConnection = connection;
        connection.OnRecvAirportList += ReceiveAutoLandAirportList;
        connection.OnRecvFacilityData += ReceiveAutoLandFacility;
        connection.OnRecvFacilityDataEnd += ReceiveAutoLandFacilityEnd;
        connection.OnRecvException += ReceiveAutoLandException;
    }

    private void StartAutoLandFlightTelemetry(SimConnect connection)
    {
        autoLandDirect = new();
        autoLandLanding = new();
        autoLandLastAirborneFrame = null;
        autoLandPreviousThresholdSample = null;
        autoLandThresholdCrossingSeconds = null;
        autoLandPreviousGround = null;
        autoLandBankDegrees = double.NaN;
        autoLandFlightSample = null;
        autoLandAltitudeMslFeet = double.NaN;
        autoLandFlightConnection = connection;
        // Eine neue Request-ID trennt auch bereits gepufferte Frames früherer Sitzungen.
        autoLandFlightRequest = checked(autoLandFlightRequest + 1);
        // DEFAULT statt CHANGED: Auch unveränderte Werte benötigen einen frischen Frame-Zeitstempel.
        connection.RequestDataOnSimObject((AutoLandRequestId)autoLandFlightRequest, AutoLandDefinitionId.FlightSample,
            SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.SIM_FRAME,
            SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
    }

    private bool ReceiveAutoLandFlightSample(SimConnect sender, SIMCONNECT_RECV_SIMOBJECT_DATA data)
    {
        if (data.dwDefineID != (uint)AutoLandDefinitionId.FlightSample) return false;
        if (data.dwRequestID != autoLandFlightRequest ||
            !ReferenceEquals(sender, autoLandFlightConnection) || !ReferenceEquals(sender, simconnect) ||
            autoLandState.Phase == AutoLandPhase.Inactive) return true;
        long session = autoLandState.Session;
        AutoLandFlightData frame = (AutoLandFlightData)data.dwData[0];
        autoLandFlightSample = new(DateTime.UtcNow, frame.Latitude, frame.Longitude, frame.HeadingTrue,
            frame.HeadingMagnetic, frame.GroundTrack, frame.IndicatedAirspeed, frame.IndicatedAltitude);
        autoLandAltitudeMslFeet = frame.AltitudeMsl;
        autoLandBankDegrees = frame.BankDegrees;
        autoLandLongitudinalFrame = frame;
        if (autoLandGoAroundCapture is not null)
        {
            if (autoLandState.Plan is { } goAroundPlan)
                UpdateAutoLandGoAround(sender, goAroundPlan, frame);
            return true;
        }
        ApplyAutoLandAlignment();
        bool directActive = autoLandDirectActive && AutoLandSessionActive(session);
        if (!directActive || AircraftProfile.Active.LandingEarlyDecelerationKnotsPerMeter <= 0)
            UpdateAutoLandSpeedbrake(sender, frame);
        if (!directActive)
            return true;
        ApplyAutoLandLanding(sender, frame, autoLandFlightSample);
        return true;
    }

    private void StartAutoLandGoAround(SimConnect connection, AutoLandPlan plan, AutoLandFlightData frame,
        AutoLandGoAroundDecision? highApproach)
    {
        autoLandDirectActive = false;
        autoLandGearGoAround = !highApproach.HasValue;
        autoLandGoAroundCapture = new AutoLandGoAroundCapture();
        autoLandGoAroundLastSeconds = double.NaN;
        autoLandGoAroundClimbSince = null;
        autoLandGoAroundGear = new();
        autoLandGoAroundFlaps = new();
        autoLandGoAroundFlapReference = null;
        ReleaseAutoLandAxis();
        ReleaseAutoLandElevator();
        ReleaseAutoLandRudder();
        if (autoLandSpeedbrakeCommand > 0)
        {
            SendAutoLandSpeedbrake(connection, 0);
            autoLandSpeedbrakeCommand = 0;
        }

        if (highApproach is { LateTouchdown: true })
            LogAutoLandStatus(FormattableString.Invariant($"Durchstarten: nicht aufgesetzt bis {AutoLandGoAround.LateTouchdownRunwayFraction:P0} der Bahnlänge hinter P4, Landung und Abbremsen bis Bahnende nicht mehr möglich; Ziel {AircraftProfile.Active.LandingGoAroundHeightFeet:F0} ft über Bahn."));
        else if (highApproach is { } decision)
            LogAutoLandStatus(FormattableString.Invariant($"Durchstarten an P3: {decision.HeightErrorFeet:+0;-0;0} ft über Soll; prognostizierte Schwellenhöhe {decision.ProjectedThresholdHeightFeet:F0} ft über Bahn; Ziel {AircraftProfile.Active.LandingGoAroundHeightFeet:F0} ft über Bahn."));
        else
            LogAutoLandStatus(FormattableString.Invariant($"Durchstarten an P4: Fahrwerk nicht vollständig ausgefahren (Bug/L/R={frame.GearCenter:P0}/{frame.GearLeft:P0}/{frame.GearRight:P0}); Ziel 3000 m über Grund in Bahnrichtung."));
        if (autopilot is not { IsReady: true } controller ||
            !TryGetAutoLandGoAroundAltitude(plan, frame, out int targetAltitude) ||
            !double.IsFinite(frame.HeadingTrue) || !double.IsFinite(frame.HeadingMagnetic))
        {
            LogAutoLandStatus("Durchstartführung nicht verfügbar: Autopilot oder Zieltelemetrie fehlt; manuelle Übernahme erforderlich.");
            StopAutoLand();
            tsbAutoland.ToolTipText = AutoLandText("GoAroundManual");
            return;
        }

        SetAutoLandAltitudeTarget(targetAltitude);
        _targetHeading = RoundTargetHeading(plan.CourseTrueDegrees - (frame.HeadingTrue - frame.HeadingMagnetic));
        controller.LocalTargetHdgDeg = _targetHeading;
        ShowAutoLandTargets(null, _targetHeading);
        _targetSpeed = RoundTargetSpeed(autoLandGearGoAround ? autoLandApproachSpeedKnots : AutoLandGoAroundSpeedKnots());
        controller.LocalTargetSpeedKnots = _targetSpeed;
        tstbSpeed.Text = _targetSpeed.ToString(CultureInfo.InvariantCulture);
        // Vollschub bei nicht ausgefahrenem Fahrwerk schreibt AutoLand selbst; A/THR übernimmt danach.
        autoLandGoAroundFullPower = autoLandGearGoAround &&
            frame.AltitudeAboveGroundFeet < AutoLandGoAround.GearNotDownTargetHeightFeet - AutoLandGoAround.HeightToleranceFeet;
        controller.AutopilotLocalOnOff(true);
        controller.AltOnOff(true);
        controller.HdgOnOff(true);
        controller.AutoThrottleOnOff(!autoLandGoAroundFullPower);
        _isLocalAutopilotActive = _isALTActive = _isHDGActive = true;
        _isAutoThrottleActive = !autoLandGoAroundFullPower;
        foreach (ToolStripItem item in new ToolStripItem[] { tsbAP, tsbALT, tsbHDG })
            item.BackColor = Color.LightGreen;
        tsbAutoThrottle.BackColor = autoLandGoAroundFullPower ? Color.LightGray : Color.LightGreen;
        tsbAutoland.Text = AutoLandText("GoAroundActive");
        tsbAutoland.ToolTipText = AutoLandText("GoAroundActive");
        if (autoLandGearGoAround)
            SendAutoLandBrakes(connection, false);
    }

    private void UpdateAutoLandGoAround(SimConnect connection, AutoLandPlan plan, AutoLandFlightData frame)
    {
        if (TryGetAutoLandGoAroundAltitude(plan, frame, out int targetAltitude))
            SetAutoLandAltitudeTarget(targetAltitude);

        double time = frame.SimulationSeconds;
        if (!double.IsFinite(time) || time == autoLandGoAroundLastSeconds)
            return;
        bool continuous = time - autoLandGoAroundLastSeconds is > 0 and <= 2;
        double height = autoLandGearGoAround ? frame.AltitudeAboveGroundFeet : frame.AltitudeMsl - plan.Runway.AltitudeMeters / 0.3048;
        double targetHeight = autoLandGearGoAround ? AutoLandGoAround.GearNotDownTargetHeightFeet : AircraftProfile.Active.LandingGoAroundHeightFeet;
        if (autoLandGoAroundFullPower)
            SendAutoLandGoAroundFullPower(connection, frame);
        if (autoLandGearGoAround && frame.OnGround == 0 && double.IsFinite(height) &&
            height >= targetHeight - AutoLandGoAround.HeightToleranceFeet &&
            autoLandGoAroundFullPower)
        {
            autoLandGoAroundFullPower = false;
            autopilot?.AutoThrottleOnOff(true);
            _isAutoThrottleActive = true;
            tsbAutoThrottle.BackColor = Color.LightGreen;
            LogAutoLandStatus("Durchstarten an P4: Zielhöhenbereich um 3000 m über Grund erreicht; Geschwindigkeitsregelung übernimmt den Schub.");
        }
        AutoLandGoAroundCapture previous = autoLandGoAroundCapture.GetValueOrDefault();
        AutoLandGoAroundCapture updated = AutoLandGoAround.UpdateCapture(previous, autoLandGoAroundLastSeconds,
            time, frame.OnGround == 0 ? height : double.NaN, frame.VerticalSpeedFeetPerSecond, targetHeight);
        autoLandGoAroundLastSeconds = time;
        autoLandGoAroundCapture = updated;
        if (updated.Captured && !previous.Captured)
            LogAutoLandStatus(autoLandGearGoAround
                ? "Durchstarten: Zielhöhe 3000 m über Grund stabil erreicht; ALT und HDG bleiben aktiv bis zur Übernahme."
                : FormattableString.Invariant($"Durchstarten: Zielhöhe {AircraftProfile.Active.LandingGoAroundHeightFeet:F0} ft über Bahn stabil erreicht; ALT und HDG bleiben aktiv bis zur Übernahme."));

        if (autoLandGearGoAround)
            return;

        bool airborne = frame.OnGround == 0 && frame.AltitudeAboveGroundFeet >= 150;
        autoLandGoAroundClimbSince = airborne && frame.VerticalSpeedFeetPerSecond is >= 2.5 and < double.PositiveInfinity
            ? (continuous ? autoLandGoAroundClimbSince : null) ?? time : null;
        bool climbing = autoLandGoAroundClimbSince is double since && time - since >= 2;
        bool holding = updated.Captured && Math.Abs(height - AircraftProfile.Active.LandingGoAroundHeightFeet) <= AutoLandGoAround.HeightToleranceFeet &&
            Math.Abs(frame.VerticalSpeedFeetPerSecond) <= 2.5;
        AircraftProfile profile = AircraftProfile.Active;
        double ias = frame.IndicatedAirspeed;
        bool validIas = double.IsFinite(ias) && ias > 0;
        bool? gearUp = EndPosition(frame.GearHandle, frame.GearCenter, frame.GearLeft, frame.GearRight);
        bool active = airborne && profile.LandingUseP3HighApproachGoAround;
        autoLandGoAroundGear = ApplyRetraction(autoLandGoAroundGear, AutoLandEventId.GearUp, "Fahrwerk",
            active && (climbing || holding) && validIas && frame.IsGearRetractable == 1 && profile.GearRetractionAllowed(ias), gearUp, 30);

        int? flapStage = active && frame.FlapsHandleIndex is >= 0 and <= 3 &&
            frame.FlapsHandleIndex == Math.Truncate(frame.FlapsHandleIndex) ? (int)frame.FlapsHandleIndex : null;
        bool? flapsUp = EndPosition(frame.LeadingFlapsLeft, frame.LeadingFlapsRight,
            frame.TrailingFlapsLeft, frame.TrailingFlapsRight);
        const double flapMotionTolerance = 0.001;
        bool surfacesStill = flapsUp.HasValue && continuous && autoLandGoAroundFlapReference is { } reference &&
            Math.Abs(frame.LeadingFlapsLeft - reference.LeadingLeft) <= flapMotionTolerance &&
            Math.Abs(frame.LeadingFlapsRight - reference.LeadingRight) <= flapMotionTolerance &&
            Math.Abs(frame.TrailingFlapsLeft - reference.TrailingLeft) <= flapMotionTolerance &&
            Math.Abs(frame.TrailingFlapsRight - reference.TrailingRight) <= flapMotionTolerance;
        if (!surfacesStill)
            autoLandGoAroundFlapReference = flapsUp.HasValue
                ? (frame.LeadingFlapsLeft, frame.LeadingFlapsRight, frame.TrailingFlapsLeft, frame.TrailingFlapsRight) : null;
        AutoLandGoAroundFlapState previousFlaps = autoLandGoAroundFlaps;
        var flapOutput = AutoLandGoAround.UpdateFlapRetraction(previousFlaps, time, continuous,
            active && gearUp == true && validIas && ias >= AutoLandGoAroundSpeedKnots() - 2,
            flapStage, flapsUp, surfacesStill);
        autoLandGoAroundFlaps = flapOutput.State;
        if (flapOutput.CommandStage is int nextStage)
        {
            AutoLandEventId eventId = nextStage switch
            {
                2 => AutoLandEventId.FlapsStageTwo,
                1 => AutoLandEventId.FlapsStageOne,
                0 => AutoLandEventId.FlapsRetract,
                _ => throw new InvalidOperationException($"Ungültige Durchstart-Klappenstufe: {nextStage}.")
            };
            SendRetraction(eventId, $"Klappen auf Stufe {nextStage}", flapOutput.State.Retraction.Attempts);
        }
        if (flapOutput.State.Retraction.Confirmed && !previousFlaps.Retraction.Confirmed)
            LogAutoLandStatus(flapStage == 0
                ? "Durchstarten: Klappen vollständig eingefahren (Iststellung bestätigt)."
                : $"Durchstarten: Klappenhebel auf Stufe {flapStage} bestätigt; nächste Stufe erst nach 5 s ohne Klappenbewegung.");
        if (flapOutput.State.Retraction.UnconfirmedReported && !previousFlaps.Retraction.UnconfirmedReported)
            LogAutoLandStatus($"Durchstarten: Klappenstufe {flapOutput.State.TargetStage} nicht bestätigt; bitte manuell prüfen.");

        static bool? EndPosition(params ReadOnlySpan<double> positions)
        {
            bool retracted = true;
            foreach (double position in positions)
            {
                if (position is not (>= 0 and <= 1))
                    return null;
                retracted &= position <= 0.01;
            }
            return retracted;
        }

        AutoLandGoAroundRetraction ApplyRetraction(AutoLandGoAroundRetraction state, AutoLandEventId eventId,
            string component, bool allowed, bool? retracted, double movementSeconds)
        {
            AutoLandGoAroundRetractionOutput result = AutoLandGoAround.UpdateRetraction(state, time, allowed,
                active ? retracted : null, movementSeconds);
            if (result.SendCommand)
                SendRetraction(eventId, $"{component} einfahren", result.State.Attempts);
            if (result.State.Confirmed && !state.Confirmed)
                LogAutoLandStatus($"Durchstarten: {component} vollständig eingefahren (Iststellung bestätigt).");
            if (result.State.UnconfirmedReported && !state.UnconfirmedReported)
                LogAutoLandStatus($"Durchstarten: {component} – eingefahrene Endstellung nicht bestätigt; bitte manuell prüfen.");
            return result.State;
        }

        void SendRetraction(AutoLandEventId eventId, string command, int attempt)
        {
            try
            {
                connection.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, eventId, 0,
                    (AutoLandRequestId)0, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
                LogAutoLandStatus($"Durchstarten: {command} (Versuch {attempt}).");
            }
            catch (Exception ex) when (ex is COMException or InvalidOperationException)
            {
                LogAutoLandStatus($"Durchstarten: {command} – Stellbefehl fehlgeschlagen: {ex.Message}");
            }
        }
    }

    // Fahrtziel des Durchstartens (Testvorschrift F): Profilwert, sonst approachSpeedKnots des Typs, sonst höchstens 130 kt bzw. Endanflug + 20 kt.
    private double AutoLandGoAroundSpeedKnots()
    {
        AircraftProfile profile = AircraftProfile.Active;
        if (profile.LandingGoAroundSpeedKnots > 0)
            return profile.LandingGoAroundSpeedKnots;
        if (profile.LandingApproachSpeedKnots > 0)
            return profile.LandingApproachSpeedKnots;
        return Math.Min(AutoLandGoAround.SpeedTargetKnots, AutoLandDescentCurve.ApproachSpeedKnots(autoLandClimbSpeedKnots));
    }

    private bool TryGetAutoLandGoAroundAltitude(AutoLandPlan plan, AutoLandFlightData frame, out int targetAltitude)
    {
        targetAltitude = 0;
        if (autoLandGearGoAround && !(frame.AltitudeAboveGroundFeet is >= 0 and < double.PositiveInfinity))
            return false;
        double indicatedTarget = autoLandGearGoAround
            ? frame.IndicatedAltitude + (AutoLandGoAround.GearNotDownTargetHeightFeet - frame.AltitudeAboveGroundFeet)
            : plan.Runway.AltitudeMeters / 0.3048 + AircraftProfile.Active.LandingGoAroundHeightFeet + (frame.IndicatedAltitude - frame.AltitudeMsl);
        if (!(indicatedTarget is >= int.MinValue and <= int.MaxValue))
            return false;
        targetAltitude = (int)Math.Round(indicatedTarget);
        return true;
    }

    private void UpdateAutoLandSpeedbrake(SimConnect connection, AutoLandFlightData frame, double? directTargetSpeed = null)
    {
        double maximum = AircraftProfile.Active.LandingSpeedbrakeMaximumFraction;
        if (maximum <= 0 || autoLandState.Phase != AutoLandPhase.Aligning ||
            autoLandState.Plan is not { } plan || plan.Points.Count < 5 ||
            !double.IsFinite(frame.SimulationSeconds))
            return;
        double time = frame.SimulationSeconds;
        double dt = time - (autoLandSpeedbrakeUpdateSeconds ?? time - 0.25);
        if (dt is >= 0 and < 0.25)
            return;
        autoLandSpeedbrakeUpdateSeconds = time;
        bool midpointSchedule = AircraftProfile.Active.LandingMidpointConfigurationKnots > 0;
        bool valid = frame.OnGround == 0 && (midpointSchedule || frame.FlapsHandleIndex == 0) &&
            double.IsFinite(frame.Latitude) && double.IsFinite(frame.Longitude) &&
            double.IsFinite(frame.IndicatedAirspeed) && frame.IndicatedAirspeed > 0;
        double targetSpeed = autoLandApproachSpeedKnots;
        if (valid && autoLandDirectActive)
        {
            double along = AutoLandDirectController.GetOffsetsMeters(plan.Points[4].Position,
                plan.CourseTrueDegrees, new(frame.Latitude, frame.Longitude)).Along;
            if (midpointSchedule)
                targetSpeed = directTargetSpeed ?? AircraftProfile.Active.LandingMidpointConfigurationKnots;
            else if (along >= -plan.Points[1].DistanceBeforeThresholdMeters)
                targetSpeed = AutoLandDescentCurve.ApproachSpeedKnots(autoLandClimbSpeedKnots);
            valid = along < (midpointSchedule
                ? -plan.Points[3].DistanceBeforeThresholdMeters
                : -plan.Points[2].DistanceBeforeThresholdMeters);
        }
        double requested = AutoLandSpeedbrakeController.Calculate(autoLandSpeedbrakeCommand,
            new(frame.IndicatedAirspeed, targetSpeed, maximum, Math.Clamp(dt, 0.25, 0.5), valid,
                AircraftProfile.Active.LandingSpeedbrakeRampKnots, DeadbandKnots: midpointSchedule ? 0 : 6));
        if (requested > 0 || autoLandSpeedbrakeCommand > 0)
        {
            SendAutoLandSpeedbrake(connection, requested);
            autoLandSpeedbrakeCommand = requested;
            if (requested == 0 || autoLandSpeedbrakeLogSeconds is not double previousLog || time - previousLog >= 2)
            {
                autoLandSpeedbrakeLogSeconds = time;
                LogAutoLandStatus(FormattableString.Invariant($"Speedbrake: IAS={frame.IndicatedAirspeed:F1}kt, Soll-IAS={targetSpeed:F1}kt, Befehl={requested:P0}, Hebel={frame.SpeedbrakeHandle:P0}, Spoiler L/R={frame.SpoilersLeft:P0}/{frame.SpoilersRight:P0}"));
            }
        }
    }

    // Durchstart ohne ausgefahrenes Fahrwerk: Vollschub direkt über die gemeinsame Schubausgabe (der Autopilot kennt ihn nicht).
    private static void SendAutoLandGoAroundFullPower(SimConnect connection, AutoLandFlightData frame)
    {
        if (!double.IsFinite(frame.EngineCount) || frame.EngineCount is < 1 or > 4)
            return;
        double percent = Math.Min(100.0, AircraftProfile.Active.AutoThrottleMaximumPercent);
        try
        {
            for (int engine = 0; engine < (int)frame.EngineCount; engine++)
            {
                if (ThrottleOutput.UsesEvents)
                    ThrottleOutput.SendEvent(connection, engine, percent);
                else
                    connection.SetDataOnSimObject((AutoLandDefinitionId)((uint)AutoLandDefinitionId.Throttle1 + engine),
                        SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, percent);
            }
        }
        catch (Exception ex) when (ex is COMException or InvalidOperationException)
        {
            LogAutoLandStatus($"Durchstart: Vollschub fehlgeschlagen: {ex.Message}");
        }
    }

    private static void SendAutoLandSpeedbrake(SimConnect connection, double fraction)
    {
        try
        {
            connection.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, AutoLandEventId.SpeedbrakeSet,
                (uint)Math.Round(fraction * 16383), (AutoLandRequestId)0, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        }
        catch (Exception ex) when (ex is COMException or InvalidOperationException)
        {
            LogAutoLandStatus($"Speedbrake: Stellbefehl fehlgeschlagen: {ex.Message}");
        }
    }

    // Der Fahrwerkshebel-Event kann ins Leere gehen (Hash noch unbekannt); der Befehl wird daher einige Male wiederholt.
    private void SendAutoLandGearDown(SimConnect connection)
    {
        autoLandGearResendsRemaining--;
        autoLandGearLastSendUtc = DateTime.UtcNow;
        if (AircraftProfile.Active.GearLeverInputEvent is { } gearEvent)
        {
            if (InputEventOutput.TrySet(connection, gearEvent, 1.0))
                LogAutoLandStatus(FormattableString.Invariant($"Fahrwerkshebel {gearEvent} = 1 gesendet"));
            else
            {
                InputEventOutput.Refresh(connection);
                LogAutoLandStatus($"Fahrwerkshebel {gearEvent}: Hashwert unbekannt, Befehl wird wiederholt");
            }
        }
        else
            connection.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, AutoLandEventId.GearDown,
                0, (AutoLandRequestId)0, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
    }

    private void ApplyAutoLandLanding(SimConnect connection, AutoLandFlightData frame, AutoLandFlightSample sample)
    {
        if (autoLandState.Plan is not { } plan || !sample.IsFreshAt(DateTime.UtcNow) ||
            Math.Abs(frame.Latitude) > 90 || Math.Abs(frame.Longitude) > 180 || frame.OnGround is not (0 or 1) ||
            !double.IsFinite(frame.EngineCount) || frame.EngineCount is < 1 or > 4 ||
            frame.EngineCount != Math.Truncate(frame.EngineCount))
        {
            ResetAutoLandLandingTelemetry();
            return;
        }
        if (!autoLandP4GearChecked && !autoLandLanding.TouchdownConfirmed)
        {
            double alongP4 = AutoLandDirectController.GetOffsetsMeters(plan.Points[4].Position, plan.CourseTrueDegrees,
                new(frame.Latitude, frame.Longitude)).Along;
            if (double.IsFinite(alongP4) && alongP4 >= 0)
            {
                autoLandP4GearChecked = true;
                if (AutoLandGoAround.ShouldGoAroundAtP4(alongP4, frame.OnGround, frame.IsGearRetractable,
                    frame.GearCenter, frame.GearLeft, frame.GearRight))
                {
                    StartAutoLandGoAround(connection, plan, frame, highApproach: null);
                    return;
                }
            }
        }
        double[] throttles = [frame.Throttle1, frame.Throttle2, frame.Throttle3, frame.Throttle4];
        AutoLandLandingState previous = autoLandLanding;
        bool configurationConfirmed = frame.FlapsHandleIndex >= 3 &&
            (frame.GearCenter is > 0.01 and <= 1 || frame.GearLeft is > 0.01 and <= 1 || frame.GearRight is > 0.01 and <= 1);
        AutoLandLandingOutput output = AutoLandLandingController.Update(previous,
            new(plan, new(frame.Latitude, frame.Longitude), frame.AltitudeMsl, frame.AltitudeAboveGroundFeet,
                frame.VerticalSpeedFeetPerSecond, frame.GroundSpeed, frame.IndicatedAirspeed, frame.ElevatorPosition,
                Array.AsReadOnly(throttles[..(int)frame.EngineCount]), autoLandApproachSpeedKnots,
                autoLandClimbSpeedKnots, frame.OnGround == 1, sample.SampleUtc, DateTime.UtcNow,
                frame.PitchDegrees, frame.SimulationSeconds, frame.TrueAirspeedKnots, frame.WeightPounds,
                frame.GearHeightFeet, configurationConfirmed, frame.FlapsHandleIndex));
        if (output.GoAround is { } decision)
        {
            StartAutoLandGoAround(connection, plan, frame, decision);
            return;
        }
        autoLandLanding = output.State;
        if (!output.HasCommand || output.ThrottlePositionsPercent is not { } commands)
        {
            if (AircraftProfile.Active.LandingRolloutTrackCenterline && autoLandRudderConnection != null)
                ReleaseAutoLandRudder();
            if (output.State.PreviousPitchNoseUpDegrees is null)
                ResetAutoLandLandingTelemetry();
            return;
        }
        autoLandLongitudinalOutput = output;
        if (autoLandLandingTelemetryMissing)
            LogAutoLandStatus("Längsführung: Telemetrie wieder gültig; Ableitungen neu gestartet, Stellzustand erhalten.");
        autoLandLandingTelemetryMissing = false;
        if (previous.EarlyDecelerationStartAlongMeters is null && output.State.EarlyDecelerationStartAlongMeters is double start)
            LogAutoLandStatus(FormattableString.Invariant($"Verzögerungsrampe ab {start:F0} m relativ zur Schwelle; IAS {frame.IndicatedAirspeed:F1} kt, Fahrwerk bewegt, Klappenstufe {frame.FlapsHandleIndex:F0}."));
        if (AircraftProfile.Active.LandingEarlyDecelerationKnotsPerMeter > 0)
            UpdateAutoLandSpeedbrake(connection, frame, output.Curve?.TargetSpeedKnots);
        LogAutoLandFinalApproach(plan, frame, output);
        if (output.Curve is { } descentCurve)
            ShowAutoLandTargets((int)Math.Round(plan.Runway.AltitudeMeters / 0.3048 + descentCurve.HeightAboveRunwayFeet +
                (frame.IndicatedAltitude - frame.AltitudeMsl)), null);
        if (previous.ElevatorCommand is null)
            LogAutoLandStatus(GetAutoLandLongitudinalDebug());
        if (output.State.ThrottleCut && !previous.ThrottleCut)
            LogAutoLandStatus("Schubabschaltung: 5ft AGL beziehungsweise bestätigtes Aufsetzen; Schub bleibt null.");
        if (output.State.TouchdownConfirmed && !previous.TouchdownConfirmed)
        {
            DisableAutoLandAutopilot();
            LogAutoLandStatus(AircraftProfile.Active.LandingRolloutLightDifferentialBraking
                ? "Bodenkontakt bestätigt; AP AUS, Vollbremsung mit leichter Differenzbremsung bei Querdrift"
                : "Bodenkontakt bestätigt; AP AUS, maximale Bremsen");
        }
        if (output.StoppedOutsideRunway && !autoLandOutsideStopReported)
        {
            autoLandOutsideStopReported = true;
            LogAutoLandStatus("Stillstand außerhalb der Bahnfläche: keine erfolgreiche Landung; Schub bleibt null, Bremsen bleiben aktiv, kein automatischer Phasenabbruch.");
        }
        // Auch nach dem Cut schreibt nur AutoLand: kein konkurrierender Reisegeschwindigkeitsregler.
        for (int engine = 0; engine < commands.Count; engine++)
        {
            if (ThrottleOutput.UsesEvents)
                ThrottleOutput.SendEvent(connection, engine, commands[engine]);
            else
                connection.SetDataOnSimObject((AutoLandDefinitionId)((uint)AutoLandDefinitionId.Throttle1 + engine),
                    SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, commands[engine]);
        }
        autoLandElevatorConnection = connection;
        if (!ControlSurfaceOutput.TrySend(connection, ControlSurface.Elevator, output.ElevatorPosition))
            connection.SetDataOnSimObject(AutoLandDefinitionId.ElevatorPosition,
                SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, output.ElevatorPosition);
        if (output.FlapsIndex is int flapsIndex)
        {
            AircraftProfile profile = AircraftProfile.Active;
            LogAutoLandStatus(FormattableString.Invariant($"Klappen -> Stufe {flapsIndex}, IAS {frame.IndicatedAirspeed:F0} kt"));
            if (profile.FlapSelectorInputEvent is { } selectorEvent && profile.LandingFlapSelector(flapsIndex) is int selector)
            {
                if (!InputEventOutput.TrySet(connection, selectorEvent, selector))
                    InputEventOutput.Refresh(connection);
            }
            else
            {
                AutoLandEventId eventId = flapsIndex switch
                {
                    0 => AutoLandEventId.FlapsRetract,
                    1 => AutoLandEventId.FlapsStageOne,
                    2 => AutoLandEventId.FlapsStageTwo,
                    3 when profile.LandingMidpointConfigurationKnots > 0 => AutoLandEventId.FlapsStageThree,
                    4 when profile.LandingMidpointConfigurationKnots > 0 => AutoLandEventId.FlapsFull,
                    3 => AutoLandEventId.FlapsFull,
                    _ => throw new InvalidOperationException($"Ungültige AutoLand-Klappenstufe: {flapsIndex}.")
                };
                connection.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER,
                    eventId,
                    0, (AutoLandRequestId)0, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            }
        }
        double gearSpeed = AircraftProfile.Active.LandingMidpointConfigurationKnots;
        if (gearSpeed > 0 && output.State.GearDownRequested)
        {
            bool down = frame.GearCenter >= 0.99 && frame.GearLeft >= 0.99 && frame.GearRight >= 0.99;
            bool retracted = frame.GearCenter <= 0.01 && frame.GearLeft <= 0.01 && frame.GearRight <= 0.01;
            if (!autoLandGearMovementLogged && frame.OnGround == 0 && !retracted)
            {
                autoLandGearMovementLogged = true;
                LogAutoLandStatus(FormattableString.Invariant($"Fahrwerk bewegt sich: IAS {frame.IndicatedAirspeed:F1} kt, AGL {frame.AltitudeAboveGroundFeet:F0} ft, Bug/L/R={frame.GearCenter:P0}/{frame.GearLeft:P0}/{frame.GearRight:P0}"));
            }
            if (down && !autoLandGearConfirmed)
            {
                autoLandGearResendsRemaining = 0;
                LogAutoLandStatus(FormattableString.Invariant($"Fahrwerk vollständig ausgefahren, IAS {frame.IndicatedAirspeed:F1} kt, AGL {frame.AltitudeAboveGroundFeet:F0} ft, onGround={frame.OnGround:F0}"));
            }
            autoLandGearConfirmed = down;
            if (output.RequestGearDown && !down)
                autoLandGearResendsRemaining = 3;
            if (retracted && frame.OnGround == 0 && frame.IndicatedAirspeed <= gearSpeed &&
                autoLandGearResendsRemaining > 0 && (output.RequestGearDown ||
                    (DateTime.UtcNow - autoLandGearLastSendUtc).TotalSeconds >= 12))
            {
                LogAutoLandStatus(FormattableString.Invariant($"Fahrwerk angefordert, IAS {frame.IndicatedAirspeed:F1} kt, Bug/L/R={frame.GearCenter:P0}/{frame.GearLeft:P0}/{frame.GearRight:P0}"));
                SendAutoLandGearDown(connection);
            }
        }
        else if (output.RequestGearDown)
        {
            autoLandGearResendsRemaining = 15;
            SendAutoLandGearDown(connection);
            LogAutoLandStatus(FormattableString.Invariant($"Fahrwerk angefordert, IAS {frame.IndicatedAirspeed:F1} kt"));
        }
        else if (autoLandGearResendsRemaining > 0 && (DateTime.UtcNow - autoLandGearLastSendUtc).TotalSeconds >= 2.0)
            SendAutoLandGearDown(connection);
        bool trackCenterline = AircraftProfile.Active.LandingRolloutTrackCenterline;
        AutoLandRolloutOutput? rollout = null;
        if (output.State.TouchdownConfirmed || trackCenterline && output.State.RunwayContactSamples > 0)
        {
            ReleaseAutoLandAxis();
            rollout = AutoLandRolloutController.Update(autoLandRollout,
                new(plan, new(frame.Latitude, frame.Longitude), frame.HeadingTrue,
                    frame.GroundSpeed, frame.RudderPosition, frame.OnGround == 1, sample.SampleUtc, DateTime.UtcNow,
                    trackCenterline, frame.GroundTrack,
                    AircraftProfile.Active.LandingRolloutLightDifferentialBraking &&
                    output.FullBrakes && output.State.RunwayTouchdownConfirmed && output.InsideRunway,
                    UsePositionDrift: AircraftProfile.Active.LandingRolloutUsePositionDrift));
            autoLandRollout = rollout.State;
            if (rollout.HasCommand)
            {
                autoLandRudderConnection = connection;
                if (!ControlSurfaceOutput.TrySend(connection, ControlSurface.Rudder, rollout.RudderPosition))
                    connection.SetDataOnSimObject(AutoLandDefinitionId.RudderPosition,
                        SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, rollout.RudderPosition);
            }
            else if (trackCenterline && autoLandRudderConnection != null)
                ReleaseAutoLandRudder();
        }
        else
        {
            if (trackCenterline && autoLandRudderConnection != null)
                ReleaseAutoLandRudder();
            ApplyAutoLandDirect(sample);
            autoLandPastP4 |= autoLandDirect.NextPointIndex >= 5;
        }
        SendAutoLandBrakes(connection, output.FullBrakes, rollout?.LeftBrakeRelief ?? 0, rollout?.RightBrakeRelief ?? 0);
        if (output.Completed)
        {
            (double along, double cross) = AutoLandDirectController.GetOffsetsMeters(plan.Points[4].Position,
                plan.CourseTrueDegrees, new(frame.Latitude, frame.Longitude));
            LogAutoLandStatus(FormattableString.Invariant($"Landung beendet: Stillstand bei {along:F1}m hinter P4 ({100 * (along + AutoLandDescentCurve.P4DistanceBehindThresholdMeters) / plan.Runway.LengthMeters:F1}% Bahnlänge); Quer={cross:F1}m (positiv rechts); Klappen eingefahren, Regler AUS"));
            AircraftLights.Landed(connection);
            StopAutoLand();
        }
    }

    private void LogAutoLandFinalApproach(AutoLandPlan plan, AutoLandFlightData frame,
        AutoLandLandingOutput output)
    {
        if (!output.State.PassedP3)
            return;

        (double along, double cross) = AutoLandDirectController.GetOffsetsMeters(plan.Points[4].Position,
            plan.CourseTrueDegrees, new(frame.Latitude, frame.Longitude));
        double time = frame.SimulationSeconds;
        if (autoLandThresholdCrossingSeconds is null && along >= 0 &&
            autoLandPreviousThresholdSample is { Along: < 0 } before && time - before.Time is > 0 and <= 0.25)
        {
            autoLandThresholdCrossingSeconds = before.Time + (time - before.Time) * (-before.Along / (along - before.Along));
            LogAutoLandStatus(FormattableString.Invariant($"P4 überflogen: Simzeit={autoLandThresholdCrossingSeconds:F3}s; IAS={frame.IndicatedAirspeed:F1}kt; Soll-IAS={output.Curve?.TargetSpeedKnots:F1}kt; Soll-Aufsetzpunkt={output.Curve?.TouchdownAlongMeters:F1}m hinter P4; VS={frame.VerticalSpeedFeetPerSecond * 60:F0}ft/min; Soll-VS={output.TargetVerticalSpeedFeetPerSecond * 60:F0}ft/min; Radhöhe={frame.GearHeightFeet:F1}ft."));
        }
        autoLandPreviousThresholdSample = (along, time);

        bool firstGroundSample = frame.OnGround == 1 && autoLandPreviousGround == false;
        autoLandPreviousGround = frame.OnGround == 1;
        if (firstGroundSample)
        {
            string sinceP4 = autoLandThresholdCrossingSeconds is double threshold
                ? FormattableString.Invariant($"{time - threshold:F3}s") : "nicht erfasst";
            LogAutoLandStatus(FormattableString.Invariant($"Aufsetzposition: P4={along:F2}m (positiv nach Schwelle); Quer={cross:F2}m; Zeit seit P4={sinceP4}; Soll={output.Curve?.TouchdownAlongMeters:F1}m."));
            if (autoLandLastAirborneFrame is { } airborne)
                LogAutoLandStatus(FormattableString.Invariant($"Erster gemeldeter Bodenkontakt: letzter gültiger Luft-Frame Simzeit={airborne.SimulationSeconds:F3}s; Abstand-zum-Bodenframe={frame.SimulationSeconds - airborne.SimulationSeconds:F3}s; VS-Luft={airborne.VerticalSpeedFeetPerSecond * 60:F1}ft/min (positiv=Steigen); IAS-Luft={airborne.IndicatedAirspeed:F2}kt; AGL-Luft={airborne.AltitudeAboveGroundFeet:F2}ft; Pitch-Luft(Nose-up)={-airborne.PitchDegrees:F2}deg"));
            else
                LogAutoLandStatus("Erster gemeldeter Bodenkontakt: kein gültiger vorheriger Luft-Frame ab P1 verfügbar; Aufsetzsinkrate nicht bestimmbar.");
        }
        if (frame.OnGround == 0)
            autoLandLastAirborneFrame = frame;
    }

    private static void SendAutoLandBrakes(SimConnect connection, bool fullBrakes,
        double leftBrakeRelief = 0, double rightBrakeRelief = 0)
    {
        uint Encode(double relief) => fullBrakes && relief > 0
            ? unchecked((uint)(int)Math.Round(16383 - 32766 * Math.Clamp(relief, 0, 1)))
            : AutostartControlOutput.EncodeBrake(fullBrakes, !fullBrakes, false);
        connection.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, AutoLandEventId.LeftBrake,
            Encode(leftBrakeRelief), (AutoLandRequestId)0, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        connection.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, AutoLandEventId.RightBrake,
            Encode(rightBrakeRelief), (AutoLandRequestId)0, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
    }

    private void ResetAutoLandLandingTelemetry()
    {
        autoLandLanding = autoLandLanding with
        {
            PreviousVerticalSpeedFeetPerSecond = null, PreviousSpeedKnots = null,
            PreviousPitchNoseUpDegrees = null, GroundContactSamples = 0,
            RunwayContactSamples = 0, StandstillSamples = 0,
            GroundContactSinceSeconds = null, RunwayContactSinceSeconds = null
        };
        if (!autoLandLandingTelemetryMissing)
            LogAutoLandStatus("Längsführung: Telemetrie fehlt/ungültig; keine neuen Stellbefehle, letzte Stellungen und Trimmung bleiben erhalten.");
        autoLandLandingTelemetryMissing = true;
    }

    private void ReleaseAutoLandElevator()
    {
        try
        {
            if (autoLandElevatorConnection != null &&
                !ControlSurfaceOutput.TrySend(autoLandElevatorConnection, ControlSurface.Elevator, 0.0))
                autoLandElevatorConnection.SetDataOnSimObject(AutoLandDefinitionId.ElevatorPosition,
                    SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, 0.0);
        }
        catch (Exception ex) when (ex is COMException or InvalidOperationException)
        { LogAutoLandStatus($"Höhenruderfreigabe: {ex.Message}"); }
        finally { autoLandElevatorConnection = null; }
    }

    // Reine Anzeige: ALT/HDG sind in der direkten Führung aus, die Sollwerte stammen aus dem Querruder- und Landekurvenregler.
    private void ShowAutoLandTargets(int? altitudeFeet, int? headingDegrees)
    {
        if (altitudeFeet is int altitude)
        {
            _targetAltitude = altitude;
            string text = altitude.ToString(CultureInfo.InvariantCulture);
            if (tstbAltitude.Text != text)
                tstbAltitude.Text = text;
        }
        if (headingDegrees is int heading)
        {
            _targetHeading = heading;
            string text = heading.ToString(CultureInfo.InvariantCulture);
            if (tstbHeading.Text != text)
                tstbHeading.Text = text;
        }
    }

    private void SetAutoLandAltitudeTarget(int altitudeFeet)
    {
        if (autopilot == null)
            return;
        if (_targetAltitude != altitudeFeet)
            _targetAltitude = altitudeFeet;
        if (autopilot.localTargetAltDeg != altitudeFeet)
            autopilot.localTargetAltDeg = altitudeFeet;
        string text = altitudeFeet.ToString(CultureInfo.InvariantCulture);
        if (tstbAltitude.Text != text)
            tstbAltitude.Text = text;
    }

    private void WriteAutoLandPassageDebug(AutoLandPlan plan, AutoLandPoint point,
        AutoLandFlightSample sample, string details)
    {
        double horizontal = AutoLandDirectController.GetOffsetsMeters(point.Position, plan.CourseTrueDegrees,
            new(sample.LatitudeDegrees, sample.LongitudeDegrees)).Cross;
        string altitudeMsl = double.IsFinite(autoLandAltitudeMslFeet)
            ? autoLandAltitudeMslFeet.ToString("F1", CultureInfo.InvariantCulture) : "n/v";
        details += FormattableString.Invariant($" ALT-Soll={_targetAltitude}ft; AP={_isLocalAutopilotActive}; HDG={_isHDGActive}; ALT={_isALTActive}; AT={_isAutoThrottleActive}; IAS-Soll={_targetSpeed}kt.");
        details += " " + GetAutoLandLongitudinalDebug();
        Debug.WriteLine(FormattableString.Invariant($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [AutoLand] {point.Label} passiert: HDG-wahr={sample.HeadingTrueDegrees:F2}deg; HDG-mag={sample.HeadingMagneticDegrees:F2}deg; Track-wahr={sample.GroundTrackTrueDegrees:F2}deg; ALT={sample.IndicatedAltitudeFeet:F1}ft; ALT-MSL={altitudeMsl}ft; IAS={sample.IndicatedAirspeedKnots:F2}kt; Horizontal={horizontal:+0.000;-0.000;0.000}m; Planmarker-MSL(nur Referenz)={point.AltitudeFeet:F1}ft; Bahnkurs={plan.CourseTrueDegrees:F3}deg wahr; {details}"));
    }

    private string GetAutoLandLongitudinalDebug(AutoLandFlightData frame,
        AutoLandLandingState previous, AutoLandLandingOutput output)
    {
        AutoLandLandingState state = output.State;
        double dt = previous.SimulationSeconds is { } time ? frame.SimulationSeconds - time : 0;
        bool continuous = dt > 0 && dt <= 2 && previous.PreviousVerticalSpeedFeetPerSecond.HasValue &&
            previous.PreviousSpeedKnots.HasValue && previous.PreviousPitchNoseUpDegrees.HasValue;
        double pitchError = output.TargetPitchNoseUpDegrees + frame.PitchDegrees;
        double desiredRate = state.PreviousDesiredPitchRate.GetValueOrDefault();
        // Nur Diagnose: dieselben unveränderten Formeln wie im AutoLandLandingController,
        // damit die protokollierten Anteile zum aktuellen Frame passen, ohne die Regelung zu beeinflussen.
        double referenceSpeed = Math.Max(AutoLandDescentCurve.ApproachSpeedKnots(autoLandClimbSpeedKnots), 1);
        double gain = Math.Clamp(0.04 * 0.75 * Math.Clamp(Math.Pow(referenceSpeed / Math.Max(frame.IndicatedAirspeed, 1), 2), 0.6, 1.6),
            AircraftProfile.Active.LandingPitchGainMinimum, AircraftProfile.Active.LandingPitchGainMaximum);
        double proportional = gain * pitchError;
        double damping = -0.01 * (state.PitchRateDegreesPerSecond - desiredRate);
        double feedback = proportional + damping;
        return FormattableString.Invariant($"dt={dt:F6}s; kontinuierlich={continuous}; P3-passiert={state.PassedP3}; TAS={frame.TrueAirspeedKnots:F3}kt; Pitch-Ist(Nose-up)={-frame.PitchDegrees:F4}deg; Pitch-Soll(Nose-up)={output.TargetPitchNoseUpDegrees:F4}deg; Pitchfehler(Soll-Ist)={pitchError:F4}deg; Pitchrate-roh={state.RawPitchRateDegreesPerSecond:F4}deg/s; Pitchrate-gefiltert={state.PitchRateDegreesPerSecond:F4}deg/s; Pitchrate-Soll={desiredRate:F4}deg/s; Kurvenrate={state.CurvePathRateDegreesPerSecond:F4}deg/s; Zielpfadrate={state.TargetPathRateDegreesPerSecond:F4}deg/s; Offset-Ist={state.PreviousMeasuredOffsetDegrees:F4}deg; Offset-gefiltert={state.PitchPathOffsetDegrees:F4}deg; Offsetrate={state.OffsetRateDegreesPerSecond:F4}deg/s; Pitchgain={gain:G9}; P-Anteil(rekonstruiert)={proportional:F6}; D-Anteil(rekonstruiert)={damping:F6}; Rückführung(rekonstruiert)={feedback:F6}; Elevator-Bias={state.ElevatorBias:F6}; Biasänderung={state.ElevatorBias - previous.ElevatorBias:F6}; Elevator-Summe(rekonstruiert)={state.ElevatorBias + feedback:F6}; Elevator-Ist={frame.ElevatorPosition:F6}; Elevator-Befehl-vorher={previous.ElevatorCommand:F6}; Elevator-Befehl={output.ElevatorPosition:F6}; Elevator-Befehlsänderung={output.ElevatorPosition - previous.ElevatorCommand:F6}; IAS-Soll={output.Curve?.TargetSpeedKnots:F2}kt; Klappenstufe-angefordert={state.RequestedFlapsStage}; Fahrwerk-angefordert={state.GearDownRequested}; Schub1-Ist={frame.Throttle1:F2}%; Schub-Befehl=[{string.Join(",", output.ThrottlePositionsPercent?.Select(value => value.ToString("F2", CultureInfo.InvariantCulture)) ?? [])}]%; ");
    }

    private string GetAutoLandLongitudinalDebug()
    {
        if (autoLandLongitudinalFrame is not { } frame)
            return string.Empty;
        string measured = FormattableString.Invariant($"VS-Ist={frame.VerticalSpeedFeetPerSecond:F2}ft/s; Pitch-Ist(Nose-up)={-frame.PitchDegrees:F2}deg; Elevator-Ist={frame.ElevatorPosition:F4}; Schub1-Ist={frame.Throttle1:F2}%; Simzeit={frame.SimulationSeconds:F3}s;");
        return autoLandLongitudinalOutput is { } output && output.State.SampleUtc == autoLandFlightSample?.SampleUtc
            ? measured + FormattableString.Invariant($" VS-Soll={output.TargetVerticalSpeedFeetPerSecond:F2}ft/s; Pitch-Soll(Nose-up)={output.TargetPitchNoseUpDegrees:F2}deg; Pitchrate={output.PitchRateDegreesPerSecond:F2}deg/s; Elevator-Befehl={output.ElevatorPosition:F4}; IAS-Soll={output.Curve?.TargetSpeedKnots:F2}kt; Schub-Befehl=[{string.Join(",", output.ThrottlePositionsPercent?.Select(value => value.ToString("F2", CultureInfo.InvariantCulture)) ?? [])}]%;")
            : measured + " Längs-Soll/Befehl für diesen Frame noch nicht verfügbar.";
    }

    private void StopAutoLandFlightTelemetry()
    {
        SimConnect? connection = autoLandFlightConnection;
        if (autoLandSpeedbrakeCommand > 0 && connection != null && ReferenceEquals(connection, simconnect))
            SendAutoLandSpeedbrake(connection, 0);
        autoLandSpeedbrakeCommand = 0;
        autoLandSpeedbrakeUpdateSeconds = autoLandSpeedbrakeLogSeconds = null;
        autoLandFlightConnection = null;
        autoLandFlightSample = null;
        autoLandLongitudinalFrame = null;
        autoLandLongitudinalOutput = null;
        autoLandAltitudeMslFeet = double.NaN;
        autoLandBankDegrees = double.NaN;
        try
        {
            if (connection != null && ReferenceEquals(connection, simconnect))
                connection.RequestDataOnSimObject((AutoLandRequestId)autoLandFlightRequest, AutoLandDefinitionId.FlightSample,
                    SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.NEVER,
                    SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        }
        catch (Exception ex) when (ex is COMException or InvalidOperationException)
        {
            Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [AutoLand] Flugtelemetrie abmelden: {ex.Message}");
        }
    }

    private void RegisterAutoLandDefinition(SimConnect connection)
    {
        if (ReferenceEquals(connection, autoLandDefinitionConnection))
        {
            if (!autoLandDefinitionRegistered)
                throw new InvalidOperationException(AutoLandText("Unavailable"));
            return;
        }
        autoLandDefinitionConnection = connection;
        autoLandDefinitionRegistered = false;
        connection.RegisterFacilityDataDefineStruct<AirportFields>(SIMCONNECT_FACILITY_DATA_TYPE.AIRPORT);
        connection.RegisterFacilityDataDefineStruct<AirportRunwayFields>(SIMCONNECT_FACILITY_DATA_TYPE.RUNWAY);
        string[] fields =
        [
            "OPEN AIRPORT", "NAME", "LATITUDE", "LONGITUDE", "ALTITUDE", "MAGVAR", "N_RUNWAYS",
            "OPEN RUNWAY", "LATITUDE", "LONGITUDE", "ALTITUDE", "HEADING", "LENGTH", "WIDTH",
            "PRIMARY_NUMBER", "PRIMARY_DESIGNATOR", "SECONDARY_NUMBER", "SECONDARY_DESIGNATOR",
            "SURFACE", "CLOSE RUNWAY", "CLOSE AIRPORT"
        ];
        foreach (string field in fields)
        {
            connection.AddToFacilityDefinition(AutoLandDefinitionId.Airport, field);
            TrackAutoLandPacket(connection, 0);
        }
        (string Name, string Unit)[] flightFields =
        [
            ("PLANE LATITUDE", "degrees"), ("PLANE LONGITUDE", "degrees"),
            ("PLANE HEADING DEGREES TRUE", "degrees"), ("PLANE HEADING DEGREES MAGNETIC", "degrees"),
            ("GPS GROUND TRUE TRACK", "degrees"), ("AIRSPEED INDICATED", "knots"),
            ("INDICATED ALTITUDE", "feet"), ("PLANE ALT ABOVE GROUND", "feet"),
            ("PLANE ALTITUDE", "feet"), ("PLANE BANK DEGREES", "degrees"),
            ("GROUND VELOCITY", "meters per second"), ("SIM ON GROUND", "bool"),
            ("RUDDER POSITION", "percent over 100"), ("VERTICAL SPEED", "feet per second"),
            ("ELEVATOR POSITION", "percent over 100"), ("NUMBER OF ENGINES", "number"),
            ("GENERAL ENG THROTTLE LEVER POSITION:1", "percent"),
            ("GENERAL ENG THROTTLE LEVER POSITION:2", "percent"),
            ("GENERAL ENG THROTTLE LEVER POSITION:3", "percent"),
            ("GENERAL ENG THROTTLE LEVER POSITION:4", "percent"),
            ("PLANE PITCH DEGREES", "degrees"), ("ABSOLUTE TIME", "seconds"), ("AIRSPEED TRUE", "knots"),
            ("TOTAL WEIGHT", "pounds"), ("PLANE ALT ABOVE GROUND MINUS CG", "feet"),
            ("FLAPS HANDLE INDEX", "number"), ("SPOILERS HANDLE POSITION", "percent over 100"),
            ("SPOILERS LEFT POSITION", "percent over 100"), ("SPOILERS RIGHT POSITION", "percent over 100"),
            ("GEAR CENTER POSITION", "percent over 100"), ("GEAR LEFT POSITION", "percent over 100"),
            ("GEAR RIGHT POSITION", "percent over 100"), ("GEAR HANDLE POSITION", "bool"),
            ("IS GEAR RETRACTABLE", "bool"), ("LEADING EDGE FLAPS LEFT PERCENT", "percent over 100"),
            ("LEADING EDGE FLAPS RIGHT PERCENT", "percent over 100"), ("TRAILING EDGE FLAPS LEFT PERCENT", "percent over 100"),
            ("TRAILING EDGE FLAPS RIGHT PERCENT", "percent over 100")
        ];
        foreach (var field in flightFields)
            connection.AddToDataDefinition(AutoLandDefinitionId.FlightSample, field.Name, field.Unit,
                SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        connection.RegisterDataDefineStruct<AutoLandFlightData>(AutoLandDefinitionId.FlightSample);
        connection.AddToDataDefinition(AutoLandDefinitionId.AileronPosition, "AILERON POSITION", "percent over 100",
            SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        connection.RegisterDataDefineStruct<double>(AutoLandDefinitionId.AileronPosition);
        connection.AddToDataDefinition(AutoLandDefinitionId.RudderPosition, "RUDDER POSITION", "percent over 100",
            SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        connection.RegisterDataDefineStruct<double>(AutoLandDefinitionId.RudderPosition);
        connection.AddToDataDefinition(AutoLandDefinitionId.ElevatorPosition, "ELEVATOR POSITION", "percent over 100",
            SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        connection.RegisterDataDefineStruct<double>(AutoLandDefinitionId.ElevatorPosition);
        for (int engine = 0; engine < 4; engine++)
        {
            AutoLandDefinitionId definition = (AutoLandDefinitionId)((uint)AutoLandDefinitionId.Throttle1 + engine);
            connection.AddToDataDefinition(definition, $"GENERAL ENG THROTTLE LEVER POSITION:{engine + 1}", "percent",
                SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
            connection.RegisterDataDefineStruct<double>(definition);
        }
        connection.MapClientEventToSimEvent(AutoLandEventId.LeftBrake, "AXIS_LEFT_BRAKE_SET");
        connection.MapClientEventToSimEvent(AutoLandEventId.RightBrake, "AXIS_RIGHT_BRAKE_SET");
        connection.MapClientEventToSimEvent(AutoLandEventId.FlapsStageOne, "FLAPS_1");
        connection.MapClientEventToSimEvent(AutoLandEventId.FlapsRetract, "FLAPS_UP");
        connection.MapClientEventToSimEvent(AutoLandEventId.GearDown, "GEAR_DOWN");
        connection.MapClientEventToSimEvent(AutoLandEventId.GearUp, "GEAR_UP");
        connection.MapClientEventToSimEvent(AutoLandEventId.FlapsStageTwo, "FLAPS_2");
        connection.MapClientEventToSimEvent(AutoLandEventId.FlapsStageThree, "FLAPS_3");
        connection.MapClientEventToSimEvent(AutoLandEventId.FlapsFull, "FLAPS_DOWN");
        connection.MapClientEventToSimEvent(AutoLandEventId.SpeedbrakeSet, "SPOILERS_SET");
        autoLandDefinitionRegistered = true;
    }

    private bool AcceptAutoLandFacility(SimConnect sender) =>
        AutoLandSessionActive(autoLandState.Session) && autoLandState.Phase == AutoLandPhase.Planning &&
        ReferenceEquals(sender, autoLandConnection) && ReferenceEquals(sender, simconnect);

    private async Task<IReadOnlyList<AutoLandFacility>> RequestNearbyAutoLandAirportsAsync(
        SimConnect connection, double radiusNauticalMiles, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if (!ReferenceEquals(connection, simconnect) || !autoLandDefinitionRegistered)
            throw new InvalidOperationException(AutoLandText("Unavailable"));
        // Vor jedem Versuch die aktuelle Position lesen, während der Antwortpakete konstant halten.
        if (!TryGetWaypointTelemetry(Flight_Data.PLANE_LATITUDE.Value, out double latitude) ||
            !TryGetWaypointTelemetry(Flight_Data.PLANE_LONGITUDE.Value, out double longitude) ||
            !ValidAirportPosition(latitude, longitude, 0.0))
            throw new InvalidOperationException(AutoLandText("PositionUnavailable"));
        autoLandSearchOrigin = new(latitude, longitude);
        autoLandSearchRadiusNauticalMiles = radiusNauticalMiles;
        autoLandAirportList.Clear();
        autoLandListPackets.Clear();
        autoLandListPacketCount = null;
        autoLandListReady = new(TaskCreationOptions.RunContinuationsAsynchronously);
        uint request = autoLandListRequest = NextAutoLandRequest();
        LogAutoLandStatus(string.Format(CultureInfo.CurrentCulture, AutoLandText("SearchingNearby"), radiusNauticalMiles));
        try
        {
            // RequestFacilitiesList hat keinen Radiusparameter: bereits in den Listenpaketen filtern,
            // bevor UI-Zeilen oder Detailanfragen für weit entfernte Flughäfen entstehen.
            connection.RequestFacilitiesList(SIMCONNECT_FACILITY_LIST_TYPE.AIRPORT, (AutoLandRequestId)request);
            TrackAutoLandPacket(connection, request);
            await autoLandListReady.Task.WaitAsync(TimeSpan.FromSeconds(15), token);
            token.ThrowIfCancellationRequested();
            return [.. autoLandAirportList.Values];
        }
        finally
        {
            ForgetAutoLandPackets(request);
        }
    }

    private void ReceiveAutoLandAirportList(SimConnect sender, SIMCONNECT_RECV_AIRPORT_LIST data)
    {
        if (!AcceptAutoLandFacility(sender) || data.dwRequestID != autoLandListRequest ||
            autoLandListReady?.Task.IsCompleted != false)
            return;
        if (data.dwOutOf == 0 && data.dwArraySize == 0)
        {
            autoLandListReady.TrySetResult(true);
            return;
        }
        if (data.dwOutOf == 0 || data.dwEntryNumber >= data.dwOutOf ||
            (autoLandListPacketCount.HasValue && autoLandListPacketCount.Value != data.dwOutOf) ||
            data.rgData == null || data.dwArraySize != (uint)data.rgData.Length)
        {
            autoLandListReady.TrySetException(new InvalidOperationException(AutoLandText("Unavailable")));
            return;
        }
        autoLandListPacketCount = data.dwOutOf;
        if (!autoLandListPackets.Add(data.dwEntryNumber))
            return;
        foreach (object entry in data.rgData)
        {
            if (entry is SIMCONNECT_DATA_FACILITY_AIRPORT airport &&
                !string.IsNullOrWhiteSpace(airport.Ident) &&
                ValidAirportPosition(airport.Latitude, airport.Longitude, airport.Altitude) &&
                autoLandSearchOrigin is { } origin &&
                AutoLandAirportSearch.IsWithinRadius(origin, new(airport.Latitude, airport.Longitude),
                    autoLandSearchRadiusNauticalMiles))
            {
                string region = airport.Region ?? string.Empty;
                double distance = AutoLand.DistanceMeters(origin, new(airport.Latitude, airport.Longitude));
                autoLandAirportList.TryAdd(airport.Ident + ":" + region, new(airport.Ident, region)
                {
                    DistanceNauticalMiles = distance / AutoLandAirportSearch.MetersPerNauticalMile
                });
            }
        }
        if ((uint)autoLandListPackets.Count == data.dwOutOf)
        {
            autoLandListReady.TrySetResult(true);
        }
    }

    private async Task<AutoLandPlan?> ChooseAutoLandAirportAsync(SimConnect connection, CancellationToken token)
    {
        using Form dialog = new()
        {
            Text = AutoLandText("Choose"), StartPosition = FormStartPosition.CenterParent,
            MinimumSize = new Size(650, 340), Size = new Size(780, 470),
            MinimizeBox = false, MaximizeBox = false, ShowInTaskbar = false
        };
        autoLandDialog = dialog;
        TaskCompletionSource<AutoLandPlan?> selection = new(TaskCreationOptions.RunContinuationsAsynchronously);
        autoLandSelection = selection;
        using TableLayoutPanel layout = new()
        {
            Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, Padding = new Padding(8)
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        using ListView choices = new()
        {
            View = View.Details, FullRowSelect = true, MultiSelect = false, HideSelection = false,
            Dock = DockStyle.Fill,
            AccessibleName = AutoLandText("Choose"), AccessibleDescription = AutoLandText("AirportListDescription"),
            TabIndex = 0
        };
        autoLandChoices = choices;
        choices.Columns.Add(AutoLandText("Icao"), 170);
        choices.Columns.Add(AutoLandText("Name"), 370);
        choices.Columns.Add(AutoLandText("Distance"), 130, HorizontalAlignment.Right);
        choices.Columns.Add(AutoLandText("LongestRunwayLength"), 140, HorizontalAlignment.Right);
        choices.SizeChanged += (_, _) =>
        {
            int availableWidth = Math.Max(0, choices.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
            choices.Columns[0].Width = availableWidth / 6;
            choices.Columns[2].Width = availableWidth / 5;
            choices.Columns[3].Width = availableWidth / 5;
            choices.Columns[1].Width = availableWidth - choices.Columns[0].Width - choices.Columns[2].Width - choices.Columns[3].Width;
        };
        using FlowLayoutPanel buttons = new()
        {
            AutoSize = true, FlowDirection = FlowDirection.RightToLeft,
            Anchor = AnchorStyles.Right, TabIndex = 1
        };
        using Button cancel = new()
        {
            Text = AutoLandText("Cancel"), AutoSize = true, TabIndex = 1,
            AccessibleName = AutoLandText("Cancel"), AccessibleDescription = AutoLandText("Abort")
        };
        using Button ok = new()
        {
            Text = AutoLandText("Ok"), AutoSize = true, TabIndex = 0, Enabled = false,
            AccessibleName = AutoLandText("Ok"), AccessibleDescription = AutoLandText("Choose")
        };
        choices.SelectedIndexChanged += (_, _) => ok.Enabled = choices.SelectedItems.Count == 1;
        cancel.Click += (_, _) => dialog.Close();
        ok.Click += (_, _) =>
        {
            try
            {
                if (choices.SelectedItems.Count != 1 ||
                    choices.SelectedItems[0].Tag is not AutoLandChoice choice)
                    return;
                if (choice.Airport.Runways.Count == 0)
                {
                    LogAutoLandStatus(AutoLandText("RunwayRequiredForPlan"));
                    return;
                }
                if (!TryGetWaypointTelemetry(Flight_Model.IS_GEAR_FLOATS.Value, out double floats) ||
                    floats is not (0.0 or 1.0) || autoLandWaterLanding != (floats == 1.0) ||
                    !TryGetWaypointTelemetry(Flight_Data.PLANE_LATITUDE.Value, out double latitude) ||
                    !TryGetWaypointTelemetry(Flight_Data.PLANE_LONGITUDE.Value, out double longitude) ||
                    !TryGetAutoLandModelClimbSpeed(out double climb) ||
                    !TryGetWaypointTelemetry(Flight_Model.DESIGN_SPEED_VC.Value, out double cruise))
                {
                    LogAutoLandStatus(AutoLandText("SelectionRequired"));
                    return;
                }
                AutoLandAirport? eligible = GetAutoLandEligibleAirport(choice.Airport, floats == 1.0);
                if (eligible is null || eligible.Runways.Count == 0)
                {
                    LogAutoLandStatus(AutoLandText("SelectionRequired"));
                    RefreshAutoLandChoices();
                    return;
                }
                AutoLandEntryGradients(cruise, out double descentGradient, out double climbGradient);
                AutoLandPlan plan = AutoLand.CreatePlan(new(eligible,
                    new(latitude, longitude), climb, cruise, floats == 1.0,
                    TryGetWaypointTelemetry(Flight_Data.PLANE_HEADING_DEGREES_TRUE.Value, out double headingTrue) ? headingTrue : double.NaN,
                    AutoLandPlanningEntryRadiusMeters(cruise, eligible.Runways.Average(runway => runway.AltitudeMeters) / 0.3048 +
                        AircraftProfile.Active.LandingApproachHeightFeet), AircraftProfile.Active.LandingApproachHeightFeet,
                    TryGetWaypointTelemetry(Flight_Data.PLANE_ALTITUDE.Value, out double altitudeMsl) ? altitudeMsl : double.NaN,
                    descentGradient, climbGradient));
                selection.TrySetResult(plan);
                dialog.Close();
            }
            catch (ArgumentException ex)
            {
                Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [AutoLand] Invalid planning data: {ex}");
            }
        };
        dialog.FormClosed += (_, _) => selection.TrySetResult(null);
        buttons.Controls.Add(cancel);
        buttons.Controls.Add(ok);
        layout.Controls.Add(choices, 0, 0);
        layout.Controls.Add(buttons, 0, 1);
        dialog.Controls.Add(layout);
        dialog.AcceptButton = ok;
        dialog.CancelButton = cancel;
        // Eigene IDs je Dialog: verspätetes Cleanup darf keine neue Sitzung beeinflussen.
        AutoLandRequestId pauseStateEvent = (AutoLandRequestId)NextAutoLandRequest();
        AutoLandRequestId pauseSetEvent = (AutoLandRequestId)NextAutoLandRequest();
        TaskCompletionSource<bool> pauseState = new(TaskCreationOptions.RunContinuationsAsynchronously);
        TaskCompletionSource<bool> pauseApplied = new(TaskCreationOptions.RunContinuationsAsynchronously);
        bool pauseRequested = false;
        bool pauseReleased = false;
        bool pauseSubscribed = false;
        void receivePause(SimConnect sender, SIMCONNECT_RECV_EVENT data)
        {
            if (ReferenceEquals(sender, connection) && data.uEventID == (uint)pauseStateEvent)
            {
                pauseState.TrySetResult(data.dwData != 0);
                if (pauseRequested && data.dwData != 0)
                    pauseApplied.TrySetResult(true);
            }
        }
        void releasePause()
        {
            if (pauseReleased) return;
            pauseReleased = true;
            connection.OnRecvEvent -= receivePause;
            try
            {
                if (!ReferenceEquals(connection, simconnect))
                {
                    if (pauseRequested)
                        LogAutoLandStatus("Dialogpause: Verbindung verloren; Wiederherstellung nicht bestätigt.");
                    return;
                }
                // Nur eine von diesem Dialog gesetzte Pause aufheben; vorherige Pause bleibt bestehen.
                if (pauseRequested)
                {
                    connection.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, pauseSetEvent,
                        0u, (AutoLandRequestId)0, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
                    LogAutoLandStatus("Dialogpause: vorherigen laufenden Zustand angefordert.");
                }
            }
            catch (Exception ex) when (ex is COMException or InvalidOperationException)
            {
                LogAutoLandStatus($"Dialogpause: Wiederherstellung fehlgeschlagen: {ex.Message}");
            }
            finally
            {
                if (pauseSubscribed && ReferenceEquals(connection, simconnect))
                {
                    try { connection.UnsubscribeFromSystemEvent(pauseStateEvent); }
                    catch (Exception ex) when (ex is COMException or InvalidOperationException)
                    { LogAutoLandStatus($"Dialogpause: Abmeldung fehlgeschlagen: {ex.Message}"); }
                }
            }
        }
        dialog.FormClosed += (_, _) => releasePause();
        try
        {
            connection.OnRecvEvent += receivePause;
            // Pause liefert bei der Anmeldung den aktuellen Zustand; niemals per Toggle raten.
            connection.SubscribeToSystemEvent(pauseStateEvent, "Pause");
            pauseSubscribed = true;
            bool wasPaused = await pauseState.Task.WaitAsync(TimeSpan.FromSeconds(5), token);
            token.ThrowIfCancellationRequested();
            if (!ReferenceEquals(connection, simconnect))
                throw new InvalidOperationException(AutoLandText("Unavailable"));
            if (!wasPaused)
            {
                connection.MapClientEventToSimEvent(pauseSetEvent, "PAUSE_SET");
                pauseRequested = true;
                connection.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, pauseSetEvent,
                    1u, (AutoLandRequestId)0, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
                // Den Dialog erst nach bestätigter Pause zeigen, auch bei verzögerter SimConnect-Antwort.
                await pauseApplied.Task.WaitAsync(TimeSpan.FromSeconds(5), token);
            }
            token.ThrowIfCancellationRequested();
            LogAutoLandStatus($"Dialogpause: vorher pausiert={wasPaused}.");
            // Nicht modal: der AutoLand-Abbruchbutton des Hauptfensters bleibt bedienbar.
            dialog.Show(this);
            // Nie den gesamten Simulator-Katalog synchron an SimConnect senden.
            // Zwischen kleinen Abrufgruppen muss die Nachrichtenpumpe Antworten verarbeiten können.
            autoLandLoadQueue = new(autoLandAirportList.Values.OrderBy(facility => facility.DistanceNauticalMiles),
                maximumPending: 4, timeout: TimeSpan.FromSeconds(15));
            bool? previousHelicopter = null;
            double? previousMinimumRunwayMeters = null;
            while (!selection.Task.IsCompleted)
            {
                token.ThrowIfCancellationRequested();
                if (!ReferenceEquals(connection, simconnect) || !autoLandDefinitionRegistered)
                    throw new InvalidOperationException(AutoLandText("Unavailable"));
                foreach (AutoLandFacility expired in autoLandLoadQueue.Expire(DateTimeOffset.UtcNow))
                {
                    expired.Invalid = true;
                    FinishAutoLandRequest(expired.Request, expired);
                    LogAutoLandStatus($"Facility timeout: airport={expired.Icao}, request={expired.Request}");
                }
                bool? waterLanding = TryGetWaypointTelemetry(Flight_Model.IS_GEAR_FLOATS.Value, out double floats) &&
                    floats is 0.0 or 1.0 ? floats == 1.0 : null;
                bool helicopter = AutoLand.IsHelicopter(Flight_Model.CATEGORY.Value as string);
                double minimumRunwayMeters = AircraftProfile.Active.LandingMinimumRunwayMeters;
                if (autoLandWaterLanding != waterLanding || previousHelicopter != helicopter ||
                    !minimumRunwayMeters.Equals(previousMinimumRunwayMeters.GetValueOrDefault(double.NaN)))
                {
                    autoLandWaterLanding = waterLanding;
                    previousHelicopter = helicopter;
                    previousMinimumRunwayMeters = minimumRunwayMeters;
                    RefreshAutoLandChoices();
                }
                foreach (AutoLandFacility facility in autoLandLoadQueue.TakeReady(DateTimeOffset.UtcNow))
                {
                    uint request = NextAutoLandRequest();
                    facility.Request = request;
                    autoLandFacilities.Add(request, facility);
                    try
                    {
                        connection.RequestFacilityData(AutoLandDefinitionId.Airport,
                            (AutoLandRequestId)request, facility.Icao, facility.Region);
                        TrackAutoLandPacket(connection, request);
                    }
                    catch (Exception ex) when (ex is COMException or InvalidOperationException or ArgumentException)
                    {
                        facility.Invalid = true;
                        FinishAutoLandRequest(request, facility);
                        ReportAutoLandFailure(ex);
                    }
                }
                await Task.WhenAny(selection.Task, Task.Delay(100, token));
            }
            return await selection.Task.WaitAsync(token);
        }
        finally
        {
            dialog.Close();
            releasePause();
            if (ReferenceEquals(autoLandDialog, dialog))
            {
                autoLandDialog = null;
                autoLandChoices = null;
                autoLandWaterLanding = null;
                autoLandSelection = null;
            }
        }
    }

    private void ReceiveAutoLandFacility(SimConnect sender, SIMCONNECT_RECV_FACILITY_DATA data)
    {
        if (!AcceptAutoLandFacility(sender) || !autoLandFacilities.TryGetValue(data.UserRequestId, out AutoLandFacility? facility) || facility.Complete)
            return;
        if (data.Data is not { Length: 1 })
        {
            facility.Invalid = true;
            LogAutoLandStatus($"Unexpected facility payload: airport={facility.Icao}, type={data.Type}, count={data.Data?.Length}");
            return;
        }
        if (data.Type == (uint)SIMCONNECT_FACILITY_DATA_TYPE.AIRPORT && data.Data[0] is AirportFields airport)
        {
            if (facility.Airport.HasValue || data.IsListItem != 0 || airport.RunwayCount < 0 ||
                !ValidAirportPosition(airport.Latitude, airport.Longitude, airport.AltitudeMeters))
                facility.Invalid = true;
            facility.Airport = airport;
            facility.AirportUniqueId = data.UniqueRequestId;
        }
        else if (data.Type == (uint)SIMCONNECT_FACILITY_DATA_TYPE.RUNWAY && data.Data[0] is AirportRunwayFields runway)
        {
            if (data.IsListItem != 1 || data.ItemIndex >= data.ListSize || !ValidAirportRunway(runway) ||
                !facility.Runways.TryAdd(data.ItemIndex, new(data.UniqueRequestId, data.ParentUniqueRequestId, data.ListSize, runway)))
                facility.Invalid = true;
        }
        else
        {
            facility.Invalid = true;
            LogAutoLandStatus($"Unexpected facility type: airport={facility.Icao}, type={data.Type}");
        }
    }

    private void ReceiveAutoLandFacilityEnd(SimConnect sender, SIMCONNECT_RECV_FACILITY_DATA_END data)
    {
        if (!AcceptAutoLandFacility(sender) || !autoLandFacilities.TryGetValue(data.RequestId, out AutoLandFacility? facility) || facility.Complete)
            return;
        if (facility.Airport is not { } airport || string.IsNullOrWhiteSpace(airport.Name) ||
            facility.Runways.Count != airport.RunwayCount ||
            facility.Runways.Any(pair => pair.Key >= (uint)airport.RunwayCount ||
                pair.Value.ListSize != (uint)airport.RunwayCount ||
                pair.Value.ParentId != facility.AirportUniqueId || pair.Value.UniqueId == facility.AirportUniqueId) ||
            facility.Runways.Values.Select(item => item.UniqueId).Distinct().Count() != facility.Runways.Count)
            facility.Invalid = true;
        FinishAutoLandRequest(data.RequestId, facility);
    }

    private void ForgetAutoLandPackets(uint request)
    {
        foreach (uint packet in autoLandSentPackets.Where(pair => pair.Value == request).Select(pair => pair.Key).ToArray())
            autoLandSentPackets.Remove(packet);
    }

    private void FinishAutoLandRequest(uint request, AutoLandFacility facility)
    {
        facility.Complete = true;
        autoLandFacilities.Remove(request);
        autoLandLoadQueue?.Complete(facility);
        ForgetAutoLandPackets(request);
        RefreshAutoLandChoices();
    }

    private static AutoLandAirport? GetAutoLandEligibleAirport(AutoLandAirport airport, bool waterLanding) =>
        AutoLand.GetLandingCandidates([airport], waterLanding,
            AutoLand.IsHelicopter(Flight_Model.CATEGORY.Value as string),
            AircraftProfile.Active.LandingMinimumRunwayMeters).SingleOrDefault();

    private void RefreshAutoLandChoices()
    {
        if (autoLandChoices is not { IsDisposed: false } choices)
            return;
        List<AutoLandChoice> candidates = [];
        if (autoLandWaterLanding is bool waterLanding)
        {
            foreach (AutoLandFacility facility in autoLandAirportList.Values)
            {
                if (!facility.Complete || facility.Invalid || facility.Airport is not { } airport)
                    continue;
                AutoLandRunway[] runways = [.. facility.Runways.OrderBy(pair => pair.Key).Select(pair =>
                {
                    AirportRunwayFields runway = pair.Value.Fields;
                    return new AutoLandRunway(AirportRunwayIdentifier(runway.PrimaryNumber, runway.PrimaryDesignator),
                        AirportRunwayIdentifier(runway.SecondaryNumber, runway.SecondaryDesignator),
                        new(runway.Latitude, runway.Longitude), runway.HeadingTrueDegrees,
                        runway.LengthMeters, runway.WidthMeters, runway.AltitudeMeters, runway.SurfaceType);
                })];
                AutoLandAirport candidate = new(facility.Icao, airport.Name,
                    new(airport.Latitude, airport.Longitude), Array.AsReadOnly(runways));
                if (GetAutoLandEligibleAirport(candidate, waterLanding) is { } usable)
                    candidates.Add(new(facility, usable));
            }
        }
        AutoLandChoice[] orderedCandidates = [.. candidates.OrderBy(item => item.Facility.DistanceNauticalMiles)
            .ThenBy(item => item.Airport.Icao, StringComparer.Ordinal)];
        HashSet<AutoLandFacility> candidateFacilities = [.. orderedCandidates.Select(item => item.Facility)];
        Dictionary<AutoLandFacility, ListViewItem> existingRows = choices.Items.Cast<ListViewItem>()
            .ToDictionary(row => ((AutoLandChoice)row.Tag!).Facility);
        choices.BeginUpdate();
        try
        {
            // Bestehende Zeilen behalten Auswahl und Fokus auch während weiterer Antworten.
            foreach ((AutoLandFacility facility, ListViewItem row) in existingRows)
                if (!candidateFacilities.Contains(facility))
                    choices.Items.Remove(row);
            int index = 0;
            foreach (AutoLandChoice candidate in orderedCandidates)
            {
                if (existingRows.TryGetValue(candidate.Facility, out ListViewItem? row))
                    row.Tag = candidate;
                else
                {
                    row = new([candidate.Airport.Icao, candidate.Airport.Name,
                        candidate.Facility.DistanceNauticalMiles.ToString("N1", CultureInfo.CurrentCulture),
                        candidate.Airport.Runways.Count == 0 ? string.Empty :
                            candidate.Airport.Runways.Max(runway => runway.LengthMeters).ToString("N0", CultureInfo.CurrentCulture)]) { Tag = candidate };
                    choices.Items.Insert(index, row);
                }
                index++;
            }
        }
        finally
        {
            choices.EndUpdate();
        }
    }

    private void ReceiveAutoLandException(SimConnect sender, SIMCONNECT_RECV_EXCEPTION data)
    {
        if (!AcceptAutoLandFacility(sender) || !autoLandSentPackets.Remove(data.dwSendID, out uint request))
            return;
        if (request == 0)
        {
            autoLandDefinitionRegistered = false;
            autoLandListReady?.TrySetException(new InvalidOperationException(AutoLandText("Unavailable")));
        }
        if (request == autoLandListRequest)
            autoLandListReady?.TrySetException(new InvalidOperationException(AutoLandText("Unavailable")));
        if (autoLandFacilities.TryGetValue(request, out AutoLandFacility? facility))
        {
            facility.Invalid = true;
            FinishAutoLandRequest(request, facility);
        }
        LogAutoLandStatus(AutoLandText("Unavailable"));
        Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [AutoLand] SimConnect error={data.dwException}, request={request}");
    }

    private static void ReportAutoLandFailure(Exception exception)
    {
        string text = string.Format(CultureInfo.CurrentCulture, AutoLandText("Failure"), exception.Message);
        LogAutoLandStatus(text);
        Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [AutoLand] {exception}");
    }

    private void DetachAutoLandFacilities()
    {
        if (autoLandConnection is { } connection)
        {
            connection.OnRecvAirportList -= ReceiveAutoLandAirportList;
            connection.OnRecvFacilityData -= ReceiveAutoLandFacility;
            connection.OnRecvFacilityDataEnd -= ReceiveAutoLandFacilityEnd;
            connection.OnRecvException -= ReceiveAutoLandException;
        }
        autoLandConnection = null;
        autoLandListRequest = 0;
        autoLandListPacketCount = null;
        autoLandListPackets.Clear();
        autoLandSentPackets.Clear();
        autoLandFacilities.Clear();
        autoLandAirportList.Clear();
        autoLandLoadQueue = null;
        autoLandSearchOrigin = null;
        autoLandSearchRadiusNauticalMiles = 0.0;
    }

    private void ReleaseAutoLandRudder()
    {
        try
        {
            if (autoLandRudderConnection != null &&
                !ControlSurfaceOutput.TrySend(autoLandRudderConnection, ControlSurface.Rudder, 0.0))
                autoLandRudderConnection.SetDataOnSimObject(AutoLandDefinitionId.RudderPosition,
                    SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, 0.0);
        }
        catch (Exception ex) when (ex is COMException or InvalidOperationException)
        { LogAutoLandStatus($"Seitenruderfreigabe: {ex.Message}"); }
        finally { autoLandRudderConnection = null; autoLandRollout = new(); }
    }

    private long StopAutoLand()
    {
        long session = autoLandState.Session;
        ReleaseAutoLandRudder();
        ReleaseAutoLandAxis();
        ReleaseAutoLandElevator();
        if (autoLandState.Phase == AutoLandPhase.Aligning)
            DisableAutoLandAutopilot();
        autoLandPastP4 = false;
        autoLandLanding = new();
        autoLandGoAroundCapture = null;
        autoLandGearGoAround = autoLandP4GearChecked = false;
        autoLandGoAroundFullPower = false;
        autoLandDirectActive = false;
        autoLandDirect = new();
        StopAutoLandFlightTelemetry();
        if (autoLandState.Phase == AutoLandPhase.Aligning)
            LogAutoLandStatus(FormattableString.Invariant($"Ausrichtung Ende: Dauer={(DateTime.UtcNow - autoLandAlignmentStartedUtc).TotalSeconds:F1}s; Samples={autoLandAlignment.Samples}; maxKurvenabstand={autoLandAlignment.MaximumCrossTrackMeters:F1}m; maxALTFehler={autoLandAlignment.MaximumAltitudeErrorFeet:F1}ft; minPA={autoLandAlignment.MinimumDistanceToPaMeters:F1}m; maxBankbedarf={autoLandAlignment.MaximumRequiredBankDegrees:F1}deg"));
        autoLandEntry = null;
        autoLandTelemetryMissing = false;
        autoLandState = AutoLand.Update(autoLandState, new(AutoLandAction.Cancel, session));
        autoLandCancellation?.Cancel();
        autoLandCancellation?.Dispose();
        autoLandCancellation = null;
        autoLandSelection?.TrySetResult(null);
        autoLandDialog?.Close();
        DetachAutoLandFacilities();
        foreach ((ToolStripItem item, bool enabled) in autoLandPreviousEnabled)
            item.Enabled = enabled;
        autoLandPreviousEnabled.Clear();
        if (!IsDisposed && !Disposing)
            SetAutoLandButton(false);
        return session;
    }

    private async Task CancelAutoLandAsync()
    {
        if (!autoLandPastP4 && autoLandState.Phase == AutoLandPhase.Aligning)
            HoldAutoLandCurrentDirectionAndAltitude();
        long session = StopAutoLand();
        try
        {
            if (webView2.CoreWebView2 is { } core)
                await core.ExecuteScriptAsync($"window.clearAutoLandMarkers({session});");
        }
        catch (Exception ex) when (ex is COMException or InvalidOperationException)
        {
            Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [AutoLand] Marker cleanup failed: {ex}");
            if (!IsDisposed && !Disposing && autoLandState.Session == session)
                LogAutoLandStatus(AutoLandText("CancelMapFailure"));
            return;
        }
        if (!IsDisposed && !Disposing && autoLandState.Session == session)
            LogAutoLandStatus(AutoLandText("Cancelled"));
    }

    private void AutoLandDisposed(object? sender, EventArgs e)
    {
        StopAutoLand();
        tsbAutoland.Click -= TsbAutoland_ClickAsync;
        Disposed -= AutoLandDisposed;
    }

    // Eindrehradius für die Planung (Testvorschrift E): Planungs-Querneigung 16° (Profilwert LandingEntryBankDegrees, sonst Standard).
    private static double AutoLandEntryBankDegrees() =>
        AircraftProfile.Active.LandingEntryBankDegrees > 0 ? AircraftProfile.Active.LandingEntryBankDegrees : AutoLandEntryPath.PlanningBankDegrees;

    // Sinkgefälle der Einflugkurve bis PA: für alle Flugzeuge 3° (Nutzerentscheid 2026-12-12 17:34); sonst wäre der Weg bei Großflugzeugen mit kleiner
    // Soll-Vz sehr lang. Steiggefälle (ft je m): Soll-Vz Steigen des Typs (aircraft-speeds.json, Abschnitt autopilot; ohne Angabe 400 ft/min Klein bzw.
    // 1000 ft/min Groß) bei der Ausrichtgeschwindigkeit, mit 25 % Reserve. Die Route bestimmt die Höhe nicht, sie muss nur lang genug sein.
    private const double AutoLandEntryDescentDegrees = 3.0;

    private static void AutoLandEntryGradients(double cruiseKnots, out double descentFeetPerMeter, out double climbFeetPerMeter)
    {
        AircraftProfile profile = AircraftProfile.Active;
        bool large = profile.LandingApproachHeightFeet > AutoLandAlignment.TargetAltitudeFeet;
        AutopilotTypeValues? typed = profile.Speeds?.Autopilot;
        double climb = typed?.ClimbVerticalSpeedFpm ?? (large ? 1000.0 : 400.0);
        double speed = profile.LimitSpeedTarget(profile.LandingAlignmentSpeedKnots > 0 ? profile.LandingAlignmentSpeedKnots : cruiseKnots);
        double metersPerMinute = Math.Max(speed, 40.0) * 1852.0 / 60.0;
        descentFeetPerMeter = Math.Tan(AutoLandEntryDescentDegrees * Math.PI / 180.0) / 0.3048;
        climbFeetPerMeter = 0.75 * climb / metersPerMinute;
    }

    // Eindrehradius der Planung (Testvorschrift E): Ausrichtgeschwindigkeit des Typs als TAS auf PA-Höhe (mit dem Windzuschlag GS/TAS des Fluges), 16° Querneigung,
    // mindestens 20 % über dem Mindestradius bei der größten Autopilot-Querneigung und mindestens 1 NM.
    private static double AutoLandPlanningEntryRadiusMeters(double cruiseKnots, double planningAltitudeFeet)
    {
        AircraftProfile profile = AircraftProfile.Active;
        double indicated = profile.LimitSpeedTarget(profile.LandingAlignmentSpeedKnots > 0 ? profile.LandingAlignmentSpeedKnots : cruiseKnots);
        double tas = AutoLandEntryPath.TrueAirspeedKnots(indicated, planningAltitudeFeet);
        double windFactor = TryGetWaypointTelemetry(Flight_Data.AIRSPEED_TRUE.Value, out double currentTas) && currentTas > 0 &&
            TryGetWaypointTelemetry(Flight_Data.GROUND_VELOCITY.Value, out double currentGs) && currentGs > 0
            ? Math.Clamp(currentGs / currentTas, 1.0, 1.3) : 1.0;
        double maximumBank = Math.Min(30.0, profile.Speeds?.Autopilot?.MaxBankDegrees ?? (profile.LandingApproachHeightFeet >= 3000.0 ? 25.0 : 28.0));
        return AutoLandEntryPath.CalculatePlanningRadiusMeters(tas, tas * windFactor, AutoLandEntryBankDegrees(), maximumBank);
    }

    private static void LogAutoLandEntry(AutoLandEntryPlan entry, double radiusMeters, AutoLandPosition aircraft, double headingTrue, AutoLandPlan plan)
    {
        AutoLandPoint pa = plan.Points.Single(point => point.Label == "PA");
        LogAutoLandStatus(FormattableString.Invariant(
            $"Eindrehen: Flugzeug lat={aircraft.LatitudeDegrees:F5}, lon={aircraft.LongitudeDegrees:F5}, Kurs wahr={headingTrue:F0}°; Abstand zu PA={AutoLand.DistanceMeters(aircraft, pa.Position):F0} m; Anflugkurs wahr={plan.CourseTrueDegrees:F1}°; Art={entry.Kind}; Radius={radiusMeters:F0} m; Gerade vor der Kurve={entry.StraightBeforeTurnMeters:F0} m; Weglaenge bis PA={entry.LengthMeters:F0} m (davon Gerade vor PA {entry.FinalStraightMeters:F0} m, Mindestweg {plan.MinimumEntryLengthMeters:F0} m für den Höhenausgleich zur Anflughöhe {plan.ApproachHeightFeet:F0} ft über Bahn); Pfeile={entry.Arrows.Count}"));
    }

    private static void LogAutoLandPlan(AutoLandPlan plan)
    {
        static void log(string text) => Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [AutoLand] {text}");
        log($"Airport={plan.Airport.Icao} {plan.Airport.Name}");
        log($"Runway={plan.Runway.PrimaryIdentifier}/{plan.Runway.SecondaryIdentifier}");
        log(FormattableString.Invariant($"AirportPosition={plan.Airport.Position.LatitudeDegrees:F7},{plan.Airport.Position.LongitudeDegrees:F7}; Suche={plan.SearchReference.LatitudeDegrees:F7},{plan.SearchReference.LongitudeDegrees:F7}"));
        log(FormattableString.Invariant($"Bahnmitte={plan.Runway.Center.LatitudeDegrees:F7},{plan.Runway.Center.LongitudeDegrees:F7}; Länge={plan.Runway.LengthMeters:F1}m; Breite={plan.Runway.WidthMeters:F1}m; Höhe={plan.Runway.AltitudeMeters:F2}m; Gegenkurs={(plan.CourseTrueDegrees + 180) % 360:F3}"));
        log(FormattableString.Invariant($"gewählt={plan.SelectedDirection}; Kurs={plan.CourseTrueDegrees:F3}"));
        foreach (AutoLandPoint point in plan.Points)
            log(FormattableString.Invariant($"{point.Label}: lat={point.Position.LatitudeDegrees:F7}, lon={point.Position.LongitudeDegrees:F7}; absolute={point.AltitudeFeet:F2}ft"));
    }
}
