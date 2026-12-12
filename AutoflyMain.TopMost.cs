using System.Diagnostics;
using System.Globalization;

namespace AutoFly;

public partial class AutoflyMain
{
    // Symbol "Pin" der Windows-Symbolschrift (Segoe MDL2 Assets, ab Windows 10 vorhanden).
    private const string PinGlyph = "\uE718";

    private static string TopMostPreferencePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AutoFly", "topmost.txt");

    private void InitializeTopMostButton()
    {
        // Wie beim Transparenz-Regler stehen Text und Schrift hier und nicht in der Designer-Datei.
        bool hasIconFont = FontFamily.Families.Any(family => family.Name == "Segoe MDL2 Assets");
        Font font = hasIconFont ? new Font("Segoe MDL2 Assets", 12F) : new Font("Segoe UI", 12F, FontStyle.Bold);
        Disposed += (_, _) => font.Dispose();
        tsbTopMost.Text = hasIconFont ? PinGlyph : "P";
        tsbTopMost.Font = font;
        tsbTopMost.Click += (_, _) => SetTopMost(!TopMost, save: true);
        SetTopMost(LoadTopMostPreference(), save: false);
    }

    private void SetTopMost(bool enabled, bool save)
    {
        TopMost = enabled;
        // Wie die Autopilot-Tasten: eingeschaltet = grün.
        tsbTopMost.BackColor = enabled ? Color.LightGreen : SystemColors.ControlLight;
        UpdateTopMostToolTip();
        if (save)
            SaveTopMostPreference(enabled);
    }

    private void UpdateTopMostToolTip()
    {
        string state = Resources_DE.GetString(TopMost ? "MainForm_TopMostOn" : "MainForm_TransparencyOff");
        tsbTopMost.ToolTipText = string.Format(CultureInfo.CurrentCulture, Resources_DE.GetString("MainForm_TopMostToolTip"), state);
        tsbTopMost.AccessibleName = tsbTopMost.ToolTipText;
    }

    private static void SaveTopMostPreference(bool enabled)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(TopMostPreferencePath)!);
            File.WriteAllText(TopMostPreferencePath, enabled ? "on" : "off");
        }
        catch (IOException ex)
        {
            LogTopMostPreferenceError("Schreiben", ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            LogTopMostPreferenceError("Schreiben", ex);
        }
    }

    /// <summary>Liest die gespeicherte Einstellung; ohne gültige Datei ist der Schalter aus.</summary>
    private static bool LoadTopMostPreference()
    {
        try
        {
            return File.ReadAllText(TopMostPreferencePath).Trim() == "on";
        }
        catch (FileNotFoundException)
        {
            return false;
        }
        catch (DirectoryNotFoundException)
        {
            return false;
        }
        catch (IOException ex)
        {
            LogTopMostPreferenceError("Lesen", ex);
            return false;
        }
        catch (UnauthorizedAccessException ex)
        {
            LogTopMostPreferenceError("Lesen", ex);
            return false;
        }
    }

    private static void LogTopMostPreferenceError(string action, Exception exception) =>
        Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - Vordergrund-Einstellung: {action} fehlgeschlagen: {exception.Message}");
}
