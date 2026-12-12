namespace AutoFly;

/// <summary>Schieberegler mit Skala als Element einer ToolStrip.</summary>
/// <remarks>Alle Reglerwerte stehen in <see cref="ScaleSlider"/> und nicht in InitializeComponent: Der Formular-Designer kennt diese
/// Eigenschaften nicht und löscht sie beim Speichern aus der Designer-Datei.</remarks>
internal sealed class ToolStripTrackBar : ToolStripControlHost
{
    public ToolStripTrackBar() : base(new ScaleSlider())
    {
    }

    public ScaleSlider Slider => (ScaleSlider)Control;
}
