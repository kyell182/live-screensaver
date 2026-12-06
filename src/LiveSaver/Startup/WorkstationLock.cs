using System.Runtime.InteropServices;

namespace LiveSaver.Startup;

/// <summary>Vergrendelt Windows (zoals Win+L). Gebruikt door "LiveSaver.scr /lock".</summary>
public static class WorkstationLock
{
    public static void Lock() => LockWorkStation();

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool LockWorkStation();
}
