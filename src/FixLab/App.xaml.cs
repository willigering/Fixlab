using System.IO;
using System.Windows;

namespace FixLab;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += (_, a) =>
        {
            a.Handled = true;
            Protokollieren(a.Exception);
            if (!Selbsttest) MessageBox.Show("Es ist ein Fehler aufgetreten:\n" + a.Exception.Message, "FixLab");
        };
        int i = Array.IndexOf(e.Args, "--bildschirmfotos");
        var fenster = new MainWindow();
        MainWindow = fenster;
        if (i >= 0 && i + 1 < e.Args.Length)
        {
            Selbsttest = true;
            fenster.ContentRendered += (_, _) => fenster.Bildschirmfotos(e.Args[i + 1]);
        }
        fenster.Show();
    }

    public static bool Selbsttest { get; private set; }
    public static int Fehlerzahl { get; private set; }

    static void Protokollieren(Exception ex)
    {
        Fehlerzahl++;
        try
        {
            Directory.CreateDirectory(Fortschritt.Ordner);
            File.AppendAllText(Path.Combine(Fortschritt.Ordner, "fehler.log"), $"{DateTime.Now:s} {ex}\n");
        }
        catch (IOException) { }
    }
}
