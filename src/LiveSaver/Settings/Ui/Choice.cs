using LiveSaver.Input;
using LiveSaver.Screens.Care;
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

    public static IReadOnlyList<Choice<WakeSensitivity>> WakeSensitivities { get; } =
    [
        new(WakeSensitivity.Sensitive, "Gevoelig (elke kleine beweging)"),
        new(WakeSensitivity.Normal, "Normaal (een duidelijke beweging, geen tik)"),
        new(WakeSensitivity.Relaxed, "Ongevoelig (de muis echt verschuiven)"),
        new(WakeSensitivity.KeysOnly, "Nooit (enkel toets of klik)"),
    ];

    public static IReadOnlyList<Choice<DisplayPanel>> Panels { get; } =
    [
        new(DisplayPanel.Lcd, "LCD (IPS, VA, TN)"),
        new(DisplayPanel.Oled, "OLED / QD-OLED"),
        new(DisplayPanel.MiniLed, "Mini-LED"),
        new(DisplayPanel.PlasmaCrt, "Plasma of beeldbuis"),
    ];

    public static string PanelLabel(DisplayPanel panel) => Panels.First(p => p.Value == panel).Label;

    /// <summary>"Automatisch: ..." (lege sleutel) en daarna elk soort scherm om zelf te kiezen.</summary>
    public static IReadOnlyList<Choice<string>> PanelsFor(PanelGuess? detected) =>
        new[] { new Choice<string>("", $"Automatisch: {PanelLabel(detected?.Panel ?? DisplayPanel.Lcd)}") }
            .Concat(Panels.Select(p => new Choice<string>(p.Value.ToString(), p.Label)))
            .ToList();

    public static IReadOnlyList<Choice<int>> BlackAfter { get; } =
    [
        new(PanelCare.BlackAutomatic, "Volgens soort scherm (OLED en plasma: 30 min)"),
        new(0, "Nooit"),
        new(10, "Na 10 minuten"),
        new(15, "Na 15 minuten"),
        new(30, "Na 30 minuten"),
        new(60, "Na 1 uur"),
        new(120, "Na 2 uur"),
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
