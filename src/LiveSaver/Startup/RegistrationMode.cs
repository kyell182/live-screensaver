using System.Windows;
using LiveSaver.Infrastructure;
using LiveSaver.Agent;
using LiveSaver.Install;
using LiveSaver.Settings;

namespace LiveSaver.Startup;

/// <summary>
/// Zonder venster de schermbeveiliging instellen (/register) of weghalen (/unregister).
/// De installer roept dit aan na installeren en bij verwijderen.
/// </summary>
public sealed class RegistrationMode : IAppMode
{
    private const int DefaultTimeoutMinutes = 10;
    private readonly bool _register;

    public RegistrationMode(bool register) => _register = register;

    public void Start()
    {
        var exe = Environment.ProcessPath ?? throw new InvalidOperationException("Programmapad onbekend");
        var scr = AppInstaller.EnsureScrBeside(exe);
        var current = ScreensaverRegistration.Read(scr);

        if (_register)
        {
            // Bestaande keuzes (wachttijd, vergrendelen) behouden; eerste keer: 10 min en vergrendelen.
            var timeout = current.IsOurs ? current.TimeoutMinutes : DefaultTimeoutMinutes;
            var lockOnResume = !current.IsOurs || current.LockOnResume;
            ScreensaverRegistration.Apply(scr, timeout, lockOnResume);
            AppLog.Info($"Ingesteld als schermbeveiliging ({timeout} min)");
            RestartAgentIfEnabled(exe);
        }
        else
        {
            // Verwijderen: ook het achtergrondproces stoppen en niet meer laten meestarten.
            AgentSignals.TrySend(AgentSignals.Quit);
            AgentAutostart.Set(false, exe);
            if (current.IsOurs)
            {
                ScreensaverRegistration.Disable();
                AppLog.Info("Schermbeveiliging uitgeschakeld (verwijderd)");
            }
        }

        Application.Current.Shutdown(0);
    }

    /// <summary>Na (her)installeren: snel vergrendelen aan? Dan de nieuwe versie van het achtergrondproces starten.</summary>
    private static void RestartAgentIfEnabled(string exe)
    {
        if (!new SettingsStore().LoadRaw().Behaviour.FastLock) return;
        AgentAutostart.Set(true, exe);
        if (!AgentSignals.TrySend(AgentSignals.Restart)) AgentControl.Start();
    }

    public void Dispose() { }
}
