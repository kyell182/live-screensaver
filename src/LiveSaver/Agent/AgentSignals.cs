namespace LiveSaver.Agent;

/// <summary>
/// Seintjes tussen LiveSaver-processen via benoemde Windows-events: tonen, stoppen of herstarten
/// van het achtergrondproces (snel vergrendelen).
/// </summary>
public static class AgentSignals
{
    public const string MutexName = "LiveSaver.Agent";
    public const string Show = "LiveSaver.Agent.Show";
    public const string Quit = "LiveSaver.Agent.Quit";
    public const string Restart = "LiveSaver.Agent.Restart";

    public static bool IsRunning
    {
        get
        {
            if (!Mutex.TryOpenExisting(LocalName(MutexName), out var mutex)) return false;
            mutex.Dispose();
            return true;
        }
    }

    /// <summary>Stuurt een seintje; false als er geen achtergrondproces luistert.</summary>
    public static bool TrySend(string signal)
    {
        if (!EventWaitHandle.TryOpenExisting(LocalName(signal), out var handle)) return false;
        using (handle) handle.Set();
        return true;
    }

    public static string LocalName(string name) => $"Local\\{name}";
}
