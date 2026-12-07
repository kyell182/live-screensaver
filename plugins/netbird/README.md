# NetBird

Toont welke peers in je NetBird-netwerk verbonden zijn (online eerst). Werkt met NetBird Cloud en met
een eigen NetBird-server. Staat standaard in de groep *Homelab*.

## Instellen

1. Zet deze map in je pluginmap ([installeren](../README.md#installeren)) en zet de widget aan in **Widgets**.
2. Maak een token in het NetBird-dashboard: **Team → Users → jezelf → Create Token** (begint met `nbp_`).
3. Vul in het tabblad **Plugins** in:
   - *Token*: het token. Wordt versleuteld bewaard.
   - *Beheerserver*: laat `https://api.netbird.io` staan voor NetBird Cloud. Eigen server? Vul het adres
     van je beheerserver in (bij sommige installaties met `:33073`).

## Werkt het niet?

- `401` in het logbestand: het token klopt niet of is verlopen.
- Geen verbinding: controleer het adres van de beheerserver (met `https://`, zonder `/api` erachter).

## Opties (`widget.json` → `options`)

- `onlineFirst` (standaard aan): verbonden peers bovenaan.
- `hideOffline`: niet-verbonden peers niet tonen.

Bron: `GET <beheerserver>/api/peers`, elke minuut.
