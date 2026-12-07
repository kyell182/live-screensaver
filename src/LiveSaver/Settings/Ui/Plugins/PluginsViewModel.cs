using System.Diagnostics;
using System.Windows.Input;
using LiveSaver.Infrastructure;
using LiveSaver.Plugins;
using LiveSaver.Updates;

namespace LiveSaver.Settings.Ui.Plugins;

/// <summary>Tabblad Plugins: plugins downloaden en per plugin de velden die hij nodig heeft (sleutels, servers, ...).</summary>
public sealed class PluginsViewModel
{
    private const string DownloadUrl = $"https://github.com/{GitHubReleaseClient.Repository}/releases/latest";

    public PluginsViewModel(SaverSettings settings)
    {
        DownloadCommand = new RelayCommand(() => Open(DownloadUrl));
        OpenFolderCommand = new RelayCommand(() => Open(AppPaths.UserWidgetsDir));
        Cards = PluginCatalog.All
            .OrderByDescending(p => p.Manifest.Settings.Count > 0)
            .ThenBy(p => p.Manifest.Label)
            .Select(p => new PluginCardViewModel(settings, p))
            .ToList();
    }

    public ICommand DownloadCommand { get; }
    public ICommand OpenFolderCommand { get; }

    public IReadOnlyList<PluginCardViewModel> Cards { get; }
    public bool IsEmpty => Cards.Count == 0;

    private static void Open(string target) =>
        Process.Start(new ProcessStartInfo(target) { UseShellExecute = true });
}
