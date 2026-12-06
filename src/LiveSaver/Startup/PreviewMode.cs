using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;
using LiveSaver.Screens;

namespace LiveSaver.Startup;

/// <summary>Het kleine voorbeeldje in het Windows-venster "Schermbeveiliging" (/p &lt;hwnd&gt;).</summary>
public sealed class PreviewMode : IAppMode
{
    private const int ChildVisibleStyle = 0x40000000 | 0x10000000 | 0x02000000; // WS_CHILD | WS_VISIBLE | WS_CLIPCHILDREN

    private readonly IntPtr _parent;
    private HwndSource? _source;
    private DispatcherTimer? _watchdog;

    public PreviewMode(IntPtr parent) => _parent = parent;

    public void Start()
    {
        if (_parent == IntPtr.Zero || !IsWindow(_parent) || !GetClientRect(_parent, out var rect))
        {
            Application.Current.Shutdown();
            return;
        }

        var parameters = new HwndSourceParameters("LiveSaverPreview")
        {
            ParentWindow = _parent,
            WindowStyle = ChildVisibleStyle,
            PositionX = 0,
            PositionY = 0,
            Width = rect.Right - rect.Left,
            Height = rect.Bottom - rect.Top
        };
        _source = new HwndSource(parameters) { RootVisual = FallbackView.Create("LiveSaver", 14) };

        // Sluit af zodra Windows het voorbeeldvenster weghaalt.
        _watchdog = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(500) };
        _watchdog.Tick += (_, _) => { if (!IsWindow(_parent)) Application.Current.Shutdown(); };
        _watchdog.Start();
    }

    public void Dispose()
    {
        _watchdog?.Stop();
        _source?.Dispose();
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Rect
    {
        public int Left, Top, Right, Bottom;
    }

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool IsWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetClientRect(IntPtr hWnd, out Rect rect);
}
