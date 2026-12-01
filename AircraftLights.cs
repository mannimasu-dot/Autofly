using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.FlightSimulator.SimConnect;

namespace AutoFly;

/// <summary>
/// Schaltet Positions-, Beacon-, Strobe-, Lande- und Instrumentenlicht über die Standard-Events *_SET (0/1).
/// Gemessen an der Longitude: alle fünf Events wirken; Flugzeuge ohne ein Licht ignorieren den Befehl, daher keine Abfrage nötig.
/// Lichter sind nie sicherheitsrelevant: Übertragungsfehler werden nur protokolliert.
/// </summary>
internal static class AircraftLights
{
    private enum LightEventId : uint { Nav = 92001, Beacon = 92002, Strobe = 92003, Landing = 92004, Panel = 92005 }
    private enum LightEventGroup : uint { Highest = 1 }

    private sealed class Mapped;
    private static readonly ConditionalWeakTable<SimConnect, Mapped> MappedConnections = new();

    /// <summary>Start und Landung: Positions-, Beacon-, Strobe-, Lande- und Instrumentenlicht an.</summary>
    public static void TakeoffOrLanding(SimConnect? connection) => Apply(connection, nav: true, beacon: true, strobe: true, landing: true, panel: true);

    /// <summary>Reiseflug nach dem Start: Landelicht aus, Positions-, Beacon-, Strobe- und Instrumentenlicht bleiben an.</summary>
    public static void Cruise(SimConnect? connection) => Apply(connection, nav: true, beacon: true, strobe: true, landing: false, panel: true);

    /// <summary>Nach der Landung: Lande- und Strobelicht aus, Positions-, Beacon- und Instrumentenlicht bleiben an.</summary>
    public static void Landed(SimConnect? connection) => Apply(connection, nav: true, beacon: true, strobe: false, landing: false, panel: true);

    private static void Apply(SimConnect? connection, bool nav, bool beacon, bool strobe, bool landing, bool panel)
    {
        if (connection == null)
            return;
        try
        {
            if (!MappedConnections.TryGetValue(connection, out _))
            {
                connection.MapClientEventToSimEvent(LightEventId.Nav, "NAV_LIGHTS_SET");
                connection.MapClientEventToSimEvent(LightEventId.Beacon, "BEACON_LIGHTS_SET");
                connection.MapClientEventToSimEvent(LightEventId.Strobe, "STROBES_SET");
                connection.MapClientEventToSimEvent(LightEventId.Landing, "LANDING_LIGHTS_SET");
                connection.MapClientEventToSimEvent(LightEventId.Panel, "PANEL_LIGHTS_SET");
                MappedConnections.Add(connection, new Mapped());
            }
            Send(connection, LightEventId.Nav, nav);
            Send(connection, LightEventId.Beacon, beacon);
            Send(connection, LightEventId.Strobe, strobe);
            Send(connection, LightEventId.Landing, landing);
            Send(connection, LightEventId.Panel, panel);
            Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Lichter] Position={nav} Beacon={beacon} Strobe={strobe} Landelicht={landing} Instrumente={panel}");
        }
        catch (Exception ex) when (ex is COMException or InvalidOperationException)
        {
            Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [Lichter] Übertragung fehlgeschlagen: {ex.Message}");
        }
    }

    private static void Send(SimConnect connection, LightEventId eventId, bool on) =>
        connection.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, eventId, on ? 1u : 0u,
            LightEventGroup.Highest, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
}
