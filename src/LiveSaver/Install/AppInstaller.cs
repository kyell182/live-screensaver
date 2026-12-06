using LiveSaver.Infrastructure;

namespace LiveSaver.Install;

/// <summary>
/// Kopieert LiveSaver (programma + thema's) naar %LocalAppData%\Programs\LiveSaver,
/// zodat je de downloadmap mag verwijderen en het op elke pc op dezelfde plek staat.
/// Geen beheerdersrechten nodig.
/// </summary>
public static class AppInstaller
{
    public const string ScrFileName = "LiveSaver.scr";

    public static string InstalledScrPath => Path.Combine(AppPaths.InstallDir, ScrFileName);

    public static bool IsRunningFromInstallDir =>
        string.Equals(Path.GetFullPath(AppContext.BaseDirectory).TrimEnd('\\'),
            Path.GetFullPath(AppPaths.InstallDir).TrimEnd('\\'), StringComparison.OrdinalIgnoreCase);

    /// <summary>Installeert (of werkt bij) en geeft het pad van de geïnstalleerde .scr terug.</summary>
    public static string InstallOrUpdate()
    {
        var exe = Environment.ProcessPath ?? throw new InvalidOperationException("Programmapad onbekend");
        if (IsRunningFromInstallDir) return EnsureScrBeside(exe);

        Directory.CreateDirectory(AppPaths.InstallDir);
        var targetExe = Path.Combine(AppPaths.InstallDir, "LiveSaver.exe");
        File.Copy(exe, targetExe, overwrite: true);
        CopyDirectory(AppPaths.BuiltInThemesDir, Path.Combine(AppPaths.InstallDir, "themes"));
        CopyDirectory(AppPaths.BuiltInWidgetsDir, Path.Combine(AppPaths.InstallDir, "widgets"));

        AppLog.Info($"Geïnstalleerd in {AppPaths.InstallDir}");
        return EnsureScrBeside(targetExe);
    }

    /// <summary>Windows start schermbeveiligingen als .scr; dat is gewoon een kopie van de .exe.</summary>
    private static string EnsureScrBeside(string exePath)
    {
        var scr = Path.Combine(Path.GetDirectoryName(exePath)!, ScrFileName);
        if (!string.Equals(exePath, scr, StringComparison.OrdinalIgnoreCase))
            File.Copy(exePath, scr, overwrite: true);
        return scr;
    }

    private static void CopyDirectory(string source, string target)
    {
        if (!Directory.Exists(source)) return;
        Directory.CreateDirectory(target);

        foreach (var file in Directory.GetFiles(source))
            File.Copy(file, Path.Combine(target, Path.GetFileName(file)), overwrite: true);
        foreach (var dir in Directory.GetDirectories(source))
            CopyDirectory(dir, Path.Combine(target, Path.GetFileName(dir)));
    }
}
