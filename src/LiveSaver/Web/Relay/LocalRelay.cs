using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Security.Cryptography;
using LiveSaver.Infrastructure;

namespace LiveSaver.Web.Relay;

/// <summary>
/// Een kleine WebSocket-brug op deze pc (alleen 127.0.0.1): de pagina verbindt met ws://127.0.0.1:poort/s/{code},
/// LiveSaver verbindt met de echte server mét de headers die een browser niet kan meesturen (bv. een API-token)
/// en stuurt alles door. Elke code werkt één keer en vervalt na een minuut.
/// </summary>
public sealed class LocalRelay
{
    private static readonly TimeSpan CodeLifetime = TimeSpan.FromMinutes(1);
    private static readonly Lazy<LocalRelay> Instance = new(() => new LocalRelay());

    private readonly ConcurrentDictionary<string, (RelayTarget Target, DateTime Expires)> _waiting = new();
    private readonly TcpListener _listener = new(IPAddress.Loopback, 0);

    private LocalRelay()
    {
        _listener.Start();
        Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
        _ = AcceptLoopAsync();
    }

    public static LocalRelay Shared => Instance.Value;

    public int Port { get; }

    /// <summary>Zet een doel klaar en geeft het adres waarmee de pagina er (één keer) bij kan.</summary>
    public string Open(RelayTarget target)
    {
        foreach (var old in _waiting.Where(w => w.Value.Expires < DateTime.UtcNow).Select(w => w.Key).ToList())
            _waiting.TryRemove(old, out _);

        var code = Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant();
        _waiting[code] = (target, DateTime.UtcNow + CodeLifetime);
        return $"ws://127.0.0.1:{Port}/s/{code}";
    }

    private async Task AcceptLoopAsync()
    {
        while (true)
        {
            TcpClient client;
            try { client = await _listener.AcceptTcpClientAsync(); }
            catch (ObjectDisposedException) { return; }
            _ = Task.Run(() => ServeAsync(client));
        }
    }

    private async Task ServeAsync(TcpClient client)
    {
        using var _ = client;
        var stream = client.GetStream();
        try
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
            var request = await WebSocketHandshake.ReadRequestAsync(stream, timeout.Token);
            var code = request?.Path.StartsWith("/s/", StringComparison.Ordinal) == true ? request.Value.Path[3..] : null;
            if (request is not { } r || code is null || !_waiting.TryRemove(code, out var entry) || entry.Expires < DateTime.UtcNow
                || !r.Headers.TryGetValue("sec-websocket-key", out var key))
            {
                await WebSocketHandshake.RejectAsync(stream, timeout.Token);
                return;
            }

            using var server = await ConnectAsync(entry.Target);
            var wantsProtocol = r.Headers.GetValueOrDefault("sec-websocket-protocol")?.Split(',').Select(p => p.Trim())
                .Contains(entry.Target.SubProtocol) == true;
            await WebSocketHandshake.AcceptAsync(stream, key, wantsProtocol ? entry.Target.SubProtocol : null, timeout.Token);

            using var page = WebSocket.CreateFromStream(stream, new WebSocketCreationOptions
            {
                IsServer = true,
                SubProtocol = wantsProtocol ? entry.Target.SubProtocol : null,
                KeepAliveInterval = TimeSpan.FromSeconds(30)
            });
            await WebSocketPump.RunAsync(page, server, CancellationToken.None);
        }
        catch (Exception ex)
        {
            AppLog.Error("Lokale brug (console) mislukt", ex);
        }
    }

    private static async Task<ClientWebSocket> ConnectAsync(RelayTarget target)
    {
        var socket = new ClientWebSocket();
        socket.Options.AddSubProtocol(target.SubProtocol);
        foreach (var (name, value) in target.Headers) socket.Options.SetRequestHeader(name, value);
        if (target.IgnoreCertificateErrors) socket.Options.RemoteCertificateValidationCallback = (_, _, _, _) => true;
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        await socket.ConnectAsync(target.WebSocket, timeout.Token);
        return socket;
    }
}
