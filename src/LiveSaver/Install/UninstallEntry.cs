using Microsoft.Win32;

namespace LiveSaver.Install;

/// <summary>
/// De vermelding bij Instellingen → Apps (gemaakt door de installer). Na een automatische update
/// zetten we daar het nieuwe versienummer, zodat Windows de juiste versie toont.
/// </summary>
public static class UninstallEntry
{
    private const string Key = @"Software\Microsoft\Windows\CurrentVersion\Uninstall\{45F91A15-DAC5-4EA2-B7CE-F72A31522C0B}_is1";

    public static void UpdateVersion(Version version)
    {
        using var key = Registry.CurrentUser.OpenSubKey(Key, writable: true);
        if (key is null) return; // niet via de installer geïnstalleerd (bv. zip)

        var text = $"{version.Major}.{version.Minor}.{version.Build}";
        key.SetValue("DisplayVersion", text);
        key.SetValue("DisplayName", "LiveSaver");
    }
}
