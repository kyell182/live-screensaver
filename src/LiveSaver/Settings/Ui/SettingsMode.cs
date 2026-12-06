using System.Windows;
using LiveSaver.Settings.Ui.Themes;
using LiveSaver.Startup;

namespace LiveSaver.Settings.Ui;

/// <summary>Opent het instellingenvenster (dubbelklik op de .exe, of "Instellingen" bij de schermbeveiliging).</summary>
public sealed class SettingsMode : IAppMode
{
    private SettingsWindow? _window;

    public void Start()
    {
        var viewModel = new SettingsViewModel(new SettingsStore());
        ThemeManager.Apply(viewModel.Appearance.WindowTheme);
        _window = new SettingsWindow(viewModel);
        _window.Closed += (_, _) => Application.Current.Shutdown();
        _window.Show();
    }

    public void Dispose() { }
}
