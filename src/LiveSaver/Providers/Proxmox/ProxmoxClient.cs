using System.Text.Json;
using LiveSaver.Settings;

namespace LiveSaver.Providers.Proxmox;

/// <summary>Praat met de Proxmox VE API via een API-token (Datacenter → Permissions → API Tokens).</summary>
public sealed class ProxmoxClient : IDisposable
{
    private readonly HttpClient _http;

    public ProxmoxClient(string baseUrl, string tokenId, string secret, bool ignoreCertificateErrors)
    {
        ServerUri = new Uri(baseUrl.TrimEnd('/') + "/");
        // Proxmox wil exact "PVEAPIToken=gebruiker@realm!tokennaam=geheim" (met = en zonder spatie).
        Authorization = $"PVEAPIToken={tokenId}={secret}";
        IgnoresCertificateErrors = ignoreCertificateErrors;

        var handler = new HttpClientHandler();
        if (ignoreCertificateErrors)
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
        _http = new HttpClient(handler)
        {
            BaseAddress = new Uri(ServerUri, "api2/json/"),
            Timeout = TimeSpan.FromSeconds(10)
        };
        _http.DefaultRequestHeaders.TryAddWithoutValidation("Authorization", Authorization);
    }

    /// <summary>Bv. https://192.168.0.10:8006/</summary>
    public Uri ServerUri { get; }

    /// <summary>Waarde voor de Authorization-header (ook voor de console-websocket).</summary>
    public string Authorization { get; }

    public bool IgnoresCertificateErrors { get; }

    /// <summary>Een client uit de instellingen (tabblad Bronnen), of null zolang die niet volledig zijn.</summary>
    public static ProxmoxClient? Create(ProxmoxOptions options)
    {
        var secret = SecretProtector.Unprotect(options.ProtectedSecret);
        return string.IsNullOrWhiteSpace(options.BaseUrl) || string.IsNullOrWhiteSpace(options.TokenId) || secret.Length == 0
            ? null
            : new ProxmoxClient(options.BaseUrl, options.TokenId, secret, options.IgnoreCertificateErrors);
    }

    /// <summary>Geeft het "data"-veld van een API-antwoord terug.</summary>
    public async Task<JsonElement> GetDataAsync(string path, CancellationToken ct)
    {
        using var response = await _http.GetAsync(path, ct);
        return await DataAsync(response, ct);
    }

    /// <summary>POST met formuliervelden (zoals de Proxmox-API verwacht); geeft het "data"-veld terug.</summary>
    public async Task<JsonElement> PostDataAsync(string path, IReadOnlyDictionary<string, string> form, CancellationToken ct)
    {
        using var content = new FormUrlEncodedContent(form);
        using var response = await _http.PostAsync(path, content, ct);
        return await DataAsync(response, ct);
    }

    public void Dispose() => _http.Dispose();

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, CancellationToken ct)
    {
        if ((int)response.StatusCode == 403)
            throw new UnauthorizedAccessException("De API-token mag dit niet (controleer de rechten in Proxmox).");
        response.EnsureSuccessStatusCode();
        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
        return doc.RootElement.GetProperty("data").Clone();
    }
}
