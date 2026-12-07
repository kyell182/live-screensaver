using LiveSaver.Settings;
using LiveSaver.Updates;

namespace LiveSaver.Agent;

/// <summary>
/// Het achtergrondproces draait altijd, dus het kijkt zelf om de paar uur of er een update is
/// (hooguit één installatie per dag, zie <see cref="UpdateService"/>). Na een update herstart het zichzelf.
/// </summary>
public sealed class AgentUpdates : IDisposable
{
    private static readonly TimeSpan Interval = TimeSpan.FromHours(4);
    private readonly CancellationTokenSource _cts = new();

    public void Start() => _ = Task.Run(() => LoopAsync(_cts.Token));

    public void Dispose() => _cts.Cancel();

    private static async Task LoopAsync(CancellationToken ct)
    {
        try
        {
            await Task.Delay(TimeSpan.FromMinutes(2), ct); // niet meteen bij het aanmelden
            while (!ct.IsCancellationRequested)
            {
                if (new SettingsStore().LoadRaw().Behaviour.AutoUpdate)
                    await new UpdateService().RunDailyAsync(ct);
                await Task.Delay(Interval, ct);
            }
        }
        catch (OperationCanceledException) { }
    }
}
