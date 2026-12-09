using System.Runtime.InteropServices;

namespace LiveSaver.Input;

/// <summary>
/// Meldt wanneer de gebruiker terug is: een toets, een muisklik of scrol, of een duidelijke muisbeweging
/// (zie <see cref="MovementBurst"/>; een tik tegen de muis telt niet). Werkt globaal, dus ook als de webpagina de focus heeft.
/// </summary>
public sealed class InputWatcher : IDisposable
{
    private static readonly TimeSpan GracePeriod = TimeSpan.FromSeconds(1.5);

    private readonly MovementBurst? _movement;
    private readonly DateTime _startedAt = DateTime.UtcNow;
    private readonly NativeHooks.HookProc _keyboardProc; // velden houden de delegates in leven
    private readonly NativeHooks.HookProc _mouseProc;
    private IntPtr _keyboardHook;
    private IntPtr _mouseHook;
    private bool _fired;

    public InputWatcher(WakeSensitivity sensitivity)
    {
        // Afstand meegeschaald met de Windows-schaling: op een 4K-scherm op 200% is 60 px maar een klein schokje.
        if (sensitivity.Distance() is { } distance) _movement = new MovementBurst(distance * NativeHooks.SystemScale());
        _keyboardProc = OnKeyboard;
        _mouseProc = OnMouse;
    }

    public event Action? UserReturned;

    public void Start()
    {
        var module = NativeHooks.GetModuleHandle(null);
        _keyboardHook = NativeHooks.SetWindowsHookEx(NativeHooks.KeyboardLowLevel, _keyboardProc, module, 0);
        _mouseHook = NativeHooks.SetWindowsHookEx(NativeHooks.MouseLowLevel, _mouseProc, module, 0);
    }

    public void Dispose()
    {
        if (_keyboardHook != IntPtr.Zero) NativeHooks.UnhookWindowsHookEx(_keyboardHook);
        if (_mouseHook != IntPtr.Zero) NativeHooks.UnhookWindowsHookEx(_mouseHook);
        _keyboardHook = _mouseHook = IntPtr.Zero;
    }

    private IntPtr OnKeyboard(int code, IntPtr wParam, IntPtr lParam)
    {
        // Alleen indrukken telt: het loslaten van de sneltoets (bv. Ctrl+Alt+L) mag niet stoppen.
        var message = wParam.ToInt32();
        if (code >= 0 && message is NativeHooks.WmKeyDown or NativeHooks.WmSysKeyDown) Fire();
        return NativeHooks.CallNextHookEx(_keyboardHook, code, wParam, lParam);
    }

    private IntPtr OnMouse(int code, IntPtr wParam, IntPtr lParam)
    {
        if (code >= 0)
        {
            var message = wParam.ToInt32();
            if (message == NativeHooks.WmMouseMove)
            {
                var data = Marshal.PtrToStructure<NativeHooks.MouseHookData>(lParam);
                if (_movement?.Add(data.Position.X, data.Position.Y, data.Time) == true) Fire();
            }
            else
                Fire(); // klik of scrol
        }
        return NativeHooks.CallNextHookEx(_mouseHook, code, wParam, lParam);
    }

    private void Fire()
    {
        if (_fired || DateTime.UtcNow - _startedAt < GracePeriod) return;
        _fired = true;
        UserReturned?.Invoke();
    }
}
