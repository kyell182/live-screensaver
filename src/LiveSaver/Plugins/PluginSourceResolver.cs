using LiveSaver.Infrastructure;
using LiveSaver.Settings;

namespace LiveSaver.Plugins;

/// <summary>Maakt van de bron in widget.json een bruikbare bron, met de ingevulde instellingen erin.</summary>
public static class PluginSourceResolver
{
    /// <summary>Null als er nog een gebruikt veld (bv. een sleutel of IP-adres) leeg is: dan wordt er niets opgehaald.</summary>
    public static PluginSource? Resolve(PluginWidget plugin, SaverSettings settings)
    {
        if (plugin.Manifest.Source is not { } source || string.IsNullOrWhiteSpace(source.Url)) return null;

        var resolved = TryResolve(source, new PluginValues(settings, plugin));
        if (resolved is null) AppLog.Info($"Plugin '{plugin.Id}' wacht op instellingen (tabblad Plugins)");
        return resolved;
    }

    private static PluginSource? TryResolve(PluginSource source, PluginValues values)
    {
        var missing = false;
        string Fill(string? template, bool trimSlash = false)
        {
            if (string.IsNullOrEmpty(template)) return template ?? "";
            var value = values.Fill(template, trimSlash);
            if (value is null) missing = true;
            return value ?? "";
        }

        var resolved = new PluginSource
        {
            Type = source.Type,
            Url = Fill(source.Url, trimSlash: !source.IsMqtt),
            IntervalSeconds = source.IntervalSeconds,
            IgnoreCertificateErrors = source.IgnoreCertificateErrors,
            Headers = source.Headers.ToDictionary(h => h.Key, h => Fill(h.Value)),
            Username = source.Username is null ? null : Fill(source.Username),
            Password = source.Password is null ? null : Fill(source.Password),
            Topic = source.Topic is null ? null : Fill(source.Topic),
            Merge = source.Merge,
            Publish = source.Publish is null ? null : new PluginPublish
            {
                Topic = Fill(source.Publish.Topic),
                Payload = Fill(source.Publish.Payload),
                EverySeconds = source.Publish.EverySeconds
            }
        };
        return missing ? null : resolved;
    }
}
