namespace LiveSaver.Settings;

/// <summary>
/// Eén exemplaar van een plugin die meerdere keren mag (zie "multiple" in widget.json).
/// Het eerste exemplaar heeft een lege sleutel en gewoon de plugin-id als widget-id;
/// de volgende krijgen "plugin-id~sleutel".
/// </summary>
public sealed class PluginInstance
{
    public string Key { get; set; } = "";
    public string Name { get; set; } = "";
}
