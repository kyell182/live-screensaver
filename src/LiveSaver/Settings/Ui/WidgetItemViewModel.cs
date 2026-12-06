using LiveSaver.Widgets;

namespace LiveSaver.Settings.Ui;

/// <summary>Eén rij in de widgetlijst: aan/uit en positie.</summary>
public sealed class WidgetItemViewModel : ObservableObject
{
    private readonly WidgetSetting _setting;

    public WidgetItemViewModel(WidgetSetting setting, WidgetDefinition definition)
    {
        _setting = setting;
        Label = definition.Label;
        Category = definition.Category;
        Hint = definition.NeedsSetup ? "vul eerst de bron in bij 'Bronnen'" : "";
    }

    public string Label { get; }
    public string Category { get; }
    public string Hint { get; }

    public bool Enabled
    {
        get => _setting.Enabled;
        set { _setting.Enabled = value; OnPropertyChanged(); }
    }

    public WidgetZone Zone
    {
        get => _setting.Zone;
        set { _setting.Zone = value; OnPropertyChanged(); }
    }

    /// <summary>Zelfde naam = zelfde plek, wisselend als tabs. Leeg laten voor een eigen plek.</summary>
    public string Group
    {
        get => _setting.Group ?? "";
        set { _setting.Group = string.IsNullOrWhiteSpace(value) ? null : value.Trim(); OnPropertyChanged(); }
    }
}
