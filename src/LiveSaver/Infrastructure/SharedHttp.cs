namespace LiveSaver.Infrastructure;

/// <summary>Eén gedeelde HttpClient voor alle providers (voorkomt socket-uitputting).</summary>
public static class SharedHttp
{
    public static HttpClient Client { get; } = Create();

    private static HttpClient Create()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd("LiveSaver/1.0");
        return client;
    }
}
