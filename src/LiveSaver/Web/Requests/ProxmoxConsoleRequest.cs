using System.Text.Json;
using LiveSaver.Providers.Proxmox;
using LiveSaver.Providers.Proxmox.Console;
using LiveSaver.Settings;
using LiveSaver.Web.Relay;

namespace LiveSaver.Web.Requests;

/// <summary>
/// "proxmox-console": de pagina vraagt het scherm van een VM of container ({ vm: "101" of "naam" }).
/// LiveSaver vraagt een VNC-ticket met de API-token uit Bronnen en zet de lokale brug klaar.
/// Antwoord: { url: "ws://127.0.0.1:…", password, name }.
/// </summary>
public static class ProxmoxConsoleRequest
{
    public static async Task<object> HandleAsync(JsonElement message, CancellationToken ct)
    {
        var wanted = message.TryGetProperty("vm", out var vm) ? vm.GetString() ?? "" : "";
        if (wanted.Trim().Length == 0) throw new ArgumentException("Vul in welke VM (nummer of naam).");

        using var client = ProxmoxClient.Create(new SettingsStore().Load().Proxmox)
                           ?? throw new InvalidOperationException("Vul eerst Proxmox in bij Bronnen (adres en API-token).");
        var guest = await ProxmoxGuest.FindAsync(client, wanted, ct);
        var ticket = await VncTicket.OpenAsync(client, guest, ct);

        var target = new RelayTarget(
            ticket.WebSocket,
            new Dictionary<string, string> { ["Authorization"] = client.Authorization },
            client.IgnoresCertificateErrors);
        return new { url = LocalRelay.Shared.Open(target), password = ticket.Password, name = guest.Name };
    }
}
