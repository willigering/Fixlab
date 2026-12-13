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
                A("win.proxyaus", "Proxy ausschalten", z => { z.Proxy = ""; z.ProxyNurBrowser = false; }, "Der Proxy ist aus.", 0, true) }),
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

        // ---------------------------------------------------- Eingabe, Ton, Anzeige
        new("tastatur", "Tastatur", "Eingabe", "Stecker und Lampen prüfen",
            z => !z.TastaturKabel ? "Der USB-Stecker der Tastatur steckt nur halb im Anschluss."
                : Ja(!z.CapsLock, "Stecker fest, Tasten reagieren, die Feststelllampe ist aus.", "Die Tastatur arbeitet. Die Feststelllampe (Caps Lock) leuchtet."),
            new[] {
                A("tastatur.stecken", "Stecker fest einstecken", z => z.TastaturKabel = true, "Die Tastatur ist erkannt."),
                A("tastatur.caps", "Feststelltaste ausschalten", z => z.CapsLock = false, "Die Feststelllampe ist aus.") }),
        new("maus", "Funkmaus", "Eingabe", "Batterie und Empfänger prüfen",
            z => !z.MausBatterie ? "Die Maus bleibt dunkel. Die Batterie hat 0,2 V."
                : Ja(z.Empfaenger, "Batterie voll, der Funkempfänger steckt, der Zeiger bewegt sich.", "Die Maus hat Strom, aber der Funkempfänger liegt neben dem PC statt im USB-Anschluss."),
            new[] {
                A("maus.batterie", "Batterie wechseln", z => z.MausBatterie = true, "Eine neue Batterie ist drin.", 2),
                A("maus.empfaenger", "Funkempfänger einstecken", z => z.Empfaenger = true, "Der Empfänger steckt im USB-Anschluss.") }),
        new("lautsprecher", "Lautsprecher", "Ton", "Strom und Regler prüfen",
            z => Ja(z.LautsprecherOk, "Betriebslampe leuchtet, Lautstärkeregler auf der Hälfte.", "Keine Lampe. Das Netzteil der Lautsprecher hängt nicht in der Steckdose."),
            new[] { A("lautsprecher.strom", "Netzteil einstecken", z => z.LautsprecherOk = true, "Die Lautsprecher sind an.") }),
        new("ton", "Windows-Ton", "Windows", "Lautstärkemischer öffnen",
            z => !z.Windows ? "Windows läuft nicht."
                : z.Stumm ? "Lautsprechersymbol mit rotem Kreuz: Das Gerät ist stummgeschaltet."
                : !z.WiedergabeRichtig ? "Standard-Wiedergabegerät ist „HDMI-Monitor“. Der Monitor hat keine Lautsprecher. „Lautsprecher (Realtek)“ ist nur vorhanden."
                : !z.AudioTreiber ? "Geräte-Manager: „Audiocontroller“ mit gelbem Ausrufezeichen, kein Wiedergabegerät vorhanden."
                : "Standardgerät: Lautsprecher (Realtek), Lautstärke 60 %, nicht stumm.",
            new[] {
                A("ton.stumm", "Stummschaltung aufheben", z => z.Stumm = false, "Der Ton ist wieder an.", 0, true),
                A("ton.geraet", "Lautsprecher als Standardgerät festlegen", z => z.WiedergabeRichtig = true, "Standardgerät: Lautsprecher (Realtek).", 0, true),
                A("ton.treiber", "Audiotreiber neu installieren", z => z.AudioTreiber = true, "Der Audiotreiber ist installiert.", 0, true) }),
        new("anzeige", "Anzeigeeinstellungen", "Windows", "Anzeige und Treiber öffnen",
            z => !z.Windows ? "Windows läuft nicht."
                : !z.WiederholrateOk ? "Bildwiederholrate: 24 Hz. Der Monitor kann 60 Hz."
                : !z.AnzeigeTreiberOk ? "Grafikkarte: „Microsoft Basic Display Adapter“. Der Herstellertreiber fehlt."
                : !z.FlimmerKabelOk ? "60 Hz, Herstellertreiber aktuell. Das Flackern wird stärker, wenn man am Bildschirmkabel wackelt."
                : "60 Hz, Herstellertreiber aktuell, das Bild ist ruhig.",
            new[] {
                A("anzeige.hz", "Auf 60 Hz stellen", z => z.WiederholrateOk = true, "Bildwiederholrate: 60 Hz.", 0, true),
                A("anzeige.treiber", "Grafiktreiber installieren", z => z.AnzeigeTreiberOk = true, "Der Grafiktreiber ist installiert.", 0, true),
                A("anzeige.kabel", "Bildschirmkabel tauschen", z => z.FlimmerKabelOk = true, "Neues Bildschirmkabel angeschlossen.", 10) }),

        // ---------------------------------------------------- Funk, Windows, Konto
        new("wlan", "Windows-WLAN", "WLAN", "WLAN-Einstellungen öffnen",
            z => !z.Windows ? "Windows läuft nicht."
                : z.Flugmodus ? "Der Flugmodus ist an, alle Funkverbindungen sind aus."
                : !z.WlanAdapter ? "Der WLAN-Adapter ist deaktiviert."
                : !z.RouterWlan ? "„Firma-WLAN“ fehlt in der Liste, andere Netze in der Nähe sind zu sehen."
                : !z.WlanPasswortOk ? "„Firma-WLAN“ ist sichtbar, die Verbindung scheitert: „Der Netzwerksicherheitsschlüssel stimmt nicht.“"
                : "Verbunden mit „Firma-WLAN“, Signal sehr gut.",
            new[] {
                A("wlan.flug", "Flugmodus ausschalten", z => z.Flugmodus = false, "Der Flugmodus ist aus.", 0, true),
                A("wlan.adapter", "WLAN-Adapter aktivieren", z => z.WlanAdapter = true, "Der WLAN-Adapter ist aktiviert.", 0, true),
                A("wlan.passwort", "Netz vergessen und mit neuem Schlüssel verbinden", z => z.WlanPasswortOk = true, "Das Netz ist neu verbunden.", 0, true) }),
        new("routerwlan", "WLAN am Router", "WLAN", "Lampen und Taste ansehen",
            z => Ja(z.RouterWlan, "Die WLAN-Lampe leuchtet grün.", "Die WLAN-Lampe ist aus, das Funknetz ist ausgeschaltet."),
            new[] { A("router.wlan", "WLAN-Taste drücken", z => z.RouterWlan = true, "Das Funknetz ist wieder an.") }),
        new("winupdate", "Windows-Update", "Windows", "Update-Verlauf öffnen",
            z => !z.Windows ? "Windows läuft nicht."
                : !z.UpdateDienst ? "Der Dienst „Windows Update“ ist beendet, die Suche bleibt bei 0 %."
                : !z.UpdateCacheOk ? "Der Dienst läuft, das Update bleibt bei 30 %. Fehler 0x80070002, der Ordner SoftwareDistribution ist beschädigt."
                : z.SsdVoll ? "Das Update schlägt fehl: nicht genügend Speicherplatz, 1 % frei."
                : "Letzte Suche heute, alle Updates sind installiert.",
            new[] {
                A("update.dienst", "Dienst „Windows Update“ starten", z => z.UpdateDienst = true, "Der Dienst läuft.", 0, true),
                A("update.cache", "Update-Cache zurücksetzen", z => z.UpdateCacheOk = true, "Der Update-Cache ist neu aufgebaut.", 0, true) }),
        new("wiederherstellung", "Windows-Start und Ereignisse", "Windows", "Ereignisanzeige und Wiederherstellung öffnen",
            z => !(z.Bild && z.Bootet) ? "Windows startet nicht bis zur Anmeldung. Ohne Start gibt es nichts auszulesen."
                : !z.TreiberOk ? "Stoppcode DRIVER_IRQL_NOT_LESS_OR_EQUAL, Datei nvlddmkm.sys. Der Absturz beginnt nach der Treiberinstallation."
                : !z.SysdateienOk ? "Stoppcode CRITICAL_PROCESS_DIED. Der Systemdateiprüfer meldet beschädigte Dateien."
                : !z.UpdateOk ? "Stoppcode INACCESSIBLE_BOOT_DEVICE. Die Abstürze beginnen direkt nach dem letzten Windows-Update."
                : "Windows startet sauber, keine Fehler in der Ereignisanzeige.",
            new[] {
                A("bsod.treiber", "Im abgesicherten Modus Treiber zurücksetzen", z => z.TreiberOk = true, "Der alte Treiber ist wieder da."),
                A("bsod.sfc", "Systemdateien reparieren (sfc /scannow)", z => z.SysdateienOk = true, "Die Systemdateien sind repariert."),
                A("bsod.update", "Fehlerhaftes Update deinstallieren", z => z.UpdateOk = true, "Das Update ist entfernt.") }),
        new("anmeldung", "Benutzerkonto", "Konto", "Anmeldung versuchen",
            z => !z.Windows ? "Windows läuft nicht."
                : z.CapsLock ? "Die Anmeldung sagt „Kennwort falsch“. Neben dem Feld steht: Feststelltaste ist aktiv."
                : z.KontoGesperrt ? "Meldung: „Das Konto wurde gesperrt.“ Fünf falsche Eingaben in Folge."
                : z.KennwortAbgelaufen ? "Meldung: „Das Kennwort muss geändert werden.“ Es lief gestern ab."
                : "Anmeldung klappt, das Konto ist aktiv, das Kennwort ist noch 42 Tage gültig.",
            new[] {
                A("konto.entsperren", "Konto entsperren (Administrator)", z => z.KontoGesperrt = false, "Das Konto ist entsperrt."),
                A("konto.kennwort", "Neues Kennwort vergeben", z => z.KennwortAbgelaufen = false, "Das neue Kennwort ist gesetzt.") }),
        new("programm", "Programme", "Windows", "Task-Manager und Ereignisse öffnen",
            z => !z.Windows ? "Windows läuft nicht."
                : z.ProgrammHaengt ? "Excel steht auf „Keine Rückmeldung“, ein Kern läuft mit 25 % Last."
                : !z.AddInOk ? "Excel stürzt beim Start ab. Die Ereignisanzeige nennt das Add-In „Archiv-Tool“."
                : !z.OfficeOk ? "Word, Excel und Outlook stürzen ab. Die Installationsprüfung meldet beschädigte Dateien."
                : "Alle Programme laufen stabil.",
            new[] {
                A("programm.beenden", "Programm beenden und neu starten", z => z.ProgrammHaengt = false, "Das Programm läuft wieder.", 0, true),
                A("programm.addin", "Add-In deaktivieren", z => z.AddInOk = true, "Das Add-In ist ausgeschaltet.", 0, true),
                A("programm.reparatur", "Office reparieren", z => z.OfficeOk = true, "Die Office-Installation ist repariert.", 0, true) }),
        new("uhr", "Datum und Uhrzeit", "Windows", "Zeiteinstellungen öffnen",
            z => !z.Windows ? "Windows läuft nicht."
                : !z.CmosOk ? "Datum 01.01.2015. Nach jedem Ausschalten springt die Uhr zurück, die Knopfzelle auf dem Mainboard hat 0,4 V."
                : !z.ZeitzoneOk ? "Zeitzone: (UTC-08:00) Pazifik. Die Uhr geht neun Stunden falsch."
                : !z.ZeitDienst ? "Der Dienst „Windows-Zeit“ ist beendet, die Uhr weicht um 7 Minuten ab. Webseiten melden Zertifikatsfehler."
                : "Die Zeit stimmt und ist mit dem Zeitserver abgeglichen.",
            new[] {
                A("uhr.batterie", "Knopfzelle CR2032 tauschen", z => z.CmosOk = true, "Neue Knopfzelle eingesetzt, Datum neu gestellt.", 3),
                A("uhr.zeitzone", "Zeitzone auf Berlin stellen", z => z.ZeitzoneOk = true, "Zeitzone: Berlin.", 0, true),
                A("uhr.dienst", "Zeitdienst starten und abgleichen", z => z.ZeitDienst = true, "Die Uhr ist abgeglichen.", 0, true) }),

        // ---------------------------------------------------- Mail, Sicherheit, Server, Homeoffice, Laptop
        new("outlook", "Outlook", "Mail", "Outlook öffnen",
            z => !z.Windows ? "Windows läuft nicht."
                : z.OutlookOffline ? "Am unteren Rand steht „Offline arbeiten“, es wird nichts gesendet oder empfangen."
                : z.PostfachVoll ? "Meldung: „Ihr Postfach ist voll (50,0 von 50 GB). Senden und Empfangen sind gesperrt.“"
                : !z.MailServerOk ? "Fehler 0x800CCC0E: Der Mailserver antwortet nicht. Auch die Kollegen bekommen keine Post."
                : "Verbunden mit dem Mailserver, letzte Synchronisierung vor einer Minute.",
            new[] {
                A("outlook.online", "Offline-Modus beenden", z => z.OutlookOffline = false, "Outlook ist wieder verbunden.", 0, true),
                A("outlook.archiv", "Postfach aufräumen und archivieren", z => z.PostfachVoll = false, "12 GB sind ins Archiv verschoben.", 0, true),
                A("outlook.server", "Störung dem Mailadministrator melden", z => z.MailServerOk = true, "Der Administrator startet den Mailserver neu, kurz darauf kommt Post an.") }),
        new("defender", "Sicherheitscenter", "Sicherheit", "Virenschutz und Dateien ansehen",
            z => !z.Windows ? "Windows läuft nicht."
                : z.Ransomware ? "Dateien auf dem Desktop enden auf .locked. Eine Lösegeldforderung liegt auf dem Desktop, der Virenschutz meldet „Ransom:Win32“."
                : z.Adware ? "Schnellscan: 3 Bedrohungen (Adware). Eine Browsererweiterung „SuperSearch“ wurde installiert, die Startseite ist verändert."
                : "Keine Bedrohungen, Virendefinitionen von heute.",
            new[] {
                A("defender.scan", "Vollständigen Scan starten und bereinigen", z => z.Adware = false, "Der Scan hat die Adware entfernt und den Browser zurückgesetzt.", 0, true),
                A("defender.isolieren", "Eindämmen: Netzwerkkabel ziehen, WLAN aus, Rechner eingeschaltet lassen", z => z.Isoliert = true, "Der Rechner ist vom Netz getrennt. Die Verschlüsselung kann sich nicht mehr auf Freigaben ausbreiten."),
                A("defender.melden", "Melden: IT-Sicherheit und Datenschutz informieren, Lösegeldforderung sichern", z => z.Gemeldet = true, "Die IT-Sicherheit ist informiert, die Lösegeldforderung ist als Beweis gesichert."),
                A("defender.neu", "Neu aufsetzen und Daten aus dem Backup zurückspielen", z => { if (z.Isoliert && z.Gemeldet) { z.Ransomware = false; z.Adware = false; } },
                    "Der Rechner wird neu aufgesetzt, die Daten kommen aus dem geprüften Backup.") }),
        new("dateiserver", "Dateiserver FS01", "Server", "Server ansehen",
            z => Ja(z.ServerOk, "FS01 antwortet, die Freigabe \\\\FS01\\Daten ist online.", "FS01 antwortet nicht auf Ping, die Statuslampe am Server ist rot."),
            new[] { A("server.neustart", "Server neu starten (Administrator)", z => z.ServerOk = true, "FS01 ist neu gestartet, die Freigaben sind wieder online.") }),
        new("laufwerk", "Netzlaufwerk S:", "Server", "Laufwerk öffnen",
            z => !z.Windows ? "Windows läuft nicht."
                : !z.LaufwerkVerbunden ? "Laufwerk S: hat ein rotes Kreuz. Die Verbindung brach nach dem Ruhezustand ab."
                : !z.BerechtigungOk ? "\\\\FS01\\Daten: „Zugriff verweigert“. Der Benutzer ist nicht mehr in der Gruppe „Vertrieb“."
                : "Laufwerk S: ist verbunden mit \\\\FS01\\Daten.",
            new[] {
                A("laufwerk.verbinden", "Netzlaufwerk neu verbinden", z => z.LaufwerkVerbunden = true, "Laufwerk S: ist wieder verbunden.", 0, true),
                A("laufwerk.rechte", "Gruppenmitgliedschaft wiederherstellen lassen", z => z.BerechtigungOk = true, "Der Benutzer ist wieder in der Gruppe „Vertrieb“.") }),
        new("vpn", "VPN-Client", "Homeoffice", "VPN-Verbindung aufbauen",
            z => !z.Windows ? "Windows läuft nicht."
                : !z.VpnKennwortOk ? "„Anmeldung fehlgeschlagen: Kennwort abgelaufen.“"
                : !z.VpnZertOk ? "„Das Zertifikat ist am 30.11. abgelaufen.“"
                : !z.VpnFirewallOk ? "Zeitüberschreitung beim Verbindungsaufbau. Die Firewall blockiert den Port des VPN-Clients."
                : "Verbunden mit vpn.firma.de.",
            new[] {
                A("vpn.kennwort", "VPN-Kennwort erneuern", z => z.VpnKennwortOk = true, "Das neue Kennwort ist gesetzt.", 0, true),
                A("vpn.zertifikat", "Neues Zertifikat anfordern", z => z.VpnZertOk = true, "Das neue Zertifikat ist installiert.", 0, true),
                A("vpn.firewall", "Firewall-Regel für den VPN-Client freigeben", z => z.VpnFirewallOk = true, "Die Regel ist angelegt.", 0, true) }),
        new("ladegeraet", "Laptop-Netzteil", "Laptop", "Mit Messgerät prüfen",
            z => Ja(z.LadegeraetOk, "Lampe leuchtet, 19,5 V liegen an.", "Keine Lampe, 0,0 V (soll 19,5 V). Das Kabel ist am Stecker durchgescheuert."),
            new[] { A("lade.neu", "Netzteil tauschen", z => z.LadegeraetOk = true, "Neues Netzteil angeschlossen.", 35) }),
        new("ladebuchse", "Ladebuchse", "Laptop", "Stecker bewegen",
            z => Ja(z.LadebuchseOk, "Der Stecker sitzt fest und lädt in jeder Haltung.", "Der Stecker wackelt, Kontakt besteht nur in einer bestimmten Haltung."),
            new[] { A("lade.buchse", "Buchse nachlöten lassen", z => z.LadebuchseOk = true, "Die Buchse ist neu verlötet.", 20) }),
        new("akku", "Laptop-Akku", "Laptop", "Akkuzustand lesen",
            z => Ja(z.AkkuOk, "Akku 94 % Gesundheit, lädt normal.", "Der Akku ist aufgebläht, Verschleiß 71 %. Ladestand 0 % trotz angeschlossenem Netzteil."),
            new[] { A("akku.neu", "Akku tauschen", z => z.AkkuOk = true, "Neuer Akku eingebaut.", 60) }),

        // ---------------------------------------------------- Konferenz, Remote, Sicherung, USB, Bluetooth, Browser, Beamer
        new("datenschutz", "Datenschutz-Einstellungen", "Windows", "Kamera- und Mikrofonzugriff ansehen",
            z => !z.Windows ? "Windows läuft nicht."
                : Ja(z.KamZugriff, "Kamerazugriff für Apps: An. Mikrofonzugriff für Apps: An.", "Kamerazugriff für Apps: Aus. Teams meldet „Keine Kamera gefunden“."),
            new[] { A("kamera.zugriff", "Kamerazugriff für Apps einschalten", z => z.KamZugriff = true, "Apps dürfen die Kamera wieder nutzen.", 0, true) }),
        new("webcam", "Webcam", "Gerät", "Kamera ansehen",
            z => Ja(z.KamAbdeckungOffen, "Die Kamera ist frei, das Objektiv ist offen.", "Der kleine Blendenschieber über dem Objektiv ist zugeschoben."),
            new[] { A("kamera.abdeckung", "Blende öffnen", z => z.KamAbdeckungOffen = true, "Die Blende ist offen.") }),
        new("mikrofon", "Mikrofon und Headset", "Windows", "Soundeinstellungen, Eingabe öffnen",
            z => !z.Windows ? "Windows läuft nicht."
                : Ja(z.MikroGeraetOk, "Standard-Eingabegerät: Headset-Mikrofon, der Pegel schlägt aus.", "Standard-Eingabegerät: „Stereomix“. Der Pegel des Headset-Mikrofons bleibt flach, es ist nicht als Standard gewählt."),
            new[] { A("mikro.geraet", "Headset-Mikrofon als Standard wählen", z => z.MikroGeraetOk = true, "Das Headset-Mikrofon ist Standard.", 0, true) }),
        new("rdp", "Remotedesktop-Einstellungen", "Windows", "Systemeigenschaften des Zielrechners öffnen",
            z => !z.Windows ? "Windows läuft nicht."
                : !z.RdpAn ? "„Remoteverbindungen mit diesem Computer zulassen“ ist ausgeschaltet. Der Port 3389 ist geschlossen."
                : !z.RdpFirewall ? "Remotedesktop ist erlaubt, aber die Firewall blockiert den Port 3389 für eingehende Verbindungen."
                : !z.RdpBerechtigt ? "Remotedesktop läuft, die Anmeldung scheitert: „Der Benutzer ist nicht Mitglied der Gruppe Remotedesktopbenutzer.“"
                : "Remotedesktop ist erlaubt, Firewall-Regel aktiv, der Benutzer ist in der Gruppe Remotedesktopbenutzer.",
            new[] {
                A("rdp.ein", "Remoteverbindungen zulassen", z => z.RdpAn = true, "Remoteverbindungen sind erlaubt.", 0, true),
                A("rdp.firewall", "Firewall-Regel für Remotedesktop aktivieren", z => z.RdpFirewall = true, "Die Regel ist aktiv.", 0, true),
                A("rdp.gruppe", "Benutzer zur Gruppe Remotedesktopbenutzer hinzufügen", z => z.RdpBerechtigt = true, "Der Benutzer ist in der Gruppe.", 0, true) }),
        new("nas", "NAS im Büro", "Server", "Gerät ansehen",
            z => Ja(z.NasAn, "Die Betriebslampe leuchtet grün, die Festplatten arbeiten.", "Keine Lampe, das Netzteil des NAS ist ausgesteckt."),
            new[] { A("nas.ein", "Netzteil einstecken und einschalten", z => z.NasAn = true, "Das NAS startet.") }),
        new("backup", "Datensicherung", "Windows", "Sicherungsprotokoll lesen",
            z => !z.Windows ? "Windows läuft nicht."
                : !z.NasAn ? "Sicherung fehlgeschlagen: Das Ziel \\\\NAS\\Backup ist nicht erreichbar."
                : z.BackupZielVoll ? "Sicherung fehlgeschlagen: Auf dem Ziel sind nur noch 0,2 GB frei, die Sicherung braucht 30 GB."
                : !z.BackupKennwortOk ? "Sicherung fehlgeschlagen: „Anmeldung am Ziel abgelehnt.“ Das Kennwort des Sicherungskontos wurde geändert."
                : z.RestoreGetestet ? "Letzte Sicherung: heute 02:00 Uhr, erfolgreich. Testwiederherstellung: Datei „Vertrag.docx“ wurde zurückgeholt und lässt sich öffnen."
                : "Letzte Sicherung: heute 02:00 Uhr, erfolgreich. Eine Testwiederherstellung wurde noch nicht gemacht.",
            new[] {
                A("backup.aufraeumen", "Alte Sicherungen löschen", z => z.BackupZielVoll = false, "Alte Sicherungen sind gelöscht, 400 GB sind frei.", 0, true),
                A("backup.kennwort", "Kennwort des Sicherungskontos eintragen", z => z.BackupKennwortOk = true, "Das Kennwort ist neu eingetragen.", 0, true),
                A("backup.restoretest", "Testwiederherstellung: eine Datei aus der Sicherung zurückholen und öffnen", z => { if (z.Backup) z.RestoreGetestet = true; },
                    "Testwiederherstellung versucht: Gelingt sie, steht die Sicherung wirklich.", 0, true) }),
        new("usbport", "USB-Anschluss", "Gehäuse", "Gerät an einem anderen Anschluss testen",
            z => Ja(z.UsbPortOk, "Das Gerät wird an allen Anschlüssen erkannt.", "Am vorderen Anschluss passiert nichts, an einem anderen Anschluss wird das Gerät erkannt."),
            new[] { A("usb.port", "Anderen Anschluss benutzen", z => z.UsbPortOk = true, "Das Gerät steckt am funktionierenden Anschluss.") }),
        new("usbhub", "USB-Hub", "Gerät", "Hub ansehen",
            z => Ja(z.HubStrom, "Die Lampe am Hub leuchtet, das Netzteil steckt.", "Die Lampe am Hub ist aus, das Netzteil des Hubs steckt nicht."),
            new[] { A("usb.hub", "Netzteil des Hubs einstecken", z => z.HubStrom = true, "Der Hub hat Strom.") }),
        new("usbenergie", "Energieoptionen", "Windows", "Energieoptionen öffnen",
            z => !z.Windows ? "Windows läuft nicht."
                : Ja(!z.UsbSparen, "USB-Energiesparen: deaktiviert, Geräte bleiben an.", "„USB selective suspend“ ist aktiv. Windows schaltet unbenutzte USB-Geräte ab, sie kommen nicht zurück."),
            new[] { A("usb.energie", "USB-Energiesparen ausschalten", z => z.UsbSparen = false, "USB-Energiesparen ist aus.", 0, true) }),
        new("bluetooth", "Windows-Bluetooth", "Windows", "Bluetooth-Einstellungen öffnen",
            z => !z.Windows ? "Windows läuft nicht."
                : !z.BtAn ? "Bluetooth ist ausgeschaltet."
                : !z.HeadsetFrei ? "Das Headset wird gefunden, die Kopplung scheitert: Es ist noch mit dem Diensthandy verbunden."
                : "Bluetooth ist an, das Headset ist gekoppelt.",
            new[] {
                A("bt.ein", "Bluetooth einschalten", z => z.BtAn = true, "Bluetooth ist an.", 0, true),
                A("bt.koppeln", "Am Handy trennen und neu koppeln", z => z.HeadsetFrei = true, "Das Headset ist am PC gekoppelt.", 0, true) }),
        new("headset", "Bluetooth-Headset", "Gerät", "Headset ansehen",
            z => Ja(z.HeadsetAkku, "Die Lampe leuchtet blau, der Akku ist voll.", "Keine Lampe. Der Akku ist leer."),
            new[] { A("headset.laden", "Headset laden", z => z.HeadsetAkku = true, "Das Headset ist geladen.") }),
        new("browser", "Browser", "Windows", "Browser-Einstellungen öffnen",
            z => !z.Windows ? "Windows läuft nicht."
                : !z.BrowserCacheOk ? "Webseiten zeigen alte Inhalte und Anmeldungen hängen. Der Cache ist 6 GB groß, Seiten laden bei Strg+F5 richtig."
                : !z.BrowserErweiterungOk ? "Die Erweiterung „Preisvergleich Plus“ verändert Seiten. Im privaten Fenster ohne Erweiterungen sieht alles richtig aus."
                : "Cache klein, nur die erlaubten Erweiterungen sind aktiv.",
            new[] {
                A("browser.cache", "Cache und Cookies löschen", z => z.BrowserCacheOk = true, "Der Cache ist geleert.", 0, true),
                A("browser.erweiterung", "Erweiterung entfernen", z => z.BrowserErweiterungOk = true, "Die Erweiterung ist entfernt.", 0, true) }),
        new("hosts", "hosts-Datei", "Windows", "C:\\Windows\\System32\\drivers\\etc\\hosts lesen",
            z => !z.Windows ? "Windows läuft nicht."
                : Ja(z.HostsOk, "Die Datei enthält nur Kommentare.", "Die Datei leitet intranet.firma.de auf die Adresse 10.9.9.9 um. Ein Programm hat den Eintrag angelegt."),
            new[] { A("hosts.reparieren", "Fremden Eintrag entfernen", z => z.HostsOk = true, "Der Eintrag ist entfernt.", 0, true) }),
        new("anzeigemodus", "Anzeigemodus (Win+P)", "Windows", "Projektionsmenü öffnen",
            z => !z.Windows ? "Windows läuft nicht."
                : Ja(z.BeamerModusOk, "Modus: Duplizieren. Der Beamer zeigt das Bild des PCs.", "Modus: Nur PC-Bildschirm. Der zweite Anzeigeanschluss ist ausgeschaltet."),
            new[] { A("beamer.modus", "Modus „Duplizieren“ wählen", z => z.BeamerModusOk = true, "Das Bild geht auch an den Beamer.", 0, true) }),
        new("beamerkabel", "Beamer-Kabel und Adapter", "Gerät", "Stecker prüfen",
            z => Ja(z.BeamerKabelOk, "Der HDMI-Adapter sitzt fest am Laptop und am Kabel.", "Der Adapter am Laptop hängt halb heraus."),
            new[] { A("beamer.kabel", "Adapter fest einstecken", z => z.BeamerKabelOk = true, "Der Adapter sitzt fest.") }),
        new("beamerquelle", "Beamer-Eingang", "Gerät", "Beamer-Menü ansehen",
            z => Ja(z.BeamerQuelleOk, "Der Beamer steht auf Quelle HDMI 1, dort steckt das Kabel.", "Der Beamer steht auf Quelle VGA. Dort steckt nichts, es erscheint „Kein Signal“."),
            new[] { A("beamer.quelle", "Quelle HDMI 1 wählen", z => z.BeamerQuelleOk = true, "Der Beamer zeigt das Bild.") }),
    };

    public static Teil Finden(string id) => Alle.First(t => t.Id == id);
    public static Aktion Aktion(string id) => Alle.SelectMany(t => t.Aktionen).First(a => a.Id == id);
}
