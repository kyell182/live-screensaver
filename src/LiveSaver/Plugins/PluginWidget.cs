using LiveSaver.Web;
using LiveSaver.Widgets;

namespace LiveSaver.Plugins;

/// <summary>Een gevonden plugin: manifest + waar de bestanden staan.</summary>
public sealed record PluginWidget(PluginManifest Manifest, string Folder, string HostName, bool IsBuiltIn)
{
    public const string SourcePrefix = "plugin:";

    public string Id => Manifest.Id;
    public string? SourceId => Manifest.Source is null ? null : SourcePrefix + Id;

    private string BaseUrl => $"https://{HostName}/{Uri.EscapeDataString(Path.GetFileName(Folder))}/";

    public WidgetDefinition ToDefinition() => new(
        Id,
        string.IsNullOrWhiteSpace(Manifest.Label) ? Id : Manifest.Label,
        string.IsNullOrWhiteSpace(Manifest.Category) ? "Eigen" : Manifest.Category,
        SourceId,
        Manifest.DefaultZone,
        EnabledByDefault: false,
        DefaultGroup: string.IsNullOrWhiteSpace(Manifest.DefaultGroup) ? null : Manifest.DefaultGroup);

    public PluginAsset ToAsset() => new(
        Id,
        Manifest.AllScripts.Select(script => BaseUrl + script).ToArray(),
        string.IsNullOrWhiteSpace(Manifest.Style) ? null : BaseUrl + Manifest.Style,
        SourceId,
        Manifest.Options);
}
