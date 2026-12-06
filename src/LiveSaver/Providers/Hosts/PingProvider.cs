using System.Net.NetworkInformation;
using LiveSaver.Providers.Abstractions;
using LiveSaver.Settings;

namespace LiveSaver.Providers.Hosts;

/// <summary>Pingt je apparaten (server, NAS, Pi's, router) en meldt of ze online zijn.</summary>
public sealed class PingProvider : DataProviderBase
{
    private const int TimeoutMs = 1500;
    private readonly IReadOnlyList<HostEntry> _hosts;

    public PingProvider(HostsOptions options) : base(SourceIds.Ping, TimeSpan.FromSeconds(30))
        => _hosts = options.Hosts.Select(HostEntry.Parse).OfType<HostEntry>().ToList();

    public override async Task<object?> FetchAsync(CancellationToken ct)
    {
        if (_hosts.Count == 0) return null;
        var results = await Task.WhenAll(_hosts.Select(CheckAsync));
        return new { hosts = results };
    }

    private static async Task<HostStatus> CheckAsync(HostEntry host)
    {
        try
        {
            using var ping = new System.Net.NetworkInformation.Ping();
            var reply = await ping.SendPingAsync(host.Address, TimeoutMs);
            var online = reply.Status == IPStatus.Success;
            return new HostStatus(host.Name, host.Address, online, online ? reply.RoundtripTime : null);
        }
        catch
        {
            return new HostStatus(host.Name, host.Address, false, null);
        }
    }
}
