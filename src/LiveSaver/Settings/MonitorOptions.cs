using LiveSaver.Screens.Care;

namespace LiveSaver.Settings;

/// <summary>Wat een scherm toont.</summary>
public enum MonitorLayout
{
    Full,       // alle aangezette widgets
    Minimal,    // klok, datum, weer en muziek
    ClockOnly,  // enkel klok en datum
    Black       // zwart scherm
}

public sealed class MonitorOptions
{
    /// <summary>Layout voor schermen die (nog) niet apart zijn ingesteld.</summary>
    public MonitorLayout PrimaryLayout { get; set; } = MonitorLayout.Full;
    public MonitorLayout SecondaryLayout { get; set; } = MonitorLayout.Minimal;

    /// <summary>Per scherm (op apparaatnaam, bv. \\.\DISPLAY2) een eigen layout.</summary>
    public Dictionary<string, MonitorLayout> PerMonitor { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Per scherm een eigen thema (thema-id); ontbreekt het, dan geldt het thema uit Uiterlijk.</summary>
    public Dictionary<string, string> PerMonitorTheme { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Per scherm een zelf gekozen soort scherm (LCD, OLED, ...); ontbreekt het, dan geldt wat herkend is.</summary>
    public Dictionary<string, DisplayPanel> PerMonitorPanel { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    public DisplayPanel PanelFor(string deviceName, DisplayPanel detected) =>
        PerMonitorPanel.TryGetValue(deviceName, out var panel) ? panel : detected;

    public string ThemeFor(string deviceName, string defaultThemeId) =>
        PerMonitorTheme.TryGetValue(deviceName, out var id) && !string.IsNullOrWhiteSpace(id) ? id : defaultThemeId;
}
