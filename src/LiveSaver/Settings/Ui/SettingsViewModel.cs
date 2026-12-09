using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Windows.Input;
using LiveSaver.Infrastructure;
using LiveSaver.Screens;
using LiveSaver.Settings.Ui.Plugins;
using LiveSaver.Widgets;

namespace LiveSaver.Settings.Ui;

/// <summary>Bundelt de tabs van het instellingenvenster en regelt opslaan/testen.</summary>
public sealed class SettingsViewModel : ObservableObject
{
    private readonly SettingsStore _store;
    private readonly SaverSettings _settings;
    private string _saveStatus = "";

    public SettingsViewModel(SettingsStore store)
    {
        _store = store;
        _settings = store.Load();

        Appearance = new AppearanceViewModel(_settings);
        Sources = new SourcesViewModel(_settings);
        Screensaver = new ScreensaverViewModel(Save);
        FastLock = new FastLockViewModel(_settings, Save);
        Updates = new UpdatesViewModel(_settings);
        Widgets = new ObservableCollection<WidgetItemViewModel>(CreateWidgetItems(_settings));
        Monitors = CreateMonitorItems(_settings);
        Layouts = new LayoutsViewModel(_settings, Save);
        Plugins = new PluginsViewModel(_settings, OnPluginInstancesChanged);

        SaveCommand = new RelayCommand(Save);
        TestCommand = new RelayCommand(Test);
        OpenThemesFolderCommand = new RelayCommand(() => OpenFolder(AppPaths.UserThemesDir));
        OpenWidgetsFolderCommand = new RelayCommand(() => OpenFolder(AppPaths.UserWidgetsDir));
        OpenLogCommand = new RelayCommand(() => OpenFolder(AppPaths.LocalDir));
    }

    public AppearanceViewModel Appearance { get; }
    public SourcesViewModel Sources { get; }
    public ScreensaverViewModel Screensaver { get; }
    public FastLockViewModel FastLock { get; }
    public UpdatesViewModel Updates { get; }
    public ObservableCollection<WidgetItemViewModel> Widgets { get; }
    public IReadOnlyList<MonitorItemViewModel> Monitors { get; }
    public LayoutsViewModel Layouts { get; }
    public PluginsViewModel Plugins { get; }

    public ICommand SaveCommand { get; }
    public ICommand TestCommand { get; }
    public ICommand OpenThemesFolderCommand { get; }
    public ICommand OpenWidgetsFolderCommand { get; }
    public ICommand OpenLogCommand { get; }

    public string SaveStatus
    {
        get => _saveStatus;
        private set => Set(ref _saveStatus, value);
    }

    public void Save()
    {
        _store.Save(_settings);
        SaveStatus = $"Opgeslagen om {DateTime.Now:HH:mm:ss}";
    }

    /// <summary>Exemplaar toegevoegd, verwijderd of hernoemd: opslaan, catalogus herladen en widgetlijst vernieuwen.</summary>
    private void OnPluginInstancesChanged()
    {
        Save();
        WidgetCatalog.Reload();
        WidgetSettingsMerger.Merge(_settings.Widgets);
        Widgets.Clear();
        foreach (var item in CreateWidgetItems(_settings)) Widgets.Add(item);
    }

    private void Test()
    {
        Save();
        var exe = Environment.ProcessPath;
        if (exe is not null) Process.Start(new ProcessStartInfo(exe, "/s") { UseShellExecute = false });
    }

    private static void OpenFolder(string path) =>
        Process.Start(new ProcessStartInfo("explorer.exe", $"\"{path}\"") { UseShellExecute = true });

    private static List<WidgetItemViewModel> CreateWidgetItems(SaverSettings settings) =>
        settings.Widgets
            .Select(w => (Setting: w, Definition: WidgetCatalog.Find(w.Id)))
            .Where(x => x.Definition is not null)
            .Select(x => new WidgetItemViewModel(x.Setting, x.Definition!))
            .ToList();

    private static List<MonitorItemViewModel> CreateMonitorItems(SaverSettings settings)
    {
        var policy = new MonitorLayoutPolicy(settings);
        var themes = MonitorItemViewModel.ThemeChoices();
        return MonitorEnumerator.GetAll()
            .Select(m => new MonitorItemViewModel(m, settings.Monitors, policy.LayoutFor(m), themes))
            .ToList();
    }
}
