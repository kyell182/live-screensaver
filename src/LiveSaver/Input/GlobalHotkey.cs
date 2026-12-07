using System.Runtime.InteropServices;
using System.Windows.Interop;

namespace LiveSaver.Input;

/// <summary>
/// Een sneltoets voor heel Windows (Ctrl+Alt+toets), rechtstreeks bij Windows aangemeld.
/// Windows stuurt hem meteen naar dit proces, zonder iets op te starten.
/// </summary>
public sealed class GlobalHotkey : IDisposable
{
    private const int WmHotkey = 0x0312;
    private const uint ModAlt = 0x0001;
    private const uint ModControl = 0x0002;
    private const uint ModNoRepeat = 0x4000;
    private const int HotkeyId = 0x4C53;
    private static readonly IntPtr MessageOnlyParent = new(-3);

    private readonly HwndSource _window;

    /// <param name="key">Letter van de toets, bv. 'L'.</param>
    public GlobalHotkey(char key)
    {
        _window = new HwndSource(new HwndSourceParameters("LiveSaverHotkey") { ParentWindow = MessageOnlyParent });
        _window.AddHook(Hook);
        IsRegistered = RegisterHotKey(_window.Handle, HotkeyId, ModControl | ModAlt | ModNoRepeat, char.ToUpperInvariant(key));
    }

    public event Action? Pressed;

    /// <summary>False als een ander programma deze sneltoets al gebruikt.</summary>
    public bool IsRegistered { get; }

    public void Dispose()
    {
        if (IsRegistered) UnregisterHotKey(_window.Handle, HotkeyId);
        _window.Dispose();
    }

    private IntPtr Hook(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
    {
        if (msg == WmHotkey && wParam.ToInt32() == HotkeyId)
        {
            handled = true;
            Pressed?.Invoke();
        }
        return IntPtr.Zero;
    }

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint modifiers, uint virtualKey);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
}
