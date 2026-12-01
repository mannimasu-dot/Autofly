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
        elev, elevTrim, ail, ailTrim, rud, brkL, brkR, flaps, gndalt, turn, gforce, windSpd, windDir, windX, rudTrim, rudPedal, accX, steer, rpm, engType;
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
    struct GearData { public double handle, total, flapsPct, flapsIdx, retract, agl, ias, lead; }
    static void Gear(string mode)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afgear", IntPtr.Zero, 0, ev, 0);
        string[] names = { "GEAR HANDLE POSITION", "GEAR TOTAL PCT EXTENDED", "TRAILING EDGE FLAPS LEFT PERCENT", "FLAPS HANDLE INDEX", "IS GEAR RETRACTABLE", "PLANE ALT ABOVE GROUND", "AIRSPEED INDICATED", "LEADING EDGE FLAPS LEFT PERCENT" };
        string[] units = { "bool", "percent over 100", "percent over 100", "number", "bool", "feet", "knots", "percent over 100" };
        for (int i = 0; i < names.Length; i++)
            sc.AddToDataDefinition((DEF)500, names[i], units[i], SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<GearData>((DEF)500);
        sc.OnRecvSimobjectData += (s, d) => { var g = (GearData)d.dwData[0]; Console.WriteLine($"gearHandle={g.handle:F0} gearTotal={g.total:F2} flapsPct={g.flapsPct:F2} flapsIdx={g.flapsIdx:F0} lead={g.lead:F2} retr={g.retract:F0} agl={g.agl:F0} ias={g.ias:F0}"); };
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
        Thread.Sleep(10000);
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
        var t = Task.Run(() => { while (true) { ev.WaitOne(500); try { sc.ReceiveMessage(); } catch { } } });
        Thread.Sleep(3000);
        Console.WriteLine("-- combo " + combo);
        for (int i = 0; i < 80; i++)
        {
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
            Thread.Sleep(100);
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
        var sw = Stopwatch.StartNew();
        uint v = (uint)Math.Round(Math.Min(100.0, thr / 0.96) * 163.83);
        while (sw.Elapsed.TotalSeconds < seconds)
        {
            sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)951, v, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            Thread.Sleep(100);
        }
    }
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
    static void Reset(double trim = 3.0, double flaps = -1)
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
        // A310: Die SimVar setzt die Parkbremse nicht (Exception 20); dann wirkt nur PARKING_BRAKE_SET. Bei der Longitude hat die SimVar gewirkt, dort kippt das Event.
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
        GearLeverInput(1);
        Console.WriteLine("reset done");
    }
    // A310: GEAR_UP/GEAR_DOWN wirken nicht, nur der Input-Event AIRLINER_GEAR_LEVER (0 = ein, 1 = aus). Andere Flugzeuge kennen ihn nicht.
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
        if (hash != 0) { sc.SetInputEvent(hash, value); Thread.Sleep(500); Console.WriteLine("gear lever input " + value); }
    }
    // Setzt das Flugzeug fliegend an eine Position (Wiederaufnahme eines Flugtests ab einer Phase).
    static void Air(double lat, double lon, double altFeet, double headingTrue, double iasKnots, double throttle, double trim, bool gearDown = false)
    {
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("afair", IntPtr.Zero, 0, ev, 0);
        sc.AddToDataDefinition(DEF.Write, "Initial Position", null, SIMCONNECT_DATATYPE.INITPOSITION, 0, SimConnect.SIMCONNECT_UNUSED);
        sc.RegisterDataDefineStruct<SIMCONNECT_DATA_INITPOSITION>(DEF.Write);
        var pos = new SIMCONNECT_DATA_INITPOSITION { Latitude = lat, Longitude = lon, Altitude = altFeet, Pitch = 0, Bank = 0, Heading = headingTrue, OnGround = 0, Airspeed = (uint)Math.Round(iasKnots) };
        sc.SetDataOnSimObject(DEF.Write, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, pos);
        Thread.Sleep(1500);
        void SetD(int id, string name, string unit, double val)
        {
            sc.AddToDataDefinition((DEF)id, name, unit, SIMCONNECT_DATATYPE.FLOAT64, 0, SimConnect.SIMCONNECT_UNUSED);
            sc.RegisterDataDefineStruct<double>((DEF)id);
            sc.SetDataOnSimObject((DEF)id, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_DATA_SET_FLAG.DEFAULT, val);
        }
        SetD(11, "ELEVATOR TRIM POSITION", "degrees", trim);
        SetD(10, "GENERAL ENG THROTTLE LEVER POSITION:1", "percent", throttle);
        // Der Jet ignoriert den SimVar-Hebel, Schub kommt nur per THROTTLE1_SET (wie in ThrottleOutput).
        sc.MapClientEventToSimEvent((EVT)961, "THROTTLE1_SET");
        for (int i = 0; i < 6; i++)
        {
            sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)961, (uint)Math.Round(Math.Min(100.0, throttle / 0.96) * 163.83), (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
            Thread.Sleep(250);
        }
        SetD(12, "FLAPS HANDLE INDEX", "number", 0);
        SetD(13, "BRAKE PARKING POSITION", "bool", 0);
        sc.MapClientEventToSimEvent((EVT)960, "GEAR_UP");
        sc.TransmitClientEvent(SimConnect.SIMCONNECT_OBJECT_ID_USER, (EVT)960, 0u, (EVT)1, SIMCONNECT_EVENT_FLAG.GROUPID_IS_PRIORITY);
        Thread.Sleep(1500);
        if (gearDown) { GearLeverInput(1); Console.WriteLine("air done (gear down requested)"); return; }
        GearLeverInput(0);
        Console.WriteLine("air done");
    }
    static void Main(string[] args)
    {
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = System.Globalization.CultureInfo.InvariantCulture; System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;
        if (args.Length > 0 && args[0] == "reset") { Reset(args.Length > 1 ? double.Parse(args[1]) : 3.0, args.Length > 2 ? double.Parse(args[2]) : -1); return; }
        if (args.Length > 0 && args[0] == "engine") { EngineStart(); return; }
                if (args.Length > 2 && args[0] == "hold") { Hold(double.Parse(args[1]), double.Parse(args[2])); return; }
        if (args.Length > 7 && args[0] == "air") { Air(double.Parse(args[1]), double.Parse(args[2]), double.Parse(args[3]), double.Parse(args[4]), double.Parse(args[5]), double.Parse(args[6]), double.Parse(args[7]), args.Length > 8 && args[8] == "down"); return; }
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
        if (args.Length > 0 && args[0] == "jet") { Jet(args.Length > 1 ? args[1] : "set", args.Length > 2 ? double.Parse(args[2]) : 50); return; }
        string path = args.Length > 0 ? args[0] : "log.csv";
        double seconds = args.Length > 1 ? double.Parse(args[1]) : 60;
        var cts = new CancellationTokenSource();
        Task.Run(() => DbgCapture(Path.ChangeExtension(path, ".dbg"), cts.Token));
        var ev = new AutoResetEvent(false);
        SimConnect sc = new("aflog", IntPtr.Zero, 0, ev, 0);
        var w = new StreamWriter(path, false) { AutoFlush = true };
        w.WriteLine("t,lat,lon,alt,agl,ias,gs,hdgMag,hdgTrue,vs,pitch,bank,onGround,apMaster,thr,comb,elev,elevTrim,ail,ailTrim,rud,brkL,brkR,flaps,gndalt,turn,gforce,windSpd,windDir,windX,rudTrim,rudPedal,accX,steer,title,rpm,engType");
        var sw = Stopwatch.StartNew();
        bool quit = false;
        sc.OnRecvQuit += (s, d) => quit = true;
        sc.OnRecvException += (s, d) => Console.WriteLine("exc " + d.dwException);
        sc.OnRecvSimobjectData += (s, d) =>
        {
            var v = (S)d.dwData[0];
            var c = System.Globalization.CultureInfo.InvariantCulture;
            string f(double x) => x.ToString("G7", c);
            w.WriteLine($"{sw.Elapsed.TotalSeconds:F2},{v.lat:F6},{v.lon:F6},{f(v.alt)},{f(v.agl)},{f(v.ias)},{f(v.gs)},{f(v.hdgMag)},{f(v.hdgTrue)},{f(v.vs)},{f(v.pitch)},{f(v.bank)},{v.onGround},{v.ap},{f(v.thr)},{v.comb},{f(v.elev)},{f(v.elevTrim)},{f(v.ail)},{f(v.ailTrim)},{f(v.rud)},{f(v.brkL)},{f(v.brkR)},{f(v.flaps)},{f(v.gndalt)},{f(v.turn)},{f(v.gforce)},{f(v.windSpd)},{f(v.windDir)},{f(v.windX)},{f(v.rudTrim)},{f(v.rudPedal)},{f(v.accX)},{f(v.steer)},{v.title},{f(v.rpm)},{v.engType}");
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
        sc.RegisterDataDefineStruct<S>(DEF.Read);
        sc.RequestDataOnSimObject(REQ.Read, DEF.Read, SimConnect.SIMCONNECT_OBJECT_ID_USER, SIMCONNECT_PERIOD.SIM_FRAME, 0, 0, 3, 0);
        while (!quit && sw.Elapsed.TotalSeconds < seconds)
            if (ev.WaitOne(200)) sc.ReceiveMessage();
        cts.Cancel();
        w.Dispose();
        Console.WriteLine("done " + path);
    }
}







