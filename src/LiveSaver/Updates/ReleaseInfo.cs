namespace LiveSaver.Updates;

/// <param name="Sha256">Controlegetal van GitHub (indien beschikbaar), om een beschadigde download te weigeren.</param>
public sealed record ReleaseInfo(
    Version Version,
    string Tag,
    string AssetName,
    string DownloadUrl,
    string? Sha256,
    string PageUrl);
