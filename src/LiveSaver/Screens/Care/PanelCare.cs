namespace LiveSaver.Screens.Care;

/// <summary>
/// Hoe de pagina een scherm spaart. Wordt naar de pagina gestuurd (core/screen-care.js).
/// </summary>
/// <param name="ShiftSeconds">Om de hoeveel seconden de inhoud een beetje verschuift; 0 = nooit.</param>
/// <param name="ShiftPixels">Hoe ver (in CSS-pixels) de inhoud maximaal verschuift.</param>
/// <param name="Brightness">Helderheid vanaf de start (1 = normaal).</param>
/// <param name="DimAfterMinutes">Na hoeveel minuten de helderheid zakt; 0 = nooit.</param>
/// <param name="DimTo">Helderheid na het dimmen.</param>
/// <param name="BlackAfterMinutes">Na hoeveel minuten het scherm helemaal zwart wordt; 0 = nooit.</param>
public sealed record PanelCare(int ShiftSeconds, int ShiftPixels, double Brightness, int DimAfterMinutes, double DimTo, int BlackAfterMinutes)
{
    /// <summary>"Zwart na" volgens het soort scherm.</summary>
    public const int BlackAutomatic = -1;

    /// <param name="burnInProtection">Uit: niet verschuiven en niet dimmen.</param>
    /// <param name="blackAfterMinutes"><see cref="BlackAutomatic"/>, 0 (nooit) of een aantal minuten.</param>
    public static PanelCare For(DisplayPanel panel, bool burnInProtection, int blackAfterMinutes)
    {
        var profile = Profile(panel);
        if (!burnInProtection) profile = profile with { ShiftSeconds = 0, DimAfterMinutes = 0 };
        return blackAfterMinutes == BlackAutomatic ? profile : profile with { BlackAfterMinutes = Math.Max(0, blackAfterMinutes) };
    }

    private static PanelCare Profile(DisplayPanel panel) => panel switch
    {
        // OLED, plasma en beeldbuis: vaker en verder verschuiven, na 10 min dimmen, na 30 min zwart
        // (dan kan een OLED ook zijn eigen pixelonderhoud doen).
        DisplayPanel.Oled => new(30, 12, 1.0, 10, 0.6, 30),
        DisplayPanel.PlasmaCrt => new(30, 12, 0.9, 10, 0.6, 30),
        // Mini-LED: iets minder fel, zodat er minder halo's rond felle tekst op zwart komen.
        DisplayPanel.MiniLed => new(120, 4, 0.9, 0, 0.9, 0),
        // LCD: een klein beetje verschuiven tegen tijdelijk nabeeld is genoeg.
        _ => new(120, 4, 1.0, 0, 1.0, 0),
    };
}
