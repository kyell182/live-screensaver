using LiveSaver.Infrastructure;
using LiveSaver.Settings;

namespace LiveSaver.Plugins.Install;

/// <summary>
/// Tot v1.4 zaten plugins (Tailscale, NetBird, ...) in de app zelf, in de map "widgets" naast LiveSaver.exe.
/// Nu zijn het losse downloads. Plugins die je gebruikte, verhuizen eenmalig naar je eigen pluginmap
/// (met je ingevulde sleutels, die op plugin-id bewaard zijn); daarna verdwijnt de oude map.
/// </summary>
public static class LegacyPluginMigration
{
    private static string LegacyDir => Path.Combine(AppContext.BaseDirectory, "widgets");

    public static void Run()
    {
        if (!Directory.Exists(LegacyDir)) return;

        try
        {
            var used = UsedPluginIds();
            foreach (var folder in Directory.GetDirectories(LegacyDir))
            {
                var id = Path.GetFileName(folder);
                var target = Path.Combine(AppPaths.UserWidgetsDir, id);
                if (!used.Contains(id) || Directory.Exists(target)) continue;

                CopyDirectory(folder, target);
                AppLog.Info($"Plugin '{id}' verhuisd naar {AppPaths.UserWidgetsDir}");
            }
            Directory.Delete(LegacyDir, recursive: true);
        }
        catch (Exception ex)
        {
            AppLog.Error("Oude plugins verhuizen mislukt", ex);
        }
    }

    private static HashSet<string> UsedPluginIds()
    {
        var settings = new SettingsStore().LoadRaw();
        return settings.Widgets.Where(w => w.Enabled).Select(w => w.Id)
            .Concat(settings.PluginSettings.Keys)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);
    }

    private static void CopyDirectory(string source, string target)
    {
        foreach (var file in Directory.GetFiles(source, "*", SearchOption.AllDirectories))
        {
            var destination = Path.Combine(target, Path.GetRelativePath(source, file));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            File.Copy(file, destination, overwrite: true);
        }
    }
}
