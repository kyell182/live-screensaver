namespace LiveSaver.Screens.Care;

/// <summary>
/// Bekende schermen op naam (zoals in de EDID, spaties en streepjes genegeerd). Zo herken je ook OLED-schermen
/// die "OLED" niet in hun naam hebben. Vul gerust aan.
/// </summary>
public static class KnownPanels
{
    private static readonly string[] Oled =
    [
        "OLED",
        "ATNA",                                                         // Samsung OLED-panelen in laptops
        "AW3423DW", "AW2725DF", "AW3225QF", "AW2725Q", "AW3425DW",     // Alienware
        "PG27AQDM", "PG27AQDP", "PG27UCDM", "PG32UCDM", "PG32UCDP", "PG34WCDM", "PG39WCDM",
        "PG42UQ", "PG48UQ", "PG49WCD", "XG27AQDMG", "XG27UCDMG", "PA32DC",  // ASUS
        "27GR95QE", "27GS95QE", "32GS95UE", "45GR95QE", "45GS95QE", "39GS95QE", "27GX790A", // LG
        "G95SC", "G93SC", "G85SD", "G80SD", "G60SD",                   // Samsung Odyssey OLED
        "271QPX", "321UPX", "271QRX", "321URX", "341CQP", "491CQP",    // MSI
        "FO27Q", "FO32U", "FO48U",                                     // Gigabyte AORUS
        "XENEON27QHD240", "XENEONFLEX",                                   // Corsair
        "34M2C8600", "27M2C5500", "42M2N8900",                         // Philips Evnia
    ];

    private static readonly string[] MiniLed =
    [
        "PG32UQX", "PG27UQX", "PA32UCX", "PA27UCX", "PA32UCG",         // ASUS
        "MINILED",
    ];

    /// <summary>Het bekende soort voor een van deze namen/teksten, en de naam die het verraadde.</summary>
    public static (DisplayPanel Panel, string Match)? Find(IEnumerable<string?> names)
    {
        foreach (var name in names.OfType<string>())
        {
            var key = Normalize(name);
            if (Oled.FirstOrDefault(m => key.Contains(m)) is not null) return (DisplayPanel.Oled, name);
            if (MiniLed.FirstOrDefault(m => key.Contains(m)) is not null) return (DisplayPanel.MiniLed, name);
        }
        return null;
    }

    private static string Normalize(string name) =>
        new(name.ToUpperInvariant().Where(char.IsLetterOrDigit).ToArray());
}
