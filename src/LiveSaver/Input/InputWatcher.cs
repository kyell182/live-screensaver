using System.Runtime.InteropServices;

namespace LiveSaver.Input;

/// <summary>
/// Meldt wanneer de gebruiker terug is: een toets, een muisklik of scrol, of een muisbeweging
/// groter dan de drempel. Werkt globaal, dus ook als de webpagina de focus heeft.
/// </summary>
public sealed class InputWatcher : IDisposable
{
    private static readonly TimeSpan GracePeriod = TimeSpan.FromSeconds(1.5);

    private readonly int _threshold;
    private readonly DateTime _startedAt = DateTime.UtcNow;
    private readonly NativeHooks.HookProc _keyboardProc; // velden houden de delegates in leven
    private readonly NativeHooks.HookProc _mouseProc;
    private IntPtr _keyboardHook;
    private IntPtr _mouseHook;
    private NativeHooks.Point? _origin;
    private bool _fired;

    public InputWatcher(int mouseThresholdPixels)
    {
        _threshold = Math.Max(2, mouseThresholdPixels);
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
                CheckMovement(Marshal.PtrToStructure<NativeHooks.MouseHookData>(lParam).Position);
            else
                Fire(); // klik of scrol
        }
        return NativeHooks.CallNextHookEx(_mouseHook, code, wParam, lParam);
    }

    private void CheckMovement(NativeHooks.Point position)
    {
        if (_origin is not { } origin)
        {
            _origin = position;
            return;
        }

        var dx = position.X - origin.X;
        var dy = position.Y - origin.Y;
        if (dx * dx + dy * dy > _threshold * _threshold) Fire();
    }

    private void Fire()
    {
        if (_fired || DateTime.UtcNow - _startedAt < GracePeriod) return;
        _fired = true;
        UserReturned?.Invoke();
    }
}
