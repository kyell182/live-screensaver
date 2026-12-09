namespace LiveSaver.Providers.Audio;

/// <summary>
/// Geluidsniveau van de pc, elk 0..1: piek links/rechts (−54 dB .. 0 dB), drie banden laag/midden/hoog
/// en een spectrum van 16 banden (bas links, hoog rechts) voor spectrum-VU-meters.
/// </summary>
public sealed record AudioLevels(double Left, double Right, double Low, double Mid, double High, IReadOnlyList<double> Bands)
{
    public static readonly AudioLevels Silence = new(0, 0, 0, 0, 0, new double[SpectrumAnalyzer.BandCount]);
    public bool IsSilent => Left + Right + Low + Mid + High < 0.01;
}
