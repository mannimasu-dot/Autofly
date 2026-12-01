using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace AutoFly;

/// <summary>
/// Geschwindigkeitsgrenzen (KIAS) eines Flugzeugtyps aus aircraft-speeds.csv. 0 = nicht angegeben.
/// </summary>
public sealed record AircraftSpeeds
{
    public string Column { get; init; } = string.Empty;
    public double VnoKnots { get; init; }
    public double VneKnots { get; init; }
    /// <summary>VFE der ersten Klappenstellung.</summary>
    public double FlapLimitFirstKnots { get; init; }
    /// <summary>VFE der weiteren Klappenstellungen (ohne eigene Angabe wie die erste).</summary>
    public double FlapLimitLastKnots { get; init; }
    public double GearRetractMaxKnots { get; init; }
    public double GearExtendMaxKnots { get; init; }

    /// <summary>Obergrenze für Sollgeschwindigkeiten: VNO, sonst 15 kt unter VNE/VMO.</summary>
    public double CruiseCeilingKnots => VnoKnots > 0 ? VnoKnots : VneKnots > 0 ? VneKnots - 15 : 0;

    /// <summary>Ab dieser Fahrt wird der Schub unabhängig vom Sollwert zurückgenommen.</summary>
    public double OverspeedKnots => VneKnots > 0 ? VneKnots - 5 : 0;

    /// <summary>VFE für die Klappenstellung 1, 2, … (0 = keine Angabe oder eingefahren).</summary>
    public double FlapLimitKnots(int detent) => ConfigurationSafetyFactor * (detent <= 0 ? 0 :
        detent == 1 ? FlapLimitFirstKnots : FlapLimitLastKnots > 0 ? FlapLimitLastKnots : FlapLimitFirstKnots);

    /// <summary>Sicherheitsabschlag: Klappen und Fahrwerk werden nur bis 90 % der Tabellenwerte (VFE, VLO) bewegt.</summary>
    public const double ConfigurationSafetyFactor = 0.9;

    /// <summary>Fahrwerk einfahren bis VLO ein minus 10 % (0 = keine Angabe).</summary>
    public double GearRetractLimitKnots => ConfigurationSafetyFactor * GearRetractMaxKnots;

    /// <summary>Fahrwerk ausfahren bis VLO aus minus 10 % (0 = keine Angabe).</summary>
    public double GearExtendLimitKnots => ConfigurationSafetyFactor * GearExtendMaxKnots;

    public override string ToString() => string.Create(CultureInfo.InvariantCulture,
        $"{Column}: VNO={VnoKnots:0} VNE={VneKnots:0} VFE={FlapLimitFirstKnots:0}/{FlapLimitLastKnots:0} VLOein={GearRetractMaxKnots:0} VLOaus={GearExtendMaxKnots:0}");
}

/// <summary>
/// Liest aircraft-speeds.csv aus dem Verzeichnis der Programmdatei (eine Zeile je Flugzeugtyp, Kopfzeile mit den Spalten
/// Flugzeug;VNO;VNE_VMO;VFE_1;VFE_weitere;VLO_ein;VLO_aus). Neue Flugzeuge werden durch eine weitere Zeile ergänzt.
/// </summary>
public static class AircraftSpeedTable
{
    public const string FileName = "aircraft-speeds.csv";

    private static readonly Lazy<IReadOnlyList<AircraftSpeeds>> Cached = new(Load);

    /// <summary>Die beim ersten Zugriff (Programmstart) gelesene Tabelle; ohne Datei leer.</summary>
    public static IReadOnlyList<AircraftSpeeds> Table => Cached.Value;

    private static IReadOnlyList<AircraftSpeeds> Load()
    {
        string path = Path.Combine(AppContext.BaseDirectory, FileName);
        try
        {
            if (File.Exists(path))
                return Parse(Decode(File.ReadAllBytes(path)));
            Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {FileName} fehlt im Programmverzeichnis: keine Geschwindigkeitsgrenzen.");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Debug.WriteLine($"[Debug] {DateTime.Now:yyyy-MM-dd HH:mm:ss} - {FileName} ignoriert: {ex.Message}");
        }
        return [];
    }

    /// <summary>Zeile über den Schlüssel (Teil des Flugzeugnamens), sonst über alle Wörter des Namens im Titel.</summary>
    public static AircraftSpeeds? Find(string? aircraftTitle, string? key)
    {
        IReadOnlyList<AircraftSpeeds> table = Table;
        if (!string.IsNullOrWhiteSpace(key) &&
            table.FirstOrDefault(s => s.Column.Contains(key, StringComparison.OrdinalIgnoreCase)) is { } byKey)
            return byKey;
        if (string.IsNullOrWhiteSpace(aircraftTitle))
            return null;
        return table.FirstOrDefault(s =>
        {
            string[] words = Regex.Split(s.Column.ToLowerInvariant(), @"[^\p{L}\p{N}]+").Where(w => w.Length > 0).ToArray();
            return words.Length > 0 && words.All(w => aircraftTitle.Contains(w, StringComparison.OrdinalIgnoreCase));
        });
    }

    public static IReadOnlyList<AircraftSpeeds> Parse(string text)
    {
        List<AircraftSpeeds> result = [];
        Dictionary<string, int>? columns = null;
        foreach (string rawLine in text.Split('\n'))
        {
            string line = rawLine.Trim();
            // Excel setzt Kommentarzeilen mit Trennzeichen oder Anführungszeichen in Anführungszeichen ("# ...").
            if (line.Length == 0 || line.TrimStart('"').StartsWith('#'))
                continue;
            string[] fields = line.Split(';');
            if (columns == null)
            {
                columns = new(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < fields.Length; i++)
                    columns[fields[i].Trim()] = i;
                if (!columns.ContainsKey("Flugzeug"))
                    return result;
                continue;
            }
            string name = Field(fields, columns, "Flugzeug");
            if (name.Length == 0)
                continue;
            result.Add(new AircraftSpeeds
            {
                Column = name,
                VnoKnots = Knots(fields, columns, "VNO"),
                VneKnots = Knots(fields, columns, "VNE_VMO"),
                FlapLimitFirstKnots = Knots(fields, columns, "VFE_1"),
                FlapLimitLastKnots = Knots(fields, columns, "VFE_weitere"),
                GearRetractMaxKnots = Knots(fields, columns, "VLO_ein"),
                GearExtendMaxKnots = Knots(fields, columns, "VLO_aus")
            });
        }
        return result;
    }

    private static string Field(string[] fields, Dictionary<string, int> columns, string column) =>
        columns.TryGetValue(column, out int index) && index < fields.Length ? fields[index].Trim() : string.Empty;

    // Leer, "-" oder ungültig bedeutet keine Angabe (0).
    private static double Knots(string[] fields, Dictionary<string, int> columns, string column) =>
        double.TryParse(Field(fields, columns, column).Replace(',', '.'), NumberStyles.Float,
            CultureInfo.InvariantCulture, out double value) && value > 0 ? value : 0.0;

    // Excel speichert die Datei als Windows-1252; UTF-8 (mit oder ohne BOM) wird ebenfalls gelesen.
    private static string Decode(byte[] bytes)
    {
        try
        {
            return new UTF8Encoding(false, true).GetString(bytes).TrimStart('\uFEFF');
        }
        catch (ArgumentException)
        {
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
            return Encoding.GetEncoding(1252).GetString(bytes);
        }
    }
}
