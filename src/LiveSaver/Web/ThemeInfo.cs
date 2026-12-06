namespace LiveSaver.Web;

/// <param name="HostName">Virtuele host waaronder de themamap in WebView2 bereikbaar is.</param>
public sealed record ThemeInfo(string Id, string Name, string Folder, string HostName, bool IsBuiltIn)
{
    public string StartUrl => $"https://{HostName}/{Id}/index.html";

    public override string ToString() => IsBuiltIn ? Name : $"{Name} (eigen thema)";
}
