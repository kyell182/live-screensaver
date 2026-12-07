using System.Diagnostics;
using System.Windows.Input;
using LiveSaver.Infrastructure;
using LiveSaver.Plugins;

namespace LiveSaver.Settings.Ui.Plugins;

/// <summary>Tabblad Plugins: de pluginmap openen en per plugin de velden die hij nodig heeft (sleutels, servers, ...).</summary>
public sealed class PluginsViewModel
{
    public PluginsViewModel(SaverSettings settings)
    {
        OpenFolderCommand = new RelayCommand(() => Open(AppPaths.UserWidgetsDir));
        Cards = PluginCatalog.All
            .OrderByDescending(p => p.Manifest.Settings.Count > 0)
            .ThenBy(p => p.Manifest.Label)
            .Select(p => new PluginCardViewModel(settings, p))
            .ToList();
    }

    public ICommand OpenFolderCommand { get; }

    public IReadOnlyList<PluginCardViewModel> Cards { get; }
    public bool IsEmpty => Cards.Count == 0;

    private static void Open(string folder) =>
        Process.Start(new ProcessStartInfo("explorer.exe", $"\"{folder}\"") { UseShellExecute = true });
}
