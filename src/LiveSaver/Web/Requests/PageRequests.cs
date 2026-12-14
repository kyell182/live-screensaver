using System.Text.Json;
using LiveSaver.Infrastructure;

namespace LiveSaver.Web.Requests;

/// <summary>
/// Vragen van de pagina aan het programma, met een antwoord. De pagina stuurt { type, id, ... } en krijgt
/// { type: "reply", id, ok, result | error } terug (zie LiveSaver.Bridge.request in bridge.js).
/// </summary>
public static class PageRequests
{
    private static readonly Dictionary<string, Func<JsonElement, CancellationToken, Task<object>>> Handlers = new()
    {
        ["proxmox-console"] = ProxmoxConsoleRequest.HandleAsync,
    };

    /// <summary>True als dit een vraag is die we kennen; het antwoord volgt later via <paramref name="reply"/>.</summary>
    public static bool TryHandle(string type, JsonElement message, Action<object> reply)
    {
        if (!Handlers.TryGetValue(type, out var handler)) return false;
        var id = message.TryGetProperty("id", out var i) && i.ValueKind == JsonValueKind.Number ? i.GetInt32() : 0;
        _ = AnswerAsync(handler, message, id, reply);
        return true;
    }

    // Loopt verder op de UI-thread (geen ConfigureAwait(false)): het antwoord moet daar naar de WebView.
    private static async Task AnswerAsync(Func<JsonElement, CancellationToken, Task<object>> handler, JsonElement message, int id, Action<object> reply)
    {
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(30));
            var result = await handler(message, timeout.Token);
            reply(new { type = "reply", id, ok = true, result });
        }
        catch (Exception ex)
        {
            AppLog.Info($"Vraag van de pagina mislukt: {ex.Message}");
            reply(new { type = "reply", id, ok = false, error = Explain(ex) });
        }
    }

    private static string Explain(Exception ex) => ex switch
    {
        OperationCanceledException => "Geen antwoord van de server.",
        HttpRequestException http when http.InnerException is System.Security.Authentication.AuthenticationException =>
            "Het certificaat van de server wordt niet vertrouwd (Bronnen → Proxmox → certificaatfouten negeren).",
        HttpRequestException => $"Server niet bereikbaar ({ex.Message}).",
        _ => ex.Message
    };
}
