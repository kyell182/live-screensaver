using System.Security.Cryptography;
using System.Text;
using LiveSaver.Infrastructure;

namespace LiveSaver.Settings;

/// <summary>Versleutelt geheimen (zoals de Proxmox-token) met Windows DPAPI voor de huidige gebruiker.</summary>
public static class SecretProtector
{
    private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("LiveSaver.v1");

    public static string Protect(string plain)
    {
        if (string.IsNullOrEmpty(plain)) return "";
        var data = ProtectedData.Protect(Encoding.UTF8.GetBytes(plain), Entropy, DataProtectionScope.CurrentUser);
        return Convert.ToBase64String(data);
    }

    public static string Unprotect(string protectedValue)
    {
        if (string.IsNullOrEmpty(protectedValue)) return "";
        try
        {
            var data = ProtectedData.Unprotect(Convert.FromBase64String(protectedValue), Entropy, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(data);
        }
        catch (Exception ex)
        {
            AppLog.Error("Geheim kon niet ontsleuteld worden (andere gebruiker of pc?)", ex);
            return "";
        }
    }
}
