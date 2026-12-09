namespace LiveSaver.Providers.Audio;

/// <summary>
/// Splitst geluid in drie banden met eenvoudige laagdoorlaatfilters (geen FFT nodig):
/// laag &lt; 200 Hz (bas), midden 200 Hz–3 kHz, hoog &gt; 3 kHz.
/// </summary>
public sealed class BandSplitter
{
    private readonly double _lowAlpha;
    private readonly double _midAlpha;
    private double _low;
    private double _belowHigh;

    public BandSplitter(int sampleRate)
    {
        _lowAlpha = Alpha(200, sampleRate);
        _midAlpha = Alpha(3000, sampleRate);
    }

    public (double Low, double Mid, double High) Split(double sample)
    {
        _low += _lowAlpha * (sample - _low);
        _belowHigh += _midAlpha * (sample - _belowHigh);
        return (_low, _belowHigh - _low, sample - _belowHigh);
    }

    private static double Alpha(double cutoff, int sampleRate) => 1 - Math.Exp(-2 * Math.PI * cutoff / sampleRate);
}
