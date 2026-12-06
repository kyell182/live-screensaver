using System.Text.Json;
using System.Text.Json.Serialization;

namespace LiveSaver.Infrastructure;

public static class JsonDefaults
{
    /// <summary>Voor berichten naar de webpagina (camelCase, compact).</summary>
    public static JsonSerializerOptions Web { get; } = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    /// <summary>Voor het instellingenbestand (leesbaar).</summary>
    public static JsonSerializerOptions File { get; } = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Converters = { new JsonStringEnumConverter() }
    };
}
