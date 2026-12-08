using System.Text.Json;
using System.Text.Json.Nodes;
using LiveSaver.Infrastructure;
using LiveSaver.Plugins;
using LiveSaver.Providers.Abstractions;

namespace LiveSaver.Providers.Mqtt;

/// <summary>
/// Plugin-bron via MQTT. Berichten komen live binnen; elke paar seconden geeft deze provider
/// de laatste (eventueel samengevoegde) toestand door aan de widget. Valt de verbinding weg,
/// dan wordt bij de volgende ronde opnieuw verbonden.
/// </summary>
public sealed class MqttJsonProvider : DataProviderBase
{
    private static readonly TimeSpan MinimumInterval = TimeSpan.FromSeconds(1);
    private static readonly TimeSpan RetryDelay = TimeSpan.FromSeconds(30);

    private readonly PluginSource _source;
    private readonly MqttConnection _connection;
    private readonly object _gate = new();
    private JsonNode? _state;
    private bool _hasNewData;
    private DateTime _lastPublish = DateTime.MinValue;
    private DateTime _nextConnectAttempt = DateTime.MinValue;
    private bool _unreachable;

    public MqttJsonProvider(string sourceId, PluginSource source)
        : base(sourceId, Max(TimeSpan.FromSeconds(source.IntervalSeconds), MinimumInterval))
    {
        _source = source;
        _connection = new MqttConnection(source, OnMessageAsync);
    }

    public override async Task<object?> FetchAsync(CancellationToken ct)
    {
        if (!_connection.IsConnected && !await TryConnectAsync(ct)) return null;

        await PublishIfDueAsync(ct);

        lock (_gate)
        {
            if (!_hasNewData || _state is null) return null;
            _hasNewData = false;
            return JsonSerializer.SerializeToElement(_state);
        }
    }

    /// <summary>
    /// Verbindt opnieuw, maar na een mislukte poging pas na <see cref="RetryDelay"/>. Een toestel dat uit staat
    /// (printer 's nachts) geeft één regel in het logbestand, niet elke halve minuut een nieuwe.
    /// </summary>
    private async Task<bool> TryConnectAsync(CancellationToken ct)
    {
        if (DateTime.UtcNow < _nextConnectAttempt) return false;
        _nextConnectAttempt = DateTime.UtcNow + RetryDelay;

        try
        {
            await _connection.ConnectAsync(ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            if (!_unreachable)
                AppLog.Info($"MQTT voor '{SourceId}' niet bereikbaar ({ex.GetType().Name}); nieuwe poging elke {RetryDelay.TotalSeconds:0} s");
            _unreachable = true;
            return false;
        }

        _unreachable = false;
        AppLog.Info($"MQTT verbonden voor '{SourceId}'");
        _nextConnectAttempt = DateTime.MinValue;
        _lastPublish = DateTime.MinValue; // na (her)verbinden meteen de volledige toestand vragen
        return true;
    }

    protected override void DisposeCore() => _connection.Dispose();

    private Task OnMessageAsync(string payload)
    {
        try
        {
            var update = JsonNode.Parse(payload);
            lock (_gate)
            {
                _state = _source.Merge ? JsonMerger.Merge(_state, update) : update;
                _hasNewData = true;
            }
        }
        catch (JsonException)
        {
            // Geen JSON (bv. een gewone tekstwaarde): als tekst doorgeven.
            lock (_gate)
            {
                _state = JsonValue.Create(payload);
                _hasNewData = true;
            }
        }
        return Task.CompletedTask;
    }

    private async Task PublishIfDueAsync(CancellationToken ct)
    {
        if (_source.Publish is not { } publish || string.IsNullOrWhiteSpace(publish.Topic)) return;

        var due = _lastPublish == DateTime.MinValue
                  || publish.EverySeconds > 0 && DateTime.UtcNow - _lastPublish >= TimeSpan.FromSeconds(publish.EverySeconds);
        if (!due) return;

        await _connection.PublishAsync(publish.Topic, publish.Payload, ct);
        _lastPublish = DateTime.UtcNow;
    }

    private static TimeSpan Max(TimeSpan a, TimeSpan b) => a > b ? a : b;
}
