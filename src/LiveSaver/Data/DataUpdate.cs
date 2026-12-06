namespace LiveSaver.Data;

/// <summary>Nieuwe gegevens van één bron, klaar om naar de webpagina('s) te sturen.</summary>
public sealed record DataUpdate(string Source, object Payload);
