using LiveSaver.Widgets;

namespace LiveSaver.Settings;

/// <summary>Zorgt dat het instellingenbestand alle widgets uit de catalogus bevat, in catalogusvolgorde.</summary>
public static class WidgetSettingsMerger
{
    public static void Merge(List<WidgetSetting> widgets)
    {
        var existing = widgets
            .Where(w => WidgetCatalog.Find(w.Id) is not null)
            .GroupBy(w => w.Id, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First(), StringComparer.OrdinalIgnoreCase);

        widgets.Clear();
        foreach (var definition in WidgetCatalog.All)
            widgets.Add(existing.GetValueOrDefault(definition.Id) ?? CreateDefault(definition));
    }

    private static WidgetSetting CreateDefault(WidgetDefinition definition) => new()
    {
        Id = definition.Id,
        Enabled = definition.EnabledByDefault,
        Zone = definition.DefaultZone,
        Group = definition.DefaultGroup
    };
}
