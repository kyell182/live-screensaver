using Microsoft.Win32;

namespace LiveSaver.Screens.Care;

/// <summary>Leest de EDID van een scherm uit het register (waar Windows hem bewaart bij het aansluiten).</summary>
public static class EdidRegistry
{
    /// <param name="devicePath">Bv. \\?\DISPLAY#AUS27AF#5&amp;2b0f4f1f&amp;0&amp;UID4353#{e6f07b5f-...}</param>
    public static byte[]? Read(string? devicePath)
    {
        var parts = devicePath?.Replace(@"\\?\", "").Split('#');
        if (parts is not { Length: >= 3 } || !parts[0].Equals("DISPLAY", StringComparison.OrdinalIgnoreCase)) return null;

        try
        {
            using var key = Registry.LocalMachine.OpenSubKey(
                $@"SYSTEM\CurrentControlSet\Enum\DISPLAY\{parts[1]}\{parts[2]}\Device Parameters");
            return key?.GetValue("EDID") as byte[];
        }
        catch (Exception ex) when (ex is System.Security.SecurityException or UnauthorizedAccessException or System.IO.IOException)
        {
            return null;
        }
    }
}
