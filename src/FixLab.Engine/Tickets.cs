namespace FixLab.Engine;

/// <summary>Eine mögliche Ursache. <see cref="Loesung"/> sind die Aktionen, die sie beheben.</summary>
public sealed record Ursache(string Id, string Name, Action<Zustand> Einbauen, string[] Loesung, string Hinweis1, string Hinweis2);

public sealed record Ticket(string Id, string Titel, string Stufe, string Melder, string Text, string Ziel,
    Func<Zustand, bool> Behoben, IReadOnlyList<Ursache> Ursachen);

public static class Tickets
{
    static Ursache U(string id, string name, Action<Zustand> e, string loesung, string h1, string h2)
        => new(id, name, e, loesung.Split(' '), h1, h2);

    public static IReadOnlyList<Ticket> Alle { get; } = new Ticket[]
    {
        new("t1", "Rechner geht nicht an", "leicht", "Frau Becker, Buchhaltung",
            "„Ich drücke auf den Knopf und es passiert einfach gar nichts.“", "Der PC startet bis zum Windows-Desktop.",
            z => z.Windows, new[] {
                U("leiste", "Steckdosenleiste ausgeschaltet", z => z.LeisteAn = false, "leiste.schalter", "Fang ganz vorne beim Strom an.", "Schau dir die Steckdosenleiste an."),
                U("kabel", "Netzkabel lose", z => z.Stromkabel = false, "stromkabel.stecken", "Kommt der Strom überhaupt beim PC an?", "Prüfe, ob das Netzkabel fest sitzt."),
                U("schalter", "Netzteilschalter aus", z => z.NetzteilSchalter = false, "netzteil.schalter", "Bis zum Gehäuse kommt der Strom. Und danach?", "Auf der Rückseite hat das Netzteil einen eigenen Schalter."),
                U("netzteil", "Netzteil defekt", z => z.NetzteilOk = false, "netzteil.neu", "Wenn Leiste, Kabel und Schalter stimmen, miss nach.", "Der Netzteiltester sagt dir, ob Spannung herauskommt."),
                U("taster", "Ein-Taster defekt", z => z.TasterOk = false, "taster.neu", "Das Mainboard hat Strom. Was löst den Start aus?", "Teste den Taster mit dem Brückentest.") }),
        new("t2", "Bildschirm bleibt schwarz", "leicht", "Herr Yilmaz, Vertrieb",
            "„Der Rechner läuft, ich höre die Lüfter, aber der Bildschirm bleibt dunkel.“", "Auf dem Monitor erscheint der Desktop.",
            z => z.Windows, new[] {
                U("aus", "Monitor ausgeschaltet", z => z.MonitorAn = false, "monitor.ein", "Der PC läuft. Folge dem Bild nach hinten.", "Leuchtet die Lampe am Monitor?"),
                U("eingang", "Falscher Eingang am Monitor", z => z.MonitorEingang = false, "monitor.eingang", "Der Monitor meldet etwas. Lies genau.", "Vergleiche den gewählten Eingang mit dem Anschluss des Kabels."),
                U("kabel", "Bildschirmkabel lose", z => z.VideoKabel = false, "videokabel.stecken", "„Kein Signal“ heißt: beim Monitor kommt nichts an.", "Prüfe beide Stecker des Bildschirmkabels."),
                U("sitz", "Grafikkarte nicht eingerastet", z => z.GrafikSitzt = false, "grafik.neu_einsetzen", "Kabel und Monitor stimmen? Dann sieh ins Gehäuse.", "Sitzt die Grafikkarte richtig im Steckplatz?"),
                U("grafik", "Grafikkarte defekt", z => z.GrafikOk = false, "grafik.neu", "Prüfe nacheinander Monitor, Kabel und Karte.", "Teste die Grafikkarte, auch wenn sie fest sitzt.") }),
        new("t3", "Langes Piepen beim Start", "mittel", "Frau Nowak, Empfang",
            "„Seit dem Büroumzug piept der Rechner nur noch und startet nicht.“", "Der PC startet bis zum Windows-Desktop.",
            z => z.Windows, new[] {
                U("sitz", "RAM-Riegel locker", z => z.RamSitzt = false, "ram.neu_einsetzen", "Piepcodes kommen vom Selbsttest des Mainboards.", "Langes, wiederholtes Piepen deutet auf den Arbeitsspeicher."),
                U("defekt", "RAM-Riegel defekt", z => z.RamOk = false, "ram.neu", "Piepcodes kommen vom Selbsttest des Mainboards.", "Prüfe den Arbeitsspeicher, auch wenn er fest sitzt.") }),
        new("t4", "LAN geht, Internet nicht", "mittel", "Herr Schulz, Lager",
            "„Der Drucker im Netz druckt, aber keine einzige Webseite lädt.“", "Webseiten laden wieder.",
            z => z.Internet, new[] {
                U("dns", "Falscher DNS-Server eingetragen", z => { z.DnsManuell = true; z.FesterDns = "192.168.178.99"; }, "win.dnsauto", "Prüfe von unten nach oben: Router, Internet-IP, Name.", "Wenn ping 8.8.8.8 geht, aber ping google.de nicht, liegt es an den Namen."),
                U("gateway", "Falsches Standardgateway", z => { z.IpAutomatisch = false; z.FestesGateway = "192.168.178.254"; }, "win.ipauto", "Das eigene Netz funktioniert. Wie kommt ein Paket hinaus?", "Vergleiche das Gateway aus ipconfig mit der Adresse des Routers."),
                U("proxy", "Falscher Proxy eingetragen", z => z.Proxy = "10.0.0.99:8080", "win.proxyaus", "ping geht, der Browser nicht?", "Sieh nach, ob ein Proxy eingetragen ist: netsh winhttp show proxy."),
                U("wan", "WAN-Kabel am Router lose", z => z.WanKabel = false, "router.wan", "Wie weit kommt tracert?", "Sieh dir die Lampen und Kabel am Router an."),
                U("anbieter", "Störung beim Internetanbieter", z => z.AnbieterOk = false, "router.anbieter", "Wie weit kommt tracert?", "Router und Kabel sind in Ordnung, die Internet-Lampe nicht.") }),
        new("t5", "Gar kein Netz", "mittel", "Frau Aydin, Personal",
            "„Unten rechts steht ‚Nicht verbunden‘. Ich komme an nichts mehr heran.“", "Netzwerk und Internet funktionieren wieder.",
            z => z.Internet, new[] {
                U("kabel", "LAN-Kabel defekt", z => z.LanKabel = false, "lankabel.neu", "Gibt es überhaupt eine Verbindung auf Schicht 1?", "Prüfe das Kabel mit dem Kabeltester."),
                U("port", "Switch-Port defekt", z => z.SwitchPortOk = false, "switch.umstecken", "Gibt es überhaupt eine Verbindung auf Schicht 1?", "Sieh dir die LED am Switch an."),
                U("deaktiviert", "Netzwerkadapter deaktiviert", z => z.NicAktiv = false, "win.adapter", "Was meldet Windows über den Adapter?", "Get-NetAdapter zeigt den Status."),
                U("treiber", "Netzwerktreiber fehlt", z => z.NicTreiber = false, "win.treiber", "Was meldet Windows über den Adapter?", "Öffne die Windows-Netzwerkeinstellungen und sieh nach dem Treiber."),
                U("karte", "Netzwerkkarte defekt", z => z.NicOk = false, "nic.neu", "Gibt es überhaupt eine Verbindung auf Schicht 1?", "Schließe Kabel und Port aus, dann bleibt die Karte.") }),
        new("t6", "Rechner geht nach Minuten aus", "mittel", "Herr Weber, Konstruktion",
            "„Er läuft ein paar Minuten, wird laut und ist dann einfach aus.“", "Der PC bleibt an und die Temperatur ist normal.",
            z => z.Windows && !z.Ueberhitzt, new[] {
                U("staub", "Kühler voller Staub", z => z.Entstaubt = false, "kuehler.reinigen", "Laut und heiß – was soll ihn kühlen?", "Sieh dir den CPU-Kühler an."),
                U("luefter", "CPU-Lüfter defekt", z => z.LuefterOk = false, "kuehler.neu", "Laut und heiß – was soll ihn kühlen?", "Dreht sich der CPU-Lüfter?"),
                U("paste", "Wärmeleitpaste ausgetrocknet", z => z.PasteOk = false, "kuehler.paste", "Auch ein sauberer Kühler muss die Wärme erst bekommen.", "Prüfe die Wärmeleitpaste.") }),
        new("t7", "Rechner ist sehr langsam", "mittel", "Frau Hoffmann, Einkauf",
            "„Bis Outlook offen ist, kann ich Kaffee kochen.“", "Der PC arbeitet wieder zügig.",
            z => z.Windows && !z.Langsam, new[] {
                U("voll", "Datenträger fast voll", z => z.SsdVoll = true, "ssd.aufraeumen", "Was ist knapp: Speicher oder Platz?", "Prüfe Belegung und Zustand der SSD."),
                U("krank", "SSD geht kaputt", z => z.SsdKrank = true, "ssd.neu", "Was ist knapp: Speicher oder Platz?", "Get-PhysicalDisk zeigt den Zustand des Laufwerks."),
                U("ram", "Zu wenig Arbeitsspeicher", z => z.RamGb = 4, "ram.neu", "Was ist knapp: Speicher oder Platz?", "systeminfo zeigt, wie viel Arbeitsspeicher verbaut ist.") }),
        new("t8", "Kein Startlaufwerk gefunden", "schwer", "Herr Kaya, Versand",
            "„Da steht nur englischer Text auf schwarzem Grund. Windows kommt nicht.“", "Windows startet wieder von der SSD.",
            z => z.Windows, new[] {
                U("sata", "SATA-Kabel lose", z => z.SataKabel = false, "sata.stecken", "Lies die Meldung und frag das BIOS, was es sieht.", "Wird die SSD erkannt? Prüfe ihr Kabel."),
                U("ssd", "SSD defekt", z => z.SsdOk = false, "ssd.neu", "Lies die Meldung und frag das BIOS, was es sieht.", "Wird die SSD auch mit festem Kabel nicht erkannt?"),
                U("boot", "Startet vom vergessenen USB-Stick", z => { z.BootUsbZuerst = true; z.UsbStick = true; }, "usb.abziehen", "Von welchem Laufwerk versucht der PC zu starten?", "Steckt noch etwas im USB-Anschluss?") }),
        new("t9", "Drucker druckt nicht", "schwer", "Frau Meyer, Geschäftsleitung",
            "„Ich muss einen Vertrag drucken und es kommt nichts heraus.“", "Ein Testdruck kommt aus dem Drucker.",
            z => z.Drucken, new[] {
                U("aus", "Drucker ausgeschaltet", z => z.DruckerAn = false, "drucker.ein", "Fang beim Gerät an.", "Zeigt der Drucker etwas an?"),
                U("stau", "Papierstau", z => z.Papierstau = true, "drucker.stau", "Fang beim Gerät an.", "Lies das Display des Druckers."),
                U("schlange", "Auftrag hängt in der Warteschlange", z => z.WarteschlangeHaengt = true, "druck.leeren", "Das Gerät ist bereit. Was passiert in Windows?", "Öffne die Warteschlange."),
                U("spooler", "Druckwarteschlangendienst beendet", z => z.SpoolerLaeuft = false, "druck.dienst", "Das Gerät ist bereit. Was passiert in Windows?", "Läuft der Dienst „Druckwarteschlange“? Get-Service spooler."),
                U("port", "Falsche Drucker-IP am Anschluss", z => z.DruckerPort = "192.168.178.60", "druck.port", "Erreicht der PC den richtigen Drucker?", "Vergleiche den Anschluss in Windows mit der IP am Drucker-Display.") }),
    };
}
