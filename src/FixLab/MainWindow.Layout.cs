using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using FixLab.Engine;

namespace FixLab;

public partial class MainWindow
{
    Layout layout = new();

    static string LayoutDatei => Path.Combine(Fortschritt.Ordner, "layout.json");

    void LayoutLaden()
    {
        try { layout = Layout.AusJson(File.Exists(LayoutDatei) ? File.ReadAllText(LayoutDatei) : null); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { layout = new Layout(); }
        LayoutAnwenden();
        SizeChanged += (_, _) => LayoutAnwenden();
    }

    void LayoutSpeichern()
    {
        try
        {
            Directory.CreateDirectory(Fortschritt.Ordner);
            File.WriteAllText(LayoutDatei, layout.ZuJson());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException) { }
    }

    /// <summary>Überträgt das Layout auf die Spalten. Ist das Fenster zu schmal, bekommt die Werkbank Vorrang (Seitenbereiche werden schmaler, nie überlappend).</summary>
    void LayoutAnwenden()
    {
        double verfuegbar = Math.Max(0, Koerper.ActualWidth > 0 ? Koerper.ActualWidth - 20 : ActualWidth - 40);
        double mitte = 320;
        double auftrag = layout.AuftragZu ? 0 : layout.Auftrag;
        double werkzeuge = layout.WerkzeugeZu ? 0 : layout.Werkzeuge;
        double teiler = (layout.AuftragZu ? 0 : 8) + (layout.WerkzeugeZu ? 0 : 8);
        double ueber = auftrag + werkzeuge + teiler + mitte - verfuegbar;
        if (verfuegbar > 0 && ueber > 0)
        {
            // gleichmäßig kürzen, aber nicht unter 180 Pixel
            int offen = (auftrag > 0 ? 1 : 0) + (werkzeuge > 0 ? 1 : 0);
            if (offen > 0)
            {
                var kuerzung = ueber / offen;
                if (auftrag > 0) auftrag = Math.Max(180, auftrag - kuerzung);
                if (werkzeuge > 0) werkzeuge = Math.Max(180, werkzeuge - kuerzung);
            }
        }
        SpalteAuftrag.Width = new GridLength(auftrag);
        SpalteWerkzeuge.Width = new GridLength(werkzeuge);
        SpalteTeiler1.Width = new GridLength(layout.AuftragZu ? 0 : 8);
        SpalteTeiler2.Width = new GridLength(layout.WerkzeugeZu ? 0 : 8);
        AuftragBereich.Visibility = layout.AuftragZu ? Visibility.Collapsed : Visibility.Visible;
        WerkzeugeBereich.Visibility = layout.WerkzeugeZu ? Visibility.Collapsed : Visibility.Visible;
        Teiler1.Visibility = layout.AuftragZu ? Visibility.Collapsed : Visibility.Visible;
        Teiler2.Visibility = layout.WerkzeugeZu ? Visibility.Collapsed : Visibility.Visible;
    }

    void Teiler_Fertig(object sender, System.Windows.Controls.Primitives.DragCompletedEventArgs e)
    {
        if (!layout.AuftragZu) layout.Auftrag = Layout.Begrenzen(SpalteAuftrag.ActualWidth, Layout.AuftragStandard);
        if (!layout.WerkzeugeZu) layout.Werkzeuge = Layout.Begrenzen(SpalteWerkzeuge.ActualWidth, Layout.WerkzeugeStandard);
        LayoutAnwenden();
        LayoutSpeichern();
    }

    void LayoutAendern(Action aktion) { aktion(); LayoutAnwenden(); LayoutSpeichern(); }

    void AuftragUm_Click(object s, RoutedEventArgs e) => LayoutAendern(() => layout.AuftragZu = !layout.AuftragZu);
    void WerkzeugeUm_Click(object s, RoutedEventArgs e) => LayoutAendern(() => layout.WerkzeugeZu = !layout.WerkzeugeZu);
    void Fokus_Click(object s, RoutedEventArgs e) => LayoutAendern(layout.FokusUmschalten);
    void LayoutReset_Click(object s, RoutedEventArgs e) => LayoutAendern(layout.Zuruecksetzen);

    /// <summary>Strg+1 Auftrag, Strg+2 Werkzeuge, Strg+3 Fokus, Strg+0 zurücksetzen.</summary>
    bool LayoutTaste(KeyEventArgs e)
    {
        if ((Keyboard.Modifiers & ModifierKeys.Control) == 0) return false;
        switch (e.Key)
        {
            case Key.D1: case Key.NumPad1: AuftragUm_Click(null, null); return true;
            case Key.D2: case Key.NumPad2: WerkzeugeUm_Click(null, null); return true;
            case Key.D3: case Key.NumPad3: Fokus_Click(null, null); return true;
            case Key.D0: case Key.NumPad0: LayoutReset_Click(null, null); return true;
        }
        return false;
    }
}
