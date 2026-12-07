namespace LiveSaver.Settings;

/// <summary>Alle instellingen; wordt als JSON bewaard in %AppData%\LiveSaver\settings.json.</summary>
public sealed class SaverSettings
{
    public AppearanceOptions Appearance { get; set; } = new();
    public List<WidgetSetting> Widgets { get; set; } = [];
    public MonitorOptions Monitors { get; set; } = new();
    public BehaviourOptions Behaviour { get; set; } = new();
    public WeatherOptions Weather { get; set; } = new();
    public CalendarOptions Calendar { get; set; } = new();
    public NewsOptions News { get; set; } = new();
    public HostsOptions Ping { get; set; } = new();
    public ProxmoxOptions Proxmox { get; set; } = new();
    public NetworkOptions Network { get; set; } = new();

    /// <summary>
    /// Ingevulde plugin-instellingen: plugin-id → (veld → waarde). Geheime velden zijn versleuteld
    /// met <see cref="SecretProtector"/>.
    /// </summary>
    public Dictionary<string, Dictionary<string, string>> PluginSettings { get; set; } = new();

    /// <summary>Exemplaren per plugin-id, enkel voor plugins met "multiple": true (zie <see cref="PluginInstance"/>).</summary>
    public Dictionary<string, List<PluginInstance>> PluginInstances { get; set; } = new();

    /// <summary>Zelf gesleepte indelingen per soort scherm (zie <see cref="LayoutProfiles"/>).</summary>
    public Dictionary<string, FreeLayout> FreeLayouts { get; set; } = new();
}
