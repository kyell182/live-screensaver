namespace LiveSaver.Providers.Audio;

/// <summary>
/// Houdt de laatste geluidsfragmenten bij en rekent ze om naar een spectrum: <see cref="BandCount"/> banden
/// van 40 Hz tot 16 kHz, logaritmisch verdeeld zoals je oor hoort (bas links, hoog rechts), elk 0..1.
/// </summary>
public sealed class SpectrumAnalyzer
{
    public const int BandCount = 16;
    private const int Size = 2048;
    private const double MinHz = 40, MaxHz = 16000, FloorDb = -70, CeilingDb = -10;

    private readonly double[] _ring = new double[Size];
    private readonly double[] _window = new double[Size];
    private readonly int _sampleRate;
    private int _write;

    public SpectrumAnalyzer(int sampleRate)
    {
        _sampleRate = sampleRate;
        for (var i = 0; i < Size; i++) _window[i] = 0.5 * (1 - Math.Cos(2 * Math.PI * i / (Size - 1))); // Hann
    }

    public void Add(double sample)
    {
        _ring[_write] = sample;
        _write = (_write + 1) % Size;
    }

    public double[] Bands()
    {
        var re = new double[Size];
        var im = new double[Size];
        for (var i = 0; i < Size; i++) re[i] = _ring[(_write + i) % Size] * _window[i];
        Fft.Transform(re, im);

        var bands = new double[BandCount];
        var binHz = (double)_sampleRate / Size;
        for (var b = 0; b < BandCount; b++)
        {
            var from = MinHz * Math.Pow(MaxHz / MinHz, (double)b / BandCount);
            var to = MinHz * Math.Pow(MaxHz / MinHz, (double)(b + 1) / BandCount);
            int first = Math.Max(1, (int)(from / binHz)), last = Math.Min(Size / 2 - 1, Math.Max(first, (int)(to / binHz)));

            var power = 0.0;
            for (var k = first; k <= last; k++) power = Math.Max(power, re[k] * re[k] + im[k] * im[k]);
            var magnitude = Math.Sqrt(power) / (Size / 4.0);
            var db = magnitude > 0 ? 20 * Math.Log10(magnitude) : FloorDb;
            bands[b] = Math.Clamp((db - FloorDb) / (CeilingDb - FloorDb), 0, 1);
        }
        return bands;
    }
}
