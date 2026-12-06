using LiveSaver.Providers.Abstractions;
using LiveSaver.Settings;

namespace LiveSaver.Providers.Proxmox;

/// <summary>Status van je Proxmox-nodes en hoeveel VM's/containers er draaien.</summary>
public sealed class ProxmoxProvider : DataProviderBase
{
    private readonly ProxmoxClient? _client;

    public ProxmoxProvider(ProxmoxOptions options) : base(SourceIds.Proxmox, TimeSpan.FromSeconds(30))
    {
        var secret = SecretProtector.Unprotect(options.ProtectedSecret);
        if (!string.IsNullOrWhiteSpace(options.BaseUrl) && !string.IsNullOrWhiteSpace(options.TokenId) && secret.Length > 0)
            _client = new ProxmoxClient(options.BaseUrl, options.TokenId, secret, options.IgnoreCertificateErrors);
    }

    public override async Task<object?> FetchAsync(CancellationToken ct)
    {
        if (_client is null) return null;

        var nodes = await _client.GetDataAsync("nodes", ct);
        var guests = await _client.GetDataAsync("cluster/resources?type=vm", ct);
        return ProxmoxSnapshot.From(nodes, guests);
    }

    protected override void DisposeCore() => _client?.Dispose();
}
