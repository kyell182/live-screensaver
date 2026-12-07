using System.Net.NetworkInformation;
using System.Text.RegularExpressions;

namespace LiveSaver.Providers.Network;

public enum AdapterKind { Ethernet, Wifi, Vpn, Virtual }

/// <summary>Zegt wat voor interface iets is, op basis van type en naam/omschrijving van de driver.</summary>
public static partial class AdapterClassifier
{
    public static AdapterKind Classify(NetworkInterface adapter)
    {
        var text = $"{adapter.Name} {adapter.Description}";
        if (Vpn().IsMatch(text) || adapter.NetworkInterfaceType == NetworkInterfaceType.Ppp) return AdapterKind.Vpn;
        if (Virtual().IsMatch(text)) return AdapterKind.Virtual;
        return adapter.NetworkInterfaceType switch
        {
            NetworkInterfaceType.Wireless80211 => AdapterKind.Wifi,
            NetworkInterfaceType.Ethernet or NetworkInterfaceType.GigabitEthernet or NetworkInterfaceType.FastEthernetT
                or NetworkInterfaceType.FastEthernetFx or NetworkInterfaceType.Ethernet3Megabit => AdapterKind.Ethernet,
            _ => AdapterKind.Virtual
        };
    }

    /// <summary>Tunnels die Windows zelf maakt (Teredo, ISATAP, ...) tellen niet mee.</summary>
    public static bool IsIgnored(NetworkInterface adapter) =>
        adapter.NetworkInterfaceType == NetworkInterfaceType.Loopback || SystemTunnel().IsMatch(adapter.Description);

    [GeneratedRegex("tailscale|wireguard|netbird|\\bwt0\\b|zerotier|openvpn|tap-windows|wintun|anyconnect|fortinet|globalprotect|\\bvpn\\b", RegexOptions.IgnoreCase)]
    private static partial Regex Vpn();

    [GeneratedRegex("hyper-v|vethernet|virtualbox|vmware|wsl|docker|npcap|bluetooth|loopback|wi-fi direct|virtual", RegexOptions.IgnoreCase)]
    private static partial Regex Virtual();

    [GeneratedRegex("teredo|isatap|6to4|ip-https", RegexOptions.IgnoreCase)]
    private static partial Regex SystemTunnel();
}
