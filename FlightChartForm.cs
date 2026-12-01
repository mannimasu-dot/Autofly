using System.Drawing.Drawing2D;
using System.Globalization;

namespace AutoFly;

// Durchlaufendes Diagramm (letzte 10 Minuten) für Höhe (links) und Vertikalgeschwindigkeit (rechts).
internal sealed class FlightChartForm : Form
{
    internal static readonly TimeSpan Window = TimeSpan.FromMinutes(10);

    private readonly ChartControl chart = new() { Dock = DockStyle.Fill };
    private readonly Panel toolbar = new() { Dock = DockStyle.Top, Height = 30 };
    private readonly Button imageButton = new() { Dock = DockStyle.Left, Width = 130, FlatStyle = FlatStyle.System };
    private readonly Label imageStatus = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true };

    // Fensterbilder werden fortlaufend nummeriert (FlightChart_0001.png, ...) und nie überschrieben.
    internal static string ImageDirectory { get; } = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AutoFly");

    private static string ImagePathFor(int number) =>
        Path.Combine(ImageDirectory, string.Create(CultureInfo.InvariantCulture, $"FlightChart_{number:0000}.png"));

    // Nächste freie Nummer aus den vorhandenen Dateien; der Zähler läuft über Neustarts hinweg weiter.
    private static int NextImageNumber()
    {
        int highest = 0;
        foreach (string file in Directory.EnumerateFiles(ImageDirectory, "FlightChart_*.png"))
        {
            string digits = Path.GetFileNameWithoutExtension(file)["FlightChart_".Length..];
            if (int.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out int number))
                highest = Math.Max(highest, number);
        }
        return highest + 1;
    }

    internal FlightChartForm()
    {
        FormBorderStyle = FormBorderStyle.SizableToolWindow;
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.Manual;
        ClientSize = new Size(760, 346);
        MinimumSize = new Size(360, 230);
        BackColor = Color.White;
        imageButton.Click += (_, _) => SaveImage();
        toolbar.Controls.Add(imageStatus);
        toolbar.Controls.Add(imageButton);
        Controls.Add(chart);
        Controls.Add(toolbar);
        ApplyLanguage();
        PlacementRestored = LoadPlacement();
        ResizeEnd += (_, _) => SavePlacement();
        FormClosing += (_, _) => SavePlacement();
    }

    /// <summary>true, wenn Position und Größe des letzten Laufs wiederhergestellt wurden.</summary>
    internal bool PlacementRestored { get; }

    private static string PlacementPath => Path.Combine(ImageDirectory, "chart-window.txt");

    private bool LoadPlacement()
    {
        try
        {
            string[] parts = File.ReadAllText(PlacementPath).Trim().Split(';');
            if (parts.Length != 4 ||
                !int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int x) ||
                !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int y) ||
                !int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int width) ||
                !int.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int height))
                return false;

            Rectangle bounds = new(x, y, Math.Max(width, MinimumSize.Width), Math.Max(height, MinimumSize.Height));
            // Titelleiste muss auf einem aktuell vorhandenen Bildschirm greifbar sein (z. B. nach Monitorwechsel).
            Rectangle titleBar = new(bounds.X, bounds.Y, bounds.Width, 24);
            if (!Screen.AllScreens.Any(screen => screen.WorkingArea.IntersectsWith(titleBar)))
                return false;
            Bounds = bounds;
            return true;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // Beim ersten Start ist noch nichts gespeichert; sonst gilt die Standardposition.
            return false;
        }
    }

    private void SavePlacement()
    {
        if (WindowState != FormWindowState.Normal)
            return;
        try
        {
            Directory.CreateDirectory(ImageDirectory);
            File.WriteAllText(PlacementPath, string.Create(CultureInfo.InvariantCulture,
                $"{Bounds.X};{Bounds.Y};{Bounds.Width};{Bounds.Height}"));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            System.Diagnostics.Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - Diagrammfenster-Position: {ex.Message}");
        }
    }

    protected override bool ShowWithoutActivation => true;

    private void SaveImage()
    {
        try
        {
            Directory.CreateDirectory(ImageDirectory);
            int number = NextImageNumber();
            string path = ImagePathFor(number);
            using Bitmap bitmap = new(Width, Height);
            DrawToBitmap(bitmap, new Rectangle(0, 0, Width, Height));
            using (Graphics g = Graphics.FromImage(bitmap))
            using (Font font = new(Font.FontFamily, 11f, FontStyle.Bold))
            {
                string label = Resources_DE.Format("FlightChart_ImageNumber", number);
                SizeF size = g.MeasureString(label, font);
                g.DrawString(label, font, Brushes.Black, (bitmap.Width - size.Width) / 2, bitmap.Height - size.Height - 2);
            }
            bitmap.Save(path, System.Drawing.Imaging.ImageFormat.Png);
            try { Clipboard.SetImage(bitmap); }
            catch (System.Runtime.InteropServices.ExternalException) { /* Zwischenablage belegt: die Datei genügt. */ }
            imageStatus.Text = Resources_DE.Format("FlightChart_ImageSaved", Path.GetFileName(path));
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or System.Runtime.InteropServices.ExternalException)
        {
            imageStatus.Text = Resources_DE.Format("FlightChart_ImageFailed", ex.Message);
        }
    }

    // power: Schub in Prozent, bei piston = true die Motordrehzahl in U/min.
    internal void AddSample(double altitudeFeet, double verticalSpeedFeetPerMinute, double? targetAltitudeFeet = null,
        double? power = null, bool piston = false) =>
        chart.AddSample(DateTime.UtcNow, altitudeFeet, verticalSpeedFeetPerMinute, targetAltitudeFeet, power, piston);

    internal void SetAircraft(string? aircraftTitle) => chart.SetAircraft(aircraftTitle);

    internal void ApplyLanguage()
    {
        Text = Resources_DE.GetString("FlightChart_Title");
        imageButton.Text = Resources_DE.GetString("FlightChart_SendImage");
        imageStatus.Text = string.Empty;
        chart.SetTexts(
            Resources_DE.GetString("FlightChart_Altitude"),
            Resources_DE.GetString("FlightChart_VerticalSpeed"),
            Resources_DE.GetString("FlightChart_TimeAxis"),
            Resources_DE.GetString("FlightChart_Thrust"),
            Resources_DE.GetString("FlightChart_Rpm"));
    }

    private sealed class ChartControl : Control
    {
        // Skalenende der Drehzahlachse (Kolbenmotor: Cessna 152/172 bis 2700 U/min).
        private const double RpmAxisMax = 3000;

        // Power ist der Anteil an der jeweiligen Achse (0..1), damit ein Wechsel der Motorart die Kurve nicht verfaelscht.
        private readonly record struct Sample(DateTime Time, double Altitude, double VerticalSpeed, double? Target, double? Power);

        private readonly Queue<Sample> samples = new();
        private string altitudeText = string.Empty;
        private string verticalSpeedText = string.Empty;
        private string timeText = string.Empty;
        private string thrustText = string.Empty;
        private string rpmText = string.Empty;
        private string aircraftText = string.Empty;
        private bool pistonEngine;

        private static readonly Color AltitudeColor = Color.FromArgb(0, 90, 200);
        private static readonly Color VerticalSpeedColor = Color.FromArgb(220, 100, 0);
        private static readonly Color ThrustColor = Color.FromArgb(0, 150, 70);

        internal ChartControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        }

        internal void SetAircraft(string? aircraftTitle)
        {
            string text = aircraftTitle?.Trim() ?? string.Empty;
            if (text == aircraftText)
                return;
            aircraftText = text;
            Invalidate();
        }

        internal void SetTexts(string altitude, string verticalSpeed, string time, string thrust, string rpm)
        {
            altitudeText = altitude;
            verticalSpeedText = verticalSpeed;
            timeText = time;
            thrustText = thrust;
            rpmText = rpm;
            Invalidate();
        }

        internal void AddSample(DateTime time, double altitude, double verticalSpeed, double? target, double? power, bool piston)
        {
            if (!double.IsFinite(altitude) || !double.IsFinite(verticalSpeed))
                return;
            if (target is double t && !double.IsFinite(t))
                target = null;
            pistonEngine = piston;
            double? fraction = power is double p && double.IsFinite(p)
                ? Math.Clamp(piston ? p / RpmAxisMax : p / 100, 0, 1) : null;
            samples.Enqueue(new Sample(time, altitude, verticalSpeed, target, fraction));
            while (samples.Count > 0 && time - samples.Peek().Time > Window)
                samples.Dequeue();
            Invalidate();
        }

        private static (double Min, double Max) NiceRange(double min, double max, double minSpan, double step)
        {
            if (max - min < minSpan)
            {
                double center = (min + max) / 2;
                min = center - minSpan / 2;
                max = center + minSpan / 2;
            }
            return (Math.Floor(min / step) * step, Math.Ceiling(max / step) * step);
        }

        // Sollhöhe als Treppenlinie; bei ausgeschalteter Höhenregelung bleibt eine Lücke.
        private static void DrawTargetLine(Graphics g, Pen pen, PointF?[] points, bool steps = true)
        {
            List<PointF> run = [];
            foreach (PointF? point in points)
            {
                if (point is not PointF p)
                {
                    Flush();
                    continue;
                }
                if (steps && run.Count > 0 && run[^1].Y != p.Y)
                    run.Add(new PointF(p.X, run[^1].Y));
                run.Add(p);
            }
            Flush();

            void Flush()
            {
                if (run.Count > 1)
                    g.DrawLines(pen, [.. run]);
                run.Clear();
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using Font font = new(Font.FontFamily, 8.5f);
            const int marginLeft = 64, marginRight = 64, marginTop = 40, marginBottom = 38;
            Rectangle plot = new(marginLeft, marginTop,
                Math.Max(10, Width - marginLeft - marginRight), Math.Max(10, Height - marginTop - marginBottom));

            double altMin = 0, altMax = 1000, vsMax = 500;
            if (samples.Count > 0)
            {
                altMin = samples.Min(s => Math.Min(s.Altitude, s.Target ?? s.Altitude));
                altMax = samples.Max(s => Math.Max(s.Altitude, s.Target ?? s.Altitude));
                vsMax = samples.Max(s => Math.Abs(s.VerticalSpeed));
            }
            (altMin, altMax) = NiceRange(altMin, altMax, 200, 100);
            vsMax = Math.Max(500, Math.Ceiling(vsMax / 500) * 500);

            const int rows = 5;
            using Pen gridPen = new(Color.Gainsboro);
            using Pen zeroPen = new(Color.Gray) { DashStyle = DashStyle.Dash };
            using Brush altBrush = new SolidBrush(AltitudeColor);
            using Brush vsBrush = new SolidBrush(VerticalSpeedColor);
            using Brush thrustBrush = new SolidBrush(ThrustColor);
            using StringFormat right = new() { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center };
            using StringFormat left = new() { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
            using StringFormat center = new() { Alignment = StringAlignment.Center };

            for (int i = 0; i <= rows; i++)
            {
                float y = plot.Bottom - plot.Height * i / (float)rows;
                g.DrawLine(gridPen, plot.Left, y, plot.Right, y);
                double alt = altMin + (altMax - altMin) * i / rows;
                double vs = -vsMax + 2 * vsMax * i / rows;
                g.DrawString(alt.ToString("0"), font, altBrush, new RectangleF(0, y - 10, marginLeft - 4, 20), right);
                g.DrawString(vs.ToString("0"), font, vsBrush, new RectangleF(plot.Right + 4, y - 10, marginRight - 4, 20), left);
                // Schub- (0..100 %) bzw. Drehzahlskala (0..3000 U/min) auf den gleichen Gitterlinien, innen am rechten Rand.
                double powerScale = pistonEngine ? RpmAxisMax : 100;
                g.DrawString((powerScale * i / rows).ToString("0"), font, thrustBrush,
                    new RectangleF(plot.Right - 34, y - 8, 32, 16), right);
            }

            for (int minute = 0; minute <= 10; minute++)
            {
                float x = plot.Left + plot.Width * minute / 10f;
                g.DrawLine(gridPen, x, plot.Top, x, plot.Bottom);
                g.DrawString((minute - 10).ToString(), font, Brushes.Black, new RectangleF(x - 20, plot.Bottom + 3, 40, 16), center);
            }

            float zeroY = plot.Bottom - plot.Height / 2f;
            g.DrawLine(zeroPen, plot.Left, zeroY, plot.Right, zeroY);
            g.DrawRectangle(Pens.Gray, plot);

            // Kopfzeile: Flugzeugtyp und aktuelles Datum/Uhrzeit (steht damit auch im gespeicherten Fensterbild).
            using Font headerFont = new(Font.FontFamily, 9f, FontStyle.Bold);
            string header = string.IsNullOrEmpty(aircraftText)
                ? DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture)
                : string.Create(CultureInfo.InvariantCulture, $"{aircraftText}  -  {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            g.DrawString(header, headerFont, Brushes.Black, new RectangleF(0, 3, Width, 16), center);

            g.DrawString(timeText, font, Brushes.Black, new RectangleF(plot.Left, plot.Bottom + 19, plot.Width, 16), center);
            g.DrawString(altitudeText, font, altBrush, 4, 21);
            SizeF vsSize = g.MeasureString(verticalSpeedText, font);
            g.DrawString(verticalSpeedText, font, vsBrush, Width - vsSize.Width - 4, 21);
            string powerText = pistonEngine ? rpmText : thrustText;
            SizeF thrustSize = g.MeasureString(powerText, font);
            g.DrawString(powerText, font, thrustBrush, (Width - thrustSize.Width) / 2, 21);

            if (samples.Count < 2)
                return;

            DateTime now = DateTime.UtcNow;
            Sample[] data = [.. samples];
            PointF[] altPoints = new PointF[data.Length];
            PointF[] vsPoints = new PointF[data.Length];
            PointF?[] targetPoints = new PointF?[data.Length];
            PointF?[] thrustPoints = new PointF?[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                double age = (now - data[i].Time).TotalSeconds / Window.TotalSeconds;
                float x = (float)(plot.Right - plot.Width * Math.Clamp(age, 0, 1));
                altPoints[i] = new PointF(x, (float)(plot.Bottom - plot.Height * (data[i].Altitude - altMin) / (altMax - altMin)));
                if (data[i].Target is double target)
                    targetPoints[i] = new PointF(x, (float)(plot.Bottom - plot.Height * (target - altMin) / (altMax - altMin)));
                vsPoints[i] = new PointF(x, (float)(plot.Bottom - plot.Height * (data[i].VerticalSpeed + vsMax) / (2 * vsMax)));
                if (data[i].Power is double power)
                    thrustPoints[i] = new PointF(x, (float)(plot.Bottom - plot.Height * power));
            }

            g.SetClip(plot);
            using Pen vsPen = new(VerticalSpeedColor, 1.5f);
            using Pen altPen = new(AltitudeColor, 2f);
            using Pen targetPen = new(AltitudeColor, 1.5f) { DashStyle = DashStyle.Dot };
            using Pen thrustPen = new(ThrustColor, 1.5f);
            DrawTargetLine(g, thrustPen, thrustPoints, steps: false);
            g.DrawLines(vsPen, vsPoints);
            DrawTargetLine(g, targetPen, targetPoints);
            g.DrawLines(altPen, altPoints);
            g.ResetClip();
        }
    }
}
