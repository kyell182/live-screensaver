namespace LiveSaver.Screens.Care;

/// <summary>Soort scherm. Elk soort heeft andere zwakke punten, zie <see cref="PanelCare"/>.</summary>
public enum DisplayPanel
{
    Lcd,        // IPS, VA, TN: brandt niet in, hooguit tijdelijk nabeeld
    Oled,       // OLED, QD-OLED, WOLED: stilstaande heldere delen kunnen inbranden
    MiniLed,    // LCD met lokale dimming: halo's rond felle dingen op zwart
    PlasmaCrt   // oude plasma- en beeldbuisschermen: branden in zoals OLED
}
