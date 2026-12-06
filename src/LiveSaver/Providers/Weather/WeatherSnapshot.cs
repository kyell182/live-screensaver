namespace LiveSaver.Providers.Weather;

public sealed record WeatherSnapshot(
    string City,
    double Temperature,
    double FeelsLike,
    int Humidity,
    double WindSpeed,
    int Code,
    bool IsDay,
    IReadOnlyList<DailyForecast> Daily);

public sealed record DailyForecast(string Date, int Code, double Max, double Min, int RainChance);
