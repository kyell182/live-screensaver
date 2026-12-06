using Windows.Media.Control;

namespace LiveSaver.Providers.Media;

/// <summary>Leest de albumhoes één keer per nummer in en zet hem om naar een data-URL voor de webpagina.</summary>
public sealed class AlbumArtCache
{
    private string? _key;
    private string? _dataUrl;

    public async Task<string?> GetAsync(GlobalSystemMediaTransportControlsSessionMediaProperties props, CancellationToken ct)
    {
        var key = $"{props.Title}|{props.Artist}|{props.AlbumTitle}";
        if (key == _key) return _dataUrl;

        _key = key;
        _dataUrl = props.Thumbnail is null ? null : await ReadAsDataUrlAsync(props, ct);
        return _dataUrl;
    }

    private static async Task<string?> ReadAsDataUrlAsync(
        GlobalSystemMediaTransportControlsSessionMediaProperties props, CancellationToken ct)
    {
        try
        {
            using var winStream = await props.Thumbnail.OpenReadAsync();
            using var stream = winStream.AsStreamForRead();
            using var buffer = new MemoryStream();
            await stream.CopyToAsync(buffer, ct);

            var mime = string.IsNullOrWhiteSpace(winStream.ContentType) ? "image/png" : winStream.ContentType;
            return $"data:{mime};base64,{Convert.ToBase64String(buffer.ToArray())}";
        }
        catch
        {
            return null; // Sommige apps geven een ongeldige afbeelding; dan tonen we gewoon geen hoes.
        }
    }
}
