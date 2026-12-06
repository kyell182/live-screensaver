using System.Windows;
using System.Windows.Input;
using LiveSaver.Infrastructure;
using LiveSaver.Install;

namespace LiveSaver.Settings.Ui;

/// <summary>Tab "Schermbeveiliging": LiveSaver installeren en instellen in Windows.</summary>
public sealed class ScreensaverViewModel : ObservableObject
{
    private readonly Action _saveSettings;
    private int _timeoutMinutes;
    private bool _lockOnResume;
    private string _status = "";

    public ScreensaverViewModel(Action saveSettings)
    {
        _saveSettings = saveSettings;
        var state = ScreensaverRegistration.Read(AppInstaller.InstalledScrPath);
        _timeoutMinutes = state.TimeoutMinutes;
        _lockOnResume = state.LockOnResume;
        _status = state.IsOurs ? "LiveSaver is je schermbeveiliging." : "LiveSaver is nog niet ingesteld.";

        ApplyCommand = new RelayCommand(Apply);
        DisableCommand = new RelayCommand(Disable);
    }

    public ICommand ApplyCommand { get; }
    public ICommand DisableCommand { get; }

    public int TimeoutMinutes
    {
        get => _timeoutMinutes;
        set => Set(ref _timeoutMinutes, Math.Clamp(value, 1, 999));
    }

    public bool LockOnResume
    {
        get => _lockOnResume;
        set => Set(ref _lockOnResume, value);
    }

    public string Status
    {
        get => _status;
        private set => Set(ref _status, value);
    }

    public string InstallFolder => AppPaths.InstallDir;

    private void Apply()
    {
        try
        {
            _saveSettings();
            var scr = AppInstaller.InstallOrUpdate();
            ScreensaverRegistration.Apply(scr, TimeoutMinutes, LockOnResume);
            Status = $"Ingesteld: start na {TimeoutMinutes} min" + (LockOnResume ? ", daarna aanmeldscherm." : ".");
        }
        catch (Exception ex)
        {
            AppLog.Error("Instellen als schermbeveiliging mislukt", ex);
            MessageBox.Show(ex.Message, "LiveSaver", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void Disable()
    {
        ScreensaverRegistration.Disable();
        Status = "Schermbeveiliging uitgeschakeld.";
    }
}
