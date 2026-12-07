using System.Windows;
using LiveSaver.Agent;
using LiveSaver.Infrastructure;

namespace LiveSaver.Settings.Ui;

/// <summary>Kaart "Snel vergrendelen" in het tabblad Schermbeveiliging.</summary>
public sealed class FastLockViewModel : ObservableObject
{
    private readonly SaverSettings _settings;
    private readonly Action _saveSettings;
    private string _status;

    public FastLockViewModel(SaverSettings settings, Action saveSettings)
    {
        _settings = settings;
        _saveSettings = saveSettings;
        _status = DescribeState();
    }

    public bool Enabled
    {
        get => _settings.Behaviour.FastLock;
        set
        {
            if (_settings.Behaviour.FastLock == value) return;
            _settings.Behaviour.FastLock = value;
            OnPropertyChanged();
            Apply(value);
        }
    }

    public string Status
    {
        get => _status;
        private set => Set(ref _status, value);
    }

    private void Apply(bool enabled)
    {
        try
        {
            _saveSettings();
            AgentControl.Apply(enabled);
            Status = enabled
                ? "Aan: Ctrl+Alt+L toont je live scherm meteen. Start voortaan mee bij het aanmelden."
                : "Uit: Ctrl+Alt+L werkt weer via de snelkoppeling (eventueel pas na opnieuw aanmelden).";
        }
        catch (Exception ex)
        {
            AppLog.Error("Snel vergrendelen instellen mislukt", ex);
            MessageBox.Show(ex.Message, "LiveSaver", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private string DescribeState() => _settings.Behaviour.FastLock
        ? AgentSignals.IsRunning ? "Aan en actief." : "Aan, maar het achtergrondproces draait nu niet (start bij het volgende aanmelden)."
        : "Uit.";
}
