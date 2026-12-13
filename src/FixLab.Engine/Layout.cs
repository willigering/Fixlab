using System.Text.Json;

namespace FixLab.Engine;

/// <summary>Gemerkte Fensteraufteilung: Breite der Seitenbereiche und ob sie eingeklappt sind.</summary>
public sealed class Layout
{
    public const double AuftragStandard = 340, WerkzeugeStandard = 320;
    public const double Minimum = 220, Maximum = 600;

    public double Auftrag { get; set; } = AuftragStandard;
    public double Werkzeuge { get; set; } = WerkzeugeStandard;
    public bool AuftragZu { get; set; }
    public bool WerkzeugeZu { get; set; }

    public static double Begrenzen(double breite, double standard) =>
        double.IsNaN(breite) || double.IsInfinity(breite) ? standard : Math.Min(Maximum, Math.Max(Minimum, breite));

    public Layout Gesund()
    {
        Auftrag = Begrenzen(Auftrag, AuftragStandard);
        Werkzeuge = Begrenzen(Werkzeuge, WerkzeugeStandard);
        return this;
    }

    /// <summary>Fokus: beide Seitenbereiche zu. Ein zweiter Aufruf stellt beide wieder her.</summary>
    public void FokusUmschalten()
    {
        var zu = !(AuftragZu && WerkzeugeZu);
        AuftragZu = WerkzeugeZu = zu;
    }

    public void Zuruecksetzen()
    {
        Auftrag = AuftragStandard; Werkzeuge = WerkzeugeStandard; AuftragZu = WerkzeugeZu = false;
    }

    public string ZuJson() => JsonSerializer.Serialize(Gesund());

    /// <summary>Kaputte oder fehlende Datei ergibt das Standardlayout; nichts davon darf den Start verhindern.</summary>
    public static Layout AusJson(string json)
    {
        try { return string.IsNullOrWhiteSpace(json) ? new Layout() : (JsonSerializer.Deserialize<Layout>(json) ?? new Layout()).Gesund(); }
        catch (JsonException) { return new Layout(); }
    }
}
