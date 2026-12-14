using LiveSaver.Plugins;

namespace LiveSaver.Settings.Ui.Plugins;

/// <summary>Eén in te vullen veld van een plugin: tekst, geheim, keuzelijst of vinkje.</summary>
public sealed class PluginFieldViewModel : ObservableObject
{
    private readonly PluginValues _values;
    private readonly PluginSettingDefinition _field;

    public PluginFieldViewModel(PluginValues values, PluginSettingDefinition field)
    {
        _values = values;
        _field = field;
    }

    public string Label => string.IsNullOrWhiteSpace(_field.Label) ? _field.Key : _field.Label;
    public string Help => _field.Help ?? "";
    public bool HasHelp => !string.IsNullOrWhiteSpace(_field.Help);
    public string Key => _field.Key;
    public bool IsSecret => _field.Secret && !_field.IsChoice && !_field.IsCheck;
    public bool IsPlain => !_field.Secret && !_field.IsChoice && !_field.IsCheck;
    public bool IsChoice => _field.IsChoice;
    public bool IsCheck => _field.IsCheck;
    public IReadOnlyList<PluginChoice> Choices => _field.Choices;

    /// <summary>Voor een vinkje: bewaard als "true" of "false".</summary>
    public bool Checked
    {
        get => _values.Get(_field) == "true";
        set
        {
            _values.Set(_field, value ? "true" : "false");
            OnPropertyChanged();
        }
    }

    /// <summary>Opnieuw tonen na een wijziging van buitenaf (bv. een token na het koppelen).</summary>
    public void Refresh() => OnPropertyChanged(nameof(Value));

    public string Value
    {
        get => _values.Get(_field);
        set
        {
            _values.Set(_field, value.Trim());
            OnPropertyChanged();
        }
    }
}
