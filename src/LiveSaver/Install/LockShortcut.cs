using LiveSaver.Infrastructure;

namespace LiveSaver.Install;

/// <summary>
/// De Startmenu-snelkoppeling "LiveSaver - scherm vergrendelen" en haar sneltoets Ctrl+Alt+L.
/// Bij snel vergrendelen vangt het achtergrondproces de toets zelf op; dan gaat de sneltoets van de
/// snelkoppeling af (anders reageren er twee dingen). Zonder achtergrondproces komt hij terug.
/// </summary>
public static class LockShortcut
{
    private const string FileName = "LiveSaver - scherm vergrendelen.lnk";
    private const string Hotkey = "Ctrl+Alt+L";

    public static void SetHotkey(bool enabled)
    {
        try
        {
            var path = Find();
            var shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (path is null || shellType is null) return;

            dynamic shell = Activator.CreateInstance(shellType)!;
            dynamic link = shell.CreateShortcut(path);
            if ((string)link.Hotkey == (enabled ? Hotkey : "")) return;
            link.Hotkey = enabled ? Hotkey : "";
            link.Save();
            AppLog.Info(enabled ? "Sneltoets terug op de snelkoppeling gezet" : "Sneltoets van de snelkoppeling gehaald (achtergrondproces vangt hem op)");
        }
        catch (Exception ex)
        {
            AppLog.Error("Sneltoets van de snelkoppeling aanpassen mislukt", ex);
        }
    }

    private static string? Find() =>
        new[] { Environment.SpecialFolder.Programs, Environment.SpecialFolder.CommonPrograms }
            .Select(folder => Environment.GetFolderPath(folder))
            .Where(Directory.Exists)
            .Select(dir => Path.Combine(dir, FileName))
            .FirstOrDefault(File.Exists);
}
