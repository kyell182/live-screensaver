using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using LiveSaver.Infrastructure;
using LiveSaver.Settings;
using LiveSaver.Settings.Ui;
using LiveSaver.Settings.Ui.Controls;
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
            CheckPasswordFieldSavesTyping();
            AppLog.Info("Zelftest geslaagd");
            Application.Current.Shutdown(0);
        }
        finally
        {
            File.Delete(settingsFile);
        }
    }

    public void Dispose() { }

    /// <summary>Een leeg geheim veld moet wat je typt doorgeven (fout in v1.4.0).</summary>
    private static void CheckPasswordFieldSavesTyping()
    {
        var probe = new Probe();
        var box = new PasswordBox { DataContext = probe };
        BindingOperations.SetBinding(box, PasswordBoxAssist.PasswordProperty,
            new Binding(nameof(Probe.Value)) { Mode = BindingMode.TwoWay });

        box.Password = "zelftest";
        if (probe.Value != "zelftest")
            throw new InvalidOperationException("Geheim invulveld bewaart getypte tekst niet");
    }

    private sealed class Probe : ObservableObject
    {
        private string _value = "";

        public string Value
        {
            get => _value;
            set => Set(ref _value, value);
        }
    }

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
