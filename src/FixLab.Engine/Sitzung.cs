namespace FixLab.Engine;

public sealed record Ergebnis(bool Behoben, bool Richtig, int Punkte, int Kosten, int Sterne, string Text);

/// <summary>Ein bearbeitetes Ticket: Zustand, Protokoll und Bewertung.</summary>
public sealed class Sitzung
{
    public Ticket Ticket { get; }
    public Ursache Ursache { get; }
    public Zustand Zustand { get; } = new();
    public int Kosten { get; private set; }
    public int UnnoetigeKaeufe { get; private set; }
    public int Hinweise { get; private set; }
    public int Pruefungen { get; private set; }
    public bool BlindRepariert { get; private set; }
    public List<string> Protokoll { get; } = new();
    bool repariert;

    public Sitzung(Ticket ticket, int ursache)
    {
        Ticket = ticket;
        Ursache = ticket.Ursachen[ursache];
        Ursache.Einbauen(Zustand);
    }

    public static Sitzung Zufaellig(Ticket t, Random r, string nicht = null)
    {
        int i = r.Next(t.Ursachen.Count);
        if (t.Ursachen[i].Id == nicht) i = (i + 1) % t.Ursachen.Count;
        return new Sitzung(t, i);
    }

    public string Pruefen(Teil teil)
    {
        Pruefungen++;
        var befund = teil.Befund(Zustand);
        Protokoll.Add($"Geprüft: {teil.Name} – {befund.Replace("\n", " ")}");
        return befund;
    }

    /// <summary>Zählt eine Diagnose im Terminal.</summary>
    public void Diagnose(string befehl)
    {
        Pruefungen++;
        Protokoll.Add("Befehl: " + befehl);
    }

    public string Ausfuehren(Aktion a)
    {
        if (a.BrauchtWindows && !Zustand.Windows) return "Dafür muss Windows laufen.";
        if (!repariert && Pruefungen == 0) BlindRepariert = true;
        repariert = true;
        if (a.Kosten > 0)
        {
            Kosten += a.Kosten;
            if (!Ursache.Loesung.Contains(a.Id)) UnnoetigeKaeufe++;
        }
        a.Wirkung(Zustand);
        Protokoll.Add("Gemacht: " + a.Text);
        return a.Meldung;
    }

    public string Hinweis()
    {
        Hinweise = Math.Min(Hinweise + 1, 3);
        return Hinweise == 1 ? Ursache.Hinweis1 : Hinweise == 2 ? Ursache.Hinweis2
            : $"Ursache: {Ursache.Name}. Lösung: {Teile.Aktion(Ursache.Loesung[0]).Text}.";
    }

    public int Punkte(bool richtig) => Math.Max(0, 100 - 15 * UnnoetigeKaeufe - 10 * Hinweise - (BlindRepariert ? 10 : 0) - (richtig ? 0 : 20));

    public Ergebnis Abschliessen(string ursacheId)
    {
        if (!Ticket.Behoben(Zustand))
            return new(false, false, 0, Kosten, 0, "Der Test schlägt noch fehl. Das Ziel ist: " + Ticket.Ziel);
        bool richtig = ursacheId == Ursache.Id;
        int p = Punkte(richtig);
        int sterne = p >= 90 ? 3 : p >= 70 ? 2 : 1;
        var zeilen = new List<string> { richtig ? "Richtig dokumentiert: " + Ursache.Name + "." : "Behoben, aber die Ursache war: " + Ursache.Name + "." };
        if (UnnoetigeKaeufe > 0) zeilen.Add($"Unnötig gekaufte Teile: {UnnoetigeKaeufe} (je −15).");
        if (Hinweise > 0) zeilen.Add($"Hinweise genutzt: {Hinweise} (je −10).");
        if (BlindRepariert) zeilen.Add("Repariert, ohne vorher etwas zu prüfen (−10).");
        zeilen.Add($"Materialkosten: {Kosten} €.");
        if (Ursache.Workaround != null)
            zeilen.Add((Ticket.Dringend ? "\nDRINGEND – Workaround, damit der Benutzer sofort weiterarbeiten kann:\n" : "\nWorkaround bis zur Reparatur:\n") + Ursache.Workaround);
        if (Ursache.Anleitung != "")
            zeilen.Add("\nSo behebst du es:\n" + Ursache.Anleitung);
        return new(true, richtig, p, Kosten, sterne, string.Join("\n", zeilen));
    }
}
