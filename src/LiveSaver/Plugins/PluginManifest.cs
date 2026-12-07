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
    /// <summary>Versie van de plugin, bv. "1.0.0" (enkel ter info in het tabblad Plugins).</summary>
    public string? Version { get; set; }
    /// <summary>True: de gebruiker kan deze plugin meerdere keren toevoegen (bv. één per printer), elk met eigen instellingen.</summary>
    public bool Multiple { get; set; }
    public string Script { get; set; } = "widget.js";
    /// <summary>Optioneel: meerdere scripts, in deze volgorde geladen (hulpbestanden eerst). Vervangt <see cref="Script"/>.</summary>
    public List<string> Scripts { get; set; } = new();
    public IReadOnlyList<string> AllScripts => Scripts.Count > 0 ? Scripts : new[] { Script };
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

/// <summary>
/// Waar een plugin zijn gegevens haalt. Twee soorten:
///   "http" (standaard): periodiek een URL met JSON opvragen;
///   "mqtt": verbinden met een MQTT-broker en berichten op een topic ontvangen (live).
/// Overal mag {{sleutel}} staan voor een veld uit "settings".
/// </summary>
public sealed class PluginSource
{
    public string Type { get; set; } = "http";

    /// <summary>http(s)://... voor HTTP, mqtt://host:1883 of mqtts://host:8883 voor MQTT.</summary>
    public string Url { get; set; } = "";
    public int IntervalSeconds { get; set; } = 60;
    public Dictionary<string, string> Headers { get; set; } = new();
    public bool IgnoreCertificateErrors { get; set; }

    // ---- alleen voor MQTT ----
    public string? Username { get; set; }
    public string? Password { get; set; }
    public string? Topic { get; set; }

    /// <summary>Optioneel bericht dat na het verbinden (en eventueel periodiek) verstuurd wordt.</summary>
    public PluginPublish? Publish { get; set; }

    /// <summary>True: deelberichten samenvoegen tot één volledige toestand (zoals bij Bambu-printers).</summary>
    public bool Merge { get; set; }

    public bool IsMqtt => string.Equals(Type, "mqtt", StringComparison.OrdinalIgnoreCase);
}

public sealed class PluginPublish
{
    public string Topic { get; set; } = "";
    public string Payload { get; set; } = "";

    /// <summary>0 = alleen na het verbinden.</summary>
    public int EverySeconds { get; set; }
}
