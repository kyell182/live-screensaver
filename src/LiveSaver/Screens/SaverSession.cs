using System.Windows;
using LiveSaver.Data;
using LiveSaver.Input;
using LiveSaver.Providers.Abstractions;
using LiveSaver.Settings;
using LiveSaver.Web;
using LiveSaver.Widgets;

namespace LiveSaver.Screens;

/// <summary>
/// Eén live scherm over alle monitoren: de vensters, de gedeelde gegevens en het opvangen van de
/// gebruiker die terugkomt. De gewone schermbeveiliging toont het meteen; het achtergrondproces
/// zet het buiten beeld klaar (<see cref="Open"/> met parked) en toont het bij Ctrl+Alt+L.
/// </summary>
public sealed class SaverSession : IDisposable
{
    private readonly SaverSettings _settings;
    private readonly bool _lockMode;
    private readonly List<SaverWindow> _windows = [];
    private DataHub? _hub;
    private InputWatcher? _input;
    private bool _disposed;

    /// <param name="lockMode">Live vergrendelen: de schermbeveiliging van Windows tegenhouden zolang dit toont.</param>
    public SaverSession(SaverSettings settings, bool lockMode)
    {
        _settings = settings;
        _lockMode = lockMode;
    }

    public event Action? UserReturned;
    public bool IsShowing { get; private set; }
    public int WindowCount => _windows.Count;

    /// <summary>Vensters en gegevens opzetten; parked = buiten beeld klaarzetten in plaats van tonen.</summary>
    public void Open(bool parked)
    {
        var policy = new MonitorLayoutPolicy(_settings);
        var monitors = MonitorEnumerator.GetAll();
        var themes = monitors.ToDictionary(m => m, ThemeFor);

        _hub = new DataHub(CreateProviders(policy, themes), Application.Current.Dispatcher);
        foreach (var monitor in monitors) OpenWindow(monitor, policy, themes[monitor], parked);
        _hub.Start();

        if (!parked) StartWatching();
    }

    /// <summary>Klaargezette vensters tonen.</summary>
    public void Show()
    {
        foreach (var window in _windows) window.Present();
        StartWatching();
    }

    /// <summary>Weer buiten beeld zetten (gegevens blijven lopen, zodat het volgende keer meteen klopt).</summary>
    public void Hide()
    {
        StopWatching();
        foreach (var window in _windows) window.Park();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        StopWatching();
        foreach (var window in _windows) window.Close();
        _windows.Clear();
        _hub?.Dispose();
    }

    private void StartWatching()
    {
        StopWatching();
        _input = new InputWatcher(_settings.Behaviour.WakeOnMouse);
        _input.UserReturned += () => UserReturned?.Invoke();
        _input.Start();
        IsShowing = true;
    }

    private void StopWatching()
    {
        _input?.Dispose();
        _input = null;
        IsShowing = false;
    }

    private void OpenWindow(MonitorInfo monitor, MonitorLayoutPolicy policy, ThemeInfo? theme, bool parked)
    {
        var window = new SaverWindow(monitor, blockScreensaver: _lockMode, parked: parked);
        _windows.Add(window);
        window.Show();

        var layout = policy.LayoutFor(monitor);
        if (layout == MonitorLayout.Black || theme is null || _hub is null) return;

        var config = PageConfig.Create(_settings, monitor, layout, policy.PlacementsFor(monitor), locked: _lockMode);
        _ = window.LoadThemeAsync(theme, _hub, config);
    }

    /// <summary>Thema van dit scherm: een eigen keuze (tabblad Schermen) of het thema uit Uiterlijk.</summary>
    private ThemeInfo? ThemeFor(MonitorInfo monitor) =>
        ThemeCatalog.Find(_settings.Monitors.ThemeFor(monitor.DeviceName, _settings.Appearance.ThemeId));

    /// <summary>Bronnen van de geplaatste widgets, plus wat de thema's zelf vragen (bv. "audio").</summary>
    private IReadOnlyList<IDataProvider> CreateProviders(MonitorLayoutPolicy policy, IReadOnlyDictionary<MonitorInfo, ThemeInfo?> themes)
    {
        var widgetSources = themes.Keys
            .Where(m => policy.LayoutFor(m) != MonitorLayout.Black)
            .SelectMany(m => policy.PlacementsFor(m))
            .Select(p => WidgetCatalog.Find(p.Id)?.Source)
            .OfType<string>();
        var themeSources = themes
            .Where(t => policy.LayoutFor(t.Key) != MonitorLayout.Black)
            .SelectMany(t => t.Value?.Sources ?? Array.Empty<string>());

        var backgroundSources = _settings.Appearance.AudioBackground ? new[] { SourceIds.Audio } : Array.Empty<string>();
        return new ProviderFactory(_settings).CreateFor(widgetSources.Concat(themeSources).Concat(backgroundSources));
    }
}
