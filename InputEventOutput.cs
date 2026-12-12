using System.Diagnostics;
using System.Runtime.CompilerServices;
using Microsoft.FlightSimulator.SimConnect;

namespace AutoFly;

/// <summary>
/// MSFS-Eingabeereignisse (Input Events) für Modelle, deren Klappen, Fahrwerk und Parkbremse nicht auf die
/// Standard-Events reagieren (z. B. Vision Jet: SF50_HANDLING_FLAP_SELECTOR, SF50_HANDLING_LANDING_GEAR_LEVER,
/// SF50_HANDLING_PARKING_BRAKE). Die Hashwerte werden je Verbindung und Flugzeug per EnumerateInputEvents ermittelt.
/// </summary>
internal static class InputEventOutput
{
    private enum InputEventRequestId : uint { Enumerate = 93001 }

    private sealed class State
    {
        public readonly Dictionary<string, ulong> Hashes = [with(StringComparer.Ordinal)];
        public readonly object Sync = new();
        public long LastRequestTick = -10000;
    }

    private static readonly ConditionalWeakTable<SimConnect, State> States = [];

    private static State Attach(SimConnect connection)
    {
        if (States.TryGetValue(connection, out State? existing))
            return existing;
        State state = new();
        connection.OnRecvEnumerateInputEvents += (_, data) =>
        {
            lock (state.Sync)
            {
                foreach (object entry in data.rgData ?? [])
                    if (entry is SIMCONNECT_INPUT_EVENT_DESCRIPTOR descriptor && !string.IsNullOrEmpty(descriptor.Name))
                        state.Hashes[descriptor.Name] = descriptor.Hash;
                Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [InputEvent] {data.rgData?.Length ?? 0} Eingabeereignisse empfangen, gesamt {state.Hashes.Count}");
            }
        };
        States.Add(connection, state);
        return state;
    }

    /// <summary>Fordert die Eingabeereignisse des aktuellen Flugzeugs an (nach Titelwechsel erneut aufrufen).</summary>
    public static void Refresh(SimConnect connection)
    {
        ArgumentNullException.ThrowIfNull(connection);
        State state = Attach(connection);
        lock (state.Sync)
        {
            // Antwort abwarten, statt bei jedem Telemetriepaket neu anzufragen.
            if (Environment.TickCount64 - state.LastRequestTick < 2000)
                return;
            state.LastRequestTick = Environment.TickCount64;
        }
        Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - [InputEvent] Eingabeereignisse angefordert");
        connection.EnumerateInputEvents(InputEventRequestId.Enumerate);
    }

    /// <summary>Setzt ein Eingabeereignis; false, solange der Hashwert noch nicht bekannt ist.</summary>
    public static bool TrySet(SimConnect connection, string name, double value)
    {
        ArgumentNullException.ThrowIfNull(connection);
        State state = Attach(connection);
        ulong hash;
        lock (state.Sync)
            if (!state.Hashes.TryGetValue(name, out hash))
                return false;
        connection.SetInputEvent(hash, value);
        return true;
    }

    /// <summary>Wie TrySet, protokolliert aber einmalig einen fehlenden Hashwert und wirft nicht.</summary>
    public static bool IsKnown(SimConnect connection, string name)
    {
        State state = Attach(connection);
        lock (state.Sync)
            return state.Hashes.ContainsKey(name);
    }
}
