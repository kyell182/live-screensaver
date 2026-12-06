using System.Globalization;

namespace LiveSaver.Providers.Calendar;

/// <summary>Zet iCal-datums (20261207, 20261207T100000Z, TZID=...) om naar lokale tijd.</summary>
public static class IcsDateParser
{
    public static (DateTime Date, bool AllDay)? Parse(string parameters, string value)
    {
        value = value.Trim();

        if (value.Length == 8 && TryExact(value, "yyyyMMdd", out var date))
            return (date, true);

        var isUtc = value.EndsWith('Z');
        if (!TryExact(value.TrimEnd('Z'), "yyyyMMdd'T'HHmmss", out var dateTime))
            return null;

        if (isUtc)
            return (DateTime.SpecifyKind(dateTime, DateTimeKind.Utc).ToLocalTime(), false);

        var zone = FindZone(parameters);
        return zone is null
            ? (dateTime, false)
            : (TimeZoneInfo.ConvertTime(dateTime, zone, TimeZoneInfo.Local), false);
    }

    private static bool TryExact(string text, string format, out DateTime result) =>
        DateTime.TryParseExact(text, format, CultureInfo.InvariantCulture, DateTimeStyles.None, out result);

    private static TimeZoneInfo? FindZone(string parameters)
    {
        var tzid = parameters.Split(';')
            .FirstOrDefault(p => p.StartsWith("TZID=", StringComparison.OrdinalIgnoreCase))?[5..].Trim('"');
        if (string.IsNullOrEmpty(tzid)) return null;

        try { return TimeZoneInfo.FindSystemTimeZoneById(tzid); }
        catch { return null; } // onbekende zone: behandel als lokale tijd
    }
}
