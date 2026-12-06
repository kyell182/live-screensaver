namespace LiveSaver.Screens;

/// <summary>Rechthoek in fysieke pixels (los van Windows-schaling).</summary>
public readonly record struct PixelRect(int X, int Y, int Width, int Height);

/// <param name="Scale">Windows-schaling van dit scherm (1.0 = 100%, 1.5 = 150%).</param>
public sealed record MonitorInfo(int Index, string DeviceName, PixelRect Bounds, bool IsPrimary, double Scale = 1.0)
{
    /// <summary>Breedte zoals een webpagina op dit scherm hem ziet (CSS-pixels).</summary>
    public double LogicalWidth => Bounds.Width / Scale;

    public string DisplayName =>
        $"Scherm {Index + 1}{(IsPrimary ? " (hoofdscherm)" : "")} – {Bounds.Width}×{Bounds.Height}";
}
