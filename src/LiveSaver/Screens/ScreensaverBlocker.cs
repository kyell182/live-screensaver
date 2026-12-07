using System.Windows;
using System.Windows.Interop;

namespace LiveSaver.Screens;

/// <summary>
/// Houdt de schermbeveiliging van Windows tegen zolang dit venster vooraan staat.
/// Nodig bij "live vergrendelen" (/lock): Windows weet niet dat LiveSaver al draait en zou na de
/// ingestelde wachttijd zelf de schermbeveiliging starten. Dat schakelt even naar een apart
/// bureaublad (zwart scherm) en daarna terug. Windows vraagt dat eerst aan het voorste venster
/// met WM_SYSCOMMAND/SC_SCREENSAVE; als dat het bericht afhandelt, gaat het niet door.
/// </summary>
public static class ScreensaverBlocker
{
    private const int WmSysCommand = 0x0112;
    private const int ScScreenSave = 0xF140;

    public static void Attach(Window window) =>
        window.SourceInitialized += (_, _) =>
            HwndSource.FromHwnd(new WindowInteropHelper(window).Handle)?.AddHook(Hook);

    private static IntPtr Hook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WmSysCommand && (wParam.ToInt64() & 0xFFF0) == ScScreenSave)
            handled = true;
        return IntPtr.Zero;
    }
}
