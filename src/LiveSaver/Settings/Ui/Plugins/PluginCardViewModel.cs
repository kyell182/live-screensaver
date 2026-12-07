using LiveSaver.Plugins;

namespace LiveSaver.Settings.Ui.Plugins;

/// <summary>Kaart van één plugin in het tabblad Plugins.</summary>
public sealed class PluginCardViewModel
{
    public PluginCardViewModel(SaverSettings settings, PluginWidget plugin)
    {
        var values = new PluginValues(settings, plugin);
        Name = string.IsNullOrWhiteSpace(plugin.Manifest.Label) ? plugin.Id : plugin.Manifest.Label;
        Details = string.Join(" · ", new[]
        {
            string.IsNullOrWhiteSpace(plugin.Manifest.Version) ? null : $"versie {plugin.Manifest.Version}",
            string.IsNullOrWhiteSpace(plugin.Manifest.Author) ? null : $"door {plugin.Manifest.Author}",
            plugin.Manifest.Source is null ? "geen internetbron" : "haalt gegevens op"
        }.Where(s => s is not null));
        Fields = plugin.Manifest.Settings.Select(f => new PluginFieldViewModel(values, f)).ToList();
    }

    public string Name { get; }
    public string Details { get; }
    public IReadOnlyList<PluginFieldViewModel> Fields { get; }
    public bool HasFields => Fields.Count > 0;
    public bool HasNoFields => Fields.Count == 0;
}
