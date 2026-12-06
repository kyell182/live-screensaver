using System.Globalization;
using LiveSaver.Infrastructure;
using LiveSaver.Install;

namespace LiveSaver.Updates;

/// <summary>Controleert op een nieuwe versie en installeert die (handmatig of één keer per dag automatisch).</summary>
public sealed class UpdateService
{
    private static readonly TimeSpan DailyInterval = TimeSpan.FromHours(24);
    private static string StampFile => Path.Combine(AppPaths.LocalDir, "last-update-check.txt");

    private readonly GitHubReleaseClient _client = new();
    private readonly UpdateInstaller _installer = new();

    /// <summary>
    /// Nieuwere release, of null als je al up-to-date bent. Gooit een fout als GitHub onbereikbaar is;
    /// dan wordt de controle niet als "gedaan" genoteerd en volgt bij de volgende start een nieuwe poging.
    /// </summary>
    public async Task<ReleaseInfo?> CheckAsync(CancellationToken ct)
    {
        var latest = await _client.GetLatestAsync(ct);
        return latest is not null && latest.Version > AppVersion.Current ? latest : null;
    }

    public async Task InstallAsync(ReleaseInfo release, CancellationToken ct)
    {
        var extracted = await _installer.DownloadAsync(release, ct);
        ct.ThrowIfCancellationRequested(); // laatste moment om af te breken
        _installer.Apply(extracted, TargetDirectory);
        UninstallEntry.UpdateVersion(release.Version);
    }

    /// <summary>Voor de schermbeveiliging: stil bijwerken, hooguit één keer per dag.</summary>
    public async Task RunDailyAsync(CancellationToken ct)
    {
        if (DateTime.UtcNow - ReadStamp() < DailyInterval) return;
        try
        {
            if (await CheckAsync(ct) is { } release)
            {
                AppLog.Info($"Automatische update naar {release.Tag}");
                await InstallAsync(release, ct);
            }
            // Pas hier is de dag "klaar": geen update nodig, of de update is volledig geïnstalleerd.
            // Mislukt of afgebroken (offline, muis bewogen tijdens download) → volgende keer opnieuw.
            WriteStamp();
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) { AppLog.Error("Automatische update mislukt", ex); }
    }

    /// <summary>De geïnstalleerde versie bijwerken als die bestaat, anders de map van dit programma.</summary>
    public static string TargetDirectory =>
        File.Exists(AppInstaller.InstalledScrPath) ? AppPaths.InstallDir : AppContext.BaseDirectory;

    private static DateTime ReadStamp() =>
        File.Exists(StampFile) && DateTime.TryParse(File.ReadAllText(StampFile), CultureInfo.InvariantCulture,
            DateTimeStyles.RoundtripKind, out var stamp)
            ? stamp
            : DateTime.MinValue;

    private static void WriteStamp() =>
        File.WriteAllText(StampFile, DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture));
}
