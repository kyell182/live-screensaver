using System.Runtime.InteropServices;

namespace LiveSaver.Screens;

/// <summary>Naam (bv. "AW3423DWF", bij ingebouwde schermen vaak leeg) en apparaatpad (voor de EDID) van een scherm.</summary>
internal sealed record MonitorIdentity(string? Name, string DevicePath);

/// <summary>
/// Leest via de Windows-schermconfiguratie per apparaatnaam (\\.\DISPLAY1) wie het scherm is.
/// Lukt het niet, dan is de lijst leeg.
/// </summary>
internal static class MonitorIdentities
{
    private const uint OnlyActivePaths = 2;
    private const uint GetSourceName = 1;
    private const uint GetTargetName = 2;

    public static IReadOnlyDictionary<string, MonitorIdentity> ByDeviceName()
    {
        var names = new Dictionary<string, MonitorIdentity>(StringComparer.OrdinalIgnoreCase);
        try
        {
            if (GetDisplayConfigBufferSizes(OnlyActivePaths, out var pathCount, out var modeCount) != 0) return names;
            var paths = new PathInfo[pathCount];
            var modes = new ModeInfo[modeCount];
            if (QueryDisplayConfig(OnlyActivePaths, ref pathCount, paths, ref modeCount, modes, IntPtr.Zero) != 0) return names;

            foreach (var path in paths.Take((int)pathCount))
            {
                var source = new SourceDeviceName { Header = Header(GetSourceName, path.SourceAdapter, path.SourceId, Marshal.SizeOf<SourceDeviceName>()) };
                var target = new TargetDeviceName { Header = Header(GetTargetName, path.TargetAdapter, path.TargetId, Marshal.SizeOf<TargetDeviceName>()) };
                if (DisplayConfigGetDeviceInfo(ref source) != 0 || DisplayConfigGetDeviceInfo(ref target) != 0) continue;
                var name = string.IsNullOrWhiteSpace(target.FriendlyName) ? null : target.FriendlyName.Trim();
                names[source.GdiDeviceName] = new MonitorIdentity(name, target.DevicePath);
            }
        }
        catch (Exception ex) when (ex is DllNotFoundException or EntryPointNotFoundException)
        {
            // Oude Windows-versie: dan maar zonder namen.
        }
        return names;
    }

    private static DeviceInfoHeader Header(uint type, Luid adapter, uint id, int size) =>
        new() { Type = type, Size = (uint)size, AdapterId = adapter, Id = id };

    [StructLayout(LayoutKind.Sequential)]
    private struct Luid
    {
        public uint LowPart;
        public int HighPart;
    }

    /// <summary>DISPLAYCONFIG_PATH_INFO (72 bytes); alleen de velden die we nodig hebben hebben een naam.</summary>
    [StructLayout(LayoutKind.Explicit, Size = 72)]
    private struct PathInfo
    {
        [FieldOffset(0)] public Luid SourceAdapter;
        [FieldOffset(8)] public uint SourceId;
        [FieldOffset(20)] public Luid TargetAdapter;
        [FieldOffset(28)] public uint TargetId;
    }

    /// <summary>DISPLAYCONFIG_MODE_INFO (64 bytes); de inhoud gebruiken we niet.</summary>
    [StructLayout(LayoutKind.Explicit, Size = 64)]
    private struct ModeInfo
    {
        [FieldOffset(0)] public uint InfoType;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct DeviceInfoHeader
    {
        public uint Type;
        public uint Size;
        public Luid AdapterId;
        public uint Id;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct SourceDeviceName
    {
        public DeviceInfoHeader Header;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string GdiDeviceName;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct TargetDeviceName
    {
        public DeviceInfoHeader Header;
        public uint Flags;
        public uint OutputTechnology;
        public ushort EdidManufactureId;
        public ushort EdidProductCodeId;
        public uint ConnectorInstance;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)] public string FriendlyName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string DevicePath;
    }

    [DllImport("user32.dll")]
    private static extern int GetDisplayConfigBufferSizes(uint flags, out uint pathCount, out uint modeCount);

    [DllImport("user32.dll")]
    private static extern int QueryDisplayConfig(uint flags, ref uint pathCount, [Out] PathInfo[] paths,
        ref uint modeCount, [Out] ModeInfo[] modes, IntPtr topologyId);

    [DllImport("user32.dll")]
    private static extern int DisplayConfigGetDeviceInfo(ref SourceDeviceName request);

    [DllImport("user32.dll")]
    private static extern int DisplayConfigGetDeviceInfo(ref TargetDeviceName request);
}
