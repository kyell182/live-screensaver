using LiveSaver.Infrastructure;
using LiveSaver.Providers.Abstractions;

namespace LiveSaver.Providers.Audio;

/// <summary>
/// Echte geluidsniveaus van de pc, 20 keer per seconde (voor VU-meters en de spectrummeter).
/// Luistert naar alle actieve afspeelapparaten (ook je koptelefoon) en kijkt elke 5 s of er een bij
/// is gekomen of weg is. Stuurt niets zolang het stil blijft.
/// </summary>
public sealed class AudioProvider : DataProviderBase
{
    private static readonly TimeSpan RefreshInterval = TimeSpan.FromSeconds(5);

    private readonly AudioMeter _meter = new();
    private DateTime _nextRefresh = DateTime.MinValue;
    private bool _wasSilent;

    public AudioProvider() : base(SourceIds.Audio, TimeSpan.FromMilliseconds(50)) { }

    public override Task<object?> FetchAsync(CancellationToken cancellationToken)
    {
        RefreshDevices();
        var levels = _meter.Read();

        if (levels.IsSilent && _wasSilent) return Task.FromResult<object?>(null);
        _wasSilent = levels.IsSilent;
        return Task.FromResult<object?>(levels);
    }

    protected override void DisposeCore() => _meter.Dispose();

    private void RefreshDevices()
    {
        if (DateTime.UtcNow < _nextRefresh) return;
        _nextRefresh = DateTime.UtcNow + RefreshInterval;
        try
        {
            _meter.Refresh();
        }
        catch (Exception ex)
        {
            AppLog.Error("Afspeelapparaten opvragen mislukt", ex);
        }
    }
}
