using System.Diagnostics;
using LiveSaver.Infrastructure;
using LiveSaver.Install;

namespace LiveSaver.Agent;

/// <summary>Snel vergrendelen aan- of uitzetten: meestarten bij aanmelden, het proces starten of stoppen, en de sneltoets verhuizen.</summary>
public static class AgentControl
{
    /// <summary>De geïnstalleerde LiveSaver.exe, anders dit programma zelf.</summary>
    public static string ExePath
    {
        get
        {
            var installed = Path.Combine(AppPaths.InstallDir, "LiveSaver.exe");
            return File.Exists(installed) ? installed : Environment.ProcessPath!;
        }
    }

    public static void Apply(bool enabled)
    {
        AgentAutostart.Set(enabled, ExePath);
        if (enabled)
        {
            if (!AgentSignals.IsRunning) Start();
        }
        else
        {
            AgentSignals.TrySend(AgentSignals.Quit);
            LockShortcut.SetHotkey(enabled: true);
        }
    }

    public static void Start() =>
        Process.Start(new ProcessStartInfo(ExePath, "/agent") { UseShellExecute = false });
}
