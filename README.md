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
- 12 **thema's** (Neon Grid, Minimal, Aurora, Terminal, Kosmos, Printplaat, Code, Netwerk en vier DJ-stijlen: Controller, Platenspeler, Retro hifi, Clubmixer) en eigen thema's en **plugins** in HTML/JS, zonder opnieuw te bouwen
- **Automatische updates** via GitHub Releases, met controle van het SHA-256-controlegetal
- Instellingenvenster in **licht, donker of zoals Windows**
- Echte **installer** (Startmenu, Apps, verwijderen), geen beheerdersrechten nodig

## Inhoud

[Widgets](#widgets) · [Indeling bewerken](#indeling-bewerken-slepen) · [Meerdere schermen](#meerdere-schermen) · [Schermbescherming](#schermbescherming-oled-mini-led-lcd-) ·
[Downloaden](#downloaden) · [Installeren](#installeren-op-een-pc) · [Updates](#updates) ·
[Plugins](#plugins-optioneel) · [Eigen thema](#eigen-thema-maken) · [Problemen](#problemen)

## Widgets

| Groep   | Widgets                                                                  | Bron                                   |
|---------|--------------------------------------------------------------------------|----------------------------------------|
| Tijd    | Klok, datum + weeknummer, begroeting, eigen bericht                       | de pagina zelf                         |
| Weer    | Weer nu, 5-daagse verwachting                                            | Open-Meteo (gratis, geen account)      |
| Media   | Nu aan het spelen, met hoes en voortgang                                 | Windows-mediasessie (Spotify, browser, VLC, ...) |
| Systeem | CPU, RAM, GPU, uptime, schijven, batterij, netwerk: alle interfaces (LAN, wifi, VPN zoals Tailscale/NetBird) met IP, gateway, DNS en snelheid | Windows-prestatiemeters                |
| Online  | Agenda (iCal, ook herhalende afspraken), nieuws (RSS/Atom)               | jouw links                             |
| Homelab | Apparaten online (ping), Proxmox (nodes, CPU/RAM, VM's), Proxmox-grafieken (laatste uur) | jouw netwerk                           |
| Plugins (optioneel) | Bambu Lab-printer, Tailscale-apparaten, NetBird-peers, luchtkwaliteit, aftellen, live webpagina's, Proxmox Monitor-schermen, het beeld van een VM | zie [`plugins/`](plugins/README.md) |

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

## Schermbescherming (OLED, Mini-LED, LCD, ...)

Elk soort scherm heeft zijn eigen zwakke punt. LiveSaver **herkent het soort scherm automatisch** uit de gegevens
die elk scherm aan Windows geeft (EDID):

- **de naam**: "OLED" erin, een bekend OLED- of Mini-LED-model (bv. AW3423DWF, PG27AQDM, 27GR95QE), of bij een
  laptop de paneelcode (Samsung-OLED-panelen beginnen met ATNA; zie `Screens/Care/KnownPanels.cs`);
- **de HDR-gegevens**: haalt een volledig wit beeld minder dan de helft van de piekhelderheid en is zwart echt zwart,
  dan is het een OLED; 1000 nits of meer zonder dat patroon wijst op lokale dimming (Mini-LED);
- niets gevonden = LCD.

In **Schermen** zie je per scherm "Automatisch: OLED" (wijs het aan voor de reden). Klopt het niet, kies dan zelf;
"Automatisch" zet het terug. Wat herkend werd, staat ook in het logbestand.

| Soort | Probleem | Wat LiveSaver doet |
|---|---|---|
| **LCD** (IPS, VA, TN) | hooguit tijdelijk nabeeld | inhoud verschuift elke 2 min een paar pixels |
| **OLED / QD-OLED** | stilstaande heldere delen branden in | elke 30 s verschuiven, na 10 min dimmen tot 60%, na 30 min zwart (dan kan het scherm ook zijn eigen pixelonderhoud doen) |
| **Mini-LED** | halo's rond felle dingen op zwart | iets minder fel, verschuift elke 2 min |
| **Plasma / beeldbuis** | brandt in zoals OLED | zoals OLED, iets minder fel |

Na hoeveel tijd het scherm zwart wordt, kun je ook zelf kiezen (Uiterlijk → Scherm helemaal zwart).
De tijd telt vanaf het moment dat het scherm verschijnt; elke keer opnieuw.
Thema's met een zwarte achtergrond (zoals **Minimal**) sparen een OLED het meest.

## Muis

Een toets of muisklik stopt de schermbeveiliging altijd. Bij een muisbeweging telt LiveSaver hoe ver de muis
in één beweging gaat: een tik tegen je muis of bureau (of een trillend bureau) stopt hem niet, een echte beweging wel.
Instelbaar in Uiterlijk → **Stoppen als je de muis beweegt**: Gevoelig, Normaal, Ongevoelig of Nooit (enkel toets of klik).

## Downloaden

Bij [Releases](../../releases):

- **`LiveSaver-Setup-x64.exe`** (Intel/AMD, de meeste pc's) of **`LiveSaver-Setup-arm64.exe`** (Snapdragon):
  het installatieprogramma. Aanbevolen.
- `LiveSaver-win-x64.zip` / `-arm64.zip`: de draagbare versie (ook gebruikt door de automatische updates).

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

## Snel vergrendelen (Ctrl+Alt+L)

Ctrl+Alt+L toont je live scherm en vergrendelt Windows zodra je terugkomt (een Win+L met widgets).
Standaard start dat telkens LiveSaver op (ruim een seconde). Zet in **Schermbeveiliging → Snel vergrendelen**
het vinkje aan, dan blijft LiveSaver op de achtergrond klaarstaan en verschijnt het scherm meteen.

- Start mee bij het aanmelden; kost ongeveer 150–300 MB geheugen, bijna geen processor zolang het verborgen is.
- Het achtergrondproces vangt Ctrl+Alt+L zelf op; de sneltoets gaat daarom van de snelkoppeling
  *LiveSaver - scherm vergrendelen* (de snelkoppeling zelf blijft en werkt ook gewoon). Zet je het uit,
  dan komt de sneltoets terug op de snelkoppeling.
- Gebruikt een ander programma Ctrl+Alt+L al, dan houdt de snelkoppeling de sneltoets (zie het logbestand).
- Gewijzigde instellingen en schermen neemt het vanzelf over; na een update herstart het zichzelf.

## Plugins (optioneel)

Extra widgets zoals de **Bambu Lab-printer**, **Tailscale** en **NetBird** zitten niet in de app: je kiest
zelf welke je gebruikt uit de map [`plugins/`](plugins) en zet ze in je pluginmap
(LiveSaver → Plugins → **Pluginmap openen**).

Alles over plugins staat in [`plugins/README.md`](plugins/README.md): installeren, bijwerken, en
[zelf een plugin maken](plugins/README.md#zelf-een-plugin-maken--zonder-c-en-zonder-opnieuw-te-bouwen)
(ook met MQTT). Elke plugin heeft een eigen README met hoe je hem instelt.

**Live schermen:** met **Live venster** zet je elke webpagina (Grafana, Home Assistant, een camera, ...) als
achtergrond achter je widgets of als blok ertussen. **Proxmox Monitor** toont een scherm van je
[Proxmox Monitor](https://github.com/kyell182/proxmox-monitor): klik op **Koppelen**, typ de code van 6 cijfers
in je monitor en klaar. **Proxmox VM-scherm** toont het echte beeld van een VM of container (alleen kijken).
Per scherm kies je wat je toont, en bij Ctrl+Alt+L kun je het verbergen.

**Proxmox-grafieken** (ingebouwde widget, Homelab): CPU, geheugen en netwerk van je nodes over het laatste uur, en
de drukste VM's en containers met hun CPU-verloop. Gebruikt dezelfde Proxmox-verbinding uit **Bronnen**.

## Thema's

Kies het thema in het tabblad **Uiterlijk**. Je accentkleur kleurt elk thema mee.
Meerdere schermen? In **Schermen** geef je elk scherm desgewenst een eigen thema (bv. DJ op het ene, Minimal op het andere).

**Geluidsmeter op de achtergrond** (Uiterlijk): regenboogbalken van paars (lage tonen) tot rood (hoge tonen) die
meebewegen met wat je pc afspeelt, achter de widgets van elk thema. LiveSaver luistert naar **alle afspeelapparaten
tegelijk** (speakers, koptelefoon, Bluetooth, HDMI) en neemt het luidste, dus het werkt ook met een koptelefoon of
als je wisselt van apparaat. Er wordt niets opgenomen.

| | |
|---|---|
| **Neon Grid**: lichtgevend raster en glazen panelen | **Minimal**: puur zwart, dunne letters, ideaal voor OLED |
| ![Neon Grid](docs/preview-neon.png) | ![Minimal](docs/preview-minimal.png) |
| **Aurora**: zacht bewegend noorderlicht achter glazen panelen | **Terminal**: retro beeldbuis met scanlijnen en knipperende cursor (mooi met groen of amber) |
| ![Aurora](docs/preview-aurora.jpg) | ![Terminal](docs/preview-terminal.jpg) |
| **Kosmos**: sterren in drie lagen, een nevel en een planeet aan de horizon | **Printplaat**: koperbanen met lopende signalen, panelen als chips, klok als 7-segment-display |
| ![Kosmos](docs/preview-kosmos.jpg) | ![Printplaat](docs/preview-printplaat.jpg) |
| **Code**: schuivende code met regelnummers, panelen als editorvensters (`batterij.json`) | **Netwerk**: knooppunten met pakketjes die rondgaan, panelen met knipperende poortlampjes |
| ![Code](docs/preview-code.jpg) | ![Netwerk](docs/preview-netwerk.jpg) |
| **DJ – Controller**: één toestel met een scherm (waveform, hoes, titel), een jogwiel met je albumhoes en een mixer waarvan de meters meebewegen | **DJ – Platenspeler**: plaat met je albumhoes als label, een toonarm die meeloopt met het nummer en twee analoge naaldmeters |
| ![DJ – Controller](docs/preview-dj.jpg) | ![DJ – Platenspeler](docs/preview-dj-platenspeler.jpg) |
| **DJ – Retro hifi**: de voorkant van een oude versterker met twee grote verlichte VU-meters met naald en een display; rustig en fijn voor OLED | **DJ – Clubmixer**: één groot mixerfront met LED-meters voor de lage, midden- en hoge tonen en links/rechts |
| ![DJ – Retro hifi](docs/preview-dj-retro.jpg) | ![DJ – Clubmixer](docs/preview-dj-clubmixer.jpg) |

De vier DJ-thema's bewegen op het **echte geluid** van je pc (ook via koptelefoon) en hebben een regenboog-spectrum
op de achtergrond. Ze delen hun onderdelen (naaldmeter, LED-meter, knop, plaat, display) in `themes/_dj/parts/`;
handig als je zelf een DJ-opstelling wilt bouwen.

## Eigen thema maken

Een thema is gewoon een map met HTML/CSS:

```
%AppData%\LiveSaver\themes\mijnthema\
  index.html
  theme.css
  theme.json      {"name": "Mijn thema", "sources": ["audio"]}
```

`sources` (optioneel) vraagt databronnen voor het thema zelf, los van de widgets. Je script ontvangt ze via
`window.addEventListener("livesaver:data", e => …)` met `e.detail.source` en `e.detail.payload`.
`"audio"` = het geluidsniveau van je pc, 20× per seconde: `{ left, right, low, mid, high, bands }`, elk 0..1;
`bands` zijn 16 frequentiebanden van 40 Hz tot 16 kHz (zie `themes/_dj/dj-audio.js`).
Een spectrummeter krijg je gratis: zet `<canvas data-spectrum></canvas>` in je `index.html` en geef hem een plek met CSS.
`"media"` = wat er speelt (`title`, `artist`, `playing`, `positionSeconds`, `durationSeconds`, …).
LiveSaver luistert enkel naar het niveau; er wordt niets opgenomen.

Kopieer `themes\neon` als startpunt en verander in `index.html` de twee verwijzingen naar `../_shared/`
in `https://builtin.livesaver/_shared/`. De zones (`data-zone="topLeft"` enz.) en de klassen
uit `_shared/base.css` blijven hetzelfde.

**Ontwerpen in je browser:** open `themes\neon\index.html` rechtstreeks in Chrome of Edge.
Buiten LiveSaver draait hij in demo-modus met voorbeeldgegevens. URL-opties:
`?accent=ff2e88`, `?layout=minimal`, `?widgets=clock,date,weather`, `?message=Terug%20om%2014u`, `?h12`, `?spectrum` (geluidsmeter op de achtergrond), `?panel=oled` (schermbescherming van dat soort scherm;
met `&care=snel` in seconden in plaats van minuten).

## Problemen

- Logbestand: `%LocalAppData%\LiveSaver\livesaver.log` (knop in het instellingenvenster).
- Een widget blijft op "laden…" staan: kijk in het logbestand (bv. een verlopen API-sleutel of een verkeerde link).
- Een widget toont minder regels dan verwacht: er is niet genoeg plaats. Maak zijn vak groter in de editor,
  of zet een paar widgets samen in een groep.
- GPU toont "n.v.t." op oudere Windows-versies zonder GPU-prestatiemeters.
- Netwerk: welke interfaces en gegevens (IP, IPv6, MAC, gateway/DNS, wifi-naam) je toont, kies je in **Bronnen → Netwerk**.
  Virtuele adapters (Hyper-V, WSL, ...) staan standaard uit. Toont hij de wifi-naam niet? Recente Windows-versies
  geven die enkel als *Locatie* aan staat voor apps (Instellingen → Privacy → Locatie).
- Een bedrijfsbeleid (GPO) kan de schermbeveiliging vastzetten; dan wint dat beleid.

---

Zelf bouwen, de opbouw van de code en releases maken: zie [`docs/ONTWIKKELEN.md`](docs/ONTWIKKELEN.md).
