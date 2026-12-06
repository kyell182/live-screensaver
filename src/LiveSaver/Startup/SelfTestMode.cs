using System.Windows;
using LiveSaver.Infrastructure;
using LiveSaver.Settings;
using LiveSaver.Settings.Ui;
using LiveSaver.Settings.Ui.Themes;

namespace LiveSaver.Startup;

/// <summary>
/// "LiveSaver.exe /selftest": opent het instellingenvenster in licht én donker (buiten beeld),
/// laat alle stijlen en sjablonen laden en sluit af met code 0, of 1 bij een fout.
/// De build draait dit na het compileren, zodat een venster dat crasht nooit een release wordt.
/// </summary>
public sealed class SelfTestMode : IAppMode
{
    public void Start()
    {
        var settingsFile = Path.Combine(Path.GetTempPath(), $"livesaver-selftest-{Guid.NewGuid():N}.json");
        try
        {
            foreach (var theme in new[] { WindowTheme.Dark, WindowTheme.Light })
            {
                ThemeManager.Apply(theme);
                OpenAndClose(new SettingsWindow(new SettingsViewModel(new SettingsStore(settingsFile))));
            }
            AppLog.Info("Zelftest geslaagd");
            Application.Current.Shutdown(0);
        }
        finally
        {
            File.Delete(settingsFile);
        }
    }

    public void Dispose() { }

    private static void OpenAndClose(Window window)
    {
        window.WindowStartupLocation = WindowStartupLocation.Manual;
        window.Left = -20000;
        window.Top = -20000;
        window.ShowActivated = false;
        window.Show();
        window.UpdateLayout();
        window.Close();
    }
}
