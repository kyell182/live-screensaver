namespace LiveSaver.Providers.Calendar;

/// <summary>Minimale iCal-lezer: haalt titel, start, einde, locatie en herhaalregel uit elke VEVENT.</summary>
public static class IcsParser
{
    public static List<IcsEvent> Parse(string ics)
    {
        var events = new List<IcsEvent>();
        Dictionary<string, (string Params, string Value)>? current = null;

        foreach (var line in Unfold(ics))
        {
            if (line == "BEGIN:VEVENT") { current = new(StringComparer.OrdinalIgnoreCase); continue; }
            if (line == "END:VEVENT")
            {
                if (current is not null && ToEvent(current) is { } ev) events.Add(ev);
                current = null;
                continue;
            }
            if (current is not null && SplitProperty(line) is { } prop)
                current.TryAdd(prop.Name, (prop.Params, prop.Value));
        }
        return events;
    }

    private static IcsEvent? ToEvent(Dictionary<string, (string Params, string Value)> props)
    {
        if (!props.TryGetValue("DTSTART", out var startRaw)) return null;
        if (IcsDateParser.Parse(startRaw.Params, startRaw.Value) is not { } start) return null;

        DateTime? end = props.TryGetValue("DTEND", out var endRaw)
            ? IcsDateParser.Parse(endRaw.Params, endRaw.Value)?.Date
            : null;

        var title = Unescape(props.GetValueOrDefault("SUMMARY").Value) ?? "(geen titel)";
        var location = Unescape(props.GetValueOrDefault("LOCATION").Value);
        var rule = props.GetValueOrDefault("RRULE").Value;

        return new IcsEvent(new CalendarEvent(title, start.Date, end, start.AllDay, location), rule);
    }

    private static IEnumerable<string> Unfold(string ics)
    {
        var buffer = "";
        foreach (var raw in ics.Replace("\r\n", "\n").Split('\n'))
        {
            if (raw.StartsWith(' ') || raw.StartsWith('\t')) { buffer += raw[1..]; continue; }
            if (buffer.Length > 0) yield return buffer;
            buffer = raw;
        }
        if (buffer.Length > 0) yield return buffer;
    }

    private static (string Name, string Params, string Value)? SplitProperty(string line)
    {
        var colon = line.IndexOf(':');
        if (colon <= 0) return null;

        var head = line[..colon];
        var semicolon = head.IndexOf(';');
        return semicolon < 0
            ? (head, "", line[(colon + 1)..])
            : (head[..semicolon], head[(semicolon + 1)..], line[(colon + 1)..]);
    }

    private static string? Unescape(string? value) =>
        string.IsNullOrWhiteSpace(value)
            ? null
            : value.Replace("\\n", " ").Replace("\\N", " ").Replace("\\,", ",").Replace("\\;", ";").Replace("\\\\", "\\");
}
