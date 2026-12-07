using System.Windows;
using LiveSaver.Data;
using LiveSaver.Infrastructure;
using LiveSaver.Input;
using LiveSaver.Providers.Abstractions;
using LiveSaver.Screens;
using LiveSaver.Settings;
using LiveSaver.Updates;
using LiveSaver.Web;
using LiveSaver.Widgets;

namespace LiveSaver.Startup;

/// <summary>De echte schermbeveiliging: één venster per scherm, gedeelde gegevens, stoppen bij invoer.</summary>
public sealed class SaverMode : IAppMode
{
    private readonly bool _lockOnExit;
    private readonly List<SaverWindow> _windows = [];
    private SingleInstanceGuard? _guard;
    private InputWatcher? _input;
    private DataHub? _hub;
    private readonly CancellationTokenSource _updateCts = new();
    private Task? _update;

    public SaverMode(bool lockOnExit) => _lockOnExit = lockOnExit;

    public void Start()
    {
        _guard = SingleInstanceGuard.TryAcquire("LiveSaver.Saver");
        if (_guard is null)
        {
            AppLog.Info("Er draait al een schermbeveiliging, deze start niet");
            Application.Current.Shutdown();
            return;
        }

        var settings = new SettingsStore().Load();
        var policy = new MonitorLayoutPolicy(settings);
        var monitors = MonitorEnumerator.GetAll();
        var theme = ThemeCatalog.Find(settings.Appearance.ThemeId);

        _hub = new DataHub(CreateProviders(settings, policy, monitors), Application.Current.Dispatcher);

        foreach (var monitor in monitors)
            OpenWindow(monitor, settings, policy, theme);

        AppLog.Info($"{_windows.Count} scherm(en) getoond na {StartupClock.ElapsedMs} ms");

        _input = new InputWatcher(settings.Behaviour.MouseMoveThreshold);
        _input.UserReturned += Stop;
        _input.Start();
        _hub.Start();

        if (settings.Behaviour.AutoUpdate)
            _update = Task.Run(() => new UpdateService().RunDailyAsync(_updateCts.Token));
    }

    public void Dispose()
    {
        FinishUpdate();
        _input?.Dispose();
        _hub?.Dispose();
        _guard?.Dispose();
        if (_lockOnExit) WorkstationLock.Lock();
    }

    private void OpenWindow(MonitorInfo monitor, SaverSettings settings, MonitorLayoutPolicy policy, ThemeInfo? theme)
    {
        var window = new SaverWindow(monitor, blockScreensaver: _lockOnExit);
        _windows.Add(window);
        window.Show();

        var layout = policy.LayoutFor(monitor);
        if (layout == MonitorLayout.Black || theme is null || _hub is null) return;

        var config = PageConfig.Create(settings, monitor, layout, policy.PlacementsFor(monitor));
        _ = window.LoadThemeAsync(theme, _hub, config);
    }

    private static IReadOnlyList<IDataProvider> CreateProviders(
        SaverSettings settings, MonitorLayoutPolicy policy, IEnumerable<MonitorInfo> monitors)
    {
        var sources = monitors
            .SelectMany(m => policy.PlacementsFor(m))
            .Select(p => WidgetCatalog.Find(p.Id)?.Source)
            .OfType<string>();

        return new ProviderFactory(settings).CreateFor(sources);
    }

    /// <summary>
    /// Een lopende download wordt afgebroken; een update die al bestanden aan het vervangen is,
    /// mag eerst afwerken (de vensters zijn dan al dicht, je merkt er niets van).
    /// </summary>
    private void FinishUpdate()
    {
        if (_update is null) return;
        _updateCts.Cancel();
        _update.Wait(TimeSpan.FromSeconds(20));
    }

    private void Stop()
    {
        AppLog.Info("Gebruiker terug, schermbeveiliging stopt");
        foreach (var window in _windows) window.Close();
        Application.Current.Shutdown();
    }
}
