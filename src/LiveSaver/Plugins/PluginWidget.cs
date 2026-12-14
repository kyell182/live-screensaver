using LiveSaver.Settings;
using LiveSaver.Web;
using LiveSaver.Widgets;

namespace LiveSaver.Plugins;

/// <summary>
/// Een gevonden plugin (manifest + map), of één exemplaar ervan als de plugin meerdere keren mag.
/// </summary>
public sealed record PluginWidget(PluginManifest Manifest, string Folder, string HostName, string InstanceKey = "", string InstanceName = "")
{
    public const string SourcePrefix = "plugin:";
    public const char InstanceSeparator = '~';

    /// <summary>Widget-id: de plugin-id, of "plugin-id~sleutel" voor een extra exemplaar.</summary>
    public string Id => InstanceKey.Length == 0 ? Manifest.Id : $"{Manifest.Id}{InstanceSeparator}{InstanceKey}";

    /// <summary>Id van het widgettype in JavaScript (zelfde voor alle exemplaren).</summary>
    public string TypeId => Manifest.Id;

    public bool IsPrimary => InstanceKey.Length == 0;
    public string? SourceId => Manifest.Source is null ? null : SourcePrefix + Id;

    public string BaseLabel => string.IsNullOrWhiteSpace(Manifest.Label) ? Manifest.Id : Manifest.Label;
    public string Label => InstanceName.Length == 0 ? BaseLabel : $"{BaseLabel} – {InstanceName}";

    private string BaseUrl => $"https://{HostName}/{Uri.EscapeDataString(Path.GetFileName(Folder))}/";

    public WidgetDefinition ToDefinition() => new(
        Id,
        Label,
        string.IsNullOrWhiteSpace(Manifest.Category) ? "Eigen" : Manifest.Category,
        SourceId,
        Manifest.DefaultZone,
        EnabledByDefault: false,
        DefaultGroup: string.IsNullOrWhiteSpace(Manifest.DefaultGroup) ? null : Manifest.DefaultGroup);

    /// <param name="settings">Om de velden met "page": true mee te geven aan de widget.</param>
    public PluginAsset ToAsset(SaverSettings settings) => new(
        Id,
        TypeId,
        InstanceName,
        Manifest.AllScripts.Select(script => BaseUrl + script).ToArray(),
        string.IsNullOrWhiteSpace(Manifest.Style) ? null : BaseUrl + Manifest.Style,
        SourceId,
        Manifest.Options,
        PageSettings(settings));

    private Dictionary<string, string> PageSettings(SaverSettings settings)
    {
        var values = new PluginValues(settings, this);
        return Manifest.Settings.Where(f => f.Page).ToDictionary(f => f.Key, values.Get);
    }
}
