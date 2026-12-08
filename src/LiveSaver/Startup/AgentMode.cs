using System.Diagnostics;
using System.Windows;
using System.Windows.Threading;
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
    private DispatcherTimer? _hotkeyRetry;
    private int _hotkeyAttempts;

    public void Start()
    {
        _guard = SingleInstanceGuard.TryAcquire(AgentSignals.MutexName);
        if (_guard is null)
        {
            AppLog.Info("Achtergrondproces draait al");
            Application.Current.Shutdown();
            return;
        }

        AppPaths.WebViewProfile = "WebView2-agent"; // eigen map, zie AppPaths.WebViewProfile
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
        _hotkeyRetry?.Stop();
        _hotkey?.Dispose();
        _screen?.Dispose();
        _guard?.Dispose();
    }

    /// <summary>
    /// Eerst de sneltoets van de snelkoppeling halen: Verkenner houdt Ctrl+Alt+L vast zolang de snelkoppeling
    /// hem heeft. Verkenner laat hem niet altijd meteen los, dus blijven we proberen (eerst elke 2 s, daarna
    /// elke 30 s). Tot dan werkt Ctrl+Alt+L gewoon via de snelkoppeling, die het seintje doorgeeft.
    /// </summary>
    private void RegisterHotkey()
    {
        _hotkey = new GlobalHotkey('L');
        _hotkey.Pressed += () => _screen?.Show();
        LockShortcut.SetHotkey(enabled: false);
        if (TryHotkey()) return;

        _hotkeyRetry = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        _hotkeyRetry.Tick += (_, _) =>
        {
            if (TryHotkey()) _hotkeyRetry?.Stop();
            else if (++_hotkeyAttempts == 15)
            {
                _hotkeyRetry!.Interval = TimeSpan.FromSeconds(30);
                AppLog.Info("Ctrl+Alt+L wordt nog vastgehouden (meestal door Verkenner tot die herstart of je opnieuw aanmeldt); " +
                            "tot dan werkt de sneltoets via de snelkoppeling");
            }
        };
        _hotkeyRetry.Start();
    }

    private bool TryHotkey()
    {
        if (_hotkey?.TryRegister() != true) return false;
        AppLog.Info("Ctrl+Alt+L aangemeld door het achtergrondproces");
        return true;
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
