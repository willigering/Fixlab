namespace FixLab.Engine;

/// <summary>Eine Ausgabezeile mit der Wartezeit davor, damit es sich wie ein echtes Terminal anfühlt.</summary>
public sealed record Zeile(string Text, int Pause = 15);

/// <summary>Nachgebildete Windows-Eingabeaufforderung. Liest und ändert nur den simulierten Zustand.</summary>
public static class Terminal
{
    public const string Prompt = "C:\\Users\\Azubi>";

    public static readonly string[] Befehle =
    {
        "hilfe", "cls", "hostname", "whoami", "ipconfig", "ipconfig /all", "ipconfig /release", "ipconfig /renew", "ipconfig /flushdns",
        "ping ", "tracert ", "nslookup ", "netsh winhttp show proxy", "netsh winhttp reset proxy", "Get-ItemProperty 'HKCU:\\Software\\Microsoft\\Windows\\CurrentVersion\\Internet Settings'",
        "netsh interface ip set address \"Ethernet\" dhcp", "netsh interface ip set dns \"Ethernet\" dhcp",
        "systeminfo", "Get-NetAdapter", "Enable-NetAdapter -Name \"Ethernet\"", "Get-PhysicalDisk",
        "Get-Printer", "Get-PrintJob", "Remove-PrintJob", "Get-Service spooler", "Start-Service spooler",
    };

    public static List<Zeile> Ausfuehren(Sitzung s, string eingabe)
    {
        var z = s.Zustand;
        var aus = new List<Zeile>();
        void Z(string t, int pause = 15) => aus.Add(new Zeile(t, pause));
        var roh = (eingabe ?? "").Trim();
        if (roh == "") return aus;
        if (!z.Windows) { Z("Der Rechner läuft nicht bis Windows. Es gibt noch kein Terminal."); return aus; }

        var teile = roh.Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var b = teile[0].ToLowerInvariant();
        var rest = string.Join(" ", teile.Skip(1)).ToLowerInvariant();
        // Ändernde Befehle laufen über dieselben Aktionen wie die Schaltflächen und zählen nicht als Diagnose.
        bool Tun(string id) { s.Ausfuehren(Teile.Aktion(id)); return true; }
        bool diagnose = true;

        switch (b)
        {
            case "hilfe" or "help" or "?":
                diagnose = false;
                foreach (var h in Befehle) Z("  " + h.Trim() + (h.EndsWith(' ') ? " <Ziel>" : ""));
                break;
            case "hostname": diagnose = false; Z("AZUBI-PC07"); break;
            case "whoami": diagnose = false; Z("azubi-pc07\\azubi"); break;
            case "ipconfig":
                if (rest is "/flushdns") { diagnose = false; Z("Windows-IP-Konfiguration"); Z(""); Z("Der DNS-Auflösungscache wurde geleert.", 300); }
                else if (rest is "/release") { diagnose = false; Z("Windows-IP-Konfiguration"); Z(""); Z(z.IpAutomatisch ? "Die Adresse wurde freigegeben." : "Für den Adapter ist DHCP nicht aktiviert.", 400); }
                else if (rest is "/renew")
                {
                    diagnose = false;
                    Z("Windows-IP-Konfiguration"); Z("");
                    if (!z.Link) Z("Auf Ethernet kann kein Vorgang ausgeführt werden, solange das Medium getrennt ist.", 600);
                    else if (!z.IpAutomatisch) Z("Für den Adapter ist DHCP nicht aktiviert.", 300);
                    else if (!z.RouterAn) { Z("Fehler beim Erneuern der Schnittstelle: Der DHCP-Server wurde nicht erreicht.", 4000); }
                    else Adapter(z, aus, false);
                }
                else if (rest is "" or "/all") Adapter(z, aus, rest == "/all");
                else Z("Fehler: Unbekannte Option. Siehe hilfe.");
                break;
            case "ping": Ping(z, teile, aus); break;
            case "tracert": Tracert(z, teile, aus); break;
            case "nslookup": Nslookup(z, teile, aus); break;
            case "netsh":
                if (rest == "winhttp show proxy")
                {
                    Z(""); Z("Aktuelle WinHTTP-Proxyeinstellungen:"); Z("");
                    Z(z.Proxy == "" || z.ProxyNurBrowser ? "    Direktzugriff (kein Proxyserver)." : "    Proxyserver:  " + z.Proxy);
                    Z(""); Z("Hinweis: Das ist nur WinHTTP (Systemdienste). Browser und viele Apps nutzen die Proxy-Einstellung der");
                    Z("Windows-Einstellungen (Netzwerk und Internet, Proxy), die hier nicht erscheint.");
                }
                else if (rest == "winhttp reset proxy")
                {
                    diagnose = false;
                    if (!z.ProxyNurBrowser) Tun("win.proxyaus");
                    Z("Direktzugriff (kein Proxyserver).", 200);
                }
                else if (rest.StartsWith("interface ip set address") && rest.EndsWith("dhcp")) { diagnose = false; Tun("win.ipauto"); Z("", 700); }
                else if (rest.StartsWith("interface ip set dns") && rest.EndsWith("dhcp")) { diagnose = false; Tun("win.dnsauto"); Z("", 700); }
                else Z("Der folgende Befehl wurde nicht gefunden: " + string.Join(" ", teile.Skip(1)) + ".");
                break;
            case "get-itemproperty" when rest.Contains("internet settings"):
                Z(""); Z("ProxyEnable : " + (z.Proxy == "" ? "0" : "1"));
                Z("ProxyServer : " + z.Proxy);
                break;
            case "systeminfo":
                Z("", 900); Z("Hostname:                      AZUBI-PC07");
                Z("Betriebssystemname:            Microsoft Windows 11 Pro");
                Z($"Gesamter physischer Speicher:  {z.RamGb * 1024 - 220:N0} MB");
                Z($"Verfügbarer physischer Speicher: {(z.RamGb < 8 ? 212 : z.RamGb * 1024 / 2):N0} MB");
                break;
            case "get-netadapter":
                Z(""); Z("Name       InterfaceDescription              Status         LinkSpeed");
                Z("----       --------------------              ------         ---------");
                if (!z.NicOk) Z("", 300);
                else Z($"Ethernet   Intel(R) Ethernet Connection      {(!z.NicAktiv ? "Disabled" : !z.NicTreiber ? "Not Present" : z.Link ? "Up" : "Disconnected"),-14} {(z.Link ? "1 Gbps" : "0 bps")}", 300);
                break;
            case "enable-netadapter": diagnose = false; Tun("win.adapter"); Z("", 900); break;
            case "get-physicaldisk":
                Z("", 600); Z("FriendlyName      MediaType  HealthStatus  Size");
                Z("------------      ---------  ------------  ----");
                Z($"Crucial CT500     SSD        {(z.SsdKrank ? "Warning" : "Healthy"),-13} 465.8 GB");
                Z(z.SsdVoll ? "\nFrei auf C:  3,1 GB" : "\nFrei auf C:  251 GB");
                break;
            case "get-printer":
                Z(""); Z("Name                     PortName               PrinterStatus");
                Z("----                     --------               -------------");
                Z($"Brother HL-L2350DW       IP_{z.DruckerPort,-19} {(!z.SpoolerLaeuft ? "Unknown" : z.Drucken ? "Normal" : "Error")}", 400);
                break;
            case "get-printjob":
                if (!z.SpoolerLaeuft) Z("Get-PrintJob : Der Spoolerdienst wird nicht ausgeführt.", 500);
                else if (z.WarteschlangeHaengt) { Z(""); Z("Id  DocumentName       JobStatus"); Z("--  ------------       ---------"); Z("3   Bericht.docx       Deleting, Error"); Z("4   Rechnung.pdf       Normal"); Z("5   Vertrag.pdf        Normal"); }
                else Z("");
                break;
            case "remove-printjob": diagnose = false; Tun("druck.leeren"); Z("", 800); break;
            case "get-service" when rest.Contains("spooler"):
                Z(""); Z("Status   Name       DisplayName"); Z("------   ----       -----------");
                Z($"{(z.SpoolerLaeuft ? "Running" : "Stopped")}  Spooler    Druckwarteschlange", 200);
                break;
            case "start-service" or "restart-service" when rest.Contains("spooler"): diagnose = false; Tun("druck.dienst"); Z("", 1200); break;
            default:
                diagnose = false;
                Z($"Der Befehl \"{teile[0]}\" ist entweder falsch geschrieben oder");
                Z("konnte nicht gefunden werden.");
                break;
        }
        if (diagnose) s.Diagnose(roh);
        return aus;
    }

    static void Adapter(Zustand z, List<Zeile> aus, bool alles)
    {
        void Z(string t, int pause = 15) => aus.Add(new Zeile(t, pause));
        if (aus.Count == 0) { Z("Windows-IP-Konfiguration"); Z(""); }
        if (alles) { Z("   Hostname  . . . . . . . . . . . . : AZUBI-PC07"); Z(""); }
        Z("Ethernet-Adapter Ethernet:", 120); Z("");
        if (!z.NicOk || !z.NicAktiv || !z.NicTreiber) { Z("   (Kein aktiver Netzwerkadapter vorhanden.)"); return; }
        if (!z.Link) { Z("   Medienstatus. . . . . . . . . . . : Medium getrennt"); return; }
        if (alles) { Z("   Physische Adresse . . . . . . . . : A4-BB-6D-12-7F-09"); Z("   DHCP aktiviert. . . . . . . . . . : " + (z.IpAutomatisch ? "Ja" : "Nein")); }
        if (z.Apipa)
        {
            Z("   IPv4-Adresse (Auto. Konfiguration): " + z.Ip);
            Z("   Subnetzmaske  . . . . . . . . . . : 255.255.0.0");
            Z("   Standardgateway . . . . . . . . . :");
            return;
        }
        Z("   IPv4-Adresse  . . . . . . . . . . : " + z.Ip);
        Z("   Subnetzmaske  . . . . . . . . . . : 255.255.255.0");
        Z("   Standardgateway . . . . . . . . . : " + z.Gateway);
        if (alles) Z("   DNS-Server  . . . . . . . . . . . : " + z.Dns);
    }

    static readonly Dictionary<string, string> Namen = new(StringComparer.OrdinalIgnoreCase)
    {
        ["google.de"] = "142.250.185.99", ["www.google.de"] = "142.250.185.99", ["google.com"] = "142.250.185.110",
        ["geringdigital.de"] = "81.169.145.66", ["fritz.box"] = Zustand.RouterIp,
    };

    static string Ziel(string[] teile) => teile.Skip(1).LastOrDefault(t => !t.StartsWith('-') && !int.TryParse(t, out _));

    static bool IstIp(string t) => t.Split('.').Length == 4 && t.Split('.').All(x => byte.TryParse(x, out _));

    /// <summary>Die Adresse zu einem Namen, oder null, wenn kein DNS-Server antwortet oder der Name unbekannt ist.</summary>
    static string Aufloesen(Zustand z, string name) => IstIp(name) ? name : z.DnsAntwortet && Namen.TryGetValue(name, out var ip) ? ip : null;

    static bool Erreichbar(Zustand z, string ip) => ip switch
    {
        "127.0.0.1" => true,
        Zustand.RouterIp => z.RouterErreichbar,
        Zustand.DruckerIp => z.DruckerErreichbar,
        _ when ip == z.Ip => true,
        _ when ip.StartsWith("192.168.") || ip.StartsWith("10.") || ip.StartsWith("169.254.") => false,
        _ => z.InternetErreichbar,
    };

    static void Ping(Zustand z, string[] teile, List<Zeile> aus)
    {
        void Z(string t, int pause = 15) => aus.Add(new Zeile(t, pause));
        var ziel = Ziel(teile);
        if (ziel == null) { Z("Verwendung: ping <Ziel>"); return; }
        var ip = ziel.Equals("localhost", StringComparison.OrdinalIgnoreCase) ? "127.0.0.1" : Aufloesen(z, ziel);
        if (ip == null)
        {
            Z($"Ping-Anforderung konnte Host \"{ziel}\" nicht finden. Überprüfen Sie", 2500);
            Z("den Namen, und versuchen Sie es erneut.");
            return;
        }
        Z("");
        Z($"Ping wird ausgeführt für {(ip == ziel ? ip : $"{ziel} [{ip}]")} mit 32 Bytes Daten:", 100);
        bool lokal = ip.StartsWith("192.168.178.") || ip == "127.0.0.1";
        bool ok = Erreichbar(z, ip);
        string fehler = ip != "127.0.0.1" && !z.Link ? "PING: Fehler bei der Übertragung. Allgemeiner Fehler."
            : !ok && !lokal && (z.Gateway == "" || !z.ImLan) ? "PING: Fehler bei der Übertragung. Allgemeiner Fehler."
            : !ok && lokal ? $"Antwort von {z.Ip}: Zielhost nicht erreichbar."
            : null;
        for (int i = 0; i < 4; i++)
        {
            if (ok) Z($"Antwort von {ip}: Bytes=32 {(lokal ? "Zeit<1ms TTL=64" : $"Zeit={13 + i % 3}ms TTL=117")}", 900);
            else if (fehler != null) Z(fehler, 700);
            else Z("Zeitüberschreitung der Anforderung.", 2000);
        }
        int an = ok ? 4 : 0;
        Z(""); Z($"Ping-Statistik für {ip}:", 100);
        Z($"    Pakete: Gesendet = 4, Empfangen = {an}, Verloren = {4 - an}");
        Z($"    ({(ok ? 0 : 100)}% Verlust),");
    }

    static void Tracert(Zustand z, string[] teile, List<Zeile> aus)
    {
        void Z(string t, int pause = 15) => aus.Add(new Zeile(t, pause));
        var ziel = Ziel(teile);
        if (ziel == null) { Z("Verwendung: tracert <Ziel>"); return; }
        var ip = Aufloesen(z, ziel);
        if (ip == null) { Z($"Der Zielname \"{ziel}\" konnte nicht aufgelöst werden.", 2500); return; }
        Z(""); Z($"Routenverfolgung zu {ip} über maximal 30 Hops", 100); Z("");
        if (!z.ImLan || z.Gateway != Zustand.RouterIp && !ip.StartsWith("192.168.178.")) { Z("  1  Übertragungsfehler: Code 1231.", 1500); }
        else if (ip.StartsWith("192.168.178.")) Z(Erreichbar(z, ip) ? $"  1    <1 ms    <1 ms    <1 ms  {ip}" : "  1     *        *        *     Zeitüberschreitung der Anforderung.", 900);
        else if (!z.RouterAn) Z("  1     *        *        *     Zeitüberschreitung der Anforderung.", 2500);
        else
        {
            Z($"  1    <1 ms    <1 ms    <1 ms  {Zustand.RouterIp}", 600);
            if (z.InternetErreichbar) { Z("  2     9 ms     8 ms     9 ms  62.155.241.1", 700); Z("  3    12 ms    12 ms    13 ms  217.5.113.42", 700); Z($"  4    14 ms    13 ms    14 ms  {ip}", 700); }
            else for (int i = 2; i <= 4; i++) Z($"  {i}     *        *        *     Zeitüberschreitung der Anforderung.", 2000);
        }
        Z(""); Z("Ablaufverfolgung beendet.");
    }

    static void Nslookup(Zustand z, string[] teile, List<Zeile> aus)
    {
        void Z(string t, int pause = 15) => aus.Add(new Zeile(t, pause));
        var name = Ziel(teile);
        if (name == null) { Z("Verwendung: nslookup <Name>"); return; }
        if (!z.DnsAntwortet)
        {
            Z("DNS request timed out.", 2000); Z("    timeout was 2 seconds."); Z("Server:  UnKnown");
            Z("Address:  " + (z.Dns == "" ? "::1" : z.Dns)); Z("");
            Z("DNS request timed out.", 2000); Z("    timeout was 2 seconds.");
            Z($"*** Zeitüberschreitung bei Anforderung an UnKnown."); return;
        }
        Z("Server:  " + (z.Dns == Zustand.RouterIp ? "fritz.box" : "dns.google"), 200); Z("Address:  " + z.Dns); Z("");
        if (!Namen.TryGetValue(name, out var ip)) { Z($"*** {(z.Dns == Zustand.RouterIp ? "fritz.box" : "dns.google")} wurde {name} nicht finden: Non-existent domain."); return; }
        Z("Nicht autorisierende Antwort:"); Z("Name:    " + name); Z("Address:  " + ip);
    }
}
