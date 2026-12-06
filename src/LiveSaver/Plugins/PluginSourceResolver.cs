using LiveSaver.Infrastructure;
using LiveSaver.Settings;

namespace LiveSaver.Plugins;

/// <summary>Maakt van de bron in widget.json een bruikbare bron, met de ingevulde instellingen erin.</summary>
public static class PluginSourceResolver
{
    /// <summary>Null als er nog een verplicht veld (bv. de API-sleutel) leeg is: dan wordt er niets opgehaald.</summary>
    public static PluginSource? Resolve(PluginWidget plugin, SaverSettings settings)
    {
        if (plugin.Manifest.Source is not { } source || string.IsNullOrWhiteSpace(source.Url)) return null;

        var values = new PluginValues(settings, plugin);
        var url = values.Fill(source.Url, trimTrailingSlash: true);
        var headers = new Dictionary<string, string>();
        foreach (var (name, template) in source.Headers)
        {
            if (values.Fill(template) is not { } value) { url = null; break; }
            headers[name] = value;
        }

        if (url is null)
        {
            AppLog.Info($"Plugin '{plugin.Id}' wacht op instellingen (tabblad Plugins)");
            return null;
        }

        return new PluginSource
        {
            Url = url,
            Headers = headers,
            IntervalSeconds = source.IntervalSeconds,
            IgnoreCertificateErrors = source.IgnoreCertificateErrors
        };
    }
}
