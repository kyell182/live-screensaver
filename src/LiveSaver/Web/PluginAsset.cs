using System.Text.Json;

namespace LiveSaver.Web;

/// <summary>Wat de pagina moet laden voor één plugin-widget.</summary>
public sealed record PluginAsset(string Id, IReadOnlyList<string> ScriptUrls, string? StyleUrl, string? Source, JsonElement? Options);
