using LiveSaver.Widgets;

namespace LiveSaver.Settings.Ui;

/// <summary>Een waarde met een Nederlandse omschrijving, voor keuzelijsten.</summary>
public sealed record Choice<T>(T Value, string Label)
{
    public override string ToString() => Label;
}

public static class Choices
{
    public static IReadOnlyList<Choice<WidgetZone>> Zones { get; } =
    [
        new(WidgetZone.TopLeft, "Linksboven"),
        new(WidgetZone.TopRight, "Rechtsboven"),
        new(WidgetZone.Center, "Midden"),
        new(WidgetZone.BottomLeft, "Linksonder"),
        new(WidgetZone.BottomRight, "Rechtsonder"),
    ];

    public static IReadOnlyList<Choice<MonitorLayout>> Layouts { get; } =
    [
        new(MonitorLayout.Full, "Volledig (alle widgets)"),
        new(MonitorLayout.Minimal, "Minimaal (klok, weer, muziek)"),
        new(MonitorLayout.ClockOnly, "Enkel klok"),
        new(MonitorLayout.Black, "Zwart scherm"),
    ];

    public static IReadOnlyList<Choice<WindowTheme>> WindowThemes { get; } =
    [
        new(WindowTheme.System, "Zoals Windows"),
        new(WindowTheme.Light, "Licht"),
        new(WindowTheme.Dark, "Donker"),
    ];

    public static IReadOnlyList<string> AccentPresets { get; } =
        ["#00E5FF", "#FF2E88", "#7CFF4F", "#FFB300", "#B388FF", "#FFFFFF"];
}
