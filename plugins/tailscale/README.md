# Tailscale

Toont welke apparaten in je tailnet online zijn (online eerst). Staat standaard in de groep *Homelab*,
waar hij als tab wisselt met andere homelab-widgets.

## Instellen

1. Zet deze map in je pluginmap ([installeren](../README.md#installeren)) en zet de widget aan in **Widgets**.
2. Maak in de Tailscale-adminconsole een sleutel: **Settings → Keys → Generate access token**.
   Gebruik een **API access token** (begint met `tskey-api-`), geen auth key (`tskey-auth-`).
3. Vul hem in het tabblad **Plugins** in bij *API-sleutel*. Hij wordt versleuteld bewaard.

Een access token is maximaal 90 dagen geldig; daarna maak je een nieuwe en vul je die opnieuw in.

## Werkt het niet?

- `401` in het logbestand: de sleutel klopt niet of is verlopen (of het is een auth key in plaats van een API-sleutel).
- *Wacht op instellingen*: de sleutel is nog niet ingevuld.

## Opties (`widget.json` → `options`)

- `onlineFirst` (standaard aan): online apparaten bovenaan.
- `hideOffline`: offline apparaten niet tonen.

Bron: `GET https://api.tailscale.com/api/v2/tailnet/-/devices`, elke minuut.
