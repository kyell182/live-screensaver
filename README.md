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

## Inhoud

[Widgets](#widgets) · [Indeling bewerken](#indeling-bewerken-slepen) · [Meerdere schermen](#meerdere-schermen) ·
[Downloaden](#downloaden) · [Installeren](#installeren-op-een-pc) · [Updates](#updates) ·
[Tailscale](#tailscale-widget) · [NetBird](#netbird-widget) · [Eigen thema](#eigen-thema-maken) ·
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
| Plugins | Tailscale-apparaten, NetBird-peers, luchtkwaliteit, aftellen              | API's via `widget.json` (zie hieronder) |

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

Kant-en-klare versies staan bij [Releases](../../releases): kies **win-x64** (Intel/AMD) of **win-arm64**.

## Zelf bouwen

Nodig: Windows en de [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (`winget install Microsoft.DotNet.SDK.8`).

```powershell
.\build.ps1                    # x64 en ARM64
.\build.ps1 -Runtime win-x64   # enkel x64
```

Resultaat: `dist\LiveSaver-win-x64.zip`. Er hoeft op de doel-pc niets geïnstalleerd te zijn (self-contained);
alleen de **WebView2 Runtime**, die standaard op Windows 10 (bijgewerkt) en 11 staat.

## Installeren op een pc

1. Pak de zip uit en start `LiveSaver.exe`.
2. Zet in **Widgets** aan wat je wilt en vul eventueel **Bronnen** in.
   Liever zelf schikken? **Schermen → Indeling bewerken**.
3. Tabblad **Schermbeveiliging** → **Installeren en instellen**.
   LiveSaver kopieert zichzelf naar `%LocalAppData%\Programs\LiveSaver` (zonder beheerdersrechten)
   en wordt je schermbeveiliging. Vink "aanmeldingsscherm tonen" aan om daarna te vergrendelen.
4. **Nu testen** toont hem meteen.

Herhaal dit op elke pc. Je instellingen staan in `%AppData%\LiveSaver\settings.json`; kopieer dat bestand
om dezelfde instellingen op een andere pc te gebruiken. Het Proxmox-geheim is versleuteld per Windows-account
en moet je op een andere pc opnieuw invullen.

### Win+L met widgets

Maak een snelkoppeling naar `"%LocalAppData%\Programs\LiveSaver\LiveSaver.scr" /lock`.
Je live scherm verschijnt meteen, en zodra je iets aanraakt wordt Windows vergrendeld.
Geef de snelkoppeling een sneltoets via Eigenschappen.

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

## Tailscale-widget

1. Maak een API-sleutel in de Tailscale-adminconsole: **Settings → Keys → Generate access token**
   (maximaal 90 dagen geldig; daarna een nieuwe maken).
2. Kopieer de map `widgets\tailscale` uit de LiveSaver-map naar `%AppData%\LiveSaver\widgets\tailscale`
   (knop **Map eigen widgets**). Je eigen kopie gaat voor op de ingebouwde en blijft bewaard bij updates.
3. Vervang in `widget.json` de tekst `VUL-HIER-JE-TAILSCALE-API-SLEUTEL-IN` door je sleutel.
4. Zet **Tailscale-apparaten** aan in het tabblad Widgets (heropen het instellingenvenster als hij er nog niet staat).

Opties in `widget.json`: `"onlineFirst"` (online bovenaan) en `"hideOffline"` (offline apparaten verbergen).

## NetBird-widget

1. Maak een token in het NetBird-dashboard: **Users → Me → Create Token** (persoonlijk token), of beter
   een aparte *service user* met alleen leesrechten.
2. Kopieer de map `widgets\netbird` naar `%AppData%\LiveSaver\widgets\netbird`.
3. Vervang in `widget.json` de tekst `VUL-HIER-JE-NETBIRD-TOKEN-IN` door je token.
   Eigen NetBird-server? Vervang dan ook `https://api.netbird.io` door het adres van je beheerserver
   (bij sommige installaties met poort `:33073`).
4. Zet **NetBird-peers** aan in het tabblad Widgets.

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
`%AppData%\LiveSaver\widgets\` (knop **Map eigen widgets** in de instellingen) en hij verschijnt
in de widgetlijst onder de categorie *Eigen*.

```
%AppData%\LiveSaver\widgets\mijn-widget\
  widget.json
  widget.js
  widget.css      (optioneel)
```

**widget.json**

```json
{
  "id": "mijn-widget",
  "label": "Mijn widget",
  "defaultZone": "TopRight",
  "script": "widget.js",
  "style": "widget.css",
  "source": {
    "url": "http://homeassistant.local:8123/api/states/sensor.woonkamer_temperatuur",
    "intervalSeconds": 30,
    "headers": { "Authorization": "Bearer JOUW_TOKEN" }
  },
  "options": { "eenheid": "°C" }
}
```

- `source` is optioneel. LiveSaver haalt die URL periodiek op en geeft de JSON aan je widget.
  Zo kun je zonder C# alles tonen wat een JSON-API heeft: Home Assistant, Pi-hole, je eigen Raspberry Pi, ...
- `options` is vrij; je widget leest het via `this.options`.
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

**Testen zonder installeren:** zet je map in `widgets/` van dit project en open
`themes/neon/index.html?plugins=mijn-widget` in Chrome of Edge.

Voorbeelden in [`widgets/`](widgets): **tailscale**, **netbird** en **luchtkwaliteit** (met databron) en
**aftellen** (zonder databron, instelbaar via `options`).

Zet geheimen (tokens, API-sleutels) altijd in je **eigen** kopie onder `%AppData%`, niet in de
ingebouwde map: die wordt bij een update overschreven.

> Een plugin draait alleen op jouw pc, maar installeer enkel plugins die je vertrouwt:
> het is code die je schermbeveiliging uitvoert, en tokens in `widget.json` staan er leesbaar in.

## Opbouw van de code

```
src/LiveSaver/
  Startup/        start (/s, /p, /c, /lock), de schermbeveiliging zelf, voorbeeldvenster
  Screens/        schermen opsommen, venster per scherm, layout per scherm
  Input/          globale muis-/toetsenbordhook: stoppen bij invoer
  Data/           DataHub: laat providers lopen en verdeelt updates over de schermen
  Providers/      één map per bron (Weather, Media, Hardware, Network, Calendar, ...)
  Web/            thema's zoeken, WebView2 instellen, brug naar de pagina
  Widgets/        catalogus van alle widgets
  Settings/       instellingen + opslag; Ui/ = instellingenvenster (MVVM)
  Install/        kopiëren naar Programs en registreren als schermbeveiliging
  Plugins/        plugin-widgets zoeken (widget.json)
  Updates/        nieuwe versie zoeken op GitHub, downloaden, controleren en installeren
  Settings/Ui/Editor/  venster en sessie van de layout-editor
  Settings/Ui/Themes/  licht/donker-palet en titelbalk van het instellingenvenster
themes/
  _shared/        loader, basis-CSS, core (app, brug, demo), editor/ en één bestand per widget
  neon/           Neon Grid-thema (Orbitron/Rajdhani, OFL-licentie)
  minimal/        zwart, dunne letters
widgets/          meegeleverde plugins (tailscale, netbird, luchtkwaliteit, aftellen)
.github/workflows build op Windows; een tag v* maakt een release
```

### Een release maken

```bash
git tag v1.3.0
git push origin v1.3.0
```

GitHub Actions bouwt dan x64 en ARM64 en zet de zips bij de release. Geïnstalleerde versies vinden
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
