using System.Text.Json;
using LiveSaver.Infrastructure;

namespace LiveSaver.Web;

/// <summary>
/// Zoekt thema's: ingebouwd (map "themes" naast de .scr) en eigen thema's (%AppData%\LiveSaver\themes).
/// Een thema is een map met index.html en optioneel theme.json met {"name": "..."}.
/// Mappen die met "_" beginnen (zoals _shared) zijn geen thema.
/// </summary>
public static class ThemeCatalog
{
    public const string BuiltInHost = "builtin.livesaver";
    public const string UserHost = "user.livesaver";

    public static IReadOnlyList<ThemeInfo> All() =>
        Scan(AppPaths.BuiltInThemesDir, BuiltInHost, isBuiltIn: true)
            .Concat(Scan(AppPaths.UserThemesDir, UserHost, isBuiltIn: false))
            .ToList();

    public static ThemeInfo? Find(string id) =>
        All().FirstOrDefault(t => string.Equals(t.Id, id, StringComparison.OrdinalIgnoreCase))
        ?? All().FirstOrDefault();

    private static IEnumerable<ThemeInfo> Scan(string root, string host, bool isBuiltIn)
    {
        if (!Directory.Exists(root)) yield break;

        foreach (var folder in Directory.GetDirectories(root).Order())
        {
            var id = Path.GetFileName(folder);
            if (id.StartsWith('_') || !File.Exists(Path.Combine(folder, "index.html"))) continue;
            var (name, sources) = ReadManifest(folder);
            yield return new ThemeInfo(id, name ?? id, folder, host, isBuiltIn, sources);
        }
    }

    /// <summary>Naam en databronnen uit theme.json (beide optioneel).</summary>
    private static (string? Name, IReadOnlyList<string> Sources) ReadManifest(string folder)
    {
        var manifest = Path.Combine(folder, "theme.json");
        if (!File.Exists(manifest)) return (null, Array.Empty<string>());
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(manifest));
            var root = doc.RootElement;
            var name = root.TryGetProperty("name", out var n) ? n.GetString() : null;
            IReadOnlyList<string> sources = root.TryGetProperty("sources", out var s) && s.ValueKind == JsonValueKind.Array
                ? s.EnumerateArray().Select(e => e.GetString()).OfType<string>().ToList()
                : Array.Empty<string>();
            return (name, sources);
        }
        catch
        {
            return (null, Array.Empty<string>());
        }
    }
}
