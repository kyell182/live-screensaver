namespace LiveSaver.Providers.Proxmox.History;

/// <summary>Eén meetpunt: tijd (Unix-seconden), CPU en geheugen in %, netwerk in bytes per seconde.</summary>
public sealed record HistoryPoint(long Time, double? Cpu, double? Memory, double? NetIn, double? NetOut);

/// <param name="Kind">"node", "qemu" (VM) of "lxc" (container).</param>
public sealed record HistorySeries(string Name, string Kind, int? Id, IReadOnlyList<HistoryPoint> Points);

/// <summary>Wat de widget Proxmox-grafieken krijgt: de nodes en de drukste VM's/containers.</summary>
public sealed record ProxmoxHistory(string Timeframe, IReadOnlyList<HistorySeries> Nodes, IReadOnlyList<HistorySeries> Guests);
