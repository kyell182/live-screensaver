using LiveSaver.Plugins;

namespace LiveSaver.Settings.Ui.Plugins;

/// <summary>Tabblad Plugins: per plugin de velden die hij nodig heeft (sleutels, servers, ...).</summary>
public sealed class PluginsViewModel
{
    public PluginsViewModel(SaverSettings settings) =>
        Cards = PluginCatalog.All
            .OrderByDescending(p => p.Manifest.Settings.Count > 0)
            .ThenBy(p => p.Manifest.Label)
            .Select(p => new PluginCardViewModel(settings, p))
            .ToList();

    public IReadOnlyList<PluginCardViewModel> Cards { get; }
    public bool IsEmpty => Cards.Count == 0;
}
