using System.Windows.Threading;
using LiveSaver.Infrastructure;

namespace LiveSaver.Settings;

/// <summary>Meldt (op de UI-thread, even uitgesteld) dat settings.json gewijzigd is, bv. na Opslaan in het instellingenvenster.</summary>
public sealed class SettingsWatcher : IDisposable
{
    private readonly FileSystemWatcher _watcher;
    private readonly DispatcherTimer _debounce;

    public SettingsWatcher(Dispatcher dispatcher)
    {
        _debounce = new DispatcherTimer(TimeSpan.FromSeconds(2), DispatcherPriority.Background, (_, _) => Fire(), dispatcher);
        _debounce.Stop();

        _watcher = new FileSystemWatcher(Path.GetDirectoryName(AppPaths.SettingsFile)!, Path.GetFileName(AppPaths.SettingsFile))
        {
            NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName | NotifyFilters.Size,
            EnableRaisingEvents = true
        };
        _watcher.Changed += (_, _) => dispatcher.InvokeAsync(Restart);
        _watcher.Created += (_, _) => dispatcher.InvokeAsync(Restart);
        _watcher.Renamed += (_, _) => dispatcher.InvokeAsync(Restart);
    }

    public event Action? Changed;

    public void Dispose()
    {
        _watcher.Dispose();
        _debounce.Stop();
    }

    private void Restart()
    {
        _debounce.Stop();
        _debounce.Start();
    }

    private void Fire()
    {
        _debounce.Stop();
        Changed?.Invoke();
    }
}
