using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace LiveSaver.Providers.Audio;

/// <summary>
/// Luistert mee met wat één afspeelapparaat (speakers, koptelefoon, ...) afspeelt via WASAPI-loopback, en houdt
/// sinds de vorige uitlezing de piek per kanaal, de energie per band en het spectrum bij. Er wordt niets opgenomen of bewaard.
/// </summary>
public sealed class DeviceMeter : IDisposable
{
    private readonly MMDevice _device;

    private const double FloorDb = -54;
    private readonly object _gate = new();
    private WasapiLoopbackCapture? _capture;
    private BandSplitter? _bands;
    private SpectrumAnalyzer? _spectrum;
    private double _peakLeft, _peakRight, _sumLow, _sumMid, _sumHigh;
    private int _count;

    public DeviceMeter(MMDevice device)
    {
        _device = device;
        Id = device.ID;
        Name = device.FriendlyName;
    }

    public string Id { get; }
    public string Name { get; }
    public bool IsRunning { get; private set; }

    public void Start()
    {
        Stop();
        _capture = new WasapiLoopbackCapture(_device);
        _bands = new BandSplitter(_capture.WaveFormat.SampleRate);
        _spectrum = new SpectrumAnalyzer(_capture.WaveFormat.SampleRate);
        _capture.DataAvailable += OnData;
        _capture.RecordingStopped += (_, _) => IsRunning = false;
        _capture.StartRecording();
        IsRunning = true;
    }

    /// <summary>Niveaus sinds de vorige keer, en daarna opnieuw beginnen tellen.</summary>
    public AudioLevels Read()
    {
        lock (_gate)
        {
            if (_count == 0 || _spectrum is null) return AudioLevels.Silence;
            var levels = new AudioLevels(
                Scale(_peakLeft), Scale(_peakRight),
                Scale(Math.Sqrt(_sumLow / _count) * 2), Scale(Math.Sqrt(_sumMid / _count) * 2), Scale(Math.Sqrt(_sumHigh / _count) * 4),
                _spectrum.Bands());
            _peakLeft = _peakRight = _sumLow = _sumMid = _sumHigh = 0;
            _count = 0;
            return levels;
        }
    }

    public void Dispose()
    {
        Stop();
        _device.Dispose();
    }

    private void Stop()
    {
        if (_capture is null) return;
        _capture.DataAvailable -= OnData;
        try { _capture.StopRecording(); } catch { /* apparaat al weg */ }
        _capture.Dispose();
        _capture = null;
        IsRunning = false;
    }

    private void OnData(object? sender, WaveInEventArgs e)
    {
        var format = _capture?.WaveFormat;
        if (format is null || _bands is null || e.BytesRecorded == 0) return;

        var channels = Math.Max(1, format.Channels);
        var bytesPerSample = format.BitsPerSample / 8;
        var frames = e.BytesRecorded / (bytesPerSample * channels);

        lock (_gate)
        {
            for (var f = 0; f < frames; f++)
            {
                var offset = f * channels * bytesPerSample;
                var left = Sample(e.Buffer, offset, bytesPerSample);
                var right = channels > 1 ? Sample(e.Buffer, offset + bytesPerSample, bytesPerSample) : left;

                _peakLeft = Math.Max(_peakLeft, Math.Abs(left));
                _peakRight = Math.Max(_peakRight, Math.Abs(right));
                var mono = (left + right) / 2;
                _spectrum?.Add(mono);
                var (low, mid, high) = _bands.Split(mono);
                _sumLow += low * low;
                _sumMid += mid * mid;
                _sumHigh += high * high;
                _count++;
            }
        }
    }

    /// <summary>Loopback levert meestal 32-bit float; 16-bit wordt ook aanvaard.</summary>
    private static double Sample(byte[] buffer, int offset, int bytesPerSample) => bytesPerSample switch
    {
        4 => BitConverter.ToSingle(buffer, offset),
        2 => BitConverter.ToInt16(buffer, offset) / 32768.0,
        _ => 0
    };

    private static double Scale(double amplitude)
    {
        if (amplitude <= 0) return 0;
        var db = 20 * Math.Log10(amplitude);
        return Math.Clamp((db - FloorDb) / -FloorDb, 0, 1);
    }
}
