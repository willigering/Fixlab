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
    // Drucker
    public bool DruckerAn = true, Papierstau = false, WarteschlangeHaengt = false, SpoolerLaeuft = true;
    public string DruckerPort = DruckerIp;

    public bool Strom => LeisteAn && Stromkabel && NetzteilSchalter && NetzteilOk;
    public bool Startet => Strom && TasterOk;
    public bool Post => Startet && RamSitzt && RamOk;
    public bool Bild => Post && GrafikSitzt && GrafikOk && VideoKabel && MonitorAn && MonitorEingang;
    public bool Bootet => Post && SataKabel && SsdOk && !(BootUsbZuerst && UsbStick);
    public bool Windows => Bild && Bootet;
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

    /// <summary>Was auf dem Monitor zu sehen ist.</summary>
    public string Bildschirm()
    {
        if (!MonitorAn) return "";
        if (!MonitorEingang) return "HDMI 2\n\nKein Signal";
        if (!Post || !GrafikSitzt || !GrafikOk || !VideoKabel) return "Kein Signal";
        if (BootUsbZuerst && UsbStick) return "Non-system disk or disk error\nReplace and press any key when ready";
        if (!SataKabel || !SsdOk) return "Reboot and Select proper Boot device\nor Insert Boot Media in selected Boot device\nand press a key";
        var zeilen = "Windows 11 – Desktop";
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
        if (SsdKrank) return "Lüfter laufen ruhig, die Datenträger-LED leuchtet dauerhaft.";
        return "Lüfter laufen ruhig, ein kurzer Piepton beim Start.";
    }
}
