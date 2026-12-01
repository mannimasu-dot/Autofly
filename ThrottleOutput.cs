using System.Runtime.CompilerServices;
using Microsoft.FlightSimulator.SimConnect;

namespace AutoFly;

/// <summary>
/// Gemeinsame Schubausgabe für Autostart, A/THR und AutoLand. Standard ist das Schreiben der SimVar
/// GENERAL ENG THROTTLE LEVER POSITION; Modelle mit AircraftProfile.ThrottleViaEvent erhalten THROTTLEn_SET.
/// </summary>
internal static class ThrottleOutput
{
    private enum ThrottleEventId : uint { Set1 = 91001, Set2 = 91002, Set3 = 91003, Set4 = 91004, Cut = 91005 }
    private enum ThrottleEventGroup : uint { Highest = 1 }

    private sealed class Mapped;
    private static readonly ConditionalWeakTable<SimConnect, Mapped> MappedConnections = new();

    // Wiederholtes THROTTLE_CUT schaltet beim A310 weiter in den Umkehrschub (gemessen: 5 -> -14 -> -20 % Hebel; auch Set unmittelbar
    // davor hilft nicht). Der Cut wirkt auf alle Motoren und wird deshalb nur gesendet, wenn seit dem letzten Cut wieder ein
    // THROTTLEn_SET ging und der gemessene Hebel deutlich über Leerlauf steht.
    private const double CutMinimumLeverPercent = 12.0;
    private static bool cutSent;
    private static double measuredLeverPercent = double.NaN;

    /// <summary>Meldet die gemessene Hebelposition (Motor 1) für die Cut-Sperre.</summary>
    public static void ReportMeasuredLever(double percent) => measuredLeverPercent = percent;

    public static bool UsesEvents => AircraftProfile.Active.ThrottleViaEvent;

    /// <summary>Sendet den Schub (0..100 %) für einen Motor (0-basiert) per Event.</summary>
    public static void SendEvent(SimConnect connection, int engine, double percent)
    {
        ArgumentNullException.ThrowIfNull(connection);
        if (engine < 0 || engine > 3)
            throw new ArgumentOutOfRangeException(nameof(engine));
        if (!MappedConnections.TryGetValue(connection, out _))
        {
            for (int i = 0; i < 4; i++)
                connection.MapClientEventToSimEvent((ThrottleEventId)(91001 + i), $"THROTTLE{i + 1}_SET");
            connection.MapClientEventToSimEvent(ThrottleEventId.Cut, "THROTTLE_CUT");
            MappedConnections.Add(connection, new Mapped());
        }
        AircraftProfile profile = AircraftProfile.Active;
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
