using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace LiveSaver.Install;

public sealed record ScreensaverState(bool IsOurs, int TimeoutMinutes, bool LockOnResume);

/// <summary>
/// Stelt LiveSaver in als Windows-schermbeveiliging voor de huidige gebruiker
/// (zelfde als Instellingen → Vergrendelingsscherm → Schermbeveiliging).
/// </summary>
public static class ScreensaverRegistration
{
    private const string DesktopKey = @"Control Panel\Desktop";
    private const uint SetActive = 0x0011;     // SPI_SETSCREENSAVEACTIVE
    private const uint SetTimeout = 0x000F;    // SPI_SETSCREENSAVETIMEOUT
    private const uint UpdateAndBroadcast = 0x01 | 0x02;

    public static ScreensaverState Read(string scrPath)
    {
        using var key = Registry.CurrentUser.OpenSubKey(DesktopKey);
        var current = key?.GetValue("SCRNSAVE.EXE") as string ?? "";
        var seconds = int.TryParse(key?.GetValue("ScreenSaveTimeOut") as string, out var s) ? s : 600;
        var secure = key?.GetValue("ScreenSaverIsSecure") as string == "1";

        return new ScreensaverState(
            string.Equals(current, scrPath, StringComparison.OrdinalIgnoreCase),
            Math.Max(1, seconds / 60),
            secure);
    }

    public static void Apply(string scrPath, int timeoutMinutes, bool lockOnResume)
    {
        using (var key = Registry.CurrentUser.CreateSubKey(DesktopKey))
        {
            key.SetValue("SCRNSAVE.EXE", scrPath);
            key.SetValue("ScreenSaveActive", "1");
            key.SetValue("ScreenSaveTimeOut", (timeoutMinutes * 60).ToString());
            key.SetValue("ScreenSaverIsSecure", lockOnResume ? "1" : "0");
        }

        SystemParametersInfo(SetTimeout, (uint)(timeoutMinutes * 60), IntPtr.Zero, UpdateAndBroadcast);
        SystemParametersInfo(SetActive, 1, IntPtr.Zero, UpdateAndBroadcast);
    }

    public static void Disable()
    {
        using (var key = Registry.CurrentUser.CreateSubKey(DesktopKey))
        {
            key.DeleteValue("SCRNSAVE.EXE", throwOnMissingValue: false);
            key.SetValue("ScreenSaveActive", "0");
        }
        SystemParametersInfo(SetActive, 0, IntPtr.Zero, UpdateAndBroadcast);
    }

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SystemParametersInfo(uint action, uint param, IntPtr data, uint winIni);
}
