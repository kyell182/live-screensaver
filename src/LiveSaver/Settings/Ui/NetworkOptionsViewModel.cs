using LiveSaver.Providers.Network;

namespace LiveSaver.Settings.Ui;

/// <summary>Kaart "Netwerk" in het tabblad Bronnen: welke interfaces en welke gegevens de netwerkwidget toont.</summary>
public sealed class NetworkOptionsViewModel
{
    private readonly NetworkOptions _o;

    public NetworkOptionsViewModel(NetworkOptions options)
    {
        _o = options;
        Interfaces = AdapterCatalog.All()
            .OrderBy(a => a.Kind).ThenBy(a => a.Name)
            .Select(a => new NetworkInterfaceChoice(a, options))
            .ToList();
    }

    public IReadOnlyList<NetworkInterfaceChoice> Interfaces { get; }

    public bool ShowIpv4 { get => _o.ShowIpv4; set => _o.ShowIpv4 = value; }
    public bool ShowIpv6 { get => _o.ShowIpv6; set => _o.ShowIpv6 = value; }
    public bool ShowMac { get => _o.ShowMac; set => _o.ShowMac = value; }
    public bool ShowGatewayDns { get => _o.ShowGatewayDns; set => _o.ShowGatewayDns = value; }
    public bool ShowWifiName { get => _o.ShowWifiName; set => _o.ShowWifiName = value; }
    public bool ShowLinkSpeed { get => _o.ShowLinkSpeed; set => _o.ShowLinkSpeed = value; }
}

/// <summary>Eén interface met een vinkje "tonen".</summary>
public sealed class NetworkInterfaceChoice
{
    private readonly AdapterEntry _entry;
    private readonly NetworkOptions _options;

    public NetworkInterfaceChoice(AdapterEntry entry, NetworkOptions options)
    {
        _entry = entry;
        _options = options;
    }

    public string Name => _entry.Name;

    public string Detail => $"{KindLabel(_entry.Kind)}{(_entry.IsUp ? "" : " · niet verbonden")} · {_entry.Adapter.Description}";

    public bool Visible
    {
        get => AdapterCatalog.IsVisible(_entry, _options);
        set => _options.InterfaceVisibility[_entry.Id] = value;
    }

    private static string KindLabel(AdapterKind kind) => kind switch
    {
        AdapterKind.Ethernet => "Kabel",
        AdapterKind.Wifi => "Wifi",
        AdapterKind.Vpn => "VPN",
        _ => "Virtueel"
    };
}
