using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace LiveSaver.Screens;

/// <summary>Houdt een klaargezet venster uit Alt+Tab (WS_EX_TOOLWINDOW).</summary>
public static class HiddenFromAltTab
{
    private const int ExStyleIndex = -20;
    private const long ToolWindow = 0x00000080;

    public static void Apply(Window window) =>
        window.SourceInitialized += (_, _) =>
        {
            var handle = new WindowInteropHelper(window).Handle;
            SetWindowLongPtr(handle, ExStyleIndex, new IntPtr(GetWindowLongPtr(handle, ExStyleIndex).ToInt64() | ToolWindow));
        };

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    private static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int index);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtrW")]
    private static extern IntPtr SetWindowLongPtr(IntPtr hWnd, int index, IntPtr value);
}
