using System.IO.Compression;
using LiveSaver.Infrastructure;

namespace LiveSaver.Plugins.Install;

/// <summary>
/// Een plugin-zip in de pluginmap wordt bij het opstarten uitgepakt naar een eigen map
/// (vervangt een oudere versie) en daarna verwijderd. Een ongeldige zip krijgt de extensie
/// ".mislukt", zodat je ziet dat er iets mis was en hij niet bij elke start opnieuw geprobeerd wordt.
/// </summary>
public static class PluginZipInstaller
{
    public static void InstallAll(string pluginsDir)
    {
        foreach (var zip in Directory.GetFiles(pluginsDir, "*.zip"))
        {
            try
            {
                var id = Install(zip, pluginsDir);
                File.Delete(zip);
                AppLog.Info($"Plugin '{id}' geïnstalleerd uit {Path.GetFileName(zip)}");
            }
            catch (Exception ex)
            {
                AppLog.Error($"Plugin-zip '{Path.GetFileName(zip)}' kon niet geïnstalleerd worden", ex);
                MarkFailed(zip);
            }
        }
    }

    private static string Install(string zipPath, string pluginsDir)
    {
        using var archive = ZipFile.OpenRead(zipPath);
        var package = PluginPackage.Read(archive);

        var target = Path.Combine(pluginsDir, package.Id);
        var staging = target + ".nieuw";
        if (Directory.Exists(staging)) Directory.Delete(staging, recursive: true);

        try
        {
            package.ExtractTo(staging);
        }
        catch
        {
            Directory.Delete(staging, recursive: true);
            throw;
        }

        if (Directory.Exists(target)) Directory.Delete(target, recursive: true);
        Directory.Move(staging, target);
        return package.Id;
    }

    private static void MarkFailed(string zip)
    {
        try
        {
            File.Move(zip, zip + ".mislukt", overwrite: true);
        }
        catch (IOException)
        {
            // Bv. nog in gebruik door een andere LiveSaver: volgende keer opnieuw.
        }
    }
}
