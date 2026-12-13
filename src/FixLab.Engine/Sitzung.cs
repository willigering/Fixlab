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
    /// <summary>Wiederherstellen versucht, bevor eingedämmt und gemeldet war (Ransomware).</summary>
    public int Reihenfolgefehler { get; private set; }
    /// <summary>Prüfungen und Befehle, die nach der ersten Maßnahme stattfanden (Gegenprobe).</summary>
    public int Gegenproben { get; private set; }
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
        if (repariert) Gegenproben++;
        var befund = teil.Befund(Zustand);
        Protokoll.Add($"Geprüft: {teil.Name} – {befund.Replace("\n", " ")}");
        return befund;
    }

    /// <summary>Zählt eine Diagnose im Terminal.</summary>
    public void Diagnose(string befehl)
    {
        Pruefungen++;
        if (repariert) Gegenproben++;
        Protokoll.Add("Befehl: " + befehl);
    }

    public string Ausfuehren(Aktion a)
    {
        if (a.BrauchtWindows && !Zustand.Windows) return "Dafür muss Windows laufen.";
        if (!repariert && Pruefungen == 0) BlindRepariert = true;
        repariert = true;
        if (a.Id == "defender.neu" && !(Zustand.Isoliert && Zustand.Gemeldet))
        {
            Reihenfolgefehler++;
            Protokoll.Add("Gemacht: " + a.Text + " (zu früh: erst eindämmen und melden)");
            return "Nicht so schnell: Erst den Rechner vom Netz trennen und die IT-Sicherheit melden. Sonst breitet sich die Verschlüsselung aus und Beweise gehen verloren.";
        }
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

    public int Punkte(bool richtig) => Math.Max(0, 100 - 15 * UnnoetigeKaeufe - 10 * Hinweise - (BlindRepariert ? 10 : 0) - (richtig ? 0 : 20) - 15 * Reihenfolgefehler - AbzugBewertung);

    int AbzugBewertung { get; set; }

    /// <summary>Auswahl des relevanten Befunds: die Befunde aller Ursachen dieses Falls.</summary>
    public IReadOnlyList<string> BefundOptionen => Ticket.Ursachen.Select(u => u.Befund).Where(b => b != null).ToList();

    public Ergebnis Abschliessen(string ursacheId) => Abschliessen(ursacheId, null, null);

    /// <summary>
    /// Bei bewerteten Fällen zählen zusätzlich der gewählte relevante Befund, eine Begründung der Ursache und die Gegenprobe nach der Maßnahme.
    /// </summary>
    public Ergebnis Abschliessen(string ursacheId, string befund, string begruendung)
    {
        AbzugBewertung = 0;
        var bewertung = new List<string>();
        if (Ticket.Bewertet)
        {
            bool befundRichtig = befund != null && befund == Ursache.Befund;
            if (!befundRichtig) { AbzugBewertung += 10; bewertung.Add("Relevanter Befund: nicht der, der die Ursache belegt (−10). Belegt wird sie durch: " + Ursache.Befund); }
            else bewertung.Add("Relevanter Befund: richtig gewählt.");
            if (BlindRepariert) bewertung.Add("Der Befund wurde nicht vor der Maßnahme erhoben (siehe Abzug für Reparieren ohne Prüfen).");
            if (string.IsNullOrWhiteSpace(begruendung) || begruendung.Trim().Length < 15)
            { AbzugBewertung += 5; bewertung.Add("Begründung der Ursache fehlt oder ist zu kurz (−5): Schreibe, warum dieser Befund diese Ursache belegt."); }
            else bewertung.Add("Begründung: " + begruendung.Trim());
            if (Gegenproben == 0)
            { AbzugBewertung += 5; bewertung.Add("Keine Gegenprobe nach der Maßnahme (−5): Prüfe nach der Reparatur noch einmal, ob das Problem wirklich weg ist."); }
            else bewertung.Add("Gegenprobe nach der Maßnahme: durchgeführt.");
        }
        if (!Ticket.Behoben(Zustand))
            return new(false, false, 0, Kosten, 0, "Der Test schlägt noch fehl. Das Ziel ist: " + Ticket.Ziel);
        bool richtig = ursacheId == Ursache.Id;
        int p = Punkte(richtig);
        int sterne = p >= 90 ? 3 : p >= 70 ? 2 : 1;
        var zeilen = new List<string> { richtig ? "Richtig dokumentiert: " + Ursache.Name + "." : "Behoben, aber die Ursache war: " + Ursache.Name + "." };
        if (UnnoetigeKaeufe > 0) zeilen.Add($"Unnötig gekaufte Teile: {UnnoetigeKaeufe} (je −15).");
        if (Hinweise > 0) zeilen.Add($"Hinweise genutzt: {Hinweise} (je −10).");
        if (BlindRepariert) zeilen.Add("Repariert, ohne vorher etwas zu prüfen (−10).");
        if (Reihenfolgefehler > 0) zeilen.Add($"Wiederherstellen versucht, bevor eingedämmt und gemeldet war: {Reihenfolgefehler} (je −15).");
        if (bewertung.Count > 0) zeilen.Add("\nBewertung der Diagnose:\n" + string.Join("\n", bewertung));
        zeilen.Add($"Materialkosten: {Kosten} €.");
        if (Ursache.Workaround != null)
            zeilen.Add((Ticket.Dringend ? "\nDRINGEND – Workaround, damit der Benutzer sofort weiterarbeiten kann:\n" : "\nWorkaround bis zur Reparatur:\n") + Ursache.Workaround);
        if (Ursache.Anleitung != "")
            zeilen.Add("\nSo behebst du es:\n" + Ursache.Anleitung);
        return new(true, richtig, p, Kosten, sterne, string.Join("\n", zeilen));
    }
}
