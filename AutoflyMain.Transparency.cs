using System.Diagnostics;
using System.Globalization;

namespace AutoFly;

public partial class AutoflyMain
{
    private const uint RedrawInvalidate = 0x0001;
    private const uint RedrawErase = 0x0004;
    private const uint RedrawAllChildren = 0x0080;
    private const uint RedrawUpdateNow = 0x0100;
    private const uint RedrawFrame = 0x0400;

    // Der Regler zeigt die Transparenz in Prozent (0-50). Das Fenster bleibt undurchsichtig, bis der Regler bedient wird (Schieber
    // grau); ein Doppelklick auf den Regler schaltet die Transparenz wieder aus. Die Einstellung wird wie die Sprache in einer kleinen
    // Datei im Benutzerverzeichnis gespeichert (Wert 0-50 oder "off") und beim Start wiederhergestellt (höhere gespeicherte Werte werden auf 50 begrenzt).
    private const int TransparencySaveDelayMilliseconds = 500;

    private int? windowTransparencyPercent;
    private ToolTip? windowTransparencyToolTip;
    private System.Windows.Forms.Timer? windowTransparencySaveTimer;

    private static string TransparencyPreferencePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AutoFly", "transparency.txt");

    private void InitializeTransparencySlider()
    {
        tstrbTransparency.Slider.ValueChanged += TstrbTransparency_ValueChanged;
        tstrbTransparency.Slider.DoubleClick += TstrbTransparency_DoubleClick;

        // Beim Ziehen entstehen viele Werte: Gespeichert wird erst kurz nach der letzten Änderung und zuletzt beim Beenden.
        var saveTimer = new System.Windows.Forms.Timer { Interval = TransparencySaveDelayMilliseconds };
        windowTransparencySaveTimer = saveTimer;
        saveTimer.Tick += (_, _) => SaveTransparencyPreference();
        Disposed += (_, _) => saveTimer.Dispose();
        FormClosed += (_, _) =>
        {
            if (saveTimer.Enabled)
                SaveTransparencyPreference();
        };

        if (LoadTransparencyPreference() is int saved)
            SetWindowTransparency(tstrbTransparency.Slider.Restore(saved));
    }

    private void TstrbTransparency_ValueChanged(object? sender, EventArgs e)
    {
        SetWindowTransparency(tstrbTransparency.Slider.Value);
        ScheduleTransparencySave();
    }

    private void TstrbTransparency_DoubleClick(object? sender, EventArgs e)
    {
        tstrbTransparency.Slider.Deactivate();
        SetWindowTransparency(null);
        ScheduleTransparencySave();
    }

    private void ScheduleTransparencySave()
    {
        if (windowTransparencySaveTimer == null)
            return;
        windowTransparencySaveTimer.Stop();
        windowTransparencySaveTimer.Start();
    }

    private void SaveTransparencyPreference()
    {
        windowTransparencySaveTimer?.Stop();
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(TransparencyPreferencePath)!);
            File.WriteAllText(TransparencyPreferencePath, windowTransparencyPercent is int percent
                ? percent.ToString(CultureInfo.InvariantCulture) : "off");
        }
        catch (IOException ex)
        {
            LogTransparencyPreferenceError("Schreiben", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            LogTransparencyPreferenceError("Schreiben", ex);
        }
    }

    /// <summary>Liest die gespeicherte Transparenz in Prozent; null bei "off", fehlender, unlesbarer oder ungültiger Datei.</summary>
    private static int? LoadTransparencyPreference()
    {
        try
        {
            string text = File.ReadAllText(TransparencyPreferencePath).Trim();
            return int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out int percent) ? percent : null;
        }
        catch (FileNotFoundException)
        {
            return null;
        }
        catch (DirectoryNotFoundException)
        {
            return null;
        }
        catch (IOException ex)
        {
            LogTransparencyPreferenceError("Lesen", ex);
            return null;
        }
        catch (UnauthorizedAccessException ex)
        {
            LogTransparencyPreferenceError("Lesen", ex);
            return null;
        }
    }

    private static void LogTransparencyPreferenceError(string action, Exception exception) =>
        Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - Transparenz-Einstellung: {action} fehlgeschlagen: {exception.Message}");

    private void SetWindowTransparency(int? percent)
    {
        windowTransparencyPercent = percent;
        Opacity = percent is int value ? 1.0 - value / 100.0 : 1.0;
        UpdateTransparencyToolTip();
        // Die Karte (WebView2) zeichnet bei geänderter Fensterdurchsichtigkeit nicht immer von selbst neu.
        if (IsHandleCreated)
            _ = RedrawWindow(Handle, IntPtr.Zero, IntPtr.Zero,
                RedrawInvalidate | RedrawErase | RedrawAllChildren | RedrawUpdateNow | RedrawFrame);
    }

    private void UpdateTransparencyToolTip()
    {
        string value = windowTransparencyPercent is int percent
            ? string.Create(CultureInfo.CurrentCulture, $"{percent} %")
            : Resources_DE.GetString("MainForm_TransparencyOff");
        tstrbTransparency.ToolTipText = string.Format(CultureInfo.CurrentCulture,
            Resources_DE.GetString("MainForm_TransparencyToolTip"), value);
        tstrbTransparency.AccessibleName = tstrbTransparency.ToolTipText;
        // Ein Element mit eigenem Steuerelement zeigt den ToolStrip-Tooltip nicht über dem Steuerelement selbst.
        if (windowTransparencyToolTip == null)
        {
            windowTransparencyToolTip = new ToolTip();
            Disposed += (_, _) => windowTransparencyToolTip.Dispose();
        }
        windowTransparencyToolTip.SetToolTip(tstrbTransparency.Slider, tstrbTransparency.ToolTipText);
    }

    [System.Runtime.InteropServices.LibraryImport("user32.dll")]
    private static partial int RedrawWindow(IntPtr window, IntPtr updateRectangle, IntPtr updateRegion, uint flags);
}
