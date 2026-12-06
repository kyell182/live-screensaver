using LiveSaver.Screens;

namespace LiveSaver.Settings.Ui;

/// <summary>Eén aangesloten scherm met de gekozen layout.</summary>
public sealed class MonitorItemViewModel : ObservableObject
{
    private readonly MonitorOptions _options;
    private readonly MonitorInfo _monitor;

    public MonitorItemViewModel(MonitorInfo monitor, MonitorOptions options, MonitorLayout current)
    {
        _monitor = monitor;
        _options = options;
        _layout = current;
    }

    private MonitorLayout _layout;

    public string Name => _monitor.DisplayName;

    public MonitorLayout Layout
    {
        get => _layout;
        set
        {
            if (!Set(ref _layout, value)) return;
            _options.PerMonitor[_monitor.DeviceName] = value;
        }
    }
}
