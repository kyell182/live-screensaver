using System.Text;

namespace LiveSaver.Screens.Care;

/// <summary>
/// Wat we uit de EDID van een scherm halen: fabrikant, modelnaam, vrije teksten (bij laptops vaak de paneelcode)
/// en de HDR-helderheden. <see cref="Parse"/> geeft null bij een ongeldige EDID.
/// </summary>
public sealed record Edid(string Manufacturer, ushort ProductCode, string? Name, IReadOnlyList<string> Texts, HdrLuminance? Hdr)
{
    private const int BlockSize = 128;
    private static readonly byte[] Header = [0x00, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0x00];

    public static Edid? Parse(byte[]? data)
    {
        if (data is null || data.Length < BlockSize || !data.AsSpan(0, Header.Length).SequenceEqual(Header)) return null;

        string? name = null;
        var texts = new List<string>();
        for (var offset = 54; offset <= 108; offset += 18) ReadDescriptor(data, offset, ref name, texts);

        HdrLuminance? hdr = null;
        var extensions = Math.Min(data[126], data.Length / BlockSize - 1);
        for (var i = 1; i <= extensions && hdr is null; i++)
        {
            var block = data.AsSpan(i * BlockSize, BlockSize);
            if (block[0] == 0x02) hdr = ReadCtaHdr(block);
        }

        return new Edid(ManufacturerId(data[8], data[9]), (ushort)(data[10] | data[11] << 8), name, texts, hdr);
    }

    /// <summary>Drie letters, elk 5 bits (bv. "AUS", "SDC", "DEL").</summary>
    private static string ManufacturerId(byte high, byte low)
    {
        var value = high << 8 | low;
        return new string([(char)('A' - 1 + (value >> 10 & 0x1F)), (char)('A' - 1 + (value >> 5 & 0x1F)), (char)('A' - 1 + (value & 0x1F))]);
    }

    /// <summary>Beschrijvingen van 18 bytes: 0xFC = modelnaam, 0xFE = vrije tekst.</summary>
    private static void ReadDescriptor(byte[] data, int offset, ref string? name, List<string> texts)
    {
        if (data[offset] != 0 || data[offset + 1] != 0) return; // timing, geen tekst
        var tag = data[offset + 3];
        if (tag is not (0xFC or 0xFE)) return;

        var text = Encoding.ASCII.GetString(data, offset + 5, 13).Split('\n')[0].Trim();
        if (text.Length == 0) return;
        if (tag == 0xFC) name = text;
        else texts.Add(text);
    }

    /// <summary>CTA-861-uitbreiding: zoekt het blok "HDR static metadata" (uitgebreide tag 6).</summary>
    private static HdrLuminance? ReadCtaHdr(ReadOnlySpan<byte> block)
    {
        var end = Math.Min((int)block[2], block.Length);
        for (var pos = 4; pos < end;)
        {
            var tag = block[pos] >> 5;
            var length = block[pos] & 0x1F;
            if (pos + length >= end) break;
            if (tag == 7 && length >= 1 && block[pos + 1] == 0x06) return HdrFrom(block.Slice(pos + 1, length));
            pos += length + 1;
        }
        return null;
    }

    /// <summary>payload: [6, EOTF, metadata, max, max gemiddeld, min]; de laatste drie zijn optioneel.</summary>
    private static HdrLuminance? HdrFrom(ReadOnlySpan<byte> payload)
    {
        if (payload.Length < 4) return null;
        double? max = payload[3] > 0 ? 50 * Math.Pow(2, payload[3] / 32.0) : null;
        double? average = payload.Length >= 5 && payload[4] > 0 ? 50 * Math.Pow(2, payload[4] / 32.0) : null;
        double? min = payload.Length >= 6 && max is { } m ? m * Math.Pow(payload[5] / 255.0, 2) / 100 : null;
        return new HdrLuminance(max, average, min);
    }
}
