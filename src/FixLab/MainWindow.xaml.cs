using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using FixLab.Engine;
using GeringDigital.Chiquita;

namespace FixLab;

public partial class MainWindow : Window
{
    readonly Random zufall = new();
    readonly Fortschritt fortschritt = Fortschritt.Laden();
    readonly List<string> verlauf = new();
    int verlaufPos;
    Sitzung sitzung;
    Teil gewaehlt;
    bool laeuft;
    int lauf;   // zählt Ticketwechsel, damit alte Terminalausgaben abbrechen

    public MainWindow()
    {
        InitializeComponent();
        Eingabe.PreviewKeyDown += Eingabe_Taste;
        ChiquitaChat.Anbinden(TerminalKarte, () => new ChiquitaKontext("FixLab", "", Ausgabe.Text,
            $"Simulierte Störung. Ticket: {sitzung.Ticket.Titel}. {sitzung.Ticket.Text}\nMonitor: {sitzung.Zustand.Bildschirm()}\n"
            + string.Join("\n", sitzung.Protokoll)));
        Starten(Tickets.Alle[0]);
    }

    Brush B(string name) => (Brush)FindResource(name);

    void Starten(Ticket t, string nicht = null)
    {
        sitzung = Sitzung.Zufaellig(t, zufall, nicht);
        Zuruecksetzen();
    }

    void Zuruecksetzen()
    {
        lauf++;
        laeuft = false;
        gewaehlt = null;
        var t = sitzung.Ticket;
        TicketKopf.Text = $"TICKET {t.Id[1..]} · {t.Stufe.ToUpperInvariant()} · {t.Melder}";
        TicketTitel.Text = t.Titel;
        TicketText.Text = t.Text;
        TicketZiel.Text = "Ziel: " + t.Ziel;
        Detail.Visibility = Visibility.Collapsed;
        Ausgabe.Clear();
        Eingabe.Clear();
        Status.Foreground = B("TextMittel");
        Status.Text = "Prüfe zuerst, repariere dann. Klick auf ein Teil oder nutze das Terminal.";
        Mitte.ScrollToTop();
        ListeZeichnen();
        TeileZeichnen();
        Anzeigen();
    }

    void ListeZeichnen()
    {
        TicketListe.Children.Clear();
        foreach (var t in Tickets.Alle)
        {
            int punkte = fortschritt.Beste.GetValueOrDefault(t.Id, -1);
            string sterne = punkte < 0 ? "☆☆☆" : punkte >= 90 ? "★★★" : punkte >= 70 ? "★★☆" : "★☆☆";
            var inhalt = new StackPanel();
            inhalt.Children.Add(new TextBlock { Text = t.Titel, TextWrapping = TextWrapping.Wrap });
            inhalt.Children.Add(new TextBlock { Text = $"{sterne}  {t.Stufe}", FontSize = 10.5, Foreground = B(punkte < 0 ? "TextGedimmt" : "Akzent"), Margin = new Thickness(0, 2, 0, 0) });
            var k = new Button { Style = (Style)FindResource("Knopf"), Content = inhalt, Margin = new Thickness(0, 0, 0, 6), HorizontalContentAlignment = HorizontalAlignment.Left };
            if (t == sitzung.Ticket) { k.BorderBrush = B("Akzent"); k.Background = B("AkzentHintergrund"); }
            var ticket = t;
            k.Click += (_, _) => Starten(ticket);
            TicketListe.Children.Add(k);
        }
        Gesamtstand.Text = $"{fortschritt.Beste.Count} von {Tickets.Alle.Count} Tickets gelöst";
    }

    void TeileZeichnen()
    {
        Teileflaeche.Children.Clear();
        foreach (var teil in Teile.Alle)
        {
            var inhalt = new StackPanel();
            inhalt.Children.Add(new TextBlock { Text = teil.Bereich.ToUpperInvariant(), FontSize = 9.5, Foreground = B("TextGedimmt") });
            inhalt.Children.Add(new TextBlock { Text = teil.Name, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 3, 0, 0) });
            var k = new Button { Style = (Style)FindResource("Knopf"), Content = inhalt, Width = 158, Height = 62, HorizontalContentAlignment = HorizontalAlignment.Left };
            if (teil == gewaehlt) { k.BorderBrush = B("Akzent"); k.Background = B("AkzentHintergrund"); }
            var t = teil;
            k.Click += (_, _) => Waehlen(t);
            Teileflaeche.Children.Add(k);
        }
    }

    void Anzeigen()
    {
        var z = sitzung.Zustand;
        Monitorbild.Text = z.Bildschirm();
        Wahrnehmung.Text = z.Wahrnehmung();
        Prompt.Text = z.Windows ? Terminal.Prompt : "(kein Windows)";
        Eingabe.IsEnabled = z.Windows && !laeuft;
    }

    void Waehlen(Teil teil)
    {
        gewaehlt = teil;
        TeileZeichnen();
        Detail.Visibility = Visibility.Visible;
        DetailName.Text = teil.Name;
        DetailText.Text = "";
        DetailAktionen.Children.Clear();
        var pruefen = new Button { Style = (Style)FindResource("AkzentKnopf"), Content = teil.Pruefen };
        pruefen.Click += (_, _) => { DetailText.Foreground = B("TextHell"); DetailText.Text = sitzung.Pruefen(teil); };
        DetailAktionen.Children.Add(pruefen);
        foreach (var aktion in teil.Aktionen)
        {
            var k = new Button { Style = (Style)FindResource("Knopf"), Content = aktion.Kosten > 0 ? $"{aktion.Text} ({aktion.Kosten} €)" : aktion.Text };
            var a = aktion;
            k.Click += (_, _) =>
            {
                DetailText.Foreground = B("Gruen");
                DetailText.Text = sitzung.Ausfuehren(a);
                Anzeigen();
            };
            DetailAktionen.Children.Add(k);
        }
        Dispatcher.BeginInvoke(() => Detail.BringIntoView());
    }

    async void Eingabe_Taste(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Up || e.Key == Key.Down)
        {
            if (verlauf.Count == 0) return;
            verlaufPos = Math.Clamp(verlaufPos + (e.Key == Key.Up ? -1 : 1), 0, verlauf.Count);
            Eingabe.Text = verlaufPos < verlauf.Count ? verlauf[verlaufPos] : "";
            Eingabe.CaretIndex = Eingabe.Text.Length;
            e.Handled = true;
        }
        else if (e.Key == Key.Tab && Eingabe.Text.Length > 0)
        {
            var treffer = Terminal.Befehle.FirstOrDefault(b => b.StartsWith(Eingabe.Text, StringComparison.OrdinalIgnoreCase));
            if (treffer != null) { Eingabe.Text = treffer; Eingabe.CaretIndex = treffer.Length; }
            e.Handled = true;
        }
        else if (e.Key == Key.Enter && !laeuft)
        {
            e.Handled = true;
            var befehl = Eingabe.Text.Trim();
            Eingabe.Clear();
            if (befehl.Length > 0) { verlauf.Add(befehl); verlaufPos = verlauf.Count; }
            await Befehl(befehl, true);
        }
    }

    async Task Befehl(string befehl, bool mitPausen)
    {
        if (befehl.Equals("cls", StringComparison.OrdinalIgnoreCase) || befehl.Equals("clear", StringComparison.OrdinalIgnoreCase)) { Ausgabe.Clear(); return; }
        int dieser = lauf;
        Schreiben(Terminal.Prompt + " " + befehl);
        var zeilen = Terminal.Ausfuehren(sitzung, befehl);
        laeuft = true;
        Anzeigen();
        foreach (var zeile in zeilen)
        {
            if (mitPausen) await Task.Delay(zeile.Pause);
            if (dieser != lauf) return;
            Schreiben(zeile.Text);
        }
        Schreiben("");
        laeuft = false;
        Anzeigen();
        if (mitPausen) Eingabe.Focus();
    }

    void Schreiben(string zeile)
    {
        Ausgabe.AppendText(zeile + "\n");
        Ausgabe.ScrollToEnd();
    }

    void Hinweis_Click(object sender, RoutedEventArgs e)
    {
        Status.Foreground = B("Gelb");
        Status.Text = "Hinweis: " + sitzung.Hinweis();
    }

    void Neu_Click(object sender, RoutedEventArgs e) => Starten(sitzung.Ticket, sitzung.Ursache.Id);

    void Abschliessen_Click(object sender, RoutedEventArgs e)
    {
        if (!sitzung.Ticket.Behoben(sitzung.Zustand))
        {
            Status.Foreground = B("Gelb");
            Status.Text = "Der Test schlägt noch fehl. " + sitzung.Ticket.Ziel;
            return;
        }
        var (fenster, auswahl, melden) = Abschlussfenster();
        melden.Click += (_, _) => { if (auswahl.SelectedItem != null) fenster.DialogResult = true; };
        if (fenster.ShowDialog() != true) return;
        var ergebnis = sitzung.Abschliessen(sitzung.Ticket.Ursachen[auswahl.SelectedIndex].Id);
        fortschritt.Merken(sitzung.Ticket.Id, ergebnis.Punkte);
        ListeZeichnen();
        Status.Foreground = B("Gruen");
        Status.Text = $"{new string('★', ergebnis.Sterne)}{new string('☆', 3 - ergebnis.Sterne)}  {ergebnis.Punkte} Punkte. " + ergebnis.Text.Replace("\n", " ");
    }

    (Window, ListBox, Button) Abschlussfenster()
    {
        var fenster = new Window
        {
            Title = "Ticket dokumentieren", Owner = this, Width = 460, SizeToContent = SizeToContent.Height, ResizeMode = ResizeMode.NoResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner, Background = B("Panel"), Foreground = B("TextHell"),
            FontFamily = FontFamily, ShowInTaskbar = false
        };
        var inhalt = new StackPanel { Margin = new Thickness(18) };
        inhalt.Children.Add(new TextBlock { Text = "Der Test ist bestanden. Was war die Ursache?", TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 10) });
        var auswahl = new ListBox { Background = B("Karte"), Foreground = B("TextHell"), BorderBrush = B("Rand"), Margin = new Thickness(0, 0, 0, 12) };
        foreach (var u in sitzung.Ticket.Ursachen) auswahl.Items.Add(u.Name);
        inhalt.Children.Add(auswahl);
        var melden = new Button { Style = (Style)FindResource("AkzentKnopf"), Content = "Dokumentieren", HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0), IsDefault = true };
        inhalt.Children.Add(melden);
        fenster.Content = inhalt;
        return (fenster, auswahl, melden);
    }

    /// <summary>Selbsttest: spielt ein paar Zustände durch und speichert Bilder davon.</summary>
    public async void Bildschirmfotos(string ordner)
    {
        var bericht = new List<string>();
        int code = 1;
        try
        {
            Directory.CreateDirectory(ordner);
            async Task Foto(string name)
            {
                await Dispatcher.InvokeAsync(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
                var wurzel = (FrameworkElement)Content;
                var bild = new RenderTargetBitmap((int)wurzel.ActualWidth, (int)wurzel.ActualHeight, 96, 96, PixelFormats.Pbgra32);
                bild.Render(wurzel);
                var png = new PngBitmapEncoder();
                png.Frames.Add(BitmapFrame.Create(bild));
                using var datei = File.Create(Path.Combine(ordner, name + ".png"));
                png.Save(datei);
                bericht.Add("Foto " + name);
            }
            await Foto("1-start");
            Waehlen(Teile.Finden("netzteil"));
            DetailText.Text = sitzung.Pruefen(gewaehlt);
            await Foto("2-pruefen");
            sitzung = new Sitzung(Tickets.Alle[3], 0);
            Zuruecksetzen();
            foreach (var b in new[] { "ipconfig /all", "ping 8.8.8.8", "ping google.de", "nslookup google.de" }) await Befehl(b, false);
            await Foto("3-terminal");
            foreach (var t in Tickets.Alle)
                for (int i = 0; i < t.Ursachen.Count; i++)
                {
                    sitzung = new Sitzung(t, i);
                    Zuruecksetzen();
                    foreach (var teil in Teile.Alle) { Waehlen(teil); sitzung.Pruefen(teil); }
                    foreach (var id in sitzung.Ursache.Loesung) sitzung.Ausfuehren(Teile.Aktion(id));
                    Anzeigen();
                    if (!sitzung.Abschliessen(sitzung.Ursache.Id).Behoben) throw new InvalidOperationException(t.Id + "/" + t.Ursachen[i].Id);
                }
            bericht.Add("Alle Tickets gelöst");
            fortschritt.Merken("t1", 100);
            ListeZeichnen();
            await Foto("4-sterne");
            var (fenster, _, _) = Abschlussfenster();
            fenster.Show();
            fenster.Close();
            code = App.Fehlerzahl == 0 ? 0 : 1;
        }
        catch (Exception ex) { bericht.Add("FEHLER " + ex); }
        File.WriteAllLines(Path.Combine(ordner, "selbsttest.txt"), bericht);
        Application.Current.Shutdown(code);
    }
}
