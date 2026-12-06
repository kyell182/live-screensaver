using System.Diagnostics;

namespace LiveSaver.Providers.Hardware;

/// <summary>CPU-gebruik zoals Taakbeheer het toont ("% Processor Utility"), met terugval voor oudere Windows-versies.</summary>
public sealed class CpuSampler : IDisposable
{
    private readonly PerformanceCounter? _counter = CreateCounter();

    public double? Sample()
    {
        if (_counter is null) return null;
        try
        {
            return Math.Clamp(_counter.NextValue(), 0, 100);
        }
        catch
        {
            return null;
        }
    }

    public void Dispose() => _counter?.Dispose();

    private static PerformanceCounter? CreateCounter()
    {
        try
        {
            var counter = new PerformanceCounter("Processor Information", "% Processor Utility", "_Total", readOnly: true);
            counter.NextValue(); // eerste meting is altijd 0
            return counter;
        }
        catch
        {
            try
            {
                var fallback = new PerformanceCounter("Processor", "% Processor Time", "_Total", readOnly: true);
                fallback.NextValue();
                return fallback;
            }
            catch
            {
                return null;
            }
        }
    }
}
