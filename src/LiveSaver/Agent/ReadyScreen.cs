using System.Diagnostics;
using System.Windows.Threading;
using LiveSaver.Infrastructure;
using LiveSaver.Screens;
using LiveSaver.Settings;
using LiveSaver.Startup;
using Microsoft.Win32;

namespace LiveSaver.Agent;

/// <summary>
/// Het live vergrendelscherm dat het achtergrondproces klaar houdt: buiten beeld, met gegevens die
/// gewoon doorlopen. Ctrl+Alt+L toont het meteen; bij terugkomen wordt Windows vergrendeld en gaat het
/// weer buiten beeld. Na gewijzigde instellingen of schermen wordt het opnieuw opgebouwd.
/// </summary>
public sealed class ReadyScreen : IDisposable
{
    private readonly Dispatcher _dispatcher;
    private readonly SettingsWatcher _settingsWatcher;
    private SaverSession? _session;
    private bool _stale;

    public ReadyScreen(Dispatcher dispatcher)
    {
        _dispatcher = dispatcher;
        _settingsWatcher = new SettingsWatcher(dispatcher);
        _settingsWatcher.Changed += MarkStale;
        SystemEvents.DisplaySettingsChanged += OnDisplaysChanged;
        Rebuild(parked: true);
    }

    public bool IsShowing => _session is { IsShowing: true };

    /// <summary>Het scherm is weer weg (gebruiker terug, Windows vergrendeld).</summary>
    public event Action? Hidden;

    public void Show()
    {
        if (_session is { IsShowing: true }) return;

        var clock = Stopwatch.StartNew();
        if (_session is null || _stale) Rebuild(parked: false);
        else _session.Show();
        AppLog.Info($"Live vergrendelscherm getoond in {clock.ElapsedMilliseconds} ms");
    }

    public void Dispose()
    {
        SystemEvents.DisplaySettingsChanged -= OnDisplaysChanged;
        _settingsWatcher.Dispose();
        _session?.Dispose();
        _session = null;
    }

    private void OnUserReturned()
    {
        AppLog.Info("Gebruiker terug, Windows wordt vergrendeld");
        _session?.Hide();
        WorkstationLock.Lock();
        if (_stale) Rebuild(parked: true);
        Hidden?.Invoke();
    }

    private void OnDisplaysChanged(object? sender, EventArgs e) => _dispatcher.InvokeAsync(MarkStale);

    /// <summary>Instellingen of schermen veranderd: nu opnieuw klaarzetten, of na het tonen als het net zichtbaar is.</summary>
    private void MarkStale()
    {
        _stale = true;
        if (_session is not { IsShowing: true }) Rebuild(parked: true);
    }

    private void Rebuild(bool parked)
    {
        _session?.Dispose();
        _session = new SaverSession(new SettingsStore().Load(), lockMode: true);
        _session.UserReturned += OnUserReturned;
        _session.Open(parked);
        _stale = false;
    }
}
