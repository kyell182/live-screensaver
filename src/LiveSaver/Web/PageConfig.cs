using LiveSaver.Plugins;
using LiveSaver.Screens;
using LiveSaver.Screens.Care;
using LiveSaver.Settings;

namespace LiveSaver.Web;

/// <summary>Alles wat de webpagina moet weten om zich op te bouwen. Wordt als JSON verstuurd.</summary>
/// <param name="Care">Schermbescherming voor dit soort scherm; null in de editor (verschuiven stoort tijdens het slepen).</param>
/// <param name="Edit">Alleen in de layout-editor: dan toont de pagina sleep- en formaatgrepen.</param>
/// <param name="Locked">True als de pc vergrendeld is (Ctrl+Alt+L); widgets kunnen dan iets verbergen.</param>
public sealed record PageConfig(
    string Accent,
    bool Use24Hour,
    bool ShowSeconds,
    string UserName,
    string Message,
    PanelCare? Care,
    IReadOnlyList<WidgetPlacement> Widgets,
    IReadOnlyList<PluginAsset> Plugins,
    PageMonitor Monitor,
    PageEdit? Edit = null,
    bool AudioBackground = false,
    bool Locked = false)
{
    public static PageConfig Create(SaverSettings settings, MonitorInfo monitor, MonitorLayout layout,
        IReadOnlyList<WidgetPlacement> widgets, PageEdit? edit = null, bool locked = false) => new(
        settings.Appearance.AccentColor,
        settings.Appearance.Use24Hour,
        settings.Appearance.ShowSeconds,
        settings.Appearance.UserName,
        settings.Appearance.Message,
        edit is null ? CareFor(settings, monitor) : null,
        widgets,
        PluginAssetsFor(settings, widgets, includeAll: edit is not null),
        new PageMonitor(monitor.Index, monitor.IsPrimary, layout),
        edit,
        edit is null && settings.Appearance.AudioBackground,
        locked);

    private static PanelCare CareFor(SaverSettings settings, MonitorInfo monitor) =>
        PanelCare.For(
            settings.Monitors.PanelFor(monitor.DeviceName, monitor.DetectedPanel?.Panel ?? DisplayPanel.Lcd),
            settings.Behaviour.BurnInProtection,
            settings.Behaviour.BlackAfterMinutes);

    /// <summary>In de editor alle plugins laden, zodat je ze ook kunt toevoegen.</summary>
    private static List<PluginAsset> PluginAssetsFor(SaverSettings settings, IReadOnlyList<WidgetPlacement> widgets, bool includeAll) =>
        includeAll
            ? PluginCatalog.All.Select(p => p.ToAsset(settings)).ToList()
            : widgets.Select(w => PluginCatalog.Find(w.Id)?.ToAsset(settings)).OfType<PluginAsset>().ToList();
}

public sealed record PageMonitor(int Index, bool IsPrimary, MonitorLayout Layout);

/// <param name="Profile">Welke indeling bewerkt wordt ("primary" of "secondary").</param>
/// <param name="Available">Alle widgets die je kunt toevoegen.</param>
/// <param name="StartFromAutomatic">True: de pagina zet de huidige vaste hoeken om naar vrije plaatsen.</param>
public sealed record PageEdit(string Profile, IReadOnlyList<EditableWidget> Available, bool StartFromAutomatic);

public sealed record EditableWidget(string Id, string Label, string Category, string? Group);
