using Windows.Media.Control;

namespace LiveSaver.Providers.Media;

/// <summary>Berekent de huidige positie: apps melden die niet elke seconde, dus we rekenen door.</summary>
public static class MediaTimeline
{
    public static (double Position, double Duration) Read(
        GlobalSystemMediaTransportControlsSessionTimelineProperties timeline, bool playing)
    {
        var duration = (timeline.EndTime - timeline.StartTime).TotalSeconds;
        var position = timeline.Position.TotalSeconds;

        if (playing && timeline.LastUpdatedTime > DateTimeOffset.MinValue)
            position += (DateTimeOffset.Now - timeline.LastUpdatedTime).TotalSeconds;

        if (duration > 0) position = Math.Clamp(position, 0, duration);
        return (Math.Max(0, position), Math.Max(0, duration));
    }
}
