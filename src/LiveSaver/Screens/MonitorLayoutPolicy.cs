using LiveSaver.Settings;
using LiveSaver.Widgets;

namespace LiveSaver.Screens;

/// <summary>Plaats en grootte in procent van het scherm, voor een zelf gesleepte indeling.</summary>
public sealed record LayoutRect(double X, double Y, double Width, double Height);

/// <param name="Rect">Gezet bij een eigen indeling; anders bepaalt <paramref name="Zone"/> de plek.</param>
public sealed record WidgetPlacement(string Id, WidgetZone Zone, string? Group, LayoutRect? Rect = null);

/// <summary>Bepaalt per scherm welke widgets zichtbaar zijn en waar.</summary>
public sealed class MonitorLayoutPolicy
{
    private static readonly HashSet<string> MinimalWidgets = ["clock", "date", "weather", "media", "message"];
    private static readonly HashSet<string> ClockWidgets = ["clock", "date", "message"];

    private readonly SaverSettings _settings;

    public MonitorLayoutPolicy(SaverSettings settings) => _settings = settings;

    public static string ProfileOf(MonitorInfo monitor) =>
        monitor.IsPrimary ? LayoutProfiles.Primary : LayoutProfiles.Secondary;

    public MonitorLayout LayoutFor(MonitorInfo monitor)
    {
        var options = _settings.Monitors;
        if (options.PerMonitor.TryGetValue(monitor.DeviceName, out var custom)) return custom;
        return monitor.IsPrimary ? options.PrimaryLayout : options.SecondaryLayout;
    }

    /// <summary>Zwart scherm gaat voor; daarna een eigen indeling; anders de vaste hoeken.</summary>
    public IReadOnlyList<WidgetPlacement> PlacementsFor(MonitorInfo monitor)
    {
        var layout = LayoutFor(monitor);
        if (layout == MonitorLayout.Black) return [];

        return FreeLayoutFor(ProfileOf(monitor)) is { } free
            ? FreePlacements(free)
            : ZonePlacements(layout);
    }

    public FreeLayout? FreeLayoutFor(string profile) =>
        _settings.FreeLayouts.TryGetValue(profile, out var free) && free.Items.Count > 0 ? free : null;

    /// <summary>De automatische indeling (vaste hoeken) volgens de gekozen layout.</summary>
    public IReadOnlyList<WidgetPlacement> ZonePlacements(MonitorLayout layout) =>
        _settings.Widgets
            .Where(w => w.Enabled && IsAllowed(w.Id, layout))
            .Select(w => new WidgetPlacement(w.Id, w.Zone, GroupOf(w)))
            .ToList();

    public IReadOnlyList<WidgetPlacement> FreePlacements(FreeLayout free) =>
        free.Items
            .Select(item => (Item: item, Setting: _settings.Widgets.FirstOrDefault(w => w.Id == item.Id)))
            .Where(x => x.Setting is not null)
            .Select(x => new WidgetPlacement(
                x.Item.Id, x.Setting!.Zone, GroupOf(x.Setting),
                new LayoutRect(x.Item.X, x.Item.Y, x.Item.Width, x.Item.Height)))
            .ToList();

    private static string? GroupOf(WidgetSetting setting) =>
        string.IsNullOrWhiteSpace(setting.Group) ? null : setting.Group.Trim();

    private static bool IsAllowed(string widgetId, MonitorLayout layout) => layout switch
    {
        MonitorLayout.Full => true,
        MonitorLayout.Minimal => MinimalWidgets.Contains(widgetId),
        MonitorLayout.ClockOnly => ClockWidgets.Contains(widgetId),
        _ => false
    };
}
