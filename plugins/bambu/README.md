# Bambu Lab-printer

Voor de H2S, H2D, X1, P1 en A1.

Toont live wat je printer doet. LiveSaver praat rechtstreeks met de printer in je eigen netwerk
(MQTT, poort 8883), niet via de cloud.

| Blok | Wat je ziet |
|---|---|
| Kop | Status (Printen, Gepauzeerd, Klaar, Mislukt, ...) en de naam van de printer |
| Fase | Wat hij nu doet als dat geen gewoon printen is: bed nivelleren, nozzle opwarmen, filament wisselen, pauze met reden, ... |
| Voortgang | Bestand, balk, %, resterende tijd, **klaar om**-tijd en laag x/y |
| Meldingen | Foutcode en HMS-meldingen (zoek de code op in de Bambu-wiki) |
| Temperaturen | Nozzle, bed en kamer, met doeltemperatuur |
| AMS | Elke spoel in zijn kleur met soort en rest in %, de actieve licht op; vochtigheid en temperatuur van de AMS |
| Extra | Snelheidsprofiel (Stil/Standaard/Sport/Turbo), kamerlicht, nozzlediameter, wifi-signaal |
| Ventilatoren | Koel-, hulp- en kamerventilator in % |

Is er weinig plaats, dan vallen eerst de ventilatoren weg, dan de extra info en dan de AMS.
Wat je printer niet doorstuurt, wordt gewoon niet getoond.

## Meerdere printers

Deze plugin mag meerdere keren. In **Instellingen → Plugins** staat bij de Bambu-kaart
**+ Nog een Bambu Lab-printer toevoegen**. Elke printer krijgt:

- een eigen **naam** (bv. "H2S" of "Zolder"), die in de widgetlijst en op de widget staat;
- eigen velden voor IP, toegangscode en serienummer;
- een eigen widget in **Widgets**, die je apart aanzet en plaatst.

Wil je ze op één plek laten wisselen? Geef ze in **Widgets** dezelfde groepsnaam (bv. `Printers`).
Een printer weghalen doe je met **Verwijderen** op zijn kaart (de eerste blijft altijd staan).

## Instellen

Zet deze map in je pluginmap ([installeren](../README.md#installeren)), zet de widget aan in **Widgets** en vul in het
tabblad **Plugins** per printer drie dingen in:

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

## Werkt het niet?

Probeer het eerst gewoon zo. Blijft de widget op *Verbinden met de printer…* staan en staat er in het
logbestand een verbindingsfout, dan laat je firmware lokaal lezen alleen toe in **LAN only** met
**Developer Mode**. Let op: dan werken de cloud en Bambu Handy niet meer; printen gaat dan via
Bambu Studio in je eigen netwerk.

## Technisch

- Bron: MQTT over TLS (`mqtts://<ip>:8883`, gebruiker `bblp`, wachtwoord = toegangscode),
  topic `device/<serienummer>/report`.
- De printer stuurt enkel wat verandert; LiveSaver voegt die stukjes samen (`merge`) en vraagt elke
  5 minuten de volledige status op (`pushall`).
- `bambu-labels.js`: Nederlandse namen voor status, fase en snelheid.
- `bambu-state.js`: leest het statusbericht uit (ook het nieuwere formaat van de H2-reeks).
- `bambu-view.js`: de blokken van de widget; `widget.js` zet ze samen.
- Testen in de browser met twee printers: `themes/neon/index.html?plugins=bambu,bambu~2`.
