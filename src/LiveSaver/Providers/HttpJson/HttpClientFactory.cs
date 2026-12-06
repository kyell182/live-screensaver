namespace LiveSaver.Providers.HttpJson;

/// <summary>Eigen HttpClient per plugin, zodat headers en certificaatkeuze niet lekken naar andere bronnen.</summary>
public static class HttpClientFactory
{
    public static HttpClient Create(bool ignoreCertificateErrors)
    {
        var handler = new HttpClientHandler();
        if (ignoreCertificateErrors)
            handler.ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;

        var client = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(15) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("LiveSaver/1.0");
        return client;
    }
}
