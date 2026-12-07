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
    private readonly uint _key;

    /// <param name="key">Letter van de toets, bv. 'L'. Aanmelden gebeurt met <see cref="TryRegister"/>.</param>
    public GlobalHotkey(char key)
    {
        _key = char.ToUpperInvariant(key);
        _window = new HwndSource(new HwndSourceParameters("LiveSaverHotkey") { ParentWindow = MessageOnlyParent });
        _window.AddHook(Hook);
    }

    public event Action? Pressed;

    public bool IsRegistered { get; private set; }

    /// <summary>Probeert de sneltoets aan te melden; false zolang een ander programma (bv. Verkenner) hem nog vasthoudt.</summary>
    public bool TryRegister()
    {
        if (!IsRegistered) IsRegistered = RegisterHotKey(_window.Handle, HotkeyId, ModControl | ModAlt | ModNoRepeat, _key);
        return IsRegistered;
    }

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
