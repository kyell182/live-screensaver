using System.Globalization;
using System.Text.Json;
using LiveSaver.Infrastructure;

namespace LiveSaver.Providers.Weather;

/// <summary>Zet een plaatsnaam om naar coördinaten via de gratis Open-Meteo geocoding-API.</summary>
public sealed class CityGeocoder
{
    private const string Endpoint = "https://geocoding-api.open-meteo.com/v1/search";

    public async Task<GeoLocation?> FindAsync(string city, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(city)) return null;

        var url = $"{Endpoint}?name={Uri.EscapeDataString(city)}&count=1&language=nl&format=json";
        using var doc = JsonDocument.Parse(await SharedHttp.Client.GetStringAsync(url, ct));

        if (!doc.RootElement.TryGetProperty("results", out var results) || results.GetArrayLength() == 0)
            return null;

        var first = results[0];
        return new GeoLocation(
            first.GetProperty("name").GetString() ?? city,
            first.GetProperty("latitude").GetDouble(),
            first.GetProperty("longitude").GetDouble());
    }

    public static string Format(double value) => value.ToString("0.####", CultureInfo.InvariantCulture);
}
