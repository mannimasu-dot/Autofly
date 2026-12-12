using System.Runtime.CompilerServices;
using Microsoft.FlightSimulator.SimConnect;

namespace AutoFly;

/// <summary>
/// Gemeinsame Schubausgabe für Autostart, A/THR und AutoLand. Standard ist das Schreiben der SimVar
/// GENERAL ENG THROTTLE LEVER POSITION; Profile können stattdessen motorbezogene Events wählen.
/// </summary>
internal static class ThrottleOutput
{
    private enum ThrottleEventId : uint { Set1 = 91001, Set2 = 91002, Set3 = 91003, Set4 = 91004, Cut = 91005 }
    private enum ExtendedThrottleEventId : uint { Set1 = 91011, Set2 = 91012, Set3 = 91013, Set4 = 91014 }
    private enum StreamThrottleEventId : uint { AxisSet = 91021, SpoilersSet = 91022 }
    private enum ThrottleEventGroup : uint { Highest = 1 }

    private sealed class Mapped;
    private static readonly ConditionalWeakTable<SimConnect, Mapped> MappedConnections = [];
    private static readonly ConditionalWeakTable<SimConnect, Mapped> MappedExtendedConnections = [];

    // Achsenstrom (A320neo): AXIS_THROTTLE_SET wirkt nur, solange regelmäßig gesendet wird; ohne Strom fällt der Hebel binnen ca. 2 s auf
    // die Raste (ca. 80 %) zurück. Gemessen: Achse -16383..16383 entspricht annähernd linear Hebel 4..99 %, Stellzeit ca. 1 s.
    // Der Haltetimer wiederholt den letzten Befehl, solange innerhalb von StreamHoldMilliseconds ein neuer Sendeaufruf kam.
    // Gemessen (A320neo): Der Hebel fällt zwischen zwei Befehlen mit ca. 17 %/s zurück (Sägezahn 3-8 % bei 10 Hz); 30 ms hält die Lücke unter 0,6 %.
    private const int StreamPeriodMilliseconds = 30;
    private const long StreamHoldMilliseconds = 3000;
    private static readonly Lock StreamLock = new();
    private static SimConnect? streamConnection;
    private static int streamAxis;
    private static long streamStamp;
    private static Thread? streamThread;
    private static long spoilerHoldStamp = long.MinValue / 2;
    private const long SpoilerHoldMilliseconds = 1000;

    // A320neo-Autostart: Der Simulator fährt die Bremsklappen im Startlauf aus und ignoriert ein gelegentliches SPOILERS_SET 0.
    // Solange der Autostart dies aufruft, sendet der Stromthread SPOILERS_SET 0 im 30-ms-Takt mit.
    internal static void HoldSpoilersRetracted()
    {
        Volatile.Write(ref spoilerHoldStamp, Environment.TickCount64);
        lock (StreamLock)
            streamThread ??= StartStreamThread();
    }

    // Wiederholtes THROTTLE_CUT schaltet bei manchen Airlinern weiter in den Umkehrschub (gemessen: 5 -> -14 -> -20 % Hebel; auch Set unmittelbar
    // davor hilft nicht). Der Cut wirkt auf alle Motoren und wird deshalb nur gesendet, wenn seit dem letzten Cut wieder ein
    // THROTTLEn_SET ging und der gemessene Hebel deutlich über Leerlauf steht.
    private const double CutMinimumLeverPercent = 12.0;
    private static bool cutSent;
    private static double measuredLeverPercent = double.NaN;

    /// <summary>Meldet die gemessene Hebelposition (Motor 1) für die Cut-Sperre.</summary>
    public static void ReportMeasuredLever(double percent) => measuredLeverPercent = percent;

    public static bool UsesEvents => EventPattern(AircraftProfile.Active) is not null;

    /// <summary>Schub nur per Dauerstrom: Aufrufer sollen den Befehl in jedem Zyklus erneuern, auch unverändert.</summary>
    public static bool UsesAxisStream => AircraftProfile.Active.ThrottleViaAxisStream;

    public static string? EventPattern(AircraftProfile profile) =>
        profile.ThrottleViaAxisStream ? "AXIS_THROTTLE_SET" : profile.ThrottleViaExtendedAxis ? "THROTTLEn_AXIS_SET_EX1" :
        profile.ThrottleViaEvent ? "THROTTLEn_SET" : null;

    /// <summary>Sendet den Schub (0..100 %) für einen Motor (0-basiert) per Event.</summary>
    public static void SendEvent(SimConnect connection, int engine, double percent)
    {
        ArgumentNullException.ThrowIfNull(connection);
        if (engine < 0 || engine > 3)
            throw new ArgumentOutOfRangeException(nameof(engine));
        AircraftProfile profile = AircraftProfile.Active;
        string? eventPattern = EventPattern(profile);
        if (eventPattern == "AXIS_THROTTLE_SET")
        {
            SendAxisStream(connection, engine, percent, profile);
            return;
        }
        if (eventPattern == "THROTTLEn_AXIS_SET_EX1")
        {
            if (profile.ThrottleEventCurveLevers is not { Length: > 1 } levers ||
                profile.ThrottleEventCurveValues is not { } axis || axis.Length != levers.Length)
                throw new InvalidOperationException("Für die erweiterte Schubachse fehlt die Hebelkennlinie.");
            MappedExtendedConnections.GetValue(connection, sc =>
            {
                for (int i = 0; i < 4; i++)
                    sc.MapClientEventToSimEvent((ExtendedThrottleEventId)(91011 + i), $"THROTTLE{i + 1}_AXIS_SET_EX1");
                return new Mapped();
            });
            double lever = Math.Clamp(double.IsFinite(percent) ? percent : 0.0, 0.0, 100.0);
            int command = (int)Math.Round(InterpolateCurve(levers, axis, lever));
            connection.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (ExtendedThrottleEventId)(91011 + engine),
                unchecked((uint)command), ThrottleEventGroup.Highest, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            return;
        }
        if (!MappedConnections.TryGetValue(connection, out _))
        {
            for (int i = 0; i < 4; i++)
                connection.MapClientEventToSimEvent((ThrottleEventId)(91001 + i), $"THROTTLE{i + 1}_SET");
            connection.MapClientEventToSimEvent(ThrottleEventId.Cut, "THROTTLE_CUT");
            MappedConnections.Add(connection, new Mapped());
        }
        if (profile.ThrottleEventCurveValues is { Length: > 1 } curveValues && profile.ThrottleEventCurveLevers is { } curveLevers &&
            curveLevers.Length == curveValues.Length)
        {
            double lever = Math.Clamp(double.IsFinite(percent) ? percent : 0.0, 0.0, 100.0);
            if (lever < profile.ThrottleEventCutBelowPercent)
            {
                if (!cutSent && measuredLeverPercent > CutMinimumLeverPercent)
                {
                    connection.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, ThrottleEventId.Cut, 0,
                        ThrottleEventGroup.Highest, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
                    cutSent = true;
                }
                return;
            }
            cutSent = false;
            uint curveCommand = (uint)Math.Round(Math.Clamp(InterpolateCurve(curveLevers, curveValues, lever), 0.0, 100.0) / 100.0 * 16383.0);
            connection.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (ThrottleEventId)(91001 + engine),
                curveCommand, ThrottleEventGroup.Highest, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            return;
        }
        // Gemessen: THROTTLEn_SET stellt den Hebel auf nur ~96 % des Sollwerts (Vision Jet, Longitude 92,7 %; Profilwert). Ohne
        // Ausgleich erreicht die Istwert-Rückführung (gemessen + Delta) bei ~26 % einen Gleichgewichtspunkt und der Schub steigt
        // nicht weiter.
        double leverGain = Math.Clamp(profile.ThrottleEventLeverGain, 0.5, 1.0);
        double target = Math.Clamp(double.IsFinite(percent) ? percent : 0.0, 0.0, 100.0);
        // Oberhalb 90 % läuft die Korrektur gegen 1 aus: sonst ergäbe jeder Sollwert ab 96 % den Hebelwert 100 %, und eine
        // Schubrücknahme aus Vollschub um wenige Punkte bliebe wirkungslos (Jet blieb im Steigflug bei 100 % bis VMO).
        double gain = leverGain + (1.0 - leverGain) * Math.Clamp((target - 90.0) / 10.0, 0.0, 1.0);
        uint value = (uint)Math.Round(Math.Min(100.0, target / gain) / 100.0 * 16383.0);
        connection.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (ThrottleEventId)(91001 + engine),
            value, ThrottleEventGroup.Highest, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
    }

    private static void SendAxisStream(SimConnect connection, int engine, double percent, AircraftProfile profile)
    {
        // Alle Motoren teilen sich die Achse; nur der Befehl von Motor 1 zählt, die anderen halten den Strom aktiv.
        lock (StreamLock)
        {
            streamStamp = Environment.TickCount64;
            if (engine == 0 || !ReferenceEquals(streamConnection, connection))
            {
                double lever = Math.Clamp(double.IsFinite(percent) ? percent : 0.0, 0.0, 100.0);
                streamAxis = lever < profile.ThrottleEventCutBelowPercent
                    ? -16383
                    : (int)Math.Round(lever / 100.0 * 32766.0 - 16383.0);
                streamConnection = connection;
            }
            streamThread ??= StartStreamThread();
        }
    }

    private static Thread StartStreamThread()
    {
        var thread = new Thread(StreamLoop) { IsBackground = true, Name = "AutoFly-ThrottleStream" };
        thread.Start();
        return thread;
    }

    // Eigene Verbindung, die nur dieser Thread benutzt: Der verwaltete SimConnect-Client ist nicht thread-sicher, und auf dem UI-Thread
    // kamen die 30-ms-Befehle unregelmäßig an (Hebel fiel zwischen den Befehlen zurück, der Regler pendelte).
    private static void StreamLoop()
    {
        var signal = new AutoResetEvent(false);
        SimConnect? client = null;
        var clock = System.Diagnostics.Stopwatch.StartNew();
        long nextSend = 0;
        long nextConnect = 0;
        while (true)
        {
            long now = clock.ElapsedMilliseconds;
            signal.WaitOne((int)Math.Clamp(nextSend - now, 1, StreamPeriodMilliseconds));
            now = clock.ElapsedMilliseconds;
            if (client is null)
            {
                if (now < nextConnect)
                    continue;
                nextConnect = now + 1000;
                try
                {
                    client = new SimConnect("AutoflyThrottle", IntPtr.Zero, 0, signal, 0);
                    client.MapClientEventToSimEvent(StreamThrottleEventId.AxisSet, "AXIS_THROTTLE_SET");
                    client.MapClientEventToSimEvent(StreamThrottleEventId.SpoilersSet, "SPOILERS_SET");
                }
                catch (Exception ex) when (ex is System.Runtime.InteropServices.COMException or InvalidOperationException or ObjectDisposedException)
                {
                    client?.Dispose();
                    client = null;
                    continue;
                }
            }
            try
            {
                client.ReceiveMessage();
                if (now < nextSend)
                    continue;
                nextSend = now + StreamPeriodMilliseconds;
                if (Environment.TickCount64 - Volatile.Read(ref spoilerHoldStamp) <= SpoilerHoldMilliseconds)
                    client.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, StreamThrottleEventId.SpoilersSet,
                        0u, ThrottleEventGroup.Highest, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
                int axis;
                lock (StreamLock)
                {
                    if (streamConnection is null)
                        continue;
                    if (Environment.TickCount64 - streamStamp > StreamHoldMilliseconds)
                    {
                        streamConnection = null;
                        continue;
                    }
                    axis = streamAxis;
                }
                client.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, StreamThrottleEventId.AxisSet,
                    unchecked((uint)axis), ThrottleEventGroup.Highest, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            }
            catch (Exception ex) when (ex is System.Runtime.InteropServices.COMException or InvalidOperationException or ObjectDisposedException)
            {
                client.Dispose();
                client = null;
                nextConnect = clock.ElapsedMilliseconds + 1000;
            }
        }
    }

    /// <summary>Stückweise lineare Umkehrung: Hebelposition (xs, aufsteigend) -> Ereigniswert (ys); außerhalb wird begrenzt.</summary>
    internal static double InterpolateCurve(double[] xs, double[] ys, double x)
    {
        if (x <= xs[0])
            return ys[0];
        for (int i = 1; i < xs.Length; i++)
        {
            if (x <= xs[i])
                return ys[i - 1] + (ys[i] - ys[i - 1]) * (x - xs[i - 1]) / (xs[i] - xs[i - 1]);
        }
        return ys[^1];
    }
}
