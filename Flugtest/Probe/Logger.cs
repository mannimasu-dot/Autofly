using Microsoft.FlightSimulator.SimConnect;
using System.Diagnostics;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;
using System.Text;

enum DEF { Read = 1, Write = 2 }
enum REQ { Read = 1 }
enum EVT { Dummy = 1, AutoStart = 2 }

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
struct S
{
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string title;
    public double lat, lon, alt, agl, ias, gs, hdgMag, hdgTrue, vs, pitch, bank, onGround, ap, thr, comb,
        elev, elevTrim, ail, ailTrim, rud, brkL, brkR, flaps, gndalt, turn, gforce, windSpd, windDir, windX, rudTrim, rudPedal, accX, steer, rpm, engType, thr2, rpm2, nEng, gear, aoa, n1, n1Second,
        simSeconds, gearCenter, gearLeft, gearRight, spoilers, windY;
}

[StructLayout(LayoutKind.Sequential, CharSet = CharSet.Ansi, Pack = 1)]
struct M
{
    [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)] public string title;
    public double vr, vy, vc, vs0, vs1, wkg, wing, eng, tup, tdn, mgw, fl;
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
struct G
{
    public double agl, aglm, cg, og;
}

class P
{
    static int Pause(string mode)
    {
        if (mode is not ("on" or "off" or "read"))
        {
            Console.Error.WriteLine("Usage: pause on|off|read");
            return 2;
        }
        using var ev = new AutoResetEvent(false);
        using SimConnect sc = new("afpause", IntPtr.Zero, 0, ev, 0);
        const EVT stateEvent = (EVT)961, setEvent = (EVT)962;
        bool? paused = null;
        sc.OnRecvEvent += (_, data) =>
        {
            if (data.uEventID == (uint)stateEvent)
                paused = data.dwData != 0;
        };
        sc.SubscribeToSystemEvent(stateEvent, "Pause");
        bool WaitForState(Func<bool, bool> matches)
        {
            var timeout = Stopwatch.StartNew();
            while (timeout.Elapsed < TimeSpan.FromSeconds(4))
            {
                if (paused is bool value && matches(value)) return true;
                if (ev.WaitOne(100)) sc.ReceiveMessage();
            }
            return paused is bool final && matches(final);
        }
        if (WaitForState(_ => true))
        {
            bool desired = mode == "on";
            if (mode == "read" || paused == desired)
            {
                Console.WriteLine(paused == true ? "pause=1" : "pause=0");
                return 0;
            }
            sc.MapClientEventToSimEvent(setEvent, "PAUSE_SET");
            sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, setEvent, desired ? 1u : 0u,
                EVT.Dummy, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            if (WaitForState(value => value == desired))
            {
                Console.WriteLine(desired ? "pause=1" : "pause=0");
                return 0;
            }
        }
        Console.Error.WriteLine("Simulator pause state not confirmed");
        return 1;
    }

    static void GroundHeights()
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afgh", IntPtr.Zero, 0, ev, 0);
        bool got = false;
        sc.OnRecvSimobjectData += (s, d) =>
        {
            var g = (G)d.dwData[0];
            Console.WriteLine($"AGL={g.agl:F2} AGL-MINUS-CG={g.aglm:F2} STATIC-CG-TO-GROUND={g.cg:F2} onGround={g.og}");
            got = true;
        };
        foreach (var (n, u) in new[] { ("PLANE ALT ABOVE GROUND", "feet"), ("PLANE ALT ABOVE GROUND MINUS CG", "feet"), ("STATIC CG TO GROUND", "feet"), ("SIM ON GROUND", "bool") })
            sc.AddToDataDefinition(DEF.Write, n, u, SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<G>(DEF.Write);
        sc.RequestDataOnSimObject(REQ.Read, DEF.Write, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.ONCE, 0, 0, 0, 0);
        for (int i = 0; i < 20 && !got; i++)
            if (ev.WaitOne(300)) sc.ReceiveMessage();
    }
    static void Model()
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afmodel", IntPtr.Zero, 0, ev, 0);
        bool got = false;
        sc.OnRecvSimobjectData += (s, d) =>
        {
            var m = (M)d.dwData[0];
            Console.WriteLine($"{m.title}\nVr={m.vr} Vy={m.vy} Vc={m.vc} Vs0={m.vs0} Vs1={m.vs1} weightKg={m.wkg} wingArea={m.wing} engines={m.eng} trimUp={m.tup} trimDown={m.tdn} maxGross={m.mgw} flapsCount={m.fl}");
            got = true;
        };
        sc.AddToDataDefinition(DEF.Write, "TITLE", null, SIMCONNECT_DATATYPE.STRING256, 0, SimConnect.SIMCONNECT_UNUSED);
        foreach (var (n, u) in new[] { ("DESIGN SPEED MIN ROTATION", "knots"), ("DESIGN SPEED CLIMB", "knots"), ("DESIGN SPEED VC", "knots"), ("DESIGN SPEED VS0", "knots"), ("DESIGN SPEED VS1", "knots"), ("TOTAL WEIGHT", "kilograms"), ("WING AREA", "square feet"), ("NUMBER OF ENGINES", "number"), ("ELEVATOR TRIM UP LIMIT", "degrees"), ("ELEVATOR TRIM DOWN LIMIT", "degrees"), ("MAX GROSS WEIGHT", "kilograms"), ("FLAPS NUM HANDLE POSITIONS", "number") })
            sc.AddToDataDefinition(DEF.Write, n, u, SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<M>(DEF.Write);
        sc.RequestDataOnSimObject(REQ.Read, DEF.Write, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.ONCE, 0, 0, 0, 0);
        for (int i = 0; i < 20 && !got; i++)
            if (ev.WaitOne(300)) sc.ReceiveMessage();
    }
    static void DbgCapture(string path, CancellationToken ct)
    {
        try
        {
            using var ack = new EventWaitHandle(false, EventResetMode.AutoReset, "DBWIN_BUFFER_READY", out _);
            using var ready = new EventWaitHandle(false, EventResetMode.AutoReset, "DBWIN_DATA_READY", out _);
            using var mmf = MemoryMappedFile.CreateOrOpen("DBWIN_BUFFER", 4096);
            using var view = mmf.CreateViewAccessor();
            using var w = new StreamWriter(path, false) { AutoFlush = true };
            var buf = new byte[4092];
            while (!ct.IsCancellationRequested)
            {
                ack.Set();
                if (!ready.WaitOne(300)) continue;
                int pid = view.ReadInt32(0);
                view.ReadArray(4, buf, 0, buf.Length);
                int n = Array.IndexOf(buf, (byte)0); if (n < 0) n = buf.Length;
                w.WriteLine($"{DateTime.Now:HH:mm:ss.fff} [{pid}] {Encoding.Default.GetString(buf, 0, n).TrimEnd()}");
            }
        }
        catch (Exception e) { Console.WriteLine("dbg capture failed " + e.Message); }
    }
    static void EngineStart()
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afengine", IntPtr.Zero, 0, ev, 0);
        int next = 100;
        void SetD(string name, string unit, double val)
        {
            int id = next++;
            sc.AddToDataDefinition((DEF)id, name, unit, SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
            sc.RegisterDataDefineStruct<double>((DEF)id);
            sc.SetDataOnSimObject((DEF)id, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, val);
        }
        void Ev(int id, string name, uint data)
        {
            sc.MapClientEventToSimEvent((EVT)id, name);
            sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)id, data, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        }
        SetD("FUELSYSTEM TANK LEVEL:1", "percent over 100", 0.8);
        SetD("FUELSYSTEM TANK LEVEL:2", "percent over 100", 0.8);
        SetD("ELECTRICAL MASTER BATTERY", "bool", 1);
        SetD("GENERAL ENG MIXTURE LEVER POSITION:1", "percent", 100);
        SetD("GENERAL ENG PROPELLER LEVER POSITION:1", "percent", 100);
        Thread.Sleep(500);
        Ev(213, "FUEL_SELECTOR_ALL", 0);
        Ev(214, "MIXTURE_RICH", 0);
        Ev(215, "PROP_PITCH_HI", 0);
        Ev(210, "MAGNETO_BOTH", 0);
        Ev(211, "ENGINE_AUTO_START", 0);
        Thread.Sleep(8000);
        Ev(212, "SET_STARTER1_HELD", 1);
        Thread.Sleep(6000);
        Ev(212, "SET_STARTER1_HELD", 0);
        Thread.Sleep(3000);
        Console.WriteLine("engine start sent");
    }
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct JetData { public double lever, n1, park, gs, comb, brkL, ias; }
    static void Jet(string mode, double val)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afjet", IntPtr.Zero, 0, ev, 0);
        string[] names = { "GENERAL ENG THROTTLE LEVER POSITION:1", "TURB ENG N1:1", "BRAKE PARKING POSITION", "GROUND VELOCITY", "GENERAL ENG COMBUSTION:1", "BRAKE LEFT POSITION", "AIRSPEED INDICATED" };
        string[] units = { "percent", "percent", "bool", "knots", "bool", "position", "knots" };
        for (int i = 0; i < names.Length; i++)
            sc.AddToDataDefinition((DEF)500, names[i], units[i], SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<JetData>((DEF)500);
        sc.OnRecvSimobjectData += (s, d) => { var j = (JetData)d.dwData[0]; Console.WriteLine($"lever={j.lever:F1} n1={j.n1:F1} park={j.park:F0} gs={j.gs:F1} comb={j.comb:F0} brkL={j.brkL:F2} ias={j.ias:F1}"); };
        sc.OnRecvOpen += (s, d) => { };
        sc.RequestDataOnSimObject((REQ)1, (DEF)500, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.SECOND, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        void SetD(int id, string name, string unit, double v)
        {
            sc.AddToDataDefinition((DEF)id, name, unit, SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
            sc.RegisterDataDefineStruct<double>((DEF)id);
            sc.SetDataOnSimObject((DEF)id, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, v);
        }
        void Ev(int id, string name, uint data)
        {
            sc.MapClientEventToSimEvent((EVT)id, name);
            sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)id, data, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        }
        var t = Task.Run(() => { while (true) { ev.WaitOne(500); try { sc.ReceiveMessage(); } catch { } } });
        Thread.Sleep(2000);
        Console.WriteLine("-- before");
        Thread.Sleep(2000);
        Console.WriteLine("-- action " + mode + " " + val);
        if (mode == "set") for (int i = 0; i < 6; i++) { SetD(600 + i, "GENERAL ENG THROTTLE LEVER POSITION:1", "percent", val); Thread.Sleep(500); }
        else if (mode == "event") { Ev(700, "THROTTLE_SET", (uint)(val / 100.0 * 16383)); Thread.Sleep(3000); }
        else if (mode == "axis") { Ev(701, "AXIS_THROTTLE_SET", (uint)(val / 100.0 * 16383)); Thread.Sleep(3000); }
        else if (mode == "full") { Ev(702, "THROTTLE_FULL", 0); Thread.Sleep(3000); }
        else if (mode == "event1") { Ev(703, "THROTTLE1_SET", (uint)(val / 100.0 * 16383)); Ev(704, "THROTTLE2_SET", (uint)(val / 100.0 * 16383)); Thread.Sleep(3000); }
        else if (mode == "cut") { Ev(705, "THROTTLE_CUT", 0); Thread.Sleep(3000); }
        else if (mode == "setcut") { Ev(700, "THROTTLE_SET", 0); Ev(705, "THROTTLE_CUT", 0); Thread.Sleep(3000); }
        else if (mode == "decr") { for (int i = 0; i < (int)val; i++) { Ev(706, "THROTTLE_DECR", 0); Thread.Sleep(300); } }
        else if (mode == "incr") { for (int i = 0; i < (int)val; i++) { Ev(707, "THROTTLE_INCR", 0); Thread.Sleep(300); } }
        else if (mode == "park0") { for (int i = 0; i < 3; i++) { SetD(610 + i, "BRAKE PARKING POSITION", "bool", 0); Thread.Sleep(500); } }
        int watchMs = int.TryParse(Environment.GetEnvironmentVariable("AF_JETWAIT"), out int w) ? w : 5000;
        Thread.Sleep(watchMs);
        Console.WriteLine("-- done");
    }
    static void InputEvents(string filter, string setValue)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afie", IntPtr.Zero, 0, ev, 0);
        var found = new List<(string Name, ulong Hash, object Type)>();
        sc.OnRecvOpen += (s, d) => { };
        sc.OnRecvException += (s, d) => Console.WriteLine($"EXCEPTION {d.dwException}");
        sc.OnRecvEnumerateInputEvents += (s, d) =>
        {
            foreach (var o in d.rgData)
            {
                var x = (SIMCONNECT_INPUT_EVENT_DESCRIPTOR)o;
                found.Add((x.Name, x.Hash, x.eType));
            }
        };
        var t = Task.Run(() => { while (true) { ev.WaitOne(500); try { sc.ReceiveMessage(); } catch { } } });
        Thread.Sleep(1500);
        sc.EnumerateInputEvents((REQ)7);
        Thread.Sleep(4000);
        Console.WriteLine($"input events: {found.Count}");
        foreach (var f in found)
            if (filter.Length == 0 || f.Name.Contains(filter, StringComparison.OrdinalIgnoreCase))
                Console.WriteLine($"{f.Name} hash={f.Hash} type={f.Type}");
        if (setValue.Length > 0 && filter.Length > 0)
        {
            var m = found.FirstOrDefault(f => f.Name.Contains(filter, StringComparison.OrdinalIgnoreCase));
            if (m.Name != null)
            {
                sc.SetInputEvent(m.Hash, double.Parse(setValue, System.Globalization.CultureInfo.InvariantCulture));
                Console.WriteLine($"set {m.Name} = {setValue}");
                Thread.Sleep(5000);
            }
        }
    }
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct ScriptData { public double gear, lev1, lev2, n1a, n1b, mode1, ias, agl, flapsIdx, vs, pitch, n2a, n2b; }
    // Zeitgesteuertes Skript "t=NAME=wert;..." (Input-Event, mit "@" davor Sim-Event) bei laufender Beobachtung von SimVars und Input-Events.
    static void IeScript(string watchFilters, string script, double seconds)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afiescript", IntPtr.Zero, 0, ev, 0);
        var found = new List<(string Name, ulong Hash)>();
        var names = new Dictionary<ulong, string>();
        var t0 = DateTime.UtcNow;
        double Now() => (DateTime.UtcNow - t0).TotalSeconds;
        string[] sn = { "GEAR HANDLE POSITION", "GENERAL ENG THROTTLE LEVER POSITION:1", "GENERAL ENG THROTTLE LEVER POSITION:2", "TURB ENG N1:1", "TURB ENG N1:2", "GENERAL ENG THROTTLE MANAGED MODE:1", "AIRSPEED INDICATED", "PLANE ALT ABOVE GROUND", "FLAPS HANDLE INDEX", "VERTICAL SPEED", "PLANE PITCH DEGREES", "TURB ENG N2:1", "TURB ENG N2:2" };
        string[] su = { "bool", "percent", "percent", "percent", "percent", "number", "knots", "feet", "number", "feet per minute", "degrees", "percent", "percent" };
        for (int i = 0; i < sn.Length; i++)
            sc.AddToDataDefinition((DEF)520, sn[i], su[i], SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<ScriptData>((DEF)520);
        sc.OnRecvOpen += (s, d) => { };
        sc.OnRecvException += (s, d) => Console.WriteLine($"EXCEPTION {d.dwException}");
        sc.OnRecvEnumerateInputEvents += (s, d) => { foreach (var o in d.rgData) { var x = (SIMCONNECT_INPUT_EVENT_DESCRIPTOR)o; found.Add((x.Name, x.Hash)); } };
        var lastIe = new Dictionary<ulong, string>();
        sc.OnRecvSubscribeInputEvent += (s, d) =>
        {
            string v = d.Value.Length > 0 ? Convert.ToString(d.Value[0], System.Globalization.CultureInfo.InvariantCulture) ?? "" : "";
            if (double.TryParse(v, System.Globalization.CultureInfo.InvariantCulture, out double dv)) v = dv.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
            if (lastIe.TryGetValue(d.Hash, out var prev) && prev == v) return;
            lastIe[d.Hash] = v;
            Console.WriteLine($"{Now(),7:F2} IE {names.GetValueOrDefault(d.Hash, d.Hash.ToString())} = {v}");
        };
        sc.OnRecvSimobjectData += (s, d) =>
        {
            var g = (ScriptData)d.dwData[0];
            Console.WriteLine(FormattableString.Invariant($"{Now(),7:F2} SV gear={g.gear:F0} lev={g.lev1:F1}/{g.lev2:F1} n1={g.n1a:F1}/{g.n1b:F1} n2={g.n2a:F1}/{g.n2b:F1} mode={g.mode1:F0} ias={g.ias:F0} agl={g.agl:F0} flaps={g.flapsIdx:F0} vs={g.vs:F0} pitch={g.pitch:F1}"));
        };
        var t = Task.Run(() => { while (true) { ev.WaitOne(100); try { sc.ReceiveMessage(); } catch { } } });
        Thread.Sleep(1500);
        sc.EnumerateInputEvents((REQ)7);
        Thread.Sleep(3500);
        foreach (var f in found)
            if (watchFilters.Split(',', StringSplitOptions.RemoveEmptyEntries).Any(p => f.Name.Contains(p, StringComparison.OrdinalIgnoreCase)) && !f.Name.StartsWith("UNKNOWN"))
            {
                names[f.Hash] = f.Name;
                sc.SubscribeInputEvent(f.Hash);
            }
        sc.RequestDataOnSimObject((REQ)3, (DEF)520, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.SECOND, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        t0 = DateTime.UtcNow;
        var steps = script.Split(';', StringSplitOptions.RemoveEmptyEntries).Select(x => x.Split('=')).Where(x => x.Length == 3)
            .Select(x => (At: double.Parse(x[0], System.Globalization.CultureInfo.InvariantCulture), Name: x[1], Val: double.Parse(x[2], System.Globalization.CultureInfo.InvariantCulture))).OrderBy(x => x.At).ToList();
        int evId = 1200;
        int next = 0;
        while (Now() < seconds)
        {
            while (next < steps.Count && Now() >= steps[next].At)
            {
                var st = steps[next++];
                if (st.Name.StartsWith("@"))
                {
                    sc.MapClientEventToSimEvent((EVT)evId, st.Name[1..]);
                    sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)evId, unchecked((uint)(int)st.Val), (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
                    evId++;
                    Console.WriteLine(FormattableString.Invariant($"{Now(),7:F2} >> SimEvent {st.Name[1..]} {st.Val}"));
                }
                else
                {
                    var m = found.FirstOrDefault(f => f.Name.Equals(st.Name, StringComparison.OrdinalIgnoreCase));
                    if (m.Name == null) { Console.WriteLine($"{Now(),7:F2} >> unbekannt {st.Name}"); continue; }
                    sc.SetInputEvent(m.Hash, st.Val);
                    Console.WriteLine(FormattableString.Invariant($"{Now(),7:F2} >> InputEvent {st.Name} {st.Val}"));
                }
            }
            Thread.Sleep(20);
        }
    }
    // Beobachtet Input-Events (Namensteile, Komma-getrennt) mit Zeitstempel: Anfangswert und jede Aenderung.
    static void InputEventWatch(string filters, double seconds)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afiew", IntPtr.Zero, 0, ev, 0);
        var found = new List<(string Name, ulong Hash)>();
        var names = new Dictionary<ulong, string>();
        var reqNames = new Dictionary<uint, string>();
        var t0 = DateTime.UtcNow;
        string Val(object[] v) => v.Length > 0 ? Convert.ToString(v[0], System.Globalization.CultureInfo.InvariantCulture) ?? "" : "";
        sc.OnRecvOpen += (s, d) => { };
        sc.OnRecvException += (s, d) => Console.WriteLine($"EXCEPTION {d.dwException}");
        sc.OnRecvEnumerateInputEvents += (s, d) => { foreach (var o in d.rgData) { var x = (SIMCONNECT_INPUT_EVENT_DESCRIPTOR)o; found.Add((x.Name, x.Hash)); } };
        sc.OnRecvGetInputEvent += (s, d) => Console.WriteLine($"{(DateTime.UtcNow - t0).TotalSeconds,7:F2} init {reqNames.GetValueOrDefault(d.dwRequestID, "?")} = {Val(d.Value)}");
        sc.OnRecvSubscribeInputEvent += (s, d) => Console.WriteLine($"{(DateTime.UtcNow - t0).TotalSeconds,7:F2} {names.GetValueOrDefault(d.Hash, d.Hash.ToString())} = {Val(d.Value)}");
        var t = Task.Run(() => { while (true) { ev.WaitOne(200); try { sc.ReceiveMessage(); } catch { } } });
        Thread.Sleep(1500);
        sc.EnumerateInputEvents((REQ)7);
        Thread.Sleep(3000);
        var parts = filters.Split(',', StringSplitOptions.RemoveEmptyEntries);
        uint n = 1000;
        foreach (var f in found)
            if (parts.Any(p => f.Name.Contains(p, StringComparison.OrdinalIgnoreCase)) && !f.Name.StartsWith("UNKNOWN"))
            {
                names[f.Hash] = f.Name;
                reqNames[n] = f.Name;
                sc.SubscribeInputEvent(f.Hash);
                sc.GetInputEvent((REQ)n, f.Hash);
                n++;
            }
        Thread.Sleep((int)(seconds * 1000));
    }
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct AthrData { public double master, arm, active, managed, spdHold, spdVar, altLock, fd, lever, mode, ias; }
    // Zeigt in der Luft, ob die Schubautomatik des Flugzeugs (A/THR) aktiv ist und den Hebel selbst bewegt.
    static void AthrDiag(double seconds)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afathr", IntPtr.Zero, 0, ev, 0);
        string[] names = { "AUTOPILOT MASTER", "AUTOPILOT THROTTLE ARM", "AUTOTHROTTLE ACTIVE", "AUTOPILOT MANAGED THROTTLE ACTIVE", "AUTOPILOT AIRSPEED HOLD", "AUTOPILOT AIRSPEED HOLD VAR", "AUTOPILOT ALTITUDE LOCK", "AUTOPILOT FLIGHT DIRECTOR ACTIVE", "GENERAL ENG THROTTLE LEVER POSITION:1", "GENERAL ENG THROTTLE MANAGED MODE:1", "AIRSPEED INDICATED" };
        string[] units = { "bool", "bool", "bool", "bool", "bool", "knots", "bool", "bool", "percent", "number", "knots" };
        for (int i = 0; i < names.Length; i++)
            sc.AddToDataDefinition((DEF)510, names[i], units[i], SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<AthrData>((DEF)510);
        sc.OnRecvException += (s, d) => Console.Error.WriteLine($"A/THR SimConnect exception {d.dwException}");
        sc.OnRecvSimobjectData += (s, d) => { var g = (AthrData)d.dwData[0]; Console.WriteLine(FormattableString.Invariant($"utcMs={DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()} ap={g.master:F0} thrArm={g.arm:F0} athrActive={g.active:F0} managed={g.managed:F0} spdHold={g.spdHold:F0} spdVar={g.spdVar:F0} altLock={g.altLock:F0} fd={g.fd:F0} lever={g.lever:F1} mode={g.mode:F0} ias={g.ias:F0}")); };
        sc.OnRecvOpen += (s, d) => { };
        sc.RequestDataOnSimObject((REQ)2, (DEF)510, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.SECOND, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        var t = Task.Run(() => { while (true) { ev.WaitOne(500); try { sc.ReceiveMessage(); } catch { } } });
        Thread.Sleep((int)(seconds * 1000));
    }
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct ApReadData { public double v0, v1, v2, v3, v4, v5, v6, v7, v8, v9, v10, v11, v12, v13, v14, v15, v16, v17, v18, v19, v20, v21, v22, v23; }
    // apread <Sekunden> [L:Name1,L:Name2,...]: Autopilot-SimVars (und optionale L-Variablen) lesen, nur Aenderungen mit Zeitstempel ausgeben.
    static void ApRead(double seconds, string extra)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afapread", IntPtr.Zero, 0, ev, 0);
        var names = new List<(string Name, string Unit)>
        {
            ("AUTOPILOT MASTER", "bool"), ("AUTOPILOT ALTITUDE LOCK", "bool"), ("AUTOPILOT ALTITUDE LOCK VAR", "feet"),
            ("AUTOPILOT HEADING LOCK", "bool"), ("AUTOPILOT HEADING LOCK DIR", "degrees"), ("AUTOPILOT AIRSPEED HOLD", "bool"),
            ("AUTOPILOT AIRSPEED HOLD VAR", "knots"), ("AUTOPILOT VERTICAL HOLD", "bool"), ("AUTOPILOT VERTICAL HOLD VAR", "feet per minute"),
            ("AUTOPILOT FLIGHT LEVEL CHANGE", "bool"), ("AUTOPILOT THROTTLE ARM", "bool"), ("AUTOPILOT FLIGHT DIRECTOR ACTIVE", "bool"),
            ("AUTOPILOT WING LEVELER", "bool"), ("AUTOPILOT ATTITUDE HOLD", "bool"), ("AUTOPILOT NAV1 LOCK", "bool"),
            ("AUTOPILOT PITCH HOLD", "bool"), ("AUTOPILOT PITCH HOLD REF", "degrees"), ("AUTOPILOT MAX SPEED HOLD", "bool"),
        };
        foreach (var e in extra.Split(',', StringSplitOptions.RemoveEmptyEntries))
            if (names.Count < 24) names.Add((e, "number"));
        int count = names.Count;
        while (names.Count < 24) names.Add(("AUTOPILOT MASTER", "bool"));
        for (int i = 0; i < 24; i++)
            sc.AddToDataDefinition((DEF)530, names[i].Name, names[i].Unit, SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<ApReadData>((DEF)530);
        var fields = typeof(ApReadData).GetFields();
        var last = new double[24];
        bool first = true;
        var t0 = DateTime.UtcNow;
        sc.OnRecvException += (s, d) => Console.WriteLine($"EXCEPTION {d.dwException}");
        sc.OnRecvSimobjectData += (s, d) =>
        {
            var g = (ApReadData)d.dwData[0];
            for (int i = 0; i < count; i++)
            {
                double v = (double)fields[i].GetValue(g)!;
                if (first || Math.Abs(v - last[i]) > 1e-6)
                    Console.WriteLine(FormattableString.Invariant($"{(DateTime.UtcNow - t0).TotalSeconds,7:F1} {(first ? "init" : "chg ")} {names[i].Name} = {v:F2}"));
                last[i] = v;
            }
            first = false;
        };
        sc.OnRecvOpen += (s, d) => { };
        sc.RequestDataOnSimObject((REQ)5, (DEF)530, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.SIM_FRAME, SIMCONNECT_DATA_REQUEST_FLAG.CHANGED, 0, 0, 0);
        var t = Task.Run(() => { while (true) { ev.WaitOne(200); try { sc.ReceiveMessage(); } catch { } } });
        Thread.Sleep((int)(seconds * 1000));
    }
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct GearData { public double handle, total, flapsPct, flapsIdx, retract, agl, ias, lead, center, left; }
    static void Gear(string mode)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afgear", IntPtr.Zero, 0, ev, 0);
        string[] names = { "GEAR HANDLE POSITION", "GEAR TOTAL PCT EXTENDED", "TRAILING EDGE FLAPS LEFT PERCENT", "FLAPS HANDLE INDEX", "IS GEAR RETRACTABLE", "PLANE ALT ABOVE GROUND", "AIRSPEED INDICATED", "LEADING EDGE FLAPS LEFT PERCENT", "GEAR CENTER POSITION", "GEAR LEFT POSITION" };
        string[] units = { "bool", "percent over 100", "percent over 100", "number", "bool", "feet", "knots", "percent over 100", "percent over 100", "percent over 100" };
        for (int i = 0; i < names.Length; i++)
            sc.AddToDataDefinition((DEF)500, names[i], units[i], SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<GearData>((DEF)500);
        sc.OnRecvSimobjectData += (s, d) => { var g = (GearData)d.dwData[0]; Console.WriteLine($"gearHandle={g.handle:F0} gearTotal={g.total:F2} flapsPct={g.flapsPct:F2} flapsIdx={g.flapsIdx:F0} lead={g.lead:F2} retr={g.retract:F0} agl={g.agl:F0} ias={g.ias:F0} gearC={g.center:F2} gearL={g.left:F2}"); };
        sc.OnRecvOpen += (s, d) => { };
        sc.RequestDataOnSimObject((REQ)1, (DEF)500, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.SECOND, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        void Ev(int id, string name, uint data)
        {
            sc.MapClientEventToSimEvent((EVT)id, name);
            sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)id, data, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        }
        var t = Task.Run(() => { while (true) { ev.WaitOne(500); try { sc.ReceiveMessage(); } catch { } } });
        Thread.Sleep(3000);
        Console.WriteLine("-- action " + mode);
        if (mode == "gearup") Ev(800, "GEAR_UP", 0);
        else if (mode == "gearset0") Ev(801, "GEAR_SET", 0);
        else if (mode == "gearup2") Ev(802, "GEAR_UP", 0);
        else if (mode == "flapsup") Ev(803, "FLAPS_UP", 0);
        else if (mode == "flapsset0") Ev(804, "FLAPS_SET", 0);
        else if (mode == "geardown") Ev(806, "GEAR_DOWN", 0);
        else if (mode == "geartoggle") Ev(807, "GEAR_TOGGLE", 0);
        else if (mode == "flaps0") Ev(808, "FLAPS_0", 0);
        else if (mode == "flapsdecr") { Ev(805, "FLAPS_DECR", 0); }
        else if (mode == "flapsincr") { Ev(809, "FLAPS_INCR", 0); }
        else if (mode == "flapsaxis") { Ev(810, "AXIS_FLAPS_SET", unchecked((uint)-16383)); }
        else if (mode == "flapsidx0")
        {
            sc.AddToDataDefinition((DEF)950, "FLAPS HANDLE INDEX", "number", SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
            sc.RegisterDataDefineStruct<double>((DEF)950);
            sc.SetDataOnSimObject((DEF)950, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, 0.0);
        }
        else if (mode == "flapsidx2")
        {
            sc.AddToDataDefinition((DEF)950, "FLAPS HANDLE INDEX", "number", SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
            sc.RegisterDataDefineStruct<double>((DEF)950);
            sc.SetDataOnSimObject((DEF)950, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, 2.0);
        }
        Thread.Sleep(mode == "watch" ? 4 * 3600 * 1000 : 10000);
        Console.WriteLine("-- done");
    }
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct LightData { public double nav, beacon, landing, taxi, strobe, panel, cabin, logo, wing, recog, states; }
    static readonly string[] LightVars = { "LIGHT NAV", "LIGHT BEACON", "LIGHT LANDING", "LIGHT TAXI", "LIGHT STROBE", "LIGHT PANEL", "LIGHT CABIN", "LIGHT LOGO", "LIGHT WING", "LIGHT RECOGNITION" };
    // light read | light event <NAME> [wert] | light var <SIMVAR> <0|1>: Lichtzustand lesen und Lichtbefehle erproben.
    static void Light(string[] a)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("aflight", IntPtr.Zero, 0, ev, 0);
        for (int i = 0; i < LightVars.Length; i++)
            sc.AddToDataDefinition((DEF)520, LightVars[i], "bool", SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.AddToDataDefinition((DEF)520, "LIGHT ON STATES", "mask", SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<LightData>((DEF)520);
        sc.OnRecvSimobjectData += (s, d) => { var l = (LightData)d.dwData[0]; Console.WriteLine($"nav={l.nav:F0} beacon={l.beacon:F0} landing={l.landing:F0} taxi={l.taxi:F0} strobe={l.strobe:F0} panel={l.panel:F0} cabin={l.cabin:F0} logo={l.logo:F0} wing={l.wing:F0} recog={l.recog:F0} states={l.states:F0}"); };
        sc.OnRecvOpen += (s, d) => { };
        sc.RequestDataOnSimObject((REQ)1, (DEF)520, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.SECOND, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        var t = Task.Run(() => { while (true) { ev.WaitOne(500); try { sc.ReceiveMessage(); } catch { } } });
        Thread.Sleep(2500);
        string mode = a.Length > 1 ? a[1] : "read";
        if (mode == "event")
        {
            Console.WriteLine("-- event " + a[2]);
            sc.MapClientEventToSimEvent((EVT)900, a[2]);
            sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)900, a.Length > 3 ? uint.Parse(a[3]) : 0, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        }
        else if (mode == "var")
        {
            Console.WriteLine("-- var " + a[2] + " " + a[3]);
            sc.AddToDataDefinition((DEF)951, a[2], "bool", SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
            sc.RegisterDataDefineStruct<double>((DEF)951);
            sc.SetDataOnSimObject((DEF)951, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, double.Parse(a[3]));
        }
        Thread.Sleep(3500);
        Console.WriteLine("-- done");
    }
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct BrkData { public double brkL, brkR, park, gs, gearTotal, gearHandle, flapsPct, thr; }
    // Sendet die von AutoFly verwendeten Bremsbefehle einzeln/kombiniert mit 10 Hz und liest die Bremsposition zurück.
    static void Brk(string combo)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afbrk", IntPtr.Zero, 0, ev, 0);
        string[] names = { "BRAKE LEFT POSITION", "BRAKE RIGHT POSITION", "BRAKE PARKING POSITION", "GROUND VELOCITY", "GEAR TOTAL PCT EXTENDED", "GEAR HANDLE POSITION", "TRAILING EDGE FLAPS LEFT PERCENT", "GENERAL ENG THROTTLE LEVER POSITION:1" };
        string[] units = { "position", "position", "bool", "knots", "percent over 100", "bool", "percent over 100", "percent" };
        for (int i = 0; i < names.Length; i++)
            sc.AddToDataDefinition((DEF)500, names[i], units[i], SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<BrkData>((DEF)500);
        double maxL = 0; int n = 0, hi = 0;
        double lastPark = -1, lastBrk = -1; var sw = System.Diagnostics.Stopwatch.StartNew();
        sc.OnRecvSimobjectData += (s, d) => { var b = (BrkData)d.dwData[0]; n++; if (b.brkL > 0.5) hi++; maxL = Math.Max(maxL, b.brkL); if (b.park != lastPark || Math.Abs(b.brkL - lastBrk) > 0.2) { lastPark = b.park; lastBrk = b.brkL; Console.WriteLine($"{sw.ElapsedMilliseconds,6} ms brkL={b.brkL:F2} brkR={b.brkR:F2} park={b.park:F0} gs={b.gs:F1} thr={b.thr:F0}"); } };
        sc.OnRecvOpen += (s, d) => { };
        sc.RequestDataOnSimObject((REQ)1, (DEF)500, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.VISUAL_FRAME, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        sc.OnRecvException += (s, d) => Console.WriteLine($"EXCEPTION {d.dwException} SendID={d.dwSendID} Index={d.dwIndex}");
        sc.AddToDataDefinition((DEF)960, "BRAKE PARKING POSITION", "bool", SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<double>((DEF)960);
        sc.MapClientEventToSimEvent((EVT)900, "AXIS_LEFT_BRAKE_SET");
        sc.MapClientEventToSimEvent((EVT)901, "AXIS_RIGHT_BRAKE_SET");
        sc.MapClientEventToSimEvent((EVT)902, "PARKING_BRAKE_SET");
        sc.MapClientEventToSimEvent((EVT)903, "PARKING_BRAKES");
        sc.MapClientEventToSimEvent((EVT)904, "BRAKES");
        sc.AddToDataDefinition((DEF)961, "BRAKE LEFT POSITION", "position", SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<double>((DEF)961);
        sc.AddToDataDefinition((DEF)962, "BRAKE RIGHT POSITION", "position", SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<double>((DEF)962);
        sc.MapClientEventToSimEvent((EVT)905, "BRAKES_LEFT");
        sc.MapClientEventToSimEvent((EVT)906, "BRAKES_RIGHT");
        var t = Task.Run(() => { while (true) { ev.WaitOne(500); try { sc.ReceiveMessage(); } catch { } } });
        Thread.Sleep(3000);
        Console.WriteLine("-- combo " + combo);
        for (int i = 0; i < (combo.Contains('f') || combo.Contains('k') || combo.Contains('w') ? 300 : 80); i++)
        {
            if (combo.Contains('w')) { sc.SetDataOnSimObject((DEF)961, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, 1.0); sc.SetDataOnSimObject((DEF)962, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, 1.0); }
            if (combo.Contains('k')) { sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)904, 16383u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY); }
            if (combo.Contains('f')) { uint fv = uint.TryParse(new string(combo.Where(char.IsDigit).ToArray()), out uint parsed) && parsed > 0 ? parsed : 16383u; sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)900, fv, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY); sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)901, fv, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY); }
            if (combo.Contains('a')) { sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)900, unchecked((uint)-16383), (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY); sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)901, unchecked((uint)-16383), (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY); }
            if (combo.Contains('u'))
            {
                // Pedale kurz voll treten, dann Parkbremse lösen, dann Pedale freigeben.
                if (i >= 5 && i < 12) { sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)900, 16383u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY); sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)901, 16383u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY); }
                if (i == 8) sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)902, 0u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
                if (i >= 12) { sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)900, unchecked((uint)-16383), (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY); sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)901, unchecked((uint)-16383), (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY); }
            }
            if (combo.Contains('t') && i == 5) sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)903, 0u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            if (combo.Contains('q') && i == (combo.Contains('a') ? 30 : 5)) sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)902, 0u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            if (combo.Contains('r') && i == 5) sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)902, 1u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            if (combo.Contains('s')) sc.SetDataOnSimObject((DEF)960, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, 0.0);
            if (combo.Contains('p')) sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)902, 0u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            Thread.Sleep(combo.Contains('f') || combo.Contains('k') || combo.Contains('w') ? 15 : 100);
        }
        Thread.Sleep(2000);
        Console.WriteLine($"-- done combo={combo} samples={n} brkL>0.5: {hi} max={maxL:F2}");
    }
    // Haelt den Schubhebel per THROTTLE1_SET, bis die A/THR der App uebernimmt (Wiederaufnahme in der Luft).
    static void Hold(double thr, double seconds)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afhold", IntPtr.Zero, 0, ev, 0);
        sc.MapClientEventToSimEvent((EVT)951, "THROTTLE1_SET");
        sc.MapClientEventToSimEvent((EVT)952, "THROTTLE2_SET");
        var sw = Stopwatch.StartNew();
        uint v = (uint)Math.Round(Math.Min(100.0, thr / 0.96) * 163.83);
        while (sw.Elapsed.TotalSeconds < seconds)
        {
            sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)951, v, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)952, v, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            Thread.Sleep(100);
        }
    }
    // AXIS_THROTTLE_SET mit fester Periode senden und den Hebel je Bild lesen; je Sekunde Minimum/Maximum (Sägezahn).
    static void AxisHold(int axis, int periodMs, double seconds)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afaxishold", IntPtr.Zero, 0, ev, 0);
        double lever = 0;
        sc.AddToDataDefinition((DEF)830, "GENERAL ENG THROTTLE LEVER POSITION:1", "percent", SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<double>((DEF)830);
        sc.OnRecvSimobjectData += (s, d) => { lever = (double)d.dwData[0]; };
        sc.RequestDataOnSimObject((REQ)830, (DEF)830, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.VISUAL_FRAME, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        sc.MapClientEventToSimEvent((EVT)953, "AXIS_THROTTLE_SET");
        var t = Task.Run(() => { while (true) { ev.WaitOne(100); try { sc.ReceiveMessage(); } catch { } } });
        Thread.Sleep(1000);
        var sw = Stopwatch.StartNew();
        double min = 999, max = -999, nextPrint = 1; int sent = 0;
        long next = 0;
        while (sw.Elapsed.TotalSeconds < seconds)
        {
            if (sw.ElapsedMilliseconds >= next)
            {
                sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)953, unchecked((uint)axis), (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
                sent++;
                next += periodMs;
            }
            min = Math.Min(min, lever); max = Math.Max(max, lever);
            if (sw.Elapsed.TotalSeconds >= nextPrint)
            {
                Console.WriteLine($"{sw.Elapsed.TotalSeconds:F0} s lever min={min:F1} max={max:F1} sent={sent}");
                min = 999; max = -999; nextPrint++; sent = 0;
            }
            Thread.Sleep(1);
        }
    }
    // exsweep <von> <bis> <schritt> <haltSekunden>: stellt THROTTLE1/2_AXIS_SET_EX1 stufenweise ein und gibt je Stufe Hebel, N1, Drehmoment, IAS und Vz aus (gemittelt ueber die zweite Haltehaelfte).
    static void ExSweep(int from, int to, int step, double holdSeconds)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afexsweep", IntPtr.Zero, 0, ev, 0);
        string[] names = ["GENERAL ENG THROTTLE LEVER POSITION:1", "TURB ENG CORRECTED N1:1", "ENG TORQUE:1", "AIRSPEED INDICATED", "VERTICAL SPEED", "PROP THRUST:1", "GENERAL ENG PCT MAX RPM:1"];
        string[] units = ["percent", "percent", "foot pounds", "knots", "feet per minute", "pounds", "percent"];
        double[] v = new double[names.Length];
        for (int i = 0; i < names.Length; i++)
        {
            sc.AddToDataDefinition((DEF)(840 + i), names[i], units[i], SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
            sc.RegisterDataDefineStruct<double>((DEF)(840 + i));
            sc.RequestDataOnSimObject((REQ)(840 + i), (DEF)(840 + i), SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.VISUAL_FRAME, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        }
        sc.OnRecvSimobjectData += (s, d) => { int i = (int)d.dwRequestID - 840; if (i >= 0 && i < v.Length) v[i] = (double)d.dwData[0]; };
        EVT e1 = (EVT)961, e2 = (EVT)962;
        sc.MapClientEventToSimEvent(e1, "THROTTLE1_AXIS_SET_EX1");
        sc.MapClientEventToSimEvent(e2, "THROTTLE2_AXIS_SET_EX1");
        var t = Task.Run(() => { while (true) { ev.WaitOne(100); try { sc.ReceiveMessage(); } catch { } } });
        Thread.Sleep(1000);
        int dir = to >= from ? 1 : -1;
        for (int axis = from; dir > 0 ? axis <= to : axis >= to; axis += dir * Math.Abs(step))
        {
            var sw = Stopwatch.StartNew();
            double[] sum = new double[names.Length]; int n = 0;
            while (sw.Elapsed.TotalSeconds < holdSeconds)
            {
                sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, e1, unchecked((uint)axis), (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
                sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, e2, unchecked((uint)axis), (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
                if (sw.Elapsed.TotalSeconds > holdSeconds / 2) { for (int i = 0; i < v.Length; i++) sum[i] += v[i]; n++; }
                Thread.Sleep(50);
            }
            Console.WriteLine($"axis {axis,6} lever {sum[0] / n,6:F1} N1 {sum[1] / n,6:F1} torque {sum[2] / n,7:F0} ias {sum[3] / n,5:F0} vs {sum[4] / n,6:F0} thrust {sum[5] / n,7:F0} rpm {sum[6] / n,5:F1}");
        }
    }
    // arm <event> <wert>: sendet ein Spoiler-Arm-Event (SPOILERS_ARM_SET/OFF/ON/TOGGLE) und liest danach SPOILERS ARMED.
    static void ArmTest(string eventName, uint value)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afarm", IntPtr.Zero, 0, ev, 0);
        sc.AddToDataDefinition((DEF)850, "SPOILERS ARMED", "bool", SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<double>((DEF)850);
        double armed = -1;
        sc.OnRecvSimobjectData += (s, d) => armed = (double)d.dwData[0];
        sc.RequestDataOnSimObject((REQ)850, (DEF)850, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.SIM_FRAME, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        void Pump(double sec) { var w = Stopwatch.StartNew(); while (w.Elapsed.TotalSeconds < sec) if (ev.WaitOne(50)) sc.ReceiveMessage(); }
        Pump(1);
        Console.WriteLine($"before armed={armed:F0}");
        if (eventName == "VAR")
        {
            sc.AddToDataDefinition((DEF)852, "SPOILERS ARMED", "bool", SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
            sc.RegisterDataDefineStruct<double>((DEF)852);
            sc.SetDataOnSimObject((DEF)852, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, (double)value);
            Pump(1);
            Console.WriteLine($"after VAR {value}: armed={armed:F0}");
            return;
        }
        sc.MapClientEventToSimEvent((EVT)851, eventName);
        sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)851, value, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        Pump(1);
        Console.WriteLine($"after {eventName} {value}: armed={armed:F0}");
    }
    // spoil <sek>: liest Büremsklappenhebel, linke/rechte Klappe und Arm-Zustand einmal pro Sekunde.
    static void SpoilRead(double seconds)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afspoil", IntPtr.Zero, 0, ev, 0);
        string[] n = { "SPOILERS HANDLE POSITION", "SPOILERS LEFT POSITION", "SPOILERS RIGHT POSITION", "SPOILERS ARMED", "AIRSPEED INDICATED" };
        string[] u = { "percent over 100", "percent over 100", "percent over 100", "bool", "knots" };
        for (int i = 0; i < n.Length; i++)
            sc.AddToDataDefinition((DEF)840, n[i], u[i], SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<SpoilData>((DEF)840);
        sc.OnRecvSimobjectData += (s, d) =>
        {
            var g = (SpoilData)d.dwData[0];
            Console.WriteLine(FormattableString.Invariant($"handle={g.handle:F2} left={g.left:F2} right={g.right:F2} armed={g.armed:F0} ias={g.ias:F0}"));
        };
        sc.RequestDataOnSimObject((REQ)840, (DEF)840, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.SECOND, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        var sw = Stopwatch.StartNew();
        while (sw.Elapsed.TotalSeconds < seconds)
            if (ev.WaitOne(200)) sc.ReceiveMessage();
    }
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct SpoilData { public double handle, left, right, armed, ias; }
    // rolltest <EventL> <EventR|-> <Achse> <Sek>: Parkbremse lösen, Schub per Dauerstrom (30 ms), je 0,5 s IAS/Hebel/Bremsklappen; bei 110 kt oder Ende Leerlauf und Vollbremsen.
    static void RollTest(string eventLeft, string eventRight, int axis, double seconds, string extras)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afroll", IntPtr.Zero, 0, ev, 0);
        string[] n = { "SPOILERS HANDLE POSITION", "SPOILERS LEFT POSITION", "SPOILERS RIGHT POSITION", "SPOILERS ARMED", "AIRSPEED INDICATED", "GENERAL ENG THROTTLE LEVER POSITION:1" };
        string[] u = { "percent over 100", "percent over 100", "percent over 100", "bool", "knots", "percent" };
        for (int i = 0; i < n.Length; i++)
            sc.AddToDataDefinition((DEF)841, n[i], u[i], SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<RollData>((DEF)841);
        RollData last = default;
        sc.OnRecvSimobjectData += (s, d) => last = (RollData)d.dwData[0];
        sc.RequestDataOnSimObject((REQ)841, (DEF)841, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.VISUAL_FRAME, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        sc.MapClientEventToSimEvent((EVT)961, eventLeft);
        if (eventRight != "-") sc.MapClientEventToSimEvent((EVT)962, eventRight);
        sc.MapClientEventToSimEvent((EVT)963, "PARKING_BRAKE_SET");
        sc.MapClientEventToSimEvent((EVT)964, "AXIS_LEFT_BRAKE_SET");
        sc.MapClientEventToSimEvent((EVT)965, "AXIS_RIGHT_BRAKE_SET");
        sc.MapClientEventToSimEvent((EVT)966, "FLAPS_1");
        sc.MapClientEventToSimEvent((EVT)967, "AXIS_ELEVATOR_SET");
        sc.MapClientEventToSimEvent((EVT)968, "AXIS_AILERONS_SET");
        sc.MapClientEventToSimEvent((EVT)969, "AXIS_RUDDER_SET");
        sc.MapClientEventToSimEvent((EVT)970, "SPOILERS_SET");
        var pump = Task.Run(() => { while (true) { ev.WaitOne(100); try { sc.ReceiveMessage(); } catch { } } });
        void Tx(int id, uint v) => sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)id, v, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        Thread.Sleep(1000);
        if (extras.Contains('f')) { Tx(966, 0); Thread.Sleep(1500); }
        if (extras.Contains('x')) { Tx(970, 16383); Thread.Sleep(2500); }
        Console.WriteLine($"start: {eventLeft}/{eventRight} axis={axis} extras={extras} lever={last.lever:F1} spoil={last.handle:F2} armed={last.armed:F0}");
        var sw = Stopwatch.StartNew();
        long next = 0, nextPrint = 0;
        bool braking = false;
        long spoilFirst = -1;
        while (sw.Elapsed.TotalSeconds < seconds + 20)
        {
            long ms = sw.ElapsedMilliseconds;
            if (ms >= next)
            {
                next += 30;
                bool stop = braking || sw.Elapsed.TotalSeconds >= seconds || last.ias > 110;
                braking = stop;
                uint a = stop ? unchecked((uint)-16383) : unchecked((uint)axis);
                if (!stop && extras.Contains('i'))
                {
                    double target = Math.Min((axis + 16383.0) / 32766.0 * 100.0, Math.Max(0.0, 25.0 * (sw.Elapsed.TotalSeconds - 3.0)));
                    a = target < 5.0 ? unchecked((uint)-16383) : unchecked((uint)(int)Math.Round(target / 100.0 * 32766.0 - 16383.0));
                }
                Tx(961, a);
                if (eventRight != "-") Tx(962, a);
                Tx(963, 0);
                uint brake = stop ? 16383u : unchecked((uint)-16383);
                Tx(964, brake); Tx(965, brake);
                if (extras.Contains('s') && ms % 500 < 30) Tx(970, 0);
                if (extras.Contains('e')) Tx(967, 0);
                if (extras.Contains('a')) Tx(968, 0);
                if (extras.Contains('r')) Tx(969, 200);
            }
            if (ms >= nextPrint)
            {
                nextPrint += 100;
                if (last.handle > 0.001 && spoilFirst < 0)
                {
                    spoilFirst = ms;
                    Console.WriteLine(FormattableString.Invariant($"*** BREMSKLAPPEN {ms / 1000.0:F2} s ias={last.ias:F1} spoil={last.handle:F3}"));
                }
                if (ms % 500 >= 100) { Thread.Sleep(2); continue; }
                Console.WriteLine(FormattableString.Invariant($"{ms / 1000.0:F1} s ias={last.ias:F1} lever={last.lever:F1} spoil={last.handle:F2} L={last.left:F2} armed={last.armed:F0}{(braking ? " BREMSE" : "")}"));
                if (braking && last.ias < 3 && ms > 3000) break;
            }
            Thread.Sleep(2);
        }
    }
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct RollData { public double handle, left, right, armed, ias, lever; }

    // svwatch <Sek> <Datei>: Zustände rund um die Bremsklappen mit jedem Frame in eine Datei; Ende bei IAS > 140 oder nach Ablauf.
    static void SvWatch(double seconds, string file)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afsv", IntPtr.Zero, 0, ev, 0);
        string[] n = { "SPOILERS HANDLE POSITION", "SPOILERS ARMED", "AUTOBRAKES ACTIVE", "BRAKE PARKING POSITION", "BRAKE LEFT POSITION", "BRAKE RIGHT POSITION",
            "GENERAL ENG THROTTLE LEVER POSITION:1", "GENERAL ENG THROTTLE LEVER POSITION:2", "GENERAL ENG THROTTLE MANAGED MODE:1", "GENERAL ENG REVERSE THRUST ENGAGED:1",
            "AIRSPEED INDICATED", "GROUND VELOCITY", "SIM ON GROUND", "FLAPS HANDLE INDEX", "AUTOPILOT THROTTLE ARM", "AUTOPILOT MASTER" };
        for (int i = 0; i < n.Length; i++)
            sc.AddToDataDefinition((DEF)851, n[i], i == 1 || i == 2 || i == 3 || i == 9 || i == 12 || i == 14 || i == 15 ? "bool" : (i == 4 || i == 5 || i == 0 ? "percent over 100" : (i == 10 || i == 11 ? "knots" : (i == 6 || i == 7 ? "percent" : "number"))), SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<SvData>((DEF)851);
        var rows = new List<string>();
        var sw = Stopwatch.StartNew();
        bool done = false;
        sc.OnRecvException += (s, d) => Console.WriteLine($"exception {d.dwException} idx={d.dwIndex}");
        sc.OnRecvSimobjectData += (s, d) =>
        {
            var v = (SvData)d.dwData[0];
            rows.Add(FormattableString.Invariant($"{sw.Elapsed.TotalSeconds:F2},{v.ias:F1},{v.gs:F1},{v.spoil:F3},{v.armed:F0},{v.auto:F0},{v.park:F0},{v.bl:F2},{v.br:F2},{v.l1:F1},{v.l2:F1},{v.mode:F0},{v.rev:F0},{v.ground:F0},{v.flaps:F0},{v.athr:F0},{v.ap:F0}"));
            if (v.ias > 140) done = true;
        };
        sc.RequestDataOnSimObject((REQ)851, (DEF)851, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.VISUAL_FRAME, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        while (sw.Elapsed.TotalSeconds < seconds && !done)
        {
            ev.WaitOne(50);
            try { sc.ReceiveMessage(); } catch { }
        }
        File.WriteAllLines(file, new[] { "t,ias,gs,spoil,armed,autobrake,park,brkL,brkR,lever1,lever2,mode,rev,ground,flaps,athrArm,ap" }.Concat(rows));
        Console.WriteLine($"rows={rows.Count}");
    }
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct SvData { public double spoil, armed, auto, park, bl, br, l1, l2, mode, rev, ias, gs, ground, flaps, athr, ap; }
    static void RudTest(double rud, double thr, double seconds)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afrud", IntPtr.Zero, 0, ev, 0);
        string[] n = { "PLANE HEADING DEGREES TRUE", "AIRSPEED INDICATED", "RUDDER POSITION" };
        string[] u = { "degrees", "knots", "position" };
        double h = 0, v = 0, r = 0;
        for (int i = 0; i < 3; i++) { sc.AddToDataDefinition((DEF)(800 + i), n[i], u[i], SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED); sc.RegisterDataDefineStruct<double>((DEF)(800 + i)); }
        sc.OnRecvSimobjectData += (s, d) => { int i = (int)d.dwRequestID - 800; double x = (double)d.dwData[0]; if (i == 0) h = x; else if (i == 1) v = x; else r = x; };
        for (int i = 0; i < 3; i++) sc.RequestDataOnSimObject((REQ)(800 + i), (DEF)(800 + i), SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.VISUAL_FRAME, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        sc.AddToDataDefinition((DEF)820, "RUDDER POSITION", "position", SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<double>((DEF)820);
        sc.MapClientEventToSimEvent((EVT)950, "THROTTLE_SET");
        var t = Task.Run(() => { while (true) { ev.WaitOne(100); try { sc.ReceiveMessage(); } catch { } } });
        Thread.Sleep(1000);
        var sw = Stopwatch.StartNew(); double h0 = h;
        while (sw.Elapsed.TotalSeconds < seconds)
        {
            sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)950, (uint)(thr * 163.83), (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            sc.SetDataOnSimObject((DEF)820, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, rud);
            Thread.Sleep(100);
            if ((int)(sw.Elapsed.TotalSeconds * 10) % 5 == 0) Console.WriteLine($"{sw.Elapsed.TotalSeconds:F1} s hdg={h:F2} d={h - h0:F2} ias={v:F1} rudPos={r:F3}");
        }
        sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)950, 0u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        sc.SetDataOnSimObject((DEF)820, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, 0.0);
    }
    // Prueft in der Luft, ob die Hoehenruder-SimVar oder das Achsen-Event (AXIS_ELEVATOR_SET) das Flugzeug nickt.
    static void ElevTest(string mode, double value, double seconds, string surface = "elevator")
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afelev", IntPtr.Zero, 0, ev, 0);
        double pitch = 0, elev = 0, vs = 0;
        string simVar = surface == "aileron" ? "AILERON POSITION" : surface == "rudder" ? "RUDDER POSITION" : "ELEVATOR POSITION";
        string axisEvent = surface == "aileron" ? "AXIS_AILERONS_SET" : surface == "rudder" ? "AXIS_RUDDER_SET" : "AXIS_ELEVATOR_SET";
        string[] n = { surface == "aileron" ? "PLANE BANK DEGREES" : "PLANE PITCH DEGREES", simVar, "VERTICAL SPEED" };
        string[] u = { "degrees", "position", "feet per minute" };
        for (int i = 0; i < 3; i++) { sc.AddToDataDefinition((DEF)900 + i, n[i], u[i], SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED); sc.RegisterDataDefineStruct<double>((DEF)900 + i); }
        sc.OnRecvSimobjectData += (s, d) => { int i = (int)d.dwRequestID - 900; double x = (double)d.dwData[0]; if (i == 0) pitch = x; else if (i == 1) elev = x; else vs = x; };
        for (int i = 0; i < 3; i++) sc.RequestDataOnSimObject((REQ)(900 + i), (DEF)(900 + i), SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.VISUAL_FRAME, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        sc.AddToDataDefinition((DEF)910, simVar, "position", SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<double>((DEF)910);
        sc.MapClientEventToSimEvent((EVT)955, axisEvent);
        sc.OnRecvException += (s, d) => Console.WriteLine($"EXCEPTION {d.dwException}");
        var t = Task.Run(() => { while (true) { ev.WaitOne(100); try { sc.ReceiveMessage(); } catch { } } });
        Thread.Sleep(1000);
        var sw = Stopwatch.StartNew();
        while (sw.Elapsed.TotalSeconds < seconds)
        {
            if (mode == "var") sc.SetDataOnSimObject((DEF)910, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, value);
            else if (mode == "axis") sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)955, (uint)(int)Math.Round(-value * 16383), (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            Thread.Sleep(100);
            if ((int)(sw.Elapsed.TotalSeconds * 10) % 10 == 0) Console.WriteLine($"{sw.Elapsed.TotalSeconds:F1} s pitch={pitch:F2} elevPos={elev:F3} vs={vs:F0}");
        }
        if (mode == "var") sc.SetDataOnSimObject((DEF)910, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, 0.0);
        else if (mode == "axis") sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)955, 0u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
    }
    // trim var|axis|up|dn <wert> <sek>: prueft, welcher Weg die Hoehentrimmung (ELEVATOR TRIM POSITION/PCT) bewegt. axis: wert -1..1 (AXIS_ELEV_TRIM_SET), up/dn: Anzahl Ereignisse, var: Grad.
    static void TrimTest(string mode, double value, double seconds)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("aftrim", IntPtr.Zero, 0, ev, 0);
        double[] v = new double[4];
        string[] n = { "ELEVATOR TRIM POSITION", "ELEVATOR TRIM PCT", "PLANE PITCH DEGREES", "VERTICAL SPEED" };
        string[] u = { "degrees", "percent over 100", "degrees", "feet per minute" };
        for (int i = 0; i < 4; i++) { sc.AddToDataDefinition((DEF)920 + i, n[i], u[i], SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED); sc.RegisterDataDefineStruct<double>((DEF)920 + i); }
        sc.OnRecvSimobjectData += (s, d) => { v[(int)d.dwRequestID - 920] = (double)d.dwData[0]; };
        for (int i = 0; i < 4; i++) sc.RequestDataOnSimObject((REQ)(920 + i), (DEF)(920 + i), SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.VISUAL_FRAME, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        sc.MapClientEventToSimEvent((EVT)960, "AXIS_ELEV_TRIM_SET");
        sc.MapClientEventToSimEvent((EVT)961, "ELEV_TRIM_UP");
        sc.MapClientEventToSimEvent((EVT)962, "ELEV_TRIM_DN");
        sc.MapClientEventToSimEvent((EVT)963, "ELEVATOR_TRIM_SET");
        sc.OnRecvException += (s, d) => Console.WriteLine($"EXCEPTION {d.dwException}");
        var t = Task.Run(() => { while (true) { ev.WaitOne(100); try { sc.ReceiveMessage(); } catch { } } });
        Thread.Sleep(1000);
        Console.WriteLine($"vorher trimDeg={v[0]:F3} trimPct={v[1]:F3} pitch={v[2]:F2} vs={v[3]:F0}");
        void Send(EVT id, uint data) => sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, id, data, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        if (mode == "var") { sc.AddToDataDefinition((DEF)930, "ELEVATOR TRIM POSITION", "degrees", SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED); sc.RegisterDataDefineStruct<double>((DEF)930); sc.SetDataOnSimObject((DEF)930, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, value); }
        else if (mode == "axis") Send((EVT)960, unchecked((uint)(int)Math.Round(value * 16383)));
        else if (mode == "set") Send((EVT)963, unchecked((uint)(int)Math.Round(value * 16383)));
        else for (int i = 0; i < (int)value; i++) { Send(mode == "up" ? (EVT)961 : (EVT)962, 0); Thread.Sleep(100); }
        var sw = Stopwatch.StartNew();
        while (sw.Elapsed.TotalSeconds < seconds)
        {
            Thread.Sleep(500);
            Console.WriteLine($"{sw.Elapsed.TotalSeconds:F1} s trimDeg={v[0]:F3} trimPct={v[1]:F3} pitch={v[2]:F2} vs={v[3]:F0}");
        }
    }
    // Bodentest: Parkbremse loesen, Vollschub, ab startIas das Hoehenruder per AXIS_ELEVATOR_SET ziehen (pull > 0 = Nase hoch) und Nick/IAS ausgeben.
    static void TakeoffTest(double startIas, double pull, double seconds)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("aftako", IntPtr.Zero, 0, ev, 0);
        double ias = 0, pitch = 0, elev = 0, agl = 0;
        string[] n = { "AIRSPEED INDICATED", "PLANE PITCH DEGREES", "ELEVATOR POSITION", "PLANE ALT ABOVE GROUND" };
        string[] u = { "knots", "degrees", "position", "feet" };
        for (int i = 0; i < 4; i++) { sc.AddToDataDefinition((DEF)930 + i, n[i], u[i], SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED); sc.RegisterDataDefineStruct<double>((DEF)930 + i); }
        sc.OnRecvSimobjectData += (s, d) => { int i = (int)d.dwRequestID - 930; double x = (double)d.dwData[0]; if (i == 0) ias = x; else if (i == 1) pitch = x; else if (i == 2) elev = x; else agl = x; };
        for (int i = 0; i < 4; i++) sc.RequestDataOnSimObject((REQ)(930 + i), (DEF)(930 + i), SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.VISUAL_FRAME, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        sc.MapClientEventToSimEvent((EVT)956, "AXIS_ELEVATOR_SET");
        sc.MapClientEventToSimEvent((EVT)957, "THROTTLE_SET");
        sc.MapClientEventToSimEvent((EVT)958, "PARKING_BRAKE_SET");
        var t = Task.Run(() => { while (true) { ev.WaitOne(100); try { sc.ReceiveMessage(); } catch { } } });
        Thread.Sleep(1000);
        sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)958, 0u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        var sw = Stopwatch.StartNew(); int last = -1;
        while (sw.Elapsed.TotalSeconds < seconds)
        {
            sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)957, 16383u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            if (ias >= startIas) sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)956, unchecked((uint)(int)Math.Round(-pull * 16383)), (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            Thread.Sleep(100);
            if ((int)sw.Elapsed.TotalSeconds != last) { last = (int)sw.Elapsed.TotalSeconds; Console.WriteLine($"{last} s ias={ias:F0} pitch={pitch:F2} elev={elev:F2} agl={agl:F0}"); }
            if (agl > 200) break;
        }
        sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)956, 0u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)957, 0u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)958, 1u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
    }
    static void Dmg()
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afdmg", IntPtr.Zero, 0, ev, 0);
        var items = new List<(string n, string u)> {
            ("GEAR DAMAGE BY SPEED","bool"),("GEAR SPEED EXCEEDED","bool"),("GEAR STEER ANGLE:0","degrees"),("GEAR POSITION:0","percent over 100"),("GEAR POSITION:1","percent over 100"),("GEAR POSITION:2","percent over 100"),
            ("CONTACT POINT COMPRESSION:0","position"),("CONTACT POINT COMPRESSION:1","position"),("CONTACT POINT COMPRESSION:2","position"),
            ("CONTACT POINT IS ON GROUND:0","bool"),("CONTACT POINT IS ON GROUND:1","bool"),("CONTACT POINT IS ON GROUND:2","bool"),
            ("WHEEL RPM:0","rpm"),("WHEEL RPM:1","rpm"),("WHEEL RPM:2","rpm"),
            ("PLANE ALT ABOVE GROUND","feet"),("SURFACE CONDITION","enum"),("AMBIENT PRECIP STATE","mask"),("ENG ON FIRE:1","bool"),("PLANE IN PARKING STATE","bool"),
            ("RUDDER POSITION","position"),("RUDDER TRIM PCT","percent over 100"),("BRAKE LEFT POSITION","position"),("BRAKE RIGHT POSITION","position"),("BRAKE PARKING POSITION","bool") };
        foreach (var (n, u) in items) sc.AddToDataDefinition((DEF)700, n, u, SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<DmgData>((DEF)700);
        sc.OnRecvSimobjectData += (s, d) => { var o = (DmgData)d.dwData[0]; var a = o.v; for (int i = 0; i < items.Count; i++) Console.WriteLine($"{items[i].n} = {a[i]:F3}"); Environment.Exit(0); };
        sc.OnRecvException += (s, d) => Console.WriteLine($"EXCEPTION {d.dwException} Index={d.dwIndex}");
        for (int i = 0; i < items.Count; i++) sc.RequestDataOnSimObject((REQ)(700 + i), (DEF)(700 + i), SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.ONCE, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        for (int i = 0; i < 50; i++) { ev.WaitOne(200); try { sc.ReceiveMessage(); } catch { } }
    }
    [StructLayout(LayoutKind.Sequential, Pack = 1)]
    struct DmgData { [MarshalAs(UnmanagedType.ByValArray, SizeConst = 25)] public double[] v; }
    // mode "atr"/"atr72": Die ATR ignoriert THROTTLE_SET; der Leerlauf kommt per THROTTLEn_AXIS_SET_EX1 (Achse 0 = Flight Idle), das Fahrwerk per GEAR_DOWN.
    static void Reset(double trim = 3.0, double flaps = -1, string mode = "")
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afreset", IntPtr.Zero, 0, ev, 0);
        sc.AddToDataDefinition(DEF.Write, "Initial Position", null, SIMCONNECT_DATATYPE.INITPOSITION, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<SIMCONNECT_DATA_INITPOSITION>(DEF.Write);
        var pos = new SIMCONNECT_DATA_INITPOSITION { Latitude = 53.545681, Longitude = 7.649905, Altitude = 28.3, Pitch = 0, Bank = 0, Heading = 77.78, OnGround = 1, Airspeed = 0 };
        sc.SetDataOnSimObject(DEF.Write, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, pos);
        Thread.Sleep(1500);
        void SetD(int id, string name, string unit, double val)
        {
            sc.AddToDataDefinition((DEF)id, name, unit, SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
            sc.RegisterDataDefineStruct<double>((DEF)id);
            sc.SetDataOnSimObject((DEF)id, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, val);
        }
        SetD(10, "GENERAL ENG THROTTLE LEVER POSITION:1", "percent", 0);
        sc.MapClientEventToSimEvent((EVT)950, "THROTTLE_SET");
        sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)950, 0u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        SetD(11, "ELEVATOR TRIM POSITION", "degrees", trim);
                if (flaps >= 0) SetD(30, "FLAPS HANDLE INDEX", "number", flaps);
        SetD(12, "AILERON TRIM PCT", "percent over 100", 0);
        for (int i = 0; i < 4; i++)
        {
            SetD(13 + i, "BRAKE PARKING POSITION", "bool", 1);
            SetD(20 + i, "GENERAL ENG THROTTLE LEVER POSITION:1", "percent", 0);
            Thread.Sleep(700);
        }
        // Bei manchen Modellen setzt die SimVar die Parkbremse nicht (Exception 20); dann wirkt nur PARKING_BRAKE_SET. Bei der Longitude hat die SimVar gewirkt, dort kippt das Event.
        double park = -1;
        sc.AddToDataDefinition((DEF)40, "BRAKE PARKING POSITION", "bool", SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<double>((DEF)40);
        sc.OnRecvSimobjectData += (s, d) => { park = (double)d.dwData[0]; };
        sc.RequestDataOnSimObject((REQ)40, (DEF)40, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.ONCE, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        for (int i = 0; i < 20 && park < 0; i++) { ev.WaitOne(250); try { sc.ReceiveMessage(); } catch { } }
        if (park == 0)
        {
            sc.MapClientEventToSimEvent((EVT)951, "PARKING_BRAKE_SET");
            sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)951, 1u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            Thread.Sleep(500);
            Console.WriteLine("parking brake set by event");
        }
        if (mode is "atr" or "atr72")
        {
            for (int pass = 0; pass < 3; pass++)
            {
                for (int engine = 1; engine <= 2; engine++)
                {
                    EVT eventId = (EVT)(970 + engine);
                    sc.MapClientEventToSimEvent(eventId, $"THROTTLE{engine}_AXIS_SET_EX1");
                    sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, eventId, 0u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
                }
                Thread.Sleep(400);
            }
            sc.MapClientEventToSimEvent((EVT)975, "GEAR_DOWN");
            sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)975, 0u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            Thread.Sleep(500);
            Console.WriteLine("ATR: Hebel Flight Idle (EX1 0), Fahrwerk aus");
        }
        else GearLeverInput(1);
        Console.WriteLine("reset done");
    }
    // place <lat> <lon> <altFt> <hdgTrue> [trimGrad]: setzt das Flugzeug am Boden auf eine Bahnposition (Fahrt 0) und sichert es (ATR: Hebel Bodenleerlauf, Parkbremse).
    // Wirkt auch bei pausiertem Simulator; der Aufrufer hebt die Pause danach auf.
    static void Place(double lat, double lon, double altFeet, double headingTrue, double trim)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afplace", IntPtr.Zero, 0, ev, 0);
        sc.AddToDataDefinition(DEF.Write, "Initial Position", null, SIMCONNECT_DATATYPE.INITPOSITION, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<SIMCONNECT_DATA_INITPOSITION>(DEF.Write);
        var pos = new SIMCONNECT_DATA_INITPOSITION { Latitude = lat, Longitude = lon, Altitude = altFeet, Pitch = 0, Bank = 0, Heading = headingTrue, OnGround = 1, Airspeed = 0 };
        sc.SetDataOnSimObject(DEF.Write, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, pos);
        Thread.Sleep(1000);
        void SetD(int id, string name, string unit, double val)
        {
            sc.AddToDataDefinition((DEF)id, name, unit, SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
            sc.RegisterDataDefineStruct<double>((DEF)id);
            sc.SetDataOnSimObject((DEF)id, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, val);
        }
        // ATR: Bodenleerlauf (Achse -7800 = Hebel 0); Flight Idle (Achse 0) rollt das Flugzeug ohne Bremse an.
        for (int pass = 0; pass < 3; pass++)
        {
            for (int engine = 1; engine <= 2; engine++)
            {
                EVT eventId = (EVT)(980 + engine);
                sc.MapClientEventToSimEvent(eventId, $"THROTTLE{engine}_AXIS_SET_EX1");
                sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, eventId, unchecked((uint)-7800), (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            }
            Thread.Sleep(300);
        }
        SetD(11, "ELEVATOR TRIM POSITION", "degrees", trim);
        SetD(12, "AILERON TRIM PCT", "percent over 100", 0);
        sc.MapClientEventToSimEvent((EVT)985, "GEAR_DOWN");
        sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)985, 0u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        double park = -1;
        sc.AddToDataDefinition((DEF)40, "BRAKE PARKING POSITION", "bool", SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<double>((DEF)40);
        sc.OnRecvSimobjectData += (s, d) => { park = (double)d.dwData[0]; };
        var pump = Task.Run(() => { while (true) { ev.WaitOne(100); try { sc.ReceiveMessage(); } catch { } } });
        sc.RequestDataOnSimObject((REQ)40, (DEF)40, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.ONCE, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        for (int i = 0; i < 20 && park < 0; i++) Thread.Sleep(250);
        Console.WriteLine($"parking brake vor Setzen: {park}");
        if (park != 1)
        {
            SetInputByName("HANDLING_LANDING_GEAR_SWITCH_PARKINGBRAKE", 1);
            Thread.Sleep(500);
            park = -1;
            sc.RequestDataOnSimObject((REQ)40, (DEF)40, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.ONCE, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
            for (int i = 0; i < 20 && park < 0; i++) Thread.Sleep(250);
            Console.WriteLine($"parking brake nach Setzen: {park}");
        }
        Console.WriteLine("place done");
    }
    static void SetInputByName(string name, double value)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afinput", IntPtr.Zero, 0, ev, 0);
        ulong hash = 0;
        sc.OnRecvEnumerateInputEvents += (s, d) =>
        {
            foreach (var o in d.rgData)
            {
                var x = (SIMCONNECT_INPUT_EVENT_DESCRIPTOR)o;
                if (x.Name == name) hash = x.Hash;
            }
        };
        var t = Task.Run(() => { while (true) { ev.WaitOne(300); try { sc.ReceiveMessage(); } catch { } } });
        Thread.Sleep(1000);
        sc.EnumerateInputEvents((REQ)9);
        for (int i = 0; i < 20 && hash == 0; i++) Thread.Sleep(250);
        if (hash != 0) { sc.SetInputEvent(hash, value); Thread.Sleep(500); Console.WriteLine($"input event {name} = {value}"); }
        else Console.WriteLine($"input event {name} nicht gefunden");
    }
    // Bei Airlinern wirken GEAR_UP/GEAR_DOWN nicht, nur der Input-Event AIRLINER_GEAR_LEVER (0 = ein, 1 = aus). Andere Flugzeuge kennen ihn nicht.
    static void GearLeverInput(double value)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afgearie", IntPtr.Zero, 0, ev, 0);
        ulong hash = 0;
        sc.OnRecvOpen += (s, d) => { };
        sc.OnRecvEnumerateInputEvents += (s, d) =>
        {
            foreach (var o in d.rgData)
            {
                var x = (SIMCONNECT_INPUT_EVENT_DESCRIPTOR)o;
                if (x.Name == "AIRLINER_GEAR_LEVER") hash = x.Hash;
            }
        };
        var t = Task.Run(() => { while (true) { ev.WaitOne(300); try { sc.ReceiveMessage(); } catch { } } });
        Thread.Sleep(1000);
        sc.EnumerateInputEvents((REQ)8);
        for (int i = 0; i < 20 && hash == 0; i++) Thread.Sleep(250);
        if (hash != 0)
        {
            // Dreistufiger Hebel: 0 = ein, 1 = neutral (ohne Wirkung), 2 = aus; die Aufrufer meinen mit 1 "aus".
            if (value == 1) value = 2;
            sc.SetInputEvent(hash, value); Thread.Sleep(500); Console.WriteLine("gear lever input " + value);
        }
        else Console.WriteLine("gear lever input event AIRLINER_GEAR_LEVER nicht gefunden");
    }
    // Setzt das Flugzeug fliegend an eine Position (Wiederaufnahme eines Flugtests ab einer Phase).
    static void Air(double lat, double lon, double altFeet, double headingTrue, double iasKnots, double throttle, double trim, string mode)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afair", IntPtr.Zero, 0, ev, 0);
        sc.AddToDataDefinition(DEF.Write, "Initial Position", null, SIMCONNECT_DATATYPE.INITPOSITION, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<SIMCONNECT_DATA_INITPOSITION>(DEF.Write);
        var pos = new SIMCONNECT_DATA_INITPOSITION { Latitude = lat, Longitude = lon, Altitude = altFeet, Pitch = 0, Bank = 0, Heading = headingTrue, OnGround = 0, Airspeed = (uint)Math.Round(iasKnots) };
        sc.SetDataOnSimObject(DEF.Write, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, pos);
        Console.WriteLine($"[Trim-Diag] Versetzt: utcMs={DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}");
        Thread.Sleep(1500);
        if (mode == "pos") { Console.WriteLine("air done (nur Position)"); return; }
        void SetD(int id, string name, string unit, double val)
        {
            sc.AddToDataDefinition((DEF)id, name, unit, SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
            sc.RegisterDataDefineStruct<double>((DEF)id);
            sc.SetDataOnSimObject((DEF)id, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, val);
        }
        SetD(11, "ELEVATOR TRIM POSITION", "degrees", trim);
        Console.WriteLine($"[Trim-Diag] Versetzprobe: utcMs={DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()} trimSollDeg={trim:F4} path=SimVar");
        bool atr = mode is "atr" or "atr72";
        if (atr)
        {
            double[] levers = mode == "atr72" ? [0, 23.0, 47.4, 61.0, 72.8] : [0, 21.8, 44.9, 56.5, 64.1];
            int[] axes = [-7800, 0, 8192, 12000, 16383];
            double target = Math.Clamp(throttle, levers[0], levers[^1]);
            int i = 1;
            while (target > levers[i]) i++;
            int axis = (int)Math.Round(axes[i - 1] + (axes[i] - axes[i - 1]) *
                (target - levers[i - 1]) / (levers[i] - levers[i - 1]));
            for (int engine = 1; engine <= 2; engine++)
            {
                EVT eventId = (EVT)(963 + engine);
                sc.MapClientEventToSimEvent(eventId, $"THROTTLE{engine}_AXIS_SET_EX1");
                sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, eventId, unchecked((uint)axis), (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            }
            Console.WriteLine($"ATR EX1: Sollhebel {target:F1}%, Achse {axis}");
        }
        else
        {
        SetD(10, "GENERAL ENG THROTTLE LEVER POSITION:1", "percent", throttle);
        // Der Jet ignoriert den SimVar-Hebel, Schub kommt nur per THROTTLE1_SET (wie in ThrottleOutput).
        // Zweimotorige Modelle: beide Hebel setzen, sonst bleibt Motor 2 auf Leerlauf, bis die A/THR ihn nachzieht.
        sc.MapClientEventToSimEvent((EVT)961, "THROTTLE1_SET");
        sc.MapClientEventToSimEvent((EVT)963, "THROTTLE2_SET");
        for (int i = 0; i < 6; i++)
        {
            uint throttleValue = (uint)Math.Round(Math.Min(100.0, throttle / 0.96) * 163.83);
            sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)961, throttleValue, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)963, throttleValue, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            Thread.Sleep(250);
        }
        }
        SetD(12, "FLAPS HANDLE INDEX", "number", 0);
        // Manche Modelle ignorieren den SimVar-Schreibzugriff (Hebel bleibt auf Startstufe); nur das Standard-Event fährt die Klappen ein.
        sc.MapClientEventToSimEvent((EVT)962, "FLAPS_UP");
        sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)962, 0u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        SetD(13, "BRAKE PARKING POSITION", "bool", 0);
        sc.MapClientEventToSimEvent((EVT)960, "GEAR_UP");
        sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)960, 0u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        Thread.Sleep(1500);
        if (mode == "down") { GearLeverInput(1); Console.WriteLine("air done (gear down requested)"); return; }
        if (!atr) GearLeverInput(0);
        Console.WriteLine("air done");
    }
    static void SimVarRead(string[] args)
    {
        // Aufruf: probe simvar "NAME|einheit" "NAME|einheit" ... (Zahlenwerte, einmal je Sekunde, 3 Messungen)
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afsimvar", IntPtr.Zero, 0, ev, 0);
        string[] names = args.Skip(1).Select(a => a.Split('|')[0]).ToArray();
        double[] v = new double[names.Length];
        for (int i = 0; i < names.Length; i++)
        {
            sc.AddToDataDefinition((DEF)(700 + i), names[i], args[i + 1].Split('|')[1], SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
            sc.RegisterDataDefineStruct<double>((DEF)(700 + i));
        }
        sc.OnRecvSimobjectData += (s, d) =>
        {
            int i = (int)d.dwRequestID - 700;
            if (i >= 0 && i < v.Length) v[i] = (double)d.dwData[0];
        };
        sc.OnRecvException += (s, d) => Console.WriteLine("exc " + d.dwException + " idx=" + d.dwIndex);
        for (int i = 0; i < names.Length; i++)
            sc.RequestDataOnSimObject((REQ)(700 + i), (DEF)(700 + i), SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.ONCE, SIMCONNECT_DATA_REQUEST_FLAG.DEFAULT, 0, 0, 0);
        var sw = Stopwatch.StartNew();
        while (sw.Elapsed.TotalSeconds < 2.0) { if (ev.WaitOne(100)) sc.ReceiveMessage(); }
        Console.WriteLine(string.Join("  ", names.Select((n, i) => n + "=" + v[i].ToString("G6", System.Globalization.CultureInfo.InvariantCulture))));
    }
    static void Main(string[] args)
    {
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = System.Globalization.CultureInfo.InvariantCulture; System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        if (args.Length > 0 && args[0] == "pause") { Environment.ExitCode = Pause(args.Length == 2 ? args[1] : ""); return; }
        if (args.Length > 4 && args[0] == "place") { Place(double.Parse(args[1]), double.Parse(args[2]), double.Parse(args[3]), double.Parse(args[4]), args.Length > 5 ? double.Parse(args[5]) : 1.0); return; }
        if (args.Length > 0 && args[0] == "reset") { Reset(args.Length > 1 ? double.Parse(args[1]) : 3.0, args.Length > 2 ? double.Parse(args[2]) : -1, args.Length > 3 ? args[3] : ""); return; }
        if (args.Length > 0 && args[0] == "engine") { EngineStart(); return; }
        if (args.Length > 1 && args[0] == "gearlever") { GearLeverInput(double.Parse(args[1])); return; }
        if (args.Length > 3 && args[0] == "ies") { IeScript(args[1], args[2], double.Parse(args[3])); return; }
        if (args.Length > 2 && args[0] == "iew") { InputEventWatch(args[1], double.Parse(args[2])); return; }
        if (args.Length > 1 && args[0] == "athr") { AthrDiag(double.Parse(args[1])); return; }
        if (args.Length > 1 && args[0] == "apread") { ApRead(double.Parse(args[1]), args.Length > 2 ? args[2] : ""); return; }
                if (args.Length > 2 && args[0] == "arm") { ArmTest(args[1], uint.Parse(args[2])); return; }
                if (args.Length > 1 && args[0] == "spoil") { SpoilRead(double.Parse(args[1])); return; }
                if (args.Length > 2 && args[0] == "hold") { Hold(double.Parse(args[1]), double.Parse(args[2])); return; }
        if (args.Length > 2 && args[0] == "svwatch") { SvWatch(double.Parse(args[1]), args[2]); return; }
        if (args.Length > 4 && args[0] == "rolltest") { RollTest(args[1], args[2], int.Parse(args[3]), double.Parse(args[4]), args.Length > 5 ? args[5] : ""); return; }
        if (args.Length > 4 && args[0] == "exsweep") { ExSweep(int.Parse(args[1]), int.Parse(args[2]), int.Parse(args[3]), double.Parse(args[4])); return; }
        if (args.Length > 3 && args[0] == "axishold") { AxisHold(int.Parse(args[1]), int.Parse(args[2]), double.Parse(args[3])); return; }
        if (args.Length > 7 && args[0] == "air") { Air(double.Parse(args[1]), double.Parse(args[2]), double.Parse(args[3]), double.Parse(args[4]), double.Parse(args[5]), double.Parse(args[6]), double.Parse(args[7]), args.Length > 8 ? args[8] : ""); return; }
        if (args.Length > 0 && args[0] == "model") { Model(); return; }
        if (args.Length > 0 && args[0] == "dmg") { Dmg(); return; }
        if (args.Length > 3 && args[0] == "tako") { TakeoffTest(double.Parse(args[1]), double.Parse(args[2]), double.Parse(args[3])); return; }
        if (args.Length > 3 && args[0] == "trim") { TrimTest(args[1], double.Parse(args[2]), double.Parse(args[3])); return; }
        if (args.Length > 3 && args[0] == "elev") { ElevTest(args[1], double.Parse(args[2]), double.Parse(args[3]), args.Length > 4 ? args[4] : "elevator"); return; }
        if (args.Length > 0 && args[0] == "repair")
        {
            var rev = new AutoResetEvent(false);
            SimConnect rs = new("afrepair", IntPtr.Zero, 0, rev, 0);
            rs.MapClientEventToSimEvent((EVT)970, "REPAIR_AND_REFUEL");
            Thread.Sleep(500);
            rs.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)970, 0u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            Thread.Sleep(2000);
            Console.WriteLine("repair sent");
            return;
        }
        if (args.Length > 2 && args[0] == "flt")
        {
            var fev = new AutoResetEvent(false);
            SimConnect fs = new("afflt", IntPtr.Zero, 0, fev, 0);
            fs.OnRecvException += (s, d) => Console.WriteLine("exc " + d.dwException);
            fs.OnRecvQuit += (s, d) => Console.WriteLine("quit");
            Thread.Sleep(500);
            if (args[1] == "save") fs.FlightSave(args[2], "probe", "probe", 0);
            else fs.FlightLoad(args[2]);
            for (int i = 0; i < 10; i++) { fev.WaitOne(500); try { fs.ReceiveMessage(); } catch { } }
            Console.WriteLine("flt " + args[1] + " sent");
            return;
        }
        if (args.Length > 0 && args[0] == "rudtest") { RudTest(double.Parse(args[1]), double.Parse(args[2]), double.Parse(args[3])); return; }
        if (args.Length > 0 && args[0] == "gh") { GroundHeights(); return; }
        if (args.Length > 0 && args[0] == "brk") { Brk(args.Length > 1 ? args[1] : "none"); return; }
        if (args.Length > 0 && args[0] == "light") { Light(args); return; }
        if (args.Length > 0 && args[0] == "gear") { Gear(args.Length > 1 ? args[1] : "read"); return; }
        if (args.Length > 0 && args[0] == "ie") { InputEvents(args.Length > 1 ? args[1] : "", args.Length > 2 ? args[2] : ""); return; }
        if (args.Length > 1 && args[0] == "simvar") { SimVarRead(args); return; }
        if (args.Length > 0 && args[0] == "jet") { Jet(args.Length > 1 ? args[1] : "set", args.Length > 2 ? double.Parse(args[2]) : 50); return; }
        string path = args.Length > 0 ? args[0] : "log.csv";
        double seconds = args.Length > 1 ? double.Parse(args[1]) : 60;
        bool watchN1 = args.Length > 2 && args[2] == "watch-n1";
        var cts = new CancellationTokenSource();
        if (!args.Contains("no-debug"))
            Task.Run(() => DbgCapture(Path.ChangeExtension(path, ".dbg"), cts.Token));
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("aflog", IntPtr.Zero, 0, ev, 0);
        var w = new StreamWriter(path, false) { AutoFlush = true };
        w.WriteLine("t,lat,lon,alt,agl,ias,gs,hdgMag,hdgTrue,vs,pitch,bank,onGround,apMaster,thr,comb,elev,elevTrim,ail,ailTrim,rud,brkL,brkR,flaps,gndalt,turn,gforce,windSpd,windDir,windX,rudTrim,rudPedal,accX,steer,title,rpm,engType,utcMs,thr2,rpm2,nEng,gear,aoa,n1" + (watchN1 ? ",n1Second,n1Peak,n1AirPeak" : "") + ",simSeconds,gearCenter,gearLeft,gearRight,spoilers,windY");
        var sw = Stopwatch.StartNew();
        double peakN1 = 0;
        double airbornePeakN1 = 0;
        bool quit = false;
        sc.OnRecvQuit += (s, d) => quit = true;
        sc.OnRecvException += (s, d) => Console.WriteLine("exc " + d.dwException);
        sc.OnRecvSimobjectData += (s, d) =>
        {
            var v = (S)d.dwData[0];
            double frameN1 = Math.Max(v.n1, v.n1Second);
            peakN1 = Math.Max(peakN1, frameN1);
            if (v.onGround == 0)
                airbornePeakN1 = Math.Max(airbornePeakN1, frameN1);
            var c = System.Globalization.CultureInfo.InvariantCulture;
            string f(double x) => x.ToString("G7", c);
            string n1Watch = watchN1 ? $",{f(v.n1Second)},{peakN1.ToString("R", c)},{airbornePeakN1.ToString("R", c)}" : "";
            w.WriteLine(FormattableString.Invariant($"{sw.Elapsed.TotalSeconds:F2},{v.lat:F6},{v.lon:F6},{f(v.alt)},{f(v.agl)},{f(v.ias)},{f(v.gs)},{f(v.hdgMag)},{f(v.hdgTrue)},{f(v.vs)},{f(v.pitch)},{f(v.bank)},{v.onGround},{v.ap},{f(v.thr)},{v.comb},{f(v.elev)},{f(v.elevTrim)},{f(v.ail)},{f(v.ailTrim)},{f(v.rud)},{f(v.brkL)},{f(v.brkR)},{f(v.flaps)},{f(v.gndalt)},{f(v.turn)},{f(v.gforce)},{f(v.windSpd)},{f(v.windDir)},{f(v.windX)},{f(v.rudTrim)},{f(v.rudPedal)},{f(v.accX)},{f(v.steer)},{v.title},{f(v.rpm)},{v.engType},{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()},{f(v.thr2)},{f(v.rpm2)},{f(v.nEng)},{f(v.gear)},{f(v.aoa)},{f(v.n1)}{n1Watch},{v.simSeconds:F3},{f(v.gearCenter)},{f(v.gearLeft)},{f(v.gearRight)},{f(v.spoilers)},{f(v.windY)}"));
        };
        void Add(string n, string u) => sc.AddToDataDefinition(DEF.Read, n, u, SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.AddToDataDefinition(DEF.Read, "TITLE", null, SIMCONNECT_DATATYPE.STRING256, 0, SimConnect.SIMCONNECT_UNUSED);
        Add("PLANE LATITUDE", "degrees"); Add("PLANE LONGITUDE", "degrees"); Add("INDICATED ALTITUDE", "feet");
        Add("PLANE ALT ABOVE GROUND", "feet"); Add("AIRSPEED INDICATED", "knots"); Add("GROUND VELOCITY", "knots");
        Add("PLANE HEADING DEGREES MAGNETIC", "degrees"); Add("PLANE HEADING DEGREES TRUE", "degrees");
        Add("VERTICAL SPEED", "feet per minute"); Add("PLANE PITCH DEGREES", "degrees"); Add("PLANE BANK DEGREES", "degrees");
        Add("SIM ON GROUND", "bool"); Add("AUTOPILOT MASTER", "bool"); Add("GENERAL ENG THROTTLE LEVER POSITION:1", "percent");
        Add("ENG COMBUSTION:1", "bool"); Add("ELEVATOR POSITION", "percent"); Add("ELEVATOR TRIM POSITION", "degrees");
        Add("AILERON POSITION", "percent"); Add("AILERON TRIM PCT", "percent"); Add("RUDDER POSITION", "percent");
        Add("BRAKE LEFT POSITION", "position"); Add("BRAKE RIGHT POSITION", "position"); Add("FLAPS HANDLE INDEX", "number");
        Add("GROUND ALTITUDE", "feet"); Add("TURN INDICATOR RATE", "degrees per second"); Add("G FORCE", "gforce");
        Add("AMBIENT WIND VELOCITY", "knots"); Add("AMBIENT WIND DIRECTION", "degrees"); Add("AMBIENT WIND X", "knots");
        Add("RUDDER TRIM PCT", "percent"); Add("RUDDER PEDAL POSITION", "percent"); Add("ACCELERATION BODY X", "feet per second squared"); Add("STEER INPUT CONTROL", "percent");
        Add("GENERAL ENG RPM:1", "rpm"); Add("ENGINE TYPE", "enum");
                Add("GENERAL ENG THROTTLE LEVER POSITION:2", "percent"); Add("GENERAL ENG RPM:2", "rpm"); Add("NUMBER OF ENGINES", "number");
        Add("GEAR TOTAL PCT EXTENDED", "percent over 100");
        Add("INCIDENCE ALPHA", "degrees"); Add("TURB ENG N1:1", "percent"); Add("TURB ENG N1:2", "percent");
        Add("ABSOLUTE TIME", "seconds");
        Add("GEAR CENTER POSITION", "percent over 100"); Add("GEAR LEFT POSITION", "percent over 100"); Add("GEAR RIGHT POSITION", "percent over 100");
        Add("SPOILERS HANDLE POSITION", "percent over 100");
        Add("AMBIENT WIND Y", "knots");
        sc.RegisterDataDefineStruct<S>(DEF.Read);
        sc.RequestDataOnSimObject(REQ.Read, DEF.Read, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.SIM_FRAME, 0, 0, watchN1 ? 0u : 3u, 0);
        while (!quit && sw.Elapsed.TotalSeconds < seconds)
            if (ev.WaitOne(200)) sc.ReceiveMessage();
        cts.Cancel();
        w.Dispose();
        Console.WriteLine("done " + path);
    }
}







