using System.Windows.Input;
using LiveSaver.Plugins;
using LiveSaver.Plugins.Pairing;

namespace LiveSaver.Settings.Ui.Plugins;

/// <summary>
/// De knop Koppelen bij een plugin die met een code koppelt: vraagt een code, toont hem en wacht tot iemand
/// hem intypt (bv. in de monitor). Nog eens klikken stopt het wachten.
/// </summary>
public sealed class PluginPairingViewModel : ObservableObject
{
    private readonly SaverSettings _settings;
    private readonly PluginWidget _plugin;
    private readonly Action _paired;
    private CancellationTokenSource? _waiting;
    private string _code = "";
    private string _status = "";

    /// <param name="paired">Na het koppelen: het token is bewaard, de rest van het venster mag bijwerken en opslaan.</param>
    public PluginPairingViewModel(SaverSettings settings, PluginWidget plugin, Action paired)
    {
        _settings = settings;
        _plugin = plugin;
        _paired = paired;
        Help = plugin.Manifest.Pairing?.Help ?? "Typ deze code in op de server.";
        PairCommand = new RelayCommand(() => _ = ToggleAsync());
    }

    public string Help { get; }
    public ICommand PairCommand { get; }
    public bool IsWaiting => _waiting is not null;
    public string ButtonLabel => IsWaiting ? "Stoppen" : "Koppelen";
    public bool HasCode => _code.Length > 0;

    /// <summary>De code, in twee groepjes van drie zodat hij makkelijk over te typen is.</summary>
    public string Code
    {
        get => _code;
        private set
        {
            Set(ref _code, value);
            OnPropertyChanged(nameof(HasCode));
        }
    }

    public string Status
    {
        get => _status;
        private set => Set(ref _status, value);
    }

    private async Task ToggleAsync()
    {
        if (_waiting is { } running)
        {
            running.Cancel();
            return;
        }

        using var waiting = _waiting = new CancellationTokenSource();
        Changed();
        try
        {
            using var pairing = new PluginPairing(_settings, _plugin);
            Status = "Code vragen…";
            var (code, secret) = await pairing.StartAsync(waiting.Token);
            Code = Pretty(code);
            Status = "Wachten tot je de code intypt…";
            Status = await pairing.WaitAsync(secret, waiting.Token) switch
            {
                PairingResult.Paired => Done(),
                PairingResult.Expired => "De code is vervallen. Klik opnieuw op Koppelen voor een nieuwe.",
                _ => ""
            };
        }
        catch (PairingException ex)
        {
            Status = ex.Message;
        }
        catch (OperationCanceledException)
        {
            Status = "";
        }
        finally
        {
            Code = "";
            _waiting = null;
            Changed();
        }
    }

    private string Done()
    {
        _paired();
        return $"Gekoppeld om {DateTime.Now:HH:mm}. Zet de widget aan in Widgets als dat nog niet zo is.";
    }

    private void Changed()
    {
        OnPropertyChanged(nameof(IsWaiting));
        OnPropertyChanged(nameof(ButtonLabel));
    }

    private static string Pretty(string code) => code.Length == 6 ? $"{code[..3]} {code[3..]}" : code;
}
