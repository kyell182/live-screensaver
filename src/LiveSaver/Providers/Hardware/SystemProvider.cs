using LiveSaver.Providers.Abstractions;

namespace LiveSaver.Providers.Hardware;

public sealed record SystemSnapshot(
    string MachineName,
    double? Cpu,
    double? Gpu,
    MemoryInfo? Memory,
    double UptimeSeconds);

/// <summary>CPU, GPU, geheugen en uptime, elke 2 seconden.</summary>
public sealed class SystemProvider : DataProviderBase
{
    private readonly CpuSampler _cpu = new();
    private readonly GpuSampler _gpu = new();

    public SystemProvider() : base(SourceIds.System, TimeSpan.FromSeconds(2)) { }

    public override Task<object?> FetchAsync(CancellationToken ct)
    {
        var snapshot = new SystemSnapshot(
            Environment.MachineName,
            _cpu.Sample(),
            _gpu.Sample(),
            MemoryReader.Read(),
            Environment.TickCount64 / 1000.0);

        return Task.FromResult<object?>(snapshot);
    }

    protected override void DisposeCore()
    {
        _cpu.Dispose();
        _gpu.Dispose();
    }
}
