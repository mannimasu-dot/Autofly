using System.Diagnostics;
using System.Globalization;
using System.Text.Json;

namespace AutoFly;

internal sealed record SavedWindow(int X, int Y, int Width, int Height, bool Maximized = false);

internal sealed record AircraftConfigurationData(AircraftSpeeds[] AircraftSpeeds,
    SavedWindow? MainWindow = null, SavedWindow? ChartWindow = null);

internal sealed class AircraftConfiguration(string userDirectory, string programDirectory)
{
    internal static AircraftConfiguration Current { get; } = new(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "AutoFly"), AppContext.BaseDirectory);

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        IgnoreReadOnlyProperties = true,
        WriteIndented = true
    };

    private readonly Lock gate = new();
    private string UserPath => Path.Combine(userDirectory, AircraftSpeedTable.FileName);

    internal AircraftConfigurationData Load()
    {
        lock (gate)
        {
            AircraftConfigurationData? data = null;
            try
            {
                data = ReadUserOrDefaults(out bool exists);
                string csv = Path.Combine(programDirectory, "aircraft-speeds.csv");
                string main = Path.Combine(userDirectory, "window.txt");
                string chart = Path.Combine(userDirectory, "chart-window.txt");
                AircraftSpeeds[]? legacySpeeds = ReadLegacySpeeds(csv);
                SavedWindow? legacyMain = ReadLegacyWindow(main, true);
                SavedWindow? legacyChart = ReadLegacyWindow(chart, false);
                AircraftSpeeds[] speeds = exists ? ReadBundledSpeedsOr(data.AircraftSpeeds) : data.AircraftSpeeds;
                bool speedsChanged = !data.AircraftSpeeds.SequenceEqual(speeds);
                AircraftConfigurationData merged = data with
                {
                    AircraftSpeeds = speeds,
                    MainWindow = data.MainWindow ?? legacyMain,
                    ChartWindow = data.ChartWindow ?? legacyChart
                };
                data = merged;
                if (!exists || speedsChanged || legacySpeeds != null || legacyMain != null || legacyChart != null)
                {
                    if (!exists || speedsChanged || merged.MainWindow == legacyMain && legacyMain != null ||
                        merged.ChartWindow == legacyChart && legacyChart != null)
                        WriteVerified(merged);
                    if (legacySpeeds != null)
                        DeleteMigrated(csv, legacySpeeds.SequenceEqual(merged.AircraftSpeeds.Select(
                            speed => speed with { LandingMinimumRunwayMeters = null })));
                    if (legacyMain != null)
                        DeleteMigrated(main, legacyMain == merged.MainWindow);
                    if (legacyChart != null)
                        DeleteMigrated(chart, legacyChart == merged.ChartWindow);
                }
                return merged;
            }
            catch (Exception ex) when (IsFileError(ex))
            {
                Log(ex.Message);
                if (data != null)
                    return data;
                try { return Read(Path.Combine(programDirectory, AircraftSpeedTable.FileName)); }
                catch (Exception fallback) when (IsFileError(fallback)) { Log(fallback.Message); }
                return new([]);
            }
        }
    }

    internal void SaveWindow(SavedWindow window, bool chart)
    {
        lock (gate)
        {
            try
            {
                AircraftConfigurationData data = ReadUserOrDefaults(out bool exists);
                data = exists ? data with { AircraftSpeeds = ReadBundledSpeedsOr(data.AircraftSpeeds) } : Load();
                WriteVerified(chart ? data with { ChartWindow = window } : data with { MainWindow = window });
            }
            catch (Exception ex) when (IsFileError(ex)) { Log(ex.Message); }
        }
    }

    private AircraftConfigurationData ReadUserOrDefaults(out bool exists)
    {
        try
        {
            AircraftConfigurationData data = Read(UserPath);
            exists = true;
            return data;
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException)
        {
            exists = false;
            return Read(Path.Combine(programDirectory, AircraftSpeedTable.FileName));
        }
    }

    #if DEBUG
        /// <summary>Entwicklungshilfe: liest die Flugzeugtabelle neben der EXE erneut; null bei Lese- oder Formatfehler (z. B. Datei halb geschrieben).</summary>
        internal AircraftSpeeds[]? TryReadBundledSpeeds()
        {
            try { return Read(Path.Combine(programDirectory, AircraftSpeedTable.FileName)).AircraftSpeeds; }
            catch (Exception ex) when (IsFileError(ex)) { return null; }
        }
    #endif

        private AircraftSpeeds[] ReadBundledSpeedsOr(AircraftSpeeds[] localSpeeds)
    {
        try { return Read(Path.Combine(programDirectory, AircraftSpeedTable.FileName)).AircraftSpeeds; }
        catch (Exception ex) when (IsFileError(ex))
        {
            Log(ex.Message);
            return localSpeeds;
        }
    }

    private static AircraftConfigurationData Read(string path)
    {
        AircraftConfigurationData? data = JsonSerializer.Deserialize<AircraftConfigurationData>(File.ReadAllText(path), JsonOptions);
        if (data?.AircraftSpeeds == null || data.AircraftSpeeds.Any(speed => speed == null ||
            string.IsNullOrWhiteSpace(speed.Column) || new[] { speed.VnoKnots, speed.VneKnots, speed.FlapLimitFirstKnots,
                speed.FlapLimitLastKnots, speed.GearRetractMaxKnots, speed.GearExtendMaxKnots,
                speed.LandingMinimumRunwayMeters ?? 0.0 }.Any(x => !double.IsFinite(x) || x < 0) || speed.Autostart is { IsValid: false } || speed.Autopilot is { IsValid: false }) ||
            data.MainWindow is { Width: <= 0 } or { Height: <= 0 } || data.ChartWindow is { Width: <= 0 } or { Height: <= 0 })
            throw new InvalidDataException($"{path}: ungültige Flugzeug- oder Fensterdaten.");
        return data;
    }

    private void WriteVerified(AircraftConfigurationData data)
    {
        Directory.CreateDirectory(userDirectory);
        string temporary = UserPath + $".{Guid.NewGuid():N}.tmp";
        try
        {
            File.WriteAllText(temporary, JsonSerializer.Serialize(data, JsonOptions));
            Verify(Read(temporary));
            File.Move(temporary, UserPath, overwrite: true);
            Verify(Read(UserPath));
        }
        finally { File.Delete(temporary); }

        void Verify(AircraftConfigurationData saved)
        {
            if (!saved.AircraftSpeeds.SequenceEqual(data.AircraftSpeeds) || saved.MainWindow != data.MainWindow || saved.ChartWindow != data.ChartWindow)
                throw new InvalidDataException($"{UserPath}: gespeicherte Daten stimmen nicht überein.");
        }
    }

    private static AircraftSpeeds[]? ReadLegacySpeeds(string path)
    {
        try
        {
            AircraftSpeeds[] speeds = [.. AircraftSpeedTable.ParseLegacy(File.ReadAllBytes(path))];
            if (speeds.Length != 0)
                return speeds;
            Log($"{path}: keine lesbaren Flugzeugdaten; Datei bleibt erhalten.");
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException) { }
        return null;
    }

    private static SavedWindow? ReadLegacyWindow(string path, bool main)
    {
        try
        {
            string[] fields = File.ReadAllText(path).Trim().Split(';');
            bool maximized = false;
            if (fields.Length == (main ? 5 : 4) &&
                int.TryParse(fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int x) &&
                int.TryParse(fields[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int y) &&
                int.TryParse(fields[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int width) && width > 0 &&
                int.TryParse(fields[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int height) && height > 0 &&
                (!main || bool.TryParse(fields[4], out maximized)))
                return new(x, y, width, height, maximized);
            Log($"{path}: ungültige Fensterdaten; Datei bleibt erhalten.");
        }
        catch (Exception ex) when (ex is FileNotFoundException or DirectoryNotFoundException) { }
        return null;
    }

    private static void DeleteMigrated(string path, bool matches)
    {
        if (!matches)
        {
            Log($"{path}: weicht von der Benutzer-JSON ab; Datei bleibt erhalten.");
            return;
        }
        try { File.Delete(path); }
        catch (Exception ex) when (IsFileError(ex)) { Log(ex.Message); }
    }

    private static bool IsFileError(Exception ex) => ex is IOException or UnauthorizedAccessException or JsonException or InvalidDataException;

    private static void Log(string message) =>
        Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {AircraftSpeedTable.FileName}: {message}");
}