using LiveSaver.Plugins;
using LiveSaver.Providers.Abstractions;

namespace LiveSaver.Widgets;

/// <summary>
/// Alle beschikbare widgets: de ingebouwde hieronder plus plugin-widgets uit de map "widgets".
/// Nieuwe ingebouwde widget? Voeg hem hier toe én in themes/_shared/widgets.
/// </summary>
public static class WidgetCatalog
{
    private static IReadOnlyList<WidgetDefinition>? _all;

    public static IReadOnlyList<WidgetDefinition> All =>
        _all ??= BuiltIn.Concat(PluginCatalog.All.Select(p => p.ToDefinition())).ToList();

    /// <summary>Plugins (en hun exemplaren) opnieuw inlezen.</summary>
    public static void Reload()
    {
        PluginCatalog.Reload();
        _all = null;
    }

    public static IReadOnlyList<WidgetDefinition> BuiltIn { get; } =
    [
        new("clock", "Klok", "Tijd", null, WidgetZone.Center, true),
        new("date", "Datum en weeknummer", "Tijd", null, WidgetZone.Center, true),
        new("greeting", "Begroeting", "Tijd", null, WidgetZone.TopLeft, true),
        new("message", "Eigen bericht", "Tijd", null, WidgetZone.Center, false, NeedsSetup: true),

        new("weather", "Weer nu", "Weer", SourceIds.Weather, WidgetZone.TopRight, true),
        new("forecast", "Weersverwachting", "Weer", SourceIds.Weather, WidgetZone.TopRight, true),

        new("media", "Nu aan het spelen", "Media", SourceIds.Media, WidgetZone.BottomLeft, true),

        new("cpu", "Processor", "Systeem", SourceIds.System, WidgetZone.BottomRight, true),
        new("memory", "Geheugen", "Systeem", SourceIds.System, WidgetZone.BottomRight, true),
        new("gpu", "Grafische kaart", "Systeem", SourceIds.System, WidgetZone.BottomRight, true),
        new("uptime", "Uptime", "Systeem", SourceIds.System, WidgetZone.BottomRight, false),
        new("disks", "Schijven", "Systeem", SourceIds.Disks, WidgetZone.BottomRight, false),
        new("network", "Netwerk", "Systeem", SourceIds.Network, WidgetZone.BottomRight, true),
        new("battery", "Batterij", "Systeem", SourceIds.Battery, WidgetZone.TopLeft, true),

        new("calendar", "Agenda (iCal)", "Online", SourceIds.Calendar, WidgetZone.TopLeft, false, NeedsSetup: true),
        new("news", "Nieuws (RSS)", "Online", SourceIds.News, WidgetZone.BottomLeft, false, NeedsSetup: true),
        new("hosts", "Apparaten online (ping)", "Homelab", SourceIds.Ping, WidgetZone.TopLeft, false, NeedsSetup: true, DefaultGroup: "Homelab"),
        new("proxmox", "Proxmox-server", "Homelab", SourceIds.Proxmox, WidgetZone.TopLeft, false, NeedsSetup: true, DefaultGroup: "Homelab"),
        new("proxmox-history", "Proxmox-grafieken", "Homelab", SourceIds.ProxmoxHistory, WidgetZone.BottomRight, false, NeedsSetup: true),
    ];

    public static WidgetDefinition? Find(string id) =>
        All.FirstOrDefault(w => string.Equals(w.Id, id, StringComparison.OrdinalIgnoreCase));
}
