using LiveSaver.Settings;

namespace LiveSaver.Plugins;

/// <summary>Exemplaren van plugins die meerdere keren mogen: uitbreiden, toevoegen en verwijderen.</summary>
public static class PluginInstances
{
    /// <summary>Een gewone plugin geeft zichzelf terug; een plugin met "multiple" één item per exemplaar.</summary>
    public static IEnumerable<PluginWidget> Expand(PluginWidget plugin, IReadOnlyDictionary<string, List<PluginInstance>> all)
    {
        if (!plugin.Manifest.Multiple || !all.TryGetValue(plugin.Id, out var list) || list.Count == 0)
            return [plugin];

        return list
            .OrderBy(i => i.Key.Length).ThenBy(i => i.Key, StringComparer.Ordinal)
            .Select(i => plugin with { InstanceKey = i.Key, InstanceName = i.Name.Trim() });
    }

    /// <summary>Voegt een exemplaar toe en geeft zijn widget-id terug.</summary>
    public static string Add(SaverSettings settings, PluginWidget plugin)
    {
        var list = ListFor(settings, plugin.TypeId);
        var number = 2;
        while (list.Any(i => i.Key == number.ToString())) number++;
        list.Add(new PluginInstance { Key = number.ToString(), Name = $"{number}" });
        return (plugin with { InstanceKey = number.ToString() }).Id;
    }

    /// <summary>Verwijdert een extra exemplaar met zijn ingevulde instellingen, widgetinstelling en plaats in de editor.</summary>
    public static void Remove(SaverSettings settings, PluginWidget instance)
    {
        if (instance.IsPrimary) return;
        ListFor(settings, instance.TypeId).RemoveAll(i => i.Key == instance.InstanceKey);
        settings.PluginSettings.Remove(instance.Id);
        settings.Widgets.RemoveAll(w => w.Id == instance.Id);
        foreach (var layout in settings.FreeLayouts.Values) layout.Items.RemoveAll(i => i.Id == instance.Id);
    }

    public static void Rename(SaverSettings settings, PluginWidget instance, string name) =>
        ListFor(settings, instance.TypeId).First(i => i.Key == instance.InstanceKey).Name = name.Trim();

    /// <summary>De lijst van een plugin; bestaat ze nog niet, dan eerst het eerste exemplaar erin.</summary>
    private static List<PluginInstance> ListFor(SaverSettings settings, string pluginId)
    {
        if (!settings.PluginInstances.TryGetValue(pluginId, out var list))
            settings.PluginInstances[pluginId] = list = [new PluginInstance()];
        return list;
    }
}
