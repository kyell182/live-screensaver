namespace LiveSaver.Settings.Ui;

/// <summary>Tab "Bronnen": waar de online- en homelab-widgets hun gegevens halen.</summary>
public sealed class SourcesViewModel : ObservableObject
{
    private readonly SaverSettings _s;
    private string _proxmoxSecret;

    public SourcesViewModel(SaverSettings settings)
    {
        _s = settings;
        _proxmoxSecret = SecretProtector.Unprotect(settings.Proxmox.ProtectedSecret);
        Network = new NetworkOptionsViewModel(settings.Network);
    }

    /// <summary>Welke interfaces en gegevens de netwerkwidget toont.</summary>
    public NetworkOptionsViewModel Network { get; }

    public string City
    {
        get => _s.Weather.City;
        set
        {
            if (_s.Weather.City == value) return;
            _s.Weather.City = value;
            _s.Weather.Latitude = _s.Weather.Longitude = null; // opnieuw opzoeken
            OnPropertyChanged();
        }
    }

    public string IcsUrls
    {
        get => string.Join(Environment.NewLine, _s.Calendar.IcsUrls);
        set => _s.Calendar.IcsUrls = SplitLines(value);
    }

    public int DaysAhead
    {
        get => _s.Calendar.DaysAhead;
        set => _s.Calendar.DaysAhead = Math.Clamp(value, 1, 60);
    }

    public string FeedUrl
    {
        get => _s.News.FeedUrl;
        set => _s.News.FeedUrl = value.Trim();
    }

    public string Hosts
    {
        get => string.Join(Environment.NewLine, _s.Ping.Hosts);
        set => _s.Ping.Hosts = SplitLines(value);
    }

    public string ProxmoxUrl
    {
        get => _s.Proxmox.BaseUrl;
        set => _s.Proxmox.BaseUrl = value.Trim();
    }

    public string ProxmoxTokenId
    {
        get => _s.Proxmox.TokenId;
        set => _s.Proxmox.TokenId = value.Trim();
    }

    public string ProxmoxSecret
    {
        get => _proxmoxSecret;
        set
        {
            _proxmoxSecret = value;
            _s.Proxmox.ProtectedSecret = SecretProtector.Protect(value);
        }
    }

    public bool ProxmoxIgnoreCertificate
    {
        get => _s.Proxmox.IgnoreCertificateErrors;
        set => _s.Proxmox.IgnoreCertificateErrors = value;
    }

    private static List<string> SplitLines(string text) =>
        text.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).ToList();
}
