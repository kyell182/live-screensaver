namespace LiveSaver.Web;

/// <param name="HostName">Virtuele host waaronder de themamap in WebView2 bereikbaar is.</param>
/// <param name="Sources">Databronnen die het thema zelf gebruikt (theme.json "sources"), bv. "audio" voor VU-meters.</param>
public sealed record ThemeInfo(string Id, string Name, string Folder, string HostName, bool IsBuiltIn, IReadOnlyList<string> Sources)
{
    public string StartUrl => $"https://{HostName}/{Id}/index.html";

    public override string ToString() => IsBuiltIn ? Name : $"{Name} (eigen thema)";
}
