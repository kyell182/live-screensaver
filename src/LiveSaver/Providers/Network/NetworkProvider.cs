using System.Diagnostics;
using System.Net.NetworkInformation;
using LiveSaver.Providers.Abstractions;

namespace LiveSaver.Providers.Network;

public sealed record NetworkSnapshot(string? Adapter, string? Ipv4, double DownBytesPerSec, double UpBytesPerSec, bool Online);

/// <summary>Download-/uploadsnelheid en IP-adres van de actieve netwerkkaart.</summary>
public sealed class NetworkProvider : DataProviderBase
{
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private long _lastReceived;
    private long _lastSent;
    private TimeSpan _lastTime;

    public NetworkProvider() : base(SourceIds.Network, TimeSpan.FromSeconds(2)) { }

    public override Task<object?> FetchAsync(CancellationToken ct)
    {
        var adapters = ActiveAdapters.List();
        var (received, sent) = TotalBytes(adapters);
        var now = _clock.Elapsed;
        var seconds = (now - _lastTime).TotalSeconds;

        var down = _lastTime == TimeSpan.Zero || seconds <= 0 ? 0 : Math.Max(0, (received - _lastReceived) / seconds);
        var up = _lastTime == TimeSpan.Zero || seconds <= 0 ? 0 : Math.Max(0, (sent - _lastSent) / seconds);
        (_lastReceived, _lastSent, _lastTime) = (received, sent, now);

        var main = ActiveAdapters.WithGateway(adapters);
        var snapshot = new NetworkSnapshot(main?.Name, ActiveAdapters.Ipv4Of(main), down, up, main is not null);
        return Task.FromResult<object?>(snapshot);
    }

    private static (long Received, long Sent) TotalBytes(IEnumerable<NetworkInterface> adapters)
    {
        long received = 0, sent = 0;
        foreach (var adapter in adapters)
        {
            var stats = adapter.GetIPStatistics();
            received += stats.BytesReceived;
            sent += stats.BytesSent;
        }
        return (received, sent);
    }
}
