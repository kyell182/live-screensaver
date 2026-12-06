using LiveSaver.Infrastructure;
using LiveSaver.Providers.Abstractions;
using LiveSaver.Settings;

namespace LiveSaver.Providers.News;

/// <summary>Koppen uit een RSS- of Atom-feed naar keuze.</summary>
public sealed class NewsProvider : DataProviderBase
{
    private readonly NewsOptions _options;

    public NewsProvider(NewsOptions options) : base(SourceIds.News, TimeSpan.FromMinutes(15))
        => _options = options;

    public override async Task<object?> FetchAsync(CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(_options.FeedUrl)) return null;

        var xml = await SharedHttp.Client.GetStringAsync(_options.FeedUrl.Trim(), ct);
        return FeedParser.Parse(xml, Math.Clamp(_options.MaxItems, 1, 20));
    }
}
