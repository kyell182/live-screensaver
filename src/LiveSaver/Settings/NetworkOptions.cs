namespace LiveSaver.Settings;

/// <summary>
/// Wat de netwerkwidget mag tonen. Een schermbeveiliging ziet iedereen die voorbijloopt,
/// dus gevoelige gegevens (MAC, IPv6) staan standaard uit. Wat uit staat, verlaat de app niet.
/// </summary>
public sealed class NetworkOptions
{
    /// <summary>Per interface-id: tonen of niet. Ontbreekt een interface, dan geldt de standaard (virtuele niet, de rest wel).</summary>
    public Dictionary<string, bool> InterfaceVisibility { get; set; } = new();

    public bool ShowIpv4 { get; set; } = true;
    public bool ShowIpv6 { get; set; }
    public bool ShowMac { get; set; }
    public bool ShowGatewayDns { get; set; } = true;
    public bool ShowWifiName { get; set; } = true;
    public bool ShowLinkSpeed { get; set; } = true;
}
