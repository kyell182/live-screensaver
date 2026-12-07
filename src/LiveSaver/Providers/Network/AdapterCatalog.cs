using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace LiveSaver.Providers.Network;

/// <summary>Een interface zoals de instellingen en de widget hem kennen.</summary>
public sealed record AdapterEntry(NetworkInterface Adapter, AdapterKind Kind)
{
    public string Id => Adapter.Id;
    public string Name => Adapter.Name;
    public bool IsUp => Adapter.OperationalStatus == OperationalStatus.Up;

    /// <summary>Heeft deze interface een standaardgateway (= de hoofdverbinding naar buiten)?</summary>
    public bool HasGateway => Adapter.GetIPProperties().GatewayAddresses
        .Any(g => g.Address.AddressFamily == AddressFamily.InterNetwork && !g.Address.Equals(System.Net.IPAddress.Any));
}

/// <summary>Alle netwerkinterfaces van deze pc, zonder loopback en systeemtunnels.</summary>
public static class AdapterCatalog
{
    public static List<AdapterEntry> All() =>
        NetworkInterface.GetAllNetworkInterfaces()
            .Where(n => !AdapterClassifier.IsIgnored(n))
            .Select(n => new AdapterEntry(n, AdapterClassifier.Classify(n)))
            .ToList();

    /// <summary>Standaard zichtbaar: alles behalve virtuele adapters (Hyper-V, WSL, VirtualBox, ...).</summary>
    public static bool IsVisible(AdapterEntry entry, Settings.NetworkOptions options) =>
        options.InterfaceVisibility.TryGetValue(entry.Id, out var visible) ? visible : entry.Kind != AdapterKind.Virtual;
}
