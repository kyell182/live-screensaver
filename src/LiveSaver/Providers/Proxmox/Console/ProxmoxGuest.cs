using System.Text.Json;

namespace LiveSaver.Providers.Proxmox.Console;

/// <summary>Een VM ("qemu") of container ("lxc") op een node.</summary>
public sealed record ProxmoxGuest(string Node, string Kind, int Id, string Name, bool Running)
{
    /// <summary>Pad in de API, bv. "nodes/pve/qemu/101".</summary>
    public string ApiPath => $"nodes/{Node}/{Kind}/{Id}";

    /// <summary>Zoekt op nummer ("101") of naam ("minecraft", hoofdletters maken niet uit).</summary>
    public static async Task<ProxmoxGuest> FindAsync(ProxmoxClient client, string idOrName, CancellationToken ct)
    {
        var wanted = idOrName.Trim();
        var resources = await client.GetDataAsync("cluster/resources?type=vm", ct);
        var guest = resources.EnumerateArray()
            .Select(From)
            .FirstOrDefault(g => g.Id.ToString() == wanted || string.Equals(g.Name, wanted, StringComparison.OrdinalIgnoreCase));
        return guest ?? throw new KeyNotFoundException($"Geen VM of container '{wanted}' gevonden in Proxmox.");
    }

    private static ProxmoxGuest From(JsonElement e) => new(
        Text(e, "node") ?? "",
        Text(e, "type") ?? "qemu",
        e.TryGetProperty("vmid", out var id) && id.ValueKind == JsonValueKind.Number ? id.GetInt32() : 0,
        Text(e, "name") ?? "",
        Text(e, "status") == "running");

    private static string? Text(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;
}
