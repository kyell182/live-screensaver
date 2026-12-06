using System.Runtime.InteropServices;
using System.Text.Json;
using LiveSaver.Infrastructure;

namespace LiveSaver.Updates;

/// <summary>Vraagt de nieuwste release op GitHub op en kiest de zip voor deze processor.</summary>
public sealed class GitHubReleaseClient
{
    public const string Repository = "kyell182/live-screensaver";
    private const string LatestUrl = $"https://api.github.com/repos/{Repository}/releases/latest";

    public static string RuntimeId =>
        RuntimeInformation.ProcessArchitecture == Architecture.Arm64 ? "win-arm64" : "win-x64";

    public async Task<ReleaseInfo?> GetLatestAsync(CancellationToken ct)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, LatestUrl);
        request.Headers.Accept.ParseAdd("application/vnd.github+json");

        using var response = await SharedHttp.Client.SendAsync(request, ct);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound) return null; // nog geen release
        response.EnsureSuccessStatusCode(); // andere fout: telt niet als geslaagde controle

        using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync(ct));
        return Parse(doc.RootElement);
    }

    private static ReleaseInfo? Parse(JsonElement root)
    {
        var tag = root.GetProperty("tag_name").GetString() ?? "";
        if (AppVersion.Parse(tag) is not { } version) return null;

        var wanted = $"LiveSaver-{RuntimeId}.zip";
        foreach (var asset in root.GetProperty("assets").EnumerateArray())
        {
            if (asset.GetProperty("name").GetString() != wanted) continue;
            return new ReleaseInfo(
                version,
                tag,
                wanted,
                asset.GetProperty("browser_download_url").GetString() ?? "",
                ReadSha256(asset),
                root.GetProperty("html_url").GetString() ?? "");
        }
        return null;
    }

    private static string? ReadSha256(JsonElement asset) =>
        asset.TryGetProperty("digest", out var digest) && digest.GetString() is { } value
            && value.StartsWith("sha256:", StringComparison.OrdinalIgnoreCase)
            ? value[7..]
            : null;
}
