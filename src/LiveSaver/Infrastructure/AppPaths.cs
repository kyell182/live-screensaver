namespace LiveSaver.Infrastructure;

/// <summary>Alle vaste paden op één plek. Schrijven gebeurt nooit naast de .scr (die kan in een beveiligde map staan).</summary>
public static class AppPaths
{
    public const string AppName = "LiveSaver";

    public static string RoamingDir { get; } = Ensure(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), AppName));

    public static string LocalDir { get; } = Ensure(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), AppName));

    public static string SettingsFile => Path.Combine(RoamingDir, "settings.json");
    public static string LogFile => Path.Combine(LocalDir, "livesaver.log");
    /// <summary>
    /// Map van de webweergave. Het achtergrondproces (snel vergrendelen) gebruikt een eigen map: het draait dagen
    /// en houdt zijn map bezet met de WebView2-versie van toen; een gewone schermbeveiliging na een WebView2-update
    /// kan die map dan niet gebruiken (fout 0x800700AA, "bron is bezet").
    /// </summary>
    public static string WebViewProfile { get; set; } = "WebView2";
    public static string WebViewDataDir => Ensure(Path.Combine(LocalDir, WebViewProfile));
    public static string UserThemesDir => Ensure(Path.Combine(RoamingDir, "themes"));
    public static string BuiltInThemesDir => Path.Combine(AppContext.BaseDirectory, "themes");
    public static string UserWidgetsDir => Ensure(Path.Combine(RoamingDir, "widgets"));

    public static string InstallDir => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Programs", AppName);

    private static string Ensure(string dir)
    {
        Directory.CreateDirectory(dir);
        return dir;
    }
}
