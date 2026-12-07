using System.IO.Compression;
using System.Security.Cryptography;
using LiveSaver.Infrastructure;

namespace LiveSaver.Updates;

/// <summary>
/// Downloadt een release, controleert hem en vervangt de bestanden in de programmamap.
/// Een draaiend programma kan zichzelf niet overschrijven, maar wel hernoemen:
/// het oude bestand wordt "*.old" en bij de volgende start opgeruimd (zie <see cref="UpdateCleanup"/>).
/// </summary>
public sealed class UpdateInstaller
{
    /// <summary>Stap 1 (mag afgebroken worden): downloaden, controleren en uitpakken naar een tijdelijke map.</summary>
    public async Task<string> DownloadAsync(ReleaseInfo release, CancellationToken ct)
    {
        var work = Path.Combine(Path.GetTempPath(), $"LiveSaver-update-{release.Version}");
        if (Directory.Exists(work)) Directory.Delete(work, recursive: true);
        Directory.CreateDirectory(work);

        var zip = Path.Combine(work, release.AssetName);
        await using (var target = File.Create(zip))
        await using (var source = await SharedHttp.Client.GetStreamAsync(release.DownloadUrl, ct))
            await source.CopyToAsync(target, ct);

        VerifyChecksum(zip, release.Sha256);

        var extracted = Path.Combine(work, "files");
        ZipFile.ExtractToDirectory(zip, extracted);
        if (!File.Exists(Path.Combine(extracted, "LiveSaver.exe")))
            throw new InvalidDataException("De update bevat geen LiveSaver.exe");
        return extracted;
    }

    /// <summary>Stap 2 (kort, niet onderbreken): bestanden vervangen.</summary>
    public void Apply(string extractedDir, string targetDir)
    {
        foreach (var source in Directory.GetFiles(extractedDir, "*", SearchOption.AllDirectories))
        {
            var relative = Path.GetRelativePath(extractedDir, source);
            Replace(source, Path.Combine(targetDir, relative));
        }

        // De schermbeveiliging zelf is een kopie van de .exe met de extensie .scr.
        var scr = Path.Combine(targetDir, "LiveSaver.scr");
        if (File.Exists(scr)) Replace(Path.Combine(extractedDir, "LiveSaver.exe"), scr);

        AppLog.Info($"Update geïnstalleerd in {targetDir}");
        Agent.AgentSignals.TrySend(Agent.AgentSignals.Restart); // achtergrondproces start de nieuwe versie
    }

    private static void Replace(string source, string target)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(target)!);
        try
        {
            File.Copy(source, target, overwrite: true);
        }
        catch (IOException)
        {
            // In gebruik (bv. de draaiende .exe/.scr): opzij zetten en dan kopiëren.
            File.Move(target, target + ".old", overwrite: true);
            File.Copy(source, target, overwrite: true);
        }
    }

    private static void VerifyChecksum(string file, string? expected)
    {
        if (string.IsNullOrEmpty(expected)) return;

        using var stream = File.OpenRead(file);
        var actual = Convert.ToHexString(SHA256.HashData(stream));
        if (!actual.Equals(expected, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Controlegetal van de download klopt niet; update geweigerd");
    }
}
