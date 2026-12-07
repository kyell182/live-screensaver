using System.Windows;
using LiveSaver.Agent;
using LiveSaver.Infrastructure;
using LiveSaver.Screens;
using LiveSaver.Settings;
using LiveSaver.Updates;

namespace LiveSaver.Startup;

/// <summary>
/// De schermbeveiliging (/s) of live vergrendelen (/lock): één venster per scherm, stoppen bij invoer.
/// Draait het achtergrondproces (snel vergrendelen), dan geeft /lock het gewoon door en stopt meteen.
/// </summary>
public sealed class SaverMode : IAppMode
{
    private readonly bool _lockOnExit;
    private SingleInstanceGuard? _guard;
    private SaverSession? _session;
    private readonly CancellationTokenSource _updateCts = new();
    private Task? _update;
    private bool _handedOff;

    public SaverMode(bool lockOnExit) => _lockOnExit = lockOnExit;

    public void Start()
    {
        if (_lockOnExit && AgentSignals.TrySend(AgentSignals.Show))
        {
            _handedOff = true;
            AppLog.Info("Doorgegeven aan het achtergrondproces (snel vergrendelen)");
            Application.Current.Shutdown();
            return;
        }

        _guard = SingleInstanceGuard.TryAcquire("LiveSaver.Saver");
        if (_guard is null)
        {
            AppLog.Info("Er draait al een schermbeveiliging, deze start niet");
            Application.Current.Shutdown();
            return;
        }

        var settings = new SettingsStore().Load();
        _session = new SaverSession(settings, lockMode: _lockOnExit);
        _session.UserReturned += Stop;
        _session.Open(parked: false);
        AppLog.Info($"{_session.WindowCount} scherm(en) getoond na {StartupClock.ElapsedMs} ms");

        if (settings.Behaviour.AutoUpdate)
            _update = Task.Run(() => new UpdateService().RunDailyAsync(_updateCts.Token));
    }

    public void Dispose()
    {
        if (_handedOff) return;
        _session?.Dispose();
        FinishUpdate();
        _guard?.Dispose();
        if (_lockOnExit && _guard is not null) WorkstationLock.Lock();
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
        _session?.Dispose();
        Application.Current.Shutdown();
    }
}
