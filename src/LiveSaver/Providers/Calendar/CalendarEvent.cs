namespace LiveSaver.Providers.Calendar;

public sealed record CalendarEvent(string Title, DateTime Start, DateTime? End, bool AllDay, string? Location);

/// <summary>Een VEVENT zoals gelezen uit het .ics-bestand, vóór herhalingen uitgerekend zijn.</summary>
public sealed record IcsEvent(CalendarEvent Event, string? RecurrenceRule);
