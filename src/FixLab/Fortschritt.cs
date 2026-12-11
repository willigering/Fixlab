using System.IO;
using System.Text.Json;
using DevSuite.Speicherung;

namespace FixLab;

/// <summary>Beste Punktzahl je Ticket. FIXLAB_DATEN lenkt den Ordner für Tests um.</summary>
public sealed class Fortschritt
{
    public Dictionary<string, int> Beste { get; set; } = new();

    public static string Ordner
    {
        get
        {
            var env = Environment.GetEnvironmentVariable("FIXLAB_DATEN");
            return string.IsNullOrWhiteSpace(env)
                ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FixLab") : env.Trim();
        }
    }

    static string datei;

    static string Datei
    {
        get
        {
            if (datei != null) return datei;
            var lokal = Path.Combine(Ordner, "fortschritt.json");
            // Der Testlauf bleibt in seinem eigenen Ordner.
            return datei = Environment.GetEnvironmentVariable("FIXLAB_DATEN") != null
                ? lokal : GlobalerLernstand.Ermitteln("FixLab", lokal, lokal).Datei;
        }
    }

    public static Fortschritt Laden()
    {
        try { return JsonSerializer.Deserialize<Fortschritt>(File.ReadAllText(Datei)) ?? new(); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException) { return new(); }
    }

    public void Merken(string ticket, int punkte)
    {
        if (Beste.TryGetValue(ticket, out var alt) && alt >= punkte) return;
        Beste[ticket] = punkte;
        try { GlobalerLernstand.AtomarSchreiben(Datei, JsonSerializer.Serialize(this)); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }
}
