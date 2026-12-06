using System.Text.Json;
using LiveSaver.Infrastructure;

namespace LiveSaver.Settings;

public sealed class SettingsStore
{
    private readonly string _path;

    public SettingsStore(string? path = null) => _path = path ?? AppPaths.SettingsFile;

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
