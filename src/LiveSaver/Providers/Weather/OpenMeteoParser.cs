using System.Text.Json;

namespace LiveSaver.Providers.Weather;

/// <summary>Leest het antwoord van de Open-Meteo forecast-API.</summary>
public static class OpenMeteoParser
{
    public static WeatherSnapshot Parse(string json, string city)
    {
        using var doc = JsonDocument.Parse(json);
        var current = doc.RootElement.GetProperty("current");

        return new WeatherSnapshot(
            city,
            current.GetProperty("temperature_2m").GetDouble(),
            current.GetProperty("apparent_temperature").GetDouble(),
            (int)Math.Round(current.GetProperty("relative_humidity_2m").GetDouble()),
            current.GetProperty("wind_speed_10m").GetDouble(),
            current.GetProperty("weather_code").GetInt32(),
            current.GetProperty("is_day").GetInt32() == 1,
            ParseDaily(doc.RootElement.GetProperty("daily")));
    }

    private static List<DailyForecast> ParseDaily(JsonElement daily)
    {
        var dates = daily.GetProperty("time");
        var codes = daily.GetProperty("weather_code");
        var max = daily.GetProperty("temperature_2m_max");
        var min = daily.GetProperty("temperature_2m_min");
        var rain = daily.GetProperty("precipitation_probability_max");

        var result = new List<DailyForecast>();
        for (var i = 0; i < dates.GetArrayLength(); i++)
        {
            result.Add(new DailyForecast(
                dates[i].GetString() ?? "",
                codes[i].GetInt32(),
                max[i].GetDouble(),
                min[i].GetDouble(),
                rain[i].ValueKind == JsonValueKind.Number ? (int)Math.Round(rain[i].GetDouble()) : 0));
        }
        return result;
    }
}
