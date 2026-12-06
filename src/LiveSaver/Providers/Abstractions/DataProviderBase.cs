namespace LiveSaver.Providers.Abstractions;

/// <summary>Basisklasse met standaard Dispose; providers met resources overschrijven <see cref="DisposeCore"/>.</summary>
public abstract class DataProviderBase : IDataProvider
{
    private bool _disposed;

    protected DataProviderBase(string sourceId, TimeSpan interval)
    {
        SourceId = sourceId;
        Interval = interval;
    }

    public string SourceId { get; }
    public TimeSpan Interval { get; }

    public abstract Task<object?> FetchAsync(CancellationToken cancellationToken);

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        DisposeCore();
        GC.SuppressFinalize(this);
    }

    protected virtual void DisposeCore() { }
}
