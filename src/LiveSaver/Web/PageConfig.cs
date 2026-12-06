using LiveSaver.Plugins;
using LiveSaver.Screens;
using LiveSaver.Settings;

namespace LiveSaver.Web;

/// <summary>Alles wat de webpagina moet weten om zich op te bouwen. Wordt als JSON verstuurd.</summary>
public sealed record PageConfig(
    string Accent,
    bool Use24Hour,
    bool ShowSeconds,
    string UserName,
    string Message,
    bool BurnInProtection,
    IReadOnlyList<WidgetPlacement> Widgets,
    IReadOnlyList<PluginAsset> Plugins,
    PageMonitor Monitor)
{
    public static PageConfig Create(SaverSettings settings, MonitorInfo monitor, MonitorLayout layout,
        IReadOnlyList<WidgetPlacement> widgets) => new(
        settings.Appearance.AccentColor,
        settings.Appearance.Use24Hour,
        settings.Appearance.ShowSeconds,
        settings.Appearance.UserName,
        settings.Appearance.Message,
        settings.Behaviour.BurnInProtection,
        widgets,
        widgets.Select(w => PluginCatalog.Find(w.Id)?.ToAsset()).OfType<PluginAsset>().ToList(),
        new PageMonitor(monitor.Index, monitor.IsPrimary, layout));
}

public sealed record PageMonitor(int Index, bool IsPrimary, MonitorLayout Layout);
