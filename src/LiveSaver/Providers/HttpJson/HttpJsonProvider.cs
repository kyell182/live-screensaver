using System.Text.Json;
using LiveSaver.Plugins;
using LiveSaver.Providers.Abstractions;

namespace LiveSaver.Providers.HttpJson;

/// <summary>
/// Algemene bron voor plugins: haalt periodiek JSON op van een URL (met optionele headers,
/// bv. een Home Assistant-token) en geeft die ongewijzigd door aan de widget.
/// </summary>
public sealed class HttpJsonProvider : DataProviderBase
{
    private static readonly TimeSpan MinimumInterval = TimeSpan.FromSeconds(5);

    private readonly PluginSource _source;
    private readonly HttpClient _http;

    public HttpJsonProvider(string sourceId, PluginSource source)
        : base(sourceId, Max(TimeSpan.FromSeconds(source.IntervalSeconds), MinimumInterval))
    {
        _source = source;
        _http = HttpClientFactory.Create(source.IgnoreCertificateErrors);
    }

    public override async Task<object?> FetchAsync(CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, _source.Url);
        foreach (var (name, value) in _source.Headers)
            request.Headers.TryAddWithoutValidation(name, value);

        using var response = await _http.SendAsync(request, ct);
        response.EnsureSuccessStatusCode();

        var body = await response.Content.ReadAsStringAsync(ct);
        using var doc = JsonDocument.Parse(body);
        return doc.RootElement.Clone();
    }

    protected override void DisposeCore() => _http.Dispose();

    private static TimeSpan Max(TimeSpan a, TimeSpan b) => a > b ? a : b;
}
