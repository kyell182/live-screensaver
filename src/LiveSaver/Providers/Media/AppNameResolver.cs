namespace LiveSaver.Providers.Media;

/// <summary>Maakt van een technische app-id (bv. "Spotify.exe") een leesbare naam.</summary>
public static class AppNameResolver
{
    private static readonly Dictionary<string, string> KnownApps = new(StringComparer.OrdinalIgnoreCase)
    {
        ["spotify"] = "Spotify",
        ["chrome"] = "Chrome",
        ["msedge"] = "Edge",
        ["firefox"] = "Firefox",
        ["vlc"] = "VLC",
        ["microsoft.zunemusic"] = "Mediaspeler",
        ["microsoft.zunevideo"] = "Films & tv",
        ["applemusic"] = "Apple Music",
        ["lumen"] = "Lumen",
    };

    public static string Resolve(string? appUserModelId)
    {
        if (string.IsNullOrWhiteSpace(appUserModelId)) return "";

        var core = appUserModelId.Split('!', '_')[0];
        if (core.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
            core = core[..^4];

        foreach (var (key, name) in KnownApps)
        {
            if (core.Contains(key, StringComparison.OrdinalIgnoreCase))
                return name;
        }
        return core;
    }
}
