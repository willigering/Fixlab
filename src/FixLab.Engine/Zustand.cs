namespace FixLab.Engine;

/// <summary>Der simulierte Arbeitsplatz. Alle Anfangswerte beschreiben einen fehlerfreien Aufbau.</summary>
public sealed class Zustand
{
    public const string RouterIp = "192.168.178.1";
    public const string PcIp = "192.168.178.23";
    public const string DruckerIp = "192.168.178.50";

    // Strom
    public bool LeisteAn = true, Stromkabel = true, NetzteilSchalter = true, NetzteilOk = true, TasterOk = true;
    // Bild
    public bool MonitorAn = true, MonitorEingang = true, VideoKabel = true, GrafikSitzt = true, GrafikOk = true;
    // Speicher und Start
    public bool RamSitzt = true, RamOk = true;
    public int RamGb = 16;
    public bool SataKabel = true, SsdOk = true, SsdKrank = false, SsdVoll = false, UsbStick = false, BootUsbZuerst = false;
    // Kühlung
    public bool Entstaubt = true, LuefterOk = true, PasteOk = true;
    // Netz
    public bool NicOk = true, NicAktiv = true, NicTreiber = true, LanKabel = true, SwitchPortOk = true;
    public bool RouterAn = true, WanKabel = true, AnbieterOk = true;
    public bool IpAutomatisch = true;
    public string FesteIp = PcIp, FestesGateway = RouterIp, FesterDns = RouterIp;
    public bool DnsManuell = false;
    public string Proxy = "";
    /// <summary>Der Proxy steht nur in den Windows-Einstellungen (Browser), WinHTTP ist weiter auf Direktzugriff.</summary>
    public bool ProxyNurBrowser = false;
    // Drucker
    public bool DruckerAn = true, Papierstau = false, WarteschlangeHaengt = false, SpoolerLaeuft = true;
    public string DruckerPort = DruckerIp;
    // Eingabe, Ton, Anzeige
    public bool TastaturKabel = true, MausBatterie = true, Empfaenger = true, CapsLock = false;
    public bool Stumm = false, WiedergabeRichtig = true, LautsprecherOk = true, AudioTreiber = true;
    public bool WiederholrateOk = true, AnzeigeTreiberOk = true, FlimmerKabelOk = true;
    // Windows, Konto, Programme, Sicherheit
    public bool TreiberOk = true, SysdateienOk = true, UpdateOk = true;
    public bool UpdateDienst = true, UpdateCacheOk = true;
    public bool KontoGesperrt = false, KennwortAbgelaufen = false;
    public bool ProgrammHaengt = false, AddInOk = true, OfficeOk = true;
    public bool Adware = false, Ransomware = false;
    /// <summary>Eindämmen und Melden vor dem Wiederherstellen (Ransomware).</summary>
    public bool Isoliert = false, Gemeldet = false, EindaemmenErforderlich = false;
    public bool CmosOk = true, ZeitzoneOk = true, ZeitDienst = true;
    // Funk, Mail, Server, Homeoffice, Laptop
    public bool Flugmodus = false, WlanAdapter = true, RouterWlan = true, WlanPasswortOk = true;
    public bool OutlookOffline = false, PostfachVoll = false, MailServerOk = true;
    public bool ServerOk = true, BerechtigungOk = true, LaufwerkVerbunden = true;
    public bool VpnZertOk = true, VpnFirewallOk = true, VpnKennwortOk = true;
    public bool LadegeraetOk = true, LadebuchseOk = true, AkkuOk = true;
    // Konferenz, Remote, Sicherung, USB, Bluetooth, Browser, Beamer
    public bool KamZugriff = true, KamAbdeckungOffen = true, MikroGeraetOk = true;
    public bool RdpAn = true, RdpFirewall = true, RdpBerechtigt = true;
    public bool NasAn = true, BackupZielVoll = false, BackupKennwortOk = true;
    /// <summary>Eine Datei wurde testweise aus der Sicherung wiederhergestellt.</summary>
    public bool RestoreGetestet = false, RestoreErforderlich = false;
    public bool UsbPortOk = true, HubStrom = true, UsbSparen = false;
    public bool BtAn = true, HeadsetAkku = true, HeadsetFrei = true;
    public bool BrowserCacheOk = true, BrowserErweiterungOk = true, HostsOk = true;
    public bool BeamerModusOk = true, BeamerKabelOk = true, BeamerQuelleOk = true;

    public bool Strom => LeisteAn && Stromkabel && NetzteilSchalter && NetzteilOk;
    public bool Startet => Strom && TasterOk;
    public bool Post => Startet && RamSitzt && RamOk;
    public bool Bild => Post && GrafikSitzt && GrafikOk && VideoKabel && MonitorAn && MonitorEingang;
    public bool Bootet => Post && SataKabel && SsdOk && !(BootUsbZuerst && UsbStick);
    /// <summary>Windows startet, stürzt aber mit einem Blue Screen ab.</summary>
    public bool Absturz => Bild && Bootet && (!TreiberOk || !SysdateienOk || !UpdateOk);
    public bool Windows => Bild && Bootet && !Absturz;
    public bool Ueberhitzt => !Entstaubt || !LuefterOk || !PasteOk;
    public bool Langsam => SsdVoll || SsdKrank || RamGb < 8;
    public bool Link => Windows && NicOk && NicAktiv && NicTreiber && LanKabel && SwitchPortOk;

    public bool Apipa => Link && IpAutomatisch && !RouterAn;
    public string Ip => !Link ? "" : !IpAutomatisch ? FesteIp : RouterAn ? PcIp : "169.254.83.17";
    public string Gateway => !Link || Apipa ? "" : IpAutomatisch ? RouterIp : FestesGateway;
    public string Dns => !Link || Apipa ? "" : DnsManuell || !IpAutomatisch ? FesterDns : RouterIp;

    public bool ImLan => Link && Ip.StartsWith("192.168.178.");
    public bool RouterErreichbar => ImLan && RouterAn;
    public bool InternetErreichbar => RouterErreichbar && Gateway == RouterIp && WanKabel && AnbieterOk;
    public bool DnsAntwortet => Dns is "8.8.8.8" or "1.1.1.1" ? InternetErreichbar
        : Dns == RouterIp && RouterErreichbar && WanKabel && AnbieterOk;
    public bool Internet => InternetErreichbar && DnsAntwortet && Proxy == "";
    public bool DruckerErreichbar => ImLan && DruckerAn;
    public bool Drucken => Windows && DruckerAn && !Papierstau && SpoolerLaeuft && !WarteschlangeHaengt
        && ImLan && DruckerPort == DruckerIp;

    public bool Eingabe => Windows && TastaturKabel && MausBatterie && Empfaenger;
    public bool Ton => Windows && !Stumm && WiedergabeRichtig && LautsprecherOk && AudioTreiber;
    public bool Wlan => Windows && !Flugmodus && WlanAdapter && RouterWlan && WlanPasswortOk;
    public bool Updates => Windows && UpdateDienst && UpdateCacheOk && !SsdVoll;
    public bool Anmeldung => Windows && !CapsLock && !KontoGesperrt && !KennwortAbgelaufen;
    public bool Mail => Internet && !OutlookOffline && !PostfachVoll && MailServerOk;
    public bool Sicher => Windows && !Adware && !Ransomware;
    public bool Laufwerk => ImLan && ServerOk && BerechtigungOk && LaufwerkVerbunden;
    public bool Zeit => Windows && CmosOk && ZeitzoneOk && ZeitDienst;
    public bool Vpn => Internet && VpnZertOk && VpnFirewallOk && VpnKennwortOk;
    public bool Laden => LadegeraetOk && LadebuchseOk && AkkuOk;
    public bool Anzeige => Windows && WiederholrateOk && AnzeigeTreiberOk && FlimmerKabelOk;
    public bool Programme => Windows && !ProgrammHaengt && AddInOk && OfficeOk;
    public bool Konferenz => Windows && KamZugriff && KamAbdeckungOffen && MikroGeraetOk;
    public bool Rdp => Windows && ImLan && RdpAn && RdpFirewall && RdpBerechtigt;
    public bool Backup => Windows && ImLan && NasAn && !BackupZielVoll && BackupKennwortOk;
    public bool Usb => Windows && UsbPortOk && HubStrom && !UsbSparen;
    public bool Bluetooth => Windows && BtAn && HeadsetAkku && HeadsetFrei;
    public bool Browser => Internet && BrowserCacheOk && BrowserErweiterungOk && HostsOk;
    public bool Beamer => Windows && BeamerModusOk && BeamerKabelOk && BeamerQuelleOk;

    /// <summary>Was auf dem Monitor zu sehen ist.</summary>
    public string Bildschirm()
    {
        if (!MonitorAn) return "";
        if (!MonitorEingang) return "HDMI 2\n\nKein Signal";
        if (!Post || !GrafikSitzt || !GrafikOk || !VideoKabel) return "Kein Signal";
        if (BootUsbZuerst && UsbStick) return "Non-system disk or disk error\nReplace and press any key when ready";
        if (!SataKabel || !SsdOk) return "Reboot and Select proper Boot device\nor Insert Boot Media in selected Boot device\nand press a key";
        if (Absturz) return ":(\nDein PC ist auf ein Problem gestoßen und muss neu gestartet werden.\nStoppcode: " + (!TreiberOk ? "DRIVER_IRQL_NOT_LESS_OR_EQUAL" : !SysdateienOk ? "CRITICAL_PROCESS_DIED" : "INACCESSIBLE_BOOT_DEVICE");
        var zeilen = "Windows 11 – Desktop" + (CmosOk ? "" : "  (Datum: 01.01.2015)");
        if (Ransomware) zeilen += "\n\nAlle Dateien enden auf .locked. „Zahlen Sie 0,5 BTC, sonst werden Ihre Daten gelöscht.“";
        else if (Adware) zeilen += "\n\nPop-ups: „Ihr PC ist infiziert! Jetzt bereinigen!“";
        if (!WiederholrateOk || !AnzeigeTreiberOk || !FlimmerKabelOk) zeilen += "\n\nDas Bild flackert, Streifen laufen durchs Bild.";
        if (Ueberhitzt) zeilen += "\n\nNach wenigen Minuten: Bildschirm wird schwarz, der Rechner ist aus.";
        else if (Langsam) zeilen += "\n\nProgramme brauchen Minuten zum Öffnen.";
        zeilen += Internet ? "\n\n[Netz] Verbunden" : Link ? "\n\n[Netz] Kein Internet" : "\n\n[Netz] Nicht verbunden";
        return zeilen;
    }

    /// <summary>Was man hört und an den Lampen sieht.</summary>
    public string Wahrnehmung()
    {
        if (!Startet) return Strom ? "Mainboard-LED leuchtet, auf Tastendruck passiert nichts." : "Keine Lampe, kein Lüfter, alles still.";
        if (!Post) return "Lüfter laufen. Aus dem Gehäuse: langes Piepen, immer wieder.";
        if (Ueberhitzt) return "Der Lüfter heult auf, das Gehäuse wird sehr warm.";
        if (Absturz) return "Der Rechner startet immer wieder neu, die Lüfter laufen ruhig.";
        if (SsdKrank) return "Lüfter laufen ruhig, die Datenträger-LED leuchtet dauerhaft.";
        return "Lüfter laufen ruhig, ein kurzer Piepton beim Start.";
    }
}
