using System.Text.Json;
using LiveSaver.Providers.Abstractions;
using LiveSaver.Settings;

namespace LiveSaver.Providers.Proxmox.History;

/// <summary>
/// Verloop van CPU, geheugen en netwerk over het laatste uur (de RRD-gegevens die Proxmox zelf bijhoudt):
/// per node en voor de drukste draaiende VM's en containers. Elke minuut.
/// </summary>
public sealed class ProxmoxHistoryProvider : DataProviderBase
{
    private const string Timeframe = "hour";
    private const int MostGuests = 4;
    private readonly ProxmoxClient? _client;

    public ProxmoxHistoryProvider(ProxmoxOptions options) : base(SourceIds.ProxmoxHistory, TimeSpan.FromMinutes(1)) =>
        _client = ProxmoxClient.Create(options);

    public override async Task<object?> FetchAsync(CancellationToken ct)
    {
        if (_client is null) return null;
        var resources = await _client.GetDataAsync("cluster/resources", ct);

        var nodes = new List<HistorySeries>();
        foreach (var node in resources.EnumerateArray().Where(r => Text(r, "type") == "node" && Text(r, "status") == "online"))
            nodes.Add(await SeriesAsync($"nodes/{Text(node, "node")}", Text(node, "node") ?? "?", "node", null, ct));

        var guests = new List<HistorySeries>();
        foreach (var guest in BusiestGuests(resources))
        {
            var kind = Text(guest, "type") ?? "qemu";
            var id = (int)(Number(guest, "vmid") ?? 0);
            var name = Text(guest, "name") ?? id.ToString();
            guests.Add(await SeriesAsync($"nodes/{Text(guest, "node")}/{kind}/{id}", name, kind, id, ct));
        }

        return new ProxmoxHistory(Timeframe, nodes, guests);
    }

    protected override void DisposeCore() => _client?.Dispose();

    private async Task<HistorySeries> SeriesAsync(string path, string name, string kind, int? id, CancellationToken ct)
    {
        var data = await _client!.GetDataAsync($"{path}/rrddata?timeframe={Timeframe}&cf=AVERAGE", ct);
        return new HistorySeries(name, kind, id, RrdParser.Parse(data));
    }

    private static IEnumerable<JsonElement> BusiestGuests(JsonElement resources) =>
        resources.EnumerateArray()
            .Where(r => Text(r, "type") is "qemu" or "lxc" && Text(r, "status") == "running" && Number(r, "template") != 1)
            .OrderByDescending(r => Number(r, "cpu") ?? 0)
            .Take(MostGuests);

    private static string? Text(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    private static double? Number(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDouble() : null;
}
