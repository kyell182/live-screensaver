namespace LiveSaver.Plugins.Pairing;

/// <summary>Hoe het koppelen afliep.</summary>
public enum PairingResult
{
    Paired,     // iemand typte de code in; het token is bewaard
    Expired,    // de code is vervallen (te lang gewacht, of de server herstartte)
    Cancelled   // zelf gestopt of het venster gesloten
}
