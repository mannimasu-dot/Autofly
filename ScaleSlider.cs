using System.Drawing.Drawing2D;
using System.Globalization;

namespace AutoFly;

/// <summary>Selbst gezeichneter Schieberegler mit beschrifteter Skala im Stil moderner Windows-Oberflächen. Der Windows-Standardregler
/// zeichnet seine Teilstriche in einer Farbe, die auf dem hellen Werkzeugleistenhintergrund kaum zu sehen ist, und kann keine Zahlen
/// anzeigen.</summary>
/// <remarks>Der Regler ist erst "aktiv", wenn der Benutzer ihn bedient hat; bis dahin (und nach <see cref="Deactivate"/>) wird der
/// Schieber grau am Minimum gezeichnet. Die Akzentfarbe ist die Windows-Akzentfarbe des Benutzers.</remarks>
internal sealed class ScaleSlider : Control
{
    private const int Step = 5;
    private const int LabelStep = 10;

    private static readonly Color OffColor = Color.FromArgb(150, 156, 166);
    private static readonly Color TrackColor = Color.FromArgb(204, 208, 216);
    private static readonly Color TickColor = Color.FromArgb(140, 146, 156);
    private static readonly Color LabelColor = Color.FromArgb(84, 90, 100);

    private readonly Font labelFont = new("Segoe UI", 7F);
    private readonly Font activeLabelFont = new("Segoe UI", 7F, FontStyle.Bold);
    private int value;
    private bool dragging;
    private bool hot;

    public ScaleSlider()
    {
        // Transparenter Hintergrund: Der Regler übernimmt die Farbe der Werkzeugleiste.
        SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor, true);
        TabStop = false;
        BackColor = Color.Transparent;
        Cursor = Cursors.Hand;
        AccessibleRole = AccessibleRole.Slider;
        value = Minimum;
    }

    public int Minimum { get; } = 0;

    public int Maximum { get; } = 50;

    public int Value => value;

    public bool Active { get; private set; }

    /// <summary>Wird ausgelöst, wenn der Benutzer den Regler aktiviert oder auf einen anderen Wert stellt.</summary>
    public event EventHandler? ValueChanged;

    /// <summary>Stellt den Regler auf einen gespeicherten Wert (auf Schritte gerundet, im Bereich) und aktiviert ihn; löst kein Ereignis aus.</summary>
    /// <returns>Der tatsächlich eingestellte Wert.</returns>
    public int Restore(int percent)
    {
        value = Math.Clamp((int)Math.Round(percent / (double)Step) * Step, Minimum, Maximum);
        Active = true;
        Invalidate();
        return value;
    }

    /// <summary>Stellt den Regler auf das Minimum zurück und zeichnet den Schieber grau; löst kein Ereignis aus.</summary>
    public void Deactivate()
    {
        dragging = false;
        value = Minimum;
        Active = false;
        Invalidate();
    }

    private float DpiScale => DeviceDpi / 96f;

    private float Inset => 15 * DpiScale;

    private float XOf(int position) => Inset +
        (position - Minimum) * (Width - 2 * Inset - 1) / (Maximum - Minimum);

    private int ValueAt(int x)
    {
        double fraction = (x - Inset) / Math.Max(1.0, Width - 2 * Inset - 1);
        double raw = Minimum + Math.Clamp(fraction, 0, 1) * (Maximum - Minimum);
        return Math.Clamp((int)Math.Round(raw / Step) * Step, Minimum, Maximum);
    }

    private void SetFromUser(int newValue)
    {
        if (newValue == value && Active)
            return;
        value = newValue;
        Active = true;
        Invalidate();
        ValueChanged?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        // Der zweite Druck eines Doppelklicks (Clicks = 2) schaltet nur die Transparenz aus und verstellt den Regler nicht.
        if (e.Button != MouseButtons.Left || e.Clicks != 1)
            return;
        dragging = true;
        Capture = true;
        SetFromUser(ValueAt(e.X));
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (dragging)
            SetFromUser(ValueAt(e.X));
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        base.OnMouseUp(e);
        dragging = false;
        Capture = false;
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        hot = true;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        hot = false;
        Invalidate();
    }

    private static GraphicsPath Capsule(RectangleF bounds)
    {
        float diameter = bounds.Height;
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 90, 180);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 180);
        path.CloseFigure();
        return path;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        float scale = DpiScale;
        float trackY = 10.5f * scale;
        float trackHeight = 4f * scale;
        float left = XOf(Minimum);
        float right = XOf(Maximum);
        float thumbX = XOf(value);
        Color accent = Active ? SystemColors.Highlight : OffColor;

        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (GraphicsPath track = Capsule(new RectangleF(left - trackHeight / 2, trackY - trackHeight / 2,
            right - left + trackHeight, trackHeight)))
        using (var trackBrush = new SolidBrush(TrackColor))
            g.FillPath(trackBrush, track);
        if (Active)
        {
            using GraphicsPath filled = Capsule(new RectangleF(left - trackHeight / 2, trackY - trackHeight / 2,
                thumbX - left + trackHeight, trackHeight));
            using var filledBrush = new SolidBrush(accent);
            g.FillPath(filledBrush, filled);
        }

        // Teilstriche auf ganzen Pixeln, damit sie scharf und nicht verwaschen erscheinen.
        g.SmoothingMode = SmoothingMode.None;
        using var tickPen = new Pen(TickColor, Math.Max(1f, scale));
        float tickTop = 22.5f * scale;
        for (int position = Minimum; position <= Maximum; position += Step)
        {
            bool major = (position - Minimum) % LabelStep == 0;
            float x = (float)Math.Round(XOf(position));
            g.DrawLine(tickPen, x, tickTop, x, tickTop + (major ? 5 : 3) * scale);
        }

        for (int position = Minimum; position <= Maximum; position += LabelStep)
        {
            bool current = Active && position == value;
            var bounds = new Rectangle((int)Math.Round(XOf(position) - 14 * scale), (int)Math.Round(27 * scale),
                (int)Math.Round(28 * scale), (int)Math.Round(12 * scale));
            TextRenderer.DrawText(g, position.ToString(CultureInfo.InvariantCulture), current ? activeLabelFont : labelFont,
                bounds, current ? accent : LabelColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPadding | TextFormatFlags.NoClipping);
        }

        // Schieber: weißer Kreis mit Schatten, Akzentring und Akzentpunkt; bei Hover oder Ziehen etwas größer.
        g.SmoothingMode = SmoothingMode.AntiAlias;
        float radius = (hot || dragging ? 8f : 7f) * scale;
        using (var shadowBrush = new SolidBrush(Color.FromArgb(48, 0, 0, 0)))
            g.FillEllipse(shadowBrush, thumbX - radius - scale, trackY - radius + scale, 2 * (radius + scale), 2 * (radius + scale));
        g.FillEllipse(Brushes.White, thumbX - radius, trackY - radius, 2 * radius, 2 * radius);
        using (var ring = new Pen(accent, 1.6f * scale))
            g.DrawEllipse(ring, thumbX - radius, trackY - radius, 2 * radius, 2 * radius);
        if (Active)
        {
            float dot = radius * (hot || dragging ? 0.56f : 0.46f);
            using var dotBrush = new SolidBrush(accent);
            g.FillEllipse(dotBrush, thumbX - dot, trackY - dot, 2 * dot, 2 * dot);
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            labelFont.Dispose();
            activeLabelFont.Dispose();
        }
        base.Dispose(disposing);
    }
}
