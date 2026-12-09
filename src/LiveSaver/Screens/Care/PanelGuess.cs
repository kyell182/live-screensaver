namespace LiveSaver.Screens.Care;

/// <summary>Automatisch herkend soort scherm, met de reden (getoond in Schermen en in het logbestand).</summary>
public sealed record PanelGuess(DisplayPanel Panel, string Reason);
