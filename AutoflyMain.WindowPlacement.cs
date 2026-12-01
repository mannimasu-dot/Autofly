using System.Diagnostics;
using System.Globalization;

namespace AutoFly;

public partial class AutoflyMain
{
    private static string WindowPlacementPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AutoFly", "window.txt");

    /// <summary>Stellt Position, Größe und Maximierung des letzten Laufs wieder her, sofern sie noch auf einem Bildschirm liegen.</summary>
    private void LoadWindowPlacement()
    {
        try
        {
            string[] parts = File.ReadAllText(WindowPlacementPath).Trim().Split(';');
            if (parts.Length != 5 ||
                !int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int x) ||
                !int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int y) ||
                !int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int width) ||
                !int.TryParse(parts[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int height) ||
                !bool.TryParse(parts[4], out bool maximized))
                return;

            Rectangle bounds = new(x, y, Math.Max(width, MinimumSize.Width), Math.Max(height, MinimumSize.Height));
            // Titelleiste muss auf einem aktuell vorhandenen Bildschirm greifbar sein (z. B. nach Monitorwechsel).
            Rectangle titleBar = new(bounds.X, bounds.Y, bounds.Width, 32);
            if (!Screen.AllScreens.Any(screen => screen.WorkingArea.IntersectsWith(titleBar)))
                return;

            StartPosition = FormStartPosition.Manual;
            Bounds = bounds;
            if (maximized)
                WindowState = FormWindowState.Maximized;
        }
        catch (FileNotFoundException)
        {
            // Beim ersten Start ist noch keine Fensterposition gespeichert.
        }
        catch (DirectoryNotFoundException)
        {
            // Das benutzerspezifische Verzeichnis entsteht erst beim Speichern.
        }
        catch (IOException ex)
        {
            LogWindowPlacementError(ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            LogWindowPlacementError(ex);
        }
    }

    private void SaveWindowPlacement()
    {
        try
        {
            // Minimiert oder maximiert zählt die Normalgröße; sonst gingen Position und Größe verloren.
            Rectangle bounds = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
            string directory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AutoFly");
            Directory.CreateDirectory(directory);
            File.WriteAllText(WindowPlacementPath, string.Create(CultureInfo.InvariantCulture,
                $"{bounds.X};{bounds.Y};{bounds.Width};{bounds.Height};{WindowState == FormWindowState.Maximized}"));
        }
        catch (IOException ex)
        {
            LogWindowPlacementError(ex);
        }
        catch (UnauthorizedAccessException ex)
        {
            LogWindowPlacementError(ex);
        }
    }

    private static void LogWindowPlacementError(Exception exception) =>
        Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - Fensterposition: {exception.Message}");
}
