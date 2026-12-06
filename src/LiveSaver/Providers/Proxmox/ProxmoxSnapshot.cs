using System.Text.Json;

namespace LiveSaver.Providers.Proxmox;

public sealed record ProxmoxNode(string Name, bool Online, double CpuPercent, double MemoryPercent, double UptimeSeconds);

public sealed record ProxmoxSnapshot(IReadOnlyList<ProxmoxNode> Nodes, int GuestsRunning, int GuestsTotal)
{
    public static ProxmoxSnapshot From(JsonElement nodes, JsonElement guests)
    {
        var nodeList = nodes.EnumerateArray().Select(ToNode).ToList();
        var guestList = guests.EnumerateArray().ToList();
        var running = guestList.Count(g => Text(g, "status") == "running");
        return new ProxmoxSnapshot(nodeList, running, guestList.Count);
    }

    private static ProxmoxNode ToNode(JsonElement n)
    {
        var maxMem = Number(n, "maxmem");
        return new ProxmoxNode(
            Text(n, "node") ?? "?",
            Text(n, "status") == "online",
            Number(n, "cpu") * 100,
            maxMem > 0 ? Number(n, "mem") * 100 / maxMem : 0,
            Number(n, "uptime"));
    }

    private static string? Text(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.String ? v.GetString() : null;

    private static double Number(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDouble() : 0;
}
