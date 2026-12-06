using LiveSaver.Providers.Abstractions;
using Windows.Media.Control;

namespace LiveSaver.Providers.Media;

/// <summary>
/// Wat er nu speelt, via de Windows-mediasessie. Werkt met elke app die de mediatoetsen ondersteunt
/// (Spotify, browsers, VLC, Mediaspeler, ...).
/// </summary>
public sealed class MediaProvider : DataProviderBase
{
    private readonly AlbumArtCache _artwork = new();
    private GlobalSystemMediaTransportControlsSessionManager? _manager;

    public MediaProvider() : base(SourceIds.Media, TimeSpan.FromSeconds(2)) { }

    public override async Task<object?> FetchAsync(CancellationToken ct)
    {
        _manager ??= await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();

        var session = _manager.GetCurrentSession();
        if (session is null) return MediaSnapshot.Idle;

        var props = await session.TryGetMediaPropertiesAsync();
        if (props is null || string.IsNullOrWhiteSpace(props.Title)) return MediaSnapshot.Idle;

        var playing = session.GetPlaybackInfo().PlaybackStatus
                      == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing;
        var (position, duration) = MediaTimeline.Read(session.GetTimelineProperties(), playing);

        return new MediaSnapshot(
            Active: true,
            Title: props.Title,
            Artist: props.Artist,
            Album: props.AlbumTitle,
            App: AppNameResolver.Resolve(session.SourceAppUserModelId),
            Playing: playing,
            PositionSeconds: position,
            DurationSeconds: duration,
            Artwork: await _artwork.GetAsync(props, ct));
    }
}
