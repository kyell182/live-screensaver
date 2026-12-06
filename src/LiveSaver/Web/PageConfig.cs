using LiveSaver.Plugins;
using LiveSaver.Screens;
using LiveSaver.Settings;

namespace LiveSaver.Web;

/// <summary>Alles wat de webpagina moet weten om zich op te bouwen. Wordt als JSON verstuurd.</summary>
/// <param name="Edit">Alleen in de layout-editor: dan toont de pagina sleep- en formaatgrepen.</param>
public sealed record PageConfig(
    string Accent,
    bool Use24Hour,
    bool ShowSeconds,
    string UserName,
    string Message,
    bool BurnInProtection,
    IReadOnlyList<WidgetPlacement> Widgets,
    IReadOnlyList<PluginAsset> Plugins,
    PageMonitor Monitor,
    PageEdit? Edit = null)
{
    public static PageConfig Create(SaverSettings settings, MonitorInfo monitor, MonitorLayout layout,
        IReadOnlyList<WidgetPlacement> widgets, PageEdit? edit = null) => new(
        settings.Appearance.AccentColor,
        settings.Appearance.Use24Hour,
        settings.Appearance.ShowSeconds,
        settings.Appearance.UserName,
        settings.Appearance.Message,
        // In de editor niet laten verschuiven: dat stoort tijdens het slepen.
        edit is null && settings.Behaviour.BurnInProtection,
        widgets,
        PluginAssetsFor(widgets, includeAll: edit is not null),
        new PageMonitor(monitor.Index, monitor.IsPrimary, layout),
        edit);

    /// <summary>In de editor alle plugins laden, zodat je ze ook kunt toevoegen.</summary>
    private static List<PluginAsset> PluginAssetsFor(IReadOnlyList<WidgetPlacement> widgets, bool includeAll) =>
        includeAll
            ? PluginCatalog.All.Select(p => p.ToAsset()).ToList()
            : widgets.Select(w => PluginCatalog.Find(w.Id)?.ToAsset()).OfType<PluginAsset>().ToList();
}

public sealed record PageMonitor(int Index, bool IsPrimary, MonitorLayout Layout);

/// <param name="Profile">Welke indeling bewerkt wordt ("primary" of "secondary").</param>
/// <param name="Available">Alle widgets die je kunt toevoegen.</param>
/// <param name="StartFromAutomatic">True: de pagina zet de huidige vaste hoeken om naar vrije plaatsen.</param>
public sealed record PageEdit(string Profile, IReadOnlyList<EditableWidget> Available, bool StartFromAutomatic);

public sealed record EditableWidget(string Id, string Label, string Category, string? Group);
