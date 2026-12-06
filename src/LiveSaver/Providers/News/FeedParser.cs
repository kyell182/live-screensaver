using System.Xml.Linq;

namespace LiveSaver.Providers.News;

public sealed record NewsItem(string Title, DateTimeOffset? Published);

public sealed record NewsFeed(string Source, IReadOnlyList<NewsItem> Items);

/// <summary>Leest zowel RSS 2.0 als Atom.</summary>
public static class FeedParser
{
    private static readonly XNamespace Atom = "http://www.w3.org/2005/Atom";

    public static NewsFeed Parse(string xml, int maxItems)
    {
        var doc = XDocument.Parse(xml);
        var channel = doc.Root?.Element("channel");

        return channel is not null ? ParseRss(channel, maxItems) : ParseAtom(doc.Root, maxItems);
    }

    private static NewsFeed ParseRss(XElement channel, int maxItems) => new(
        channel.Element("title")?.Value.Trim() ?? "Nieuws",
        channel.Elements("item")
            .Take(maxItems)
            .Select(i => new NewsItem(i.Element("title")?.Value.Trim() ?? "", ParseDate(i.Element("pubDate")?.Value)))
            .ToList());

    private static NewsFeed ParseAtom(XElement? feed, int maxItems) => new(
        feed?.Element(Atom + "title")?.Value.Trim() ?? "Nieuws",
        (feed?.Elements(Atom + "entry") ?? Enumerable.Empty<XElement>())
            .Take(maxItems)
            .Select(e => new NewsItem(
                e.Element(Atom + "title")?.Value.Trim() ?? "",
                ParseDate(e.Element(Atom + "updated")?.Value ?? e.Element(Atom + "published")?.Value)))
            .ToList());

    private static DateTimeOffset? ParseDate(string? value) =>
        DateTimeOffset.TryParse(value, out var date) ? date : null;
}
