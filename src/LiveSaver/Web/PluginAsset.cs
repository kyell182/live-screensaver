using System.Text.Json;

namespace LiveSaver.Web;

/// <summary>Wat de pagina moet laden voor één plugin-widget.</summary>
/// <param name="Settings">Ingevulde instellingen die de widget mag lezen (velden met "page": true), als this.settings.</param>
public sealed record PluginAsset(string Id, string TypeId, string Name, IReadOnlyList<string> ScriptUrls, string? StyleUrl, string? Source,
    JsonElement? Options, IReadOnlyDictionary<string, string>? Settings = null);
