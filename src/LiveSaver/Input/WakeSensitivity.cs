namespace LiveSaver.Input;

/// <summary>Hoe snel de schermbeveiliging stopt als je de muis beweegt. Een toets of klik stopt altijd.</summary>
public enum WakeSensitivity
{
    Sensitive,  // elke kleine beweging
    Normal,     // een duidelijke beweging; een tik tegen muis of bureau niet
    Relaxed,    // de muis echt een stuk verschuiven
    KeysOnly    // muisbewegingen tellen niet, enkel toets of klik
}

public static class WakeSensitivityExtensions
{
    /// <summary>Hoeveel (geschaalde) pixels één aaneengesloten beweging moet afleggen; null = nooit.</summary>
    public static double? Distance(this WakeSensitivity sensitivity) => sensitivity switch
    {
        WakeSensitivity.Sensitive => 10,
        WakeSensitivity.Normal => 60,
        WakeSensitivity.Relaxed => 160,
        _ => null
    };
}
