using System.Text.Json;
using LiveSaver.Infrastructure;

namespace LiveSaver.Settings;

public sealed class SettingsStore
{
    private readonly string _path;

    public SettingsStore(string? path = null) => _path = path ?? AppPaths.SettingsFile;

    /// <summary>
    /// Instellingen zoals ze op schijf staan, zonder ze aan te vullen met de widgetcatalogus.
    /// Voor code die vóór de catalogus draait (bv. plugins verhuizen) – anders lopen ze in een kring.
    /// </summary>
    public SaverSettings LoadRaw() => TryRead() ?? new SaverSettings();

    public SaverSettings Load()
    {
        var settings = TryRead() ?? new SaverSettings();
        WidgetSettingsMerger.Merge(settings.Widgets);
        return settings;
    }

    public void Save(SaverSettings settings)
    {
        var tempFile = _path + ".tmp";
        File.WriteAllText(tempFile, JsonSerializer.Serialize(settings, JsonDefaults.File));
        File.Move(tempFile, _path, overwrite: true);
    }

    private SaverSettings? TryRead()
    {
        try
        {
            return File.Exists(_path)
                ? JsonSerializer.Deserialize<SaverSettings>(File.ReadAllText(_path), JsonDefaults.File)
                : null;
        }
        catch (Exception ex)
        {
            AppLog.Error("Instellingen konden niet gelezen worden, standaardwaarden gebruikt", ex);
            return null;
        }
    }
}
