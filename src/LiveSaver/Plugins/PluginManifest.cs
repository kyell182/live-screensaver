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

    /// <summary>Optioneel: koppelen met een code, zoals een tv bij een monitor (zie <see cref="PluginPairingDefinition"/>).</summary>
    public PluginPairingDefinition? Pairing { get; set; }
}

public sealed class PluginSettingDefinition
{
    public string Key { get; set; } = "";
    public string Label { get; set; } = "";
    public string? Help { get; set; }
    public string? Default { get; set; }

    /// <summary>True voor wachtwoorden en sleutels: versleuteld bewaard en verborgen getoond.</summary>
    public bool Secret { get; set; }

    /// <summary>"text" (standaard), "choice" (keuzelijst uit <see cref="Choices"/>) of "check" (vinkje: "true"/"false").</summary>
    public string Type { get; set; } = "text";

    /// <summary>De keuzes bij Type "choice".</summary>
    public List<PluginChoice> Choices { get; set; } = [];

    /// <summary>True: de widget krijgt deze waarde in this.settings (ook als het een geheim is).</summary>
    public bool Page { get; set; }

    /// <summary>
    /// Alleen bij een vinkje: aangevinkt = zelfondertekende certificaten aanvaarden voor de adressen in deze plugin
    /// (in de pagina en bij het koppelen). Handig voor servers in je eigen netwerk.
    /// </summary>
    public bool Certificate { get; set; }

    public bool IsChoice => string.Equals(Type, "choice", StringComparison.OrdinalIgnoreCase);
    public bool IsCheck => string.Equals(Type, "check", StringComparison.OrdinalIgnoreCase);
}

public sealed class PluginChoice
{
    public string Value { get; set; } = "";
    public string Label { get; set; } = "";
}

/// <summary>
/// Koppelen met een code, zoals een tv bij een monitor:
///   1. POST naar <see cref="Start"/> geeft JSON met "code" (om te tonen) en "secret" (om mee te vragen);
///   2. GET naar <see cref="Poll"/> met "Authorization: Bearer secret" geeft {"token": null} tot iemand de code intypt;
///   3. het token wordt bewaard in het veld <see cref="Store"/> (meestal een geheim).
/// In de adressen mag {{sleutel}} staan voor een veld uit "settings".
/// </summary>
public sealed class PluginPairingDefinition
{
    public string Start { get; set; } = "";
    public string Poll { get; set; } = "";
    public string Store { get; set; } = "";
    public int IntervalSeconds { get; set; } = 3;
    /// <summary>Uitleg bij de code, bv. "Typ deze code in de monitor bij Instellingen → Schermen → Tv koppelen."</summary>
    public string? Help { get; set; }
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
