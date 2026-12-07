using Windows.Networking.Connectivity;
using LiveSaver.Infrastructure;

namespace LiveSaver.Providers.Network;

/// <summary>Naam (SSID) en signaalsterkte (0–5 streepjes) van wifi-verbindingen, per adapter-id. Kort bewaard.</summary>
public sealed class WifiDetails
{
    private static readonly TimeSpan CacheTime = TimeSpan.FromSeconds(15);
    private Dictionary<Guid, (string Ssid, int? Bars)> _cache = new();
    private DateTime _readAt = DateTime.MinValue;

    public (string Ssid, int? Bars)? For(string adapterId)
    {
        if (DateTime.UtcNow - _readAt > CacheTime) Refresh();
        return Guid.TryParse(adapterId, out var id) && _cache.TryGetValue(id, out var info) ? info : null;
    }

    private void Refresh()
    {
        _readAt = DateTime.UtcNow;
        try
        {
            _cache = NetworkInformation.GetConnectionProfiles()
                .Where(p => p.IsWlanConnectionProfile && p.NetworkAdapter is not null)
                .GroupBy(p => p.NetworkAdapter.NetworkAdapterId)
                .ToDictionary(g => g.Key, g => (g.First().WlanConnectionProfileDetails.GetConnectedSsid(), (int?)g.First().GetSignalBars()));
        }
        catch (Exception ex)
        {
            AppLog.Error("Wifi-gegevens lezen mislukt", ex);
            _cache = new();
        }
    }
}
