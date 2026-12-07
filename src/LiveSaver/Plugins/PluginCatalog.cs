using System.Text.Json;
using System.Text.RegularExpressions;
using LiveSaver.Infrastructure;
using LiveSaver.Plugins.Install;

namespace LiveSaver.Plugins;

/// <summary>
/// Zoekt plugin-widgets in %AppData%\LiveSaver\widgets. Elke submap met een geldige widget.json is
/// één widget; zips in die map worden eerst uitgepakt. Plugins zitten niet meer in de app zelf,
/// je downloadt ze los (map plugins/ in de repo, of plugin-*.zip bij elke release).
/// </summary>
public static partial class PluginCatalog
{
    public const string UserHost = "user-widgets.livesaver";

    private static IReadOnlyList<PluginWidget>? _all;

    public static IReadOnlyList<PluginWidget> All => _all ??= Discover();

    public static PluginWidget? Find(string id) =>
        All.FirstOrDefault(p => string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase));

    public static PluginWidget? FindBySource(string sourceId) =>
        All.FirstOrDefault(p => p.SourceId == sourceId);

    private static List<PluginWidget> Discover()
    {
        LegacyPluginMigration.Run();
        PluginZipInstaller.InstallAll(AppPaths.UserWidgetsDir);

        // Een plugin mag geen ingebouwde widget vervangen.
        var builtInIds = Widgets.WidgetCatalog.BuiltIn.Select(w => w.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return Scan(AppPaths.UserWidgetsDir, UserHost)
            .Where(p => !builtInIds.Contains(p.Id))
            .GroupBy(p => p.Id, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .ToList();
    }

    private static IEnumerable<PluginWidget> Scan(string root, string host)
    {
        if (!Directory.Exists(root)) yield break;

        foreach (var folder in Directory.GetDirectories(root).Order())
        {
            if (TryLoad(folder) is { } manifest)
                yield return new PluginWidget(manifest, folder, host);
        }
    }

    private static PluginManifest? TryLoad(string folder)
    {
        var file = Path.Combine(folder, "widget.json");
        if (!File.Exists(file)) return null;

        try
        {
            var manifest = JsonSerializer.Deserialize<PluginManifest>(File.ReadAllText(file), JsonDefaults.File);
            if (manifest is null || !IsValidId(manifest.Id)) throw new InvalidDataException("ongeldige id");
            if (manifest.AllScripts.FirstOrDefault(s => !File.Exists(Path.Combine(folder, s))) is { } missing)
                throw new FileNotFoundException(missing);
            return manifest;
        }
        catch (Exception ex)
        {
            AppLog.Error($"Plugin in '{folder}' overgeslagen", ex);
            return null;
        }
    }

    public static bool IsValidId(string id) => ValidId().IsMatch(id);

    [GeneratedRegex("^[a-z0-9][a-z0-9-]{1,40}$")]
    private static partial Regex ValidId();
}
