# Bambu Lab-printer

Voor de H2S, H2D, X1, P1 en A1.

Toont live wat je printer doet: status, bestandsnaam, voortgang, resterende tijd en eindtijd, laag,
temperaturen van nozzle, bed en kamer, en de spoelen in de AMS (de actieve licht op).
LiveSaver praat rechtstreeks met de printer in je eigen netwerk (MQTT, poort 8883), niet via de cloud.

## Instellen

Zet deze map in je pluginmap ([installeren](../README.md#installeren)), zet de widget aan in **Widgets** en vul in het
tabblad **Plugins** drie dingen in:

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
- `bambu-state.js` leest de status uit (ook het nieuwere formaat van de H2-reeks), `widget.js` toont hem.
- De naam rechtsboven pas je aan in `widget.json` bij `options.name`.
