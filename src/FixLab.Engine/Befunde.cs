namespace FixLab.Engine;

/// <summary>Der Befund, der eine Ursache belegt. Bei bewerteten Fällen wählt man ihn vor dem Dokumentieren aus.</summary>
public static class Befunde
{
    public static string Zu(string ticket, string ursache) => Alle.TryGetValue(ticket + "/" + ursache, out var b) ? b : null;

    static readonly Dictionary<string, string> Alle = new()
    {
        ["t4/dns"] = "ping 8.8.8.8 klappt, ping google.de nicht: nur die Namensauflösung scheitert",
        ["t4/gateway"] = "Das Standardgateway in ipconfig weicht von der Adresse des Routers ab",
        ["t4/proxy"] = "ping und nslookup klappen, nur der Browser scheitert; in den Windows-Einstellungen steht ein Proxy, WinHTTP zeigt Direktzugriff",
        ["t4/wan"] = "tracert endet am Router, die Internet-Lampe am Router ist aus und das WAN-Kabel sitzt locker",
        ["t4/anbieter"] = "WAN-Kabel und Router sind in Ordnung, trotzdem kommt keine Verbindung ins Internet zustande",
        ["t16/adware"] = "Der Schnellscan meldet Adware, die Dateien sind lesbar",
        ["t16/ransom"] = "Dateien enden auf .locked und eine Lösegeldforderung liegt auf dem Desktop",
        ["t26/nas"] = "Das Protokoll meldet, dass das Ziel \\\\NAS\\Backup nicht erreichbar ist",
        ["t26/voll"] = "Das Protokoll meldet nur noch 0,2 GB freien Platz auf dem Ziel",
        ["t26/kennwort"] = "Das Protokoll meldet „Anmeldung am Ziel abgelehnt“",
        ["t31/mail"] = "Dateien enden auf .locked, die Forderung kam kurz nach dem Öffnen eines Mail-Anhangs",
        ["t31/usb"] = "Dateien enden auf .locked, kurz davor wurde ein fremder USB-Stick angesteckt",
    };
}
