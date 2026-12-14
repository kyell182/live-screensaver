using System.Net.WebSockets;

namespace LiveSaver.Web.Relay;

/// <summary>Stuurt berichten tussen twee WebSockets door, in beide richtingen, tot een van beide sluit.</summary>
public static class WebSocketPump
{
    public static async Task RunAsync(WebSocket a, WebSocket b, CancellationToken ct)
    {
        using var stop = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var first = await Task.WhenAny(CopyAsync(a, b, stop.Token), CopyAsync(b, a, stop.Token));
        stop.Cancel();
        await CloseAsync(a);
        await CloseAsync(b);
        await first; // fouten van de eerste kant laten zien in het logbestand
    }

    private static async Task CopyAsync(WebSocket from, WebSocket to, CancellationToken ct)
    {
        var buffer = new byte[64 * 1024];
        while (!ct.IsCancellationRequested && from.State == WebSocketState.Open)
        {
            var result = await from.ReceiveAsync(buffer, ct);
            if (result.MessageType == WebSocketMessageType.Close) return;
            await to.SendAsync(buffer.AsMemory(0, result.Count), result.MessageType, result.EndOfMessage, ct);
        }
    }

    private static async Task CloseAsync(WebSocket socket)
    {
        try
        {
            if (socket.State is WebSocketState.Open or WebSocketState.CloseReceived)
                await socket.CloseOutputAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None);
        }
        catch (Exception ex) when (ex is WebSocketException or ObjectDisposedException or IOException) { }
        socket.Dispose();
    }
}
