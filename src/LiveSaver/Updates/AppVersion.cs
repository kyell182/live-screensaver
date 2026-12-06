namespace LiveSaver.Updates;

/// <summary>De versie van dit programma (komt uit de git-tag via build.ps1 -Version).</summary>
public static class AppVersion
{
    public static Version Current { get; } = Normalize(typeof(AppVersion).Assembly.GetName().Version);

    public static string Display => $"{Current.Major}.{Current.Minor}.{Current.Build}";

    /// <summary>"v1.2.3" of "1.2.3-beta" → 1.2.3, anders null.</summary>
    public static Version? Parse(string tag)
    {
        var core = tag.Trim().TrimStart('v', 'V').Split('-', '+')[0];
        return Version.TryParse(core, out var version) ? Normalize(version) : null;
    }

    /// <summary>Altijd drie delen, zodat 1.0.1 en 1.0.1.0 gelijk zijn.</summary>
    private static Version Normalize(Version? v) =>
        v is null ? new Version(0, 0, 0) : new Version(v.Major, Math.Max(v.Minor, 0), Math.Max(v.Build, 0));
}
