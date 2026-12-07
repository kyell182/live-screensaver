using System.IO.Compression;
using System.Text.Json;
using LiveSaver.Infrastructure;

namespace LiveSaver.Plugins.Install;

/// <summary>
/// De inhoud van een plugin-zip: widget.json mag in de hoofdmap staan of in één map daaronder
/// (zoals GitHub en Windows zips vaak maken). Controleert de id en laat niets buiten de doelmap schrijven.
/// </summary>
public sealed class PluginPackage
{
    private const string ManifestName = "widget.json";

    private readonly ZipArchive _archive;
    private readonly string _prefix;

    private PluginPackage(ZipArchive archive, string prefix, string id)
    {
        _archive = archive;
        _prefix = prefix;
        Id = id;
    }

    public string Id { get; }

    public static PluginPackage Read(ZipArchive archive)
    {
        var manifestEntry = archive.Entries
            .Where(e => e.Name.Equals(ManifestName, StringComparison.OrdinalIgnoreCase))
            .Where(e => e.FullName.Replace('\\', '/').Count(c => c == '/') <= 1)
            .OrderBy(e => e.FullName.Length)
            .FirstOrDefault() ?? throw new InvalidDataException($"Geen {ManifestName} in de zip");

        using var stream = manifestEntry.Open();
        var manifest = JsonSerializer.Deserialize<PluginManifest>(stream, JsonDefaults.File)
                       ?? throw new InvalidDataException($"{ManifestName} is leeg");
        if (!PluginCatalog.IsValidId(manifest.Id)) throw new InvalidDataException($"Ongeldige plugin-id '{manifest.Id}'");

        var prefix = manifestEntry.FullName[..^manifestEntry.Name.Length];
        return new PluginPackage(archive, prefix, manifest.Id);
    }

    public void ExtractTo(string folder)
    {
        var root = Path.GetFullPath(folder) + Path.DirectorySeparatorChar;
        foreach (var entry in _archive.Entries)
        {
            if (!entry.FullName.StartsWith(_prefix, StringComparison.Ordinal) || string.IsNullOrEmpty(entry.Name)) continue;

            var destination = Path.GetFullPath(Path.Combine(root, entry.FullName[_prefix.Length..]));
            if (!destination.StartsWith(root, StringComparison.OrdinalIgnoreCase))
                throw new InvalidDataException($"Verdacht pad in de zip: {entry.FullName}");

            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            entry.ExtractToFile(destination, overwrite: true);
        }
    }
}
