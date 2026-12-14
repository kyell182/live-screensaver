using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using LiveSaver.Infrastructure;
using LiveSaver.Plugins;

namespace LiveSaver.Settings.Ui.Plugins;

/// <summary>
/// Tabblad Plugins: de pluginmap openen, per plugin (of exemplaar) de velden die hij nodig heeft,
/// en exemplaren toevoegen of verwijderen bij plugins die meerdere keren mogen.
/// </summary>
public sealed class PluginsViewModel
{
    private readonly SaverSettings _settings;
    private readonly Action _instancesChanged;

    /// <param name="instancesChanged">Na toevoegen, verwijderen of hernoemen: opslaan en de widgetlijst vernieuwen.</param>
    public PluginsViewModel(SaverSettings settings, Action instancesChanged)
    {
        _settings = settings;
        _instancesChanged = instancesChanged;
        OpenFolderCommand = new RelayCommand(() => Open(AppPaths.UserWidgetsDir));
        Rebuild();
    }

    public ICommand OpenFolderCommand { get; }
    public ObservableCollection<PluginCardViewModel> Cards { get; } = [];
    public bool IsEmpty => Cards.Count == 0;

    /// <summary>Kaarten opnieuw opbouwen uit de (herladen) catalogus; exemplaren van één plugin blijven samen.</summary>
    public void Rebuild()
    {
        Cards.Clear();
        var ordered = PluginCatalog.All
            .GroupBy(p => p.TypeId)
            .OrderByDescending(g => g.First().Manifest.Settings.Count > 0)
            .ThenBy(g => g.First().BaseLabel)
            .SelectMany(g => g);
        foreach (var plugin in ordered) Cards.Add(new PluginCardViewModel(_settings, plugin, this));
    }

    public void Add(PluginWidget plugin)
    {
        PluginInstances.Add(_settings, plugin);
        _instancesChanged();
        Rebuild();
    }

    public void Remove(PluginWidget instance)
    {
        var answer = MessageBox.Show(
            $"'{instance.Label}' verwijderen, met de ingevulde gegevens?",
            "LiveSaver", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer != MessageBoxResult.Yes) return;

        PluginInstances.Remove(_settings, instance);
        _instancesChanged();
        Rebuild();
    }

    public void Renamed() => _instancesChanged();

    /// <summary>Iets in een plugin veranderde buiten de velden om (bv. gekoppeld): opslaan.</summary>
    public void Changed() => _instancesChanged();

    private static void Open(string folder) =>
        Process.Start(new ProcessStartInfo("explorer.exe", $"\"{folder}\"") { UseShellExecute = true });
}
