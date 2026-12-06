namespace LiveSaver.Providers.Abstractions;

/// <summary>Haalt periodiek één soort live gegevens op (weer, cpu, ...).</summary>
public interface IDataProvider : IDisposable
{
    /// <summary>Naam van de bron zoals de webpagina hem kent (zie <see cref="SourceIds"/>).</summary>
    string SourceId { get; }

    /// <summary>Hoe vaak <see cref="FetchAsync"/> wordt opgeroepen.</summary>
    TimeSpan Interval { get; }

    /// <summary>Geeft een JSON-serialiseerbaar object terug, of null als er niets te melden is.</summary>
    Task<object?> FetchAsync(CancellationToken cancellationToken);
}
