using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace LiveSaver.Providers.Network;

/// <summary>Hulpmethodes om de "echte" netwerkkaarten te vinden (geen loopback of tunnels).</summary>
public static class ActiveAdapters
{
    public static List<NetworkInterface> List() =>
        NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => n.OperationalStatus == OperationalStatus.Up
                        && n.NetworkInterfaceType is not (NetworkInterfaceType.Loopback or NetworkInterfaceType.Tunnel))
            .ToList();

    public static NetworkInterface? WithGateway(IEnumerable<NetworkInterface> adapters) =>
        adapters.FirstOrDefault(n => n.GetIPProperties().GatewayAddresses
            .Any(g => g.Address.AddressFamily == AddressFamily.InterNetwork && !g.Address.Equals(System.Net.IPAddress.Any)));

    public static string? Ipv4Of(NetworkInterface? adapter) =>
        adapter?.GetIPProperties().UnicastAddresses
            .FirstOrDefault(a => a.Address.AddressFamily == AddressFamily.InterNetwork)
            ?.Address.ToString();
}
