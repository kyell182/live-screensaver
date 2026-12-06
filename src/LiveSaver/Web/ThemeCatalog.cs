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
            yield return new ThemeInfo(id, ReadName(folder) ?? id, folder, host, isBuiltIn);
        }
    }

    private static string? ReadName(string folder)
    {
        var manifest = Path.Combine(folder, "theme.json");
        if (!File.Exists(manifest)) return null;
        try
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(manifest));
            return doc.RootElement.TryGetProperty("name", out var name) ? name.GetString() : null;
        }
        catch
        {
            return null;
        }
    }
}
