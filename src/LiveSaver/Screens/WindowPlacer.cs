using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace LiveSaver.Screens;

/// <summary>
/// Zet een venster exact over een scherm, in fysieke pixels. Zo klopt het ook als schermen
/// een verschillende schaling hebben (bv. laptop 150% + monitor 100%).
/// </summary>
public static class WindowPlacer
{
    private static readonly IntPtr TopMost = new(-1);
    private const uint ShowWindow = 0x0040;
    private const uint NoActivate = 0x0010;

    public static void Cover(Window window, PixelRect bounds, bool activate)
    {
        var handle = new WindowInteropHelper(window).Handle;
        if (handle == IntPtr.Zero) return;

        var flags = ShowWindow | (activate ? 0 : NoActivate);
        SetWindowPos(handle, TopMost, bounds.X, bounds.Y, bounds.Width, bounds.Height, flags);
    }

    /// <summary>Zet een venster ver buiten beeld, klaar om meteen getoond te worden (snel vergrendelen).</summary>
    public static void Park(Window window, PixelRect bounds)
    {
        var handle = new WindowInteropHelper(window).Handle;
        if (handle == IntPtr.Zero) return;
        SetWindowPos(handle, IntPtr.Zero, -30000, -30000, bounds.Width, bounds.Height, ShowWindow | NoActivate);
    }

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr insertAfter, int x, int y, int cx, int cy, uint flags);
}
