namespace FixLab.Engine;

/// <summary>Eine mögliche Ursache. <see cref="Loesung"/> sind die Aktionen, die sie beheben.</summary>
public sealed record Ursache(string Id, string Name, Action<Zustand> Einbauen, string[] Loesung, string Hinweis1, string Hinweis2)
{
    /// <summary>Schritt für Schritt, wie man die Ursache im Alltag behebt.</summary>
    public string Anleitung { get; init; } = "";
    /// <summary>Notlösung, mit der der Benutzer sofort weiterarbeiten kann, bis die Reparatur möglich ist.</summary>
    public string Workaround { get; init; }
    /// <summary>Der Befund, der diese Ursache belegt (nur bei bewerteten Fällen).</summary>
    public string Befund { get; init; }
}

public sealed record Ticket(string Id, string Titel, string Stufe, string Melder, string Text, string Ziel,
    Func<Zustand, bool> Behoben, IReadOnlyList<Ursache> Ursachen)
{
    /// <summary>Dringender Fall: erst der Workaround, damit der Benutzer weiterarbeiten kann, dann die Reparatur.</summary>
    public bool Dringend { get; init; }
    /// <summary>Bewerteter Fall: Befund vor der Maßnahme wählen, Ursache begründen, nach der Reparatur gegenprüfen.</summary>
    public bool Bewertet { get; init; }
}

public static class Tickets
{
    static Ursache U(string id, string name, Action<Zustand> e, string loesung, string h1, string h2)
        => new(id, name, e, loesung.Split(' '), h1, h2);

    static readonly HashSet<string> DringendeFaelle = new() { "t1", "t5", "t9", "t15", "t16", "t17", "t18", "t23", "t24", "t30", "t31" };

    static readonly HashSet<string> BewerteteFaelle = new() { "t4", "t16", "t26", "t31" };

    /// <summary>Alle Fälle mit Lösungsanleitung und Workaround aus <see cref="Loesungen"/>.</summary>
    static IReadOnlyList<Ticket> alle;
    public static IReadOnlyList<Ticket> Alle => alle ??= Roh.Select(t => t with
    {
        Dringend = DringendeFaelle.Contains(t.Id),
        Bewertet = BewerteteFaelle.Contains(t.Id),
        Ursachen = t.Ursachen.Select(u => Loesungen.Zu(t.Id, u.Id) is var l
            ? u with { Anleitung = l.Anleitung, Workaround = l.Workaround, Befund = Befunde.Zu(t.Id, u.Id) } : u).ToList(),
    }).ToList();

    static IReadOnlyList<Ticket> Roh { get; } = new Ticket[]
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
                U("proxy", "Falscher Proxy in den Browser-Einstellungen", z => { z.Proxy = "10.0.0.99:8080"; z.ProxyNurBrowser = true; }, "win.proxyaus", "ping geht, der Browser nicht?", "Der Browser nutzt die Proxy-Einstellung der Windows-Einstellungen. WinHTTP (netsh winhttp show proxy) kann davon abweichen, prüfe beides."),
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
        new("t10", "Tastatur und Maus reagieren nicht", "leicht", "Herr Fischer, Marketing",
            "„Ich tippe und klicke, aber auf dem Bildschirm tut sich nichts.“", "Tastatur und Maus funktionieren.",
            z => z.Eingabe, new[] {
                U("tastatur", "Tastaturstecker locker", z => z.TastaturKabel = false, "tastatur.stecken", "Welches Gerät reagiert nicht: beide oder nur eins?", "Sieh dir den Stecker der Tastatur an."),
                U("batterie", "Batterie der Maus leer", z => z.MausBatterie = false, "maus.batterie", "Die Tastatur geht, die Maus nicht. Hat die Maus Strom?", "Leuchtet die Maus?"),
                U("empfaenger", "Funkempfänger nicht eingesteckt", z => z.Empfaenger = false, "maus.empfaenger", "Die Maus hat Strom, der Zeiger bewegt sich nicht.", "Wo ist der kleine USB-Empfänger der Maus?") }),
        new("t11", "Kein Ton", "leicht", "Frau Lehmann, Schulung",
            "„Im Video sehe ich alles, höre aber nichts.“", "Der Ton kommt aus den Lautsprechern.",
            z => z.Ton, new[] {
                U("stumm", "Ton in Windows stummgeschaltet", z => z.Stumm = true, "ton.stumm", "Fang bei Windows an, das ist der schnellste Test.", "Sieh dir das Lautsprechersymbol an."),
                U("geraet", "Falsches Wiedergabegerät", z => z.WiedergabeRichtig = false, "ton.geraet", "Windows spielt Ton ab, nur nicht auf den richtigen Lautsprechern.", "Welches Wiedergabegerät ist als Standard eingestellt?"),
                U("treiber", "Audiotreiber fehlt", z => z.AudioTreiber = false, "ton.treiber", "Gibt es überhaupt ein Wiedergabegerät?", "Sieh im Geräte-Manager nach Ausrufezeichen."),
                U("kabel", "Lautsprecher ohne Strom", z => z.LautsprecherOk = false, "lautsprecher.strom", "Windows scheint in Ordnung. Wie sieht es bei den Lautsprechern aus?", "Leuchtet die Lampe an den Lautsprechern?") }),
        new("t12", "Laptop findet das WLAN nicht", "mittel", "Herr Demir, Außendienst",
            "„Gestern ging es noch. Heute zeigt mein Laptop kein Firmen-WLAN.“", "Der Laptop ist mit dem WLAN verbunden.",
            z => z.Wlan, new[] {
                U("flug", "Flugmodus aktiviert", z => z.Flugmodus = true, "wlan.flug", "Prüfe zuerst, ob der Laptop überhaupt funken darf.", "Sieh dir die Schnelleinstellungen an."),
                U("adapter", "WLAN-Adapter deaktiviert", z => z.WlanAdapter = false, "wlan.adapter", "Prüfe zuerst, ob der Laptop überhaupt funken darf.", "Sieh dir die Netzwerkverbindungen an."),
                U("passwort", "WLAN-Schlüssel wurde geändert", z => z.WlanPasswortOk = false, "wlan.passwort", "Das Netz ist da, die Anmeldung scheitert.", "Was meldet Windows beim Verbinden?"),
                U("routerwlan", "WLAN am Router ausgeschaltet", z => z.RouterWlan = false, "router.wlan", "Andere Netze sind sichtbar, aber das Firmennetz fehlt.", "Sieh am Router nach der WLAN-Lampe.") }),
        new("t13", "Windows-Update hängt", "mittel", "Frau Krüger, Verwaltung",
            "„Seit zwei Tagen steht das Update auf 30 Prozent.“", "Die Updates werden installiert.",
            z => z.Updates, new[] {
                U("dienst", "Update-Dienst beendet", z => z.UpdateDienst = false, "update.dienst", "Was meldet das Update genau, und läuft der zugehörige Dienst?", "Prüfe den Dienst „Windows Update“."),
                U("cache", "Update-Cache beschädigt", z => z.UpdateCacheOk = false, "update.cache", "Der Dienst läuft, der Fortschritt bleibt trotzdem stehen.", "Lies den Fehlercode des Updates."),
                U("voll", "Zu wenig Speicherplatz", z => z.SsdVoll = true, "ssd.aufraeumen", "Braucht ein Update nicht auch Platz?", "Prüfe die Belegung der SSD.") }),
        new("t14", "Anmeldung nicht möglich", "mittel", "Herr Albrecht, Controlling",
            "„Windows sagt, mein Kennwort sei falsch. Ich habe es nicht geändert.“", "Der Benutzer kann sich anmelden.",
            z => z.Anmeldung, new[] {
                U("caps", "Feststelltaste aktiv", z => z.CapsLock = true, "tastatur.caps", "Lies die Meldung neben dem Eingabefeld genau.", "Sieh dir die Tastatur an."),
                U("gesperrt", "Konto nach Fehlversuchen gesperrt", z => z.KontoGesperrt = true, "konto.entsperren", "Lies die Meldung genau: Was steht über das Konto?", "Das Konto ist gesperrt, das kann nur ein Administrator ändern."),
                U("abgelaufen", "Kennwort abgelaufen", z => z.KennwortAbgelaufen = true, "konto.kennwort", "Lies die Meldung genau: Was steht über das Kennwort?", "Das Kennwort muss neu gesetzt werden.") }),
        new("t15", "Keine E-Mails mehr", "mittel", "Frau Schröder, Geschäftsleitung",
            "„Ich bekomme seit dem Morgen nichts mehr, und meine Mails gehen nicht raus.“", "Outlook sendet und empfängt wieder.",
            z => z.Mail, new[] {
                U("offline", "Outlook im Offline-Modus", z => z.OutlookOffline = true, "outlook.online", "Sieh dir den Rand von Outlook genau an.", "Steht dort „Offline arbeiten“?"),
                U("voll", "Postfach voll", z => z.PostfachVoll = true, "outlook.archiv", "Lies die Fehlermeldung von Outlook.", "Das Postfach hat eine Größengrenze."),
                U("server", "Mailserver gestört", z => z.MailServerOk = false, "outlook.server", "Haben auch die Kollegen das Problem?", "Wenn es alle betrifft, liegt es am Server.") }),
        new("t16", "Pop-ups und fremde Startseite", "schwer", "Herr Brandt, Vertrieb",
            "„Seit gestern springen ständig Fenster auf und mein Browser öffnet eine fremde Seite.“", "Der Rechner ist sauber und läuft ohne Pop-ups.",
            z => z.Sicher, new[] {
                U("adware", "Adware durch Programm-Installation", z => z.Adware = true, "defender.scan", "Was sagt der Virenschutz über den Rechner?", "Mach einen Scan und sieh dir die Funde an."),
                U("ransom", "Verschlüsselungstrojaner (Ransomware)", z => z.Ransomware = true, "defender.isolieren defender.melden defender.neu", "Sieh dir den Desktop und die Dateien genau an.", "Die Dateien sind verschlüsselt. Ein Scan reicht hier nicht.") }),
        new("t17", "Laufwerk S: nicht erreichbar", "mittel", "Herr Winter, Vertrieb",
            "„Alle Kundendaten liegen auf S:, und das zeigt nur ein rotes Kreuz.“", "Das Netzlaufwerk S: lässt sich öffnen.",
            z => z.Laufwerk, new[] {
                U("server", "Dateiserver reagiert nicht", z => z.ServerOk = false, "server.neustart", "Kommen die Kollegen an das Laufwerk?", "Wenn alle betroffen sind, schau beim Server."),
                U("rechte", "Zugriffsrechte entzogen", z => z.BerechtigungOk = false, "laufwerk.rechte", "Lies die Fehlermeldung beim Öffnen genau.", "Die Meldung nennt eine Berechtigung."),
                U("verbinden", "Laufwerksverbindung nach Ruhezustand getrennt", z => z.LaufwerkVerbunden = false, "laufwerk.verbinden", "Das Laufwerk ist bekannt, aber nicht verbunden.", "Wann hat es zuletzt funktioniert?") }),
        new("t18", "VPN verbindet nicht", "schwer", "Herr Dr. Vogel, Geschäftsführung",
            "„Ich sitze im Homeoffice und komme nicht ins Firmennetz. In einer Stunde ist die Telko.“", "Das VPN ist verbunden.",
            z => z.Vpn, new[] {
                U("kennwort", "VPN-Kennwort abgelaufen", z => z.VpnKennwortOk = false, "vpn.kennwort", "Lies die Meldung des VPN-Clients genau.", "Es geht um das Kennwort."),
                U("zertifikat", "VPN-Zertifikat abgelaufen", z => z.VpnZertOk = false, "vpn.zertifikat", "Lies die Meldung des VPN-Clients genau.", "Es geht um ein Zertifikat."),
                U("firewall", "Firewall blockiert den VPN-Client", z => z.VpnFirewallOk = false, "vpn.firewall", "Es gibt keine Fehlermeldung, nur eine Zeitüberschreitung.", "Prüfe, ob der Client durch die Firewall darf.") }),
        new("t19", "Uhrzeit falsch, Webseiten melden Zertifikatsfehler", "mittel", "Frau Peters, Empfang",
            "„Jeden Morgen steht auf dem PC wieder ein anderes Datum, und Webseiten warnen mich.“", "Datum und Uhrzeit stimmen.",
            z => z.Zeit, new[] {
                U("batterie", "Knopfzelle auf dem Mainboard leer", z => z.CmosOk = false, "uhr.batterie", "Merkt sich der PC die Zeit, wenn er aus ist?", "Die Uhr läuft im ausgeschalteten Zustand mit einer eigenen Batterie."),
                U("zeitzone", "Falsche Zeitzone", z => z.ZeitzoneOk = false, "uhr.zeitzone", "Wie falsch geht die Uhr, und stimmt die Minute?", "Die Minuten stimmen, die Stunden nicht."),
                U("dienst", "Zeitdienst beendet", z => z.ZeitDienst = false, "uhr.dienst", "Wird die Uhr noch abgeglichen?", "Die Uhr driftet langsam weg.") }),
        new("t20", "Laptop lädt nicht", "mittel", "Herr Schäfer, Außendienst",
            "„Der Akku ist leer und das Ladegerät tut nichts.“", "Der Laptop lädt.",
            z => z.Laden, new[] {
                U("netzteil", "Netzteil defekt", z => z.LadegeraetOk = false, "lade.neu", "Fang beim Netzteil an. Kommt etwas heraus?", "Miss die Spannung am Stecker."),
                U("buchse", "Ladebuchse ausgeleiert", z => z.LadebuchseOk = false, "lade.buchse", "Netzteil und Akku scheinen zu stimmen. Wie sitzt der Stecker?", "Bewege den Stecker leicht."),
                U("akku", "Akku verschlissen", z => z.AkkuOk = false, "akku.neu", "Das Netzteil liefert Spannung, der Akku nimmt sie nicht auf.", "Sieh dir den Zustand des Akkus an.") }),
        new("t21", "Bildschirm flackert", "mittel", "Frau Albers, Konstruktion",
            "„Das Bild flimmert, mir tun nach einer halben Stunde die Augen weh.“", "Das Bild steht ruhig.",
            z => z.Anzeige, new[] {
                U("hz", "Bildwiederholrate zu niedrig", z => z.WiederholrateOk = false, "anzeige.hz", "Prüfe erst die Software, dann das Kabel.", "Sieh dir die Anzeigeeinstellungen an."),
                U("treiber", "Grafiktreiber fehlt", z => z.AnzeigeTreiberOk = false, "anzeige.treiber", "Prüfe erst die Software, dann das Kabel.", "Welcher Treiber ist für die Grafikkarte eingetragen?"),
                U("kabel", "Bildschirmkabel defekt", z => z.FlimmerKabelOk = false, "anzeige.kabel", "Ändert sich das Flackern, wenn du etwas anfasst?", "Wackle am Bildschirmkabel.") }),
        new("t22", "Excel stürzt ab", "mittel", "Herr Kraus, Buchhaltung",
            "„Jedes Mal, wenn ich meine Monatsliste öffne, ist Excel weg.“", "Die Programme laufen stabil.",
            z => z.Programme, new[] {
                U("haengt", "Programm hängt", z => z.ProgrammHaengt = true, "programm.beenden", "Was sagt der Task-Manager zu dem Programm?", "Steht dort „Keine Rückmeldung“?"),
                U("addin", "Defektes Add-In", z => z.AddInOk = false, "programm.addin", "Was steht in der Ereignisanzeige?", "Die Ereignisanzeige nennt ein Add-In."),
                U("office", "Office-Installation beschädigt", z => z.OfficeOk = false, "programm.reparatur", "Betrifft es nur Excel oder auch andere Programme?", "Mehrere Office-Programme stürzen ab.") }),
        new("t23", "Blue Screen nach Neustart", "schwer", "Frau Maier, Personalabteilung",
            "„Gestern Abend nach den Updates kam ein blauer Bildschirm, und seitdem startet der Rechner immer wieder neu.“", "Windows startet normal.",
            z => z.Windows, new[] {
                U("treiber", "Fehlerhafter Treiber", z => z.TreiberOk = false, "bsod.treiber", "Lies den Stoppcode auf dem blauen Bildschirm.", "Die Datei im Stoppcode gehört zu einem Treiber."),
                U("sys", "Beschädigte Systemdateien", z => z.SysdateienOk = false, "bsod.sfc", "Lies den Stoppcode auf dem blauen Bildschirm.", "Der Systemdateiprüfer kennt den Fehler."),
                U("update", "Fehlerhaftes Windows-Update", z => z.UpdateOk = false, "bsod.update", "Wann hat der Fehler angefangen?", "Direkt nach dem letzten Update.") }),
        new("t24", "Kamera und Mikrofon gehen in Teams nicht", "mittel", "Frau Reinhardt, Geschäftsleitung",
            "„In fünf Minuten beginnt die Videokonferenz und die anderen sehen und hören mich nicht.“", "Kamera und Mikrofon funktionieren in Teams.",
            z => z.Konferenz, new[] {
                U("datenschutz", "Kamerazugriff für Apps ausgeschaltet", z => z.KamZugriff = false, "kamera.zugriff", "Teams meldet „Keine Kamera gefunden“. Sieh nach, ob Windows der App die Kamera erlaubt.", "Die Datenschutz-Einstellungen entscheiden, welche Apps die Kamera nutzen dürfen."),
                U("blende", "Kamera-Blende zugeschoben", z => z.KamAbdeckungOffen = false, "kamera.abdeckung", "Teams findet die Kamera, das Bild ist schwarz.", "Sieh dir die Kamera selbst an."),
                U("mikro", "Falsches Mikrofon als Standard", z => z.MikroGeraetOk = false, "mikro.geraet", "Das Bild stimmt, nur der Ton fehlt.", "Welches Eingabegerät ist in Windows gewählt?") }),
        new("t25", "Remotedesktop verbindet nicht", "mittel", "Herr Lindner, Homeoffice",
            "„Ich will mich auf meinen Büro-PC schalten, aber die Verbindung kommt nicht zustande.“", "Die Remotedesktop-Verbindung steht.",
            z => z.Rdp, new[] {
                U("aus", "Remotedesktop am Zielrechner ausgeschaltet", z => z.RdpAn = false, "rdp.ein", "Der Zielrechner ist erreichbar. Lauscht er auf Port 3389?", "Sieh in den Remoteeinstellungen des Zielrechners nach."),
                U("firewall", "Firewall blockiert Port 3389", z => z.RdpFirewall = false, "rdp.firewall", "Der Dienst ist an, es kommt trotzdem keine Verbindung.", "Prüfe die Firewall-Regeln des Zielrechners."),
                U("gruppe", "Benutzer nicht in der Gruppe Remotedesktopbenutzer", z => z.RdpBerechtigt = false, "rdp.gruppe", "Die Verbindung steht kurz, dann scheitert die Anmeldung.", "Lies die Meldung bei der Anmeldung genau.") }),
        new("t26", "Datensicherung schlägt fehl", "mittel", "Frau Neumann, Buchhaltung",
            "„Seit drei Nächten meldet die Sicherung einen Fehler. Ich hätte gern wieder ein sauberes Backup.“", "Die Sicherung läuft erfolgreich durch und eine Testwiederherstellung gelingt.",
            z => z.Backup && (!z.RestoreErforderlich || z.RestoreGetestet), new[] {
                U("nas", "NAS ohne Strom", z => { z.NasAn = false; z.RestoreErforderlich = true; }, "nas.ein backup.restoretest", "Lies das Sicherungsprotokoll. Ist das Ziel überhaupt da?", "Sieh dir das Gerät im Büro an."),
                U("voll", "Sicherungsziel ist voll", z => { z.BackupZielVoll = true; z.RestoreErforderlich = true; }, "backup.aufraeumen backup.restoretest", "Das Ziel ist erreichbar. Passt die Sicherung noch hinein?", "Das Protokoll nennt den freien Platz."),
                U("kennwort", "Kennwort des Sicherungskontos geändert", z => { z.BackupKennwortOk = false; z.RestoreErforderlich = true; }, "backup.kennwort backup.restoretest", "Das Ziel ist erreichbar und hat Platz. Wer lässt die Sicherung nicht herein?", "Lies die Fehlermeldung im Protokoll genau.") }),
        new("t27", "USB-Geräte werden nicht erkannt", "leicht", "Herr Böhm, Lager",
            "„Mein Scanner reagiert nicht mehr, und ein Stick wird auch nicht gefunden.“", "Die USB-Geräte werden erkannt.",
            z => z.Usb, new[] {
                U("port", "USB-Anschluss defekt", z => z.UsbPortOk = false, "usb.port", "Betrifft es alle Anschlüsse oder nur einen?", "Stecke das Gerät an einen anderen Anschluss."),
                U("hub", "USB-Hub ohne Netzteil", z => z.HubStrom = false, "usb.hub", "Hängen die Geräte an einem Hub?", "Leuchtet die Lampe am Hub?"),
                U("energie", "Windows schaltet USB-Geräte ab", z => z.UsbSparen = true, "usb.energie", "Es ging gestern noch. Was passiert nach einiger Zeit ohne Nutzung?", "Sieh dir die Energieoptionen an.") }),
        new("t28", "Bluetooth-Headset verbindet nicht", "leicht", "Frau Jäger, Kundenservice",
            "„Mein Headset findet den PC nicht. Ich muss gleich telefonieren.“", "Das Headset ist am PC verbunden.",
            z => z.Bluetooth, new[] {
                U("bt", "Bluetooth am PC ausgeschaltet", z => z.BtAn = false, "bt.ein", "Prüfe zuerst, ob der PC überhaupt funkt.", "Sieh in den Bluetooth-Einstellungen nach."),
                U("akku", "Akku des Headsets leer", z => z.HeadsetAkku = false, "headset.laden", "Der PC ist in Ordnung. Wie sieht es am Headset aus?", "Leuchtet am Headset eine Lampe?"),
                U("handy", "Headset noch mit dem Handy verbunden", z => z.HeadsetFrei = false, "bt.koppeln", "Das Headset ist an und der PC funkt. Wer hält es fest?", "Das Headset wird gefunden, aber nicht gekoppelt.") }),
        new("t29", "Webseite zeigt falsche Inhalte", "mittel", "Herr Winkler, Einkauf",
            "„Unser Intranet zeigt Unsinn, beim Kollegen nebenan sieht dieselbe Seite normal aus.“", "Die Webseite wird richtig angezeigt.",
            z => z.Browser, new[] {
                U("cache", "Browser-Cache veraltet", z => z.BrowserCacheOk = false, "browser.cache", "Beim Kollegen geht es. Was ist an deinem Browser anders?", "Probiere Strg+F5."),
                U("erweiterung", "Störende Browser-Erweiterung", z => z.BrowserErweiterungOk = false, "browser.erweiterung", "Wie sieht die Seite im privaten Fenster aus?", "Prüfe die installierten Erweiterungen."),
                U("hosts", "Fremder Eintrag in der hosts-Datei", z => z.HostsOk = false, "hosts.reparieren", "Auch ein anderer Browser zeigt die falsche Seite.", "Wohin führt der Name wirklich? Sieh dir die hosts-Datei an.") }),
        new("t30", "Beamer zeigt kein Bild", "leicht", "Herr Sommer, Vertrieb",
            "„Ich habe in zehn Minuten die Kundenpräsentation und der Beamer bleibt dunkel.“", "Der Beamer zeigt das Bild des Laptops.",
            z => z.Beamer, new[] {
                U("modus", "Anzeigemodus nur PC-Bildschirm", z => z.BeamerModusOk = false, "beamer.modus", "Der Beamer hat Strom und das Kabel steckt. Wie verteilt Windows das Bild?", "Drücke Win+P."),
                U("kabel", "Adapter am Laptop locker", z => z.BeamerKabelOk = false, "beamer.kabel", "Der Beamer meldet keine Quelle. Folge dem Bild nach hinten.", "Prüfe den Adapter am Laptop."),
                U("quelle", "Beamer auf falschem Eingang", z => z.BeamerQuelleOk = false, "beamer.quelle", "Der Beamer läuft und meldet etwas.", "Vergleiche den gewählten Eingang mit dem Anschluss.") }),
        new("t31", "Dateien verschlüsselt, Lösegeldforderung", "schwer", "Frau Albrecht, Personalabteilung",
            "„Auf meinem Desktop liegt eine Forderung, und alle Dokumente heißen jetzt .locked. Ich habe nichts mehr angefasst.“", "Der Rechner ist eingedämmt, gemeldet und sauber neu aufgesetzt.",
            z => z.Sicher && (!z.EindaemmenErforderlich || (z.Isoliert && z.Gemeldet)), new[] {
                U("mail", "Anhang einer Phishing-Mail geöffnet", z => { z.Ransomware = true; z.EindaemmenErforderlich = true; }, "defender.isolieren defender.melden defender.neu", "Was kommt zuerst: Daten retten oder die Ausbreitung stoppen?", "Trenne den Rechner vom Netz und informiere die IT-Sicherheit, bevor du etwas wiederherstellst."),
                U("usb", "Infizierter USB-Stick angesteckt", z => { z.Ransomware = true; z.UsbStick = true; z.EindaemmenErforderlich = true; }, "defender.isolieren defender.melden defender.neu", "Was kommt zuerst: Daten retten oder die Ausbreitung stoppen?", "Trenne den Rechner vom Netz und informiere die IT-Sicherheit, bevor du etwas wiederherstellst.") }),
    };
}
