namespace LiveSaver.Providers.Media;

public sealed record MediaSnapshot(
    bool Active,
    string? Title = null,
    string? Artist = null,
    string? Album = null,
    string? App = null,
    bool Playing = false,
    double PositionSeconds = 0,
    double DurationSeconds = 0,
    string? Artwork = null)
{
    public static MediaSnapshot Idle { get; } = new(false);
}
