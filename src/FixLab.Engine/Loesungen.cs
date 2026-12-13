namespace FixLab.Engine;

/// <summary>
/// Zu jeder Ursache: die Anleitung zum Beheben im Alltag und, wo es sinnvoll ist, ein Workaround,
/// mit dem der Benutzer sofort weiterarbeiten kann, bis die eigentliche Reparatur möglich ist.
/// </summary>
public static class Loesungen
{
    public static (string Anleitung, string Workaround) Zu(string ticket, string ursache)
        => Alle.TryGetValue(ticket + "/" + ursache, out var l) ? l : ("", null);

    static (string, string) L(string anleitung, string workaround = null) => (anleitung, workaround);

    static readonly Dictionary<string, (string Anleitung, string Workaround)> Alle = new()
    {
        // t1 Rechner geht nicht an
        ["t1/leiste"] = L("1. Steckdosenleiste suchen.\n2. Kippschalter auf AN stellen, die Lampe muss leuchten.\n3. PC einschalten.", "Den PC direkt in eine Wandsteckdose stecken, bis die Leiste geprüft ist."),
        ["t1/kabel"] = L("1. PC ausschalten.\n2. Netzkabel am Netzteil und an der Steckdose fest einstecken.\n3. PC einschalten.", "Ein anderes Netzkabel (Kaltgerätekabel) probieren, zum Beispiel vom Monitor."),
        ["t1/schalter"] = L("1. Auf der Rückseite den Schalter am Netzteil suchen.\n2. Von 0 auf I stellen.\n3. PC einschalten.", "Reserve-PC oder Laptop aus dem Lager als Ersatzgerät nutzen."),
        ["t1/netzteil"] = L("1. Netzteil mit dem Netzteiltester messen: Es kommt keine Spannung.\n2. PC vom Strom trennen und das Netzteil tauschen.\n3. Alle Stecker fest einstecken und testen.", "Ersatz-PC bereitstellen. Die Daten liegen auf der SSD und bleiben für die Reparatur erhalten."),
        ["t1/taster"] = L("1. Mit dem Brückentest prüfen: Kurzschließen der Pins startet den PC.\n2. Den Taster im Gehäuse tauschen.\n3. Taster testen.", "Den PC übergangsweise mit einem Schraubendreher an den Pins des Mainboards starten (nur Fachpersonal)."),
        // t2 Bildschirm schwarz
        ["t2/aus"] = L("1. Betriebslampe des Monitors prüfen.\n2. Monitor einschalten.", null),
        ["t2/eingang"] = L("1. Menütaste am Monitor drücken.\n2. Den Eingang wählen, an dem das Kabel steckt (zum Beispiel DisplayPort).", null),
        ["t2/kabel"] = L("1. Beide Stecker des Bildschirmkabels fest einstecken.\n2. Wenn nötig, das Kabel tauschen.", null),
        ["t2/sitz"] = L("1. PC ausschalten und vom Strom trennen.\n2. Gehäuse öffnen, die Grafikkarte fest in den Steckplatz drücken, bis der Bügel einrastet.\n3. Gehäuse schließen und testen.", null),
        ["t2/grafik"] = L("1. Karte in einem anderen PC testen.\n2. Defekte Karte tauschen.\n3. Treiber prüfen.", "Falls das Mainboard einen Bildausgang hat, den Monitor dort anschließen."),
        // t3 Piepen
        ["t3/sitz"] = L("1. PC ausschalten, Strom trennen.\n2. Beide Klammern des Arbeitsspeichers öffnen und den Riegel gerade fest eindrücken, bis beide einrasten.\n3. Starten.", null),
        ["t3/defekt"] = L("1. Mit MemTest86 im Test-PC prüfen: Fehler gefunden.\n2. Den Riegel tauschen.\n3. Mit MemTest86 neu testen.", "Wenn zwei Riegel verbaut sind, nur den intakten Riegel einsetzen und mit weniger Arbeitsspeicher arbeiten."),
        // t4 LAN geht, Internet nicht
        ["t4/dns"] = L("1. ipconfig /all: der DNS-Server passt nicht zum Router.\n2. Netzwerkeinstellungen öffnen und „DNS automatisch beziehen“ wählen.\n3. ipconfig /flushdns und neu testen.", "Als DNS-Server vorübergehend 8.8.8.8 eintragen."),
        ["t4/gateway"] = L("1. ipconfig: Das Standardgateway stimmt nicht mit der Adresse des Routers überein.\n2. IP-Adresse automatisch beziehen.\n3. ipconfig /renew.", null),
        ["t4/proxy"] = L("1. Windows-Einstellungen, Netzwerk und Internet, Proxy öffnen: Ein Proxyserver ist manuell eingetragen (der Browser nutzt diese Einstellung).\n2. Zum Vergleich netsh winhttp show proxy ansehen: WinHTTP kann abweichen und ist hier auf Direktzugriff.\n3. Den manuellen Proxy ausschalten und den Browser neu starten.", "Den Browser testweise mit einem anderen Profil oder einem Gerät ohne Proxy öffnen."),
        ["t4/wan"] = L("1. Am Router die Internet-Lampe prüfen.\n2. WAN-Kabel fest in den WAN-Anschluss stecken.\n3. Router abwarten.", "Mit dem Handy als Hotspot arbeiten, bis die Leitung wieder da ist."),
        ["t4/anbieter"] = L("1. Router und Kabel prüfen: alles in Ordnung.\n2. Beim Anbieter die Störung melden, Kundennummer bereithalten.\n3. Auf die Entstörung warten.", "Mit dem Handy als Hotspot arbeiten."),
        // t5 Gar kein Netz
        ["t5/kabel"] = L("1. Mit dem Kabeltester Durchgang prüfen: Adern defekt.\n2. Ein neues Patchkabel einstecken.", "Ein anderes Patchkabel aus dem Lager nutzen oder per WLAN arbeiten."),
        ["t5/port"] = L("1. LED am Switch prüfen: bleibt dunkel, auch mit anderem Gerät.\n2. Das Kabel in einen freien Port stecken.\n3. Port in der Dokumentation als defekt vermerken.", "Sofort in einen freien Port stecken."),
        ["t5/deaktiviert"] = L("1. Get-NetAdapter: Status „Disabled“.\n2. Enable-NetAdapter -Name \"Ethernet\" oder in den Netzwerkverbindungen aktivieren.", "Per WLAN arbeiten."),
        ["t5/treiber"] = L("1. Geräte-Manager: Netzwerkadapter mit gelbem Ausrufezeichen.\n2. Treiber neu installieren (Installationsdatei vom Hersteller, auf USB-Stick).", "Über USB-Tethering vom Handy ins Netz gehen, um den Treiber zu laden."),
        ["t5/karte"] = L("1. Kabel und Port sind in Ordnung, die Karte nicht.\n2. Netzwerkkarte tauschen und Treiber installieren.", "Einen USB-Netzwerkadapter als Notlösung anschließen."),
        // t6 Rechner geht aus
        ["t6/staub"] = L("1. PC ausschalten, Strom trennen.\n2. Kühler und Lüfter mit Druckluft ausblasen.\n3. Temperatur beobachten.", null),
        ["t6/luefter"] = L("1. Lüfter dreht sich nicht.\n2. PC ausschalten und den Lüfter tauschen.\n3. Temperatur prüfen.", "PC offen lassen und mit einem Standventilator kühlen; nur kurz nutzen."),
        ["t6/paste"] = L("1. Kühler abnehmen.\n2. Alte Paste entfernen, neue dünn auftragen.\n3. Kühler wieder fest anschrauben und die Temperatur prüfen.", null),
        // t7 langsam
        ["t7/voll"] = L("1. Datenträgerbereinigung starten und große Dateien suchen.\n2. Nicht benötigte Daten löschen oder auf ein Netzlaufwerk verschieben.\n3. Mindestens 15 % frei halten.", null),
        ["t7/krank"] = L("1. Get-PhysicalDisk: Zustand nicht in Ordnung, SMART-Warnung.\n2. Sofort eine Sicherung anlegen.\n3. SSD tauschen und die Sicherung zurückspielen.", "Wichtige Dateien sofort auf ein Netzlaufwerk kopieren."),
        ["t7/ram"] = L("1. systeminfo: zu wenig Arbeitsspeicher.\n2. Auf mindestens 16 GB erweitern.", "Nicht benötigte Programme und Browser-Tabs schließen."),
        // t8 Kein Startlaufwerk
        ["t8/sata"] = L("1. PC ausschalten, Strom trennen.\n2. SATA-Datenkabel an SSD und Mainboard fest einstecken.\n3. Im BIOS prüfen, ob die SSD erkannt wird.", null),
        ["t8/ssd"] = L("1. SSD in einem anderen PC testen: wird nicht erkannt.\n2. SSD tauschen und die Sicherung zurückspielen.", "Von einem Windows-Stick starten, um an Daten zu kommen, oder ein Ersatzgerät nutzen."),
        ["t8/boot"] = L("1. USB-Stick abziehen.\n2. Im BIOS die SSD an die erste Stelle der Boot-Reihenfolge setzen.\n3. Speichern und neu starten.", null),
        // t9 Drucker
        ["t9/aus"] = L("1. Drucker einschalten.\n2. Warten, bis „Bereit“ im Display steht.\n3. Testseite drucken.", "Auf einem anderen Drucker im Netz drucken oder die Datei als PDF an den Kollegen senden."),
        ["t9/stau"] = L("1. Drucker ausschalten.\n2. Klappen öffnen und das Papier vorsichtig in Laufrichtung herausziehen.\n3. Wieder einschalten.", "Auf einem anderen Drucker drucken."),
        ["t9/schlange"] = L("1. Druckwarteschlange öffnen.\n2. Alle Aufträge abbrechen.\n3. Erneut drucken.", "Das Dokument als PDF speichern und auf einem anderen Gerät drucken."),
        ["t9/spooler"] = L("1. Get-Service spooler: Dienst beendet.\n2. Start-Service spooler.\n3. Testseite drucken.", "Als PDF speichern und von einem anderen PC aus drucken."),
        ["t9/port"] = L("1. Auf dem Drucker die IP-Adresse ablesen.\n2. In den Druckereigenschaften den Anschluss auf diese Adresse setzen.\n3. Testseite drucken.", "Einen Kollegen mit funktionierendem Druckerzugang bitten, den Vertrag zu drucken."),
        // t10 Tastatur und Maus
        ["t10/tastatur"] = L("1. USB-Stecker der Tastatur fest einstecken.\n2. Wenn nötig, einen anderen USB-Anschluss nutzen.", "Die Bildschirmtastatur von Windows verwenden (Win + Strg + O)."),
        ["t10/batterie"] = L("1. Batteriefach der Maus öffnen.\n2. Neue Batterie einsetzen.", "Eine Kabelmaus aus dem Lager anschließen."),
        ["t10/empfaenger"] = L("1. Den kleinen Funkempfänger in einen USB-Anschluss stecken.\n2. Wenn nötig die Maus aus- und einschalten.", null),
        // t11 Kein Ton
        ["t11/stumm"] = L("1. Auf das Lautsprechersymbol klicken.\n2. Stummschaltung aufheben und die Lautstärke anheben.", "Kopfhörer anschließen."),
        ["t11/geraet"] = L("1. Rechtsklick auf das Lautsprechersymbol, „Soundeinstellungen“.\n2. Als Ausgabegerät die Lautsprecher wählen.", null),
        ["t11/treiber"] = L("1. Geräte-Manager öffnen: Audiocontroller mit Ausrufezeichen.\n2. Audiotreiber neu installieren.", "Ein USB-Headset anschließen, das bringt seinen eigenen Treiber mit."),
        ["t11/kabel"] = L("1. Das Netzteil der Lautsprecher in die Steckdose stecken.\n2. Lautstärkeregler aufdrehen.", "Kopfhörer anschließen."),
        // t12 WLAN
        ["t12/flug"] = L("1. Das Netzwerksymbol anklicken.\n2. Flugmodus ausschalten.", "Per LAN-Kabel arbeiten."),
        ["t12/adapter"] = L("1. Netzwerkverbindungen öffnen.\n2. Rechtsklick auf den WLAN-Adapter, „Aktivieren“.", "Per LAN-Kabel arbeiten."),
        ["t12/passwort"] = L("1. Das gespeicherte Netz „vergessen“.\n2. Neu verbinden und den neuen Schlüssel eingeben (steht beim Administrator).", "Per LAN-Kabel oder Handy-Hotspot arbeiten."),
        ["t12/routerwlan"] = L("1. Am Router die WLAN-Lampe prüfen.\n2. WLAN-Taste gedrückt halten, bis die Lampe leuchtet.", "Per LAN-Kabel oder Handy-Hotspot arbeiten."),
        // t13 Update
        ["t13/dienst"] = L("1. Dienste öffnen, „Windows Update“ suchen.\n2. Dienst starten und Starttyp „Automatisch“ setzen.\n3. Updates erneut suchen.", null),
        ["t13/cache"] = L("1. Dienst „Windows Update“ beenden.\n2. Inhalt von C:\\Windows\\SoftwareDistribution löschen.\n3. Dienst starten und erneut suchen.", null),
        ["t13/voll"] = L("1. Datenträgerbereinigung starten, mindestens 20 GB freimachen.\n2. Update erneut starten.", null),
        // t14 Anmeldung
        ["t14/caps"] = L("1. Auf die Feststelllampe achten.\n2. Feststelltaste ausschalten und das Kennwort neu eingeben.", null),
        ["t14/gesperrt"] = L("1. Die IT (Administrator) bitten, das Konto zu entsperren.\n2. Danach mit dem richtigen Kennwort anmelden.", "Bis zur Entsperrung mit einem Gastkonto oder dem Bereitschaftsgerät weiterarbeiten."),
        ["t14/abgelaufen"] = L("1. Beim Anmeldebildschirm „Kennwort ändern“ wählen.\n2. Ein neues, sicheres Kennwort vergeben.\n3. Neu anmelden.", null),
        // t15 Mail
        ["t15/offline"] = L("1. In Outlook „Senden/Empfangen“ öffnen.\n2. „Offline arbeiten“ ausschalten.", "Über Webmail im Browser weiter Mails lesen und schreiben."),
        ["t15/voll"] = L("1. Große Anhänge suchen und speichern.\n2. Alte Mails archivieren.\n3. Gelöschte Elemente leeren.", "Über Webmail wichtige Mails lesen, bis Platz geschaffen ist."),
        ["t15/server"] = L("1. Prüfen, ob die Kollegen betroffen sind.\n2. Der Administrator startet den Mailserver neu.\n3. Nach dem Neustart das Postfach neu synchronisieren.", "Wichtige Nachrichten über Telefon oder Chat weitergeben."),
        // t16 Virus
        ["t16/adware"] = L("1. Virenschutz aktualisieren und einen vollständigen Scan starten.\n2. Gefundene Bedrohungen entfernen.\n3. Verdächtige Browsererweiterung deinstallieren und die Startseite zurücksetzen.", "Den Browser nicht für sensible Eingaben nutzen, bis der Scan fertig ist."),
        ["t16/ransom"] = L("1. Netzwerkkabel sofort ziehen, nicht zahlen.\n2. PC nicht herunterfahren, die IT-Sicherheit informieren.\n3. Rechner neu aufsetzen und Daten aus dem Backup zurückspielen.", "Sofort vom Netz trennen und ein Ersatzgerät nutzen. Passwörter von einem sauberen Gerät aus ändern."),
        // t17 Laufwerk
        ["t17/server"] = L("1. Prüfen, ob auch Kollegen das Laufwerk nicht erreichen.\n2. Server FS01 durch den Administrator neu starten lassen.\n3. Laufwerk prüfen.", "Dringende Dateien per Mail oder von einem Kollegen mit Offline-Kopie bekommen."),
        ["t17/rechte"] = L("1. Fehlermeldung „Zugriff verweigert“ notieren.\n2. Die IT bitten, die Gruppenmitgliedschaft wiederherzustellen.\n3. Neu anmelden.", "Dringende Dateien von einem Kollegen mit Zugriff freigeben lassen."),
        ["t17/verbinden"] = L("1. Im Explorer das Laufwerk trennen.\n2. Mit net use S: \\\\FS01\\Daten neu verbinden.", "Den Pfad \\\\FS01\\Daten direkt in die Explorer-Adresszeile eingeben."),
        // t18 VPN
        ["t18/kennwort"] = L("1. Kennwort über das Selbstbedienungsportal zurücksetzen.\n2. VPN-Client neu anmelden.", "Webmail über das Firmenportal im Browser nutzen und die Telko per Telefon einwählen."),
        ["t18/zertifikat"] = L("1. Neues Zertifikat über das Portal anfordern.\n2. Zertifikat installieren und den Client neu starten.", "Zur Telko per Telefon einwählen und Mails über Webmail lesen."),
        ["t18/firewall"] = L("1. Die Firewall-Regel für den VPN-Client freigeben.\n2. Verbindung erneut aufbauen.", "Per Handy-Hotspot verbinden, das Heimnetz blockiert den Port nicht immer."),
        // t19 Uhrzeit
        ["t19/batterie"] = L("1. PC ausschalten, Strom trennen.\n2. Knopfzelle CR2032 auf dem Mainboard tauschen.\n3. Datum und Uhrzeit neu stellen.", "Die Uhr bei jedem Start von Hand stellen."),
        ["t19/zeitzone"] = L("1. Einstellungen, „Zeit und Sprache“.\n2. Zeitzone auf Berlin stellen.", null),
        ["t19/dienst"] = L("1. Dienst „Windows-Zeit“ starten.\n2. Mit dem Zeitserver synchronisieren.", null),
        // t20 Laptop lädt
        ["t20/netzteil"] = L("1. Spannung am Stecker messen: 0 V.\n2. Passendes Netzteil (19,5 V) besorgen.", "Ein passendes Netzteil von einem Kollegen leihen."),
        ["t20/buchse"] = L("1. Stecker bewegen: Kontakt nur in einer Haltung.\n2. Buchse im Servicebetrieb neu verlöten lassen.", "Den Stecker mit Gefühl in der Haltung halten, in der geladen wird, bis die Buchse repariert ist."),
        ["t20/akku"] = L("1. Akkuzustand prüfen: stark verschlissen, aufgebläht.\n2. Laptop nicht mehr laden und den Akku tauschen.", "Den Laptop nur am Netzteil betreiben, den aufgeblähten Akku vorsichtshalber entnehmen."),
        // t21 Flackern
        ["t21/hz"] = L("1. Rechtsklick auf den Desktop, „Anzeigeeinstellungen“.\n2. Erweiterte Anzeige: Bildwiederholrate auf 60 Hz stellen.", null),
        ["t21/treiber"] = L("1. Aktuellen Grafiktreiber vom Hersteller laden.\n2. Installieren und neu starten.", null),
        ["t21/kabel"] = L("1. Beim Wackeln am Kabel ändert sich das Flackern.\n2. Bildschirmkabel tauschen.", "Einen anderen Eingang oder ein anderes Kabel nutzen."),
        // t22 Excel
        ["t22/haengt"] = L("1. Task-Manager öffnen.\n2. Excel beenden und neu starten.\n3. Wenn nötig, eine Sicherung der Datei öffnen.", null),
        ["t22/addin"] = L("1. Excel im abgesicherten Modus starten (Strg gedrückt halten).\n2. Das fehlerhafte Add-In deaktivieren.\n3. Excel normal starten.", "Excel im abgesicherten Modus starten und weiterarbeiten."),
        ["t22/office"] = L("1. Systemsteuerung, Programme, Office, „Ändern“.\n2. „Schnellreparatur“ ausführen, bei Bedarf „Onlinereparatur“.", "Die Online-Version von Office im Browser nutzen."),
        // t23 Blue Screen
        ["t23/treiber"] = L("1. Windows-Wiederherstellungsumgebung öffnen, abgesicherter Modus.\n2. Im Geräte-Manager den Treiber zurücksetzen.\n3. Normal starten.", "Ersatzgerät nutzen und das Problem parallel beheben, die Daten bleiben unversehrt."),
        ["t23/sys"] = L("1. Wiederherstellungsumgebung öffnen, Eingabeaufforderung.\n2. sfc /scannow und DISM /Online /Cleanup-Image /RestoreHealth ausführen.\n3. Neu starten.", "Ersatzgerät nutzen. Die Daten liegen noch auf der SSD."),
        ["t23/update"] = L("1. Wiederherstellungsumgebung öffnen, „Updates deinstallieren“.\n2. Das letzte Qualitätsupdate entfernen.\n3. Updates bis zum Hotfix pausieren.", "Ersatzgerät nutzen, bis das Update entfernt ist."),
        // t24 Teams
        ["t24/datenschutz"] = L("1. Einstellungen, „Datenschutz und Sicherheit“, „Kamera“.\n2. „Kamerazugriff“ und „Apps den Zugriff erlauben“ einschalten.\n3. Teams neu starten.", "Sofort per Handy-App an der Konferenz teilnehmen, bis der Zugriff erlaubt ist."),
        ["t24/blende"] = L("1. Den kleinen Schieber über dem Kameraobjektiv öffnen.\n2. In Teams das Bild prüfen.", "Mit dem Handy oder dem Laptop eines Kollegen beitreten."),
        ["t24/mikro"] = L("1. Einstellungen, „System“, „Ton“, Eingabe.\n2. Das Headset-Mikrofon als Standard wählen.\n3. In Teams unter „Geräte“ dasselbe Mikrofon einstellen.", "Per Telefoneinwahl in die Konferenz gehen, bis das Mikrofon eingestellt ist."),
        // t25 Remotedesktop
        ["t25/aus"] = L("1. Am Zielrechner Einstellungen, „System“, „Remotedesktop“.\n2. Remotedesktop einschalten.\n3. Erneut verbinden.", "Per VPN und Fernwartungstool eines Kollegen arbeiten, bis es läuft."),
        ["t25/firewall"] = L("1. Windows-Firewall mit erweiterter Sicherheit öffnen.\n2. Die eingehende Regel „Remotedesktop (TCP-In)“ aktivieren.\n3. Erneut verbinden.", null),
        ["t25/gruppe"] = L("1. Am Zielrechner „Remotedesktopbenutzer auswählen“ öffnen.\n2. Den Benutzer hinzufügen.\n3. Erneut verbinden.", null),
        // t26 Backup
        ["t26/nas"] = L("1. Das NAS ansehen: Die Lampe ist aus.\n2. Netzteil einstecken und einschalten.\n3. Eine Sicherung von Hand starten.", "Die wichtigsten Ordner von Hand auf einen USB-Datenträger kopieren."),
        ["t26/voll"] = L("1. Das freie Volumen am Ziel prüfen.\n2. Alte Sicherungen löschen oder die Aufbewahrungsdauer verkürzen.\n3. Eine Sicherung von Hand starten.", "Die wichtigsten Ordner übergangsweise auf eine externe Platte kopieren."),
        ["t26/kennwort"] = L("1. Systemsteuerung, Sicherung, Einstellungen.\n2. Das neue Kennwort des Sicherungskontos eintragen.\n3. Eine Sicherung von Hand starten.", null),
        // t27 USB
        ["t27/port"] = L("1. Das Gerät an einen anderen Anschluss stecken.\n2. Den defekten Anschluss melden und markieren.", null),
        ["t27/hub"] = L("1. Netzteil des Hubs einstecken.\n2. Geräte neu erkennen lassen.", "Das Gerät direkt am PC einstecken."),
        ["t27/energie"] = L("1. Energieoptionen, „Erweiterte Einstellungen“, „USB-Einstellungen“.\n2. „Selektive USB-Energiesparfunktion“ deaktivieren.\n3. Geräte neu einstecken.", "Das Gerät einmal ab- und wieder anstecken."),
        // t28 Bluetooth
        ["t28/bt"] = L("1. Schnelleinstellungen öffnen.\n2. Bluetooth einschalten.\n3. Das Headset verbinden.", "Das Headset per Kabel anschließen."),
        ["t28/akku"] = L("1. Headset mit dem Ladekabel laden.\n2. Nach ein paar Minuten erneut koppeln.", "Mit dem kabelgebundenen Ersatzheadset arbeiten."),
        ["t28/handy"] = L("1. Am Handy die Verbindung zum Headset trennen.\n2. Am PC das Headset koppeln.", null),
        // t29 Browser
        ["t29/cache"] = L("1. Strg+Umschalt+Entf drücken.\n2. Cache und Cookies löschen.\n3. Seite neu laden.", "Die Seite im privaten Fenster öffnen."),
        ["t29/erweiterung"] = L("1. Browser, „Erweiterungen“ öffnen.\n2. Die störende Erweiterung entfernen.\n3. Seite neu laden.", "Die Seite im privaten Fenster öffnen."),
        ["t29/hosts"] = L("1. Editor als Administrator öffnen.\n2. Die Datei hosts bearbeiten und den fremden Eintrag löschen.\n3. Mit ipconfig /flushdns den Namenscache leeren.", null),
        // t31 Ransomware
        ["t31/mail"] = L("1. Nicht zahlen und nichts mehr öffnen.\n2. Eindämmen: Netzwerkkabel ziehen und WLAN ausschalten, den Rechner eingeschaltet lassen.\n3. Melden: IT-Sicherheit und Datenschutz informieren, die Lösegeldforderung fotografieren.\n4. Erst danach neu aufsetzen und Daten aus einem geprüften Backup zurückspielen.\n5. Passwörter von einem sauberen Gerät aus ändern.", "Ersatzgerät bereitstellen und Passwörter von einem sauberen Gerät aus ändern."),
        ["t31/usb"] = L("1. Nicht zahlen, den Stick abziehen und beiseitelegen (Beweis).\n2. Eindämmen: Netzwerkkabel ziehen, WLAN aus.\n3. Melden: IT-Sicherheit und Datenschutz informieren.\n4. Erst danach neu aufsetzen und aus einem geprüften Backup wiederherstellen.", "Ersatzgerät bereitstellen. Den Stick nicht an anderen Rechnern ausprobieren."),
        // t30 Beamer
        ["t30/modus"] = L("1. Windows-Taste und P drücken.\n2. „Duplizieren“ wählen.", "Die Präsentation als PDF auf einem USB-Stick mitnehmen und am Raum-PC öffnen."),
        ["t30/kabel"] = L("1. Den Adapter am Laptop fest einstecken.\n2. Win+P: Duplizieren wählen.", "Die Präsentation als PDF auf einem USB-Stick mitnehmen und am Raum-PC öffnen."),
        ["t30/quelle"] = L("1. Am Beamer die Quellentaste drücken.\n2. „HDMI 1“ wählen.", "Die Präsentation als PDF auf einem USB-Stick mitnehmen und am Raum-PC öffnen."),
    };
}
