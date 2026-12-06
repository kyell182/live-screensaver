using System.Text.Json;

namespace LiveSaver.Providers.Proxmox;

/// <summary>Praat met de Proxmox VE API via een API-token (Datacenter → Permissions → API Tokens).</summary>
public sealed class ProxmoxClient : IDisposable
{
    private readonly HttpClient _http;

    public ProxmoxClient(string baseUrl, string tokenId, string secret, bool ignoreCertificateErrors)
    {
        var handler = new HttpClientHandler();
        if (ignoreCertificateErrors)
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

        _http = new HttpClient(handler)
        {
            BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/api2/json/"),
            Timeout = TimeSpan.FromSeconds(10)
        };
        // Proxmox wil exact "PVEAPIToken=gebruiker@realm!tokennaam=geheim" (met = en zonder spatie).
        _http.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", $"PVEAPIToken={tokenId}={secret}");
    }

    /// <summary>Geeft het "data"-veld van een API-antwoord terug.</summary>
    public async Task<JsonElement> GetDataAsync(string path, CancellationToken ct)
    {
        using var response = await _http.GetAsync(path, ct);
        response.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
        return doc.RootElement.GetProperty("data").Clone();
    }

    public void Dispose() => _http.Dispose();
}
