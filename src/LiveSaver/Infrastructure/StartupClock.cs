using System.Diagnostics;

namespace LiveSaver.Infrastructure;

/// <summary>Hoe lang het programma al loopt, om de opstarttijd in het logbestand te zetten.</summary>
public static class StartupClock
{
    public static long ElapsedMs
    {
        get
        {
            using var process = Process.GetCurrentProcess();
            return (long)(DateTime.Now - process.StartTime).TotalMilliseconds;
        }
    }
}
