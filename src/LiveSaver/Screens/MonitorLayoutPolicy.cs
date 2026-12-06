using LiveSaver.Settings;
using LiveSaver.Widgets;

namespace LiveSaver.Screens;

public sealed record WidgetPlacement(string Id, WidgetZone Zone, string? Group);

/// <summary>Bepaalt per scherm welke widgets zichtbaar zijn, op basis van de gekozen layout.</summary>
public sealed class MonitorLayoutPolicy
{
    private static readonly HashSet<string> MinimalWidgets = ["clock", "date", "weather", "media", "message"];
    private static readonly HashSet<string> ClockWidgets = ["clock", "date", "message"];

    private readonly SaverSettings _settings;

    public MonitorLayoutPolicy(SaverSettings settings) => _settings = settings;

    public MonitorLayout LayoutFor(MonitorInfo monitor)
    {
        var options = _settings.Monitors;
        if (options.PerMonitor.TryGetValue(monitor.DeviceName, out var custom)) return custom;
        return monitor.IsPrimary ? options.PrimaryLayout : options.SecondaryLayout;
    }

    public IReadOnlyList<WidgetPlacement> PlacementsFor(MonitorInfo monitor)
    {
        var layout = LayoutFor(monitor);
        return _settings.Widgets
            .Where(w => w.Enabled && IsAllowed(w.Id, layout))
            .Select(w => new WidgetPlacement(w.Id, w.Zone, string.IsNullOrWhiteSpace(w.Group) ? null : w.Group.Trim()))
            .ToList();
    }

    private static bool IsAllowed(string widgetId, MonitorLayout layout) => layout switch
    {
        MonitorLayout.Full => true,
        MonitorLayout.Minimal => MinimalWidgets.Contains(widgetId),
        MonitorLayout.ClockOnly => ClockWidgets.Contains(widgetId),
        _ => false
    };
}
