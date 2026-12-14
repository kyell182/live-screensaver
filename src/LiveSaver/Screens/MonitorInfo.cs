using LiveSaver.Screens.Care;

namespace LiveSaver.Screens;

/// <summary>Rechthoek in fysieke pixels (los van Windows-schaling).</summary>
public readonly record struct PixelRect(int X, int Y, int Width, int Height);

/// <param name="Scale">Windows-schaling van dit scherm (1.0 = 100%, 1.5 = 150%).</param>
/// <param name="Model">Naam van het scherm zelf (bv. "AW3423DWF"), als Windows die kent.</param>
/// <param name="DetectedPanel">Automatisch herkend soort scherm (LCD, OLED, ...).</param>
public sealed record MonitorInfo(int Index, string DeviceName, PixelRect Bounds, bool IsPrimary, double Scale = 1.0,
    string? Model = null, PanelGuess? DetectedPanel = null)
{
    /// <summary>Breedte zoals een webpagina op dit scherm hem ziet (CSS-pixels).</summary>
    public double LogicalWidth => Bounds.Width / Scale;

    public string DisplayName =>
        $"Scherm {Index + 1}{(IsPrimary ? " (hoofdscherm)" : "")} – {(string.IsNullOrWhiteSpace(Model) ? "" : Model + ", ")}{Bounds.Width}×{Bounds.Height}";
}
