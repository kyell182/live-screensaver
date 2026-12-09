using LiveSaver.Screens;
using LiveSaver.Screens.Care;
using LiveSaver.Web;

namespace LiveSaver.Settings.Ui;

/// <summary>Eén aangesloten scherm met de gekozen layout, (optioneel) een eigen thema en het soort scherm.</summary>
public sealed class MonitorItemViewModel : ObservableObject
{
    /// <summary>Lege id = "zelfde thema als in Uiterlijk".</summary>
    public const string DefaultThemeId = "";

    private readonly MonitorOptions _options;
    private readonly MonitorInfo _monitor;
    private MonitorLayout _layout;
    private string _themeId;
    private string _panelKey;

    public MonitorItemViewModel(MonitorInfo monitor, MonitorOptions options, MonitorLayout current, IReadOnlyList<Choice<string>> themes)
    {
        _monitor = monitor;
        _options = options;
        _layout = current;
        _themeId = options.PerMonitorTheme.TryGetValue(monitor.DeviceName, out var id) ? id : DefaultThemeId;
        Themes = themes;
        _panelKey = options.PerMonitorPanel.TryGetValue(monitor.DeviceName, out var panel) ? panel.ToString() : AutomaticPanel;
        PanelChoices = Choices.PanelsFor(monitor.DetectedPanel);
    }

    public string Name => _monitor.DisplayName;
    public IReadOnlyList<Choice<string>> Themes { get; }

    public MonitorLayout Layout
    {
        get => _layout;
        set
        {
            if (!Set(ref _layout, value)) return;
            _options.PerMonitor[_monitor.DeviceName] = value;
        }
    }

    public string ThemeId
    {
        get => _themeId;
        set
        {
            if (!Set(ref _themeId, value ?? DefaultThemeId)) return;
            if (_themeId.Length == 0) _options.PerMonitorTheme.Remove(_monitor.DeviceName);
            else _options.PerMonitorTheme[_monitor.DeviceName] = _themeId;
        }
    }

    /// <summary>Lege sleutel = het automatisch herkende soort scherm gebruiken.</summary>
    public const string AutomaticPanel = "";

    /// <summary>"Automatisch: OLED" + LCD, OLED, ... Bepaalt hoe het scherm gespaard wordt.</summary>
    public IReadOnlyList<Choice<string>> PanelChoices { get; }

    /// <summary>Waarom dit soort scherm herkend is (tooltip).</summary>
    public string PanelReason => _monitor.DetectedPanel is { } guess
        ? $"Automatisch herkend als {Choices.PanelLabel(guess.Panel)}: {guess.Reason}. Klopt het niet, kies dan zelf."
        : "Kon het soort scherm niet herkennen; kies het zelf.";

    public string PanelKey
    {
        get => _panelKey;
        set
        {
            if (!Set(ref _panelKey, value ?? AutomaticPanel)) return;
            if (Enum.TryParse<DisplayPanel>(_panelKey, out var panel)) _options.PerMonitorPanel[_monitor.DeviceName] = panel;
            else _options.PerMonitorPanel.Remove(_monitor.DeviceName);
        }
    }

    /// <summary>"Zoals Uiterlijk" + alle thema's.</summary>
    public static IReadOnlyList<Choice<string>> ThemeChoices() =>
        new[] { new Choice<string>(DefaultThemeId, "Zoals in Uiterlijk") }
            .Concat(ThemeCatalog.All().Select(t => new Choice<string>(t.Id, t.ToString())))
            .ToList();
}
