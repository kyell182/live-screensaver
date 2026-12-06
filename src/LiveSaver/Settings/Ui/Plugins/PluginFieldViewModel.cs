using LiveSaver.Plugins;

namespace LiveSaver.Settings.Ui.Plugins;

/// <summary>Eén in te vullen veld van een plugin (gewone tekst of geheim).</summary>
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
    public bool IsSecret => _field.Secret;
    public bool IsPlain => !_field.Secret;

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
