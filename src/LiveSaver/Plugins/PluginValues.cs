using System.Text.RegularExpressions;
using LiveSaver.Settings;

namespace LiveSaver.Plugins;

/// <summary>Leest en schrijft de ingevulde instellingen van één plugin (geheimen versleuteld).</summary>
public sealed partial class PluginValues
{
    private readonly SaverSettings _settings;
    private readonly PluginWidget _plugin;

    public PluginValues(SaverSettings settings, PluginWidget plugin)
    {
        _settings = settings;
        _plugin = plugin;
    }

    public string Get(PluginSettingDefinition field)
    {
        var stored = Stored().GetValueOrDefault(field.Key);
        if (string.IsNullOrEmpty(stored)) return field.Default ?? "";
        return field.Secret ? SecretProtector.Unprotect(stored) : stored;
    }

    public void Set(PluginSettingDefinition field, string value)
    {
        var values = Stored(create: true);
        if (string.IsNullOrEmpty(value)) values.Remove(field.Key);
        else values[field.Key] = field.Secret ? SecretProtector.Protect(value) : value;
    }

    /// <summary>Vervangt {{sleutel}} door de ingevulde waarde. Null als een veld nog leeg is.</summary>
    public string? Fill(string template, bool trimTrailingSlash = false)
    {
        var missing = false;
        var result = Placeholder().Replace(template, match =>
        {
            var field = _plugin.Manifest.Settings.FirstOrDefault(f => f.Key == match.Groups[1].Value);
            var value = field is null ? "" : Get(field);
            if (value.Length == 0) missing = true;
            return trimTrailingSlash ? value.TrimEnd('/') : value;
        });
        return missing ? null : result;
    }

    private Dictionary<string, string> Stored(bool create = false)
    {
        if (_settings.PluginSettings.TryGetValue(_plugin.Id, out var values)) return values;
        values = new Dictionary<string, string>();
        if (create) _settings.PluginSettings[_plugin.Id] = values;
        return values;
    }

    [GeneratedRegex(@"\{\{\s*([A-Za-z0-9_-]+)\s*\}\}")]
    private static partial Regex Placeholder();
}
