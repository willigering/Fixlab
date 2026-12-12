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
                var e = s.Abschliessen(s.Ursache.Id);
                Soll(e.Behoben && e.Richtig && e.Punkte == 100 && e.Sterne == 3, name + $": Bewertung {e.Punkte}");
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
