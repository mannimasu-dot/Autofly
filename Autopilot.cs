using Microsoft.FlightSimulator.SimConnect;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace AutoFly;

/// <summary>
/// Autopilot nach Testvorschrift B: führt das Flugzeug auf Zielhöhe (ALT), Zielkurs (HDG) und Zielgeschwindigkeit (IAS, A/THR)
/// und hält sie. Er kennt nur diese Zielwerte; woher sie stammen (Nutzer, Wegpunktfolge, Auto-Höhe, AutoLand), weiß er nicht.
/// Die Regelung läuft in jedem Simulatorbild über <see cref="AutopilotController"/>.
/// </summary>
public class AutoPilot
{
    public enum EVENT_IDS : uint
    {
        AUTOPILOT_OFF = 1,
        AXIS_ELEV_TRIM_SET = 3,
    }

    private enum DummyGroup : uint { Group0 = 0 }

    private enum WriteDefinitionId : uint
    {
        PitchTrim = 10001,
        Elevator = 15101,
        Aileron = 15102,
    }

    private enum FrameDefinitionId : uint { Frame = 15000 }

    private enum FrameRequestId : uint { Frame = 15000 }

    // Ein Paket bindet Modell- und Messwerte an denselben TITLE (Reihenfolge exakt wie die AddToDataDefinition-Aufrufe).
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
    private struct FrameData
    {
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
        public string Title;
        public double Vs1;
        public double Vc;
        public double ClimbSpeed;
        public double TypicalDescentRate;
        public double EngineCount;
        public double TrimUpLimit;
        public double TrimDownLimit;
        public double OnGround;
        public double Ias;
        public double Tas;
        public double Altitude;
        public double VerticalSpeed;
        public double Pitch;
        public double Bank;
        public double HeadingMagnetic;
        public double Elevator;
        public double Aileron;
        public double ElevatorTrim;
        public double Throttle1;
        public double Throttle2;
        public double Throttle3;
        public double Throttle4;
        public double Rpm;
        public double N1;
        public double Torque;
        public double PitchRate;
        public double RollRate;
        public double AbsoluteTime;
    }

    private static readonly (string Name, string Unit)[] FrameVariables =
    [
        ("DESIGN SPEED VS1", "knots"), ("DESIGN SPEED VC", "knots"), ("DESIGN SPEED CLIMB", "knots"),
        ("TYPICAL DESCENT RATE", "feet per minute"), ("NUMBER OF ENGINES", "number"),
        ("ELEVATOR TRIM UP LIMIT", "radians"), ("ELEVATOR TRIM DOWN LIMIT", "radians"),
        ("SIM ON GROUND", "bool"), ("AIRSPEED INDICATED", "knots"), ("AIRSPEED TRUE", "knots"),
        ("INDICATED ALTITUDE", "feet"), ("VERTICAL SPEED", "feet per minute"),
        ("PLANE PITCH DEGREES", "degrees"), ("PLANE BANK DEGREES", "degrees"),
        ("PLANE HEADING DEGREES MAGNETIC", "degrees"),
        ("ELEVATOR POSITION", "percent over 100"), ("AILERON POSITION", "percent over 100"),
        ("ELEVATOR TRIM POSITION", "radians"),
        ("GENERAL ENG THROTTLE LEVER POSITION:1", "percent"), ("GENERAL ENG THROTTLE LEVER POSITION:2", "percent"),
        ("GENERAL ENG THROTTLE LEVER POSITION:3", "percent"), ("GENERAL ENG THROTTLE LEVER POSITION:4", "percent"),
        ("GENERAL ENG RPM:1", "rpm"), ("TURB ENG N1:1", "percent"), ("ENG TORQUE PERCENT:1", "percent"),
        ("ROTATION VELOCITY BODY X", "degrees per second"), ("ROTATION VELOCITY BODY Z", "degrees per second"),
        ("ABSOLUTE TIME", "seconds")
    ];

    // Stellgrößen werden nach dem Ausschalten einer Achse über diese Zeit auf 0 zurückgeführt statt zu springen.
    private const double SurfaceReleaseSeconds = 1.5;
    private const double TelemetryTimeoutSeconds = 3.0;
    private const double MinimumThrottleChangePercent = 0.05;

    private SimConnect? simconnect;
    private bool definitionsRegistered;
    private bool frameRequested;
    private readonly AutopilotController controller = new();
    private AutopilotSettings? settings;
    private AutopilotModel? settingsModel;
#if DEBUG
    private DateTime typeValuesStampUtc;
    private DateTime nextTypeValuesCheckUtc;
    private AutopilotTypeValues? liveTypeValues;
    private string? liveTypeValuesColumn;
#endif
    private string? frameTitle;
    private DateTime lastFrameUtc;
    private DateTime lastLogUtc;
    private bool telemetryTimeoutLogged;
    private double? elevatorHeld;
    private double? aileronHeld;
    private double? lastThrottleSent;
    private DateTime lastReleaseUtc;

    private bool localAutopilotEnabled;
    private bool altControlEnabled;
    private bool hdgControlEnabled;
    private bool autoThrottleEnabled;

    // ------------------------ Zielwerte (Eingaben des Autopiloten) ------------------------
    public int localTargetAltDeg = 0;
    public int LocalTargetHdgDeg = 0;
    public int LocalTargetSpeedKnots = 0;

    /// <summary>Gibt an, ob eine SimConnect-Verbindung und registrierte Definitionen vorliegen.</summary>
    public bool IsReady => simconnect != null && definitionsRegistered;

    // Aktuelle Sollhöhe in Fuß, solange die Höhenregelung läuft (sonst null).
    public double? ActiveTargetAltitudeFeet => localAutopilotEnabled && altControlEnabled ? localTargetAltDeg : null;

    // Aktueller Sollkurs (magnetisch) bei eingeschalteter Kursregelung (sonst null).
    public int? ActiveTargetHeadingDegrees => localAutopilotEnabled && hdgControlEnabled ? LocalTargetHdgDeg : null;

    // Aktuelle Sollgeschwindigkeit (IAS) bei eingeschalteter Schubregelung (sonst null).
    public int? ActiveTargetSpeedKnots => localAutopilotEnabled && autoThrottleEnabled && LocalTargetSpeedKnots > 0
        ? LocalTargetSpeedKnots : null;

    public AutoPilot(SimConnect? simconnect = null)
    {
        SetSimConnect(simconnect);
    }

    public void SetSimConnect(SimConnect? sc)
    {
        simconnect = sc;
        definitionsRegistered = false;
        frameRequested = false;
        ResetState();
        if (sc == null)
            return;
        try
        {
            sc.MapClientEventToSimEvent(EVENT_IDS.AUTOPILOT_OFF, "AUTOPILOT_OFF");
            sc.MapClientEventToSimEvent(EVENT_IDS.AXIS_ELEV_TRIM_SET, "AXIS_ELEV_TRIM_SET");

            sc.AddToDataDefinition(WriteDefinitionId.PitchTrim, "ELEVATOR TRIM POSITION",
                "radians", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            sc.RegisterDataDefineStruct<double>(WriteDefinitionId.PitchTrim);
            sc.AddToDataDefinition(WriteDefinitionId.Elevator, "ELEVATOR POSITION",
                "percent over 100", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            sc.RegisterDataDefineStruct<double>(WriteDefinitionId.Elevator);
            sc.AddToDataDefinition(WriteDefinitionId.Aileron, "AILERON POSITION",
                "percent over 100", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            sc.RegisterDataDefineStruct<double>(WriteDefinitionId.Aileron);
            for (int engine = 1; engine <= 4; engine++)
            {
                Enum definition = (ThrottleDefinitionId)(10100 + engine);
                sc.AddToDataDefinition(definition, $"GENERAL ENG THROTTLE LEVER POSITION:{engine}",
                    "percent", SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
                sc.RegisterDataDefineStruct<double>(definition);
            }

            sc.AddToDataDefinition(FrameDefinitionId.Frame, "TITLE", null,
                SIMCONNECT_DATATYPE.STRING256, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            foreach ((string name, string unit) in FrameVariables)
                sc.AddToDataDefinition(FrameDefinitionId.Frame, name, unit,
                    SIMCONNECT_DATATYPE.FLOAT64, 0.0f, SimConnect.SIMCONNECT_UNUSED);
            sc.RegisterDataDefineStruct<FrameData>(FrameDefinitionId.Frame);
            definitionsRegistered = true;
            Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] Definitionen angemeldet");
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] Fehler beim Anmelden der Definitionen: {ex.Message}");
        }
    }

    private enum ThrottleDefinitionId : uint { Throttle1 = 10101 }

    // ------------------------ Schalter ------------------------
    public void AutopilotLocalOnOff(bool value)
    {
        if (localAutopilotEnabled != value)
            controller.Release();
        localAutopilotEnabled = value;
        UpdateFrameRequest();
        Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] AP:{value}");
    }

    public void AltOnOff(bool value)
    {
        altControlEnabled = value;
        Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] ALT:{value}");
    }

    public void HdgOnOff(bool value)
    {
        hdgControlEnabled = value;
        Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] HDG:{value}");
    }

    // Schaltet die Schubregelung (A/THR) frei; die Zielgeschwindigkeit steht in LocalTargetSpeedKnots.
    public void AutoThrottleOnOff(bool value)
    {
        autoThrottleEnabled = value;
        lastThrottleSent = null;
        Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] A/THR:{value}");
    }

    /// <summary>Flugzeug-Autopilot des Simulators ausschalten, damit er nicht gegen den lokalen Autopiloten arbeitet.</summary>
    public void DisablePlaneAutopilot()
    {
        if (simconnect == null) return;
        simconnect.TransmitClientEvent(
            SimConnect.SIMCONNECT_OBJECT_ID_USER,
            EVENT_IDS.AUTOPILOT_OFF,
            0u,
            DummyGroup.Group0,
            SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] Flugzeug AUTOPILOT OFF angefordert");
    }

    /// <summary>Nach einer Positionsänderung die Reglerzustände verwerfen.</summary>
    internal void ResetAfterRelocation() => ResetState();

    private void ResetState()
    {
        controller.Release();
        elevatorHeld = null;
        aileronHeld = null;
        lastThrottleSent = null;
    }

    private void UpdateFrameRequest()
    {
        if (simconnect is not { } connection || !definitionsRegistered)
            return;
        bool wanted = localAutopilotEnabled || HasHeldSurface;
        if (wanted == frameRequested)
            return;
        try
        {
            connection.RequestDataOnSimObject(FrameRequestId.Frame, FrameDefinitionId.Frame,
                SimConnect.SIMCONNECT_OBJECT_ID_USER,
                wanted ? SIMCONNECT_PERIOD.SIM_FRAME : SIMCONNECT_PERIOD.NEVER,
                SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0u, 0u, 0u);
            frameRequested = wanted;
            lastFrameUtc = DateTime.UtcNow;
            telemetryTimeoutLogged = false;
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] Telemetrieanfrage fehlgeschlagen: {ex.Message}");
        }
    }

    /// <summary>Meldet fehlende Telemetrie bei eingeschaltetem Autopiloten (einmal je Ausfall); vom Zeitgeber aufzurufen.</summary>
    public void CheckTelemetry()
    {
        if (!frameRequested || telemetryTimeoutLogged ||
            (DateTime.UtcNow - lastFrameUtc).TotalSeconds < TelemetryTimeoutSeconds)
            return;
        telemetryTimeoutLogged = true;
        Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] Keine Telemetrie seit {TelemetryTimeoutSeconds:F0} s; Regelung ruht.");
    }

    /// <summary>
    /// Verarbeitet ein Telemetriepaket des Autopiloten. Liefert false, wenn das Paket nicht dem Autopiloten gehört.
    /// <paramref name="suspended"/>: Autostart, Versetzen o. ä. führen das Flugzeug; der Autopilot gibt alle Achsen frei.
    /// </summary>
    public bool TryReceive(SIMCONNECT_RECV_SIMOBJECT_DATA data, bool suspended)
    {
        if (data.dwRequestID != (uint)FrameRequestId.Frame)
            return false;
        if (data.dwData is not { Length: 1 } || data.dwData[0] is not FrameData frame)
            return true;
        try
        {
            Process(frame, suspended);
        }
        catch (Exception ex) when (ex is COMException or InvalidOperationException)
        {
            ResetState();
            Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] Fehler in der Regelung: {ex.Message}");
        }
        return true;
    }

    private void Process(FrameData f, bool suspended)
    {
        if (simconnect is not { } connection)
            return;
        DateTime now = DateTime.UtcNow;
        lastFrameUtc = now;
        telemetryTimeoutLogged = false;
        if (!string.Equals(f.Title, frameTitle, StringComparison.Ordinal))
        {
            frameTitle = f.Title;
            AircraftProfile.SetActiveTitle(f.Title);
            settings = null;
            ResetState();
        }
        AircraftProfile profile = AircraftProfile.Active;
#if DEBUG
        ReloadTypeValues(profile, now);
        AutopilotTypeValues? typeValues = liveTypeValues is not null && liveTypeValuesColumn == profile.Speeds?.Column
            ? liveTypeValues : profile.Speeds?.Autopilot;
#else
        AutopilotTypeValues? typeValues = profile.Speeds?.Autopilot;
#endif
        AutopilotModel model = new(f.Vs1, f.Vc, f.ClimbSpeed, f.TypicalDescentRate,
            profile.Speeds?.VnoKnots ?? 0.0, profile.Speeds?.VneKnots ?? 0.0,
            profile.AutostartTypeValues?.MaximumRpm ?? 0.0);
        if (settings is null || settingsModel != model)
        {
            settings = AutopilotSettings.Resolve(typeValues, model);
            settingsModel = model;
            Debug.WriteLine(FormattableString.Invariant(
                $"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] Typwerte {(settings.Large ? "Groß" : "Klein")}: Bank {settings.MaxBankDegrees:F0}°, Nick {settings.PitchMinDegrees:F0}…{settings.PitchMaxDegrees:F0}°, Vz {settings.ClimbVerticalSpeedFpm:F0}/{settings.DescentVerticalSpeedFpm:F0} ft/min, IAS {settings.MinimumSpeedKnots:F0}…{settings.MaximumTargetSpeedKnots:F0} kt"));
        }
        if (autoThrottleEnabled && LocalTargetSpeedKnots <= 0 && f.Ias > 0.0)
            LocalTargetSpeedKnots = (int)Math.Round(f.Ias);

        double trimLimit = f.TrimUpLimit > 0.0 && f.TrimDownLimit != 0.0
            ? Math.Min(f.TrimUpLimit, Math.Abs(f.TrimDownLimit)) : 0.0;
        // Simulatorzeit statt Empfangszeit: unabhängig von UI-Verzögerungen und Simulationsrate.
        DateTime sampleTime = f.AbsoluteTime > 0.0 && f.AbsoluteTime < 3.0e11
            ? new DateTime((long)(f.AbsoluteTime * TimeSpan.TicksPerSecond), DateTimeKind.Utc) : now;
        AutopilotInput input = new(sampleTime, f.Ias, f.Tas, f.Altitude, f.VerticalSpeed,
            -f.Pitch, -f.Bank, f.HeadingMagnetic, f.Elevator, f.Aileron, f.ElevatorTrim, trimLimit,
            f.Throttle1, f.Rpm, f.N1, f.Torque, f.OnGround > 0.5, double.NaN, -f.RollRate);
        AutopilotTargets targets = new(Math.Min(localTargetAltDeg, settings.ServiceCeilingFeet),
            LocalTargetHdgDeg, LocalTargetSpeedKnots);
        AutopilotModes modes = suspended
            ? new(false, false, false, false)
            : new(localAutopilotEnabled, altControlEnabled, hdgControlEnabled, autoThrottleEnabled);
        AutopilotOutput output = controller.Update(input, targets, modes, settings);
        if (!output.IsNewSample)
        {
            if (input.OnGround)
            {
                elevatorHeld = null;
                aileronHeld = null;
            }
            return;
        }
        Apply(connection, output, (int)Math.Clamp(Math.Round(f.EngineCount), 1, 4), now);
        Log(f, output, now);
        if (!localAutopilotEnabled && !HasHeldSurface)
            UpdateFrameRequest();
    }

    private bool HasHeldSurface => elevatorHeld.HasValue || aileronHeld.HasValue;

#if DEBUG
    // Entwicklungshilfe (nur Debug): Ändert sich aircraft-speeds.json neben der EXE, werden die Autopilot-Typwerte im Flug neu gelesen.
    private void ReloadTypeValues(AircraftProfile profile, DateTime now)
    {
        if (now < nextTypeValuesCheckUtc || profile.Speeds is not { } speeds)
            return;
        nextTypeValuesCheckUtc = now.AddSeconds(1);
        DateTime stamp = File.GetLastWriteTimeUtc(Path.Combine(AppContext.BaseDirectory, AircraftSpeedTable.FileName));
        if (typeValuesStampUtc == default)
            typeValuesStampUtc = stamp;
        if (stamp == typeValuesStampUtc || AircraftConfiguration.Current.TryReadBundledSpeeds() is not { } table)
            return;
        typeValuesStampUtc = stamp;
        if (table.FirstOrDefault(s => s.Column == speeds.Column)?.Autopilot is not { } values)
            return;
        liveTypeValues = values;
        liveTypeValuesColumn = speeds.Column;
        settings = null;
        Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Autopilot] Typwerte aus {AircraftSpeedTable.FileName} neu gelesen");
    }
#endif

    private void Apply(SimConnect connection, AutopilotOutput output, int engines, DateTime now)
    {
        double releaseDt = lastReleaseUtc == default ? 0.03 : Math.Clamp((now - lastReleaseUtc).TotalSeconds, 0.005, 0.2);
        lastReleaseUtc = now;
        WriteSurface(connection, ControlSurface.Elevator, WriteDefinitionId.Elevator, output.ElevatorPosition, ref elevatorHeld, releaseDt);
        WriteSurface(connection, ControlSurface.Aileron, WriteDefinitionId.Aileron, output.AileronPosition, ref aileronHeld, releaseDt);
        if (output.ElevatorTrimRadians is double trim)
            WriteTrim(connection, trim);
        if (output.ThrottlePercent is double throttle)
            WriteThrottle(connection, throttle, engines);
        else
            lastThrottleSent = null;
    }

    // Ein Achsenbefehl je Bild; nach dem Freigeben läuft die Stellung in SurfaceReleaseSeconds auf 0.
    private static void WriteSurface(SimConnect connection, ControlSurface surface, WriteDefinitionId definition,
        double? commanded, ref double? held, double dt)
    {
        double? value = commanded;
        if (value is null && held is double previous)
        {
            double next = previous * Math.Max(0.0, 1.0 - dt / SurfaceReleaseSeconds);
            value = Math.Abs(next) < 0.005 ? 0.0 : next;
            held = Math.Abs(next) < 0.005 ? null : next;
        }
        else if (value is double commandedValue)
            held = commandedValue;
        if (value is not double position)
            return;
        if (!ControlSurfaceOutput.TrySend(connection, surface, position))
            connection.SetDataOnSimObject(definition, SimConnect.SIMCONNECT_OBJECT_ID_USER,
                SIMCONNECT_DATA_SET_FLAG.DEFAULT, Math.Clamp(position, -1.0, 1.0));
    }

    private static void WriteTrim(SimConnect connection, double trimRadians)
    {
        double axisFullScale = AircraftProfile.Active.PitchTrimAxisFullScaleRadians;
        if (axisFullScale > 0.0)
        {
            int axis = (int)Math.Round(Math.Clamp(trimRadians / axisFullScale, -1.0, 1.0) * 16383.0);
            connection.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, EVENT_IDS.AXIS_ELEV_TRIM_SET,
                unchecked((uint)axis), DummyGroup.Group0, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        }
        else
            connection.SetDataOnSimObject(WriteDefinitionId.PitchTrim, SimConnect.SIMCONNECT_OBJECT_ID_USER,
                SIMCONNECT_DATA_SET_FLAG.DEFAULT, trimRadians);
    }

    private void WriteThrottle(SimConnect connection, double percent, int engines)
    {
        bool stream = ThrottleOutput.UsesAxisStream;
        if (!stream && lastThrottleSent is double last && Math.Abs(last - percent) < MinimumThrottleChangePercent)
            return;
        lastThrottleSent = percent;
        for (int engine = 0; engine < engines; engine++)
        {
            if (ThrottleOutput.UsesEvents)
                ThrottleOutput.SendEvent(connection, engine, percent);
            else
                connection.SetDataOnSimObject((ThrottleDefinitionId)(10101 + engine),
                    SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, percent);
        }
    }

    private void Log(FrameData f, AutopilotOutput output, DateTime now)
    {
        if ((now - lastLogUtc).TotalSeconds < 1.0 || !output.IsNewSample)
            return;
        lastLogUtc = now;
        Debug.WriteLine(FormattableString.Invariant(
            $"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [AP-Diag] {output.VerticalMode} alt={f.Altitude:F0} ziel={localTargetAltDeg} vs={f.VerticalSpeed:F0}/{output.TargetVerticalSpeedFpm:F0} hdg={f.HeadingMagnetic:F0} ziel={LocalTargetHdgDeg} bank={-f.Bank:F1}/{output.TargetBankDegrees:F1} nick={-f.Pitch:F1}/{output.TargetNoseUpDegrees:F1} ias={f.Ias:F0}/{output.TargetSpeedKnots:F0} elev={output.ElevatorPosition:F3} quer={output.AileronPosition:F3} schub={output.ThrottlePercent:F1} trim={output.ElevatorTrimRadians:F4} rpm={f.Rpm:F0} q={f.PitchRate:F1} p={f.RollRate:F1}"));
    }
}
