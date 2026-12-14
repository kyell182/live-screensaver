using LiveSaver.Settings;

namespace LiveSaver.Plugins;

/// <summary>
/// Welke servers een zelfondertekend certificaat mogen hebben: de adressen van plugins waarbij je het vinkje
/// "certificaat" aanzette (bv. een Proxmox of monitor in je eigen netwerk). Alle andere sites blijven streng.
/// </summary>
public static class PluginCertificates
{
    private static readonly TimeSpan CacheFor = TimeSpan.FromSeconds(30);
    private static readonly object Lock = new();
    private static (DateTime At, HashSet<string> Hosts)? _cache;

    /// <summary>Hoort deze host bij een plugin met het certificaatvinkje aan? Leest de instellingen hooguit elke 30 s.</summary>
    public static bool IsTrusted(string host)
    {
        lock (Lock)
        {
            if (_cache is not { } cache || DateTime.UtcNow - cache.At > CacheFor)
                _cache = cache = (DateTime.UtcNow, TrustedHosts(new SettingsStore().Load()));
            return cache.Hosts.Contains(host);
        }
    }

    /// <summary>Is voor dit exemplaar het certificaatvinkje aangezet?</summary>
    public static bool Allows(SaverSettings settings, PluginWidget plugin)
    {
        var values = new PluginValues(settings, plugin);
        return plugin.Manifest.Settings.Any(f => f.IsCheck && f.Certificate && values.Get(f) == "true");
    }

    public static HashSet<string> TrustedHosts(SaverSettings settings)
    {
        var hosts = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var plugin in PluginCatalog.All.Where(p => Allows(settings, p)))
        {
            var values = new PluginValues(settings, plugin);
            foreach (var field in plugin.Manifest.Settings.Where(f => !f.Secret))
                if (Uri.TryCreate(values.Get(field), UriKind.Absolute, out var uri) && uri.Scheme is "https" or "wss")
                    hosts.Add(uri.Host);
        }
        return hosts;
    }
}
