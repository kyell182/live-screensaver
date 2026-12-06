using System.Text.Json;
using LiveSaver.Widgets;

namespace LiveSaver.Plugins;

/// <summary>Inhoud van widget.json in een pluginmap.</summary>
public sealed class PluginManifest
{
    /// <summary>Uniek, enkel kleine letters, cijfers en '-'. Ook de mapnaam mag anders zijn.</summary>
    public string Id { get; set; } = "";
    public string Label { get; set; } = "";
    public string Category { get; set; } = "Eigen";
    public string Author { get; set; } = "";
    public WidgetZone DefaultZone { get; set; } = WidgetZone.TopRight;

    /// <summary>Optioneel: standaard in deze groep (wisselende tabs), bv. "Homelab".</summary>
    public string? DefaultGroup { get; set; }
    public string Script { get; set; } = "widget.js";
    public string? Style { get; set; }

    /// <summary>Optioneel: JSON die LiveSaver periodiek ophaalt en aan de widget geeft.</summary>
    public PluginSource? Source { get; set; }

    /// <summary>Vrije instellingen; de widget leest ze via this.options.</summary>
    public JsonElement? Options { get; set; }

    /// <summary>
    /// Velden die de gebruiker invult in het tabblad Plugins (bv. een API-sleutel).
    /// Gebruik ze in source.url of source.headers als {{sleutel}}.
    /// </summary>
    public List<PluginSettingDefinition> Settings { get; set; } = [];
}

public sealed class PluginSettingDefinition
{
    public string Key { get; set; } = "";
    public string Label { get; set; } = "";
    public string? Help { get; set; }
    public string? Default { get; set; }

    /// <summary>True voor wachtwoorden en sleutels: versleuteld bewaard en verborgen getoond.</summary>
    public bool Secret { get; set; }
}

public sealed class PluginSource
{
    public string Url { get; set; } = "";
    public int IntervalSeconds { get; set; } = 60;
    public Dictionary<string, string> Headers { get; set; } = new();
    public bool IgnoreCertificateErrors { get; set; }
}
