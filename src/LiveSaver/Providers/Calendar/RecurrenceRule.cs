namespace LiveSaver.Providers.Calendar;

/// <summary>
/// Vereenvoudigde RRULE: FREQ (DAILY/WEEKLY/MONTHLY/YEARLY), INTERVAL, COUNT, UNTIL en BYDAY bij WEEKLY.
/// Genoeg voor lesroosters en wekelijkse afspraken.
/// </summary>
public sealed class RecurrenceRule
{
    private static readonly string[] DayCodes = ["MO", "TU", "WE", "TH", "FR", "SA", "SU"];

    private RecurrenceRule(string frequency, int interval, int? count, DateTime? until, IReadOnlyList<int> weekDays)
    {
        Frequency = frequency;
        Interval = Math.Max(1, interval);
        Count = count;
        Until = until;
        WeekDays = weekDays;
    }

    public string Frequency { get; }
    public int Interval { get; }
    public int? Count { get; }
    public DateTime? Until { get; }

    /// <summary>Dagen als 0 = maandag ... 6 = zondag.</summary>
    public IReadOnlyList<int> WeekDays { get; }

    public static RecurrenceRule? Parse(string rule)
    {
        var parts = rule.Split(';', StringSplitOptions.RemoveEmptyEntries)
            .Select(p => p.Split('=', 2))
            .Where(p => p.Length == 2)
            .ToDictionary(p => p[0].ToUpperInvariant(), p => p[1], StringComparer.OrdinalIgnoreCase);

        if (!parts.TryGetValue("FREQ", out var freq)) return null;

        var interval = parts.TryGetValue("INTERVAL", out var i) && int.TryParse(i, out var iv) ? iv : 1;
        int? count = parts.TryGetValue("COUNT", out var c) && int.TryParse(c, out var cv) ? cv : null;
        DateTime? until = parts.TryGetValue("UNTIL", out var u) ? IcsDateParser.Parse("", u)?.Date : null;
        var days = parts.TryGetValue("BYDAY", out var d) ? ParseDays(d) : new List<int>();

        return new RecurrenceRule(freq.ToUpperInvariant(), interval, count, until, days);
    }

    /// <summary>Alle starttijden vanaf de eerste, oneindig; de aanroeper stopt zelf.</summary>
    public IEnumerable<DateTime> Occurrences(DateTime first) => Frequency switch
    {
        "DAILY" => Step(first, n => first.AddDays(n * Interval)),
        "WEEKLY" when WeekDays.Count > 0 => WeeklyByDay(first),
        "WEEKLY" => Step(first, n => first.AddDays(7 * n * Interval)),
        "MONTHLY" => Step(first, n => first.AddMonths(n * Interval)),
        "YEARLY" => Step(first, n => first.AddYears(n * Interval)),
        _ => new[] { first }
    };

    private static IEnumerable<DateTime> Step(DateTime first, Func<int, DateTime> next)
    {
        for (var n = 0; ; n++) yield return next(n);
    }

    private IEnumerable<DateTime> WeeklyByDay(DateTime first)
    {
        var mondayOffset = ((int)first.DayOfWeek + 6) % 7;
        var weekStart = first.Date.AddDays(-mondayOffset);

        for (var week = 0; ; week += Interval)
        {
            foreach (var day in WeekDays)
            {
                var candidate = weekStart.AddDays(week * 7 + day).Add(first.TimeOfDay);
                if (candidate >= first) yield return candidate;
            }
        }
    }

    private static List<int> ParseDays(string value) =>
        value.Split(',')
            .Where(code => code.Trim().Length >= 2)
            .Select(code => Array.IndexOf(DayCodes, code.Trim()[^2..].ToUpperInvariant()))
            .Where(index => index >= 0)
            .Distinct()
            .Order()
            .ToList();
}
