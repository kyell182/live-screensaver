using System.Text.Json;

namespace LiveSaver.Providers.Proxmox.Console;

/// <summary>
/// Toegang tot het scherm van een VM: Proxmox opent een VNC-poort en geeft een ticket (ook het VNC-wachtwoord).
/// Eenmalig en kort geldig: voor elke nieuwe verbinding een nieuw ticket. De API-token heeft het recht VM.Console nodig.
/// </summary>
public sealed record VncTicket(Uri WebSocket, string Password)
{
    public static async Task<VncTicket> OpenAsync(ProxmoxClient client, ProxmoxGuest guest, CancellationToken ct)
    {
        if (!guest.Running) throw new InvalidOperationException($"{guest.Name} staat uit.");

        var data = await client.PostDataAsync($"{guest.ApiPath}/vncproxy", new Dictionary<string, string> { ["websocket"] = "1" }, ct);
        var port = data.GetProperty("port").ValueKind == JsonValueKind.Number
            ? data.GetProperty("port").GetInt32().ToString()
            : data.GetProperty("port").GetString() ?? "";
        var ticket = data.GetProperty("ticket").GetString() ?? "";

        var server = client.ServerUri;
        var scheme = server.Scheme == "https" ? "wss" : "ws";
        var url = new Uri($"{scheme}://{server.Authority}/api2/json/{guest.ApiPath}/vncwebsocket" +
                          $"?port={Uri.EscapeDataString(port)}&vncticket={Uri.EscapeDataString(ticket)}");
        return new VncTicket(url, ticket);
    }
}
