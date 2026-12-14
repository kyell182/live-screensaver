using LiveSaver.Plugins;
using LiveSaver.Providers.Audio;
using LiveSaver.Providers.Battery;
using LiveSaver.Providers.Calendar;
using LiveSaver.Providers.Disks;
using LiveSaver.Providers.Media;
using LiveSaver.Providers.Network;
using LiveSaver.Providers.News;
using LiveSaver.Providers.Hosts;
using LiveSaver.Providers.HttpJson;
using LiveSaver.Providers.Mqtt;
using LiveSaver.Providers.Proxmox;
using LiveSaver.Providers.Proxmox.History;
using LiveSaver.Providers.Hardware;
using LiveSaver.Providers.Weather;
using LiveSaver.Settings;

namespace LiveSaver.Providers.Abstractions;

/// <summary>Maakt alleen de providers aan die door een zichtbare widget gebruikt worden.</summary>
public sealed class ProviderFactory
{
    private readonly SaverSettings _settings;

    public ProviderFactory(SaverSettings settings) => _settings = settings;

    public IReadOnlyList<IDataProvider> CreateFor(IEnumerable<string> sourceIds) =>
        sourceIds.Distinct().Select(Create).OfType<IDataProvider>().ToList();

    private IDataProvider? Create(string sourceId) => sourceId switch
    {
        SourceIds.Weather => new WeatherProvider(_settings.Weather),
        SourceIds.Media => new MediaProvider(),
        SourceIds.System => new SystemProvider(),
        SourceIds.Disks => new DisksProvider(),
        SourceIds.Network => new NetworkProvider(_settings.Network),
        SourceIds.Battery => new BatteryProvider(),
        SourceIds.Calendar => new CalendarProvider(_settings.Calendar),
        SourceIds.News => new NewsProvider(_settings.News),
        SourceIds.Ping => new PingProvider(_settings.Ping),
        SourceIds.Proxmox => new ProxmoxProvider(_settings.Proxmox),
        SourceIds.ProxmoxHistory => new ProxmoxHistoryProvider(_settings.Proxmox),
        SourceIds.Audio => new AudioProvider(),
        _ when sourceId.StartsWith(PluginWidget.SourcePrefix, StringComparison.Ordinal) => CreatePluginProvider(sourceId),
        _ => null
    };

    private IDataProvider? CreatePluginProvider(string sourceId) =>
        PluginCatalog.FindBySource(sourceId) is { } plugin && PluginSourceResolver.Resolve(plugin, _settings) is { } source
            ? CreateForSource(sourceId, source)
            : null;

    private static IDataProvider CreateForSource(string sourceId, PluginSource source) =>
        source.IsMqtt ? new MqttJsonProvider(sourceId, source) : new HttpJsonProvider(sourceId, source);
}
