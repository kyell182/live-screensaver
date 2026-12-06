namespace LiveSaver.Widgets;

/// <param name="Id">Zelfde id als het JavaScript-widget in themes/_shared/widgets.</param>
/// <param name="Source">Data-provider die de widget nodig heeft, of null als de pagina het zelf berekent.</param>
/// <param name="NeedsSetup">True als de widget pas werkt na invullen van een bron (URL, token...).</param>
public sealed record WidgetDefinition(
    string Id,
    string Label,
    string Category,
    string? Source,
    WidgetZone DefaultZone,
    bool EnabledByDefault,
    bool NeedsSetup = false,
    string? DefaultGroup = null);
