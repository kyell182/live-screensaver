using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace LiveSaver.Settings.Ui.Themes;

/// <summary>Donkere of lichte Windows-titelbalk, passend bij het thema (Windows 10 20H1+ en 11).</summary>
public static class TitleBar
{
    private const int UseImmersiveDarkMode = 20;

    public static void Apply(Window window, bool dark)
    {
        var handle = new WindowInteropHelper(window).Handle;
        if (handle == IntPtr.Zero)
        {
            window.SourceInitialized += (_, _) => Apply(window, dark);
            return;
        }
        var value = dark ? 1 : 0;
        DwmSetWindowAttribute(handle, UseImmersiveDarkMode, ref value, sizeof(int));
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);
}
