using System.Runtime.InteropServices;

namespace LiveSaver.Screens;

/// <summary>Somt alle aangesloten schermen op via de Win32-API (werkt bij elke schaling en opstelling).</summary>
public static class MonitorEnumerator
{
    private const uint PrimaryFlag = 1;

    public static IReadOnlyList<MonitorInfo> GetAll()
    {
        var raw = new List<(string Name, PixelRect Bounds, bool Primary, double Scale)>();

        EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (handle, _, _, _) =>
        {
            var info = new MonitorInfoEx { Size = Marshal.SizeOf<MonitorInfoEx>() };
            if (GetMonitorInfo(handle, ref info))
            {
                var r = info.Monitor;
                raw.Add((info.DeviceName, new PixelRect(r.Left, r.Top, r.Right - r.Left, r.Bottom - r.Top),
                    (info.Flags & PrimaryFlag) != 0, ScaleOf(handle)));
            }
            return true;
        }, IntPtr.Zero);

        // Hoofdscherm eerst, daarna van links naar rechts.
        return raw
            .OrderByDescending(m => m.Primary)
            .ThenBy(m => m.Bounds.X)
            .ThenBy(m => m.Bounds.Y)
            .Select((m, i) => new MonitorInfo(i, m.Name, m.Bounds, m.Primary, m.Scale))
            .ToList();
    }

    private static double ScaleOf(IntPtr monitor)
    {
        try
        {
            return GetDpiForMonitor(monitor, EffectiveDpi, out var dpiX, out _) == 0 && dpiX > 0 ? dpiX / 96.0 : 1.0;
        }
        catch (DllNotFoundException)
        {
            return 1.0; // heel oude Windows-versie
        }
    }

    private const int EffectiveDpi = 0;

    [DllImport("shcore.dll")]
    private static extern int GetDpiForMonitor(IntPtr monitor, int dpiType, out uint dpiX, out uint dpiY);

    private delegate bool MonitorEnumProc(IntPtr monitor, IntPtr hdc, IntPtr rect, IntPtr data);

    [StructLayout(LayoutKind.Sequential)]
    private struct Rect
    {
        public int Left, Top, Right, Bottom;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct MonitorInfoEx
    {
        public int Size;
        public Rect Monitor;
        public Rect WorkArea;
        public uint Flags;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
        public string DeviceName;
    }

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool EnumDisplayMonitors(IntPtr hdc, IntPtr clip, MonitorEnumProc callback, IntPtr data);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetMonitorInfo(IntPtr monitor, ref MonitorInfoEx info);
}
