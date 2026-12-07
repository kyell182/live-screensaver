using Microsoft.Win32;

namespace LiveSaver.Install;

/// <summary>Laat het achtergrondproces (snel vergrendelen) meestarten bij het aanmelden, enkel voor jouw account.</summary>
public static class AgentAutostart
{
    private const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string ValueName = "LiveSaver";

    public static void Set(bool enabled, string exePath)
    {
        using var key = Registry.CurrentUser.CreateSubKey(RunKey);
        if (enabled) key.SetValue(ValueName, $"\"{exePath}\" /agent");
        else key.DeleteValue(ValueName, throwOnMissingValue: false);
    }
}
