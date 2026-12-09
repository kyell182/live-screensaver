# LiveSaver ontwikkelen

Voor wie aan LiveSaver zelf werkt. Gebruikers hebben dit niet nodig: zie de [README](../README.md).
Plugins maken (zonder C#) staat in [`plugins/README.md`](../plugins/README.md).

## Zelf bouwen

Nodig: Windows en de [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (`winget install Microsoft.DotNet.SDK.8`).

```powershell
.\build.ps1                    # x64 en ARM64
.\build.ps1 -Runtime win-x64   # enkel x64
```

Resultaat: `dist\LiveSaver-win-x64.zip`. Er hoeft op de doel-pc niets geïnstalleerd te zijn (self-contained);
alleen de **WebView2 Runtime**, die standaard op Windows 10 (bijgewerkt) en 11 staat.

## Opbouw van de code

```
src/LiveSaver/
  Agent/          snel vergrendelen: achtergrondproces (/agent), seintjes tussen processen, klaargezet scherm
  Startup/        start (/s, /p, /c, /lock), de schermbeveiliging zelf, voorbeeldvenster
  Screens/        schermen opsommen, venster per scherm, layout per scherm
  Input/          globale muis-/toetsenbordhook: stoppen bij invoer
  Data/           DataHub: laat providers lopen en verdeelt updates over de schermen
  Providers/      één map per bron (Weather, Media, Hardware, Network, Calendar, Mqtt, ...)
  Web/            thema's zoeken, WebView2 instellen, brug naar de pagina
  Widgets/        catalogus van alle widgets
  Settings/       instellingen + opslag; Ui/ = instellingenvenster (MVVM)
  Install/        kopiëren naar Programs en registreren als schermbeveiliging
  Plugins/        plugin-widgets zoeken (widget.json), exemplaren ("multiple"); Install/ = zips uitpakken en oude plugins verhuizen
  Updates/        nieuwe versie zoeken op GitHub, downloaden, controleren en installeren
  Settings/Ui/Editor/  venster en sessie van de layout-editor
  Settings/Ui/Themes/  licht/donker-palet en titelbalk van het instellingenvenster
themes/
  _shared/        loader, basis-CSS, core (app, brug, demo), editor/ en één bestand per widget
  neon/           Neon Grid-thema (Orbitron/Rajdhani, OFL-licentie)
  minimal/        zwart, dunne letters
  aurora/         bewegend noorderlicht, glazen panelen
  terminal/       retro beeldbuis, monospace (Cascadia Mono)
  kosmos/         sterrenhemel met planeet
  printplaat/     printplaat met signalen (backdrop.js tekent de banen)
  code/           code-editor (backdrop.js vult de code)
  netwerk/        netwerkgraaf op een canvas (backdrop.js)
  _dj/            gedeeld door de DJ-thema's: echt geluid (dj-audio.js, bron "audio"), muziek (dj-media.js, bron "media"),
                  waveform (dj-waveform.js) en onderdelen in parts/ (led-meter, knob, fader, needle-meter, record, artwork,
                  track-display); dj-base.css en parts.css
  dj/             DJ – Controller (rig.js zet de onderdelen samen)
  dj-platenspeler/, dj-retro/, dj-clubmixer/   de andere DJ-stijlen, elk met een eigen rig.js
plugins/          optionele plugins, los te kopiëren (bambu, tailscale, netbird, ...); niet in de build
installer/        Inno Setup-script voor LiveSaver-Setup-*.exe
docs/             documentatie voor ontwikkelaars (dit bestand)
assets/icon/      icoon (icon.svg groot, icon-small.svg voor 16–40 px) → LiveSaver.ico
.github/workflows build op Windows; een tag v* maakt een release
```

## Een release maken

```bash
git push
git tag v1.5.1
git push origin v1.5.1
```

GitHub Actions bouwt dan x64 en ARM64, draait een zelftest (`LiveSaver.exe /selftest`: opent het
instellingenvenster in licht en donker), maakt de installers en zet alles bij de release. Geïnstalleerde versies vinden
die release zelf (automatische updates).

De zelftest bootst ook een oude installatie na (plugins naast de exe) en controleert dat die verhuisd worden.
Een tag wordt maar één keer gebouwd: mislukt er iets, verhoog dan het laatste cijfer (bv. `v1.5.2`).

## Nieuwe ingebouwde widget toevoegen

Maak een provider in `Providers/<Naam>/` (erf van `DataProviderBase`),
voeg hem toe aan `ProviderFactory`, zet een regel in `WidgetCatalog`, en schrijf
`themes/_shared/widgets/<naam>.js` (erf van `LiveSaver.Widget`) en voeg hem toe aan `loader.js`.
