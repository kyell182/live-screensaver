using System.Text.Json;
using System.Text.RegularExpressions;
using LiveSaver.Infrastructure;

namespace LiveSaver.Plugins;

/// <summary>
/// Zoekt plugin-widgets: ingebouwd (map "widgets" naast de .scr) en eigen
/// (%AppData%\LiveSaver\widgets). Elke submap met een geldige widget.json is één widget.
/// </summary>
public static partial class PluginCatalog
{
    public const string BuiltInHost = "builtin-widgets.livesaver";
    public const string UserHost = "user-widgets.livesaver";

    private static IReadOnlyList<PluginWidget>? _all;

    public static IReadOnlyList<PluginWidget> All => _all ??= Discover();

    public static PluginWidget? Find(string id) =>
        All.FirstOrDefault(p => string.Equals(p.Id, id, StringComparison.OrdinalIgnoreCase));

    public static PluginWidget? FindBySource(string sourceId) =>
        All.FirstOrDefault(p => p.SourceId == sourceId);

    private static List<PluginWidget> Discover()
    {
        var found = Scan(AppPaths.BuiltInWidgetsDir, BuiltInHost, isBuiltIn: true)
            .Concat(Scan(AppPaths.UserWidgetsDir, UserHost, isBuiltIn: false));

        // Eigen plugins mogen een ingebouwde met dezelfde id vervangen; ingebouwde widgets niet.
        var builtInIds = Widgets.WidgetCatalog.BuiltIn.Select(w => w.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return found
            .Where(p => !builtInIds.Contains(p.Id))
            .GroupBy(p => p.Id, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.OrderBy(p => p.IsBuiltIn).First())
            .ToList();
    }

    private static IEnumerable<PluginWidget> Scan(string root, string host, bool isBuiltIn)
    {
        if (!Directory.Exists(root)) yield break;

        foreach (var folder in Directory.GetDirectories(root).Order())
        {
            if (TryLoad(folder) is { } manifest)
                yield return new PluginWidget(manifest, folder, host, isBuiltIn);
        }
    }

    private static PluginManifest? TryLoad(string folder)
    {
        var file = Path.Combine(folder, "widget.json");
        if (!File.Exists(file)) return null;

        try
        {
            var manifest = JsonSerializer.Deserialize<PluginManifest>(File.ReadAllText(file), JsonDefaults.File);
            if (manifest is null || !ValidId().IsMatch(manifest.Id)) throw new InvalidDataException("ongeldige id");
            if (!File.Exists(Path.Combine(folder, manifest.Script))) throw new FileNotFoundException(manifest.Script);
            return manifest;
        }
        catch (Exception ex)
        {
            AppLog.Error($"Plugin in '{folder}' overgeslagen", ex);
            return null;
        }
    }

    [GeneratedRegex("^[a-z0-9][a-z0-9-]{1,40}$")]
    private static partial Regex ValidId();
}
