using LiveSaver.Providers.Abstractions;

namespace LiveSaver.Providers.Disks;

public sealed record DiskInfo(string Name, string Label, long TotalBytes, long FreeBytes, double PercentUsed);

/// <summary>Vrije ruimte van alle vaste schijven, elke minuut.</summary>
public sealed class DisksProvider : DataProviderBase
{
    public DisksProvider() : base(SourceIds.Disks, TimeSpan.FromMinutes(1)) { }

    public override Task<object?> FetchAsync(CancellationToken ct)
    {
        var disks = DriveInfo.GetDrives()
            .Where(d => d.DriveType == DriveType.Fixed && d.IsReady)
            .Select(ToInfo)
            .ToList();

        return Task.FromResult<object?>(new { disks });
    }

    private static DiskInfo ToInfo(DriveInfo drive)
    {
        var used = drive.TotalSize - drive.TotalFreeSpace;
        var percent = drive.TotalSize == 0 ? 0 : used * 100.0 / drive.TotalSize;
        return new DiskInfo(drive.Name.TrimEnd('\\'), drive.VolumeLabel, drive.TotalSize, drive.TotalFreeSpace, percent);
    }
}
