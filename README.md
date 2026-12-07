<img src="assets/icon/LiveSaver-256.png" alt="LiveSaver-icoon" width="96" align="right">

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
[Plugins](#plugins-optioneel) · [Eigen thema](#eigen-thema-maken) · [Code](#opbouw-van-de-code)

## Widgets

| Groep   | Widgets                                                                  | Bron                                   |
|---------|--------------------------------------------------------------------------|----------------------------------------|
| Tijd    | Klok, datum + weeknummer, begroeting, eigen bericht                       | de pagina zelf                         |
| Weer    | Weer nu, 5-daagse verwachting                                            | Open-Meteo (gratis, geen account)      |
| Media   | Nu aan het spelen, met hoes en voortgang                                 | Windows-mediasessie (Spotify, browser, VLC, ...) |
| Systeem | CPU, RAM, GPU, uptime, schijven, netwerk (met grafiekje), batterij       | Windows-prestatiemeters                |
| Online  | Agenda (iCal, ook herhalende afspraken), nieuws (RSS/Atom)               | jouw links                             |
| Homelab | Apparaten online (ping), Proxmox (nodes, CPU/RAM, VM's)                   | jouw netwerk                           |
| Plugins (optioneel) | Bambu Lab-printer, Tailscale-apparaten, NetBird-peers, luchtkwaliteit, aftellen | zie [`plugins/`](plugins/README.md) |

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

Extra widgets zoals de **Bambu Lab-printer**, **Tailscale** en **NetBird** zitten niet in de app: je kiest
zelf welke je gebruikt uit de map [`plugins/`](plugins) en zet ze in je pluginmap
(LiveSaver → Plugins → **Pluginmap openen**).

Alles over plugins staat in [`plugins/README.md`](plugins/README.md): installeren, bijwerken, en
[zelf een plugin maken](plugins/README.md#zelf-een-plugin-maken--zonder-c-en-zonder-opnieuw-te-bouwen)
(ook met MQTT). Elke plugin heeft een eigen README met hoe je hem instelt.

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
assets/icon/      icoon (icon.svg groot, icon-small.svg voor 16–40 px) → LiveSaver.ico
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
