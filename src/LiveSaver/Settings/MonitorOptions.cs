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
}
