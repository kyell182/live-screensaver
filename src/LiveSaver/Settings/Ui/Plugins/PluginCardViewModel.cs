using System.Windows.Input;
using LiveSaver.Plugins;

namespace LiveSaver.Settings.Ui.Plugins;

/// <summary>Kaart van één plugin (of één exemplaar ervan) in het tabblad Plugins.</summary>
public sealed class PluginCardViewModel : ObservableObject
{
    private readonly SaverSettings _settings;
    private readonly PluginWidget _plugin;
    private readonly PluginsViewModel _owner;
    private string _instanceName;

    public PluginCardViewModel(SaverSettings settings, PluginWidget plugin, PluginsViewModel owner)
    {
        _settings = settings;
        _plugin = plugin;
        _owner = owner;
        _instanceName = plugin.InstanceName;

        var values = new PluginValues(settings, plugin);
        Details = string.Join(" · ", new[]
        {
            string.IsNullOrWhiteSpace(plugin.Manifest.Version) ? null : $"versie {plugin.Manifest.Version}",
            string.IsNullOrWhiteSpace(plugin.Manifest.Author) ? null : $"door {plugin.Manifest.Author}",
            plugin.Manifest.Source is null ? "geen internetbron" : "haalt gegevens op"
        }.Where(s => s is not null));
        Fields = plugin.Manifest.Settings.Select(f => new PluginFieldViewModel(values, f)).ToList();
        Pairing = plugin.Manifest.Pairing is null ? null : new PluginPairingViewModel(settings, plugin, OnPaired);

        AddCommand = new RelayCommand(() => _owner.Add(_plugin));
        RemoveCommand = new RelayCommand(() => _owner.Remove(_plugin));
    }

    public string Name => _instanceName.Length == 0 ? _plugin.BaseLabel : $"{_plugin.BaseLabel} – {_instanceName}";
    public string Details { get; }
    public IReadOnlyList<PluginFieldViewModel> Fields { get; }
    public bool HasFields => Fields.Count > 0;
    public bool HasNoFields => Fields.Count == 0;

    /// <summary>Koppelen met een code, als de plugin dat kan; anders null.</summary>
    public PluginPairingViewModel? Pairing { get; }
    public bool HasPairing => Pairing is not null;

    /// <summary>Deze plugin mag meerdere keren (bv. één per printer).</summary>
    public bool IsMultiple => _plugin.Manifest.Multiple;
    public bool CanAdd => IsMultiple && _plugin.IsPrimary;
    public bool CanRemove => !_plugin.IsPrimary;
    public string AddLabel => $"+ Nog een {_plugin.BaseLabel} toevoegen";

    /// <summary>Naam van dit exemplaar, bv. "H2S" of "Zolder". Verschijnt in de widgetlijst en op de widget.</summary>
    public string InstanceName
    {
        get => _instanceName;
        set
        {
            if (!Set(ref _instanceName, value.Trim())) return;
            PluginInstances.Rename(_settings, _plugin, _instanceName);
            OnPropertyChanged(nameof(Name));
            _owner.Renamed();
        }
    }

    /// <summary>Het token staat in een van de velden: dat veld opnieuw tonen en opslaan.</summary>
    private void OnPaired()
    {
        var store = _plugin.Manifest.Pairing?.Store;
        foreach (var field in Fields.Where(f => f.Key == store)) field.Refresh();
        _owner.Changed();
    }

    public ICommand AddCommand { get; }
    public ICommand RemoveCommand { get; }
}
