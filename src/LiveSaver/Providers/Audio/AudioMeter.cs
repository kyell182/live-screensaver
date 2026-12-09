using LiveSaver.Infrastructure;
using NAudio.CoreAudioApi;

namespace LiveSaver.Providers.Audio;

/// <summary>
/// Luistert naar álle actieve afspeelapparaten tegelijk (speakers, koptelefoon, Bluetooth, HDMI, ...) en geeft
/// telkens het luidste door. Zo werkt het ook als een programma naar een ander apparaat speelt dan het standaardapparaat,
/// of als je wisselt van apparaat. <see cref="Refresh"/> neemt nieuwe en verdwenen apparaten mee.
/// </summary>
public sealed class AudioMeter : IDisposable
{
    private readonly Dictionary<string, DeviceMeter> _devices = new();

    public bool IsRunning => _devices.Values.Any(d => d.IsRunning);

    /// <summary>Apparatenlijst bijwerken: nieuwe beginnen te meten, verdwenen of gestopte opruimen.</summary>
    public void Refresh()
    {
        using var enumerator = new MMDeviceEnumerator();
        var active = enumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.Active).ToList();
        var activeIds = active.Select(d => d.ID).ToHashSet();

        foreach (var gone in _devices.Values.Where(d => !activeIds.Contains(d.Id) || !d.IsRunning).ToList())
        {
            gone.Dispose();
            _devices.Remove(gone.Id);
        }

        foreach (var device in active)
        {
            if (_devices.ContainsKey(device.ID)) { device.Dispose(); continue; }
            var meter = new DeviceMeter(device);
            try
            {
                meter.Start();
                _devices[meter.Id] = meter;
                AppLog.Info($"Geluid meten op '{meter.Name}'");
            }
            catch (Exception ex)
            {
                AppLog.Error($"Geluid meten op '{meter.Name}' lukt niet", ex);
                meter.Dispose();
            }
        }
    }

    /// <summary>Niveaus van het luidste apparaat sinds de vorige uitlezing.</summary>
    public AudioLevels Read() =>
        _devices.Values
            .Select(d => d.Read())
            .OrderByDescending(l => l.Left + l.Right)
            .FirstOrDefault() ?? AudioLevels.Silence;

    public void Dispose()
    {
        foreach (var device in _devices.Values) device.Dispose();
        _devices.Clear();
    }
}
