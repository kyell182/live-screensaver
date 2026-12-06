namespace LiveSaver.Screens;

/// <summary>Rechthoek in fysieke pixels (los van Windows-schaling).</summary>
public readonly record struct PixelRect(int X, int Y, int Width, int Height);

public sealed record MonitorInfo(int Index, string DeviceName, PixelRect Bounds, bool IsPrimary)
{
    public string DisplayName =>
        $"Scherm {Index + 1}{(IsPrimary ? " (hoofdscherm)" : "")} – {Bounds.Width}×{Bounds.Height}";
}
