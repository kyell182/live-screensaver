using System.Windows;
using LiveSaver.Startup;

namespace LiveSaver.Settings.Ui;

/// <summary>Opent het instellingenvenster (dubbelklik op de .exe, of "Instellingen" bij de schermbeveiliging).</summary>
public sealed class SettingsMode : IAppMode
{
    private SettingsWindow? _window;

    public void Start()
    {
        _window = new SettingsWindow(new SettingsViewModel(new SettingsStore()));
        _window.Closed += (_, _) => Application.Current.Shutdown();
        _window.Show();
    }

    public void Dispose() { }
}
