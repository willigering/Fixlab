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

    /// <summary>Hinweis vom Start: globaler Ordner nicht erreichbar (lokaler Ersatz), Konflikt gesichert usw.</summary>
    public static string StartHinweis { get; private set; }

    /// <summary>Letzter Schreibfehler beim Speichern, sonst null.</summary>
    public static string LetzterFehler { get; private set; }

    /// <summary>Datei, in die gerade gespeichert wird.</summary>
    public static string Speicherort => Datei;

    static string Datei
    {
        get
        {
            if (datei != null) return datei;
            var lokal = Path.Combine(Ordner, "fortschritt.json");
            // Der Testlauf bleibt in seinem eigenen Ordner.
            if (Environment.GetEnvironmentVariable("FIXLAB_DATEN") != null) return datei = lokal;
            var start = GlobalerLernstand.Ermitteln("FixLab", lokal, lokal);
            StartHinweis = start.Hinweis;
            if (start.Hinweis != null && start.Datei == lokal && start.Global)
                StartHinweis += " Lokaler Speicherort: " + lokal;
            return datei = start.Datei;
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
        try
        {
            GlobalerLernstand.AtomarSchreiben(Datei, JsonSerializer.Serialize(this));
            LetzterFehler = null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            LetzterFehler = "Der Fortschritt konnte nicht gespeichert werden (" + Datei + "): " + ex.Message;
        }
    }
}
