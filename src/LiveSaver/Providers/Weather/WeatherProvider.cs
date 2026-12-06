using LiveSaver.Infrastructure;
using LiveSaver.Providers.Abstractions;
using LiveSaver.Settings;

namespace LiveSaver.Providers.Weather;

/// <summary>Actueel weer + 5 dagen verwachting via Open-Meteo (gratis, geen API-sleutel).</summary>
public sealed class WeatherProvider : DataProviderBase
{
    private const string Endpoint = "https://api.open-meteo.com/v1/forecast";
    private const string CurrentFields = "temperature_2m,apparent_temperature,relative_humidity_2m,weather_code,wind_speed_10m,is_day";
    private const string DailyFields = "weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max";

    private readonly WeatherOptions _options;
    private readonly CityGeocoder _geocoder = new();
    private GeoLocation? _location;

    public WeatherProvider(WeatherOptions options) : base(SourceIds.Weather, TimeSpan.FromMinutes(15))
        => _options = options;

    public override async Task<object?> FetchAsync(CancellationToken ct)
    {
        _location ??= await ResolveLocationAsync(ct);
        if (_location is null) return null;

        var url = $"{Endpoint}?latitude={CityGeocoder.Format(_location.Latitude)}" +
                  $"&longitude={CityGeocoder.Format(_location.Longitude)}" +
                  $"&current={CurrentFields}&daily={DailyFields}&timezone=auto&forecast_days=5";

        var json = await SharedHttp.Client.GetStringAsync(url, ct);
        return OpenMeteoParser.Parse(json, _location.Name);
    }

    private async Task<GeoLocation?> ResolveLocationAsync(CancellationToken ct)
    {
        if (_options.Latitude is { } lat && _options.Longitude is { } lon)
            return new GeoLocation(_options.City, lat, lon);

        var found = await _geocoder.FindAsync(_options.City, ct);
        if (found is null) AppLog.Error($"Plaats '{_options.City}' niet gevonden voor het weer");
        return found;
    }
}
