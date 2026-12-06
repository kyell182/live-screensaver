using LiveSaver.Infrastructure;
using LiveSaver.Providers.Abstractions;
using LiveSaver.Settings;

namespace LiveSaver.Providers.Calendar;

/// <summary>Komende afspraken uit één of meer iCal-links (Google, Outlook, school, ...).</summary>
public sealed class CalendarProvider : DataProviderBase
{
    private const int MaxEvents = 8;
    private readonly CalendarOptions _options;

    public CalendarProvider(CalendarOptions options) : base(SourceIds.Calendar, TimeSpan.FromMinutes(15))
        => _options = options;

    public override async Task<object?> FetchAsync(CancellationToken ct)
    {
        var from = DateTime.Now.Date;
        var to = from.AddDays(Math.Max(1, _options.DaysAhead));
        var all = new List<CalendarEvent>();

        foreach (var url in _options.IcsUrls.Where(u => !string.IsNullOrWhiteSpace(u)))
            all.AddRange(await LoadAsync(url, from, to, ct));

        var upcoming = all
            .Where(e => (e.End ?? e.Start) >= DateTime.Now || e.AllDay && e.Start.Date == DateTime.Today)
            .OrderBy(e => e.Start)
            .Take(MaxEvents)
            .ToList();

        return new { events = upcoming };
    }

    private static async Task<IEnumerable<CalendarEvent>> LoadAsync(string url, DateTime from, DateTime to, CancellationToken ct)
    {
        try
        {
            var normalized = url.Trim().Replace("webcal://", "https://", StringComparison.OrdinalIgnoreCase);
            var ics = await SharedHttp.Client.GetStringAsync(normalized, ct);
            return IcsParser.Parse(ics).SelectMany(e => RecurrenceExpander.Expand(e, from, to)).ToList();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            AppLog.Error($"Agenda kon niet geladen worden ({url})", ex);
            return [];
        }
    }
}
