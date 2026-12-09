namespace LiveSaver.Screens.Care;

/// <summary>
/// HDR-helderheden die een scherm zelf opgeeft (CTA-861 "HDR static metadata" in de EDID), in nits.
/// Null = niet opgegeven.
/// </summary>
public sealed record HdrLuminance(double? MaxNits, double? MaxFrameAverageNits, double? MinNits)
{
    /// <summary>Volledig wit beeld haalt maar een deel van de piek: typisch OLED (helderheidsbegrenzing).</summary>
    public double? FullFrameRatio => MaxNits > 0 && MaxFrameAverageNits > 0 ? MaxFrameAverageNits / MaxNits : null;

    public override string ToString() =>
        $"piek {Nits(MaxNits)}, volledig beeld {Nits(MaxFrameAverageNits)}, zwart {Nits(MinNits, "0.####")}";

    private static string Nits(double? value, string format = "0") =>
        value is { } v ? v.ToString(format, System.Globalization.CultureInfo.InvariantCulture) + " nits" : "?";
}
