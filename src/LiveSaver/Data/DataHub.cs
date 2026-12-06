using System.Collections.Concurrent;
using System.Windows.Threading;
using LiveSaver.Infrastructure;
using LiveSaver.Providers.Abstractions;

namespace LiveSaver.Data;

/// <summary>
/// Laat elke provider op zijn eigen ritme lopen en verdeelt de resultaten over alle schermen.
/// Eén hub voor alle monitoren: gegevens worden dus maar één keer opgehaald.
/// </summary>
public sealed class DataHub : IDisposable
{
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(30);

    private readonly IReadOnlyList<IDataProvider> _providers;
    private readonly Dispatcher _dispatcher;
    private readonly CancellationTokenSource _cts = new();
    private readonly ConcurrentDictionary<string, DataUpdate> _latest = new();

    public DataHub(IReadOnlyList<IDataProvider> providers, Dispatcher dispatcher)
    {
        _providers = providers;
        _dispatcher = dispatcher;
    }

    /// <summary>Wordt altijd op de UI-thread opgeroepen.</summary>
    public event Action<DataUpdate>? Published;

    public void Start()
    {
        foreach (var provider in _providers)
            _ = Task.Run(() => RunAsync(provider, _cts.Token));
    }

    /// <summary>Laatst bekende waarde per bron, voor een pagina die net klaar is met laden.</summary>
    public IReadOnlyCollection<DataUpdate> Snapshot() => _latest.Values.ToList();

    public void Dispose()
    {
        _cts.Cancel();
        foreach (var provider in _providers) provider.Dispose();
    }

    private async Task RunAsync(IDataProvider provider, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            var delay = provider.Interval;
            try
            {
                if (await provider.FetchAsync(ct) is { } payload)
                    Publish(new DataUpdate(provider.SourceId, payload));
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                return;
            }
            catch (Exception ex)
            {
                AppLog.Error($"Bron '{provider.SourceId}' faalde", ex);
                if (RetryDelay < delay) delay = RetryDelay; // sneller opnieuw proberen na een fout
            }

            try { await Task.Delay(delay, ct); }
            catch (OperationCanceledException) { return; }
        }
    }

    private void Publish(DataUpdate update)
    {
        _latest[update.Source] = update;
        _dispatcher.InvokeAsync(() => Published?.Invoke(update));
    }
}
