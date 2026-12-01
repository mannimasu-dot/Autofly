using System.Globalization;

namespace AutoFly;

public partial class AutoflyMain
{
    // Das Diagrammfenster wird nur auf diesem Rechner geöffnet.
    private const string FlightChartMachineName = "MANNI_PC";

    private FlightChartForm? flightChart;
    private System.Windows.Forms.Timer? flightChartTimer;
    private System.Windows.Forms.Timer? flightChartKeyTimer;
    private bool flightChartEnabled;
    private bool flightChartKeyDown;

    // Das Diagrammfenster entsteht erst, wenn Shift+Strg+Ö gedrückt wird (Ö = Keys.Oem3 im deutschen Layout).
    private void InitializeFlightChart()
    {
        if (!string.Equals(Environment.MachineName, FlightChartMachineName, StringComparison.OrdinalIgnoreCase))
            return;

        flightChartEnabled = true;
        tsbFlightChart.Visible = true;
        tsbFlightChart.Click += (_, _) => ShowFlightChart();
        FormClosed += (_, _) => CloseFlightChart();

        // Die Karte (WebView2) behält oft den Tastaturfokus; die Taste erreicht dann weder ProcessCmdKey noch KeyDown des
        // Formulars. Deshalb wird die Tastenkombination abgefragt, solange ein Fenster dieses Programms im Vordergrund ist.
        flightChartKeyTimer = new System.Windows.Forms.Timer { Interval = 50 };
        flightChartKeyTimer.Tick += FlightChartKeyTimer_Tick;
        flightChartKeyTimer.Start();
    }

    private void FlightChartKeyTimer_Tick(object? sender, EventArgs e)
    {
        bool pressed = (GetAsyncKeyState((int)Keys.ControlKey) & 0x8000) != 0 &&
            (GetAsyncKeyState((int)Keys.ShiftKey) & 0x8000) != 0 &&
            (GetAsyncKeyState((int)Keys.Oem3) & 0x8000) != 0;
        bool newPress = pressed && !flightChartKeyDown;
        flightChartKeyDown = pressed;
        if (!newPress)
            return;

        GetWindowThreadProcessId(GetForegroundWindow(), out uint processId);
        if (processId == (uint)Environment.ProcessId)
            ShowFlightChart();
    }

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern short GetAsyncKeyState(int virtualKey);

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [System.Runtime.InteropServices.DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);

    private void ShowFlightChart()
    {
        if (flightChart is { IsDisposed: false })
        {
            flightChart.Activate();
            return;
        }

        flightChart = new FlightChartForm();
        flightChart.FormClosed += (_, _) => StopFlightChartTimer();
        if (!flightChart.PlacementRestored)
        {
            Rectangle area = Screen.FromControl(this).WorkingArea;
            int x = Math.Min(Right, area.Right - flightChart.Width);
            int y = Math.Clamp(Top, area.Top, Math.Max(area.Top, area.Bottom - flightChart.Height));
            flightChart.Location = new Point(Math.Max(area.Left, x), y);
        }
        flightChart.Show(this);

        flightChartTimer = new System.Windows.Forms.Timer { Interval = 500 };
        flightChartTimer.Tick += FlightChartTimer_Tick;
        flightChartTimer.Start();
    }

    private void FlightChartTimer_Tick(object? sender, EventArgs e)
    {
        if (flightChart == null || flightChart.IsDisposed)
            return;
        if (Flight_Data.INDICATED_ALTITUDE.Value == null || Flight_Data.VERTICAL_SPEED.Value == null)
            return;

        double altitude = Convert.ToDouble(Flight_Data.INDICATED_ALTITUDE.Value, CultureInfo.InvariantCulture);
        double verticalSpeed = Convert.ToDouble(Flight_Data.VERTICAL_SPEED.Value, CultureInfo.InvariantCulture);
        // Kolbenmotor (ENGINE TYPE 0): Das Diagramm zeigt die Drehzahl, sonst die Schubhebelstellung.
        bool piston = Flight_Model.ENGINE_TYPE.Value is 0;
        DataItem powerItem = piston ? Flight_Data.GENERAL_ENG_RPM_1 : Flight_Data.GENERAL_ENG_THROTTLE_LEVER_POSITION_1;
        double? power = powerItem.Value is { } powerValue
            ? Convert.ToDouble(powerValue, CultureInfo.InvariantCulture) : null;
        flightChart.SetAircraft(Flight_Model.TITLE.Value as string);
        // Autostart und AutoLand-Direktanflug steuern ohne ALT-Regler; ihre Vorgabe steht in der Zielhöhe-Anzeige.
        double? target = autopilot?.ActiveTargetAltitudeFeet;
        if (target == null && (IsAutostartActive || autoLandDirectActive) && _targetAltitude > 0)
            target = _targetAltitude;
        flightChart.AddSample(altitude, verticalSpeed, target, power, piston);
    }

    // Vom Benutzer geschlossene Fenster werden von WinForms selbst freigegeben.
    private void StopFlightChartTimer()
    {
        flightChartTimer?.Stop();
        flightChartTimer?.Dispose();
        flightChartTimer = null;
        flightChart = null;
    }

    private void CloseFlightChart()
    {
        flightChartKeyTimer?.Stop();
        flightChartKeyTimer?.Dispose();
        flightChartKeyTimer = null;
        FlightChartForm? chartForm = flightChart;
        StopFlightChartTimer();
        if (chartForm is { IsDisposed: false })
        {
            chartForm.Close();
            chartForm.Dispose();
        }
    }
}
