namespace LiveSaver.Providers.Network;

/// <summary>Wat de netwerkwidget krijgt. Velden die de gebruiker verborgen heeft, zijn null.</summary>
/// <param name="Adapter">Naam van de hoofdverbinding (met gateway).</param>
/// <param name="HiddenCount">Aantal actieve interfaces die niet getoond worden.</param>
public sealed record NetworkSnapshot(
    string? Adapter, string? Ipv4, double DownBytesPerSec, double UpBytesPerSec, bool Online,
    IReadOnlyList<InterfaceInfo> Interfaces, int HiddenCount);

public sealed record InterfaceInfo(
    string Name,
    string Kind,
    bool IsMain,
    string? Ipv4,
    string? Ipv6,
    string? Mac,
    string? Gateway,
    IReadOnlyList<string>? Dns,
    long? LinkBitsPerSec,
    string? Ssid,
    int? SignalBars,
    double DownBytesPerSec,
    double UpBytesPerSec);
