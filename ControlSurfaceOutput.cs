using System.Runtime.CompilerServices;
using Microsoft.FlightSimulator.SimConnect;

namespace AutoFly;

internal enum ControlSurface { Elevator, Aileron, Rudder }

/// <summary>
/// Ruderausgabe für Modelle, die das Schreiben von ELEVATOR/AILERON/RUDDER POSITION ignorieren (A310: gemessen wirkungslos).
/// Mit AircraftProfile.ControlSurfacesViaAxisEvents gehen die Stellungen als AXIS_*_SET-Ereignisse hinaus.
/// </summary>
internal static class ControlSurfaceOutput
{
    private enum SurfaceEventId : uint { Elevator = 91101, Aileron = 91102, Rudder = 91103 }
    private enum SurfaceEventGroup : uint { Highest = 1 }

    private sealed class Mapped;
    private static readonly ConditionalWeakTable<SimConnect, Mapped> MappedConnections = new();

    public static bool UsesEvents => AircraftProfile.Active.ControlSurfacesViaAxisEvents;

    /// <summary>Sendet die Stellung (-1..1, Vorzeichen wie die SimVar) als Achsenereignis; false, wenn das Profil die SimVar nutzt.</summary>
    public static bool TrySend(SimConnect connection, ControlSurface surface, double position)
    {
        ArgumentNullException.ThrowIfNull(connection);
        if (!UsesEvents)
            return false;
        if (!MappedConnections.TryGetValue(connection, out _))
        {
            connection.MapClientEventToSimEvent(SurfaceEventId.Elevator, "AXIS_ELEVATOR_SET");
            connection.MapClientEventToSimEvent(SurfaceEventId.Aileron, "AXIS_AILERONS_SET");
            connection.MapClientEventToSimEvent(SurfaceEventId.Rudder, "AXIS_RUDDER_SET");
            MappedConnections.Add(connection, new Mapped());
        }
        SurfaceEventId id = surface switch
        {
            ControlSurface.Elevator => SurfaceEventId.Elevator,
            ControlSurface.Aileron => SurfaceEventId.Aileron,
            _ => SurfaceEventId.Rudder
        };
        // Gemessen (A310): Achsenwert +16383 ergibt die SimVar-Stellung -1.
        double clamped = Math.Clamp(double.IsFinite(position) ? position : 0.0, -1.0, 1.0);
        uint value = unchecked((uint)(int)Math.Round(-clamped * 16383.0));
        connection.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, id, value,
            SurfaceEventGroup.Highest, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        return true;
    }
}
