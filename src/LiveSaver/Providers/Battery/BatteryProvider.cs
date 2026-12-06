using System.Runtime.InteropServices;
using LiveSaver.Providers.Abstractions;

namespace LiveSaver.Providers.Battery;

public sealed record BatterySnapshot(bool HasBattery, int Percent, bool Charging, bool PluggedIn, int? RemainingMinutes);

/// <summary>Batterijstatus via GetSystemPowerStatus. Op een desktop meldt hij gewoon "geen batterij".</summary>
public sealed class BatteryProvider : DataProviderBase
{
    private const byte NoBattery = 128;
    private const byte ChargingFlag = 8;
    private const byte UnknownStatus = 255;

    public BatteryProvider() : base(SourceIds.Battery, TimeSpan.FromSeconds(30)) { }

    public override Task<object?> FetchAsync(CancellationToken ct)
    {
        if (!GetSystemPowerStatus(out var s) || s.BatteryFlag == UnknownStatus || (s.BatteryFlag & NoBattery) != 0)
            return Task.FromResult<object?>(new BatterySnapshot(false, 0, false, true, null));

        var snapshot = new BatterySnapshot(
            HasBattery: true,
            Percent: s.BatteryLifePercent == UnknownStatus ? 0 : s.BatteryLifePercent,
            Charging: (s.BatteryFlag & ChargingFlag) != 0,
            PluggedIn: s.AcLineStatus == 1,
            RemainingMinutes: s.BatteryLifeTime < 0 ? null : s.BatteryLifeTime / 60);

        return Task.FromResult<object?>(snapshot);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SystemPowerStatus
    {
        public byte AcLineStatus;
        public byte BatteryFlag;
        public byte BatteryLifePercent;
        public byte SystemStatusFlag;
        public int BatteryLifeTime;
        public int BatteryFullLifeTime;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetSystemPowerStatus(out SystemPowerStatus status);
}
