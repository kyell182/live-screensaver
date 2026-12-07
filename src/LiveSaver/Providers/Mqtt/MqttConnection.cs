using System.Text;
using LiveSaver.Plugins;
using MQTTnet;
using MQTTnet.Client;

namespace LiveSaver.Providers.Mqtt;

/// <summary>Eén MQTT-verbinding: verbinden (met of zonder TLS), abonneren en berichten versturen.</summary>
public sealed class MqttConnection : IDisposable
{
    private readonly PluginSource _source;
    private readonly IMqttClient _client = new MqttFactory().CreateMqttClient();

    public MqttConnection(PluginSource source, Func<string, Task> onMessage)
    {
        _source = source;
        _client.ApplicationMessageReceivedAsync += e =>
            onMessage(Encoding.UTF8.GetString(e.ApplicationMessage.PayloadSegment));
    }

    public bool IsConnected => _client.IsConnected;

    public async Task ConnectAsync(CancellationToken ct)
    {
        await _client.ConnectAsync(BuildOptions(), ct);

        if (!string.IsNullOrWhiteSpace(_source.Topic))
        {
            var subscribe = new MqttClientSubscribeOptionsBuilder().WithTopicFilter(_source.Topic).Build();
            await _client.SubscribeAsync(subscribe, ct);
        }
    }

    public Task PublishAsync(string topic, string payload, CancellationToken ct)
    {
        var message = new MqttApplicationMessageBuilder().WithTopic(topic).WithPayload(payload).Build();
        return _client.PublishAsync(message, ct);
    }

    public void Dispose() => _client.Dispose();

    private MqttClientOptions BuildOptions()
    {
        var uri = new Uri(_source.Url);
        var useTls = uri.Scheme.Equals("mqtts", StringComparison.OrdinalIgnoreCase);
        var port = uri.IsDefaultPort || uri.Port <= 0 ? (useTls ? 8883 : 1883) : uri.Port;

        var builder = new MqttClientOptionsBuilder()
            .WithTcpServer(uri.Host, port)
            .WithClientId($"livesaver-{Guid.NewGuid():N}"[..23])
            .WithCleanSession()
            .WithTimeout(TimeSpan.FromSeconds(10));

        if (!string.IsNullOrEmpty(_source.Username))
            builder = builder.WithCredentials(_source.Username, _source.Password ?? "");

        if (useTls)
        {
#pragma warning disable CS0618 // eenvoudigste TLS-API van MQTTnet 4.x; werkt in alle 4.x-versies
            builder = builder.WithTls(new MqttClientOptionsBuilderTlsParameters
            {
                UseTls = true,
                // Printers en thuisservers gebruiken meestal een zelfondertekend certificaat.
                AllowUntrustedCertificates = _source.IgnoreCertificateErrors,
                IgnoreCertificateChainErrors = _source.IgnoreCertificateErrors,
                IgnoreCertificateRevocationErrors = _source.IgnoreCertificateErrors,
                CertificateValidationHandler = _source.IgnoreCertificateErrors ? _ => true : null
            });
#pragma warning restore CS0618
        }
        return builder.Build();
    }
}
