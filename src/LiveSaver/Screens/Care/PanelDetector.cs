namespace LiveSaver.Screens.Care;

/// <summary>
/// Raadt het soort scherm. Windows zegt dat nergens rechtstreeks, dus kijken we naar:
/// 1. de naam (bekende OLED- en Mini-LED-modellen, of "OLED" in de naam; bij laptops de paneelcode);
/// 2. de HDR-helderheden uit de EDID: een OLED haalt bij een volledig wit beeld maar een deel van zijn piek
///    en heeft echt zwart; een scherm met 1000+ nits dat geen OLED is, heeft lokale dimming (Mini-LED).
/// Niets gevonden = LCD. Je kunt het altijd zelf aanpassen in Schermen.
/// </summary>
public static class PanelDetector
{
    private const double OledMaxFullFrameRatio = 0.5;
    private const double OledMaxBlackNits = 0.01;
    private const double MiniLedMinPeakNits = 1000;

    public static PanelGuess Detect(string? model, Edid? edid)
    {
        var names = new[] { model, edid?.Name }.Concat(edid?.Texts ?? []);
        if (KnownPanels.Find(names) is { } known)
            return new PanelGuess(known.Panel, $"naam \"{known.Match}\"");

        if (edid?.Hdr is { } hdr)
        {
            if (hdr.FullFrameRatio <= OledMaxFullFrameRatio && hdr.MinNits <= OledMaxBlackNits)
                return new PanelGuess(DisplayPanel.Oled, $"HDR-gegevens ({hdr})");
            if (hdr.MaxNits >= MiniLedMinPeakNits)
                return new PanelGuess(DisplayPanel.MiniLed, $"HDR-gegevens ({hdr})");
        }

        return new PanelGuess(DisplayPanel.Lcd, edid is null ? "geen schermgegevens gevonden" : "niets dat op OLED of Mini-LED wijst");
    }
}
