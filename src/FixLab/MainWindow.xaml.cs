using System.IO;
using System.Windows;
using System.Windows.Automation;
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
    int minuten, befehle;
    readonly HashSet<string> geprueft = new(), verdacht = new(), bearbeitet = new();
    static readonly string[] Schritte = { "1 Problem erfassen", "2 Ursache vermuten", "3 Testen", "4 Plan", "5 Beheben", "6 Prüfen und notieren" };

    public MainWindow()
    {
        InitializeComponent();
        Eingabe.PreviewKeyDown += Eingabe_Taste;
        PreviewKeyDown += Fenster_Taste;
        Loaded += (_, _) => LayoutLaden();
        ChiquitaChat.Anbinden(TerminalKarte, () => new ChiquitaKontext("FixLab", "", Ausgabe.Text,
            $"Simulierte Störung. Ticket: {sitzung.Ticket.Titel}. {sitzung.Ticket.Text}\nMonitor: {sitzung.Zustand.Bildschirm()}\n"
            + string.Join("\n", sitzung.Protokoll)));
        Starten(Tickets.Alle[0]);
        var speicher = Fortschritt.StartHinweis;
        if (speicher != null)
        {
            Status.Foreground = B("Gelb");
            Status.Text = speicher;
        }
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
        minuten = 0; befehle = 0;
        geprueft.Clear(); verdacht.Clear(); bearbeitet.Clear();
        BefundListe.Children.Clear();
        DetailName.Text = "Noch kein Teil gewählt";
        DetailAktionen.Children.Clear();
        DetailText.Text = "";
        TicketKopf.Text = $"AUFTRAG {t.Id[1..]} · {t.Stufe.ToUpperInvariant()}{(t.Dringend ? " · DRINGEND" : "")} · {t.Melder}";
        TicketTitel.Text = t.Titel;
        TicketText.Text = t.Text;
        TicketZiel.Text = "Ziel: " + t.Ziel;
        Ausgabe.Clear();
        Eingabe.Clear();
        Status.Foreground = B("TextMittel");
        Status.Text = "Prüfe zuerst, repariere dann. Wähle ein Teil in der Werkbank. Das Terminal öffnest du mit Strg+T.";
        Mitte.ScrollToTop();
        ListeZeichnen();
        TeileZeichnen();
        Anzeigen();
    }

    void ListeZeichnen()
    {
        Gesamtstand.Text = $"{fortschritt.Beste.Count} von {Tickets.Alle.Count} gelöst";
        AuftraegeKnopf.Content = $"Auftrag {Array.IndexOf(Tickets.Alle.ToArray(), sitzung.Ticket) + 1} von {Tickets.Alle.Count} ▾";
    }

    void Auftraege_Click(object sender, RoutedEventArgs e)
    {
        var menue = new ContextMenu { PlacementTarget = AuftraegeKnopf, Placement = System.Windows.Controls.Primitives.PlacementMode.Bottom, MinWidth = 320 };
        foreach (var t in Tickets.Alle)
        {
            int punkte = fortschritt.Beste.GetValueOrDefault(t.Id, -1);
            string sterne = punkte < 0 ? "☆☆☆" : punkte >= 90 ? "★★★" : punkte >= 70 ? "★★☆" : "★☆☆";
            var eintrag = new MenuItem { Header = $"{sterne}  {t.Titel}  ·  {t.Stufe}", IsChecked = t == sitzung.Ticket };
            var ticket = t;
            eintrag.Click += (_, _) => Starten(ticket);
            menue.Items.Add(eintrag);
        }
        menue.IsOpen = true;
    }

    string Zustandsname(Teil t) => bearbeitet.Contains(t.Id) ? "✓ bearbeitet" : verdacht.Contains(t.Id) ? "! Verdacht" : geprueft.Contains(t.Id) ? "✓ geprüft" : "ungeprüft";
    Brush Zustandsfarbe(Teil t) => B(bearbeitet.Contains(t.Id) ? "Gruen" : verdacht.Contains(t.Id) ? "Gelb" : geprueft.Contains(t.Id) ? "Akzent" : "TextGedimmt");

    void TeileZeichnen()
    {
        Teileflaeche.Children.Clear();
        foreach (var gruppe in Teile.Alle.GroupBy(t => t.Bereich))
        {
            Teileflaeche.Children.Add(new TextBlock { Text = gruppe.Key.ToUpperInvariant(), Foreground = B("TextGedimmt"), FontSize = 11, Margin = new Thickness(0, 14, 0, 6) });
            var reihe = new WrapPanel();
            foreach (var teil in gruppe)
            {
                var inhalt = new StackPanel();
                inhalt.Children.Add(new TextBlock { Text = teil.Name, TextWrapping = TextWrapping.Wrap, FontWeight = FontWeights.SemiBold });
                inhalt.Children.Add(new TextBlock { Text = Zustandsname(teil), FontSize = 11, Foreground = Zustandsfarbe(teil), Margin = new Thickness(0, 4, 0, 0) });
                var k = new Button { Style = (Style)FindResource("Knopf"), Content = inhalt, Width = 168, Height = 60, HorizontalContentAlignment = HorizontalAlignment.Left, Background = B("Panel") };
                k.BorderBrush = Zustandsfarbe(teil);
                if (teil == gewaehlt) { k.Background = B("AkzentHintergrund"); k.BorderThickness = new Thickness(2); }
                var t = teil;
                k.Click += (_, _) => Waehlen(t);
                reihe.Children.Add(k);
            }
            Teileflaeche.Children.Add(reihe);
        }
    }

    void ZeichneAblauf()
    {
        var z = sitzung.Zustand;
        int aktiv = sitzung.Ticket.Behoben(z) ? 5 : bearbeitet.Count > 0 ? 4 : verdacht.Count > 0 ? 2 : geprueft.Count + befehle > 0 ? 1 : 0;
        Ablauf.Children.Clear();
        for (int i = 0; i < Schritte.Length; i++)
        {
            bool jetzt = i == aktiv, erledigt = i < aktiv;
            Ablauf.Children.Add(new Border
            {
                Margin = new Thickness(0, 0, 6, 0), Padding = new Thickness(11, 5, 11, 5), BorderThickness = new Thickness(1),
                BorderBrush = B(jetzt ? "Akzent" : "Rand"), Background = jetzt ? B("AkzentHintergrund") : Brushes.Transparent,
                Child = new TextBlock { Text = (erledigt ? "✓ " : "") + Schritte[i], FontSize = 11.5, FontWeight = jetzt ? FontWeights.Bold : FontWeights.Normal,
                    Foreground = B(jetzt ? "Akzent" : erledigt ? "Gruen" : "TextGedimmt") }
            });
        }
        Zaehler.Text = $"Zeit: {minuten} min    Kosten: {sitzung.Kosten} €    Tests: {sitzung.Pruefungen}";
        VerdachtText.Inlines.Clear();
        VerdachtText.Inlines.Add("Dein Verdacht: ");
        VerdachtText.Inlines.Add(new System.Windows.Documents.Run(verdacht.Count == 0 ? "noch keiner. Markiere ein Teil als Verdacht." : string.Join(", ", verdacht.Select(id => Teile.Finden(id).Name))) { Foreground = B("TextHell"), FontWeight = FontWeights.SemiBold });
    }

    void Befund(string kopf, string text, string farbe)
    {
        var eintrag = new Border { Padding = new Thickness(12, 8, 12, 8), BorderBrush = B("Rand"), BorderThickness = new Thickness(0, 0, 0, 1) };
        var inhalt = new StackPanel();
        inhalt.Children.Add(new TextBlock { Text = kopf, Foreground = B(farbe), FontWeight = FontWeights.SemiBold, FontSize = 11.5, TextWrapping = TextWrapping.Wrap });
        inhalt.Children.Add(new TextBlock { Text = text, Margin = new Thickness(0, 2, 0, 0), TextWrapping = TextWrapping.Wrap });
        eintrag.Child = inhalt;
        BefundListe.Children.Add(eintrag);
        BefundScroll.ScrollToEnd();
    }

    void Anzeigen()
    {
        var z = sitzung.Zustand;
        Monitorbild.Text = z.Bildschirm();
        Wahrnehmung.Text = z.Wahrnehmung();
        Prompt.Text = z.Windows ? Terminal.Prompt : "(kein Windows)";
        Eingabe.IsEnabled = z.Windows && !laeuft;
        ZeichneAblauf();
    }

    void Waehlen(Teil teil)
    {
        gewaehlt = teil;
        TeileZeichnen();
        DetailName.Text = teil.Name;
        DetailText.Text = "";
        DetailAktionen.Children.Clear();
        Button Werkzeug(string titel, string kosten, bool akzent)
        {
            var zeile = new DockPanel();
            var rechts = new TextBlock { Text = kosten, Foreground = B(akzent ? "AkzentText" : "Akzent"), FontSize = 11.5, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(12, 0, 0, 0) };
            DockPanel.SetDock(rechts, Dock.Right);
            zeile.Children.Add(rechts);
            zeile.Children.Add(new TextBlock { Text = titel, TextWrapping = TextWrapping.Wrap });
            return new Button { Style = (Style)FindResource(akzent ? "AkzentKnopf" : "Knopf"), Content = zeile, Margin = new Thickness(0, 0, 0, 6), HorizontalContentAlignment = HorizontalAlignment.Stretch };
        }
        var pruefen = Werkzeug(teil.Pruefen, "2 min", true);
        pruefen.Click += (_, _) =>
        {
            minuten += 2;
            var befund = sitzung.Pruefen(teil);
            geprueft.Add(teil.Id);
            DetailText.Foreground = B("TextHell");
            DetailText.Text = befund;
            Befund($"{teil.Name} · {teil.Pruefen} · 2 min", befund, "Akzent");
            TeileZeichnen();
            Anzeigen();
        };
        DetailAktionen.Children.Add(pruefen);
        foreach (var aktion in teil.Aktionen)
        {
            var a = aktion;
            var k = Werkzeug(aktion.Text, aktion.Kosten > 0 ? $"{aktion.Kosten} €" : "3 min", false);
            k.Click += (_, _) =>
            {
                minuten += 3;
                var meldung = sitzung.Ausfuehren(a);
                if (meldung != "Dafür muss Windows laufen.") bearbeitet.Add(teil.Id);
                DetailText.Foreground = B("Gruen");
                DetailText.Text = meldung;
                Befund($"Gemacht: {a.Text}", meldung, "Gruen");
                TeileZeichnen();
                Anzeigen();
            };
            DetailAktionen.Children.Add(k);
        }
        var markieren = new Button { Style = (Style)FindResource("Knopf"), Margin = new Thickness(0, 6, 0, 0), HorizontalContentAlignment = HorizontalAlignment.Left,
            Content = verdacht.Contains(teil.Id) ? "Verdacht zurücknehmen" : "Als Verdacht markieren" };
        markieren.Click += (_, _) =>
        {
            if (!verdacht.Remove(teil.Id)) verdacht.Add(teil.Id);
            Waehlen(teil);
            Anzeigen();
        };
        DetailAktionen.Children.Add(markieren);
        ZeichneAblauf();
    }

    // ---- Terminal nur bei Bedarf ----
    void TerminalUm_Click(object sender, RoutedEventArgs e) => TerminalUmschalten();
    void TerminalZu_Click(object sender, RoutedEventArgs e) => TerminalUmschalten(false);

    void TerminalUmschalten(bool? offen = null)
    {
        bool neu = offen ?? TerminalKarte.Visibility != Visibility.Visible;
        TerminalKarte.Visibility = neu ? Visibility.Visible : Visibility.Collapsed;
        if (neu) Dispatcher.BeginInvoke(() => { if (Eingabe.IsEnabled) Eingabe.Focus(); else TerminalKarte.Focus(); }, System.Windows.Threading.DispatcherPriority.Input);
    }

    void Fenster_Taste(object sender, KeyEventArgs e)
    {
        if (LayoutTaste(e)) { e.Handled = true; return; }
        if (e.Key == Key.T && (Keyboard.Modifiers & ModifierKeys.Control) != 0) { TerminalUmschalten(); e.Handled = true; }
        else if (e.Key == Key.Escape && TerminalKarte.Visibility == Visibility.Visible) { TerminalUmschalten(false); e.Handled = true; }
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
        minuten += 1; befehle++;
        Befund("Terminal · 1 min", befehl, "TextMittel");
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
        var bewertet = sitzung.Ticket.Bewertet;
        melden.Click += (_, _) =>
        {
            if (auswahl.SelectedItem == null) return;
            if (bewertet && (befundAuswahl?.SelectedItem == null)) return;
            fenster.DialogResult = true;
        };
        if (fenster.ShowDialog() != true) return;
        var ergebnis = sitzung.Abschliessen(sitzung.Ticket.Ursachen[auswahl.SelectedIndex].Id,
            befundAuswahl?.SelectedItem as string, begruendungFeld?.Text);
        fortschritt.Merken(sitzung.Ticket.Id, ergebnis.Punkte);
        ListeZeichnen();
        Status.Foreground = B("Gruen");
        Status.Text = $"{new string('★', ergebnis.Sterne)}{new string('☆', 3 - ergebnis.Sterne)}  {ergebnis.Punkte} Punkte. Auswertung mit Anleitung und Workaround ist geöffnet.";
        if (Fortschritt.LetzterFehler != null)
        {
            Status.Foreground = B("Gelb");
            Status.Text = Fortschritt.LetzterFehler;
        }
        AuswertungZeigen(ergebnis);
    }

    /// <summary>Auswertung nach dem Dokumentieren: Bewertung, Workaround für dringende Fälle und die Lösungsanleitung.</summary>
    void AuswertungZeigen(Ergebnis ergebnis)
    {
        var fenster = new Window
        {
            Title = "Auswertung", Owner = this, Width = 560, Height = 620, MinHeight = 360, ResizeMode = ResizeMode.CanResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner, Background = B("Panel"), Foreground = B("TextHell"),
            FontFamily = FontFamily, ShowInTaskbar = false
        };
        var raster = new Grid { Margin = new Thickness(18) };
        raster.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        raster.RowDefinitions.Add(new RowDefinition());
        raster.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        raster.Children.Add(new TextBlock
        {
            Text = $"{new string('★', ergebnis.Sterne)}{new string('☆', 3 - ergebnis.Sterne)}   {ergebnis.Punkte} Punkte", FontSize = 20, FontWeight = FontWeights.Bold,
            Foreground = B("Gruen"), Margin = new Thickness(0, 0, 0, 12)
        });
        var text = new TextBlock { Text = ergebnis.Text, TextWrapping = TextWrapping.Wrap, FontSize = 13, LineHeight = 20 };
        var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = text };
        Grid.SetRow(scroll, 1);
        raster.Children.Add(scroll);
        var ok = new Button { Style = (Style)FindResource("AkzentKnopf"), Content = "Schließen", HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(0, 12, 0, 0), IsDefault = true, IsCancel = true };
        ok.Click += (_, _) => fenster.Close();
        Grid.SetRow(ok, 2);
        raster.Children.Add(ok);
        fenster.Content = raster;
        fenster.ShowDialog();
    }

    ListBox befundAuswahl;
    TextBox begruendungFeld;

    (Window, ListBox, Button) Abschlussfenster()
    {
        befundAuswahl = null;
        begruendungFeld = null;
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
        if (sitzung.Ticket.Bewertet)
        {
            inhalt.Children.Add(new TextBlock { Text = "Welcher Befund belegt die Ursache?", TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 6) });
            befundAuswahl = new ListBox { Background = B("Karte"), Foreground = B("TextHell"), BorderBrush = B("Rand"), Margin = new Thickness(0, 0, 0, 12) };
            foreach (var b in sitzung.BefundOptionen.OrderBy(_ => zufall.Next())) befundAuswahl.Items.Add(b);
            inhalt.Children.Add(befundAuswahl);
            inhalt.Children.Add(new TextBlock { Text = "Begründe kurz: Warum belegt dieser Befund die Ursache?", TextWrapping = TextWrapping.Wrap, Margin = new Thickness(0, 0, 0, 6) });
            begruendungFeld = new TextBox { Height = 60, TextWrapping = TextWrapping.Wrap, AcceptsReturn = true, Background = B("Karte"), Foreground = B("TextHell"), BorderBrush = B("Rand"), Margin = new Thickness(0, 0, 0, 12) };
            AutomationProperties.SetName(begruendungFeld, "Begründung der Ursache");
            inhalt.Children.Add(begruendungFeld);
        }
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
            Waehlen(Teile.Finden("router"));
            verdacht.Add("router");
            Waehlen(Teile.Finden("router"));
            await Foto("2b-verdacht");
            TerminalUmschalten(true);
            foreach (var b in new[] { "ipconfig /all", "ping 8.8.8.8", "ping google.de", "nslookup google.de" }) await Befehl(b, false);
            await Foto("3-terminal");
            TerminalUmschalten(false);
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
