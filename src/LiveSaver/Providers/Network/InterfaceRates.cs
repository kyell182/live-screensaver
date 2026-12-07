using System.Diagnostics;
using System.Net.NetworkInformation;

namespace LiveSaver.Providers.Network;

/// <summary>Houdt per interface de tellers bij en berekent download/upload in bytes per seconde.</summary>
public sealed class InterfaceRates
{
    private readonly Stopwatch _clock = Stopwatch.StartNew();
    private readonly Dictionary<string, (long Received, long Sent, TimeSpan Time)> _last = new();

    public (double Down, double Up) Measure(NetworkInterface adapter)
    {
        var stats = adapter.GetIPStatistics();
        var now = _clock.Elapsed;
        var current = (stats.BytesReceived, stats.BytesSent, now);

        if (!_last.TryGetValue(adapter.Id, out var previous))
        {
            _last[adapter.Id] = current;
            return (0, 0);
        }
        _last[adapter.Id] = current;

        var seconds = (now - previous.Time).TotalSeconds;
        if (seconds <= 0) return (0, 0);
        return (Math.Max(0, (stats.BytesReceived - previous.Received) / seconds),
                Math.Max(0, (stats.BytesSent - previous.Sent) / seconds));
    }
}
