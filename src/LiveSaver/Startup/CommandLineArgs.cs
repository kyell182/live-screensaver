namespace LiveSaver.Startup;

public enum LaunchMode
{
    Settings,
    Saver,
    Preview,
    SelfTest,
    Register,
    Unregister,
    Agent
}

/// <summary>
/// Leest de standaard schermbeveiliging-argumenten van Windows:
/// /s (tonen), /p &lt;hwnd&gt; (miniatuurvoorbeeld), /c[:hwnd] (instellingen).
/// Extra: /lock toont de schermbeveiliging en vergrendelt Windows bij afsluiten;
/// /selftest opent alle vensters kort en sluit af met code 0 (gebruikt door de build);
/// /register en /unregister stellen de schermbeveiliging in of uit zonder venster (gebruikt door de installer);
/// /agent = achtergrondproces voor snel vergrendelen (Ctrl+Alt+L zonder opstarttijd).
/// </summary>
public sealed record CommandLineArgs(LaunchMode Mode, IntPtr ParentWindow, bool LockOnExit)
{
    public static CommandLineArgs Parse(IReadOnlyList<string> args)
    {
        if (args.Count == 0)
            return new CommandLineArgs(LaunchMode.Settings, IntPtr.Zero, false);

        var (flag, inlineValue) = SplitFlag(args[0]);
        var nextValue = args.Count > 1 ? args[1] : null;

        return flag switch
        {
            "s" => new CommandLineArgs(LaunchMode.Saver, IntPtr.Zero, false),
            "lock" => new CommandLineArgs(LaunchMode.Saver, IntPtr.Zero, true),
            "selftest" => new CommandLineArgs(LaunchMode.SelfTest, IntPtr.Zero, false),
            "register" => new CommandLineArgs(LaunchMode.Register, IntPtr.Zero, false),
            "unregister" => new CommandLineArgs(LaunchMode.Unregister, IntPtr.Zero, false),
            "agent" => new CommandLineArgs(LaunchMode.Agent, IntPtr.Zero, false),
            "p" => new CommandLineArgs(LaunchMode.Preview, ParseHandle(inlineValue ?? nextValue), false),
            _ => new CommandLineArgs(LaunchMode.Settings, IntPtr.Zero, false)
        };
    }

    private static (string Flag, string? Value) SplitFlag(string raw)
    {
        var trimmed = raw.Trim().TrimStart('/', '-').ToLowerInvariant();
        var colon = trimmed.IndexOf(':');
        return colon < 0
            ? (trimmed, null)
            : (trimmed[..colon], trimmed[(colon + 1)..]);
    }

    private static IntPtr ParseHandle(string? value) =>
        long.TryParse(value, out var handle) ? new IntPtr(handle) : IntPtr.Zero;
}
