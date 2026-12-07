using LiveSaver.Providers.Abstractions;
using LiveSaver.Settings;

namespace LiveSaver.Providers.Network;

/// <summary>
/// Alle actieve netwerkinterfaces (ethernet, wifi, VPN zoals Tailscale/NetBird) met hun snelheid,
/// plus een samenvatting. Wat in de instellingen verborgen is, wordt hier al weggelaten.
/// </summary>
public sealed class NetworkProvider : DataProviderBase
{
    private readonly NetworkOptions _options;
    private readonly InterfaceRates _rates = new();
    private readonly InterfaceReader _reader;

    public NetworkProvider(NetworkOptions options) : base(SourceIds.Network, TimeSpan.FromSeconds(2))
    {
        _options = options;
        _reader = new InterfaceReader(options);
    }

    public override Task<object?> FetchAsync(CancellationToken ct)
    {
        var active = AdapterCatalog.All().Where(a => a.IsUp).ToList();
        var main = active.FirstOrDefault(a => a.HasGateway && a.Kind != AdapterKind.Vpn) ?? active.FirstOrDefault(a => a.HasGateway);

        // Snelheden van álle actieve interfaces meten, zodat de tellers kloppen als je er een weer aanzet.
        var rates = active.ToDictionary(a => a.Id, a => _rates.Measure(a.Adapter));
        var visible = active.Where(a => AdapterCatalog.IsVisible(a, _options)).ToList();

        var interfaces = visible
            .OrderByDescending(a => a == main).ThenBy(a => a.Kind).ThenBy(a => a.Name)
            .Select(a => _reader.Read(a, a == main, rates[a.Id]))
            .ToList();

        // Totaal enkel over fysieke verbindingen: VPN-verkeer loopt er ook al over (anders dubbel geteld).
        var physical = active.Where(a => a.Kind is AdapterKind.Ethernet or AdapterKind.Wifi).ToList();
        var snapshot = new NetworkSnapshot(
            main?.Name,
            main is null ? null : _reader.Ipv4Of(main.Adapter),
            physical.Sum(a => rates[a.Id].Down),
            physical.Sum(a => rates[a.Id].Up),
            main is not null,
            interfaces,
            active.Count - visible.Count);
        return Task.FromResult<object?>(snapshot);
    }
}
