using System.Net.NetworkInformation;
using System.Net.Sockets;
using LiveSaver.Settings;

namespace LiveSaver.Providers.Network;

/// <summary>Maakt van één interface een <see cref="InterfaceInfo"/>, en laat weg wat de gebruiker niet wil tonen.</summary>
public sealed class InterfaceReader
{
    private readonly NetworkOptions _options;
    private readonly WifiDetails _wifi = new();

    public InterfaceReader(NetworkOptions options) => _options = options;

    public InterfaceInfo Read(AdapterEntry entry, bool isMain, (double Down, double Up) rate)
    {
        var ip = entry.Adapter.GetIPProperties();
        var wifi = entry.Kind == AdapterKind.Wifi ? _wifi.For(entry.Id) : null;

        return new InterfaceInfo(
            entry.Name,
            entry.Kind.ToString().ToLowerInvariant(),
            isMain,
            _options.ShowIpv4 ? Ipv4(ip) : null,
            _options.ShowIpv6 ? Ipv6(ip) : null,
            _options.ShowMac ? Mac(entry.Adapter) : null,
            _options.ShowGatewayDns ? Gateway(ip) : null,
            _options.ShowGatewayDns ? Dns(ip) : null,
            _options.ShowLinkSpeed && entry.Adapter.Speed > 0 ? entry.Adapter.Speed : null,
            _options.ShowWifiName ? wifi?.Ssid : null,
            wifi?.Bars,
            rate.Down,
            rate.Up);
    }

    /// <summary>IPv4-adres van een interface (ook gebruikt voor de samenvatting).</summary>
    public string? Ipv4Of(NetworkInterface adapter) => _options.ShowIpv4 ? Ipv4(adapter.GetIPProperties()) : null;

    private static string? Ipv4(IPInterfaceProperties ip) =>
        ip.UnicastAddresses.FirstOrDefault(a => a.Address.AddressFamily == AddressFamily.InterNetwork) is { } a
            ? $"{a.Address}/{a.PrefixLength}"
            : null;

    private static string? Ipv6(IPInterfaceProperties ip) =>
        ip.UnicastAddresses
            .Where(a => a.Address.AddressFamily == AddressFamily.InterNetworkV6 && !a.Address.IsIPv6LinkLocal)
            .Select(a => a.Address.ToString())
            .FirstOrDefault();

    private static string? Mac(NetworkInterface adapter)
    {
        var bytes = adapter.GetPhysicalAddress().GetAddressBytes();
        return bytes.Length == 0 ? null : string.Join(":", bytes.Select(b => b.ToString("X2")));
    }

    private static string? Gateway(IPInterfaceProperties ip) =>
        ip.GatewayAddresses.FirstOrDefault(g => g.Address.AddressFamily == AddressFamily.InterNetwork)?.Address.ToString();

    private static List<string> Dns(IPInterfaceProperties ip) =>
        ip.DnsAddresses.Where(d => d.AddressFamily == AddressFamily.InterNetwork).Take(2).Select(d => d.ToString()).ToList();
}
