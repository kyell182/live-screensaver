using System.Text.Json;
using LiveSaver.Data;
using LiveSaver.Infrastructure;
using LiveSaver.Web.Requests;
using Microsoft.Web.WebView2.Core;

namespace LiveSaver.Web;

/// <summary>
/// Verbindt één webpagina met de DataHub. De pagina meldt "ready", krijgt dan zijn configuratie
/// en de laatst bekende gegevens, en daarna elke update.
/// </summary>
public sealed class WebBridge : IDisposable
{
    private readonly CoreWebView2 _core;
    private readonly DataHub _hub;
    private readonly PageConfig _config;
    private bool _ready;

    public WebBridge(CoreWebView2 core, DataHub hub, PageConfig config)
    {
        _core = core;
        _hub = hub;
        _config = config;

        _core.WebMessageReceived += OnMessage;
        _core.NavigationStarting += (_, _) => _ready = false;
        _hub.Published += OnPublished;
    }

    /// <summary>Alle andere berichten van de pagina (bv. de editor die een nieuwe indeling meldt).</summary>
    public event Action<JsonElement>? MessageReceived;

    public void Dispose()
    {
        _hub.Published -= OnPublished;
        _core.WebMessageReceived -= OnMessage;
    }

    private void OnMessage(object? sender, CoreWebView2WebMessageReceivedEventArgs e)
    {
        try
        {
            using var doc = JsonDocument.Parse(e.WebMessageAsJson);
            var type = doc.RootElement.TryGetProperty("type", out var t) ? t.GetString() : null;
            if (type == "ready") OnPageReady();
            else if (type is not null && PageRequests.TryHandle(type, doc.RootElement.Clone(), Send)) { }
            else MessageReceived?.Invoke(doc.RootElement.Clone());
        }
        catch (Exception ex)
        {
            AppLog.Error("Ongeldig bericht van de pagina", ex);
        }
    }

    private void OnPageReady()
    {
        _ready = true;
        Send(new { type = "config", config = _config });
        foreach (var update in _hub.Snapshot()) OnPublished(update);
    }

    private void OnPublished(DataUpdate update)
    {
        if (_ready) Send(new { type = "data", source = update.Source, payload = update.Payload });
    }

    private void Send(object message)
    {
        try
        {
            _core.PostWebMessageAsJson(JsonSerializer.Serialize(message, JsonDefaults.Web));
        }
        catch (Exception ex)
        {
            AppLog.Error("Bericht naar pagina mislukt", ex);
        }
    }
}
