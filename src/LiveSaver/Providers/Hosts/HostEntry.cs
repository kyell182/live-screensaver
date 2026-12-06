namespace LiveSaver.Providers.Hosts;

public sealed record HostEntry(string Name, string Address)
{
    /// <summary>Leest "Naam=host" of gewoon "host".</summary>
    public static HostEntry? Parse(string line)
    {
        var trimmed = line.Trim();
        if (trimmed.Length == 0 || trimmed.StartsWith('#')) return null;

        var parts = trimmed.Split('=', 2, StringSplitOptions.TrimEntries);
        return parts.Length == 2 && parts[1].Length > 0
            ? new HostEntry(parts[0], parts[1])
            : new HostEntry(trimmed, trimmed);
    }
}

public sealed record HostStatus(string Name, string Address, bool Online, long? Milliseconds);
