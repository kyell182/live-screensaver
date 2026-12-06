using System.Runtime.InteropServices;

namespace LiveSaver.Providers.Hardware;

public sealed record MemoryInfo(ulong TotalBytes, ulong UsedBytes, double Percent);

/// <summary>Leest het werkgeheugen via GlobalMemoryStatusEx.</summary>
public static class MemoryReader
{
    public static MemoryInfo? Read()
    {
        var status = new MemoryStatusEx { Length = (uint)Marshal.SizeOf<MemoryStatusEx>() };
        if (!GlobalMemoryStatusEx(ref status)) return null;

        var used = status.TotalPhys - status.AvailPhys;
        return new MemoryInfo(status.TotalPhys, used, status.MemoryLoad);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MemoryStatusEx
    {
        public uint Length;
        public uint MemoryLoad;
        public ulong TotalPhys;
        public ulong AvailPhys;
        public ulong TotalPageFile;
        public ulong AvailPageFile;
        public ulong TotalVirtual;
        public ulong AvailVirtual;
        public ulong AvailExtendedVirtual;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GlobalMemoryStatusEx(ref MemoryStatusEx buffer);
}
