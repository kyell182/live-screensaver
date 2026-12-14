# Plugins voor LiveSaver

Losse, optionele widgets. Ze zitten niet in de app en niet in de release: je kiest zelf welke je
gebruikt en zet ze in je pluginmap. Elke plugin heeft een eigen README met wat hij doet en hoe je hem instelt.

| Plugin | Wat | Nodig |
|---|---|---|
| [**bambu**](bambu/README.md) | Bambu Lab-printer (H2S, H2D, X1, P1, A1): status, fase, voortgang, temperaturen, AMS, ventilatoren, ... Meerdere printers mogelijk | IP, serienummer, toegangscode (per printer) |
| [**tailscale**](tailscale/README.md) | Apparaten in je tailnet, online/offline | API access token (`tskey-api-…`) |
| [**netbird**](netbird/README.md) | Peers in je NetBird-netwerk | Token, eventueel eigen server |
| [**luchtkwaliteit**](luchtkwaliteit/README.md) | Europese luchtkwaliteitsindex (Open-Meteo) – voorbeeld met HTTP-bron | niets |
| [**aftellen**](aftellen/README.md) | Aftellen naar een datum – voorbeeld zonder databron | `options` in `widget.json` |
| [**live-venster**](live-venster/README.md) | Elke webpagina live (Grafana, Home Assistant, camera, ...) als achtergrond of als blok. Meerdere mogelijk | Adres |
| [**proxmox-console**](proxmox-console/README.md) | Het echte beeld van een VM of container, live en alleen om naar te kijken. Meerdere mogelijk | Proxmox in Bronnen, recht `VM.Console` |
| [**proxmox-monitor**](proxmox-monitor/README.md) | Een scherm van je [Proxmox Monitor](https://github.com/kyell182/proxmox-monitor), gekoppeld met een code van 6 cijfers. Meerdere mogelijk | Adres van de monitor |

## Installeren

1. Kopieer de map van de plugin die je wilt (bv. `bambu`), of een zip ervan.
2. LiveSaver → **Plugins** → **Pluginmap openen** (`%AppData%\LiveSaver\widgets`) en zet de map of zip erin.
   Een zip pakt LiveSaver bij de volgende start zelf uit; een ongeldige zip krijgt de extensie `.mislukt`.
3. Open de instellingen opnieuw, zet de widget aan in **Widgets** en vul in **Plugins** in wat hij nodig heeft.

**Bijwerken:** de nieuwe versie erover zetten. **Verwijderen:** de map van de plugin weghalen.

Je ingevulde sleutels en tokens blijven in beide gevallen bewaard: ze staan versleuteld in je
instellingen (per plugin-id, alleen leesbaar voor jouw Windows-account), niet in de pluginmap.

Kwam je van LiveSaver v1.4 of ouder? Plugins die je toen gebruikte (bv. Tailscale/NetBird) zijn bij de
update automatisch naar je pluginmap verhuisd.

> Installeer enkel plugins die je vertrouwt: het is code die je schermbeveiliging uitvoert.

## Zelf een plugin maken – zonder C# en zonder opnieuw te bouwen

Een plugin is een map met een `widget.json` en een JavaScript-bestand. Zet de map in
`%AppData%\LiveSaver\widgets\` (knop **Pluginmap openen** in het tabblad Plugins), of zet er een zip van
in. Hij verschijnt in de widgetlijst onder de categorie uit `widget.json` (standaard *Eigen*).

```
%AppData%\LiveSaver\widgets\mijn-widget\
  widget.json
  widget.js
  widget.css      (optioneel)
  README.md       (aanrader: wat doet hij en hoe stel je hem in)
```

Heb je meer dan één script, gebruik dan `"scripts": ["helpers.js", "widget.js"]` in plaats van
`"script"`: ze worden in die volgorde geladen (zie [`bambu`](bambu)).

**widget.json**

```json
{
  "id": "mijn-widget",
  "label": "Mijn widget",
  "version": "1.0.0",
  "defaultZone": "TopRight",
  "script": "widget.js",
  "style": "widget.css",
  "settings": [
    { "key": "server", "label": "Home Assistant-adres", "default": "http://homeassistant.local:8123" },
    { "key": "token", "label": "Long-lived access token", "secret": true }
  ],
  "source": {
    "url": "{{server}}/api/states/sensor.woonkamer_temperatuur",
    "intervalSeconds": 30,
    "headers": { "Authorization": "Bearer {{token}}" }
  },
  "options": { "eenheid": "°C" }
}
```

- `settings` (optioneel): velden die de gebruiker invult in het tabblad **Plugins**. Gebruik ze in
  `source.url` en `source.headers` als `{{sleutel}}`. Met `"secret": true` wordt een veld versleuteld
  bewaard en verborgen getoond. Zolang een gebruikt veld leeg is, haalt LiveSaver niets op.
- `source` is optioneel. LiveSaver haalt die URL periodiek op en geeft de JSON aan je widget.
  Zo kun je zonder C# alles tonen wat een JSON-API heeft: Home Assistant, Pi-hole, je eigen Raspberry Pi, ...
- `options` is vrij; je widget leest het via `this.options`.
- Soorten velden in `settings`: gewone tekst (standaard), `"type": "choice"` met `"choices": [{ "value", "label" }]`
  (keuzelijst) en `"type": "check"` (vinkje, bewaard als `"true"`/`"false"`). Met `"default"` kies je wat er
  staat zolang de gebruiker niets koos.
- `"page": true` op een veld: je widget krijgt de waarde in `this.settings.sleutel` (ook bij een geheim). Zonder
  `page` blijft een veld bij LiveSaver en kan het enkel in `source` gebruikt worden.
- `"certificate": true` op een vinkje: aangevinkt aanvaardt LiveSaver een zelfondertekend certificaat voor de
  adressen in die plugin (in de pagina én bij het koppelen). Voor servers in je eigen netwerk.
- `pairing` (optioneel): **koppelen met een code**, zoals een tv bij een monitor. In het tabblad Plugins
  verschijnt dan een knop **Koppelen**:
  ```json
  "pairing": {
    "start": "{{adres}}/api/pair",
    "poll": "{{adres}}/api/pair",
    "store": "sleutel",
    "help": "Typ deze code in op je server."
  }
  ```
  `POST start` moet `{ "code": "...", "secret": "..." }` geven; LiveSaver toont de code en vraagt dan
  `GET poll` met `Authorization: Bearer <secret>` tot er `{ "token": "..." }` komt (een 404 = vervallen).
  Het token wordt (versleuteld) bewaard in het veld `store`. Zie **proxmox-monitor**.
- Een webpagina tonen: `new LiveSaver.LiveFrame(url, LiveSaver.LiveFrame.optionsFrom(this.settings)).mount(this)`
  geeft een blok of achtergrond met helderheid, zoom, vernieuwen en "verbergen als vergrendeld"
  (zie **live-venster**). `this.config.locked` is `true` als de pc vergrendeld is (Ctrl+Alt+L).
- `"multiple": true` (optioneel): de gebruiker kan de plugin meerdere keren toevoegen in het tabblad Plugins
  (bv. één per printer of server). Elk exemplaar krijgt een naam, eigen ingevulde velden, een eigen bron
  en een eigen widget (id `jouw-id~2`, `~3`, ...). In je widget lees je de naam via `this.instanceName`;
  de kop toont hem al vanzelf. Testen in de browser: `?plugins=jouw-id,jouw-id~2`.
- Een bron kan ook **MQTT** zijn: de widget krijgt dan elk bericht op dat topic, zonder te pollen.
  `merge: true` voegt deelberichten samen tot één volledige status; `publish` stuurt af en toe
  een bericht (bv. "stuur alles opnieuw"). Velden `username`, `password`, `topic` en `publish`
  mogen ook `{{sleutel}}` bevatten. Gebruik `mqtts://` voor TLS; `ignoreCertificateErrors` voor
  apparaten met een eigen certificaat.

  ```json
  "source": {
    "type": "mqtt",
    "url": "mqtt://{{broker}}:1883",
    "username": "{{gebruiker}}",
    "password": "{{wachtwoord}}",
    "topic": "zigbee2mqtt/woonkamer",
    "merge": true
  }
  ```
- `id`: kleine letters, cijfers en `-`.

**widget.js**

```js
class MijnWidget extends LiveSaver.Widget {
  static id = "mijn-widget";      // zelfde id als in widget.json
  static title = "Woonkamer";

  static demo() {                 // voorbeeldgegevens voor de demo-modus (optioneel)
    return { state: "21.4" };
  }

  build(body) {                   // één keer: opbouwen
    this.value = LiveSaver.dom.h("div", "stat", "–");
    body.append(this.value);
  }

  update(json) {                  // elke keer dat de URL opgehaald is
    this.value.textContent = `${json.state} ${this.options.eenheid}`;
  }

  tick(now) {}                    // elke seconde (optioneel)
}
LiveSaver.registerWidget(MijnWidget);
```

Beschikbare hulpjes: `LiveSaver.dom.h()`, `LiveSaver.format` (bytes, tijd, datum, ...),
`LiveSaver.Gauge`, `LiveSaver.Bar`, `LiveSaver.icons` en alle CSS-klassen uit [`themes/_shared/base.css`](../themes/_shared/base.css).

**Testen zonder installeren:** zet je map in deze map `plugins/` en open
`themes/neon/index.html?plugins=mijn-widget` in Chrome of Edge.

Voorbeelden in deze map: **tailscale**, **netbird** en **luchtkwaliteit** (HTTP-bron), **bambu** (MQTT-bron),
**aftellen** (zonder databron, instelbaar via `options`), **live-venster** (keuzelijsten, vinkjes en een webpagina)
en **proxmox-monitor** (koppelen met een code).

Zet geheimen (tokens, API-sleutels) niet rechtstreeks in `widget.json`, maar gebruik `settings` met
`"secret": true`: dan vult de gebruiker ze in het tabblad Plugins in en worden ze versleuteld bewaard.

> Een plugin draait alleen op jouw pc, maar installeer enkel plugins die je vertrouwt:
> het is code die je schermbeveiliging uitvoert, en tokens in `widget.json` staan er leesbaar in.
