using System.Windows.Threading;

namespace LiveSaver.Agent;

/// <summary>Luistert naar één benoemd seintje (zie <see cref="AgentSignals"/>) en voert de actie uit op de UI-thread.</summary>
public sealed class SignalListener : IDisposable
{
    private readonly EventWaitHandle _handle;
    private readonly RegisteredWaitHandle _registration;

    public SignalListener(string signal, Dispatcher dispatcher, Action action)
    {
        _handle = new EventWaitHandle(false, EventResetMode.AutoReset, AgentSignals.LocalName(signal));
        _registration = ThreadPool.RegisterWaitForSingleObject(
            _handle, (_, _) => dispatcher.InvokeAsync(action), null, Timeout.Infinite, executeOnlyOnce: false);
    }

    public void Dispose()
    {
        _registration.Unregister(null);
        _handle.Dispose();
    }
}
