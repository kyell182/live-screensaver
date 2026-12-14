using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using LiveSaver.Providers.HttpJson;
using LiveSaver.Settings;

namespace LiveSaver.Plugins.Pairing;

/// <summary>
/// Koppelt een plugin-exemplaar met een code, zoals een tv bij een monitor (zie <see cref="PluginPairingDefinition"/>):
/// code vragen, tonen, wachten tot iemand hem intypt en dan het token versleuteld bewaren.
/// </summary>
public sealed class PluginPairing : IDisposable
{
    private readonly PluginWidget _plugin;
    private readonly PluginPairingDefinition _definition;
    private readonly PluginValues _values;
    private readonly HttpClient _http;

    public PluginPairing(SaverSettings settings, PluginWidget plugin)
    {
        _plugin = plugin;
        _definition = plugin.Manifest.Pairing ?? throw new InvalidOperationException($"{plugin.Id} kan niet koppelen");
        _values = new PluginValues(settings, plugin);
        _http = HttpClientFactory.Create(PluginCertificates.Allows(settings, plugin));
    }

    /// <summary>Vraagt een nieuwe code. Geeft de code om te tonen en het geheim om mee te wachten.</summary>
    /// <exception cref="PairingException">Met een uitleg die je zo kunt tonen.</exception>
    public async Task<(string Code, string Secret)> StartAsync(CancellationToken ct)
    {
        var url = Address(_definition.Start);
        using var response = await SendAsync(new HttpRequestMessage(HttpMethod.Post, url), ct);
        if (!response.IsSuccessStatusCode)
            throw new PairingException(await ProblemAsync(response, ct));

        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
        var code = Text(json.RootElement, "code");
        var secret = Text(json.RootElement, "secret");
        if (code is null || secret is null) throw new PairingException("De server gaf geen code terug.");
        return (code, secret);
    }

    /// <summary>Wacht tot iemand de code intypt en bewaart dan het token in het veld uit "store".</summary>
    public async Task<PairingResult> WaitAsync(string secret, CancellationToken ct)
    {
        var url = Address(_definition.Poll);
        var interval = TimeSpan.FromSeconds(Math.Clamp(_definition.IntervalSeconds, 1, 30));
        try
        {
            while (true)
            {
                await Task.Delay(interval, ct);
                var request = new HttpRequestMessage(HttpMethod.Get, url);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", secret);
                using var response = await SendAsync(request, ct);
                if (response.StatusCode is HttpStatusCode.NotFound or HttpStatusCode.Gone) return PairingResult.Expired;
                if (!response.IsSuccessStatusCode) continue; // even niet bereikbaar: blijven proberen

                using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
                if (Text(json.RootElement, "token") is not { } token) continue;
                Store(token);
                return PairingResult.Paired;
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            return PairingResult.Cancelled;
        }
    }

    public void Dispose() => _http.Dispose();

    private void Store(string token)
    {
        var field = _plugin.Manifest.Settings.FirstOrDefault(f => f.Key == _definition.Store)
                    ?? throw new PairingException($"Veld '{_definition.Store}' bestaat niet in widget.json.");
        _values.Set(field, token);
    }

    private string Address(string template) =>
        _values.Fill(template, trimTrailingSlash: true) is { } url && Uri.IsWellFormedUriString(url, UriKind.Absolute)
            ? url
            : throw new PairingException("Vul eerst het adres in.");

    private async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
    {
        try
        {
            return await _http.SendAsync(request, ct);
        }
        catch (HttpRequestException ex)
        {
            throw new PairingException(ex.InnerException is System.Security.Authentication.AuthenticationException
                ? "Het certificaat van de server wordt niet vertrouwd. Zet het vinkje voor een zelfondertekend certificaat aan."
                : $"De server is niet bereikbaar ({ex.Message}).");
        }
        catch (TaskCanceledException) when (!ct.IsCancellationRequested)
        {
            throw new PairingException("De server antwoordt niet.");
        }
    }

    private static async Task<string> ProblemAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var body = await response.Content.ReadAsStringAsync(ct);
        try
        {
            using var json = JsonDocument.Parse(body);
            if (Text(json.RootElement, "detail") is { } detail) return detail;
        }
        catch (JsonException) { }
        return $"De server weigerde ({(int)response.StatusCode} {response.ReasonPhrase}).";
    }

    private static string? Text(JsonElement root, string name) =>
        root.ValueKind == JsonValueKind.Object && root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
}

/// <summary>Koppelen lukte niet; de boodschap kun je zo tonen.</summary>
public sealed class PairingException(string message) : Exception(message);
