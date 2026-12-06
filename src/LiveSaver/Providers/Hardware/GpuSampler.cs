using System.Diagnostics;

namespace LiveSaver.Providers.Hardware;

/// <summary>
/// GPU-belasting (3D-engine) via de "GPU Engine"-tellers van Windows 10/11.
/// Processen komen en gaan, dus de lijst tellers wordt regelmatig vernieuwd.
/// </summary>
public sealed class GpuSampler : IDisposable
{
    private static readonly TimeSpan RefreshEvery = TimeSpan.FromSeconds(20);
    private List<PerformanceCounter> _counters = [];
    private DateTime _lastRefresh = DateTime.MinValue;
    private double? _last;

    public double? Sample()
    {
        try
        {
            if (RefreshIfNeeded()) return _last; // net opgewarmde tellers geven nog 0
            if (_counters.Count == 0) return null;

            _last = Math.Clamp(_counters.Sum(SafeValue), 0, 100);
            return _last;
        }
        catch
        {
            return null;
        }
    }

    public void Dispose() => DisposeCounters();

    private bool RefreshIfNeeded()
    {
        if (DateTime.UtcNow - _lastRefresh < RefreshEvery) return false;
        _lastRefresh = DateTime.UtcNow;

        DisposeCounters();
        if (!PerformanceCounterCategory.Exists("GPU Engine")) return true;

        _counters = new PerformanceCounterCategory("GPU Engine")
            .GetInstanceNames()
            .Where(name => name.EndsWith("engtype_3D", StringComparison.OrdinalIgnoreCase))
            .Select(name => new PerformanceCounter("GPU Engine", "Utilization Percentage", name, readOnly: true))
            .ToList();

        foreach (var counter in _counters) SafeValue(counter); // eerste meting opwarmen
        return true;
    }

    private static double SafeValue(PerformanceCounter counter)
    {
        try { return counter.NextValue(); }
        catch { return 0; } // proces is intussen afgesloten
    }

    private void DisposeCounters()
    {
        foreach (var counter in _counters) counter.Dispose();
        _counters = [];
    }
}
