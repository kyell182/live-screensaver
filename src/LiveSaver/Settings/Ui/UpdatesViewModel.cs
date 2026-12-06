using System.Diagnostics;
using System.Windows;
using System.Windows.Input;
using LiveSaver.Infrastructure;
using LiveSaver.Updates;

namespace LiveSaver.Settings.Ui;

/// <summary>Blok "Updates" in het tabblad Schermbeveiliging.</summary>
public sealed class UpdatesViewModel : ObservableObject
{
    private readonly SaverSettings _settings;
    private readonly UpdateService _service = new();
    private ReleaseInfo? _available;
    private string _status = "";
    private bool _busy;

    public UpdatesViewModel(SaverSettings settings)
    {
        _settings = settings;
        CheckCommand = new RelayCommand(() => _ = CheckAsync());
        InstallCommand = new RelayCommand(() => _ = InstallAsync());
        if (settings.Behaviour.AutoUpdate) _ = CheckAsync();
    }

    public ICommand CheckCommand { get; }
    public ICommand InstallCommand { get; }

    public string CurrentVersion => $"Versie {AppVersion.Display}";

    public bool AutoUpdate
    {
        get => _settings.Behaviour.AutoUpdate;
        set => _settings.Behaviour.AutoUpdate = value;
    }

    public string Status
    {
        get => _status;
        private set => Set(ref _status, value);
    }

    public bool IsUpdateAvailable => _available is not null && !_busy;

    public string InstallLabel => _available is null ? "" : $"Bijwerken naar {_available.Tag}";

    private async Task CheckAsync()
    {
        if (_busy) return;
        SetBusy(true, "Zoeken naar updates…");
        try
        {
            _available = await _service.CheckAsync(CancellationToken.None);
            Status = _available is null ? "Je hebt de nieuwste versie." : $"Nieuwe versie beschikbaar: {_available.Tag}";
        }
        catch (Exception ex)
        {
            AppLog.Error("Zoeken naar updates mislukt", ex);
            Status = "Kon GitHub niet bereiken.";
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task InstallAsync()
    {
        if (_available is null || _busy) return;
        SetBusy(true, $"{_available.Tag} downloaden…");
        try
        {
            await Task.Run(() => _service.InstallAsync(_available, CancellationToken.None));
            Status = $"Bijgewerkt naar {_available.Tag}.";
            RestartIntoNewVersion();
        }
        catch (Exception ex)
        {
            AppLog.Error("Update mislukt", ex);
            Status = $"Update mislukt: {ex.Message}";
            SetBusy(false);
        }
    }

    /// <summary>Start de nieuwe versie van het instellingenvenster en sluit deze.</summary>
    private static void RestartIntoNewVersion()
    {
        var exe = Path.Combine(UpdateService.TargetDirectory, "LiveSaver.exe");
        if (File.Exists(exe)) Process.Start(new ProcessStartInfo(exe) { UseShellExecute = false });

        // Venster netjes sluiten (slaat de instellingen op); dat sluit ook de app af.
        if (Application.Current.MainWindow is { } window) window.Close();
        else Application.Current.Shutdown();
    }

    private void SetBusy(bool busy, string? status = null)
    {
        _busy = busy;
        if (status is not null) Status = status;
        OnPropertyChanged(nameof(IsUpdateAvailable));
        OnPropertyChanged(nameof(InstallLabel));
    }
}
