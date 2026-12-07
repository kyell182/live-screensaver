using System.Text.Json.Nodes;

namespace LiveSaver.Providers.Mqtt;

/// <summary>
/// Voegt deelberichten samen tot één volledige toestand: objecten worden veld per veld
/// bijgewerkt, andere waarden (getallen, tekst, lijsten) vervangen.
/// Bambu-printers sturen zo telkens alleen wat veranderd is.
/// </summary>
public static class JsonMerger
{
    public static JsonNode? Merge(JsonNode? state, JsonNode? update)
    {
        if (state is not JsonObject target || update is not JsonObject source)
            return update?.DeepClone();

        foreach (var (key, value) in source)
        {
            var existing = target[key];
            var merged = Merge(existing, value);
            if (!ReferenceEquals(merged, existing)) target[key] = merged; // bestaand object is al bijgewerkt
        }
        return target;
    }
}
