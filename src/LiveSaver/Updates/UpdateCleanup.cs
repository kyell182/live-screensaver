using LiveSaver.Infrastructure;

namespace LiveSaver.Updates;

/// <summary>Ruimt "*.old"-bestanden van een vorige update op (lukt pas als die niet meer draaien).</summary>
public static class UpdateCleanup
{
    public static void Run()
    {
        foreach (var dir in new[] { AppContext.BaseDirectory, AppPaths.InstallDir }.Distinct())
        {
            if (!Directory.Exists(dir)) continue;
            foreach (var old in Directory.GetFiles(dir, "*.old"))
            {
                try { File.Delete(old); }
                catch { /* draait nog; volgende keer opnieuw */ }
            }
        }
    }
}
