namespace FixLab.Engine;

/// <summary>Eine Handlung an einem Teil. Kosten &gt; 0 heißt: es wird etwas neu gekauft.</summary>
public sealed record Aktion(string Id, string Text, int Kosten, bool BrauchtWindows, Action<Zustand> Wirkung, string Meldung);

/// <summary>Ein Teil des Arbeitsplatzes. <see cref="Befund"/> ist das Ergebnis, wenn man es prüft.</summary>
public sealed record Teil(string Id, string Name, string Bereich, string Pruefen, Func<Zustand, string> Befund, IReadOnlyList<Aktion> Aktionen);

public static class Teile
{
    static Aktion A(string id, string text, Action<Zustand> w, string meldung, int kosten = 0, bool windows = false)
        => new(id, text, kosten, windows, w, meldung);

    static string Ja(bool b, string ja, string nein) => b ? ja : nein;

    public static IReadOnlyList<Teil> Alle { get; } = new Teil[]
    {
        new("steckdose", "Steckdosenleiste", "Strom", "Ansehen",
            z => Ja(z.LeisteAn, "Der Kippschalter steht auf AN, die rote Lampe leuchtet.", "Die rote Lampe ist dunkel. Der Kippschalter steht auf AUS."),
            new[] { A("leiste.schalter", "Schalter einschalten", z => z.LeisteAn = true, "Die Leiste ist eingeschaltet.") }),
        new("stromkabel", "Netzkabel PC", "Strom", "Sitz prüfen",
            z => Ja(z.Stromkabel, "Das Kabel sitzt fest in Netzteil und Steckdose.", "Der Stecker am Netzteil hängt halb heraus."),
            new[] { A("stromkabel.stecken", "Fest einstecken", z => z.Stromkabel = true, "Das Netzkabel sitzt fest.") }),
        new("netzteil", "Netzteil", "Strom", "Mit Netzteiltester messen",
            z => !z.LeisteAn || !z.Stromkabel ? "Der Tester zeigt nichts an. Am Netzteil kommt gar kein Strom an."
                : !z.NetzteilSchalter ? "Der Schalter am Netzteil steht auf 0."
                : Ja(z.NetzteilOk, "12 V: 12,1 · 5 V: 5,02 · 3,3 V: 3,31 – alles im Rahmen.", "12 V: 0,0 · 5 V: 0,0 – das Netzteil liefert nichts, obwohl Strom anliegt."),
            new[] {
                A("netzteil.schalter", "Schalter auf I stellen", z => z.NetzteilSchalter = true, "Der Netzteilschalter steht auf I."),
                A("netzteil.neu", "Netzteil tauschen", z => { z.NetzteilOk = true; z.NetzteilSchalter = true; }, "Neues Netzteil eingebaut.", 60) }),
        new("taster", "Ein-Taster", "Gehäuse", "Brückentest am Mainboard",
            z => !z.Strom ? "Ohne Strom lässt sich nichts testen."
                : Ja(z.TasterOk, "Kurzschließen und Taster verhalten sich gleich. Der Taster ist in Ordnung.", "Kurzgeschlossen startet der PC, mit dem Taster nicht. Der Taster ist defekt."),
            new[] { A("taster.neu", "Taster ersetzen", z => z.TasterOk = true, "Neuer Taster eingebaut.", 8) }),

        new("monitor", "Monitor", "Bild", "Lampe und Menü ansehen",
            z => !z.MonitorAn ? "Die Betriebslampe ist aus."
                : Ja(z.MonitorEingang, "Lampe an. Als Eingang ist DisplayPort gewählt, dort steckt auch das Kabel.", "Lampe an. Als Eingang ist HDMI 2 gewählt, das Kabel steckt aber im DisplayPort."),
            new[] {
                A("monitor.ein", "Einschalten", z => z.MonitorAn = true, "Der Monitor ist an."),
                A("monitor.eingang", "Eingang auf DisplayPort stellen", z => z.MonitorEingang = true, "Eingang: DisplayPort."),
                A("monitor.neu", "Monitor tauschen", z => { z.MonitorAn = true; z.MonitorEingang = true; }, "Neuer Monitor angeschlossen.", 150) }),
        new("videokabel", "Bildschirmkabel", "Bild", "Stecker prüfen",
            z => Ja(z.VideoKabel, "Beide Stecker sind eingerastet.", "Der DisplayPort-Stecker an der Grafikkarte ist lose."),
            new[] {
                A("videokabel.stecken", "Neu einstecken", z => z.VideoKabel = true, "Das Kabel ist eingerastet."),
                A("videokabel.neu", "Kabel tauschen", z => z.VideoKabel = true, "Neues Kabel angeschlossen.", 10) }),
        new("grafik", "Grafikkarte", "Bild", "Sitz und Lüfter prüfen",
            z => !z.GrafikSitzt ? "Die Karte steht schräg, der Haltebügel am Steckplatz ist offen."
                : Ja(z.GrafikOk, "Die Karte sitzt fest. In einem Test-PC liefert sie ein Bild.", "Die Karte sitzt fest, liefert aber auch im Test-PC kein Bild."),
            new[] {
                A("grafik.neu_einsetzen", "Neu einsetzen", z => z.GrafikSitzt = true, "Die Karte ist eingerastet."),
                A("grafik.neu", "Karte tauschen", z => { z.GrafikOk = true; z.GrafikSitzt = true; }, "Neue Grafikkarte eingebaut.", 180) }),

        new("ram", "Arbeitsspeicher", "Mainboard", "Riegel prüfen",
            z => !z.RamSitzt ? "Eine Klammer am Steckplatz steht offen, der Riegel sitzt schief."
                : !z.RamOk ? "Der Riegel sitzt fest. Im Test-PC meldet MemTest86 hunderte Fehler."
                : z.RamGb < 8 ? $"Ein Riegel mit {z.RamGb} GB, fehlerfrei. Für Windows 11 ist das sehr wenig." : $"{z.RamGb} GB, fest eingerastet, MemTest86 ohne Fehler.",
            new[] {
                A("ram.neu_einsetzen", "Riegel neu einsetzen", z => z.RamSitzt = true, "Beide Klammern rasten ein."),
                A("ram.neu", "Auf 16 GB neu bestücken", z => { z.RamOk = true; z.RamSitzt = true; z.RamGb = 16; }, "16 GB neuer Arbeitsspeicher eingebaut.", 45) }),
        new("bios", "BIOS / UEFI", "Mainboard", "Setup öffnen",
            z => !z.Post ? "Das Setup lässt sich nicht öffnen, der Selbsttest kommt nicht durch."
                : "Boot-Reihenfolge: " + Ja(z.BootUsbZuerst, "1. USB, 2. SSD.", "1. SSD, 2. USB.") + " Datenträger: " + Ja(z.SataKabel && z.SsdOk, "SSD erkannt.", "keine SSD gefunden."),
            new[] { A("bios.ssd_zuerst", "SSD an die erste Stelle setzen", z => z.BootUsbZuerst = false, "Boot-Reihenfolge gespeichert: SSD zuerst.") }),
        new("usb", "USB-Anschlüsse", "Gehäuse", "Ansehen",
            z => Ja(z.UsbStick, "An der Rückseite steckt ein USB-Stick.", "Nur Tastatur und Maus."),
            new[] { A("usb.abziehen", "USB-Stick abziehen", z => z.UsbStick = false, "Der Stick ist abgezogen.") }),
        new("ssd", "SSD", "Laufwerk", "Kabel und Zustand prüfen",
            z => !z.SataKabel ? "Das SATA-Datenkabel liegt lose neben dem Laufwerk."
                : !z.SsdOk ? "Kabel fest. Auch an anderem Anschluss und Kabel wird die SSD nicht erkannt."
                : z.SsdKrank ? "SMART: Zustand Vorsicht, 4096 neu zugewiesene Sektoren."
                : z.SsdVoll ? "SMART gut. Belegt: 99 % – fast kein freier Platz." : "SMART gut. Belegt: 46 %.",
            new[] {
                A("sata.stecken", "SATA-Kabel einstecken", z => z.SataKabel = true, "Das Datenkabel ist eingerastet."),
                A("ssd.aufraeumen", "Datenträger bereinigen", z => z.SsdVoll = false, "41 GB wurden freigegeben.", 0, true),
                A("ssd.neu", "SSD tauschen (Sicherung zurückspielen)", z => { z.SsdOk = true; z.SsdKrank = false; z.SsdVoll = false; z.SataKabel = true; }, "Neue SSD eingebaut, die Sicherung ist zurückgespielt.", 70) }),
        new("kuehler", "CPU-Kühler", "Mainboard", "Kühler ansehen und Temperatur lesen",
            z => !z.Entstaubt ? "Zwischen den Lamellen sitzt ein dicker Staubfilz. CPU: 96 °C."
                : !z.LuefterOk ? "Der CPU-Lüfter dreht sich nicht, auch nach dem Anschubsen. CPU: 99 °C."
                : !z.PasteOk ? "Der Kühler ist sauber und dreht. Die Wärmeleitpaste ist steinhart und rissig. CPU: 94 °C."
                : "Sauber, Lüfter dreht, CPU: 44 °C.",
            new[] {
                A("kuehler.reinigen", "Mit Druckluft reinigen", z => z.Entstaubt = true, "Der Staub ist raus."),
                A("kuehler.paste", "Wärmeleitpaste erneuern", z => z.PasteOk = true, "Alte Paste entfernt, neue aufgetragen.", 8),
                A("kuehler.neu", "Lüfter tauschen", z => { z.LuefterOk = true; z.Entstaubt = true; }, "Neuer Lüfter eingebaut.", 25) }),

        new("nic", "Netzwerkkarte", "Netz", "LEDs am Anschluss ansehen",
            z => !z.Startet ? "Der PC ist aus, die LEDs sind dunkel."
                : !z.NicOk ? "Beide LEDs bleiben dunkel, auch mit bekannt gutem Kabel und Port."
                : Ja(z.LanKabel && z.SwitchPortOk, "Link-LED leuchtet, die Aktivitäts-LED blinkt.", "Beide LEDs sind dunkel."),
            new[] { A("nic.neu", "Netzwerkkarte tauschen", z => { z.NicOk = true; z.NicAktiv = true; z.NicTreiber = true; }, "Neue Netzwerkkarte eingebaut.", 20) }),
        new("lankabel", "LAN-Kabel", "Netz", "Mit Kabeltester prüfen",
            z => Ja(z.LanKabel, "Alle acht Adern haben Durchgang.", "Ader 3 und 6 ohne Durchgang. Die Rastnase ist abgebrochen."),
            new[] { A("lankabel.neu", "Kabel tauschen", z => z.LanKabel = true, "Neues Patchkabel gesteckt.", 5) }),
        new("switch", "Switch-Port", "Netz", "Port-LED ansehen",
            z => !z.SwitchPortOk ? "Port 3 bleibt dunkel, auch mit anderem Gerät. Port 4 ist frei."
                : Ja(z.Startet && z.NicOk && z.LanKabel, "Die LED an Port 3 leuchtet grün.", "Die LED an Port 3 ist dunkel. An diesem Port leuchtet sie mit anderen Geräten."),
            new[] { A("switch.umstecken", "In einen anderen Port stecken", z => z.SwitchPortOk = true, "Das Kabel steckt jetzt in Port 4.") }),
        new("router", "Router", "Netz", "Lampen ansehen",
            z => !z.RouterAn ? "Alle Lampen sind aus."
                : !z.WanKabel ? "Power und LAN leuchten, die Internet-Lampe ist aus. Am WAN-Anschluss hängt das Kabel lose."
                : Ja(z.AnbieterOk, "Power, LAN und Internet leuchten grün.", "Das WAN-Kabel sitzt fest, die Internet-Lampe blinkt rot."),
            new[] {
                A("router.neustart", "Neu starten", z => z.RouterAn = true, "Der Router ist neu gestartet."),
                A("router.wan", "WAN-Kabel fest einstecken", z => z.WanKabel = true, "Das WAN-Kabel ist eingerastet."),
                A("router.anbieter", "Störung beim Anbieter melden", z => z.AnbieterOk = true, "Der Anbieter bestätigt eine Störung. Kurz darauf ist die Leitung wieder da.") }),

        new("windows", "Windows-Netzwerk", "Windows", "Einstellungen öffnen",
            z => !z.Windows ? "Windows läuft nicht."
                : $"Adapter: {Ja(z.NicAktiv, "aktiviert", "deaktiviert")} · Treiber: {Ja(z.NicTreiber, "in Ordnung", "gelbes Ausrufezeichen, Code 28")}\n"
                  + $"IP: {Ja(z.IpAutomatisch, "automatisch", $"fest {z.FesteIp}, Gateway {z.FestesGateway}")} · DNS: {Ja(!z.DnsManuell && z.IpAutomatisch, "automatisch", $"fest {z.FesterDns}")}\n"
                  + $"Proxy: {(z.Proxy == "" ? "aus" : z.Proxy)}",
            new[] {
                A("win.adapter", "Netzwerkadapter aktivieren", z => z.NicAktiv = true, "Der Adapter ist aktiviert.", 0, true),
                A("win.treiber", "Treiber neu installieren", z => z.NicTreiber = true, "Der Treiber ist installiert.", 0, true),
                A("win.ipauto", "IP-Adresse automatisch beziehen", z => { z.IpAutomatisch = true; z.DnsManuell = false; }, "IP und DNS kommen jetzt per DHCP.", 0, true),
                A("win.dnsauto", "DNS automatisch beziehen", z => { z.DnsManuell = false; if (!z.IpAutomatisch) z.FesterDns = Zustand.RouterIp; }, "DNS-Server wird automatisch bezogen.", 0, true),
                A("win.proxyaus", "Proxy ausschalten", z => z.Proxy = "", "Der Proxy ist aus.", 0, true) }),
        new("drucker", "Drucker", "Drucker", "Display ansehen",
            z => !z.DruckerAn ? "Das Display ist dunkel."
                : z.Papierstau ? "Display: Papierstau in Fach 1." : $"Display: Bereit. IP-Adresse {Zustand.DruckerIp}.",
            new[] {
                A("drucker.ein", "Einschalten", z => z.DruckerAn = true, "Der Drucker ist an."),
                A("drucker.stau", "Papierstau entfernen", z => z.Papierstau = false, "Das zerknüllte Blatt ist raus.") }),
        new("druckdienst", "Windows-Drucken", "Windows", "Warteschlange öffnen",
            z => !z.Windows ? "Windows läuft nicht."
                : !z.SpoolerLaeuft ? "Die Warteschlange lässt sich nicht öffnen. Dienst „Druckwarteschlange“: beendet."
                : (z.WarteschlangeHaengt ? "Bericht.docx steht seit Stunden auf „Wird gelöscht“, dahinter warten 6 Aufträge." : "Keine Aufträge.") + $"\nAnschluss des Druckers: {z.DruckerPort}",
            new[] {
                A("druck.dienst", "Druckwarteschlangendienst starten", z => z.SpoolerLaeuft = true, "Der Dienst läuft.", 0, true),
                A("druck.leeren", "Warteschlange leeren", z => { z.WarteschlangeHaengt = false; z.SpoolerLaeuft = true; }, "Alle Aufträge wurden entfernt.", 0, true),
                A("druck.port", "Anschluss auf die Drucker-IP setzen", z => z.DruckerPort = Zustand.DruckerIp, "Anschluss: " + Zustand.DruckerIp, 0, true) }),
    };

    public static Teil Finden(string id) => Alle.First(t => t.Id == id);
    public static Aktion Aktion(string id) => Alle.SelectMany(t => t.Aktionen).First(a => a.Id == id);
}
