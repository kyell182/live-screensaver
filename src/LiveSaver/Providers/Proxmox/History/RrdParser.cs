using System.Text.Json;

namespace LiveSaver.Providers.Proxmox.History;

/// <summary>
/// Zet een "rrddata"-antwoord van Proxmox om naar meetpunten. Nodes geven memused/memtotal, VM's mem/maxmem.
/// Te veel punten worden samengevoegd tot <see cref="MaxPoints"/> (gemiddeld), genoeg voor een vloeiende lijn.
/// </summary>
public static class RrdParser
{
    public const int MaxPoints = 60;

    public static IReadOnlyList<HistoryPoint> Parse(JsonElement data)
    {
        if (data.ValueKind != JsonValueKind.Array) return [];
        var points = data.EnumerateArray()
            .Select(ToPoint)
            .Where(p => p is not null && (p.Cpu is not null || p.Memory is not null))
            .Cast<HistoryPoint>()
            .OrderBy(p => p.Time)
            .ToList();
        return Thin(points);
    }

    private static HistoryPoint? ToPoint(JsonElement e)
    {
        if (Number(e, "time") is not { } time) return null;
        var memory = Percent(Number(e, "memused") ?? Number(e, "mem"), Number(e, "memtotal") ?? Number(e, "maxmem"));
        return new HistoryPoint((long)time, Number(e, "cpu") * 100, memory, Number(e, "netin"), Number(e, "netout"));
    }

    private static IReadOnlyList<HistoryPoint> Thin(List<HistoryPoint> points)
    {
        if (points.Count <= MaxPoints) return points;
        var size = (int)Math.Ceiling(points.Count / (double)MaxPoints);
        return points.Chunk(size).Select(chunk => new HistoryPoint(
            chunk[^1].Time,
            Average(chunk, p => p.Cpu),
            Average(chunk, p => p.Memory),
            Average(chunk, p => p.NetIn),
            Average(chunk, p => p.NetOut))).ToList();
    }

    private static double? Average(HistoryPoint[] chunk, Func<HistoryPoint, double?> pick)
    {
        var values = chunk.Select(pick).OfType<double>().ToList();
        return values.Count == 0 ? null : values.Average();
    }

    private static double? Percent(double? used, double? total) => used is { } u && total is > 0 ? u * 100 / total : null;

    private static double? Number(JsonElement e, string name) =>
        e.TryGetProperty(name, out var v) && v.ValueKind == JsonValueKind.Number ? v.GetDouble() : null;
}
