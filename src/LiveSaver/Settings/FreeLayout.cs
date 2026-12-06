namespace LiveSaver.Settings;

/// <summary>Soorten schermen die elk een eigen gesleepte indeling kunnen krijgen.</summary>
public static class LayoutProfiles
{
    public const string Primary = "primary";
    public const string Secondary = "secondary";

    public static IReadOnlyList<string> All { get; } = [Primary, Secondary];

    public static string DisplayName(string profile) => profile == Primary ? "Hoofdscherm" : "Andere schermen";
}

/// <summary>Een zelf gesleepte indeling: welke widgets waar staan, in procenten van het scherm.</summary>
public sealed class FreeLayout
{
    public List<FreeLayoutItem> Items { get; set; } = [];
}

/// <summary>Plaats en grootte van één widget, in procent (0–100) van schermbreedte en -hoogte.</summary>
public sealed class FreeLayoutItem
{
    public string Id { get; set; } = "";
    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
}
