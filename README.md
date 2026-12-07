# LiveSaver

Een live schermbeveiliging voor Windows 10/11, zoals Lively maar dan voor je schermbeveiliging.
Elke widget zet je apart aan of uit, en het werkt op één of meerdere schermen, elk met zijn eigen schaling.

![Neon Grid](docs/preview-neon.png)

**In het kort**

- 18 ingebouwde widgets (tijd, weer, muziek, systeem, agenda, nieuws, homelab) + plugins (Tailscale, NetBird, ...)
- Zelf slepen en schalen in een **editor**, of de automatische indeling met vaste hoeken
- **Groepen**: meerdere widgets op één plek als tabs die vanzelf wisselen
- **Meerdere schermen**, elk met eigen indeling of gewoon zwart
- **Thema's** en **plugins** in HTML/JS, zonder opnieuw te bouwen
- **Automatische updates** via GitHub Releases, met controle van het SHA-256-controlegetal
- Instellingenvenster in **licht, donker of zoals Windows**
- Echte **installer** (Startmenu, Apps, verwijderen), geen beheerdersrechten nodig

## Inhoud

[Widgets](#widgets) · [Indeling bewerken](#indeling-bewerken-slepen) · [Meerdere schermen](#meerdere-schermen) ·
[Downloaden](#downloaden) · [Installeren](#installeren-op-een-pc) · [Updates](#updates) ·
[Tailscale & NetBird](#tailscale--en-netbird-widget) · [Eigen thema](#eigen-thema-maken) ·
[Eigen widgets](#eigen-widgets-plugins--zonder-c-en-zonder-opnieuw-te-bouwen) · [Code](#opbouw-van-de-code)

## Widgets

| Groep   | Widgets                                                                  | Bron                                   |
|---------|--------------------------------------------------------------------------|----------------------------------------|
| Tijd    | Klok, datum + weeknummer, begroeting, eigen bericht                       | de pagina zelf                         |
| Weer    | Weer nu, 5-daagse verwachting                                            | Open-Meteo (gratis, geen account)      |
| Media   | Nu aan het spelen, met hoes en voortgang                                 | Windows-mediasessie (Spotify, browser, VLC, ...) |
| Systeem | CPU, RAM, GPU, uptime, schijven, netwerk (met grafiekje), batterij       | Windows-prestatiemeters                |
| Online  | Agenda (iCal, ook herhalende afspraken), nieuws (RSS/Atom)               | jouw links                             |
| Homelab | Apparaten online (ping), Proxmox (nodes, CPU/RAM, VM's)                   | jouw netwerk                           |
| Plugins (los te downloaden) | Bambu Lab-printer, Tailscale-apparaten, NetBird-peers, luchtkwaliteit, aftellen | zie [Plugins](#plugins-optioneel) |

Per widget kies je ook de plaats: linksboven, rechtsboven, midden, linksonder of rechtsonder.
Geef widgets dezelfde **groepsnaam** (bv. `Homelab`) en ze delen één plek als **tabs die vanzelf wisselen**
(elke 10 seconden, met een balkje dat aftelt). Klikken kan in een schermbeveiliging immers niet.
Past het niet, dan worden lijsten (agenda, nieuws, ...) eerst korter, langste lijst eerst, en pas daarna
vallen widgets onderaan de lijst weg. Niets wordt half afgesneden of over de klok gelegd.

## Indeling bewerken (slepen)

Tabblad **Schermen → Indeling bewerken → Bewerken** opent een editor met je thema op de verhoudingen
van het echte scherm, met live gegevens:

- **slepen** = verplaatsen, **hoek rechtsonder** = groter/kleiner (klikt vast op een raster van 0,5%);
- **✕** = verwijderen, **+ Widget** (rechtsboven) = toevoegen, **Ctrl+Z** = ongedaan maken,
  **pijltjes** = fijn schuiven (Shift = grotere stappen);
- klok, datum en begroeting schalen mee met hun vak; lijsten (agenda, nieuws, ...) tonen zoveel
  regels als in het vak passen;
- widgets met dezelfde groepsnaam delen één vak (wisselende tabs).

Er is een aparte indeling voor het **hoofdscherm** en voor **andere schermen**. Posities worden in procenten
bewaard, dus dezelfde indeling werkt op 1080p, 4K en ultrawide. **Vaste hoeken** zet een scherm terug op de
automatische indeling. Open je de editor voor het eerst, dan begint hij van de automatische indeling.

In een browser kun je de editor ook proberen: `themes/neon/index.html?edit=1`.

![Editor](docs/preview-editor.png)

## Meerdere schermen

- Elk scherm krijgt een eigen venster, exact op de pixel (ook bij 100% + 150% schaling door elkaar).
- Per scherm kies je **Volledig**, **Minimaal** (klok, weer, muziek), **Enkel klok** of **Zwart**.
- Alle gegevens worden één keer opgehaald en naar alle schermen gestuurd.

## Downloaden

Bij [Releases](../../releases):

- **`LiveSaver-Setup-x64.exe`** (Intel/AMD, de meeste pc's) of **`LiveSaver-Setup-arm64.exe`** (Snapdragon):
  het installatieprogramma. Aanbevolen.
- `LiveSaver-win-x64.zip` / `-arm64.zip`: de draagbare versie (ook gebruikt door de automatische updates).

## Zelf bouwen

Nodig: Windows en de [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (`winget install Microsoft.DotNet.SDK.8`).

```powershell
.\build.ps1                    # x64 en ARM64
.\build.ps1 -Runtime win-x64   # enkel x64
```

Resultaat: `dist\LiveSaver-win-x64.zip`. Er hoeft op de doel-pc niets geïnstalleerd te zijn (self-contained);
alleen de **WebView2 Runtime**, die standaard op Windows 10 (bijgewerkt) en 11 staat.

## Installeren op een pc

1. Voer **`LiveSaver-Setup-x64.exe`** uit. Geen beheerdersrechten nodig: LiveSaver komt in
   `%LocalAppData%\Programs\LiveSaver`, in het **Startmenu** en bij **Instellingen → Apps**, en wordt
   (als je dat aangevinkt laat) meteen je schermbeveiliging.
2. Open **LiveSaver** uit het Startmenu, zet in **Widgets** aan wat je wilt, vul **Bronnen** en **Plugins** in.
   Liever zelf schikken? **Schermen → Indeling bewerken**.
3. **Verwijderen** gaat via Instellingen → Apps → LiveSaver. De schermbeveiliging wordt dan ook uitgezet.

Werk je met de **zip** (draagbaar)? Pak hem uit, start `LiveSaver.exe` en klik in het tabblad
**Schermbeveiliging** op **Installeren en instellen**. Daarna mag de uitgepakte map weg.

Je instellingen, eigen widgets en eigen thema's staan in `%AppData%\LiveSaver`. Updates en (her)installeren
raken die map niet aan. Kopieer die map naar een andere pc om alles mee te nemen (het Proxmox-token en
plugin-geheimen zijn versleuteld per Windows-account: die vul je daar opnieuw in).

### Win+L met widgets

In het Startmenu staat **LiveSaver - scherm vergrendelen**: je live scherm verschijnt meteen, en zodra je
iets aanraakt wordt Windows vergrendeld. Geef die snelkoppeling eventueel een sneltoets (Eigenschappen).

> Het echte Windows-vergrendelscherm kan een programma niet vervangen. De schermbeveiliging plus
> "aanmeldingsscherm tonen" geeft hetzelfde resultaat.

## Instellingenvenster

Licht, donker of **zoals Windows** (tabblad Uiterlijk → Dit venster); wisselt meteen, ook de titelbalk.

## Updates

Telkens de schermbeveiliging start en de laatste geslaagde controle meer dan 24 uur geleden is,
kijkt LiveSaver op GitHub of er een nieuwe release is en installeert die stil. Was je offline, of kwam je
terug tijdens het downloaden, dan probeert hij het gewoon bij de volgende start opnieuw
(uit te zetten in het tabblad **Schermbeveiliging**, waar ook **Nu controleren** staat).
De download wordt gecontroleerd met het SHA-256-controlegetal dat GitHub bij de release vermeldt.
Een update die bezig is met bestanden vervangen, werkt altijd af, ook als je net de muis beweegt.

LiveSaver hoeft niet mee op te starten met Windows: na **Installeren en instellen** start Windows de
schermbeveiliging zelf, ook na een herstart. Zolang de pc vergrendeld is (Win+L) of niemand is aangemeld,
toont Windows wel zijn eigen vergrendelscherm. Gebruik daarom "aanmeldingsscherm tonen" of de
snelkoppeling met `/lock`.

## Plugins (optioneel)

Extra widgets zitten niet in de app zelf en niet in de release: je neemt enkel wat je nodig hebt
uit de map [`plugins/`](plugins) van de repo, of je maakt je eigen.

1. Kies welke plugins je wilt uit [`plugins/`](plugins) (of maak je eigen).
2. LiveSaver → **Plugins** → **Pluginmap openen** en zet de map van de plugin erin, of een zip ervan
   als je die zelf gemaakt hebt. Een zip pakt LiveSaver zelf uit.
3. Open de instellingen opnieuw, zet de widget aan in **Widgets** en vul in **Plugins** in wat hij nodig heeft.

Bijwerken = de nieuwe versie erover zetten. Je ingevulde sleutels en tokens blijven: ze staan
versleuteld in je instellingen (per plugin-id), niet in de pluginmap. Verwijderen = de map van de plugin weghalen.
Kwam je van v1.4 of ouder: plugins die je gebruikte (bv. Tailscale/NetBird) worden automatisch
naar je pluginmap verhuisd.

## Tailscale- en NetBird-widget

Zet `plugins/tailscale` en/of `plugins/netbird` in je pluginmap, zet ze aan in **Widgets** (standaard in de groep *Homelab*) en vul in het tabblad **Plugins** in:

- **Tailscale:** een API-sleutel uit de adminconsole: **Settings → Keys → Generate access token**
  (maximaal 90 dagen geldig; daarna een nieuwe invullen).
- **NetBird:** een token uit het dashboard: **Team → Users → jezelf → Create Token**. Eigen NetBird-server?
  Vul bij *Beheerserver* het adres in (bij sommige installaties met `:33073`).

Sleutels worden versleuteld bewaard. Klopt een sleutel niet, dan staat er `401` in het logbestand.

## Bambu Lab-printer (H2S, H2D, X1, P1, A1)

Toont live wat je printer doet: status, bestandsnaam, voortgang, resterende tijd en eindtijd, laag,
temperaturen van nozzle, bed en kamer, en de spoelen in de AMS (de actieve licht op).
LiveSaver praat rechtstreeks met de printer in je eigen netwerk (MQTT, poort 8883), niet via de cloud.

Zet `plugins/bambu` in je pluginmap, zet de widget aan en vul in het tabblad **Plugins** drie dingen in:

| Veld | Waar vind je het |
|---|---|
| **IP-adres** | Op de printer: instellingen-icoon (links) → **Settings** → **LAN Only** → veld *IP*. Of in je router bij de verbonden apparaten. |
| **Toegangscode** | Zelfde scherm, veld *Access Code* (8 tekens). Enkel op de printer te zien. |
| **Serienummer** | In Bambu Studio: **Device → Update** (15 tekens). Of op de printer bij de apparaatinfo. |

- Je hoeft **LAN Only niet aan te zetten** om het IP en de toegangscode te zien.
- Staat de toegangscode op alleen nullen? Druk op het vernieuw-icoon ernaast, of zet LAN Only even aan
  en weer uit. De code blijft daarna geldig.
- Geef de printer in je router een **vast IP** (DHCP-reservering). Anders kan hij na een herstart een
  ander adres krijgen en vindt de widget hem niet meer.
- De toegangscode wordt versleuteld bewaard. Vernieuw je hem op de printer, vul hem dan ook hier opnieuw in.

Probeer het eerst gewoon zo. Blijft de widget op *Verbinden met de printer…* staan en staat er in het
logbestand een verbindingsfout, dan laat je firmware lokaal lezen alleen toe in **LAN only** met
**Developer Mode**. Let op: dan werken de cloud en Bambu Handy niet meer; printen gaat dan via
Bambu Studio in je eigen netwerk.

## Eigen thema maken

Een thema is gewoon een map met HTML/CSS:

```
%AppData%\LiveSaver\themes\mijnthema\
  index.html
  theme.css
  theme.json      {"name": "Mijn thema"}
```

Kopieer `themes\neon` als startpunt en verander in `index.html` de twee verwijzingen naar `../_shared/`
in `https://builtin.livesaver/_shared/`. De zones (`data-zone="topLeft"` enz.) en de klassen
uit `_shared/base.css` blijven hetzelfde.

**Ontwerpen in je browser:** open `themes\neon\index.html` rechtstreeks in Chrome of Edge.
Buiten LiveSaver draait hij in demo-modus met voorbeeldgegevens. URL-opties:
`?accent=ff2e88`, `?layout=minimal`, `?widgets=clock,date,weather`, `?message=Terug%20om%2014u`, `?h12`.

## Eigen widgets (plugins) – zonder C# en zonder opnieuw te bouwen

Een plugin is een map met een `widget.json` en een JavaScript-bestand. Zet de map in
`%AppData%\LiveSaver\widgets\` (knop **Pluginmap openen** in het tabblad Plugins), of zet er een zip van
in. Hij verschijnt in de widgetlijst onder de categorie uit `widget.json` (standaard *Eigen*).

```
%AppData%\LiveSaver\widgets\mijn-widget\
  widget.json
  widget.js
  widget.css      (optioneel)
```

Heb je meer dan één script, gebruik dan `"scripts": ["helpers.js", "widget.js"]` in plaats van
`"script"`: ze worden in die volgorde geladen (zie `plugins/bambu`).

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
`LiveSaver.Gauge`, `LiveSaver.Bar`, `LiveSaver.icons` en alle CSS-klassen uit `themes/_shared/base.css`.

**Testen zonder installeren:** zet je map in `plugins/` van dit project en open
`themes/neon/index.html?plugins=mijn-widget` in Chrome of Edge.

Voorbeelden in [`plugins/`](plugins): **tailscale**, **netbird** en **luchtkwaliteit** (HTTP-bron), **bambu** (MQTT-bron) en
**aftellen** (zonder databron, instelbaar via `options`).

Zet geheimen (tokens, API-sleutels) niet rechtstreeks in `widget.json`, maar gebruik `settings` met
`"secret": true`: dan vult de gebruiker ze in het tabblad Plugins in en worden ze versleuteld bewaard.

> Een plugin draait alleen op jouw pc, maar installeer enkel plugins die je vertrouwt:
> het is code die je schermbeveiliging uitvoert, en tokens in `widget.json` staan er leesbaar in.

## Opbouw van de code

```
src/LiveSaver/
  Startup/        start (/s, /p, /c, /lock), de schermbeveiliging zelf, voorbeeldvenster
  Screens/        schermen opsommen, venster per scherm, layout per scherm
  Input/          globale muis-/toetsenbordhook: stoppen bij invoer
  Data/           DataHub: laat providers lopen en verdeelt updates over de schermen
  Providers/      één map per bron (Weather, Media, Hardware, Network, Calendar, Mqtt, ...)
  Web/            thema's zoeken, WebView2 instellen, brug naar de pagina
  Widgets/        catalogus van alle widgets
  Settings/       instellingen + opslag; Ui/ = instellingenvenster (MVVM)
  Install/        kopiëren naar Programs en registreren als schermbeveiliging
  Plugins/        plugin-widgets zoeken (widget.json); Install/ = zips uitpakken en oude plugins verhuizen
  Updates/        nieuwe versie zoeken op GitHub, downloaden, controleren en installeren
  Settings/Ui/Editor/  venster en sessie van de layout-editor
  Settings/Ui/Themes/  licht/donker-palet en titelbalk van het instellingenvenster
themes/
  _shared/        loader, basis-CSS, core (app, brug, demo), editor/ en één bestand per widget
  neon/           Neon Grid-thema (Orbitron/Rajdhani, OFL-licentie)
  minimal/        zwart, dunne letters
plugins/          optionele plugins, los te kopiëren (bambu, tailscale, netbird, ...); niet in de build
installer/        Inno Setup-script voor LiveSaver-Setup-*.exe
.github/workflows build op Windows; een tag v* maakt een release
```

### Een release maken

```bash
git tag v1.3.0
git push origin v1.3.0
```

GitHub Actions bouwt dan x64 en ARM64, draait een zelftest (`LiveSaver.exe /selftest`: opent het
instellingenvenster in licht en donker), maakt de installers en zet alles bij de release. Geïnstalleerde versies vinden
die release zelf (automatische updates).

**Nieuwe widget toevoegen:** maak een provider in `Providers/<Naam>/` (erf van `DataProviderBase`),
voeg hem toe aan `ProviderFactory`, zet een regel in `WidgetCatalog`, en schrijf
`themes/_shared/widgets/<naam>.js` (erf van `LiveSaver.Widget`) en voeg hem toe aan `loader.js`.

## Problemen

- Logbestand: `%LocalAppData%\LiveSaver\livesaver.log` (knop in het instellingenvenster).
- Een widget blijft op "laden…" staan: kijk in het logbestand (bv. een verlopen API-sleutel of een verkeerde link).
- Een widget toont minder regels dan verwacht: er is niet genoeg plaats. Maak zijn vak groter in de editor,
  of zet een paar widgets samen in een groep.
- GPU toont "n.v.t." op oudere Windows-versies zonder GPU-prestatiemeters.
- Een bedrijfsbeleid (GPO) kan de schermbeveiliging vastzetten; dan wint dat beleid.
