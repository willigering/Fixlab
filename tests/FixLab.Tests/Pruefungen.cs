using FixLab.Engine;

namespace FixLab.Tests;

/// <summary>Prüfungen ohne Testframework, damit dieselben Fälle auch als Konsolenprogramm laufen können.</summary>
public static class Pruefungen
{
    public static List<string> Alle()
    {
        var fehler = new List<string>();
        void Soll(bool ok, string was) { if (!ok) fehler.Add(was); }
        string Text(Sitzung s, string befehl) => string.Join("\n", Terminal.Ausfuehren(s, befehl).Select(z => z.Text));

        var heil = new Zustand();
        foreach (var t in Tickets.Alle) Soll(t.Behoben(heil), $"{t.Id}: ein fehlerfreier Arbeitsplatz gilt nicht als behoben");

        foreach (var t in Tickets.Alle)
            for (int i = 0; i < t.Ursachen.Count; i++)
            {
                var s = new Sitzung(t, i);
                var name = $"{t.Id}/{s.Ursache.Id}";
                Soll(!t.Behoben(s.Zustand), name + ": die Ursache erzeugt keinen Fehler");
                foreach (var teil in Teile.Alle) Soll(!string.IsNullOrWhiteSpace(s.Pruefen(teil)), name + ": leerer Befund " + teil.Id);
                var befundVorher = string.Join("|", Teile.Alle.Select(x => x.Befund(s.Zustand)));
                Soll(befundVorher != string.Join("|", Teile.Alle.Select(x => x.Befund(heil))), name + ": kein Befund verrät die Ursache");
                foreach (var id in s.Ursache.Loesung) s.Ausfuehren(Teile.Aktion(id));
                Soll(t.Behoben(s.Zustand), name + ": die Lösung behebt den Fehler nicht");
                if (t.Bewertet) s.Pruefen(Teile.Alle[0]); // Gegenprobe nach der Maßnahme
                var e = t.Bewertet
                    ? s.Abschliessen(s.Ursache.Id, s.Ursache.Befund, "Dieser Befund tritt nur bei genau dieser Ursache auf.")
                    : s.Abschliessen(s.Ursache.Id);
                Soll(e.Behoben && e.Richtig && e.Punkte == 100 && e.Sterne == 3, name + $": Bewertung {e.Punkte}");
                if (t.Bewertet) Soll(s.Ursache.Befund != null && t.Ursachen.Select(x => x.Befund).Distinct().Count() == t.Ursachen.Count, name + ": Befunde fehlen oder sind nicht eindeutig");
            }

        foreach (var t in Tickets.Alle)
            foreach (var u in t.Ursachen)
            {
                Soll(u.Anleitung.Length > 20, $"{t.Id}/{u.Id}: Lösungsanleitung fehlt");
                Soll(!t.Dringend || !string.IsNullOrWhiteSpace(u.Workaround), $"{t.Id}/{u.Id}: dringender Fall ohne Workaround");
            }
        Soll(Tickets.Alle.Count >= 30, "zu wenige Fälle");

        var dns = Sitzung.Zufaellig(Tickets.Alle[3], new Random(1));
        var d = new Sitzung(Tickets.Alle[3], 0);
        Soll(Text(d, "ping 192.168.178.1").Contains("Verloren = 0"), "DNS-Fall: Router nicht erreichbar");
        Soll(Text(d, "ping 8.8.8.8").Contains("Verloren = 0"), "DNS-Fall: 8.8.8.8 nicht erreichbar");
        Soll(Text(d, "ping google.de").Contains("nicht finden"), "DNS-Fall: Name wird aufgelöst");
        Soll(Text(d, "nslookup google.de").Contains("192.168.178.99"), "DNS-Fall: falscher Server fehlt");
        Text(d, "netsh interface ip set dns \"Ethernet\" dhcp");
        Soll(d.Zustand.Internet, "DNS-Fall: netsh repariert nicht");
        Soll(Text(d, "format c:").Contains("falsch geschrieben"), "unbekannter Befehl");
        Soll(Text(new Sitzung(Tickets.Alle[0], 0), "ipconfig").Contains("kein Terminal"), "Terminal ohne Windows");
        foreach (var t in Tickets.Alle)
            for (int i = 0; i < t.Ursachen.Count; i++)
                foreach (var b in Terminal.Befehle) Terminal.Ausfuehren(new Sitzung(t, i), b.EndsWith(' ') ? b + "google.de" : b);

        // Layout: Grenzen, Fokus, kaputte Datei.
        var lay = new Layout { Auftrag = 5000, Werkzeuge = 10 }.Gesund();
        Soll(lay.Auftrag == Layout.Maximum && lay.Werkzeuge == Layout.Minimum, "Layout: Breiten werden nicht begrenzt");
        lay.FokusUmschalten();
        Soll(lay.AuftragZu && lay.WerkzeugeZu, "Layout: Fokus schließt nicht beide Bereiche");
        lay.FokusUmschalten();
        Soll(!lay.AuftragZu && !lay.WerkzeugeZu, "Layout: zweiter Fokus öffnet nicht wieder");
        Soll(Layout.AusJson("{kaputt").Auftrag == Layout.AuftragStandard && Layout.AusJson(null).Werkzeuge == Layout.WerkzeugeStandard, "Layout: kaputte Datei muss Standard ergeben");
        var rund = Layout.AusJson(new Layout { Auftrag = 400, WerkzeugeZu = true }.ZuJson());
        Soll(rund.Auftrag == 400 && rund.WerkzeugeZu, "Layout: Speichern und Laden verliert Werte");

        // Proxy: WinHTTP und Browser-Proxy sind verschieden.
        var proxy = new Sitzung(Tickets.Alle[3], 2);
        Soll(Text(proxy, "netsh winhttp show proxy").Contains("Direktzugriff"), "Proxy-Fall: WinHTTP muss Direktzugriff zeigen");
        Soll(Text(proxy, "netsh winhttp show proxy").Contains("Windows-Einstellungen"), "Proxy-Fall: Hinweis auf Browser-Proxy fehlt");
        Text(proxy, "netsh winhttp reset proxy");
        Soll(!proxy.Zustand.Internet, "Proxy-Fall: winhttp reset darf den Browser-Proxy nicht beheben");
        Soll(Text(proxy, "Get-ItemProperty 'HKCU:\\Software\\Microsoft\\Windows\\CurrentVersion\\Internet Settings'").Contains("10.0.0.99"), "Proxy-Fall: Browser-Proxy nicht sichtbar");
        proxy.Ausfuehren(Teile.Aktion("win.proxyaus"));
        Soll(proxy.Zustand.Internet, "Proxy-Fall: Einstellungen beheben den Fehler nicht");

        // Backup: erst mit gelungener Testwiederherstellung behoben.
        var bk = new Sitzung(Tickets.Alle.Single(x => x.Id == "t26"), 0);
        bk.Ausfuehren(Teile.Aktion("nas.ein"));
        Soll(!bk.Ticket.Behoben(bk.Zustand), "Backup: ohne Testwiederherstellung darf der Fall nicht als behoben gelten");
        bk.Ausfuehren(Teile.Aktion("backup.restoretest"));
        Soll(bk.Ticket.Behoben(bk.Zustand), "Backup: nach Testwiederherstellung muss der Fall behoben sein");

        // Ransomware: erst eindämmen und melden, dann wiederherstellen.
        var rw = new Sitzung(Tickets.Alle.Single(x => x.Id == "t31"), 0);
        rw.Pruefen(Teile.Alle.Single(x => x.Id == "defender"));
        rw.Ausfuehren(Teile.Aktion("defender.neu"));
        Soll(rw.Zustand.Ransomware && rw.Reihenfolgefehler == 1, "Ransomware: Wiederherstellen vor Eindämmen muss scheitern");
        rw.Ausfuehren(Teile.Aktion("defender.isolieren"));
        rw.Ausfuehren(Teile.Aktion("defender.neu"));
        Soll(rw.Zustand.Ransomware, "Ransomware: ohne Meldung darf nicht wiederhergestellt werden");
        rw.Ausfuehren(Teile.Aktion("defender.melden"));
        rw.Ausfuehren(Teile.Aktion("defender.neu"));
        Soll(rw.Ticket.Behoben(rw.Zustand), "Ransomware: nach Eindämmen, Melden und Wiederherstellen muss der Fall behoben sein");
        var rwe = rw.Abschliessen("mail", rw.Ursache.Befund, "Die Endung .locked kam direkt nach dem Öffnen des Anhangs.");
        Soll(rwe.Punkte < 100 && rwe.Text.Contains("Wiederherstellen versucht"), "Ransomware: Reihenfolgefehler fehlt in der Bewertung");

        // Bewertung: falscher Befund, keine Begründung, keine Gegenprobe kosten Punkte.
        var bw = new Sitzung(Tickets.Alle[3], 0);
        bw.Pruefen(Teile.Alle[0]);
        foreach (var id in bw.Ursache.Loesung) bw.Ausfuehren(Teile.Aktion(id));
        var schlecht = bw.Abschliessen("dns", "falscher Befund", "");
        Soll(schlecht.Punkte == 80 && schlecht.Text.Contains("Gegenprobe") && schlecht.Text.Contains("Begründung"), "Bewertung der Diagnose: Abzüge falsch " + schlecht.Punkte);

        var teuer = new Sitzung(Tickets.Alle[0], 0);
        teuer.Ausfuehren(Teile.Aktion("netzteil.neu"));
        Soll(teuer.UnnoetigeKaeufe == 1 && teuer.Kosten == 60 && teuer.BlindRepariert, "Kosten oder Blindreparatur nicht gezählt");
        Soll(!teuer.Abschliessen("leiste").Behoben, "unbehobenes Ticket abgeschlossen");
        teuer.Ausfuehren(Teile.Aktion("leiste.schalter"));
        var te = teuer.Abschliessen("netzteil");
        Soll(te.Punkte == 55 && te.Sterne == 1, "Abzüge falsch: " + te.Punkte);
        return fehler;
    }
}
