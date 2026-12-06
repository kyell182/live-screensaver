namespace LiveSaver.Providers.Calendar;

/// <summary>Zet een (eventueel herhalende) afspraak om naar de concrete afspraken binnen een periode.</summary>
public static class RecurrenceExpander
{
    private const int SafetyLimit = 5000;

    public static IEnumerable<CalendarEvent> Expand(IcsEvent source, DateTime from, DateTime to)
    {
        var ev = source.Event;
        var rule = string.IsNullOrEmpty(source.RecurrenceRule) ? null : RecurrenceRule.Parse(source.RecurrenceRule);

        if (rule is null)
        {
            if (Overlaps(ev.Start, ev.End, from, to)) yield return ev;
            yield break;
        }

        var duration = ev.End - ev.Start;
        var index = 0;
        foreach (var start in rule.Occurrences(ev.Start))
        {
            index++;
            if (index > SafetyLimit || start > to) yield break;
            if (rule.Until is { } until && start > until) yield break;
            if (rule.Count is { } count && index > count) yield break;

            var end = start + duration;
            if (Overlaps(start, end, from, to)) yield return ev with { Start = start, End = end };
        }
    }

    private static bool Overlaps(DateTime start, DateTime? end, DateTime from, DateTime to) =>
        start <= to && (end ?? start) >= from;
}
