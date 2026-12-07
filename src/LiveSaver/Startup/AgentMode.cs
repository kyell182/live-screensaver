using System.Diagnostics;
using System.Windows;
using LiveSaver.Agent;
using LiveSaver.Infrastructure;
using LiveSaver.Input;
using LiveSaver.Install;

namespace LiveSaver.Startup;

/// <summary>
/// Snel vergrendelen (/agent): blijft op de achtergrond, vangt Ctrl+Alt+L zelf op en toont dan meteen
/// het live vergrendelscherm dat al klaarstaat. Luistert ook naar seintjes van andere LiveSaver-processen.
/// </summary>
public sealed class AgentMode : IAppMode
{
    private SingleInstanceGuard? _guard;
    private GlobalHotkey? _hotkey;
    private ReadyScreen? _screen;
    private AgentUpdates? _updates;
    private readonly List<IDisposable> _listeners = [];
    private bool _disposed;
    private bool _restartPending;

    public void Start()
    {
        _guard = SingleInstanceGuard.TryAcquire(AgentSignals.MutexName);
        if (_guard is null)
        {
            AppLog.Info("Achtergrondproces draait al");
            Application.Current.Shutdown();
            return;
        }

        var dispatcher = Application.Current.Dispatcher;
        _screen = new ReadyScreen(dispatcher);
        _screen.Hidden += () => { if (_restartPending) Restart(); };
        RegisterHotkey();

        _listeners.Add(new SignalListener(AgentSignals.Show, dispatcher, _screen.Show));
        _listeners.Add(new SignalListener(AgentSignals.Quit, dispatcher, Quit));
        _listeners.Add(new SignalListener(AgentSignals.Restart, dispatcher, Restart));

        _updates = new AgentUpdates();
        _updates.Start();
        AppLog.Info($"Achtergrondproces klaar (snel vergrendelen) na {StartupClock.ElapsedMs} ms");
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _updates?.Dispose();
        foreach (var listener in _listeners) listener.Dispose();
        _hotkey?.Dispose();
        _screen?.Dispose();
        _guard?.Dispose();
    }

    /// <summary>Lukt het niet (een ander programma gebruikt Ctrl+Alt+L), dan houdt de snelkoppeling de sneltoets.</summary>
    private void RegisterHotkey()
    {
        _hotkey = new GlobalHotkey('L');
        if (_hotkey.IsRegistered)
        {
            _hotkey.Pressed += () => _screen?.Show();
            LockShortcut.SetHotkey(enabled: false);
        }
        else
        {
            AppLog.Info("Ctrl+Alt+L is al in gebruik door een ander programma; de snelkoppeling houdt de sneltoets");
            LockShortcut.SetHotkey(enabled: true);
        }
    }

    private void Quit()
    {
        AppLog.Info("Achtergrondproces stopt");
        Application.Current.Shutdown();
    }

    /// <summary>Na een update: eerst alles vrijgeven (ook de mutex), dan de nieuwe versie starten.</summary>
    private void Restart()
    {
        if (_screen?.IsShowing == true)
        {
            _restartPending = true; // niet midden in een vergrendeling: na het vergrendelen herstarten
            return;
        }
        AppLog.Info("Achtergrondproces herstart (nieuwe versie)");
        Dispose();
        Process.Start(new ProcessStartInfo(AgentControl.ExePath, "/agent") { UseShellExecute = false });
        Application.Current.Shutdown();
    }
}
